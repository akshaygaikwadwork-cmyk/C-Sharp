using System.Linq;

namespace example1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> fruitList = new List<string>
    {
        "Apple",
        "Banana",
        "Mango"
    };

            List<string> VegitableList = new List<string>
            {
        "Tomato",
        "Onion",
        "Potato"
    };

            List<string> VehicleList = new List<string>
            {
        "Tata",
        "Mahindra",
        "Ola"
    };

            List<string> MultiList = new List<string>();
            MultiList.Add("fruitList");
            MultiList.Add("VegitableList");
            MultiList.Add("VehicleList");

            for (int i = 0; i < MultiList.Count(); i++)
            {
                Console.WriteLine(MultiList[i]);
                Console.WriteLine();

                if (MultiList[i] == "fruitList")
                {
                    for (int j = 0; j < fruitList.Count(); j++)
                    {
                        Console.WriteLine(fruitList[j]);
                    }
                    Console.WriteLine();
                }
                if (MultiList[i] == "VegitableList")
                {
                    for (int j = 0; j < VegitableList.Count(); j++)
                    {
                        Console.WriteLine(VegitableList[j]);
                    }
                    Console.WriteLine();
                }
                if (MultiList[i] == "VehicleList")
                {
                    for (int j = 0; j < VehicleList.Count(); j++)
                    {
                        Console.WriteLine(VehicleList[j]);
                    }
                    Console.WriteLine();
                }

            }

        }
    }
}
