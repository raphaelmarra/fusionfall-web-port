// Transporte WebSocket do cliente FusionFall no build Web (substitui o TcpClient do csSocket).
// Regra de endereço (ambiente local): mesma máquina da página, porta TCP do OpenFusion + 100,
// onde a ponte websockify escuta (23100 -> 23200, 23101 -> 23201).
var FFWebSocket = {
  $FFWS: { conexoes: {}, proximo: 1 },

  FFWS_Abre: function (portaTcp) {
    var id = FFWS.proximo++;
    var protocolo = location.protocol === "https:" ? "wss://" : "ws://";
    var mapa = (typeof window !== "undefined" && window.ffPortas) || null;   // página do servidor internacional
    var porta = mapa && mapa[portaTcp] ? mapa[portaTcp] : portaTcp + 100;
    var url = protocolo + location.hostname + ":" + porta + "/";
    var c = { ws: new WebSocket(url, ["binary"]), fila: [], pendentes: [], bytes: 0, estado: 0 };
    c.ws.binaryType = "arraybuffer";
    c.ws.onopen = function () { c.estado = 1; for (var i = 0; i < c.pendentes.length; i++) c.ws.send(c.pendentes[i]); c.pendentes = []; };
    c.ws.onmessage = function (ev) { var b = new Uint8Array(ev.data); c.fila.push(b); c.bytes += b.length; };
    c.ws.onclose = function () { c.estado = 2; };
    c.ws.onerror = function () { c.estado = 3; };
    FFWS.conexoes[id] = c;
    console.log("[FFWS] abrindo " + url);
    return id;
  },

  FFWS_Envia: function (id, ptr, n) {
    var c = FFWS.conexoes[id]; if (!c) return 0;
    // O endereço chega como int32 com sinal. Com o heap acima de 2 GB ele fica negativo, e slice() com início negativo
    // conta do fim do heap: copiava bytes de outro lugar, o servidor lia um tamanho errado e fechava a conexão
    // («Network Close», tests/bench/2026-11-19-ponteiro). >>> 0 devolve o endereço sem sinal.
    ptr >>>= 0;
    var dados = HEAPU8.slice(ptr, ptr + n);   // um pacote inteiro por mensagem
    if (c.estado === 0) c.pendentes.push(dados); else if (c.estado === 1) c.ws.send(dados); else return 0;
    return n;
  },

  FFWS_Disponivel: function (id) { var c = FFWS.conexoes[id]; return c ? c.bytes : 0; },

  FFWS_Le: function (id, ptr, max) {
    var c = FFWS.conexoes[id]; if (!c) return 0;
    ptr >>>= 0;   // mesmo motivo do FFWS_Envia
    var lidos = 0;
    while (c.fila.length > 0 && lidos < max) {
      var b = c.fila[0], n = Math.min(b.length, max - lidos);
      HEAPU8.set(b.subarray(0, n), ptr + lidos);
      lidos += n; c.bytes -= n;
      if (n === b.length) c.fila.shift(); else c.fila[0] = b.subarray(n);
    }
    return lidos;
  },

  FFWS_Estado: function (id) { var c = FFWS.conexoes[id]; return c ? c.estado : 3; },

  FFWS_Fecha: function (id) { var c = FFWS.conexoes[id]; if (c) { try { c.ws.close(); } catch (e) {} delete FFWS.conexoes[id]; } }
};
autoAddDeps(FFWebSocket, "$FFWS");
mergeInto(LibraryManager.library, FFWebSocket);
