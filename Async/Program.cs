namespace Async
{
    internal class Program
    {
        static async Task Main()
        {
            Console.WriteLine("1. Включили чайник");
            Task boilTask = BoilWaterAsync();
            Task slicetask = SliceLemonAsync();
            await Task.WhenAll(boilTask, slicetask);
            Console.WriteLine("4. Завариваем чай");

        }
        static async Task BoilWaterAsync()
        {
            Console.WriteLine("2. Кипятим воду. Ждём 3 секунды...");
            await Task.Delay(3000);
            Console.WriteLine("Вода закипела!");
        }
        static async Task SliceLemonAsync()
        {
            Console.WriteLine("3. Режем лимон. Ждем 2 секунды");
            await Task.Delay(2000);
            Console.WriteLine("Лимон порезан");
        }
    }
}
