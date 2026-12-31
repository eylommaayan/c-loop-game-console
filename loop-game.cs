using System;

namespace GameConsole
{
    class Program
    {
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            RunConsole();
        }

        // הפעולה הראשית המנהלת את התפריט ואת זרימת התוכנית
        public static void RunConsole()
        {
            int choice = 0;

            while (choice != 3)
            {
                ShowMenu();
                choice = GetValidNumber(1, 3);

                Console.WriteLine();
                switch (choice)
                {
                    case 1:
                        PlayGoldenNumber();
                        break;
                    case 2:
                        PlayRockPaperScissors();
                        break;
                    case 3:
                        Console.WriteLine("תודה ששיחקתם! להתראות.");
                        break;
                }

                if (choice != 3)
                {
                    Console.WriteLine("\nלחצו על Enter כדי לחזור לתפריט הראשי...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        // הדפסת התפריט הראשי
        public static void ShowMenu()
        {
            Console.WriteLine("=== קונסולת המשחקים ===");
            Console.WriteLine("בחרו משחק:");
            Console.WriteLine("1 - מספר הזהב");
            Console.WriteLine("2 - אבן, נייר ומספריים");
            Console.WriteLine("3 - יציאה");
            Console.Write("הבחירה שלכם: ");
        }

        // פעולת עזר לקליטת מספר תקין בטווח מבוקש
        public static int GetValidNumber(int min, int max)
        {
            int num;
            while (!int.TryParse(Console.ReadLine(), out num) || num < min || num > max)
            {
                Console.Write($"קלט לא תקין. אנא הקלידו מספר בין {min} ל-{max}: ");
            }
            return num;
        }

        // משחק 1: מספר הזהב
        public static void PlayGoldenNumber()
        {
            Console.WriteLine("--- מספר הזהב ---");
            Console.WriteLine("חשבתי על מספר בין 1 ל-100. נסו לנחש אותו!");

            int secret = rnd.Next(1, 101);
            int guess = 0;
            int attempts = 0;

            while (guess != secret)
            {
                Console.Write("הניחוש שלך: ");
                guess = GetValidNumber(1, 100);
                attempts++;

                if (guess < secret)
                {
                    Console.WriteLine("מספר הזהב גדול יותר.");
                }
                else if (guess > secret)
                {
                    Console.WriteLine("מספר הזהב קטן יותר.");
                }
                else
                {
                    Console.WriteLine($"כל הכבוד! ניחשת את המספר {secret} ב-{attempts} ניסיונות.");
                }
            }
        }

        // משחק 2: אבן, נייר ומספריים
        public static void PlayRockPaperScissors()
        {
            Console.WriteLine("--- אבן, נייר ומספריים ---");
            Console.WriteLine("בחרו מהלך: 1-אבן, 2-נייר, 3-מספריים");
            Console.Write("הבחירה שלך: ");

            int playerChoice = GetValidNumber(1, 3);
            int computerChoice = rnd.Next(1, 4);

            Console.WriteLine($"אתה בחרת: {ChoiceToString(playerChoice)}");
            Console.WriteLine($"המחשב בחר: {ChoiceToString(computerChoice)}");

            CheckRpsWinner(playerChoice, computerChoice);
        }

        // המרת מספר בחירה לטקסט
        public static string ChoiceToString(int choice)
        {
            switch (choice)
            {
                case 1: return "אבן";
                case 2: return "נייר";
                case 3: return "מספריים";
                default: return "";
            }
        }

        // בדיקה והכרזה על המנצח באבן, נייר ומספריים
        public static void CheckRpsWinner(int player, int computer)
        {
            if (player == computer)
            {
                Console.WriteLine("תיקו!");
            }
            else if ((player == 1 && computer == 3) ||
                     (player == 2 && computer == 1) ||
                     (player == 3 && computer == 2))
            {
                Console.WriteLine("ניצחת!");
                
            }
            else
            {
                Console.WriteLine("המחשב ניצח הפעם.");
            }
        }
    }
}