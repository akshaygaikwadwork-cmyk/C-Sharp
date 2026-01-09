namespace lengthOfLastWord
{
    internal class Program
    {
        public void display(string s)
        {
            //1st way
            s = s.Trim();
            string[] a = s.Split(' ');
            if (a.Length > 1)
            {
                int count = 0;
                for (int i = 0; i < a.Length; i++)
                {
                    count++;
                    if ((a.Length - 1) == count)
                    {
                        Console.WriteLine(a[a.Length - 1].Length);
                        break;
                    }
                }
            }
            else
            {
                Console.WriteLine(s.Length);
            }

            //2nd Way
            //string[] subs = s.Split(' ');

            //int output = 0;

            //output = subs[subs.Length - 1].Length;

            //for (int i = 2; output == 0; i++)
            //{
            //    if (output == 0)
            //    {
            //        output = subs[subs.Length - i].Length;
            //    }
            //}

            //Console.WriteLine(output);

            //3rd way
            //string[] words = s.Split(" ", StringSplitOptions.RemoveEmptyEntries);
            //int lengthOfWords = words.Length - 1;
            //Console.WriteLine(words[lengthOfWords].Length);
        }
        static void Main(string[] args)
        {
            Program obj = new Program();
            obj.display(" aggdg ");
            obj.display("a");
            obj.display("");
            obj.display(" ");
            obj.display(" dgg");
            obj.display(" sdfs sfsdf sdsf sgsfshhv ef sr");
            obj.display(" sdfs sfsdf sdsf sgsfshhv ef sr           ");

        }
    }
}