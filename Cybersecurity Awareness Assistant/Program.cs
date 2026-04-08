using System;

namespace CybersecurityBot
{
    class Program
    {
        static void Main(string[] args)
        {
            //1. Voice Greeting
            VoiceGreeting.Play();

            //2. ASCII Art
            UIHelper.ShowHeader();

            // 3. Ask Name
            Console.Write("Please enter your name: ");
            string userName = Console.ReadLine();
            Console.WriteLine("-------------------------------------");

            UIHelper.TypeText($"\nHello {userName}! Welcome to the Cybersecurity Awareness Bot.");

            // 4. Chatbot Object
            Chatbot bot = new Chatbot();

            // 5. Chat Loop
            while (true)
            {
                Console.Write("\nAsk a question (type 'exit' to quit): ");
                string input = Console.ReadLine().ToLower().Trim();

                if (input == "exit")
                {
                    Console.WriteLine("Goodbye!");
                    break;
                }

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Please enter a valid question.");
                    continue;
                }

                string response = bot.GetResponse(input);
                UIHelper.TypeText(response);
            }
        }
    }
}