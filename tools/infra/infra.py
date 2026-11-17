#!/usr/bin/env python3
"""Sobe, para e confere a infraestrutura local do FusionFall (pacote L02). Só biblioteca padrão.

Componentes:
    openfusion   run/openfusion/bin/fusion, rodado de dentro de run/openfusion (portas do config.ini)
    pontes       websockify 127.0.0.1:23200 -> 23100 (login) e 127.0.0.1:23201 -> 23101 (shard)
    paginas      tools/infra/servidor.py, uma por --pagina PASTA:PORTA

Uso:
    python3 -I tools/infra/infra.py subir    [--so openfusion,pontes,paginas] [--pagina PASTA:PORTA ...] [--max-age N]
    python3 -I tools/infra/infra.py parar    [--so openfusion,pontes,paginas] [--pagina PORTA ...]
                                             (parar com --pagina e sem --so para só essas páginas)
    python3 -I tools/infra/infra.py conferir [--so openfusion,pontes,paginas] [--pagina [PASTA:]PORTA ...]

Regras:
- PID, registro e log de cada componente ficam em run/infra/ (<nome>.json, <nome>.log, historico.log).
- subir não cria processo em porta ocupada: informa "no ar, não gerenciado".
- parar só sinaliza PID gravado por este script, e só se a linha de comando do PID conferir.
- O OpenFusion recebe SIGINT (é o sinal que fecha o banco, src/main.cpp:94) e nunca SIGKILL automático.
- conferir sai com código 1 se algum componente der FALHA. Página sem loginInfo.php ou
  assetInfo.php fica OK com aviso: ela carrega, mas não faz login.
"""
import argparse
import base64
import configparser
import http.client
import json
import os
import re
import signal
import socket
import subprocess
import sys
import time

PROJETO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RUN = os.path.join(PROJETO, 'run', 'infra')
OF_DIR = os.path.join(PROJETO, 'run', 'openfusion')
OF_BIN = os.path.join(OF_DIR, 'bin', 'fusion')
OF_CONFIG = os.path.join(OF_DIR, 'config.ini')
WEBSOCKIFY = os.path.join(PROJETO, '.venv', 'bin', 'websockify')
SERVIDOR = os.path.join(PROJETO, 'tools', 'infra', 'servidor.py')
CACHE = os.path.join(RUN, 'cache-gzip')
HOST = '127.0.0.1'
PONTES = [('ponte-login', 23200, 'login'), ('ponte-shard', 23201, 'shard')]
GRUPOS = ('openfusion', 'pontes', 'paginas')


# ---------- leitura do sistema ----------

def config_of():
    """Portas e intervalo de gravação lidos do config.ini do OpenFusion."""
    cp = configparser.ConfigParser(interpolation=None, strict=False)
    with open(OF_CONFIG) as f:
        cp.read_string('[geral]\n' + f.read())
    return {
        'login': cp.getint('login', 'port', fallback=23100),
        'shard': cp.getint('shard', 'port', fallback=23101),
        'dbsaveinterval': cp.getint('login', 'dbsaveinterval', fallback=240),
    }


def porta_aberta(porta, espera=2.0):
    try:
        with socket.create_connection((HOST, porta), timeout=espera):
            return True
    except OSError:
        return False


def dono_da_porta(porta):
    """(pid, comando) de quem escuta na porta, pelo lsof."""
    lsof = '/usr/sbin/lsof' if os.path.exists('/usr/sbin/lsof') else 'lsof'
    r = subprocess.run([lsof, '-nP', '-iTCP:%d' % porta, '-sTCP:LISTEN', '-t'], capture_output=True, text=True)
    pids = [int(x) for x in r.stdout.split() if x.isdigit()]
    if not pids:
        return None, ''
    return pids[0], comando_do_pid(pids[0])


def comando_do_pid(pid):
    r = subprocess.run(['ps', '-o', 'command=', '-p', str(pid)], capture_output=True, text=True,
                       env={'LC_ALL': 'C', 'PATH': '/bin:/usr/bin'})
    return r.stdout.strip()


