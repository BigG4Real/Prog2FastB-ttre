using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Pokemon;

//The game loop class
public class GameLoop
{
    //A metod that starts the game
    public void StartGame()
    {
        //Makes a new list of pokemons
        List<Pokemon> Pokemons = new();
        //Ask how many player there will be in the game and adds theier respektiv pokemon
        HowManyPlayers(ref Pokemons);
        //Exit the fighting loop when all pokemons are dead except for one
        while (Pokemons.Count > 1)
        {
            //If more then 1 is alive then the fight loop will get activated
            //With a pointer to the pokemons
            HitLoop(ref Pokemons);
        }
    }
    //Makes all of the players
    void HowManyPlayers(ref List<Pokemon> Pokemons)
    {
        //A dictionary for all of the pokemons. So that we dont need if if if
        var pokemonMap = new Dictionary<int, Func<Pokemon>>
        {
            { 1, () => new Gibble() },
            { 2, () => new FireGuy() },
            { 3, () => new FirePro() },
            { 4, () => new GrassMan() },
            { 5, () => new FishMan() }
        };
        //Says hello to the user and ask how many players there will be
        Global.Funktion.PrintString("Welcome to pokemon game");
        int howManyGamers = Global.Funktion.TypeInt("How many players should there be?", 2, int.MaxValue);
        Console.Clear();

        //A loop that will make a new pokemon for each pokemon
        while (howManyGamers > 0)
        {
            howManyGamers--;
            int whatType = Global.Funktion.TypeInt($"What pokemon do you want!\n1 = Gibble\n2 = FireGuy\n3 = FirePro\n4 = GrassMan\n5 = FishMan", 1, 5);
            if (pokemonMap.TryGetValue(whatType, out var createPokemon))
            {
                Pokemons.Add(createPokemon());
            }
            Console.Clear();
        }
    }

    
    //The fight loop that will make sure that evrey pokemon get to hit each other
    void HitLoop(ref List<Pokemon> Pokemons)
    {
        //Loops though all of the pokemons
        for (int i = 0; i < Pokemons.Count; i++)
        {
            //Clear all of the text on the screen
            Console.Clear();
            //Prints some of the pokemons stats
            //Name, Health and ID
            AllPokemonPrint(ref Pokemons);
            //Ask what pokemon to hit by ID
            int whoToHit = Global.Funktion.TypeInt($"Who should {Pokemons[i].Name} attack?\n(Type the ID)", 1, Pokemons.Count + 1) - 1;
            //Clear all of the text on the screen
            Console.Clear();
            //Gets all the attacks the pokemon is capible of doing
            List<Action> attacks = AllAttacks(Pokemons[i], Pokemons[whoToHit]).ToList();
            //Ask which of the attacks the pokemon should use
            attacks[Global.Funktion.TypeInt($"What attack should {Pokemons[i].Name} use?", 1, attacks.Count + 1) - 1]();
            //If any pokemon died remove them
            RemoveDeadPlayers(ref Pokemons);
        }
    }

    //All of the attacks that the pokemon is capible of doing
    //Used a HashSet because the same attack should not be there more then once
    //Used a action because its bessacly a metod and the pokemon have metods as attacks
    HashSet<Action> AllAttacks(Pokemon pokemon, IDamageble target)
    {
        //Makes all of the attacks and name of the attacks
        HashSet<Action> attacks = new();
        List<string> names = new();

        //Gives all of the attacks of a DragonType
        if (pokemon is DragonType dragon)
        {
            attacks.Add(() => dragon.DragonTail(target));
            names.Add($"DragonTail");
            attacks.Add(() => dragon.Outrage(target));
            names.Add($"Outrage");
        }
        //Gives all of the attacks of a FireType
        else if (pokemon is FireType fire)
        {
            attacks.Add(() => fire.Flamethrower(target));
            names.Add($"Flamethrower");
            attacks.Add(() => fire.Ember(target));
            names.Add($"Ember");
        }
        //Gives all of the attacks of a WaterType
        else if (pokemon is WaterType water)
        {
            attacks.Add(() => water.WaterBomb(target));
            names.Add($"WaterBomb");
            attacks.Add(() => water.Spit(target));
            names.Add($"Spit");
        }
        //Gives all of the attacks of a GrassType
        else if (pokemon is GrassType grass)
        {
            attacks.Add(() => grass.SeedBomb(target));
            names.Add($"SeedBomb");
            attacks.Add(() => grass.GrassGrow(target));
            names.Add($"GrassGrow");
        }

        //Gives all of the special attacks of a Gibble
        if (pokemon is Gibble gibble)
        {
            attacks.Add(() => gibble.Instakill(target));
            names.Add($"Instakill");
        }
        //Gives all of the special attacks of a FireGuy
        else if (pokemon is FireGuy fireGuy)
        {
            attacks.Add(() => fireGuy.Arson(target));
            names.Add($"Arson");
        }
        //Gives all of the special attacks of a FirePro
        else if (pokemon is FirePro firePro)
        {
            attacks.Add(() => firePro.Overheat(target));
            names.Add($"Overheat");
        }
        //Gives all of the special attacks of a GrassMan
        else if (pokemon is GrassMan grassMan)
        {
            attacks.Add(() => grassMan.SeadBomb(target));
            names.Add($"SeedBomb");
        }
        //Gives all of the special attacks of a FishMan
        else if (pokemon is FishMan fishMan)
        {
            attacks.Add(() => fishMan.EatFish());
            names.Add($"EatFish");
        }

        //Prints all of the names of the attacks
        for (int i = 0; i < attacks.Count; i++)
        {
            Console.WriteLine($"{names[i]}");
        }

        //Returns all of the metod attacks
        return attacks;
    }

    //Prints all of the pokemons name, health and ID
    void AllPokemonPrint(ref List<Pokemon> Pokemons)
    {
        //Go though all of the pokemons and prints thier name, health and ID
        for (int i = 0; i < Pokemons.Count; i++)
        {
            Console.WriteLine($"Name: {Pokemons[i].Name}\nHealth: {Pokemons[i].Health}\nID: {i + 1}\n");
        }
    }

    //Checks if any player died and removes them form the pokemon group
    void RemoveDeadPlayers(ref List<Pokemon> Pokemons)
    {
        //Go though all of the pokemons and removes if there health is or lower then 0
        for (int i = 0; i < Pokemons.Count; i++)
        {
            if (Pokemons[i].Health <= 0)
            {
                Pokemons.Remove(Pokemons[i]);
                //Have a i-- because otherwise it jumps over diffrent pokemons 
                i--;
            }
        }
    }
}
