namespace Advanced_C__1
{
    #region Q20
    class Cache<TKey, TValue> where TKey : notnull
    {
        private Dictionary<TKey, (TValue Value, DateTime Expiration)> items = new();

        public void Add(TKey key, TValue value, int seconds)
        {
            items[key] = (value, DateTime.Now.AddSeconds(seconds));
        }

        public TValue? Get(TKey key)
        {
            if (Contains(key))
                return items[key].Value;

            return default;
        }

        public void Remove(TKey key)
        {
            items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!items.ContainsKey(key))
                return false;

            if (DateTime.Now >= items[key].Expiration)
            {
                items.Remove(key);
                return false;
            }

            return true;
        }
    }
    #endregion
}