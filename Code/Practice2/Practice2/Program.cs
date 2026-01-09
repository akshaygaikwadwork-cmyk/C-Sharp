namespace Practice2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List<int> listObj = new List<int>()
            //{
            //    4,5,16,73,84,127,189,540,780
            //};

            //Console.WriteLine("Please enter some value:");
            //int target = Convert.ToInt32(Console.ReadLine());
            //int count = 0;

            //for (int i = 0; i < listObj.Count(); i++)
            //{
            //    if (target == listObj[i])
            //    {
            //        count = 1;
            //        Console.WriteLine($"Index number of entered values is : {i}");
            //    }

            //}
            //foreach (var i in listObj.Select((value,index) => (value,index)))
            //{
            //    if (target == i.value)
            //    {
            //        count = 1;
            //        Console.WriteLine($"Index number of entered values is : {i.index}");
            //    }
            //}
            //if (count == 0)
            //{
            //    Console.WriteLine("Entered number is not in List");
            //}
            Console.WriteLine();
            Console.WriteLine("-------------LinQ Example----------");

            var query = new List<Student>()
            {
                new Student {Id = 1, Name = "Akshay", SubId = 1},
                new Student {Id = 2, Name = "Satyaprakash", SubId = 2},
                new Student {Id = 3, Name = "Ganesh", SubId = 2},
                new Student {Id = 4, Name = "Vivek", SubId = 1},
                new Student {Id = 5, Name = "Pankaj", SubId = 3},
                new Student {Id = 6, Name = "Sai Pallavi", SubId = 3},
                new Student {Id = 7, Name = "Suraj", SubId = 1},
                new Student {Id = 8, Name = "Varun", SubId = 4},
                new Student {Id = 9, Name = "Vishal", SubId = 4},
                new Student {Id = 10, Name = "Samantha", SubId = 2},
                new Student {Id = 11, Name = "Allu Arjun", SubId = 4},
                new Student {Id = 12, Name = "Vijay"}
            };

            var query2 = new List<Subject>()
            {
                new Subject {SubId = 1, SubName = "Marathi"},
                new Subject {SubId = 2, SubName = "Hindi"},
                new Subject {SubId = 3, SubName = "English"},
                new Subject {SubId = 4, SubName = "Maths"}
            };

            //var list = query.ToList();
            //Select top 10 
            //var list = (from i in query
            //            select i).ToList().OrderBy(i => i.Name).Take(10);
            //foreach (var student in list)
            //{
            //    Console.WriteLine($"Student Id is - : {student.Id} and Student Name is - : {student.Name}");
            //}

            var joinQuery = (from t1 in query
                             join t2 in query2
                             on t1.SubId equals t2.SubId into tempTable
                             from t3 in tempTable.DefaultIfEmpty()
                             select new
                             {
                                 StudId = t1.Id,
                                 StudName = t1.Name,
                                 Subject = t1.SubId  == 0 ? "No data found" : t3.SubName
                             }).ToList();

            foreach (var item in joinQuery)
            {
                Console.WriteLine($"Student Id is - : {item.StudId}, Student Name is - : {item.StudName} and Subject is - : {item.Subject}");
            }
        }
    }
}
