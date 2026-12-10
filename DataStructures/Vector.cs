using System.Collections;

// ReSharper disable MemberCanBePrivate.Global

namespace CSharpDsaLib.DataStructures;

public sealed class Vector<TT> : IEnumerable<TT>, IEquatable<Vector<TT>>
{
    /// <summary>
    ///     Multiply/divide Vector capacity by this when growing/shrinking
    /// </summary>
    private const int ResizeBy = 2;

    /// <summary>
    ///     This is the starting capacity of a brand new array
    /// </summary>
    private const int DefaultCapacity = 10;

    /// <summary>
    ///     This is the least number of slots possible in the vector
    /// </summary>
    private const int MinimumCapacity = 1;

    /// <summary>
    ///     Internal capacity variable that gets updated when the vector grows/shrinks
    /// </summary>
    private int _capacity;

    /// <summary>
    ///     Internal count variable that gets updated when items are added/removed
    /// </summary>
    private int _count;

    /// <summary>
    ///     Fixed-size array containing Vector's elements
    /// </summary>
    private TT[] _data;

    /// <summary>
    ///     Default empty Vector constructor with no parameters
    /// </summary>
    public Vector()
    {
        _capacity = DefaultCapacity;
        _count = 0;
        _data = new TT[_capacity];
    }

    /// <summary>
    ///     Create a blank vector with an optional starting capacity defined.
    /// </summary>
    /// <param name="capacity">Optional starting capacity</param>
    /// <exception cref="ArgumentOutOfRangeException">The capacity has to be greater than 1.</exception>
    private Vector(int capacity = DefaultCapacity)
    {
        if (capacity < MinimumCapacity)
            throw new ArgumentOutOfRangeException($"Vector capacity must be at least {MinimumCapacity}.");

        _capacity = capacity;
        _count = 0;
        _data = new TT[capacity];
    }

    /// <summary>
    ///     Create a vector from an optional starting fixed-sized array
    /// </summary>
    /// <param name="start">The starting array</param>
    /// <exception cref="ArgumentNullException">The starting array cannot be null.</exception>
    public Vector(TT[] start)
    {
        ArgumentNullException.ThrowIfNull(start);

        if (start.Length > 0)
            _capacity = start.Length * ResizeBy;
        else
            _capacity = 10;

        _data = new TT[_capacity];

        foreach (var item in start) Append(item);
    }

    /// <summary>
    ///     This is the total possible number of slots the current vector
    ///     can hold data in.
    /// </summary>
    public int Capacity => _capacity;

    /// <summary>
    ///     This gets the number of items stored in the vector, not the
    ///     full capacity of the vector.
    /// </summary>
    public int Count => _count;

    /// <summary>
    ///     This is the number of elements that should be in the vector
    ///     in order to trigger automatic shrinking.
    /// </summary>
    private int DecreaseAt => _capacity / 4;

    /// <summary>
    ///     This gets the index of the last present item in the vector.
    /// </summary>
    public int LastIndex => _count - 1;

    /// <summary>
    ///     This allows callers to get/set data in the vector using
    ///     name[index] syntax.
    /// </summary>
    /// <param name="index">The index of the item in the vector</param>
    /// <returns>T or Self</returns>
    public TT this[int index]
    {
        get => GetAt(index);
        set => SetAt(index, value);
    }

