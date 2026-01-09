namespace nestedClass
{
    class outerclass
    {
        public void Outerdisplay()
        {
            Console.WriteLine("This method from outer class");
        }

        public class innerclass
        {
            public void Innerdisplay()
            {
                Console.WriteLine("This method from inner class");
            }

            public class innerinerrclass
            {
                public void InnnerInnerDisplay()
                {
                    Console.WriteLine("This method from inner inner class");
                }
            }
        }
    }

    public class outerClass2
    {
        public static string name = "Akshay";
        private static int age = 23;
        public int age1 = 23;
        public static void getname()
        {
            Console.WriteLine($"Name : {name}");
        }

        public class innerclass2
        {
            public static void getname()
            {
                Console.WriteLine($"Name : {name}");
                Console.WriteLine($"Age : {age}");
            }
        }
    }

    public class abc : outerClass2
    {
        public abc()
        {
            Console.WriteLine("this is another class which inherit the outerclass2");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            outerclass outerclassObj = new outerclass();
            outerclassObj.Outerdisplay();

            outerclass.innerclass innerclassObj = new outerclass.innerclass();
            innerclassObj.Innerdisplay();

            outerclass.innerclass.innerinerrclass innerinerrclassObj = new outerclass.innerclass.innerinerrclass();
            innerinerrclassObj.InnnerInnerDisplay();


            outerClass2.innerclass2.getname();

            abc obj = new abc();
            Console.WriteLine(obj.age1 + " " + outerClass2.name);
        }
    }
}