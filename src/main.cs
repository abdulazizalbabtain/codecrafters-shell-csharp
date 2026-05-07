class Program
{

    private static Dictionary<string, Action<string[]>> commands = new Dictionary<string, Action<string[]>>()
    {
        {"exit", args => Environment.Exit(0)},
        {"echo", args => Console.WriteLine(string.Join(" ", args))},
        {"type", args =>
        {
            if(args.Any(e => e == "exit" || e == "echo" || e == "type"))
            {
                Console.WriteLine($"{args[0]} is a shell builtin");
            } else
            {
                Console.WriteLine($"{args[0]}: command not found");
            }
        }}
    };

    static void Main()
    {
        while (true)
        {
            Console.Write("$ ");

            var input_command = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input_command))
            {
                Console.WriteLine($"{input_command}: command not found");
                continue;
            }

            var parts = input_command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var command = parts[0].ToLower();

            if (string.IsNullOrWhiteSpace(command))
            {
                Console.WriteLine($"{command}: command not found");
                continue;
            }

            var args = parts.Skip(1).ToArray();

            if(commands.TryGetValue(command, out var action))
            {
                action(args);
            }
            else
            {
                Console.WriteLine($"{command}: command not found");
            }
        }
    }
}