def inicio_do_pid(pid):
    r = subprocess.run(['ps', '-o', 'lstart=', '-p', str(pid)], capture_output=True, text=True,
                       env={'LC_ALL': 'C', 'PATH': '/bin:/usr/bin'})
    try:
        return time.mktime(time.strptime(' '.join(r.stdout.split()), '%a %b %d %H:%M:%S %Y'))
    except ValueError:
        return None


def vivo(pid):
    try:
        os.kill(pid, 0)
        return True
    except ProcessLookupError:
        return False
    except PermissionError:
        return True


# ---------- registro dos componentes geridos ----------

def caminho_reg(nome):
    return os.path.join(RUN, nome + '.json')


def ler_reg(nome):
    try:
        with open(caminho_reg(nome)) as f:
            return json.load(f)
    except (OSError, ValueError):
        return None


def regs_gravados():
    if not os.path.isdir(RUN):
        return []
    return [r for r in (ler_reg(n[:-5]) for n in sorted(os.listdir(RUN)) if n.endswith('.json')) if r]


def historico(evento, reg, extra=''):
    os.makedirs(RUN, exist_ok=True)
    with open(os.path.join(RUN, 'historico.log'), 'a') as f:
        f.write('%s %s %s pid=%s %s\n' % (time.strftime('%Y-%m-%d %H:%M:%S'), evento, reg['nome'], reg.get('pid'), extra))


def confere_pid(reg):
    """O PID gravado está vivo e roda o comando gravado?"""
    if not vivo(reg['pid']):
        return False, 'processo não existe'
    cmd = comando_do_pid(reg['pid'])
    if reg['assinatura'] not in cmd:
        return False, 'comando não confere: %r' % cmd[:120]
    return True, cmd


# ---------- definição dos componentes ----------

def componentes(grupos, paginas, max_age=None):
    cfg = config_of()
    lista = []
    if 'openfusion' in grupos:
        lista.append({
            'nome': 'openfusion', 'grupo': 'openfusion', 'cmd': [OF_BIN], 'cwd': OF_DIR,
            'portas': [cfg['login'], cfg['shard']], 'assinatura': OF_BIN, 'espera': 60,
            'sinal': 'SIGINT', 'grupo_proc': False, 'pre': [OF_BIN, OF_CONFIG]})
    if 'pontes' in grupos:
        for nome, porta, alvo in PONTES:
            destino = '%s:%d' % (HOST, cfg[alvo])
            origem = '%s:%d' % (HOST, porta)
            lista.append({
                'nome': nome, 'grupo': 'pontes', 'cmd': [WEBSOCKIFY, origem, destino], 'cwd': PROJETO,
                'portas': [porta], 'alvo': cfg[alvo], 'assinatura': 'websockify %s %s' % (origem, destino),
                'espera': 15, 'sinal': 'SIGTERM', 'grupo_proc': True, 'pre': [WEBSOCKIFY]})
    if 'paginas' in grupos:
        for pasta, porta in paginas:
            cmd = [sys.executable, '-I', SERVIDOR, '--pasta', pasta, '--porta', str(porta), '--cache', CACHE]
            if max_age is not None:
                cmd += ['--max-age', str(max_age)]
            lista.append({
                'nome': 'pagina-%d' % porta, 'grupo': 'paginas', 'cmd': cmd, 'cwd': PROJETO,
                'portas': [porta], 'pasta': pasta,
                'assinatura': 'servidor.py --pasta %s --porta %d' % (pasta, porta),
                'espera': 15, 'sinal': 'SIGTERM', 'grupo_proc': True,
                'pre': [SERVIDOR, os.path.join(pasta, 'index.html') if pasta else SERVIDOR]})
    return lista


def ler_paginas(valores, exige_pasta):
    paginas = []
    for v in valores or []:
        if ':' in v:
            pasta, porta = v.rsplit(':', 1)
            pasta = os.path.realpath(pasta if os.path.isabs(pasta) else os.path.join(PROJETO, pasta))
        else:
            if exige_pasta:
                sys.exit('--pagina precisa de PASTA:PORTA em subir: %s' % v)
            pasta, porta = None, v
        if not porta.isdigit():
            sys.exit('porta inválida em --pagina %s' % v)
        paginas.append((pasta, int(porta)))
    return paginas


# ---------- subir ----------

