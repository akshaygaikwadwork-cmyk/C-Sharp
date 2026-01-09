namespace GenericCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-------------------------------------------------");

            Employee emp1 = new Employee()
            {
                Name = "Akshay",
                Age = 15,
                Salary = 18000.43,
                Address = "Goregaon"
            };
            Employee emp2 = new Employee()
            {
                Name = "Varun",
                Age = 24,
                Salary = 18000.43,
                Address = "Goregaon"
            };
            Employee emp3 = new Employee()
            {
                Name = "Mangesh",
                Age = 22,
                Salary = 18000.43,
                Address = "Goregaon"
            };

            List<Employee> empListObj = new List<Employee>();
            empListObj.Add(emp1);
            empListObj.Add(emp2);
            empListObj.Add(emp3);

            //empListObj.RemoveAll(empListObj => empListObj.Age > 20);
            Console.WriteLine("-------------------------------------------------");

            Console.WriteLine("Starts With A:-  " + empListObj.Exists(emp => emp.Name.StartsWith("A")));

            Console.WriteLine("-------------------------------------------------");

            Console.WriteLine("-------------------------------------------------");

            Employee emp = empListObj.Find(e => e.Age > 20); // it will return first occurance value in case of duplicate value

            Console.WriteLine("find method -  it is showing age greater than 20 employees details " + emp.Name + " " + emp.Age + " " + emp.Address);


            Employee emp12 = empListObj.FindLast(e => e.Age > 20); // it will return first occurance value in case of duplicate value

            Console.WriteLine("findLast method -  it is showing age greater than 20 employees details " + emp12.Name + " " + emp12.Age + " " + emp12.Address);


            Console.WriteLine("findIndex method -  it is showing age greater than 20 employees index number " + empListObj.FindIndex(e => e.Age > 20));

            Console.WriteLine("findLast method -  it is showing age greater than 20 employees index number " + empListObj.FindLastIndex(e => e.Age > 20));



            List<Employee> emp123 = empListObj.FindAll(e => e.Age > 20); // it will return first occurance value in case of duplicate value

            foreach (var item in emp123)
            {
                Console.WriteLine("findAll method -  it is showing age greater than 20 employees name" + item.Name + " " + item.Age + " " + item.Address);
            }

            Console.WriteLine("-------------------------------------------------");



            Console.WriteLine("------------------Array Conversion from list to array-------------------------------");

            Employee[] empobj = empListObj.ToArray();

            Console.WriteLine("Array conversion list - ");

            Console.WriteLine("--------------------------");
            foreach (var item in empobj)
            {
                Console.WriteLine("Employee Name is: {0} Age is: {1} Salary is: {2} Address is: {3}", item.Name, item.Age, item.Salary, item.Address);
                //Console.WriteLine(item.Age);
                //Console.WriteLine(item.Salary);
                //Console.WriteLine(item.Address);
            }
            Console.WriteLine("Conversion array element to List");

            Console.WriteLine("----------------------------------");
            List<Employee> emplist = empobj.ToList();

            foreach (var item in emplist)
            {
                Console.WriteLine("Employee Name is: {0} Age is: {1} Salary is: {2} Address is: {3}", item.Name, item.Age, item.Salary, item.Address);
                //Console.WriteLine(item.Age);
                //Console.WriteLine(item.Salary);
                //Console.WriteLine(item.Address);
            }

            Console.WriteLine("-------------------------------------------------");

            foreach (var item in empListObj)
            {
                Console.WriteLine("Employee Name is: {0} Age is: {1} Salary is: {2} Address is: {3}", item.Name, item.Age, item.Salary, item.Address);
                //Console.WriteLine(item.Age);
                //Console.WriteLine(item.Salary);
                //Console.WriteLine(item.Address);
            }

            Console.WriteLine("-------------------------------------------------");


            List<int> list = new List<int>(2);
            Console.WriteLine(list.Capacity);
            list.Add(3);
            list.Add(1);
            list.Add(4);
            list.Add(2);
            list.Add(5);
            Console.WriteLine(list.Capacity);
            //list.Add ("adf");//it will give error
            Console.WriteLine("----------------");
            list.Sort();
            foreach (int i in list)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("----------------");

            List<string> name = new List<string>(2);
            Console.WriteLine(list.Capacity);
            name.Add("Akshay");
            name.Add("Vikas");
            name.Add("Rohan");
            Console.WriteLine(list.Capacity);
            name.Add("Varun");
            name.Add("Vishal");
            //list.Add ("adf");//it will give error
            Console.WriteLine(list.Capacity);

            foreach (string i in name)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("----------------");
            List<int> li1 = new List<int>();
            li1.Add(1);
            li1.Add(2);
            li1.Add(5);
            li1.Insert(0, 3);
            li1.InsertRange(3, list);
            li1.Remove(3);
            li1.RemoveAt(2);
            li1.RemoveRange(2, 3); // it will remove from 2nd index number until 3 element count
            li1.Add(5);

            Console.WriteLine("-------------------------------------------------");

            Console.WriteLine("finding index number " + li1.IndexOf(2));
            Console.WriteLine("finding index number from specified searching index number " + li1.IndexOf(5, 3));

            Console.WriteLine("-------------------------------------------------");




            foreach (var item in li1)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("---------After AddRange -------");

            li1.AddRange(list);

            foreach (var item in li1)
            {
                Console.WriteLine(item);
            }

        }
    }
}