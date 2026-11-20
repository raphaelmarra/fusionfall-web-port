// Censo de 2 imagens: desenhos de terreno (programa com _Control e _Splat0) agrupados por FBO, viewport, programa,
// textura de controle e blend; candidatos a basemap = desenhos sem _Control que usam o buffer de índices do terreno.
(async () => {
  const F = window.__ff; const gl = F.gl; const regs = []; const erros = [];
  const reg = (f, a) => {
    const p = gl.getParameter(gl.CURRENT_PROGRAM); if (!p) return; const i = F.info(p);
    const r = { prog: F.id(p), fb: F.id(gl.getParameter(gl.DRAW_FRAMEBUFFER_BINDING)), vp: Array.from(gl.getParameter(gl.VIEWPORT)).join('x'), eb: F.id(gl.getParameter(gl.ELEMENT_ARRAY_BUFFER_BINDING)), n: F.contagem(f, a), terreno: i.terreno };
    if (i.terreno) {
      r.blend = gl.isEnabled(gl.BLEND) ? gl.getParameter(gl.BLEND_SRC_RGB) + '/' + gl.getParameter(gl.BLEND_DST_RGB) : 'off';
      r.zw = gl.getParameter(gl.DEPTH_WRITEMASK); r.zt = gl.isEnabled(gl.DEPTH_TEST) ? gl.getParameter(gl.DEPTH_FUNC) : 'off';
      r.tex = {}; for (const s of ['_Control', '_Splat0', '_Splat1', '_Splat2', '_Splat3', '_LightMap']) if (i.loc[s]) r.tex[s] = F.id(F.tex2d(gl.getUniform(p, i.loc[s])));
      r.st = []; for (const s of ['_Splat0_ST', '_Splat1_ST', '_Splat2_ST', '_Splat3_ST']) r.st.push(i.loc[s] ? Array.from(gl.getUniform(p, i.loc[s])).map((x) => +x.toFixed(2)).join(',') : '-');
    }
    regs.push(r);
  };
  const O = {};
  for (const f of F.DRAWS) { O[f] = gl[f]; gl[f] = function (...a) { try { reg(f, a); } catch (e) { erros.push(String(e)); } return O[f].apply(this, a); }; }
  let quadros = 0;
  await new Promise((ok) => { const g = () => { if (++quadros >= 3) ok(); else requestAnimationFrame(g); }; requestAnimationFrame(g); });
  for (const f of F.DRAWS) delete gl[f];
  const grupos = {}; const ebT = new Set(); const progsT = {};
  for (const r of regs) if (r.terreno) {
    ebT.add(r.eb);
    const k = [r.fb, r.vp, r.prog, r.tex._Control, r.blend].join(' ');
    const g = grupos[k] || (grupos[k] = { fb: r.fb, vp: r.vp, prog: r.prog, control: r.tex._Control, blend: r.blend, zw: r.zw, zt: r.zt, desenhos: 0, indices: 0, splats: {}, st: {}, lm: {}, eb: {} });
    g.desenhos++; g.indices += r.n;
    const sp = [r.tex._Splat0, r.tex._Splat1, r.tex._Splat2, r.tex._Splat3].join(','); g.splats[sp] = (g.splats[sp] || 0) + 1;
    const st = r.st.join(' | '); g.st[st] = (g.st[st] || 0) + 1; g.lm[r.tex._LightMap] = (g.lm[r.tex._LightMap] || 0) + 1; g.eb[r.eb] = (g.eb[r.eb] || 0) + 1;
  }
  for (const r of regs) if (r.terreno && !progsT[r.prog]) { const p = F.objs.get(r.prog); progsT[r.prog] = F.info(p).nomes.join(','); }
  const base = {};
  for (const r of regs) if (!r.terreno && ebT.has(r.eb)) { const p = F.objs.get(r.prog); const k = r.fb + ' ' + r.vp + ' prog' + r.prog + ' ' + F.info(p).assinatura.slice(0, 160); base[k] = (base[k] || 0) + 1; }
  const porFb = {}; for (const r of regs) { const k = r.fb + ' ' + r.vp; porFb[k] = (porFb[k] || 0) + 1; }
  window.__ffCenso = { regs, grupos };
  return { quadros: quadros - 1, desenhos: regs.length, terreno: regs.filter((r) => r.terreno).length, porFb, grupos: Object.values(grupos), programasTerreno: progsT, basemapCandidatos: base, erros: erros.slice(0, 5) };
})()
