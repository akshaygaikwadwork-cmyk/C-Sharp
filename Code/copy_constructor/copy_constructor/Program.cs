namespace copy_constructor
{
    public class parent_class
    {
        public string name;
        public string add;
        public parent_class(string name, string add)
        {
            this.name = name;
            this.add = add;
            
        }

        public parent_class(parent_class obj)
        {
            this.name = obj.name;
            this.add = obj.add;
            //Console.WriteLine("The name is: " + this.name + " and Address is: " + this.add);
        }

        public  string Data
        {
            get
            {
                return "The name is: " + this.name + " and Address is: "+ this.add;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            parent_class obj = new parent_class("Akshay", "Goregaon");
            parent_class obj2 = new parent_class(obj);

            Console.WriteLine(obj2.Data);
        }
    }
}