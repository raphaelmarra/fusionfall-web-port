#!/usr/bin/env python3
"""Servidor HTTP/1.1 dos builds WebGL do FusionFall (pacote L02). Só biblioteca padrão.

Uso:
    python3 -I tools/infra/servidor.py --pasta derived/webgl-login --porta 23310

- Entrega gzip (`Content-Encoding: gzip`) quando o navegador aceita. Cada arquivo é comprimido
  uma vez e guardado em `--cache` (fora do build); os arquivos do build nunca são escritos.
  Arquivo que não ganha com gzip (razão acima de `--razao`) sai sem compressão.
- ETag por tamanho e mtime (a variante gzip tem sufixo `-gz`), 304 com If-None-Match
  ou If-Modified-Since, `Vary: Accept-Encoding`, Range simples (um intervalo, sem gzip).
- Cache-Control: `no-cache` para páginas e arquivos de configuração (.html, .php, .json, .txt);
  `public, max-age=N` para o resto (`--max-age`; 0 vira `no-cache`).
  Atenção: os nomes do build não têm hash (B16). Com max-age longo, o navegador não pede
  de novo um arquivo regravado no mesmo nome até o prazo vencer.
"""
import argparse
import email.utils
import gzip
import hashlib
import http.server
import os
import posixpath
import re
import signal
import sys
import threading
import time
import urllib.parse

TIPOS = {
    '.html': 'text/html; charset=utf-8',
    '.htm': 'text/html; charset=utf-8',
    '.js': 'text/javascript; charset=utf-8',
    '.mjs': 'text/javascript; charset=utf-8',
    '.css': 'text/css; charset=utf-8',
    '.json': 'application/json',
    '.wasm': 'application/wasm',
    '.data': 'application/octet-stream',
    '.unity3d': 'application/octet-stream',
    '.resourcefile': 'application/octet-stream',
    '.bundle': 'application/octet-stream',
    '.php': 'text/plain; charset=utf-8',
    '.txt': 'text/plain; charset=utf-8',
    '.manifest': 'text/plain; charset=utf-8',
    '.xml': 'application/xml',
    '.png': 'image/png',
    '.jpg': 'image/jpeg',
    '.jpeg': 'image/jpeg',
    '.gif': 'image/gif',
    '.ico': 'image/x-icon',
    '.svg': 'image/svg+xml',
    '.mp3': 'audio/mpeg',
    '.ogg': 'audio/ogg',
    '.wav': 'audio/wav',
    '.mp4': 'video/mp4',
    '.ttf': 'font/ttf',
    '.woff': 'font/woff',
    '.woff2': 'font/woff2',
}
TIPO_PADRAO = 'application/octet-stream'  # bundles sem extensão e tudo que não está na tabela
SEM_CACHE = {'.html', '.htm', '.php', '.json', '.txt'}
BLOCO = 1 << 20


def aceita_gzip(valor):
    """Lê Accept-Encoding: gzip (ou x-gzip) com q > 0, ou * com q > 0 sem gzip citado."""
    if not valor:
        return False
    q_gzip = q_tudo = None
    for parte in valor.split(','):
        itens = parte.strip().split(';')
        nome = itens[0].strip().lower()
        q = 1.0
        for p in itens[1:]:
            p = p.strip().lower()
            if p.startswith('q='):
                try:
                    q = float(p[2:])
                except ValueError:
                    q = 0.0
        if nome in ('gzip', 'x-gzip'):
            q_gzip = q
        elif nome == '*':
            q_tudo = q
    if q_gzip is not None:
        return q_gzip > 0
    return q_tudo is not None and q_tudo > 0


def intervalo(valor, tamanho):
    """Range de um só intervalo. Devolve (ini, fim), 'ignorar' (sai 200) ou 'invalido' (sai 416)."""
    m = re.fullmatch(r'\s*bytes\s*=\s*(\d*)\s*-\s*(\d*)\s*', valor)
    if not m or (m[1] == '' and m[2] == ''):
        return 'ignorar'  # vários intervalos ou sintaxe que não tratamos: arquivo inteiro
    if m[1] == '':
        n = int(m[2])
        if n == 0 or tamanho == 0:
            return 'invalido'
        return (max(0, tamanho - n), tamanho - 1)
    ini = int(m[1])
    if m[2] and int(m[2]) < ini:
        return 'ignorar'  # fim antes do início: sintaxe inválida, arquivo inteiro
    if ini >= tamanho:
        return 'invalido'
    fim = int(m[2]) if m[2] else tamanho - 1
    return (ini, min(fim, tamanho - 1))


