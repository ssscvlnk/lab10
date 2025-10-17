namespace lab10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var monster = new
            //{
            //    Name = "Dragon",
            //    Level = 500,
            //    HP = 30_000,
            //    Damage = 15_000,
            //    IsBoss = true
            //};
            //Console.WriteLine(monster.Name);
            //var products = new[]
            //{
            //    new { Name = "Milk", Price = 100, Category = "Products" }
            //    new { Name = "Milk", Price = 100, Category = "Products" }
            //};
            //foreach (var product in products) {
            //    Console.WriteLine($"{product.Name}, {product.Price}, {product.Category}");
            //}
            //Student student = new();
            //student.Name = "Polina";
            //student.University = "VolSU";
            //student.SayHello();
            //Person person = new();
            //person.Name = "Ivan";
            //person.SayHello();
            //Dog dog = new Dog { Name ="Тузик" };
            //Cat cat = new Cat { Name = "Барсик" };
            //dog.Info();
            //dog.MakeSound();
            //cat.Info();
            //cat.MakeSound();
        //    List<ISound> sounds = new List<ISound>
        //    {
        //        new Bird(),
        //        new Phone(),
        //    };
        //    foreach (var sound in sounds)
        //    {
        //        sound.MakeSound();
        //    }
        //}
    }
    class Person
    {
        public string Name { get; set; }
        public virtual void SayHello()
        {
            Console.WriteLine($"Hello, {Name}");
        }
    }
    class Student : Person
    {
        public string University { get; set; }
        public override void SayHello()
        {
            base.SayHello();
            Console.WriteLine($"Я учусь в {University}");
        }
    }
}
