import os,re,json,sys
S=sys.argv[1]
names=json.load(open(S+'/stylenames.json'))
lower={k.lower():k for k in names}
builtin={'box','button','toggle','label','textfield','textarea','window','horizontalslider','horizontalsliderthumb','verticalslider','verticalsliderthumb','horizontalscrollbar','verticalscrollbar','scrollview'}
per={};req=set();unk={}
lit=re.compile(r'"((?:[^"\\]|\\.)*)"')
for root in ('client/Assets/Scripts/FusionFall','client/Assets/Plugins/FusionFall'):
  for fn in os.listdir(root):
    if not fn.endswith('.cs'): continue
    for i,l in enumerate(open(os.path.join(root,fn),encoding='utf-8',errors='replace'),1):
      if not re.search(r'\bGUI(Layout)?\.\w+\(|GetStyle\(|FindStyle\(|GUIStyle',l): continue
      for s in lit.findall(l):
        if s in names: per.setdefault(fn,set()).add(s); req.add(s)
        elif s.lower() in lower: per.setdefault(fn,set()).add(s+'(caixa!)'); req.add(s)
        elif s.lower() in builtin: pass
        elif re.fullmatch(r'[A-Za-z][A-Za-z0-9_]{2,}',s) and ('GetStyle' in l or re.search(r',\s*"'+re.escape(s)+r'"\s*\)',l)):
          unk.setdefault(s,[]).append(f'{fn}:{i}')
print('estilos customizados do original pedidos pelo codigo:',len(req),'de',len(names))
for fn in sorted(per,key=lambda f:-len(per[f])): print(f'{fn}\t{len(per[fn])}')
print('--- literais no ultimo argumento sem estilo no original (amostra):',len(unk))
for k,v in sorted(unk.items(),key=lambda x:-len(x[1]))[:40]: print(k,len(v),v[0])
json.dump({k:sorted(v) for k,v in per.items()},open(S+'/per_file.json','w'),indent=0)
