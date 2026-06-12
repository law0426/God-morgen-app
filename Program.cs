Console.WriteLine("Hello, World!");




//Allow branching?
//Such change name? Change age? Check time. Exit? Yeah.
//

bool nameAdded = false;
bool ageAdded = false;
string name = null;
int age = 0;
//valid agerange?
string exitCommand = "exit";

//ERROR MESSAGES
//string errMessageAge = "Invalid input. Please try again.";

//OVERVIEW:
// ProgramStart();
// TryGetMainMenu();
// PromptForName();
// PromptForAge();
// MainMenu();
// CheckTime();
// Greet();
// ParseInput(); //Canibalize readline. if it contains "exit" at any point, GIT OUT.

ProgramStart();

void ProgramStart()
{
    Console.WriteLine("Press enter to start program, or type 'exit' to exit the program at any time.");
    ParseInput();
    TryGetMainMenu();
}
void PromptForName()
{
    Console.WriteLine("Please enter name");
    var input = ParseInput();
    if(input != null && input is string)
    {
        name = input;
        nameAdded = true;
    }
    else
    {
        InvalidInputMessage();
    }
    TryGetMainMenu();
}
void PromptForAge()
{
    Console.WriteLine("Please enter integer type number for age.");
    var input = ParseInput();
    if(input != null && input is string)
    {
        if(int.TryParse(input, out int result))
        {
            age = result;
            ageAdded = true;
        }
        else InvalidInputMessage();
    }
    else
    {
        InvalidInputMessage();
    }
    TryGetMainMenu();
}
void InvalidInputMessage()
{
    Console.WriteLine("Invalid input. Please try again.");
    ParseInput();
}

void TryGetMainMenu()
{
    if (nameAdded)
    {
        if (ageAdded)
        {
            MainMenu();
        }
        else PromptForAge();
    }
    else PromptForName();
}
void MainMenu()
{
    Console.WriteLine("Welcome to the main menu. Please input a number representing the following available options:");
    Console.WriteLine($"1) Change current name: {name}");
    Console.WriteLine($"2) Change current age: {age}");
    Console.WriteLine($"3) Receive your very own special customized greeting, dear, {name}!");
    Console.WriteLine($"4) Exit program");
    //string input = ParseInput();
    //SelectionChecker(input);
    SelectionChecker(ParseInput());
}
void SelectionChecker(string input)
{
    switch (input)
    {
        case "1":
            PromptForName();
            break;
        case "2":
            PromptForAge();
            break;
        case "3":
            Greet();
            break;
        case "4":
            tryExit();
            break;
        default:
            InvalidInputMessage();
            //Return to main menu:
            TryGetMainMenu();
            break;
    }
}

void CheckTime()
{
    //This should be called via Greet();
}
void Greet()
{
    //Consolewriteline greeting with custom modifiers including time.
}
//TODO: Replace readlines with this method.
string ParseInput()
{
    //should this Actually receive the console.readline? I think I want to see what happens when I don't.
    string input = Console.ReadLine();
    if(input != null && input.Equals(exitCommand))
    {
        tryExit();
        return input;
    }
    else return input;
}
void tryExit()
{
    Console.WriteLine("The application will now shut down.");
    Console.ReadLine();
    //Environment.Exit(); ??
}