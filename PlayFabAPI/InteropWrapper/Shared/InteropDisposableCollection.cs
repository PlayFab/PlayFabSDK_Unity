using System;
using System.Collections.Generic;

namespace PlayFab.InteropWrapper.Shared
{
    internal sealed class InteropDisposableCollection : IDisposable
    {
        private readonly List<IDisposable> disposables = new List<IDisposable>();
        private bool disposed;

        internal T Add<T>(T disposable) where T : IDisposable
        {
            this.disposables.Add(disposable);
            return disposable;
        }

        public void Dispose()
        {
            if (this.disposed)
            {
                return;
            }

            this.disposed = true;
            foreach (IDisposable disposable in this.disposables)
            {
                if (disposable != null)
                {
                    disposable.Dispose();
                }
            }
        }
    }
}
