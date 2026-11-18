# Spike: tangentes das rotações

Hipótese: EnsureQuaternionContinuity muda as tangentes das rotações, e por isso o P1b acusa 1733 clipes no campo i.
Passa (hipótese provada) quando: sem a chamada, 0 chaves diferentes; com a chamada, chaves diferentes além de troca de sinal.
Refuta quando: as diferenças aparecem também sem a chamada (a causa fica no SetCurve ou no GetEditorCurve).
