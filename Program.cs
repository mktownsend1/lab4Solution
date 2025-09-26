//main
using System.ComponentModel.DataAnnotations;

string userChoice = GetMenuChoice();
while(userChoice != "2"){
    if(userChoice == "1"){
        GetRandomShape();
    }
    else{
        System.Console.WriteLine("Invalid input");
    }
    userChoice = GetMenuChoice();
}
System.Console.WriteLine("I'M GONNA WRECK IT!!");
//end main

static string GetMenuChoice(){
    System.Console.WriteLine("Please enter your menu choice (1-2)\n1. Get Random Shape\n2. Exit");
    return Console.ReadLine();
}

static void GetRandomShape(){
    Random random = new Random();
    int randomNum = random.Next(4);
    int randomRows = random.Next(5,9);
    switch(randomNum){
        case 0:
            DisplayBrickWall(randomRows);
            break;
        case 1:
            DisplayWindow(randomRows);
            break;
        case 2:
            DisplayLadder();
            break;
        default:
            DisplayScaffold();
            break;
    }
}

static void DisplayBrickWall(int randomRows){
    Random rand = new Random();
    for (int i = 0; i < randomRows; i++)
    {
        for (int j = 0; j < randomRows; j++)
        {
            if (rand.Next(0, randomRows) == 0)
                Console.Write("     ");
            else
                Console.Write("[===]");
        }
        System.Console.WriteLine();
    }
}

static void DisplayWindow(int randomRows){
    for(int i = 0; i < randomRows; i++){
        for(int j = 0; j < i+1 ; j++){
            System.Console.Write("[  ]");
        }
        System.Console.WriteLine();
    }
}

static void DisplayLadder(){
    System.Console.WriteLine("Ladder");
    System.Console.WriteLine(@"
            |      |
            |------|
            |      |
            |------|
            |      |
            |------|
            |      |
            |------|
            |      |
            |------|
            |      |
");
}

static void DisplayScaffold(){
    System.Console.WriteLine("Scaffold");
    System.Console.WriteLine(@"
        | \    / |
        |  \  /  |
        |   XX   |
        |  /  \  |
        | /    \ |
        | \    / |
        |  \  /  |
        |   XX   |
        |  /  \  |
        | /    \ |
");
}