ShowMainMenu();

static void ShowMainMenu()
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("==================================");
        Console.WriteLine("          JUSTICE LEAGUE");
        Console.WriteLine("==================================");
        Console.WriteLine();
        Console.WriteLine("Justice. Support. Hope.");
        Console.WriteLine();
        Console.WriteLine("Welcome to Justice League!");
        Console.WriteLine();
        Console.WriteLine("1. Find Legal Information");
        Console.WriteLine("2. Explore Reported Cases");
        Console.WriteLine("3. Find a Lawyer");
        Console.WriteLine("4. Get Help and Support");
        Console.WriteLine("5. Exit");
        Console.WriteLine();
        Console.Write("Choose an option: ");

        string? input = Console.ReadLine();
        if (input is null)
        {
            Console.WriteLine();
            Console.WriteLine("Thank you for visiting Justice League.");
            return;
        }

        if (!int.TryParse(input, out int choice))
        {
            ShowError("Please choose a valid option.");
            continue;
        }

        switch (choice)
        {
            case 1:
                ShowSection("Legal Information", "Access trusted legal resources, rights information, and guidance for common legal issues.");
                break;

            case 2:
                ShowSection("Reported Cases", "Review highlighted and reported case summaries to better understand similar legal situations.");
                break;

            case 3:
                ShowSection("Find a Lawyer", "Connect with qualified legal professionals and legal aid support services.");
                break;

            case 4:
                ShowSection("Help and Support", "Find emergency services, counseling, and community support resources.");
                break;

            case 5:
                Console.WriteLine();
                Console.WriteLine("Thank you for visiting Justice League.");
                return;

            default:
                ShowError("Please choose a valid option.");
                break;
        }

        Console.WriteLine();
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }
}

static void ShowSection(string title, string description)
{
    Console.Clear();
    Console.WriteLine($"{title}");
    Console.WriteLine(new string('=', title.Length));
    Console.WriteLine();
    Console.WriteLine(description);
}

static void ShowError(string message)
{
    Console.WriteLine();
    Console.WriteLine(message);
    Console.WriteLine();
    Console.WriteLine("Press Enter to try again...");
    Console.ReadLine();
}