    /// <summary>
    ///     Convert this vector to an Enumerable object.
    /// </summary>
    /// <returns>Iterator</returns>
    public IEnumerator<TT> GetEnumerator()
    {
        for (var i = 0; i < _count; i++) yield return _data[i];
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    /// <summary>
    ///     Check to see if two vectors are equal to each other
    /// </summary>
    /// <param name="other">The other vector</param>
    /// <returns>true if both vectors equal each other, false otherwise</returns>
    public bool Equals(Vector<TT>? other)
    {
        if (other == null) return false;
        if (Count != other.Count) return false;
        if (ReferenceEquals(this, other)) return true;

        var comparer = EqualityComparer<TT>.Default;

        for (var i = 0; i <= LastIndex; i++)
            if (!comparer.Equals(this[i], other[i]))
                return false;

        return true;
    }

    /// <summary>
    ///     Check to see if all items in the vector return true
    ///     when passed to the predicate function fn
    /// </summary>
    /// <param name="fn">Predicate function</param>
    /// <returns>true if all items return true in predicate, else false</returns>
    public bool All(Func<TT, bool> fn)
    {
        if (fn == null) throw new ArgumentNullException(nameof(fn), "Function cannot be null.");

        foreach (var item in this)
            if (!fn(item))
                return false;

        return true;
    }

    /// <summary>
    ///     Check to see if any items in the vector return true
    ///     when passed to the predicate function fn
    /// </summary>
    /// <param name="fn">Predicate function</param>
    /// <returns>true if at least one item returns true in predicate, else false</returns>
    public bool Any(Func<TT, bool> fn)
    {
        if (fn == null) throw new ArgumentNullException(nameof(fn), "Function cannot be null.");

        foreach (var item in this)
            if (fn(item))
                return true;

        return false;
    }

    /// <summary>
    ///     Add an item to the end of the vector. Calls TryGrow at the
    ///     beginning in case the vector needs to be resized.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="inPlace"></param>
    /// <returns>Self</returns>
    public Vector<TT> Append(TT item, bool inPlace = true)
    {
        Vector<TT> vec = this;

        if (!inPlace) vec = Duplicate();

        vec.TryGrow();

        vec._data[vec.Count] = item;

        vec._count++;

        return vec;
    }

    /// <summary>
    ///     Check if the vector contains an item.
    /// </summary>
    /// <param name="item">The item to search for</param>
    /// <returns>true if item exists, otherwise false</returns>
    public bool Contains(TT item)
    {
        return IndexOf(item) != -1;
    }

    /// <summary>
    ///     Helper function that copies elements from an input array
    ///     to an output array, optionally setting the number of
    ///     items to copy.
    /// </summary>
    /// <param name="input">The input array (items to copy)</param>
    /// <param name="output">The output array (destination for copied items)</param>
    /// <param name="count">The number of items to copy</param>
    /// <returns>Copied array of items</returns>
    /// <exception cref="ArgumentNullException">input cannot be null.</exception>
    /// <exception cref="IndexOutOfRangeException">Count must be between 0 and the length of the input array</exception>
    private static void CopyArray(TT[] input, TT[]? output = null, int count = -1)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (count == -1) count = input.Length;

        if (count < 0 || count > input.Length)
            throw new IndexOutOfRangeException($"Count must be between 0 and {input.Length}");

        output ??= new TT[count];

        if (output.Length < count)
            throw new IndexOutOfRangeException($"Output array needs to be at least of size {count}.");

        for (var i = 0; i < count; i++) output[i] = input[i];
    }

    /// <summary>
    ///     Create a copy of this vector. Used primarily for non-destructive sorting, but
    ///     can be used in other cases.
    /// </summary>
    /// <returns>Duplicated vector</returns>
    public Vector<TT> Duplicate()
    {
        return Slice();
    }

    /// <summary>
    ///     Empty the vector and resize it to the default capacity (10 items).
    /// </summary>
    /// <returns>Self</returns>
    public Vector<TT> Empty()
    {
        _capacity = 10;
        _data = new TT[_capacity];
        _count = 0;

        return this;
    }

    /// <summary>
    ///     Checks if this vector is equal to another object of unknown type
    /// </summary>
    /// <param name="obj">Object of unknown type</param>
    /// <returns>true if both objects are equal, false otherwise</returns>
    public override bool Equals(object? obj)
    {
        return obj is Vector<TT> other && Equals(other);
    }

