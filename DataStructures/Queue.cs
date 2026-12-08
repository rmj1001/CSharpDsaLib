namespace CSharpDsaLib.DataStructures;

public class Queue<T>
{
    // ReSharper disable once FieldCanBeMadeReadOnly.Local
    private Vector<T> _data;

    // ReSharper disable once ConvertConstructorToMemberInitializers
    public Queue()
    {
        this._data = new Vector<T>();
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public bool IsEmpty()
    {
        return this._data.Count != 0;
    }

    public void Enqueue(T item)
    {
        this._data.Append(item);
    }

    public T Dequeue()
    {
        if (!this.IsEmpty()) return this._data.Pop();
        throw new Exception("Queue is empty.");
    }

    public T Front()
    {
        if (!this.IsEmpty()) return this._data[-1];
        throw new Exception("Queue is empty.");
    }
}
