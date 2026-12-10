using System.Collections;
// ReSharper disable MemberCanBePrivate.Global

namespace CSharpDsaLib.DataStructures;

public class Set<TValue>: IEnumerable<TValue> where TValue : notnull
{
    /// <summary>
    ///     The minimum/default number of vectors in the Set
    /// </summary>
    private const int DefaultCapacity = 10;

    /// <summary>
    ///     The array containing vector buckets for values
    /// </summary>
    private Vector<TValue>[] _table;

    /// <summary>
    ///     Set constructor
    /// </summary>
    public Set()
    {
        Capacity = DefaultCapacity;
        Count = 0;
        _table = new Vector<TValue>[Capacity];

        for (var i = 0; i < Capacity; i++) _table[i] = new Vector<TValue>();
    }

    /// <summary>
    ///     The number of values in the Set
    /// </summary>
    public int Count { get; private set; }

    /// <summary>
    ///     The number of buckets in the table array
    /// </summary>
    private int Capacity { get; set; }
    
    /// <summary>
    ///     Add a new value to the Set if it does not exist
    /// </summary>
    /// <param name="value">Key</param>
    /// <returns>true if value added to set, false otherwise</returns>
    public bool Add(TValue value)
    {
        // Get the bucket vector in the table
        var bucket = Bucket(value);

        foreach(var bucketValue in bucket)
            if (EqualityComparer<TValue>.Default.Equals(bucketValue, value))
                return false;

        bucket.Append(value);
        Count++;
        
        // Resize if necessary
        TryResize();

        return true;
    }

    /// <summary>
    ///     Get the bucket (vector) associated with a value's hash value
    /// </summary>
    /// <param name="key">Key</param>
    /// <returns>vector</returns>
    private Vector<TValue> Bucket(TValue key)
    {
        var index = IndexOf(key);
        return _table[index];
    }

    /// <summary>
    ///     Check if the Set contains a value
    /// </summary>
    /// <param name="value">Key to search for</param>
    /// <returns>true if value exists, else false</returns>
    public bool Contains(TValue value)
    {
        foreach (var bucketValue in Bucket(value))
            if (EqualityComparer<TValue>.Default.Equals(bucketValue, value))
                return true;

        return false;
    }

    /// <summary>
    ///     Remove all values from the Set and reset its capacity
    /// </summary>
    public void Empty()
    {
        Capacity = DefaultCapacity;
        Count = 0;
        _table = new Vector<TValue>[Capacity];

        for (var i = 0; i < Capacity; i++) _table[i] = new Vector<TValue>();
    }
    
    /// <summary>
    /// Set subtraction
    /// </summary>
    /// <param name="other">Other enumerable</param>
    /// <exception cref="ArgumentNullException">Other enumerable cannot be null</exception>
    public void ExceptWith(IEnumerable<TValue> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (ReferenceEquals(this, other))
        {
            Empty();
            return;
        }
        
        foreach (var item in other) Remove(item);
    }
    
    /// <summary>
    /// Convert Sets into Enumerators
    /// </summary>
    /// <returns></returns>
    public IEnumerator<TValue> GetEnumerator()
    {
        foreach (var bucket in _table)
        foreach (var item in bucket)
            yield return item;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    ///     Convert the value into an integer index pointing to an
    ///     element in the table array
    /// </summary>
    /// <param name="value">value</param>
    /// <returns>index integer</returns>
    private int IndexOf(TValue value)
    {
        ArgumentNullException.ThrowIfNull(value);
        
        var code = value.GetHashCode();

        if (code == int.MinValue) code = int.MaxValue - 1;
        
        return Math.Abs(code) % Capacity;
    }
    
    /// <summary>
    /// Create an intersection between this set and another enumerable
    /// </summary>
    /// <param name="other">other enumerable</param>
    /// <exception cref="ArgumentNullException">other enumerable cannot be null</exception>
    public void IntersectWith(IEnumerable<TValue> other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (ReferenceEquals(this, other)) return;

        var otherSet = new Set<TValue>();
        otherSet.UnionWith(other);
        
        foreach(var item in Items())
            if (!otherSet.Contains(item)) Remove(item);
    }

    /// <summary>
    ///     Create an array of values contained in the Set
    /// </summary>
    /// <returns>array of values</returns>
    public Vector<TValue> Items(bool sort = false)
    {
        var items = new Vector<TValue>();

        foreach (var bucket in _table)
        foreach (var item in bucket)
            items.Append(item);

        if (sort && items.Count > 1)
            items.SortBy((x, y) => Comparer<TValue>.Default.Compare(x, y) < 0);

        return items;
    }
    
    /// <summary>
    ///     Ratio of values to Set capacity. Resize once 75% threshold is reached.
    /// </summary>
    /// <returns></returns>
    private double LoadFactor()
    {
        return (double)Count / Capacity;
    }

    /// <summary>
    ///     Remove a value from the Set
    /// </summary>
    /// <param name="value">Key</param>
    /// <returns>true if value is removed, else false</returns>
    public bool Remove(TValue value)
    {
        // Get the bucket where the value may be located
        var bucket = Bucket(value);

        for (var i = 0; i < bucket.Count; i++)
        {
            if (!EqualityComparer<TValue>.Default.Equals(bucket[i], value)) continue;
            bucket.Pop(i);
            Count--;
            return true;
        }

        return false;
    }

    /// <summary>
    ///     Double the size of the set if the load factor reaches 75%
    /// </summary>
    private void TryResize()
    {
        if (LoadFactor() < 0.75) return;

        var oldItems = Items();

        Capacity *= 2;
        Count = 0;
        _table = new Vector<TValue>[Capacity];

        for (var i = 0; i < Capacity; i++) _table[i] = new Vector<TValue>();

        foreach (var item in oldItems)
        {
            Bucket(item).Append(item);
            Count++;
        }
    }

    /// <summary>
    /// Create a mathematical union between this set and another enumerable
    /// </summary>
    /// <param name="other">other enumerable</param>
    /// <exception cref="ArgumentNullException">other enumerable cannot be null</exception>
    public void UnionWith(IEnumerable<TValue> other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (ReferenceEquals(this, other)) return;
        
        foreach (var item in other) Add(item);
    }
}
