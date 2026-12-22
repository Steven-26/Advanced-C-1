namespace Advanced_C__1
{
    #region Q2
    class Container<T>
    {
        private T item = default!;

        public void Add(T value)
        {
            item = value;
        }

        public T Get()
        {
            return item;
        }
    }
    #endregion
}