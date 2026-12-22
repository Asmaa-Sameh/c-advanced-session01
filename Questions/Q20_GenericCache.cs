using System;
using System.Collections.Generic;

namespace Assignment_10_ADVC_01;

// Q20: Generic cache with expiration
public class TimedCache<TKey, TValue> where TKey : notnull
{
    private class CacheRecord
    {
        public TValue Data { get; }
        public DateTime ValidUntil { get; }

        public CacheRecord(TValue data, DateTime validUntil)
        {
            Data = data;
            ValidUntil = validUntil;
        }
    }

    private readonly Dictionary<TKey, CacheRecord> records =
        new Dictionary<TKey, CacheRecord>();

    public void Add(TKey key, TValue value, TimeSpan lifetime)
    {
        if (lifetime <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(lifetime));

        records[key] = new CacheRecord(value, DateTime.UtcNow.Add(lifetime));
    }

    public TValue Get(TKey key)
    {
        if (!records.TryGetValue(key, out CacheRecord? record))
            return default!;

        if (DateTime.UtcNow >= record.ValidUntil)
        {
            records.Remove(key);
            return default!;
        }

        return record.Data;
    }

    public bool Remove(TKey key)
    {
        return records.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!records.TryGetValue(key, out CacheRecord? record))
            return false;

        if (DateTime.UtcNow >= record.ValidUntil)
        {
            records.Remove(key);
            return false;
        }

        return true;
    }
}
