// Amostra o conteúdo (mip 0) de cada textura ligada aos desenhos de terreno do último censo.
(() => {
  const F = window.__ff; const C = window.__ffCenso; const vistos = {};
  for (const r of C.regs) if (r.terreno) for (const [s, t] of Object.entries(r.tex)) { const k = t; if (!vistos[k]) vistos[k] = { usos: new Set() }; vistos[k].usos.add(s); }
  const out = {};
  for (const [t, v] of Object.entries(vistos)) { try { out[t] = { usos: [...v.usos].join(','), ...F.amostra(F.objs.get(+t), 0) }; } catch (e) { out[t] = { erro: String(e) }; } }
  return out;
})()
