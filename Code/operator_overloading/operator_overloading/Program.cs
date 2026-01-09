namespace operator_overloading
{
    public class Complex
    {
        private int real;
        private int img;
        public Complex(int r = 0, int i = 0)
        {
            real = r;
            img = i;
        }

        public static Complex Add(Complex a, Complex b)
        {
            Complex obj = new Complex();
            obj.real = a.real + b.real;
            obj.img = a.img + b.img;
            return obj;
        }

        public static Complex operator +(Complex a, Complex b)
        {
            Complex obj = new Complex();
            obj.real = a.real + b.real;
            obj.img = a.img + b.img;
            return obj;
        }

        public void Display()
        {
            Console.WriteLine($"{real} + i{img}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Complex complex = new Complex(3, 7);
            Complex complex1 = new Complex(5, 2);

            complex.Display();
            complex1.Display();

            Complex complex2 = Complex.Add(complex, complex1);
            complex2.Display();

            Complex obje = new Complex();
            obje = complex + complex1;
            obje.Display();

        }


    }
}