// Máquina real para o cnOption (tests/bench/2026-11-19-distancia): núcleos do navegador.
mergeInto(LibraryManager.library, {
  FFSistema_Nucleos: function () { return (typeof navigator !== "undefined" && navigator.hardwareConcurrency) || 1; },
  // memória da máquina em MB (navigator.deviceMemory em GB, com teto do navegador); 0 quando o navegador não informa
  FFSistema_MemoriaMB: function () { return (typeof navigator !== "undefined" && navigator.deviceMemory) ? Math.round(navigator.deviceMemory * 1024) : 0; }
});
