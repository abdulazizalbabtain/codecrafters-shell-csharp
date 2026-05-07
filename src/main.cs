class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("$ ");
            var command = Console.ReadLine();
            if (command.ToLower().Equals("exit"))
            {
                break;
            } 
            if (command.ToLower().StartsWith("echo "))
            {
                Console.WriteLine(command.Substring(5));
                continue;
            }
            
            Console.WriteLine($"{command}: command not found");
        }
    }
}