namespace Lab4;

public interface IIterator<T>
{
    bool HasNext();
    T Next();
}

public class ArrayIterator<T> : IIterator<T>
{
    private readonly T[] _array;
    private int _position;
    
    public ArrayIterator(T[] array)
    {
        _array = array ?? throw new ArgumentNullException(nameof(array));
        _position = 0;
    }

    public bool HasNext()
    {
        return _position < _array.Length;
    }

    public T Next()
    {
        if (!HasNext())
        {
            throw new IndexOutOfRangeException("No more elements");
        }
        
        return _array[_position++];
    }
}