namespace GenericSequenceGenerator
{
    public abstract class SequenceGenerator<T> : ISequenceGenerator<T>
    {
        public SequenceGenerator(T first, T second)
        {
            this.Previous = first;
            this.Current = second;
        }

        public abstract T GetNext();

        char ISequenceGenerator<T>.GetNext()
        {
            throw new NotImplementedException();
        }

        public T Previous { get; protected set; }

        public T Current { get; protected set; }

        public int Count { get; private set; } = 2;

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
}
