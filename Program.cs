Console.WriteLine("Hello, World!");




//Allow branching?
//Such change name? Change age? Check time. Exit? Yeah.
//

bool nameAdded = false;
bool ageAdded = false;
string name = "Name not added yet.";
int age = 0;
//valid agerange?
string exitCommand = "exit";




//ERROR MESSAGES
//string errMessageAge = "Invalid input. Please try again.";

//MESSAGES
//Start

//Nameprompt

//ageprompt

//TODO: Create message object containing messages? 
//TODO: Sub category, snippet? //Should I array these?
//They could be listed - enumerator dictionary, with string return value.

Dictionary<TOD, string> greetings = new Dictionary<TOD, string>
{
    {TOD.morning, "Good morning"},
    {TOD.day, "Good day"},
    {TOD.evening, "Good evening"},
    {TOD.night, "Good night"}
};
Dictionary<AgeThresholds, string> ageComments = new Dictionary<AgeThresholds, string>
{
    {AgeThresholds.foetus, "I'm shocked your arms can reach the keyboard."},
    {AgeThresholds.adult, "Hello, human of unnotable age."},
    {AgeThresholds.midlifer, "How's the midlife crises going?"},
    {AgeThresholds.elder, "ohoh! Death approaches!"},
    {AgeThresholds.ancient, "You better make it to 100!"},
    {AgeThresholds.centenial, "Damn, a real centenial!"},
    {AgeThresholds.milenial, "Really? A Milennial?"}
};

//OLD: using TOD values instead.
// const int morning = 6;
// const int day = 12;
// const int evening = 17;
// const int night = 22; //value implied.
//Wait, hold on, enum values ARE ints, so nvm the dictionary, hard set them to the values lol.

// Dictionary<TOD, int> timesOfDay = new Dictionary<TOD, int>
// {
//     {TOD.morning, "Greeting not found"}
//     {TOD.timed, "Greeting not found"}
//     {TOD.timed, "Greeting not found"}
//     {TOD.timed, "Greeting not found"}
//     {TOD.timed, "Greeting not found"}
// };



string timedGreeting = "Greeting not found";

// string morningGreeting = "Good morning";
// string dayGreeting = "Good day";
// string eveningGreeting = "Good evening";
// string nightGreeting = "Good night";

// enum nickNames
// {
    
// }

//I've forgotten how enums work lol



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
            ParseForAge(age);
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
//Checktime should set the time related values needed for greet method. Actually, set the time related string.
void CheckTime()
{
    //This should be called via Greet();
    var currentDateTime = DateTime.Now;
    var hour = currentDateTime.Hour;
    switch (hour) //Can I reorder this from morning to night?
    {
        case >((int)TOD.night):
            timedGreeting = greetings[TOD.night];
            break;
        case >((int)TOD.evening):
            timedGreeting = greetings[TOD.evening];
            break;
        case >((int)TOD.day):
            timedGreeting = greetings[TOD.day];
            break;
        case >((int)TOD.morning):
            timedGreeting = greetings[TOD.morning];
            break;
        default:
            timedGreeting = greetings[TOD.night];
            break;
    }
}
void Greet()
{
    //Consolewriteline greeting with custom modifiers including time.
    //Checktime. Should it be gettime instead? Return what? have additional output? Maybe.

    CheckTime();
    string greeting = $"{timedGreeting}, {name}, aged {age}, at time of {DateTime.Now}";
    Console.WriteLine(greeting); //The greeting message
    Console.WriteLine("press enter to return to main menu");
    ParseInput();
    TryGetMainMenu();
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
void ParseForAge(int age)
{
    //if age is between certain values, console writeline. Actually, I hate how clunky that is. New method!
    switch (age)
    {
        case < (int)AgeThresholds.foetus:
            Write(ageComments[AgeThresholds.foetus]);
            break;
        case < (int)AgeThresholds.adult:
            Write(ageComments[AgeThresholds.adult]);
            break;
        case < (int)AgeThresholds.midlifer:
            Write(ageComments[AgeThresholds.midlifer]);
            break;
        case < (int)AgeThresholds.elder:
            Write(ageComments[AgeThresholds.elder]);
            break;
        case >= (int)AgeThresholds.centenial and < (int)AgeThresholds.milenial:
            Write(ageComments[AgeThresholds.centenial]);
            break;
        case >= (int)AgeThresholds.milenial:
            Write(ageComments[AgeThresholds.milenial]);
            break;
        default:
            Write("that age ain't real!");
            break;
    }
    ParseInput();
}
//quicker to type than console.writeline lol
void Write(string text)
{
    Console.WriteLine(text);
}

void tryExit()
{
    Console.WriteLine("The application will now shut down.");
    Console.ReadLine();
    //Environment.Exit(); ??
}

//The enum goes here? Really?
//TOD = Time of Day.
enum TOD
{
    // timed,
    morning = 6,
    day = 12,
    evening = 17,
    night = 22
}

//UP to values.
enum AgeThresholds
{
    foetus = 17,
    adult = 30,
    midlifer = 55,
    elder = 80,
    ancient = 99,
    centenial = 100,
    milenial = 1000
}


/*Notes:
state flow too manual Should probably have a way to clearly see how user navigates menus.
maybe switch cases within each? Return values from methods deciding path?
it'd be nice to just have the flow be immediately apparent in a single method, but deviation seems inevitable.

Could make it extra personable by including season, yes. Could it check weather?
Make comment on age.
<18
I'm surprised your arms are long enough to reach the keyboard
<30
well have a load'a this whippersnapper
<55
How's the back?
<90
have the sunsets started calling out to you, yet?
<100
You better make it to 100
>=100
Oh, a centenial, are we?
>=1000
Now THAT'S a milenial.

nicknames?
foetus,
average-ass human,
mid-lifer,
post-lifer,



*/