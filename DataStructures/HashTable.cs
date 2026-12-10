namespace CSharpDsaLib.DataStructures;

/// <summary>
///     Key/Value pair for hash table
/// </summary>
/// <typeparam name="TKey">Keys</typeparam>
/// <typeparam name="TValue">Values</typeparam>
public struct KvPair<TKey, TValue>
{
    /// <summary>
    ///     Hash table key
    /// </summary>
    public TKey Key;

    /// <summary>
    ///     Value associated with hash table key
    /// </summary>
    public TValue Value;
}

public class HashTable<TKey, TValue> where TKey : notnull
{
    /// <summary>
    ///     The minimum/default number of vectors in the hash table
    /// </summary>
    private const int DefaultCapacity = 10;

    /// <summary>
    ///     The array containing vector buckets for key/value pairs
    /// </summary>
    private Vector<KvPair<TKey, TValue>>[] _table;

    /// <summary>
    ///     Hash table constructor
    /// </summary>
    public HashTable()
    {
        Capacity = DefaultCapacity;
        Count = 0;
        _table = new Vector<KvPair<TKey, TValue>>[Capacity];

        for (var i = 0; i < Capacity; i++) _table[i] = new Vector<KvPair<TKey, TValue>>();
    }

    /// <summary>
    ///     The number of keys in the hash table
    /// </summary>
    // ReSharper disable once MemberCanBePrivate.Global
    public int Count { get; private set; }

    /// <summary>
    ///     The number of buckets in the table array
    /// </summary>
    private int Capacity { get; set; }

    /// <summary>
    ///     Allows for the following syntax:
    ///     HashTable[key] = value;
    ///     var value = HashTable[key];
    /// </summary>
    /// <param name="key"></param>
    public TValue this[TKey key]
    {
        get => Get(key);
        set => Set(key, value);
    }

    /// <summary>
    ///     Get the bucket (vector) associated with a key's hash value
    /// </summary>
    /// <param name="key">Key</param>
    /// <returns>vector</returns>
    private Vector<KvPair<TKey, TValue>> Bucket(TKey key)
    {
        var index = IndexOf(key);
        return _table[index];
    }

    /// <summary>
    ///     Check if the hash table contains a key
    /// </summary>
    /// <param name="key">Key to search for</param>
    /// <returns>true if key exists, else false</returns>
    public bool ContainsKey(TKey key)
    {
        foreach (var pair in Bucket(key))
            if (EqualityComparer<TKey>.Default.Equals(pair.Key, key))
                return true;

        return false;
    }

    /// <summary>
    ///     Remove all key/value pairs from the hash table and reset its capacity
    /// </summary>
    public void Empty()
    {
        Capacity = DefaultCapacity;
        Count = 0;
        _table = new Vector<KvPair<TKey, TValue>>[Capacity];

        for (var i = 0; i < Capacity; i++) _table[i] = new Vector<KvPair<TKey, TValue>>();
    }

    /// <summary>
    ///     Get a value from the table associated with a key
    /// </summary>
    /// <param name="key">The key to search for</param>
    /// <returns>Associated value</returns>
    /// <exception cref="KeyNotFoundException">Key not found</exception>
    // ReSharper disable once MemberCanBePrivate.Global
    public TValue Get(TKey key)
    {
        var bucket = Bucket(key);

        foreach (var pair in bucket)
            if (EqualityComparer<TKey>.Default.Equals(pair.Key, key))
                return pair.Value;

        throw new KeyNotFoundException($"Key {key} not found.");
    }

    /// <summary>
    ///     Convert the key into an integer index pointing to an
    ///     element in the table array
    /// </summary>
    /// <param name="key">key</param>
    /// <returns>index integer</returns>
    private int IndexOf(TKey key)
    {
        ArgumentNullException.ThrowIfNull(key);
        
        var code = key.GetHashCode();

        if (code == int.MinValue) code = int.MaxValue - 1;
        
        return Math.Abs(code) % Capacity;
    }

    /// <summary>
    ///     Create an unordered array of key/value pairs contained in the hash table
    /// </summary>
    /// <returns>array of key/value pairs</returns>
    // ReSharper disable once MemberCanBePrivate.Global
    public Vector<KvPair<TKey, TValue>> Items()
    {
        var items = new Vector<KvPair<TKey, TValue>>();

        foreach (var bucket in _table)
        foreach (var item in bucket)
            items.Append(item);

        return items;
    }

    /// <summary>
    ///     Get an array of all keys in the hash table
    /// </summary>
    /// <returns>Array of keys</returns>
    public Vector<TKey> Keys()
    {
        var keys = new Vector<TKey>();

        foreach (var bucket in _table)
        foreach (var item in bucket)
            keys.Append(item.Key);

        return keys;
    }

    /// <summary>
    ///     Get an array of all values in the hash table
    /// </summary>
    /// <returns>Array of values</returns>
    public Vector<TValue> Values()
    {
        var values = new Vector<TValue>();

        foreach (var bucket in _table)
        foreach (var item in bucket)
            values.Append(item.Value);

        return values;
    }

    /// <summary>
    ///     Ratio of keys to hash table capacity. Resize once 75% threshold is reached.
    /// </summary>
    /// <returns></returns>
    private double LoadFactor()
    {
        return (double)Count / Capacity;
    }

    /// <summary>
    ///     Remove a key/value pair from the hash table
    /// </summary>
    /// <param name="key">Key</param>
    /// <returns>true if key/value pair is removed, else false</returns>
    public bool Remove(TKey key)
    {
        // Get the bucket where the key may be located
        var bucket = Bucket(key);

        for (var i = 0; i < bucket.Count; i++)
        {
            if (!EqualityComparer<TKey>.Default.Equals(bucket[i].Key, key)) continue;
            bucket.Pop(i);
            Count--;
            return true;
        }

        return false;
    }

    /// <summary>
    ///     Add a new key/value pair to the hash table, or update the value of
    ///     a key if the key already exists.
    /// </summary>
    /// <param name="key">Key</param>
    /// <param name="value">Value</param>
    // ReSharper disable once MemberCanBePrivate.Global
    public void Set(TKey key, TValue value)
    {
        // Get the bucket vector in the table
        var bucket = Bucket(key);

        for (var i = 0; i < bucket.Count; i++)
        {
            if (!EqualityComparer<TKey>.Default.Equals(bucket[i].Key, key)) continue;
            
            bucket[i] = new KvPair<TKey, TValue>
            {
                Key = key,
                Value = value
            };
            
            return;
        }

        bucket.Append(new KvPair<TKey, TValue>
        {
            Key = key,
            Value = value
        });
        
        Count++;
        
        // Resize if necessary
        TryResize();
    }

    /// <summary>
    ///     Double the size of the hash map if the load factor reaches 75%
    /// </summary>
    private void TryResize()
    {
        if (LoadFactor() < 0.75) return;

        var oldItems = Items();

        Capacity *= 2;
        Count = 0;
        _table = new Vector<KvPair<TKey, TValue>>[Capacity];

        for (var i = 0; i < Capacity; i++) _table[i] = new Vector<KvPair<TKey, TValue>>();

        foreach (var item in oldItems)
        {
            Bucket(item.Key).Append(item);
            Count++;
        }
    }
}