class CacheGzip:
    """Cópia gzip de cada arquivo, em disco, fora do build. Chave: caminho + tamanho + mtime_ns."""

    def __init__(self, pasta_cache, raiz, nivel, razao, minimo):
        self.pasta = os.path.join(pasta_cache, hashlib.sha1(raiz.encode()).hexdigest()[:12])
        self.nivel, self.razao, self.minimo = nivel, razao, minimo
        self.memo = {}
        self.travas = {}
        self.trava = threading.Lock()
        os.makedirs(self.pasta, exist_ok=True)
        with open(os.path.join(self.pasta, 'ORIGEM.txt'), 'w') as f:
            f.write(raiz + '\n')

    def _trava(self, rel):
        with self.trava:
            return self.travas.setdefault(rel, threading.Lock())

    def obter(self, caminho, rel, st):
        """Caminho do .gz, ou None quando o arquivo sai sem compressão."""
        if st.st_size < self.minimo:
            return None
        # O .gz é um só por caminho: outra versão do arquivo (troca de pasta, volta de versão) o sobrescreve.
        # Por isso a memória só vale se a assinatura gravada ao lado do .gz ainda é desta versão
        # (defeito de 2026-11-18: a volta do manifesto antigo serviu o .gz do manifesto novo).
        chave = (rel, st.st_size, st.st_mtime_ns)
        destino = os.path.join(self.pasta, rel + '.gz')
        sig = destino + '.sig'
        assinatura = '%d %d' % (st.st_size, st.st_mtime_ns)
        if chave in self.memo and self._ler_sig(sig, assinatura, destino) != 'refazer':
            return self.memo[chave]
        with self._trava(rel):
            if chave in self.memo and self._ler_sig(sig, assinatura, destino) != 'refazer':
                return self.memo[chave]
            resultado = self._ler_sig(sig, assinatura, destino)
            if resultado == 'refazer':
                resultado = self._comprimir(caminho, st, destino, sig, assinatura)
            self.memo[chave] = resultado
            return resultado

    @staticmethod
    def _ler_sig(sig, assinatura, destino):
        try:
            with open(sig) as f:
                campos = f.read().split()
        except OSError:
            return 'refazer'
        if ' '.join(campos[:2]) != assinatura:
            return 'refazer'
        if campos[2:3] == ['identidade']:
            return None
        if campos[2:3] == ['gz'] and len(campos) > 3:
            try:
                if os.path.getsize(destino) == int(campos[3]):
                    return destino
            except OSError:
                pass
        return 'refazer'

    def _comprimir(self, caminho, st, destino, sig, assinatura):
        os.makedirs(os.path.dirname(destino), exist_ok=True)
        tmp = '%s.tmp%d-%d' % (destino, os.getpid(), threading.get_ident())
        inicio = time.time()
        with open(caminho, 'rb') as orig, open(tmp, 'wb') as saida:
            with gzip.GzipFile(filename='', mode='wb', fileobj=saida, compresslevel=self.nivel, mtime=0) as gz:
                while True:
                    bloco = orig.read(BLOCO)
                    if not bloco:
                        break
                    gz.write(bloco)
        tam = os.path.getsize(tmp)
        st2 = os.stat(caminho)
        if (st2.st_size, st2.st_mtime_ns) != (st.st_size, st.st_mtime_ns):
            os.remove(tmp)  # o arquivo mudou durante a compressão: sai sem gzip desta vez
            return None
        vale = tam <= self.razao * st.st_size
        if vale:
            os.replace(tmp, destino)
            texto = '%s gz %d\n' % (assinatura, tam)
        else:
            os.remove(tmp)
            texto = '%s identidade %d\n' % (assinatura, tam)
        with open(sig + '.tmp', 'w') as f:
            f.write(texto)
        os.replace(sig + '.tmp', sig)
        log('gzip %s %d -> %d (%.2f) %s em %.2fs' % (
            caminho, st.st_size, tam, tam / max(1, st.st_size), 'guardado' if vale else 'sem ganho',
            time.time() - inicio))
        return destino if vale else None


