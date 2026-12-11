using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;

namespace PlayFab.InteropWrapper.Shared
{
    internal sealed class InteropObjectPool
    {
        private readonly Dictionary<Type, Pool> pools = new Dictionary<Type, Pool>();
        private readonly object[] ctorParamList0Element = new object[0];
        private readonly object[] ctorParamList1Element = new object[1];
        private readonly object[] ctorParamList2Element = new object[2];

        internal void AddEntry<T>(int maxLimit, Type[] ctorTypes)
        {
            Type t = typeof(T);
            ConstructorInfo ctor = t.GetConstructor(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, ctorTypes, null);
            if (ctor != null)
            {
                this.pools[t] = new Pool(maxLimit, ctor);
            }
            else
            {
                Debug.WriteLine(string.Format("Failed to get constructor for type {0}!\n", t));
                if (Debugger.IsAttached)
                {
                    Debugger.Break();
                }
            }
        }

        internal T Retrieve<T>()
        {
            return this.Retrieve<T>(this.ctorParamList0Element);
        }

        internal T Retrieve<T>(object param)
        {
            this.ctorParamList1Element[0] = param;
            return this.Retrieve<T>(this.ctorParamList1Element);
        }

        internal T Retrieve<T>(object param0, object param1)
        {
            this.ctorParamList2Element[0] = param0;
            this.ctorParamList2Element[1] = param1;
            return this.Retrieve<T>(this.ctorParamList2Element);
        }

        internal T Retrieve<T>(object[] ctorParams)
        {
            object result = null;
            if (this.pools.TryGetValue(typeof(T), out Pool pool))
            {
                int ct = pool.Objects.Count;
                if (ct > 0)
                {
                    result = pool.Objects[ct - 1];
                    pool.Objects.RemoveAt(ct - 1);
                    pool.Ctor.Invoke(result, ctorParams);
                }
                else
                {
                    result = pool.Ctor.Invoke(ctorParams);
                }
            }
            else
            {
                Debug.WriteLine("Need to add type with AddEntry first!\n");
                if (Debugger.IsAttached)
                {
                    Debugger.Break();
                }
            }

            return (T)result;
        }

        internal List<T> RetrieveList<T>()
        {
            List<object> pooled = this.pools[typeof(List<T>)].Objects;
            int ct = pooled.Count;
            if (ct == 0)
            {
                return new List<T>();
            }

            List<T> list = (List<T>)pooled[ct - 1];
            pooled.RemoveAt(ct - 1);
            list.Clear();
            return list;
        }

        internal void Return(object o)
        {
            if (this.pools.TryGetValue(o.GetType(), out Pool pool) && pool.Objects.Count < pool.Limit)
            {
                pool.Objects.Add(o);
            }
        }

        private sealed class Pool
        {
            internal Pool(int limit, ConstructorInfo ctor)
            {
                this.Limit = limit;
                this.Ctor = ctor;
            }

            internal int Limit { get; }

            internal ConstructorInfo Ctor { get; }

            internal List<object> Objects { get; } = new List<object>();
        }
    }
}
