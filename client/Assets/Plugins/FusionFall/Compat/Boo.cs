// Runtime mínimo do Boo para os 7 scripts UnityScript (Standard Assets) do jogo.
// O UnityScript foi removido do Unity; estes scripts saíram em C# do decompilador e
// só usam RuntimeServices.SetProperty (atribuição dinâmica de propriedade).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Boo.Lang
{
    // Corrotinas do UnityScript: o compilador do Boo gera um GenericGenerator com um
    // enumerador que avança por estados. Yield é público porque o código chama
    // ((GenericGeneratorEnumerator<object>)this).Yield(...).
    [Serializable]
    public abstract class GenericGenerator<T> : IEnumerable<T>
    {
        public abstract IEnumerator<T> GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    [Serializable]
    public abstract class GenericGeneratorEnumerator<T> : IEnumerator<T>
    {
        public T _current;
        public int _state;

        public T Current => _current;
        object IEnumerator.Current => _current;
        public abstract bool MoveNext();
        public void Reset() => throw new NotSupportedException();
        public virtual void Dispose() { }

        public bool Yield(int estado, T valor) { _state = estado; _current = valor; return true; }
        public bool YieldDefault(int estado) { _state = estado; _current = default; return true; }
    }
}

namespace Boo.Lang.Runtime
{
    public static class RuntimeServices
    {
        public static object SetProperty(object alvo, string nome, object valor)
        {
            if (alvo == null) return valor;
            Type t = alvo.GetType();
            PropertyInfo p = t.GetProperty(nome, BindingFlags.Instance | BindingFlags.Public);
            if (p != null) { p.SetValue(alvo, valor); return valor; }
            FieldInfo f = t.GetField(nome, BindingFlags.Instance | BindingFlags.Public);
            if (f != null) { f.SetValue(alvo, valor); return valor; }
            throw new MissingMemberException(t.Name, nome);
        }
    }
}
