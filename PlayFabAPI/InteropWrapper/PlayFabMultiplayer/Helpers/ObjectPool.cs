namespace PlayFab.Multiplayer
{
    using System;
    using System.Collections.Generic;
    using PlayFab.InteropWrapper.Shared;

    public class ObjectPool
    {
        private readonly InteropObjectPool pool = new InteropObjectPool();

        public void AddEntry<T>(int maxLimit, Type[] ctorTypes)
        {
            this.pool.AddEntry<T>(maxLimit, ctorTypes);
        }

        public T Retrieve<T>()
        {
            return this.pool.Retrieve<T>();
        }

        public T Retrieve<T>(object param)
        {
            return this.pool.Retrieve<T>(param);
        }

        public T Retrieve<T>(object param0, object param1)
        {
            return this.pool.Retrieve<T>(param0, param1);
        }

        public T Retrieve<T>(object[] ctorParams)
        {
            return this.pool.Retrieve<T>(ctorParams);
        }

        internal List<T> RetrieveList<T>()
        {
            return this.pool.RetrieveList<T>();
        }

        public void Return(object o)
        {
            this.pool.Return(o);
        }
    }
}