    /// <summary>
    ///     Append items from another Enumerable object to the end of
    ///     the vector.
    /// </summary>
    /// <param name="items">The items to append to this vector</param>
    /// <param name="inPlace">
    ///     Whether or not to append to existing vector, or create a new duplicated vector and append items
    ///     to that.
    /// </param>
    /// <returns>Self, or new vector if inPlace is false</returns>
    /// <exception cref="ArgumentNullException">items cannot be null</exception>
    public Vector<TT> Extend(IEnumerable<TT> items, bool inPlace = true)
    {
        if (items == null) throw new ArgumentNullException($"{nameof(items)} cannot be null.");

        if (ReferenceEquals(this, items)) items = ToArray();

        Vector<TT> newVector = this;

        if (!inPlace) newVector = Duplicate();

        foreach (var item in items) newVector.Append(item);

        return newVector;
    }

    /// <summary>
    ///     Create a new Vector that only adds item from the current one
    ///     if they are passed to fn and return true
    /// </summary>
    /// <param name="fn">The predicate function</param>
    /// <returns>New vector</returns>
    public Vector<TT> Filter(Func<TT, bool> fn)
    {
        if (fn == null) throw new ArgumentNullException(nameof(fn), "Function cannot be null.");

        var newVector = new Vector<TT>();

        foreach (var item in this)
            if (fn(item))
                newVector.Append(item);

        return newVector;
    }

    /// <summary>
    ///     Find the first index of an item which returns true when
    ///     passed as a parameter to fn
    /// </summary>
    /// <param name="fn">Function that takes T item and returns bool</param>
    /// <returns>Index, or -1 if not found</returns>
    public int FindIf(Func<TT, bool> fn)
    {
        if (fn == null) throw new ArgumentNullException(nameof(fn), "predicate function cannot be null");

        for (var i = 0; i <= LastIndex; i++)
            if (fn(this[i]))
                return i;

        return -1;
    }

    /// <summary>
    ///     Creates a new vector with the current contents, and takes a function
    ///     that passes T as a parameter and returns a Vector, extendig the new
    ///     vector with the result of fn.
    /// </summary>
    /// <typeparam name="TU">The type of the new vector's elements</typeparam>
    /// <param name="fn">The function taking T and resulting in U Vector</param>
    /// <returns>U Vector</returns>
    /// <exception cref="ArgumentNullException"></exception>
    public Vector<TU> FlatMap<TU>(Func<TT, Vector<TU>> fn)
    {
        if (fn == null) throw new ArgumentNullException(nameof(fn), "Flatmap function cannot be null.");

        var newVector = new Vector<TU>();

        foreach (var item in this)
        {
            var inner = fn(item);

            newVector.Extend(inner);
        }

        return newVector;
    }

    /// <summary>
    ///     Run a function on each item in the vector that does
    ///     some side effect(s).
    /// </summary>
    /// <param name="fn">The function taking one item T as a parameter</param>
    public Vector<TT> ForEach(Action<TT> fn)
    {
        if (fn == null) throw new ArgumentNullException(nameof(fn), "Function cannot be null.");

        foreach (var item in this) fn(item);

        return this;
    }

    /// <summary>
    ///     Get the item located at the provided index.
    /// </summary>
    /// <param name="index">Index of item</param>
    /// <returns>Item</returns>
    public TT GetAt(int index)
    {
        index = NormalizeIndex(index);
        return _data[index];
    }

    /// <summary>
    ///     Create a hash code integer from all elements in the Vector
    /// </summary>
    /// <returns></returns>
    public override int GetHashCode()
    {
        var hash = new HashCode();

        ForEach(item => hash.Add(item));

        return hash.ToHashCode();
    }

    /// <summary>
    ///     Get the first index of an item in the vector, or -1
    ///     if it does not exist.
    /// </summary>
    /// <param name="item">The item to search for</param>
    /// <returns>-1 if it does not exist, otherwise positive index</returns>
    public int IndexOf(TT item)
    {
        for (var i = 0; i < _count; i++)
            if (Equals(this[i], item))
                return i;

        return -1;
    }

    /// <summary>
    ///     Insert an item at the provided index, shifting all
    ///     items after it one space to the right.
    /// </summary>
    /// <param name="index">The index where the item will be inserted</param>
    /// <param name="item">The item to insert into the vector</param>
    /// <returns>Self</returns>
    public Vector<TT> InsertAt(int index, TT item)
    {
        index = NormalizeIndex(index, true);
        TryGrow();
        var newValue = item;

        for (var i = index; i <= _count; i++) (_data[i], newValue) = (newValue, _data[i]);

        _count++;
        return this;
    }

