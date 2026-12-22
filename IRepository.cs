namespace Advanced_C__1
{
    #region Q6
    // A generic interface is an interface that works with different data types.
    interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
        void Remove(T item);
    }
    #endregion
}