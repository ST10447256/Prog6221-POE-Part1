using System;
using System.Threading;

namespace CybersecurityBot
{
    // This class handles the console design and effects
    class UIHelper
    {
        public static void ShowHeader()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(@"
            /========================================\
            ||   CYBERSECURITY AWARENESS BOT         ||
            \========================================/
            ");

            Console.ResetColor();

            Console.WriteLine("============================================\n");
        }

        // Typing effect method
        public static void TypeText(string message)
        {
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(20); // small delay for effect
            }
            Console.WriteLine();
        }
    }
}