namespace GenericSequenceGenerator
{
    public class CharSequenceGenerator : SequenceGenerator<char>
    {
        public CharSequenceGenerator(char first, char second)
            : base(first, second)
        {
        }

        public new char Next => this.GetNext();

        public override char GetNext()
        {
            int previousCharValue = this.Previous - 'A';
            int currentCharValue = this.Current - 'A';

            int nextCharValue = (previousCharValue + currentCharValue) % 26;

            char nextChar = (char)(nextCharValue + 'A');

            this.Previous = this.Current;
            this.Current = nextChar;

            return nextChar;
        }
    }
}
