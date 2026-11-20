// Troca o filtro de texturas de controle escolhidas pela média (a do alfa original) para ponto, ou volta ao bilinear.
// ARG: {"media":[r,g,b,a], "tol":1.5, "modo":"ponto"|"volta"}. Só teste.
((ARG) => {
  const F = window.__ff; const gl = F.gl; const ids = new Set();
  for (const r of window.__ffCenso.regs) if (r.terreno && r.tex._Control) ids.add(r.tex._Control);
  const escolhidas = [];
  for (const i of ids) { const m = F.amostra(F.objs.get(i), 0).media; if (m.every((x, k) => Math.abs(x - ARG.media[k]) <= ARG.tol)) escolhidas.push([i, m]); }
  const at = gl.getParameter(gl.ACTIVE_TEXTURE); gl.activeTexture(gl.TEXTURE0); const t0 = gl.getParameter(gl.TEXTURE_BINDING_2D);
  for (const [i] of escolhidas) {
    gl.bindTexture(gl.TEXTURE_2D, F.objs.get(i));
    if (ARG.modo === 'ponto') { gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.NEAREST_MIPMAP_NEAREST); gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER, gl.NEAREST); }
    else { gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_NEAREST); gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER, gl.LINEAR); }
  }
  gl.bindTexture(gl.TEXTURE_2D, t0); gl.activeTexture(at);
  return { modo: ARG.modo, controles: ids.size, escolhidas };
})
