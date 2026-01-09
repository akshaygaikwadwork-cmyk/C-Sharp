namespace method_overriding
{
    class A
    {
        public virtual void Show()
        {
            Console.WriteLine("This method from class A");
        }
    }

    class B : A
    {
        public sealed override void Show()
        {
            base.Show();
            //Console.WriteLine("This is from class B");
        }
    }

    //class C : B
    //{
    //    public override void Show()    it will give error becuse sealed method cannot override reagin in another class
    //    {
    //        base.Show();
    //        //Console.WriteLine("This is from class C");
    //    }
    //}
    internal class Program
    {
        static void Main(string[] args)
        {
            A obj = new A();
            obj.Show();
            //((A)obj).Show();
        }
    }
}