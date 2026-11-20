// Põe (ou tira) filtro anisotrópico nas texturas de camada (_Splat0..3) vistas no último censo. Só teste: VALOR 16 liga, 1 volta.
((VALOR) => {
  const F = window.__ff; const gl = F.gl; const ext = gl.getExtension('EXT_texture_filter_anisotropic'); if (!ext) return 'sem extensão';
  const ids = new Set(); for (const r of window.__ffCenso.regs) if (r.terreno) for (const s of ['_Splat0', '_Splat1', '_Splat2', '_Splat3']) if (r.tex[s]) ids.add(r.tex[s]);
  const at = gl.getParameter(gl.ACTIVE_TEXTURE); gl.activeTexture(gl.TEXTURE0); const t0 = gl.getParameter(gl.TEXTURE_BINDING_2D);
  for (const i of ids) { gl.bindTexture(gl.TEXTURE_2D, F.objs.get(i)); gl.texParameterf(gl.TEXTURE_2D, ext.TEXTURE_MAX_ANISOTROPY_EXT, VALOR); }
  gl.bindTexture(gl.TEXTURE_2D, t0); gl.activeTexture(at);
  return 'aniso ' + VALOR + ' em ' + ids.size + ' texturas';
})
