namespace Encapsulation
{
    class abc
    {
        private int _num1;
        public int num1;

        public int getvalue()
        {
            return num1;
        }

        public void sevalue(int num2)
        {
            this.num1 = num2;
        }
        public int Amount
        {
            get
            {
                return _num1;
            }
            set
            {
                // Validate the value before storing it in the _num1 variable
                if (value < 0)
                {
                    throw new Exception("Please Pass a Positive Value");
                }
                else
                {
                    _num1 = value;
                }
            }
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                abc obj = new abc();

                obj.num1 = 10;
                Console.WriteLine(obj.num1);

                obj.Amount = -20;
                Console.WriteLine(obj.num1);

                obj.sevalue(1);
                Console.WriteLine(obj.getvalue());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}