    /// <summary>
    ///     Create a new Vector that changes each element in the
    ///     current one using a function.
    /// </summary>
    /// <param name="fn">The transformation function</param>
    /// <returns>New vector</returns>
    public Vector<TU> Map<TU>(Func<TT, TU> fn)
    {
        if (fn == null) throw new ArgumentNullException(nameof(fn), "Function cannot be null.");

        var newVector = Count == 0 ? new Vector<TU>() : new Vector<TU>(Count);

        foreach (var item in this) newVector.Append(fn(item));

        return newVector;
    }

    /// <summary>
    ///     Check to see if no items in the vector return true
    ///     when passed to the predicate function fn
    /// </summary>
    /// <param name="fn">Predicate function</param>
    /// <returns>true if no items return true in predicate, else false</returns>
    public bool None(Func<TT, bool> fn)
    {
        return !Any(fn);
    }

    /// <summary>
    ///     Helper function that converts negative indexes into
    ///     positive ones, and also checks to make sure that indexes
    ///     are valid for functions that use them.
    /// </summary>
    /// <param name="index">The index to validate</param>
    /// <param name="allowEnd">Allow an index to equal the length of the vector (used for 'Vector.InsertAt()')</param>
    /// <returns>The validated/converted index</returns>
    /// <exception cref="IndexOutOfRangeException">Converted index needs to be between 0 and the last index of the vector</exception>
    private int NormalizeIndex(int index, bool allowEnd = false)
    {
        if (index < 0) index += Count;

        var upperBound = allowEnd ? Count : LastIndex;

        if (index < 0 || index > upperBound)
            throw new IndexOutOfRangeException(
                $"{nameof(index)} should be between 0 and {upperBound} after converting from negative number.");

        return index;
    }

    /// <summary>
    ///     Create a new vector from a single item
    /// </summary>
    /// <param name="item">The item to create a vector from</param>
    /// <returns>New vector</returns>
    public static Vector<TT> Of(TT item)
    {
        return new Vector<TT>(1).Append(item);
    }

    /// <summary>
    ///     Remove an item from the vector and return its value. Pops the last item by default.
    /// </summary>
    /// <param name="index">Optional index to pop from the vector.</param>
    /// <returns>The item popped</returns>
    public TT Pop(int index = -1)
    {
        index = NormalizeIndex(index);
        var value = _data[index];

        for (var i = index; i < _count; i++)
            if (i == LastIndex)
                _data[i] = default!;
            else
                _data[i] = _data[i + 1];

        _count--;
        TryShrink();
        return value;
    }

    /// <summary>
    ///     Reduce all elements in the vector to a single value
    ///     using a function.
    ///     Ex.
    ///     int Sum(int n1, int n2)
    ///     {
    ///     return n1 + n2;
    ///     }
    ///     int total = 0;
    ///     Vector&lt;int&gt; numbers = new Vector&lt;int&gt;([0, 1, 2, 3, 4, 5]);
    ///     total = numbers.Reduce(0, (int acc, int item) => Sum(acc, item));
    /// </summary>
    /// <typeparam name="TU">The type of the accumulated value</typeparam>
    /// <param name="initial">Initial value for the accumulator</param>
    /// <param name="fn">
    ///     The function that reduces the vector to a single value. Takes an accumulator value and the current
    ///     item in the vector, returning a new accumulated value.
    /// </param>
    /// <returns>A value U</returns>
    public TU Reduce<TU>(TU initial, Func<TU, TT, TU> fn)
    {
        if (fn == null) throw new ArgumentNullException(nameof(fn), "Function cannot be null.");

        var runningTotal = initial;

        foreach (var item in this) runningTotal = fn(runningTotal, item);

        return runningTotal;
    }

    /// <summary>
    ///     Remove the first instance of an item from the vector
    /// </summary>
    /// <param name="item">The item to remove</param>
    /// <returns>Self</returns>
    public Vector<TT> Remove(TT item)
    {
        var index = IndexOf(item);

        if (index == -1) return this;

        Pop(index);
        return this;
    }

