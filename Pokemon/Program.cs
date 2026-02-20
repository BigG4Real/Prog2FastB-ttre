using Pokemon;
GameLoop game = new GameLoop();
bool stopPlaying = false;
while (!stopPlaying)
{
    game.StartGame();
    if (Global.Funktion.TypeInt("1 = exit (recomended)\n2 = new game", 1, 2) == 1)
    {
        stopPlaying = true;
    }
}