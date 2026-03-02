namespace Topic_7._2___For_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Part3();
        }
        public static void Part1()
        {
           Random number = new Random();
            int random =
            number.Next(12323);


            Console.WriteLine("Type a message, and I'll display it five times.");
            Console.WriteLine("Message: ");
            String message = Console.ReadLine();
            for (int i = 2; i <= random; i = i + 2)
            {
                Console.WriteLine(i + ". " + message);
            }
            Console.ReadLine();

        }
        public static void Part2()
        {
            int num1;
            Console.WriteLine("Give me a number!");
            int.TryParse(Console.ReadLine(), out num1);
            for (int i = 0; i <= num1; i = i + 1)

                    Console.Write(i + " ");
        }
        public static void Part3()
        {
            int num1, num2, num3;
            Console.WriteLine("Give me a small whole number!");
            int.TryParse(Console.ReadLine(), out num1);
            Console.WriteLine("give me a bigger whole number");
            int.TryParse( Console.ReadLine(), out num2);
            Console.WriteLine("give me a small whole number");
            int.TryParse(Console.ReadLine(), out num3);
            for (int i = num1; i<= num2; i = i + num3)
            {
                Console.Write( i+" ");
            }

        }
    }
}
