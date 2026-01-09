namespace Parameterized_Constructor
{

    public class paramConstr
    {
        public paramConstr(int num1)
        {
            int x = 10;
            x = x + num1;
            Console.WriteLine(x);
        }
    }

    public class Employee
    {
        int _id;
        string _name;
        int _age;
        string _gender;
        string _add;
        public Employee(int id, string name, int age, string gender, string add)
        {
            _id = id;
            _name = name;
            _age = age;
            _gender = gender;
            _add = add;
        }
        public Employee(int a)
        {
            Console.WriteLine(a);
        }

        //public Employee(int b)
        //{

        //}
        public void ShowData()
        {
            Console.WriteLine("Employee Id is: " + _id);
            Console.WriteLine("Employee Name is: " + _name);
            Console.WriteLine("Employee Age is: " + _age);
            Console.WriteLine("Employee Gender is: " + _gender);
            Console.WriteLine("Employee Address is: " + _add);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            paramConstr obj = new paramConstr(40);

            //2
            Employee empObj = new Employee(1, "Akshay", 22, "Male", "Goregaon");
            empObj.ShowData();
        }
    }
}