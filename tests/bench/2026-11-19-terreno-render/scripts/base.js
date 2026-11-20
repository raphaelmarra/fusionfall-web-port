// Utilitários persistentes na página (ids estáveis e amostragem de textura). Idempotente.
(() => {
  const c = document.querySelector('#unity-canvas') || document.querySelector('canvas');
  const gl = c.getContext('webgl2');
  if (window.__ff) return 'base já instalada';
  const m = new WeakMap(); let n = 1; const objs = new Map();
  const id = (o) => { if (!o) return 0; let v = m.get(o); if (!v) { v = n++; m.set(o, v); objs.set(v, o); } return v; };
  const pinfo = new Map();
  const NOMES = ['_Control', '_Splat0', '_Splat1', '_Splat2', '_Splat3', '_LightMap', '_MainTex', '_Splat0_ST', '_Splat1_ST', '_Splat2_ST', '_Splat3_ST', '_MainTex_ST', '_BaseMap'];
  const info = (p) => {
    let i = pinfo.get(p); if (i) return i;
    const k = gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS); const nomes = [];
    for (let j = 0; j < k; j++) nomes.push(gl.getActiveUniform(p, j).name);
    const loc = {}; for (const u of NOMES) { const l = gl.getUniformLocation(p, u); if (l) loc[u] = l; }
    i = { nomes, loc, terreno: !!loc._Control && !!loc._Splat0, assinatura: nomes.slice().sort().join('|').slice(0, 240) };
    pinfo.set(p, i); return i;
  };
  const tex2d = (unit) => { const prev = gl.getParameter(gl.ACTIVE_TEXTURE); gl.activeTexture(gl.TEXTURE0 + unit); const t = gl.getParameter(gl.TEXTURE_BINDING_2D); gl.activeTexture(prev); return t; };
  // amostragem: desenha a textura num FBO próprio 64x64 e lê os pixels; salva e restaura o estado tocado.
  const vs = '#version 300 es\nout vec2 uv; void main(){ vec2 p = vec2(float((gl_VertexID<<1)&2), float(gl_VertexID&2)); uv = p; gl_Position = vec4(p*2.0-1.0,0.0,1.0); }';
  const fs = '#version 300 es\nprecision highp float; uniform sampler2D t; uniform float lod; in vec2 uv; out vec4 o; void main(){ o = textureLod(t, uv, lod); }';
  const sh = (tp, src) => { const s = gl.createShader(tp); gl.shaderSource(s, src); gl.compileShader(s); if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw new Error(gl.getShaderInfoLog(s)); return s; };
  const pr = gl.createProgram(); gl.attachShader(pr, sh(gl.VERTEX_SHADER, vs)); gl.attachShader(pr, sh(gl.FRAGMENT_SHADER, fs)); gl.linkProgram(pr);
  const uT = gl.getUniformLocation(pr, 't'), uL = gl.getUniformLocation(pr, 'lod');
  const N = 64; const vao = gl.createVertexArray(); const fbo = gl.createFramebuffer();
  const salvaUnidade0 = () => { const at = gl.getParameter(gl.ACTIVE_TEXTURE); gl.activeTexture(gl.TEXTURE0); const r = { at, t: gl.getParameter(gl.TEXTURE_BINDING_2D), s: gl.getParameter(gl.SAMPLER_BINDING) }; return r; };
  const restauraUnidade0 = (r) => { gl.activeTexture(gl.TEXTURE0); gl.bindTexture(gl.TEXTURE_2D, r.t); gl.bindSampler(0, r.s); gl.activeTexture(r.at); };
  let rt = null;
  const amostra = (tex, lod = 0) => {
    const u0 = salvaUnidade0();
    const s = { fbD: gl.getParameter(gl.DRAW_FRAMEBUFFER_BINDING), fbR: gl.getParameter(gl.READ_FRAMEBUFFER_BINDING), vp: gl.getParameter(gl.VIEWPORT), prog: gl.getParameter(gl.CURRENT_PROGRAM), vao: gl.getParameter(gl.VERTEX_ARRAY_BINDING), cm: gl.getParameter(gl.COLOR_WRITEMASK), pbo: gl.getParameter(gl.PIXEL_PACK_BUFFER_BINDING) };
    const en = {}; for (const k of ['BLEND', 'DEPTH_TEST', 'SCISSOR_TEST', 'CULL_FACE', 'STENCIL_TEST', 'RASTERIZER_DISCARD', 'POLYGON_OFFSET_FILL', 'SAMPLE_ALPHA_TO_COVERAGE']) { en[k] = gl.isEnabled(gl[k]); gl.disable(gl[k]); }
    try {
      gl.activeTexture(gl.TEXTURE0);
      if (!rt) { rt = gl.createTexture(); gl.bindTexture(gl.TEXTURE_2D, rt); gl.texStorage2D(gl.TEXTURE_2D, 1, gl.RGBA8, N, N); gl.bindFramebuffer(gl.FRAMEBUFFER, fbo); gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, rt, 0); }
      gl.bindFramebuffer(gl.FRAMEBUFFER, fbo); gl.viewport(0, 0, N, N); gl.colorMask(true, true, true, true);
      gl.useProgram(pr); gl.bindVertexArray(vao); gl.bindTexture(gl.TEXTURE_2D, tex); gl.bindSampler(0, null);
      gl.uniform1i(uT, 0); gl.uniform1f(uL, lod); gl.drawArrays(gl.TRIANGLES, 0, 3);
      gl.bindBuffer(gl.PIXEL_PACK_BUFFER, null);
      const px = new Uint8Array(N * N * 4); gl.readPixels(0, 0, N, N, gl.RGBA, gl.UNSIGNED_BYTE, px);
      const soma = [0, 0, 0, 0], q = [0, 0, 0, 0];
      for (let i = 0; i < px.length; i += 4) for (let k = 0; k < 4; k++) { soma[k] += px[i + k]; q[k] += px[i + k] * px[i + k]; }
      const M = N * N; const media = soma.map((x) => +(x / M).toFixed(1)); const desvio = q.map((x, k) => +Math.sqrt(Math.max(0, x / M - (soma[k] / M) ** 2)).toFixed(1));
      return { media, desvio };
    } finally {
      gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, s.fbD); gl.bindFramebuffer(gl.READ_FRAMEBUFFER, s.fbR); gl.viewport(s.vp[0], s.vp[1], s.vp[2], s.vp[3]);
      gl.useProgram(s.prog); gl.bindVertexArray(s.vao); gl.colorMask(s.cm[0], s.cm[1], s.cm[2], s.cm[3]); gl.bindBuffer(gl.PIXEL_PACK_BUFFER, s.pbo);
      for (const k in en) if (en[k]) gl.enable(gl[k]);
      restauraUnidade0(u0);
    }
  };
  const DRAWS = ['drawElements', 'drawArrays', 'drawElementsInstanced', 'drawArraysInstanced', 'drawRangeElements'];
  const contagem = (f, a) => f === 'drawArrays' || f === 'drawArraysInstanced' ? a[2] : f === 'drawRangeElements' ? a[3] : a[1];
  window.__ff = { gl, id, objs, info, tex2d, amostra, DRAWS, contagem, ganchos: null };
  return 'base instalada';
})()
