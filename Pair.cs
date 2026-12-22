namespace Advanced_C__1
{
    #region Q3
    // Multiple type parameters allow a generic class to work with more than one data type.
    class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
    #endregion
}