    /// <summary>
    ///     Reverse the elements of the vector in-place
    /// </summary>
    /// <returns>Self</returns>
    public Vector<TT> Reverse(bool inPlace = true)
    {
        Vector<TT> reversedVector = this;

        if (!inPlace) reversedVector = Duplicate();

        for (var first = 0; first < reversedVector.Count / 2; first++)
        {
            var second = reversedVector.LastIndex - first;
            Swap(reversedVector, first, second);
        }

        return reversedVector;

        void Swap(Vector<TT> vec, int first, int second)
        {
            (vec[second], vec[first]) = (vec[first], vec[second]);
        }
    }

    /// <summary>
    ///     LINQ selector function delegating functionality
    ///     to Vector.Map()
    /// </summary>
    /// <typeparam name="TU">New type resulting from selector function</typeparam>
    /// <param name="selector">Called on every element in Vector, creating a new element</param>
    /// <returns>New Vector</returns>
    public Vector<TU> Select<TU>(Func<TT, TU> selector)
    {
        return Map(selector);
    }

    /// <summary>
    ///     Used for chaining multiple select from operations with C# LINQ.
    /// </summary>
    public Vector<TV> SelectMany<TU, TV>(Func<TT, Vector<TU>> collectionSelector, Func<TT, TU, TV> resultSelector)
    {
        if (collectionSelector == null)
            throw new ArgumentNullException(nameof(collectionSelector), "Collection selector cannot be null.");

        if (resultSelector == null)
            throw new ArgumentNullException(nameof(resultSelector), "Result selector cannot be null.");

        var newVector = new Vector<TV>();

        foreach (var outerItem in this)
        {
            var innerVector = collectionSelector(outerItem);

            foreach (var innerItem in innerVector) newVector.Append(resultSelector(outerItem, innerItem));
        }

        return newVector;
    }

    /// <summary>
    ///     Add a value at the provided index, overwriting any data that was there.
    /// </summary>
    /// <param name="index">The index of the item</param>
    /// <param name="item">The item to add to the vector</param>
    /// <returns>Self</returns>
    public Vector<TT> SetAt(int index, TT item)
    {
        index = NormalizeIndex(index);
        _data[index] = item;

        return this;
    }

    /// <summary>
    ///     This shrinks the vector to its length. Use this only if the vector's size
    ///     will be fixed, or if memory optimization is needed.
    /// </summary>
    /// <returns>Self</returns>
    public Vector<TT> ShrinkToSize()
    {
        _capacity = _count == 0 ? 10 : _count;

        var newVector = new TT[_capacity];

        CopyArray(_data, newVector, _count);
        _data = newVector;

        return this;
    }

    /// <summary>
    ///     Returns a slice with all elements in the vector, although skipping
    ///     over each [count] elements
    /// </summary>
    /// <param name="count">Number of elements to skip</param>
    /// <returns>New Vector</returns>
    public Vector<TT> Skip(int count)
    {
        if (count <= 0) return Duplicate();
        return count >= Count ? new Vector<TT>() : Slice(count);
    }

    /// <summary>
    ///     Create a new Dynamic vector from the current one with defined bounds and
    ///     skipping if desired.
    /// </summary>
    /// <param name="start">The first element of the vector to copy</param>
    /// <param name="end">The last element of the vector to copy</param>
    /// <param name="step">How many elements to skip when copying</param>
    /// <returns>A new Vector</returns>
    /// <exception cref="Exception">The vector has to step by at least 1.</exception>
    public Vector<TT> Slice(int start = 0, int end = -1, int step = 1)
    {
        if (step < 1) throw new Exception("Step must be 1 or more.");

        if (_count == 0) return new Vector<TT>();

        start = NormalizeIndex(start);
        end = NormalizeIndex(end);
        var newVector = new Vector<TT>();

        if (start > end) return newVector;

        for (var current = start; current <= end; current += step) newVector.Append(this[current]);

        return newVector;
    }

