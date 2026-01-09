namespace generic_constarints
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("................Generic Constraints examples....................");
            Console.WriteLine();
            Console.WriteLine("--1) Class generic constraint--------------");
            Console.WriteLine();
            abc<string> obj = new abc<string>();
            obj.Message = "hello";
            obj.showMessage("test1", "test2");
            //abc<int> obj1 = new abc<int> ();// it will give error [int is a value type, not a reference type]
            city obj2 = new city()
            {
                Name = "mumbai",
                Location = "goregaon"
            };
            city obj3 = new city()
            {
                Name = "pune",
                Location = "kothrud"
            };
            city obj4 = new city()
            {
                Name = "sangli",
                Location = "aatpadi"
            };
            abc<city> obj5 = new abc<city>();
            obj5.Message = obj2;
            obj5.showMessage(obj3, obj4);

            Console.WriteLine();
            Console.WriteLine("--2) Struct generic constraint--------------");
            Console.WriteLine();
            //Note - there is question + operator cannot use??

            def<int> obj6 = new def<int>();
            obj6.Message = 56;
            obj6.Display(26, 44);

            //def<string> dobj = new def<string>(); // Note - this is time string time error come
            //def<city> c1obj = new def<city>(); // Note - this is time referance type error come
            //Note - because struct is value type referance 

            Console.WriteLine();
            Console.WriteLine("--3) new() generic constraint--------------");
            Console.WriteLine();

            efg<int> obj7 = new efg<int>();
            //def<string> dobj = new def<string>(); // Note - this is time string time error come
            obj7.Message = 42;
            obj7.display2(3, 4);

            efg<city> obj8 = new efg<city>();
            city obj9 = new city() { Name = "test1", Location = "test2" };
            city obj10 = new city() { Name = "test1", Location = "test2" };
            city obj11 = new city() { Name = "test1", Location = "test2" };

            obj8.Message = obj9;
            obj8.display2(obj10, obj11);

            //Note - following will give error because customer class havinf parameter constructor

            //efg<customer> cobj = new efg<customer>();

            Console.WriteLine();
            Console.WriteLine("--4) BaseClass generic constraint--------------");
            Console.WriteLine();

            hij<Employee> emp = new hij<Employee>();
            Employee obj12 = new  Employee() { Name = "test1"};
            Employee obj13 = new Employee() { Name = "test1"};
            Employee obj14 = new Employee() { Name = "test1"};

            emp.Message = obj12;
            emp.display2(obj13, obj14);
            //hij<check> emp1 = new hij<check>(); ////CompileTime Error, as check is not a derived class of baseEmp

            Console.WriteLine();
            Console.WriteLine("--5) Interface generic constraint--------------");
            Console.WriteLine();

            klm<Employee1> kobj = new klm<Employee1>();
            Employee1 objj1 = new Employee1() { Name = "test1" };
            Employee1 objj2 = new Employee1() { Name = "test1" };
            Employee1 objj3 = new Employee1() { Name = "test1" };

            kobj.Message = objj1;
            kobj.display2(objj2, objj3);
            //klm<check> emp1 = new klm<check>(); ////CompileTime Error, as check is not a derived class of InterfaceEx

            Console.WriteLine();
            Console.WriteLine("--6) U generic constraint--------------");
            Console.WriteLine();

            nop<Employee1,interfaceEx> iobj = new nop<Employee1,interfaceEx>();

            //nop<customer,interfaceEx> iobj = new nop<customer,interfaceEx>(); ////CompileTime Error, as Customer is not Implement the InterfaceEx Interface i.e. T does not Implements U

            iobj.Message = objj1;
            iobj.display2(objj2, objj3);

            Console.WriteLine();
            Console.WriteLine("--7) Multiple generic constraint--------------");
            Console.WriteLine();

            //qrs<int,string> qobj = new qrs<int,string>(); // it will give error because T - is cosntraint is class and X constrains is struct
            qrs<string,int> qobj = new qrs<string,int>();
            qobj.Message = "Hi";
            qobj.display2("Akshay", 01);

        }
    }

    //Class generic constraint - Note [type argument should be reference type and param constrcutor cannot create, default const you can create]
    public class abc<T> where T : class
    {
        public T Message;

        //public abc(T a)
        //{
        //    Console.WriteLine("This is constructor");
        //}
        public void showMessage(T param1, T param2)
        {
            Console.WriteLine("Message: " + Message);
            Console.WriteLine("Param1: " + param1);
            Console.WriteLine("Param2: " + param2);
        }
    }

    //Struct generic constraint
    public class def<T> where T : struct
    {
        //public T calculator(T num1, T num2)
        //{
        //    T sum = num1 + num2; // here we cannot use + or anu operator with T why?
        //    Console.WriteLine("");
        //    return sum;
        //}
        public T Message;
        public void Display(T param1, T param2)
        {
            Console.WriteLine("Message :" + Message);
            Console.WriteLine("Param1 :" + param1);
            Console.WriteLine("Parma2 :" + param2);
        }
    }

    //New() generic constraint
    public class efg<T> where T : new()
    {
        public T Message;
        public void display2(T param1, T param2)
        {
            Console.WriteLine("Message : " + Message);
            Console.WriteLine("Param1 : " + param1);
            Console.WriteLine("Param2 : " + param2);
        }
    }

    //BaseClass generic constraint
    public class hij<T> where T : baseEmp
    {
        public T Message;
        public void display2(T param1, T param2)
        {
            Console.WriteLine("Message : " + Message);
            Console.WriteLine("Param1 : " + param1);
            Console.WriteLine("Param2 : " + param2);
        }
    }

    //Interface generic constraint
    public class klm<T> where T : interfaceEx
    {
        public T Message;
        public void display2(T param1, T param2)
        {
            Console.WriteLine("Message : " + Message);
            Console.WriteLine("Param1 : " + param1);
            Console.WriteLine("Param2 : " + param2);
        }
    }

    //U generic constraint
    public class nop<T,U> where T : U  // Note  -  here two argument class creation time
    {
        public T Message;
        public void display2(T param1, U param2) // Note  - 1st is T, 2nd is U in parameter
        {
            Console.WriteLine("Message : " + Message);
            Console.WriteLine("Param1 : " + param1);
            Console.WriteLine("Param2 : " + param2);
        }
    }

    //Multiple generic constraint
    public class qrs<T, X> where T : class where X : struct  // Note  -  here two argument class creation time
    {
        public T Message;
        public void display2(T param1, X param2) // Note  - 1st is T, 2nd is U in parameter
        {
            Console.WriteLine("Message : " + Message);
            Console.WriteLine("Param1 : " + param1);
            Console.WriteLine("Param2 : " + param2);
        }
    }
    public class city
    {
        public string Name { get; set; }
        public string Location { get; set; }
    }

    public class customer
    {
        public string name { get; set; }
        public string location { get; set; }
        public customer(string p1, string p2)
        {
            name = p1;
            location = p2;
        }
    }

    public class baseEmp
    {
        public void basemethod()
        {
            Console.WriteLine("This is base method.");
        }
    }

    public interface interfaceEx
    {
    }
    public interface interfaceEx1
    {
    }
    public class check
    {
        public string name { get; set; }
    }
    public class Employee : baseEmp
    {
        public string Name { get; set; }
    }

    public class Employee1 : interfaceEx,interfaceEx1
    {
        public string Name { get; set; }
    }
}