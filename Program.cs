namespace CLI_Calculator
{
    class Program
    {
        static string InputManager(string operation)
        {
            List<char> authorizedChars = "0123456789+-*/().".ToList();
            
            operation = operation.Replace(" ", "");
            for (int i = 0; i < operation.Length; i++)
            {
                if (!authorizedChars.Contains(operation[i]))
                {
                    Console.WriteLine("Veuillez entrer des caractères valides");
                    Main();
                }
            }
            return operation;
        }
        
        static void Main()
        {
            Console.WriteLine("Veuillez entrer votre calcul");
            string operation = Console.ReadLine();
            Console.WriteLine(InputManager(operation));
        }
    }
}