def log(texto):
    sys.stderr.write('[%s] %s\n' % (time.strftime('%Y-%m-%d %H:%M:%S'), texto))
    sys.stderr.flush()


class Manipulador(http.server.BaseHTTPRequestHandler):
    protocol_version = 'HTTP/1.1'
    server_version = 'FusionFall-infra/1'
    timeout = 120
    raiz = None
    cache = None
    max_age = 0

    def version_string(self):
        return self.server_version

    def log_request(self, code='-', size='-'):
        pass  # o registro sai em _registrar, com bytes e codificação

    def log_message(self, formato, *args):
        log('%s %s' % (self.address_string(), formato % args))

    def _registrar(self, status, enviados, codificacao):
        log('%s "%s" %d %s %d ae="%s"' % (
            self.address_string(), self.requestline, status, codificacao, enviados,
            self.headers.get('Accept-Encoding', '')))

    def do_GET(self):
        self._servir(corpo=True)

    def do_HEAD(self):
        self._servir(corpo=False)

    def _vazio(self, status, extras=(), corpo=True):
        texto = ('%d %s\n' % (status, self.responses.get(status, ('',))[0])).encode()
        self.send_response(status)
        self.send_header('Content-Type', 'text/plain; charset=utf-8')
        self.send_header('Cache-Control', 'no-cache')
        for k, v in extras:
            self.send_header(k, v)
        self.send_header('Content-Length', str(len(texto)))
        self.end_headers()
        if corpo:
            self.wfile.write(texto)
        self._registrar(status, len(texto) if corpo else 0, '-')

    def _resolver(self):
        """Caminho absoluto dentro da raiz, ou None."""
        partes = urllib.parse.urlsplit(self.path)
        rel = urllib.parse.unquote(partes.path)
        if '\x00' in rel or '\\' in rel:
            return None, None, partes
        if any(p == '..' for p in rel.split('/')):
            return None, None, partes
        rel = posixpath.normpath('/' + rel.lstrip('/')).lstrip('/')
        alvo = os.path.realpath(os.path.join(self.raiz, rel))
        if alvo != self.raiz and not alvo.startswith(self.raiz + os.sep):
            return None, None, partes
        return alvo, rel, partes

    def _servir(self, corpo):
        alvo, rel, partes = self._resolver()
        if alvo is None:
            return self._vazio(404, corpo=corpo)
        if os.path.isdir(alvo):
            if not partes.path.endswith('/'):
                destino = partes.path + '/' + ('?' + partes.query if partes.query else '')
                return self._vazio(301, [('Location', destino)], corpo)
            alvo = os.path.join(alvo, 'index.html')
            rel = posixpath.join(rel, 'index.html') if rel not in ('', '.') else 'index.html'
            if not os.path.isfile(alvo):
                return self._vazio(404, corpo=corpo)
        elif not os.path.isfile(alvo):
            return self._vazio(404, corpo=corpo)
        try:
            self._arquivo(alvo, rel, corpo)
        except (BrokenPipeError, ConnectionResetError, TimeoutError):
            self.close_connection = True

    def _arquivo(self, alvo, rel, corpo):
        st = os.stat(alvo)
        ext = os.path.splitext(alvo)[1].lower()
        tipo = TIPOS.get(ext, TIPO_PADRAO)
        controle = 'no-cache' if (ext in SEM_CACHE or self.max_age <= 0) else 'public, max-age=%d' % self.max_age
        etag_id = '"%x-%x"' % (st.st_size, st.st_mtime_ns)
        modificado = email.utils.formatdate(st.st_mtime, usegmt=True)
        pedido_range = self.headers.get('Range')
        if pedido_range and self.headers.get('If-Range') and self.headers.get('If-Range').strip() != etag_id:
            pedido_range = None  # If-Range não confere: arquivo inteiro

        gz = None
        if not pedido_range and aceita_gzip(self.headers.get('Accept-Encoding')):
            gz = self.cache.obter(alvo, rel, st)
        etag = etag_id[:-1] + '-gz"' if gz else etag_id
        comuns = [('Content-Type', tipo), ('Last-Modified', modificado), ('ETag', etag),
                  ('Cache-Control', controle), ('Vary', 'Accept-Encoding')]

        if self._nao_mudou(etag, st):
            self.send_response(304)
            for k, v in comuns:
                if k != 'Content-Type':
                    self.send_header(k, v)
            self.end_headers()
            return self._registrar(304, 0, 'gzip' if gz else 'identidade')

        if gz:
            with open(gz, 'rb') as f:
                tam = os.fstat(f.fileno()).st_size
                self.send_response(200)
                for k, v in comuns:
                    self.send_header(k, v)
                self.send_header('Content-Encoding', 'gzip')
                self.send_header('Content-Length', str(tam))
                self.end_headers()
                enviados = self._enviar(f, 0, tam) if corpo else 0
            return self._registrar(200, enviados, 'gzip')

        status, ini, n = 200, 0, st.st_size
        extras = [('Accept-Ranges', 'bytes')]
        if pedido_range:
            r = intervalo(pedido_range, st.st_size)
            if r == 'invalido':
                return self._vazio(416, [('Content-Range', 'bytes */%d' % st.st_size)], corpo)
            if r != 'ignorar':
                status, ini, n = 206, r[0], r[1] - r[0] + 1
                extras.append(('Content-Range', 'bytes %d-%d/%d' % (r[0], r[1], st.st_size)))
        with open(alvo, 'rb') as f:
            self.send_response(status)
            for k, v in comuns + extras:
                self.send_header(k, v)
            self.send_header('Content-Length', str(n))
            self.end_headers()
            enviados = self._enviar(f, ini, n) if corpo else 0
        self._registrar(status, enviados, 'identidade')

    def _nao_mudou(self, etag, st):
        inm = self.headers.get('If-None-Match')
        if inm is not None:
            if inm.strip() == '*':
                return True
            pedidos = [e.strip() for e in inm.split(',')]
            return any((e[2:] if e.startswith('W/') else e) == etag for e in pedidos)
        ims = self.headers.get('If-Modified-Since')
        if ims:
            try:
                data = email.utils.parsedate_to_datetime(ims)
                return int(st.st_mtime) <= int(data.timestamp())
            except (TypeError, ValueError, IndexError, OverflowError):
                return False
        return False

    def _enviar(self, f, ini, n):
        if n == 0:
            return 0
        self.wfile.flush()
        return self.connection.sendfile(f, ini, n)


