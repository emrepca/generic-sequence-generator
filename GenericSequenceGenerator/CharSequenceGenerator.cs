namespace GenericSequenceGenerator
{
    public class CharSequenceGenerator : SequenceGenerator<char>
    {
        public CharSequenceGenerator(char first, char second)
            : base(first, second)
        {
        }

        public override char GetNext()
        {
            int diff = this.Current - this.Previous;

            char nextChar = (char)(this.Current + diff);

            if (nextChar > 'Z')
            {
                nextChar = 'A';
            }
            else if (nextChar < 'A')
            {
                nextChar = 'Z';
            }

            return nextChar;
        }

        public char Next => this.GetNext();
    }
}
