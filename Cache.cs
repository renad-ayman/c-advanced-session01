using System;
using System.Collections.Generic;

namespace C__Advanced_1st_Assignment
{
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime? ExpirationTime { get; set; }
        }

        private Dictionary<TKey, CacheItem> items =
            new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, TimeSpan? duration = null)
        {
            DateTime? expiration = null;

            if (duration.HasValue)
                expiration = DateTime.Now.Add(duration.Value);

            items[key] = new CacheItem
            {
                Value = value,
                ExpirationTime = expiration
            };
        }

        public TValue Get(TKey key)
        {
            if (!items.ContainsKey(key))
                return default(TValue);

            CacheItem item = items[key];

            if (item.ExpirationTime.HasValue &&
                DateTime.Now >= item.ExpirationTime.Value)
            {
                items.Remove(key);
                return default(TValue);
            }

            return item.Value;
        }

        public void Remove(TKey key)
        {
            items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!items.ContainsKey(key))
                return false;

            CacheItem item = items[key];

            if (item.ExpirationTime.HasValue &&
                DateTime.Now >= item.ExpirationTime.Value)
            {
                items.Remove(key);
                return false;
            }

            return true;
        }
    }
}