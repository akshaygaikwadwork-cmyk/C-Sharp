namespace InstanceClass
{
    class abc
    {
        public int a;

    }

    class cd
    {
        public int a;
        public int b;

        public int sum(int a, int b)
        {
            this.a = a;
            this.b = b;
            return this.a + this.b;
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Different ways to create class object

            //First
            Console.WriteLine("------------------------------ First Way------------------------------");
            abc obj = new abc();
            Console.WriteLine(obj.a); // it return zero because variable has not value so remember there always default constructor in the class.

            //Second
            Console.WriteLine("------------------------------ Second Way------------------------------");
            cd obj2 = new cd();
            Console.WriteLine(obj2.sum(3, 2));

            cd obj3; // reference variable/object
            obj3 = obj2; 

            obj3.a = 1;
            obj3.b = 2;
            Console.WriteLine(obj2.a);

            //Third
            Console.WriteLine("------------------------------ Third Way------------------------------");
            cd[] cds = new cd[8]; // so here i give/fixed the object creation time size i.e - 4
            cds[0] = new cd();
            cds[1] = new cd();
            cds[2] = new cd();
            cds[3] = new cd();

            cds[4] = new cd();

            Console.WriteLine(cds[0].sum(4,5));
            Console.WriteLine(cds[1].sum(5,7));
            Console.WriteLine(cds[2].sum(6,3));
            Console.WriteLine(cds[3].sum(4,6));

            cds[4] = cds[3];

            Console.WriteLine(cds[3].sum(cds[3].a, cds[3].b)); // note - here is i refer
            Console.WriteLine(cds[3].sum(cds[3].a, cds[3].b)); // note - here is i refer

        }
    }
}