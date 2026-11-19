// Máquina real para o cnOption (tests/bench/2026-11-19-distancia): núcleos do navegador.
mergeInto(LibraryManager.library, {
  FFSistema_Nucleos: function () { return (typeof navigator !== "undefined" && navigator.hardwareConcurrency) || 1; }
});
