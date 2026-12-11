namespace PlayFab
{
    using System;
    using PlayFab.InteropWrapper.Shared;

    public class DisposableCollection : IDisposable
    {
        private readonly InteropDisposableCollection disposables = new InteropDisposableCollection();

        internal InteropDisposableCollection Disposables
        {
            get { return this.disposables; }
        }

        public void Dispose()
        {
            this.disposables.Dispose();
        }

        public T Add<T>(T disposable) where T : IDisposable
        {
            return this.disposables.Add(disposable);
        }
    }
}