def subir(grupos, paginas, max_age=None):
    os.makedirs(RUN, exist_ok=True)
    if 'paginas' in grupos and not paginas:
        print('AVISO  paginas: nenhuma --pagina PASTA:PORTA dada; nenhuma página sobe')
    falhas = 0
    for c in componentes(grupos, paginas, max_age):
        estado = subir_um(c)
        print(estado)
        falhas += estado.startswith('FALHA')
    return 1 if falhas else 0


def subir_um(c):
    nome = c['nome']
    reg = ler_reg(nome)
    if reg:
        ok, detalhe = confere_pid(reg)
        if ok:
            return 'OK     %-14s já rodando (pid %d, gerenciado)' % (nome, reg['pid'])
        historico('registro-velho', reg, detalhe)
        os.remove(caminho_reg(nome))
    for porta in c['portas']:
        if porta_aberta(porta, 1.0):
            pid, cmd = dono_da_porta(porta)
            return 'OK     %-14s no ar, não gerenciado: porta %d com pid %s (%s); nada criado' % (
                nome, porta, pid, cmd[:80])
    for p in c['pre']:
        if not os.path.exists(p):
            return 'FALHA  %-14s não existe: %s' % (nome, p)
    log = os.path.join(RUN, nome + '.log')
    with open(log, 'a') as f:
        f.write('\n=== subir %s: %s (cwd %s) ===\n' % (time.strftime('%Y-%m-%d %H:%M:%S'), ' '.join(c['cmd']), c['cwd']))
        f.flush()
        proc = subprocess.Popen(c['cmd'], cwd=c['cwd'], stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT,
                                start_new_session=True)
    reg = {k: c[k] for k in ('nome', 'grupo', 'cmd', 'cwd', 'portas', 'assinatura', 'sinal', 'grupo_proc')}
    reg.update({'pid': proc.pid, 'log': log, 'inicio': time.strftime('%Y-%m-%d %H:%M:%S'), 'pasta': c.get('pasta')})
    with open(caminho_reg(nome), 'w') as f:
        json.dump(reg, f, indent=1)
    historico('subir', reg, ' '.join(c['cmd']))
    limite = time.time() + c['espera']
    while time.time() < limite:
        if proc.poll() is not None:
            return 'FALHA  %-14s saiu com código %s; veja %s' % (nome, proc.returncode, log)
        if all(porta_aberta(p, 0.5) for p in c['portas']):
            return 'OK     %-14s subiu (pid %d, portas %s, log %s)' % (
                nome, proc.pid, ','.join(map(str, c['portas'])), os.path.relpath(log, PROJETO))
        time.sleep(0.3)
    return 'FALHA  %-14s pid %d sem porta aberta depois de %d s; veja %s' % (nome, proc.pid, c['espera'], log)


# ---------- parar ----------

def parar(grupos, portas_pagina):
    regs = [r for r in regs_gravados() if r.get('grupo') in grupos]
    if portas_pagina:
        regs = [r for r in regs if r['grupo'] != 'paginas' or r['portas'][0] in portas_pagina]
    ordem = {'paginas': 0, 'pontes': 1, 'openfusion': 2}
    regs.sort(key=lambda r: ordem.get(r['grupo'], 9))
    if not regs:
        print('nada a parar: nenhum componente gerenciado em run/infra/ para %s' % ','.join(grupos))
        return 0
    falhas = 0
    for r in regs:
        estado = parar_um(r)
        print(estado)
        falhas += estado.startswith('FALHA')
    return 1 if falhas else 0


def parar_um(r):
    nome, pid = r['nome'], r['pid']
    ok, detalhe = confere_pid(r)
    if not ok:
        if not vivo(pid):
            historico('parar-ja-parado', r, detalhe)
            os.remove(caminho_reg(nome))
            return 'OK     %-14s já estava parado (pid %d); registro removido' % (nome, pid)
        return 'FALHA  %-14s pid %d não recebeu sinal: %s' % (nome, pid, detalhe)
    sinal = getattr(signal, r['sinal'])
    usa_grupo = r.get('grupo_proc') and os.getpgid(pid) == pid
    (os.killpg if usa_grupo else os.kill)(pid, sinal)
    historico('parar', r, r['sinal'] + (' grupo' if usa_grupo else ''))
    limite = time.time() + (30 if nome == 'openfusion' else 10)
    while time.time() < limite and vivo(pid):
        time.sleep(0.2)
    if vivo(pid):
        if nome == 'openfusion':
            return 'FALHA  %-14s pid %d ainda vivo 30 s depois do SIGINT; sem SIGKILL automático (o banco fecha no SIGINT)' % (nome, pid)
        (os.killpg if usa_grupo else os.kill)(pid, signal.SIGKILL)
        historico('parar-sigkill', r)
        time.sleep(0.5)
    if vivo(pid):
        return 'FALHA  %-14s pid %d não parou' % (nome, pid)
    os.remove(caminho_reg(nome))
    livres = [p for p in r['portas'] if not porta_aberta(p, 0.5)]
    return 'OK     %-14s parado (pid %d, %s; portas livres: %s)' % (
        nome, pid, r['sinal'], ','.join(map(str, livres)) or 'nenhuma')


