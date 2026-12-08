namespace CSharpDsaLib.DataStructures;

/// <summary>
///     A dynamic-sized linear list of connected nodes with values
///     of type T
/// </summary>
/// <typeparam name="T"></typeparam>
public class SingleLinkedList<T> where T : IComparable<T>
{
    private uint _length;
    private SingleLinkedNode<T>? _back;
    private SingleLinkedNode<T>? _front;

    /// <summary>
    ///     Construct a SingleLinkedList without starting data
    /// </summary>
    public SingleLinkedList()
    {
        _front = null;
        _back = null;
        _length = 0;
    }

    /// <summary>
    ///     Construct a SingleLinkedList with a starting array of data
    /// </summary>
    /// <param name="arr">Starting data</param>
    /// <param name="front">Append items to front or back</param>
    public SingleLinkedList(T[] arr, bool front = false)
    {
        foreach (var item in arr) Insert(item, front);
    }

    /// <summary>
    ///     Get the length of the Linked List
    /// </summary>
    // ReSharper disable once MemberCanBePrivate.Global
    public uint Length => _length;
    public SingleLinkedNode<T>? Back => _back;
    public SingleLinkedNode<T>? Front => _front;

    /// <summary>
    ///     Check if the Linked List contains any data
    /// </summary>
    /// <returns>true if data exists, false otherwise</returns>
    // ReSharper disable once MemberCanBePrivate.Global
    public bool IsEmpty()
    {
        return _front == null;
    }

    /// <summary>
    ///     Insert data into the Linked List, either at the atFront
    ///     or the back of the list.
    /// </summary>
    /// <param name="value">The value to insert</param>
    /// <param name="atFront">Insert at atFront or back</param>
    // ReSharper disable once MemberCanBePrivate.Global
    public void Insert(T value, bool atFront = false)
    {
        if (IsEmpty())
        {
            this._front = new SingleLinkedNode<T>(value);
            _back = this._front;
            _length++;
            return;
        }

        if (atFront)
        {
            var temp = this._front;
            this._front = new SingleLinkedNode<T>(value, temp);
            _length++;
        }

        else
        {
            _back!.Next = new SingleLinkedNode<T>(value);
            _back = _back.Next;
            _length++;
        }
    }

    /// <summary>
    ///     Remove data from the linked list
    /// </summary>
    /// <param name="value">The value to remove</param>
    public void Remove(T value)
    {
        if (_front == null) return;

        if (_front == _back)
        {
            if (!Equals(_front.Value, value)) return;

            _front = null;
            _back = null;
            _length--;
            return;
        }

        if (Equals(_front.Value, value))
        {
            _front = _front.Next;
            _length--;
            return;
        }

        var previous = _front;
        var current = previous.Next;

        while (current != null)
        {
            if (!Equals(current.Value, value))
            {
                previous = current;
                current = current.Next;
                continue;
            }

            if (current == _back) _back = previous;

            previous.Next = current.Next;
            _length--;
            return;
        }
    }

    /// <summary>
    ///     Convert the linked list to an array
    /// </summary>
    /// <returns>Array of elements of type T</returns>
    public T[] ToArray()
    {
        if (IsEmpty()) return [];

        var arr = new T[Length];

        var current = _front;
        var idx = 0;

        while (current != null)
        {
            arr[idx] = current.Value;
            current = current.Next;
            idx++;
        }

        return arr;
    }
}