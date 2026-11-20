// Gancho persistente nos desenhos de terreno com blend (AddPass). MODO: pula | magenta | semprof | pulaprimeiro | nada.
// window.__ffTira() remove. Opcional: window.__ffSoControle = <id da textura de controle> limita ao grupo.
((MODO) => {
  const F = window.__ff; const gl = F.gl;
  if (window.__ffTira) window.__ffTira();
  let mag = window.__ffMagenta;
  if (!mag) { const u = salva(); mag = gl.createTexture(); gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D, mag); gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, 1, 1, 0, gl.RGBA, gl.UNSIGNED_BYTE, new Uint8Array([255, 0, 255, 255])); gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.NEAREST); gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER, gl.NEAREST); restaura(u); window.__ffMagenta = mag; }
  function salva() { const at = gl.getParameter(gl.ACTIVE_TEXTURE); gl.activeTexture(gl.TEXTURE0); const t = gl.getParameter(gl.TEXTURE_BINDING_2D); gl.activeTexture(at); return { at, t }; }
  function restaura(u) { gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D, u.t); gl.activeTexture(u.at); }
  const O = {}; const cont = { alvo: 0, outros: 0 };
  for (const f of F.DRAWS) {
    O[f] = gl[f];
    gl[f] = function (...a) {
      const p = gl.getParameter(gl.CURRENT_PROGRAM); const i = p && F.info(p);
      if (!i || !i.terreno) return O[f].apply(this, a);
      const blend = gl.isEnabled(gl.BLEND);
      const ctl = F.id(F.tex2d(gl.getUniform(p, i.loc._Control)));
      const ehAdd = blend && (window.__ffSoControle == null || window.__ffSoControle === ctl);
      if (MODO === 'pulaprimeiro') { if (!blend) { cont.alvo++; return; } cont.outros++; return O[f].apply(this, a); }
      if (!ehAdd) { cont.outros++; return O[f].apply(this, a); }
      cont.alvo++;
      if (MODO === 'pula') return;
      if (MODO === 'semprof') { const dt = gl.isEnabled(gl.DEPTH_TEST); gl.disable(gl.DEPTH_TEST); const r = O[f].apply(this, a); if (dt) gl.enable(gl.DEPTH_TEST); return r; }
      if (MODO === 'magenta') {
        const at = gl.getParameter(gl.ACTIVE_TEXTURE); const antes = [];
        for (const s of ['_Splat0', '_Splat1', '_Splat2', '_Splat3']) if (i.loc[s]) { const un = gl.getUniform(p, i.loc[s]); gl.activeTexture(gl.TEXTURE0 + un); antes.push([un, gl.getParameter(gl.TEXTURE_BINDING_2D)]); gl.bindTexture(gl.TEXTURE_2D, mag); }
        const r = O[f].apply(this, a);
        for (const [un, t] of antes) { gl.activeTexture(gl.TEXTURE0 + un); gl.bindTexture(gl.TEXTURE_2D, t); }
        gl.activeTexture(at); return r;
      }
      return O[f].apply(this, a);
    };
  }
  window.__ffCont = cont;
  window.__ffTira = () => { for (const f of F.DRAWS) delete gl[f]; window.__ffTira = null; return cont; };
  return 'gancho ' + MODO;
})
