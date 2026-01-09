namespace generic_Class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1st Way
            Console.WriteLine("1. Following output print using normal hardcode passing datatype -");
            Console.WriteLine("------------------------------------------------------");
            checkEqual<int> obj = new checkEqual<int>();
            obj.nomrlaMethod(3, 4);
            obj.nomrlaMethod(3, 3);

            Console.WriteLine("---------x----------x---------x----------x--------x--------");
            Console.WriteLine();
            Console.WriteLine("------------------------------------------------------");

            //2nd Way
            Console.WriteLine("2. Following output print using Dynamic Datat Type using Oject keyword -");
            Console.WriteLine("------------------------------------------------------");
            obj.DataTypeChg_ObjectKey(3, 4);
            obj.DataTypeChg_ObjectKey(3, 3);
            obj.DataTypeChg_ObjectKey("Akshay", "AKSHAY");
            obj.DataTypeChg_ObjectKey("Akshay", "Akshay");
            obj.DataTypeChg_ObjectKey('B', 'B');
            obj.DataTypeChg_ObjectKey('B', 'b');
            obj.DataTypeChg_ObjectKey(23.45, 12.45);
            obj.DataTypeChg_ObjectKey(23.45, 23.45);
            obj.DataTypeChg_ObjectKey(true, false);
            obj.DataTypeChg_ObjectKey(true, true);

            //Note- using this Object keyword -
            //1. We get poor Performance due to boxing and unboxing. The object type needs to be converted to the value type.
            //2. Is not type-safe.

            Console.WriteLine("---------x----------x---------x----------x--------x--------");
            Console.WriteLine();
            Console.WriteLine("------------------------------------------------------");

            //3rd Way
            Console.WriteLine("3. This is best way to dynamic data type using");
            Console.WriteLine("------------------------------------------------------");

            checkEqual<int> obj1 = new checkEqual<int>();
            obj1.dynamicDataTypeChange(3, 4);
            obj1.dynamicDataTypeChange(3, 3);
            checkEqual<string> obj2 = new checkEqual<string>();
            obj2.dynamicDataTypeChange("Akshay", "AKSHAY");
            obj2.dynamicDataTypeChange("Akshay", "Akshay");
            checkEqual<char> obj3 = new checkEqual<char>();
            obj3.dynamicDataTypeChange('B', 'B');
            obj3.dynamicDataTypeChange('B', 'b');
            checkEqual<double> obj4 = new checkEqual<double>();
            obj4.dynamicDataTypeChange(23.45, 12.45);
            obj4.dynamicDataTypeChange(23.45, 23.45);
            checkEqual<bool> obj5 = new checkEqual<bool>();
            obj5.dynamicDataTypeChange(true, false);
            obj5.dynamicDataTypeChange(true, true);
        }
    }

    public class checkEqual<T>
    {
        private int num1;
        private int num2;

        private object num3;
        private object num4;

        private T num5;
        private T num6;
        public void nomrlaMethod(int num1, int num2)
        {
            this.num1 = num1;
            this.num2 = num2;
            if (num1 != num2)
            {
                Console.WriteLine($"The entered number {num1} and {num2} are not equal.");
            }
            else
            {
                Console.WriteLine($"The entered number {num1} and {num2} are equal.");
            }
        }

        public void DataTypeChg_ObjectKey(object num1, object num2)
        {
            this.num3 = num1;
            this.num4 = num2;
            if (num3 != num4)
            {
                Console.WriteLine($"The entered number {num3} and {num4} are not equal.");
            }
            else
            {
                Console.WriteLine($"The entered number {num3} and {num4} are equal.");
            }
        }

        public void dynamicDataTypeChange<T>(T val1, T val2)
        {
            // How to assign the values? 
            //this.num5 = num1;
            //this.num6 = num2;

            //Note - when you use T then operator cannot use means compare operator

            if (val1.Equals(val2))
            {
                Console.WriteLine($"The entered number {val1} and {val2} are equal.");
            }
            else
            {
                Console.WriteLine($"The entered number {val1} and {val2} are not equal.");
            }
        }
    }

}