    /// <summary>
    ///     Sort the vector using a function that compares two elements and returns a boolean. Only swaps
    ///     elements if the function returns true.
    /// </summary>
    /// <param name="fn">The sorting function</param>
    /// <param name="reverse">Whether to reverse the sorted vector</param>
    /// <param name="inPlace">Whether to sort this vector or create a copy to sort and return</param>
    /// <returns>Self, or new Vector if inPlace is false</returns>
    public Vector<TT> SortBy(Func<TT, TT, bool> fn, bool reverse = false, bool inPlace = true)
    {
        if (fn == null) throw new ArgumentNullException(nameof(fn), "sorting function cannot be null.");

        Vector<TT> sorted = this;

        if (!inPlace) sorted = Duplicate();

        if (sorted.Count <= 1) return sorted;

        var mid = sorted.Count / 2;
        var left = sorted.Slice(0, mid - 1).SortBy(fn, inPlace: true);
        var right = sorted.Slice(mid).SortBy(fn, inPlace: true);

        var i = 0;
        var j = 0;
        var k = 0;

        while (i < left.Count && j < right.Count)
            if (!fn(left[i], right[j]))
                sorted[k++] = left[i++];
            else
                sorted[k++] = right[j++];

        while (i < left.Count) sorted[k++] = left[i++];

        while (j < right.Count) sorted[k++] = right[j++];

        if (reverse) sorted.Reverse();

        return sorted;
    }

    /// <summary>
    ///     Returns a slice that takes the specified number of elements
    ///     from the initial vector, starting from the beginning
    /// </summary>
    /// <param name="count"></param>
    /// <returns>New vector</returns>
    public Vector<TT> Take(int count)
    {
        if (count <= 0) return new Vector<TT>();
        return count >= Count ? Duplicate() : Slice(end: count - 1);
    }

    /// <summary>
    ///     Convert the dynamic vector to a fixed-size array
    /// </summary>
    /// <returns>Fixed-size array</returns>
    public TT[] ToArray()
    {
        var newArray = new TT[_count];
        CopyArray(_data, newArray, _count);

        return newArray;
    }

    /// <summary>
    ///     Create a string from the vector, resulting in "[item, item, ...]"
    /// </summary>
    /// <returns>string</returns>
    public override string ToString()
    {
        return $"[{string.Join(", ", this)}]";
    }

    /// <summary>
    ///     Shrink the vector to an arbitrary size between 1 and the current length.
    /// </summary>
    /// <param name="newSize">The new size of the vector</param>
    /// <returns>Self</returns>
    /// <exception cref="ArgumentOutOfRangeException">newSize needs to be between 1 and current vector length</exception>
    public Vector<TT> Truncate(int newSize)
    {
        if (newSize < 1)
            throw new ArgumentOutOfRangeException(nameof(newSize), "Size of new vector must be at least 1.");

        if (newSize > _count)
            throw new ArgumentOutOfRangeException(nameof(newSize),
                "Size of new vector must not exceed current vector's length.");


        var newArray = new TT[newSize];

        CopyArray(_data, newArray, newSize);

        _data = newArray;
        _capacity = newSize;
        _count = newSize;

        return this;
    }

    /// <summary>
    ///     Try to get an item at the provided index.
    /// </summary>
    /// <param name="index">The index to retrive from</param>
    /// <param name="value">Value variable to update if element found</param>
    /// <returns>true if retrieval is successful, false otherwise.</returns>
    public bool TryGetAt(int index, out TT? value)
    {
        try
        {
            value = this[index];
            return true;
        }
        catch
        {
            value = default;
            return false;
        }
    }

    /// <summary>
    ///     Checks if the vector needs to be resized. If so then
    ///     it will double the current capacity of the vector.
    /// </summary>
    /// <param name="force">Skip resizing requirements and force the vector to grow</param>
    private void TryGrow(bool force = false)
    {
        if (!force && _count != _capacity) return;
        var newCapacity = _capacity * ResizeBy;
        var newArr = new TT[newCapacity];

        CopyArray(_data, newArr, _count);
        _capacity = newCapacity;
        _data = newArr;
    }

