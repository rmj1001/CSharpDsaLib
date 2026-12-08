namespace ProductCatalog.DataStructures;

/// <summary>
///     Key/Value pair for hash table
/// </summary>
/// <typeparam name="TK">Keys</typeparam>
/// <typeparam name="TV">Values</typeparam>
public struct KvPair<TK, TV>
{
    /// <summary>
    ///     Hash table key
    /// </summary>
    public TK Key;

    /// <summary>
    ///     Value associated with hash table key
    /// </summary>
    public TV Value;
}

internal class HashTable<TK, TV> where TK : notnull
{
    /// <summary>
    ///     The minimum/default number of linked lists in the hash table
    /// </summary>
    private const int DefaultCapacity = 10;

    /// <summary>
    ///     The array containing linked list buckets for key/value pairs
    /// </summary>
    private LinkedList<KvPair<TK, TV>>[] _table;

    /// <summary>
    ///     Hash table constructor
    /// </summary>
    public HashTable()
    {
        Capacity = DefaultCapacity;
        Count = 0;
        _table = new LinkedList<KvPair<TK, TV>>[Capacity];

        for (var i = 0; i < Capacity; i++) _table[i] = new LinkedList<KvPair<TK, TV>>();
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
    public TV this[TK key]
    {
        get => Get(key);
        set => Set(key, value);
    }

    /// <summary>
    ///     Get the bucket (linked list) associated with a key's hash value
    /// </summary>
    /// <param name="key">Key</param>
    /// <returns>Linked list</returns>
    private LinkedList<KvPair<TK, TV>> Bucket(TK key)
    {
        var index = IndexOf(key);
        return _table[index];
    }

    /// <summary>
    ///     Check if the hash table contains a key
    /// </summary>
    /// <param name="key">Key to search for</param>
    /// <returns>true if key exists, else false</returns>
    public bool ContainsKey(TK key)
    {
        foreach (var pair in Bucket(key))
            if (Equals(pair.Key, key))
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
        _table = new LinkedList<KvPair<TK, TV>>[Capacity];

        for (var i = 0; i < Capacity; i++) _table[i] = new LinkedList<KvPair<TK, TV>>();
    }

    /// <summary>
    ///     Get a value from the table associated with a key
    /// </summary>
    /// <param name="key">The key to search for</param>
    /// <returns>Associated value</returns>
    /// <exception cref="Exception">Key not found</exception>
    // ReSharper disable once MemberCanBePrivate.Global
    public TV Get(TK key)
    {
        var bucket = Bucket(key);

        foreach (var pair in bucket)
            if (Equals(pair.Key, key))
                return pair.Value;

        throw new KeyNotFoundException($"Key {key} not found.");
    }

    /// <summary>
    ///     Convert the key into an integer index pointing to an
    ///     element in the table array
    /// </summary>
    /// <param name="key">key</param>
    /// <returns>index integer</returns>
    private int IndexOf(TK key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Math.Abs(key.GetHashCode()) % Capacity;
    }

    /// <summary>
    ///     Create an unordered array of key/value pairs contained in the hash table
    /// </summary>
    /// <returns>array of key/value pairs</returns>
    // ReSharper disable once MemberCanBePrivate.Global
    public Vector<KvPair<TK, TV>> Items()
    {
        var items = new Vector<KvPair<TK, TV>>();

        foreach (var bucket in _table)
        foreach (var item in bucket)
            items.Append(item);

        return items;
    }

    /// <summary>
    ///     Get an array of all keys in the hash table
    /// </summary>
    /// <returns>Array of keys</returns>
    public Vector<TK> Keys()
    {
        var items = Items();
        var keys = new Vector<TK>();

        foreach (var item in items)
            keys.Append(item.Key);

        return keys;
    }

    /// <summary>
    ///     Get an array of all values in the hash table
    /// </summary>
    /// <returns>Array of values</returns>
    public Vector<TV> Values()
    {
        var items = Items();
        var values = new Vector<TV>();

        foreach (var item in items)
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
    public bool Remove(TK key)
    {
        // Get the bucket linked list where the key may be located
        var bucket = Bucket(key);

        // ChecTK if first node exists
        if (bucket.First == null) return false;

        var current = bucket.First;

        // ChecTK if first node's first value is the key, remove first node if true
        if (Equals(current.Value.Key, key))
            // current.Value.Item1 == key
        {
            bucket.RemoveFirst();
            Count--;
            return true;
        }

        // ChecTK next node and so on after first node
        while (current.Next != null)
        {
            if (Equals(current.Next.Value.Key, key))
            {
                bucket.Remove(current.Next);
                Count--;
                return true;
            }

            current = current.Next;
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
    public void Set(TK key, TV value)
    {
        // Get the bucket vector in the table
        var bucket = Bucket(key);
        var node = bucket.First;

        while (node != null)
        {
            var pair = node.Value;

            if (Equals(pair.Key, key))
            {
                node.Value = new KvPair<TK, TV>
                {
                    Key = key,
                    Value = value
                };
                return;
            }

            node = node.Next;
        }

        // Append the key/value pair to the end
        bucket.AddLast(new KvPair<TK, TV>
        {
            Key = key,
            Value = value
        });
        Count += 1;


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
        _table = new LinkedList<KvPair<TK, TV>>[Capacity];

        for (var i = 0; i < Capacity; i++) _table[i] = new LinkedList<KvPair<TK, TV>>();

        foreach (var item in oldItems)
        {
            var key = item.Key;
            var value = item.Value;

            Set(key, value);
        }
    }
}