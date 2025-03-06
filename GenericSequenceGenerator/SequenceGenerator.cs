namespace GenericSequenceGenerator;

public abstract class SequenceGenerator<T>(T first, T second) : ISequenceGenerator<T>
{
    public T Previous { get; protected set; } = first;

    public T Current { get; protected set; } = second;

    public int Count { get; private set; } = 2;

    public abstract T GetNext();

    char ISequenceGenerator<T>.GetNext()
    {
        throw new NotImplementedException();
    }

    public T Next
    {
        get
        {
            T nextValue = this.GetNext();
            this.Previous = this.Current;
            this.Current = nextValue;
            this.Count++;
            return nextValue;
        }
    }
}