    /// <summary>
    ///     Checks if the vector needs to be resized. If so then it will halve the
    ///     current capacity of the vector.
    /// </summary>
    /// <param name="force">Skip resizing requirements and force the vector to shrink</param>
    private void TryShrink(bool force = false)
    {
        if (!force && Count > DecreaseAt) return;

        var newCapacity = Math.Max(MinimumCapacity, Capacity / ResizeBy);

        if (Capacity == newCapacity) return;

        var newArr = new TT[newCapacity];

        CopyArray(_data, newArr, Count);
        _capacity = newCapacity;
        _data = newArr;
    }

    /// <summary>
    ///     LINQ function that delegates filtering to
    ///     Vector.Filter()
    /// </summary>
    /// <param name="predicate">Function that takes an element and returns a boolean</param>
    /// <returns>Filtered vector</returns>
    public Vector<TT> Where(Func<TT, bool> predicate)
    {
        return Filter(predicate);
    }

    /// <summary>
    ///     Zip together two vectors into one vector, so that each element in
    ///     the two vectors are still located at their original indexes inside
    ///     some other data structure.
    /// </summary>
    /// <typeparam name="TU">Other vector's element type</typeparam>
    /// <typeparam name="TV">New vector's element type</typeparam>
    /// <param name="other">Other vector</param>
    /// <param name="fn">Zipping function producing a data structure containing each element</param>
    /// <returns>New vector</returns>
    /// <exception cref="ArgumentNullException">other and fn cannot be null</exception>
    /// <exception cref="Exception">The two vectors need to have the same number of elements</exception>
    public Vector<TV> Zip<TU, TV>(Vector<TU> other, Func<TT, TU, TV> fn)
    {
        if (other == null) throw new ArgumentNullException(nameof(other), "Other vector cannot be null.");

        if (fn == null) throw new ArgumentNullException(nameof(fn), "fn cannot be null.");

        if (Count != other.Count)
            throw new Exception($"{nameof(other)} does not have the same number of elements as the first vector.");

        var newVector = new Vector<TV>();

        for (var i = 0; i <= LastIndex; i++) newVector.Append(fn(this[i], other[i]));

        return newVector;
    }
}

public static class VectorComparableExtensions
{
    /// <summary>
    /// Helper function to compare two objects in the vector, showing if one is greater than another
    /// </summary>
    /// <param name="item1">The first item to compare</param>
    /// <param name="item2">The second item to compare</param>
    /// <typeparam name="TT">The generic type for items in the vector</typeparam>
    /// <returns>true if item1 is greater than item 2, else false</returns>
    private static bool Greater<TT>(TT item1, TT item2) where TT : IComparable<TT>
    {
        return Comparer<TT>.Default.Compare(item1, item2) > 0;
    }

    /// <summary>
    /// Helper function to compare two objects in the vector, showing if one is less than another
    /// </summary>
    /// <param name="item1">The first item to compare</param>
    /// <param name="item2">The second item to compare</param>
    /// <typeparam name="TT">The generic type for items in the vector</typeparam>
    /// <returns>true if item1 is less than item 2, else false</returns>
    private static bool LessThan<TT>(TT item1, TT item2) where TT : IComparable<TT>
    {
        return Comparer<TT>.Default.Compare(item1, item2) < 0;
    }

    /// <summary>
    ///     Sort the vector in-place using the Merge sort algorithm. Uses Vector.Merge() as a helper function.
    /// </summary>
    /// <param name="vector"></param>
    /// <param name="reverseVec">Whether to reverse the elements after sorting</param>
    /// <param name="inPlace"></param>
    /// <returns>Self</returns>
    public static Vector<T> Sort<T>(this Vector<T> vector, bool reverseVec = false, bool inPlace = true)
        where T : IComparable<T>
    {
        if (vector == null) throw new ArgumentNullException(nameof(vector), "Vector cannot be null.");

        return !reverseVec ? vector.SortBy(Greater, false, inPlace) : vector.SortBy(LessThan, false, inPlace);
    }
}