using System;
using System.Timers;

class Program
{
    static System.Timers.Timer timer;

    static void Main()
    {
        timer = new System.Timers.Timer(1000);
        timer.Elapsed += OnTimedEvent;
        timer.AutoReset = true;
        timer.Enabled = true;

        Console.WriteLine("Натисніть Enter для виходу...");
        Console.ReadLine();
    }

    private static void OnTimedEvent(object sender, ElapsedEventArgs e)
    {
        Console.Clear();
        Console.WriteLine("Поточний час:");
        Console.WriteLine(DateTime.Now.ToString("HH:mm:ss"));
    }
}