// Numa imagem: para cada desenho de terreno, o sampler ligado em cada unidade dos _Splat e do _Control, com os
// parâmetros do sampler e da textura, e o tamanho real (textureSize no mip 0) de cada textura.
(async () => {
  const F = window.__ff; const gl = F.gl; const ext = gl.getExtension('EXT_texture_filter_anisotropic');
  const ANI = ext ? ext.TEXTURE_MAX_ANISOTROPY_EXT : 0x84FE;
  const vistos = {}; const O = {};
  const pega = () => {
    const p = gl.getParameter(gl.CURRENT_PROGRAM); if (!p) return; const i = F.info(p); if (!i.terreno) return;
    const blend = gl.isEnabled(gl.BLEND); const at = gl.getParameter(gl.ACTIVE_TEXTURE);
    for (const s of ['_Control', '_Splat0', '_Splat1', '_Splat2', '_Splat3', '_LightMap']) {
      if (!i.loc[s]) continue; const un = gl.getUniform(p, i.loc[s]); gl.activeTexture(gl.TEXTURE0 + un);
      const t = gl.getParameter(gl.TEXTURE_BINDING_2D); const sm = gl.getParameter(gl.SAMPLER_BINDING);
      const k = (blend ? 'add ' : 'first ') + s + ' tex' + F.id(t) + ' smp' + F.id(sm);
      if (!vistos[k]) {
        const r = { tex: F.id(t) };
        r.texMin = gl.getTexParameter(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER); r.texMag = gl.getTexParameter(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER);
        r.texBase = gl.getTexParameter(gl.TEXTURE_2D, gl.TEXTURE_BASE_LEVEL); r.texMaxLevel = gl.getTexParameter(gl.TEXTURE_2D, gl.TEXTURE_MAX_LEVEL);
        r.texAniso = ext ? gl.getTexParameter(gl.TEXTURE_2D, ANI) : null; r.texImutavel = gl.getTexParameter(gl.TEXTURE_2D, gl.TEXTURE_IMMUTABLE_LEVELS);
        if (sm) { r.smpMin = gl.getSamplerParameter(sm, gl.TEXTURE_MIN_FILTER); r.smpMag = gl.getSamplerParameter(sm, gl.TEXTURE_MAG_FILTER); r.smpMinLod = gl.getSamplerParameter(sm, gl.TEXTURE_MIN_LOD); r.smpMaxLod = gl.getSamplerParameter(sm, gl.TEXTURE_MAX_LOD); r.smpAniso = ext ? gl.getSamplerParameter(sm, ANI) : null; }
        vistos[k] = r;
      }
    }
    gl.activeTexture(at);
  };
  for (const f of F.DRAWS) { O[f] = gl[f]; gl[f] = function (...a) { try { pega(); } catch (e) { vistos.erro = String(e); } return O[f].apply(this, a); }; }
  await new Promise((ok) => requestAnimationFrame(() => requestAnimationFrame(ok)));
  for (const f of F.DRAWS) delete gl[f];
  // tamanho real por textureSize
  if (!F.prTam) {
    const vs = '#version 300 es\nvoid main(){ vec2 p = vec2(float((gl_VertexID<<1)&2), float(gl_VertexID&2)); gl_Position = vec4(p*2.0-1.0,0.0,1.0); }';
    const fs = '#version 300 es\nprecision highp float; uniform highp sampler2D t; out vec4 o; void main(){ ivec2 s = textureSize(t, 0); o = vec4(float(s.x/256)/255.0, float(s.x%256)/255.0, float(s.y/256)/255.0, float(s.y%256)/255.0); }';
    const sh = (tp, src) => { const s = gl.createShader(tp); gl.shaderSource(s, src); gl.compileShader(s); if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw new Error(gl.getShaderInfoLog(s)); return s; };
    const pr = gl.createProgram(); gl.attachShader(pr, sh(gl.VERTEX_SHADER, vs)); gl.attachShader(pr, sh(gl.FRAGMENT_SHADER, fs)); gl.linkProgram(pr); F.prTam = pr;
  }
  const tam = (tex) => {
    const s = { fbD: gl.getParameter(gl.DRAW_FRAMEBUFFER_BINDING), fbR: gl.getParameter(gl.READ_FRAMEBUFFER_BINDING), vp: gl.getParameter(gl.VIEWPORT), prog: gl.getParameter(gl.CURRENT_PROGRAM), vao: gl.getParameter(gl.VERTEX_ARRAY_BINDING), cm: gl.getParameter(gl.COLOR_WRITEMASK), pbo: gl.getParameter(gl.PIXEL_PACK_BUFFER_BINDING), at: gl.getParameter(gl.ACTIVE_TEXTURE) };
    gl.activeTexture(gl.TEXTURE0); const t0 = gl.getParameter(gl.TEXTURE_BINDING_2D); const s0 = gl.getParameter(gl.SAMPLER_BINDING);
    const en = {}; for (const k of ['BLEND', 'DEPTH_TEST', 'SCISSOR_TEST', 'CULL_FACE', 'STENCIL_TEST', 'RASTERIZER_DISCARD']) { en[k] = gl.isEnabled(gl[k]); gl.disable(gl[k]); }
    try {
      if (!F.rtTam) { F.rtTam = gl.createTexture(); gl.bindTexture(gl.TEXTURE_2D, F.rtTam); gl.texStorage2D(gl.TEXTURE_2D, 1, gl.RGBA8, 1, 1); F.fbTam = gl.createFramebuffer(); gl.bindFramebuffer(gl.FRAMEBUFFER, F.fbTam); gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, F.rtTam, 0); F.vaoTam = gl.createVertexArray(); }
      gl.bindFramebuffer(gl.FRAMEBUFFER, F.fbTam); gl.viewport(0, 0, 1, 1); gl.colorMask(true, true, true, true); gl.useProgram(F.prTam); gl.bindVertexArray(F.vaoTam);
      gl.bindTexture(gl.TEXTURE_2D, tex); gl.bindSampler(0, null); gl.uniform1i(gl.getUniformLocation(F.prTam, 't'), 0); gl.drawArrays(gl.TRIANGLES, 0, 3);
      gl.bindBuffer(gl.PIXEL_PACK_BUFFER, null); const px = new Uint8Array(4); gl.readPixels(0, 0, 1, 1, gl.RGBA, gl.UNSIGNED_BYTE, px);
      return (px[0] * 256 + px[1]) + 'x' + (px[2] * 256 + px[3]);
    } finally {
      gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, s.fbD); gl.bindFramebuffer(gl.READ_FRAMEBUFFER, s.fbR); gl.viewport(s.vp[0], s.vp[1], s.vp[2], s.vp[3]); gl.useProgram(s.prog); gl.bindVertexArray(s.vao);
      gl.colorMask(s.cm[0], s.cm[1], s.cm[2], s.cm[3]); gl.bindBuffer(gl.PIXEL_PACK_BUFFER, s.pbo); for (const k in en) if (en[k]) gl.enable(gl[k]);
      gl.bindTexture(gl.TEXTURE_2D, t0); gl.bindSampler(0, s0); gl.activeTexture(s.at);
    }
  };
  for (const r of Object.values(vistos)) if (r && r.tex) { try { r.tamanho = tam(F.objs.get(r.tex)); } catch (e) { r.tamanho = 'erro ' + e; } }
  const sistema = Object.values(window.ffLog || {}).map((v) => String(v.texto)).filter((t) => /\[sistema\]|qualidade|Detail|quality/i.test(t)).slice(0, 5);
  return { maxAnisoGpu: ext ? gl.getParameter(ext.MAX_TEXTURE_MAX_ANISOTROPY_EXT) : 'sem extensão', vistos, sistema };
})()
