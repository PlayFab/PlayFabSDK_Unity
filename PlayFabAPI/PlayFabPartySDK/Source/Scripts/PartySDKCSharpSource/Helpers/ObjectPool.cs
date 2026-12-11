using System;
using System.Collections.Generic;
using PlayFab.InteropWrapper.Shared;

namespace PartyCSharpSDK
{
    public class ObjectPool
    {
        private readonly InteropObjectPool pool = new InteropObjectPool();

        public void AddEntry<T>(Int32 maxLimit, Type[] ctorTypes)
        {
            this.pool.AddEntry<T>(maxLimit, ctorTypes);
        }

        public T Retrieve<T>()
        {
            return this.pool.Retrieve<T>();
        }

        public T Retrieve<T>(Object param)
        {
            return this.pool.Retrieve<T>(param);
        }

        public T Retrieve<T>(Object param0, Object param1)
        {
            return this.pool.Retrieve<T>(param0, param1);
        }

        public T Retrieve<T>(Object[] ctorParams)
        {
            return this.pool.Retrieve<T>(ctorParams);
        }

        internal List<T> RetrieveList<T>()
        {
            return this.pool.RetrieveList<T>();
        }

        public void Return(Object o)
        {
            this.pool.Return(o);
        }
    }
}