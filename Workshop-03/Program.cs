//Workshop-03 ayan

using System.Diagnostics;


namespace worshopp3
{

    class Tasks
    {
        public static void Main(string[] args)
        {
            //task1
            Task1 calculation = new Task1();
            calculation.Add(8, 6);
            calculation.Substract(15, 10);
            calculation.Multiply(1, 4);
            calculation.Divide(8, 2);
            OddEvenFinder check = new OddEvenFinder();
            check.OddEven(9);

            //task2
            NullOperation nullCheck = new NullOperation();
            nullCheck.PerformNullChecks();

            // task3
            Console.WriteLine("Enter age");
            string input = Console.ReadLine();
            IfElse ifElse = new IfElse();
            ifElse.Check(int.Parse(input));

            //task4
            Console.WriteLine("Enter day from 1-7");
            String input2 = Console.ReadLine();
            Switch day = new Switch();
            day.switchcase(int.Parse(input2));

            //task5
            Console.WriteLine("Enter a number");
            String input3 = Console.ReadLine();
            Looping loop = new Looping();
            loop.loop(int.Parse(input3));

            //task6
            Console.Write("Enter a number: ");
            String input4 = Console.ReadLine(); ;
            TryCatch tryCatch = new TryCatch();
            tryCatch.Try(int.Parse(input4));
            Console.Write("Enter your password: ");
            string password = Console.ReadLine();
            tryCatch.PasswordP(password);


        }
    }
}