class Servidor(http.server.ThreadingHTTPServer):
    daemon_threads = True
    allow_reuse_address = True
    allow_reuse_port = False  # nunca dividir a porta com outro processo


def main():
    ap = argparse.ArgumentParser(description=__doc__.split('\n')[0])
    ap.add_argument('--pasta', required=True, help='pasta do build servida')
    ap.add_argument('--porta', type=int, required=True)
    ap.add_argument('--host', default='127.0.0.1')
    ap.add_argument('--cache', default=None, help='pasta do cache gzip (padrão: run/infra/cache-gzip)')
    # Padrão 0 (no-cache + ETag) até o U09 pôr versão nos nomes do build (B16); um arquivo igual custa só um 304.
    ap.add_argument('--max-age', type=int, default=0, help='segundos de cache dos arquivos que não são página nem configuração')
    ap.add_argument('--nivel', type=int, default=6, help='nível do gzip')
    ap.add_argument('--razao', type=float, default=0.9, help='só usa gzip se comprimido <= razão x original')
    ap.add_argument('--minimo', type=int, default=256, help='arquivos menores saem sem gzip')
    a = ap.parse_args()

    projeto = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
    raiz = os.path.realpath(a.pasta)
    if not os.path.isdir(raiz):
        sys.exit('pasta não existe: %s' % raiz)
    cache = os.path.realpath(a.cache or os.path.join(projeto, 'run', 'infra', 'cache-gzip'))
    if cache == raiz or cache.startswith(raiz + os.sep):
        sys.exit('o cache não pode ficar dentro do build: %s' % cache)

    Manipulador.raiz = raiz
    Manipulador.max_age = a.max_age
    Manipulador.cache = CacheGzip(cache, raiz, a.nivel, a.razao, a.minimo)
    srv = Servidor((a.host, a.porta), Manipulador)

    def _sair(*_):
        raise KeyboardInterrupt
    signal.signal(signal.SIGTERM, _sair)
    log('servindo %s em http://%s:%d/ (cache %s, max-age %d, pid %d)' % (
        raiz, a.host, a.porta, Manipulador.cache.pasta, a.max_age, os.getpid()))
    try:
        srv.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        srv.server_close()
        log('parado')


if __name__ == '__main__':
    main()
