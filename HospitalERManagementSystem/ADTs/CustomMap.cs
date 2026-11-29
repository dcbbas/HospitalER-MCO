using System;

namespace HospitalERManagementSystem.ADTs
{
    public class CustomMap<TKey, TValue> where TKey : notnull
    {
        private class Entry
        {
            public TKey Key;
            public TValue Value;
            public Entry? Next;

            public Entry(TKey key, TValue value)
            {
                Key = key;
                Value = value;
            }
        }

        private Entry?[] _buckets;
        private int _count;
        private const int DefaultCapacity = 16;

        public int Count => _count;

        public CustomMap(int capacity = DefaultCapacity)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");
            }

            _buckets = new Entry?[capacity];
            _count = 0;
        }

        private int GetBucketIndex(TKey key)
        {
            int hash = key.GetHashCode() & 0x7FFFFFFF;
            return hash % _buckets.Length;
        }

        public void Put(TKey key, TValue value)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            int index = GetBucketIndex(key);
            Entry? current = _buckets[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    current.Value = value;
                    return;
                }
                current = current.Next;
            }

            Entry newEntry = new Entry(key, value)
            {
                Next = _buckets[index]
            };
            _buckets[index] = newEntry;
            _count++;
        }

        public bool TryGet(TKey key, out TValue? value)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            int index = GetBucketIndex(key);
            Entry? current = _buckets[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    value = current.Value;
                    return true;
                }
                current = current.Next;
            }

            value = default;
            return false;
        }

        public TValue Get(TKey key)
        {
            if (TryGet(key, out TValue? value) && value != null)
            {
                return value;
            }

            throw new KeyNotFoundException($"Key '{key}' was not found in CustomMap.");
        }

        public bool ContainsKey(TKey key)
        {
            return TryGet(key, out _);
        }

        public bool Remove(TKey key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            int index = GetBucketIndex(key);
            Entry? current = _buckets[index];
            Entry? previous = null;

            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    if (previous == null)
                    {
                        _buckets[index] = current.Next;
                    }
                    else
                    {
                        previous.Next = current.Next;
                    }

                    _count--;
                    return true;
                }

                previous = current;
                current = current.Next;
            }

            return false;
        }

        public void Display()
        {
            if (_count == 0)
            {
                Console.WriteLine("[Empty Map]");
                return;
            }

            for (int i = 0; i < _buckets.Length; i++)
            {
                Entry? current = _buckets[i];
                while (current != null)
                {
                    Console.WriteLine($"[Bucket {i}] {current.Key} => {current.Value}");
                    current = current.Next;
                }
            }
        }
    }
}