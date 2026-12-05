// This is a collection of all my tools. my login manager, my calculator, my note taker and many more to come.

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
        Console.Write("What command do you want to run? calculator, notetaker, and exit are available. ");
        string command = Console.ReadLine().ToLower();

        if (command == "calculator") // Calculator
        {
            Console.WriteLine("Starting calculator...");

            while (true)
            {
                Console.Write("What calculator command do you want to run? newcalc, exit are available. ");
                string calccommand = Console.ReadLine().ToLower();

                if (calccommand == "newcalc")
                {
                    Console.WriteLine("Enter your first number:");
                    int nb1 = int.Parse(Console.ReadLine());

                    Console.WriteLine("Enter your second number:");
                    int nb2 = int.Parse(Console.ReadLine());

                    int sum = nb1 + nb2;
                    Console.WriteLine("The sum is: " + sum);
                }
                else if (calccommand == "exit")
                {
                    Console.WriteLine("Exiting calculator...");
                    break;
                }
                else
                {
                    Console.WriteLine("Unknown Command.");
                }
            }
        }
        else if (command == "notetaker") // Note taker
        {
            Console.WriteLine("Starting notetaker...");

            Console.WriteLine("Enter a note: ");
            string note = Console.ReadLine();

            Console.WriteLine("Noted.");

            while (true)
            {
                Console.Write("What note command do you want to run? newnote, listall, exit are available. ");
                string notecommand = Console.ReadLine().ToLower();

                if (notecommand == "newnote")
                {
                    Console.WriteLine("Enter a note: ");
                    note += "\n" + Console.ReadLine();
                    Console.WriteLine("Noted.");
                }
                else if (notecommand == "listall")
                {
                    Console.WriteLine(note);
                }
                else if (notecommand == "exit")
                {
                    Console.WriteLine("Exiting notetaker...");
                    break;
                }
                else
                {
                    Console.WriteLine("Unknown Command.");
                }
            }
        }
        else if (command == "exit")
        {
            Console.WriteLine("Goodbye!");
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
