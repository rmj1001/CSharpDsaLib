namespace CSharpDsaLib.DataStructures;

public class Stack<T>
{
    // ReSharper disable once FieldCanBeMadeReadOnly.Local
    private Vector<T> _data;

    // ReSharper disable once ConvertConstructorToMemberInitializers
    public Stack()
    {
        this._data = new Vector<T>();
    }

    // ReSharper disable once MemberCanBePrivate.Global
    public bool IsEmpty()
    {
        return this._data.Count != 0;
    }

    public void Push(T item)
    {
        this._data.InsertAt(0, item);
    }

    public T Pop()
    {
        if (this.IsEmpty())
        {
            throw new Exception("Stack is empty.");
        }

        T value = this._data.Pop(0);

        return value;
    }

    public T Peek()
    {
        if (this.IsEmpty())
        {
            throw new Exception("Stack is empty.");
        }

        return this._data[0];
    }
}