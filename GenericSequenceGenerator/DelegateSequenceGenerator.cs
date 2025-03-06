namespace GenericSequenceGenerator;

public class DelegateSequenceGenerator<T> : SequenceGenerator<T>
{
    private readonly Func<T, T, T> sequenceFunction;

    public DelegateSequenceGenerator(T first, T second, Func<T, T, T> sequenceFunction)
        : base(first, second)
    {
        this.sequenceFunction = sequenceFunction;
    }

    public override T GetNext()
    {
        return this.sequenceFunction(this.Previous, this.Current);
    }
}
