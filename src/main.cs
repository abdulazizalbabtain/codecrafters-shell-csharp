class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("$ ");
            var input = Console.ReadLine();
            if (input.ToLower() == "exit")
            {
                break;
            }
            
            Console.WriteLine($"{input}: command not found");
        }
    }
}