namespace Lambda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int Square(int x)
            //{
            //    return x * x;
            //}
            //Console.WriteLine(Square(5));
            //Func<int, int> square = x => x * x;
            //Console.WriteLine(square(5));
            //Button button = new Button();
            //button.OnClick += () => Console.WriteLine("Кнопка нажата");
            //button.Click();
            Func<int, int, int> sum = (a, b) => a + b;
            Console.WriteLine(sum(3,7));
            Func<int, string> numberToword = num =>
            {
                switch (num)
                {
                    case 1: return "один";
                    case 2: return "два";
                    default: return "много";
                }
            };
            Console.WriteLine(numberToword(2));
        }
    }
    public class Button
    {
        public event Action OnClick;
        public void Click()
        {
            OnClick?.Invoke();
        }
    }
}
