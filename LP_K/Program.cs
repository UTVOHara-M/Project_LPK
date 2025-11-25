using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Title = "Linkin Park - Numb ";
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.BackgroundColor = ConsoleColor.Black;
        Console.Clear();

        Console.WriteLine(@"
   ╔══════════════════════════════════════════════════╗
   ║                 LINKIN PARK – NUMB               ║
   ╚══════════════════════════════════════════════════╝
");
        Console.WriteLine("   Нажмите любую клавишу для старта...");
        Console.ReadKey(true);
        Console.Clear();
    

        KaraokeExact("I'm tired of being what you want me to be", 
            560, 480, 480, 480, 500, 520, 600, 800);

        KaraokeExact("Feeling so faithless lost under the surface",
            560, 500, 480, 520, 520, 600, 900);

        KaraokeExact("Don't know what you're expecting of me",
            580, 500, 500, 560, 600, 900);

        KaraokeExact("Put under the pressure of walking in your shoes",
            560, 480, 520, 480, 500, 520, 650, 900);

        KaraokeExact("(Caught in the undertow just caught in the undertow)",
            400, 480, 480, 480, 480, 480, 520, 480, 600, 1000);

        KaraokeExact("Every step that I take is another mistake to you",
            560, 480, 480, 480, 500, 520, 520, 600, 900);

        KaraokeExact("(Caught in the undertow just caught in the undertow)",
            400, 480, 480, 480, 480, 480, 520, 480, 600, 1200);

        // Кульминация — самый эмоциональный момент
        Thread.Sleep(800);

        KaraokeExact("I've    become    so    numb", 800, 800, 800, 1400);
        KaraokeExact("I     can't    feel    you    there", 800, 800, 800, 800, 1600);
        KaraokeExact("Become    so    tired", 900, 900, 1800);
        KaraokeExact("So    much    more    aware", 900, 900, 900, 1800);
        KaraokeExact("I'm    becoming    this", 900, 900, 2000);
        KaraokeExact("All    I    want    to    do", 800, 700, 700, 700, 800, 1800);
        KaraokeExact("Is    be    more    like    me", 900, 800, 800, 800, 900, 1800);
        KaraokeExact("And    be    less    like    you", 1000, 900, 900, 900, 2200);

       

        Console.ResetColor();
        Console.ReadKey();
    }

    static void KaraokeExact(string line, params int[] delays)
    {
        string[] words = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        Console.ForegroundColor = ConsoleColor.White;

        for (int i = 0; i < words.Length; i++)
        {
            // Спетые слова — серые
            Console.ForegroundColor = ConsoleColor.DarkGray;
            for (int j = 0; j < i; j++)
                Console.Write(words[j] + " ");

            // Текущее слово — ярко-жёлтое
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(words[i]);

            // Остальные — белые
            Console.ForegroundColor = ConsoleColor.White;
            for (int j = i + 1; j < words.Length; j++)
                Console.Write(" " + words[j]);

            Console.SetCursorPosition(0, Console.CursorTop);
            
            int delay = (i < delays.Length) ? delays[i] : 600;
            Thread.Sleep(delay);
        }

        // Финальная строка — вся белая
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(line);
        Thread.Sleep(300);
    }
}