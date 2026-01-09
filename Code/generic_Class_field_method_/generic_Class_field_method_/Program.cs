namespace generic_Class_field_method_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //A) 
            // Generic with class and it's members Ex -
            Console.WriteLine("-----------------------------------GENERIC CLASS and it's members----------------------------------");
            //1) int
            Console.WriteLine("Example 1 => ");
            MyGenericClass<int> obj = new MyGenericClass<int>(20);
            int val = obj.GenericMethod(34);
            Console.WriteLine(val);

            //2) string
            Console.WriteLine("Example 2 => ");
            MyGenericClass<string> obj1 = new MyGenericClass<string>("Akshay");
            string val2 = obj1.GenericMethod("Gaikwad");
            Console.WriteLine(val2);
            Console.WriteLine("-------x-------------x------------x------------x------------x----------x---");


            //B)
            Console.WriteLine("-----------------------------------GENERIC CLASS----------------------------------");
            Console.WriteLine("Example 1 => ");
            GenericClass<string> myGenericClass = new GenericClass<string>
            {
                Message = "Welcome to Akshay development"
            };
            myGenericClass.GenericMethod("Akshay Gaikwad", "Goregaon");

            Console.WriteLine("-------x-------------x------------x------------x------------x----------x---");


            //C)
            Console.WriteLine("-----------------------------------GENERIC METHOD----------------------------------");
            Console.WriteLine("Example 1 => ");
            SomeClass s = new SomeClass();
            s.GenericMethod<int, int>(40, 30);
            s.GenericMethod<double, string>(23.5, "Hello");
            s.GenericMethod<string, float>("Akshay", 20.23f);

            Console.WriteLine("-------x-------------x------------x------------x------------x----------x---");


            //D)
            Console.WriteLine("-----------------------------------GENERIC FIELDS----------------------------------");
            Console.WriteLine("Example 1 => ");
            var obj3 = new GenericClassFields<int, string>(100, "One Hundred");
            Console.WriteLine($"{obj3.Param1} : {obj3.Param2}");
            var obj4 = new GenericClassFields<string, string>("AK Tutorails", "Welcome to Akshay Tutorials");
            Console.WriteLine($"{obj4.Param1} : {obj4.Param2}");
            var obj5 = new GenericClassFields<int, int>(100, 200);
            Console.WriteLine($"{obj5.Param1} : {obj5.Param2}");

            Console.WriteLine("-------x-------------x------------x------------x------------x----------x---");
        }
    }

    //Note - Here  T will replace with int at class object creation time

    //1)
    class MyGenericClass<T>
    {
        private T GenericValue;
        public T GenericProperty { get; set; }

        public MyGenericClass(T GenericValue)
        {
            this.GenericValue = GenericValue;
        }

        public T GenericMethod(T GenericParameter)
        {
            Console.WriteLine($"Parameter Type: {typeof(T).ToString()}, Value: {GenericParameter}");
            Console.WriteLine($"Return Type: {typeof(T).ToString()}, Value: {this.GenericValue}");
            return GenericParameter;
        }


    }

    //2)
    public class GenericClass<T>
    {
        public T Message;
        public void GenericMethod(T Name, T Location)
        {
            Console.WriteLine($"Message: {Message}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Location: {Location}");
        }
    }

    //3)
    public class SomeClass
    {
        public void GenericMethod<T1, T2>(T1 Param1, T2 Param2)
        {
            Console.WriteLine($"Parameter T1 type: {typeof(T1)}: Parameter T2 type: {typeof(T2)}");
            Console.WriteLine($"Parameter 1: {Param1} : Parameter 2: {Param2}");
        }
    }

    //4)
    public class GenericClassFields<T1, T2>
    {
        public GenericClassFields(T1 Parameter1, T2 Parameter2)
        {
            Param1 = Parameter1;
            Param2 = Parameter2;
        }
        public T1 Param1 { get; }
        public T2 Param2 { get; }
    }
}