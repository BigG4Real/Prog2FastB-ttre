//---IMPORTANT---\\ 
//The class diagram is in the ClassDiagram.png

//All diffrent using
#region All of using
using Pokemon;
#endregion

//The game loop where it starts
#region Start game loop
//Makes the game loop class
GameLoop game = new GameLoop();
//Use to know when the player is done with the game
bool stopPlaying = false;
//A loop that can run as long the player want to
while (!stopPlaying)
{
    //Start a game in the game loop class
    game.StartGame();
    //Clears the screen from all of the text
    Console.Clear();
    //Acess one of my Global Funktion to type a int between 1 and 2. Where it can know if it should exit the game loop 
    if (Global.Funktion.TypeInt("1 = exit (recomended)\n2 = new game", 1, 2) == 1)
    {
        //Exits the game
        stopPlaying = true;
    }
}
#endregion