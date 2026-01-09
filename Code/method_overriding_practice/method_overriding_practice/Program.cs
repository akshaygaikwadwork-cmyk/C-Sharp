namespace method_overriding_practice
{
    public class GetEmpSalary
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Designation { get; set; }

        public int Salary { get; set; }

        public virtual double CalculateBonus(double Salary)
        {
            return 50000;
        }
    }


    public class Developer : GetEmpSalary
    {
        public override double CalculateBonus(double Salary)
        {
            //50000 or 20% Bonus to Developers which is greater
            double basesalary = base.CalculateBonus(Salary);
            double calculatedsalary = Salary * .20;
            if (basesalary >= calculatedsalary)
            {
                return basesalary;
            }
            else
            {
                return calculatedsalary;
            }
        }
    }


    public class Manager : GetEmpSalary
    {
        public override double CalculateBonus(double Salary)
        {
            //50000 or 25% Bonus to Developers which is greater
            double basesalary = base.CalculateBonus(Salary);
            double calculatedSalary = Salary * .25;
            if(basesalary >= calculatedSalary)
            {
                return basesalary;
            }
            else
            {
                return calculatedSalary;
            }
        }
    }

    public class Admin : GetEmpSalary
    {
        //return fixed bonus 50000
        //no need to overide the method
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            GetEmpSalary obj1 = new Developer
            {
                Id = 1,
                Name = "Akshay",
                Designation="Developer",
                Salary = 500000
            };
            double bonus = obj1.CalculateBonus(obj1.Salary);
            Console.WriteLine($"Name: {obj1.Name}, Designation: {obj1.Designation}, Salary: {obj1.Salary}, Bonus: {bonus}");

            GetEmpSalary obj2 = new Manager
            {
                Id = 1,
                Name = "Pranit",
                Designation = "Manager",
                Salary = 800000
            };
            bonus = obj2.CalculateBonus(obj2.Salary);
            Console.WriteLine($"Name: {obj2.Name}, Designation: {obj2.Designation}, Salary: {obj2.Salary}, Bonus: {bonus}");

            GetEmpSalary obj3 = new Admin
            {
                Id = 1,
                Name = "Ganesh",
                Designation = "Admin",
                Salary = 300000
            };
            bonus = obj3.CalculateBonus(obj3.Salary);
            Console.WriteLine($"Name: {obj3.Name}, Designation: {obj3.Designation}, Salary: {obj3.Salary}, Bonus: {bonus}");

            GetEmpSalary obj4 = new Developer
            {
                Id = 1,
                Name = "Vivek",
                Designation = "Developer",
                Salary = 200000
            };
            bonus = obj1.CalculateBonus(obj4.Salary);
            Console.WriteLine($"Name: {obj4.Name}, Designation: {obj4.Designation}, Salary: {obj4.Salary}, Bonus: {bonus}");
        }
    }
}