# ---------- conferir ----------

def aperto_websocket(porta):
    """Aperto de mão WebSocket; devolve a primeira linha da resposta."""
    chave = base64.b64encode(os.urandom(16)).decode()
    pedido = ('GET / HTTP/1.1\r\nHost: %s:%d\r\nUpgrade: websocket\r\nConnection: Upgrade\r\n'
              'Sec-WebSocket-Key: %s\r\nSec-WebSocket-Version: 13\r\n\r\n' % (HOST, porta, chave))
    with socket.create_connection((HOST, porta), timeout=3) as s:
        s.sendall(pedido.encode())
        resposta = b''
        while b'\r\n' not in resposta:
            bloco = s.recv(1024)
            if not bloco:
                break
            resposta += bloco
        linha = resposta.split(b'\r\n', 1)[0].decode('latin-1')
        if ' 101 ' in linha + ' ':
            s.sendall(b'\x88\x80' + os.urandom(4))  # quadro de fechamento, mascarado
    return linha


def pedido_http(porta, metodo, caminho):
    c = http.client.HTTPConnection(HOST, porta, timeout=5)
    try:
        c.request(metodo, caminho)
        r = c.getresponse()
        corpo = r.read() if metodo == 'GET' else b''
        return r.status, r.getheader('Server', ''), r.version, corpo
    finally:
        c.close()


def confere_pagina(porta):
    status, servidor, versao, corpo = pedido_http(porta, 'GET', '/index.html')
    if status != 200:
        return False, 'index.html respondeu %d' % status
    html = corpo.decode('utf-8', 'replace')
    caminhos = []
    base = re.search(r'buildUrl\s*=\s*"([^"]*)"', html)
    for m in re.finditer(r'buildUrl\s*\+\s*"([^"]+)"', html):
        caminhos.append('/' + (base.group(1) if base else '') + m.group(1))
    for m in re.finditer(r'(?:src|href)="([^"#:]+)"', html):
        caminhos.append('/' + m.group(1).lstrip('/'))
    vistos, ruins, avisos = [], [], []
    for c in caminhos:
        if c in vistos:
            continue
        vistos.append(c)
        st = pedido_http(porta, 'HEAD', c)[0]
        if st != 200:
            ruins.append('%s=%d' % (c, st))
    # endereços do servidor de jogo: sem eles a página carrega, mas não faz login (aviso, não falha)
    for c in ('/loginInfo.php', '/assetInfo.php'):
        if c not in vistos:
            st = pedido_http(porta, 'HEAD', c)[0]
            if st != 200:
                avisos.append('%s=%d' % (c, st))
    proto = {10: 'HTTP/1.0', 11: 'HTTP/1.1'}.get(versao, str(versao))
    total = len(vistos) + 1
    texto = '%d/%d respostas 200; %s; Server: %s' % (total - len(ruins), total, proto, servidor)
    if ruins:
        texto += '; falhas: ' + ', '.join(ruins)
    if avisos:
        texto += '; aviso, sem endereço do jogo: ' + ', '.join(avisos)
    return not ruins, texto


