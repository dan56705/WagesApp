namespace WagesApp
{
    public class Program
    {
        // Global variables
        // Constants
        public const decimal PAYRATE = 22.0m;
        public static readonly IReadOnlyCollection<decimal> TAXRATES = new List<decimal> { .075m, 0.08m}.AsReadOnly();
        public static readonly int BONUS = 5, BONUSCONDITION = 30;





        static void Main(string[] args)
        {
            // Display App Title Screen
            Console.WriteLine("___       __                               _______                 \r\n__ |     / /_____ _______ _____________    ___    |_______________ \r\n__ | /| / /_  __ `/_  __ `/  _ \\_  ___/    __  /| |__  __ \\__  __ \\\r\n__ |/ |/ / / /_/ /_  /_/ //  __/(__  )     _  ___ |_  /_/ /_  /_/ /\r\n____/|__/  \\__,_/ _\\__, / \\___//____/      /_/  |_|  .___/_  .___/ \r\n                  /____/                          /_/     /_/      ");
            // Repeat OneEmployee() until all employee pay slips have been generated

        }

    }
}
