namespace challenge_session_5
{
    internal class Program
    {
        static void calc(int value1 , int value2 , string operation)
        {
            switch(operation)
            {
                case  "+" :
                        Console.WriteLine($"{value1} + {value2} = { value1 + value2}");
                    break;

                case "-":
                    Console.WriteLine($"{value1} - {value2} = {value1 - value2}");
                    break;
                case "*":
                    Console.WriteLine($"{value1} * {value2} = {value1 * value2}");
                    break;
                case "/":
                    Console.WriteLine($"{value1} / {value2} = {value1 / value2}");
                    break;
                default:
                    Console.WriteLine("invalid operation");
                    break;

            }

        }



        static void Main()
        {
            Console.WriteLine("Enter Value 1:- ");
            int value_1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Value 2:- ");
            int value_2= Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Operation:- ");
            string operation = Console.ReadLine();
            
            calc(value_1 , value_2 , operation);
        }
    }
}