def conferir(grupos, paginas):
    cfg = config_of()
    linhas, falhas = [], 0
    gerenciados = {r['nome']: r for r in regs_gravados()}

    def dono(porta, nome):
        pid, cmd = dono_da_porta(porta)
        if pid is None:
            return 'sem dono no lsof'
        r = gerenciados.get(nome)
        marca = 'gerenciado' if r and r['pid'] == pid else 'não gerenciado'
        return 'pid %d %s [%s]' % (pid, cmd[:60], marca)

    def linha(ok, nome, onde, detalhe):
        nonlocal falhas
        falhas += not ok
        linhas.append('%-6s %-16s %-22s %s' % ('OK' if ok else 'FALHA', nome, onde, detalhe))

    if 'openfusion' in grupos:
        for papel in ('login', 'shard'):
            porta = cfg[papel]
            ok = porta_aberta(porta)
            linha(ok, 'openfusion-' + papel, '%s:%d' % (HOST, porta),
                  ('tcp aceita; ' + dono(porta, 'openfusion')) if ok else 'tcp recusada')
        pid, _ = dono_da_porta(cfg['login'])
        if pid:
            ini = inicio_do_pid(pid)
            if ini and os.stat(OF_CONFIG).st_mtime > ini:
                linhas.append('AVISO  config.ini (dbsaveinterval=%d) é mais novo que o OpenFusion pid %d (início %s): '
                              'o valor só vale depois de reiniciar o servidor' % (
                                  cfg['dbsaveinterval'], pid, time.strftime('%Y-%m-%d %H:%M:%S', time.localtime(ini))))
            else:
                linhas.append('INFO   config.ini dbsaveinterval=%d já vale no processo em execução' % cfg['dbsaveinterval'])
    if 'pontes' in grupos:
        for nome, porta, alvo in PONTES:
            try:
                resp = aperto_websocket(porta)
                ok = ' 101 ' in resp + ' '
                detalhe = 'websocket "%s" -> %s:%d; %s' % (resp, HOST, cfg[alvo], dono(porta, nome))
            except OSError as e:
                ok, detalhe = False, 'websocket falhou: %s' % e
            linha(ok, nome, '%s:%d' % (HOST, porta), detalhe)
    if 'paginas' in grupos:
        portas = [p for _, p in paginas]
        portas += [r['portas'][0] for r in gerenciados.values() if r['grupo'] == 'paginas' and r['portas'][0] not in portas]
        if not portas:
            linhas.append('AVISO  paginas: nenhuma --pagina dada e nenhuma página gerenciada')
        for porta in portas:
            nome = 'pagina-%d' % porta
            try:
                ok, detalhe = confere_pagina(porta)
                detalhe += '; ' + dono(porta, nome)
            except OSError as e:
                ok, detalhe = False, 'http falhou: %s' % e
            linha(ok, nome, 'http://%s:%d/' % (HOST, porta), detalhe)
    print('\n'.join(linhas))
    print('resultado: %s (%d falha%s)' % ('OK' if not falhas else 'FALHA', falhas, '' if falhas == 1 else 's'))
    return 1 if falhas else 0


def main():
    ap = argparse.ArgumentParser(description='Sobe, para e confere OpenFusion, pontes websockify e páginas.')
    ap.add_argument('acao', choices=('subir', 'parar', 'conferir'))
    ap.add_argument('--so', default=None,
                    help='grupos: openfusion,pontes,paginas (padrão: todos; em parar com --pagina, só paginas)')
    ap.add_argument('--pagina', action='append', help='PASTA:PORTA (subir) ou [PASTA:]PORTA (parar, conferir)')
    ap.add_argument('--max-age', type=int, default=None,
                    help='subir: repassado ao servidor.py (0 = sempre revalidar; padrão do servidor: 1 ano)')
    a = ap.parse_args()
    if a.so is None:
        a.so = 'paginas' if (a.acao == 'parar' and a.pagina) else ','.join(GRUPOS)
    grupos = [g.strip() for g in a.so.split(',') if g.strip()]
    for g in grupos:
        if g not in GRUPOS:
            sys.exit('grupo desconhecido: %s (use %s)' % (g, ','.join(GRUPOS)))
    if a.acao == 'subir':
        return subir(grupos, ler_paginas(a.pagina, exige_pasta=True), a.max_age)
    if a.acao == 'parar':
        return parar(grupos, [p for _, p in ler_paginas(a.pagina, exige_pasta=False)])
    return conferir(grupos, ler_paginas(a.pagina, exige_pasta=False))


if __name__ == '__main__':
    sys.exit(main())
