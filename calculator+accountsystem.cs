// Username maker
Console.WriteLine("Create a username:");
string username = Console.ReadLine();

// Password maker
Console.WriteLine("Create a password:");
string password = Console.ReadLine();

Console.Clear();

// Username asker
Console.WriteLine("What is your username?");
string usernameask = Console.ReadLine();

// Password asker
Console.WriteLine("What is your password?");
string passwordask = Console.ReadLine();

// Login
if (usernameask == username && passwordask == password)
{
    Console.WriteLine("Welcome to your account.");

    // Commands
    while (true)
    {
        Console.Write("What command do you wanna run? ");
        string command = Console.ReadLine().ToLower();

        if (command == "calculator")
        {
            Console.WriteLine("Calculator started!");

            // First number
            Console.WriteLine("Enter your first number:");
            int nb1 = int.Parse(Console.ReadLine());

            // Second number
            Console.WriteLine("Enter your second number:");
            int nb2 = int.Parse(Console.ReadLine());

            // Calculate
            int sum = nb1 + nb2;
            Console.WriteLine("The sum is: " + sum);
        }
        else if (command == "exit")
        {
            break;
        }
        else
        {
            Console.WriteLine("Unknown Command.");
        }
    }
}
else
{
    Console.WriteLine("Login Failed.");
}