using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Pokemon;

public class GameLoop
{
    public void StartGame()
    {
        List<Pokemon> Pokemons = new();
        HowManyPlayers(ref Pokemons);
        while (Pokemons.Count > 1)
        {
            HitLoop(ref Pokemons);
        }
    }

    void HitLoop(ref List<Pokemon> Pokemons)
    {
        for (int i = 0; i < Pokemons.Count; i++)
        {
            Console.Clear();
            AllPokemonPrint(ref Pokemons);
            int whoToHit = Global.Funktion.TypeInt("What pokemon to hit?", 1, Pokemons.Count + 1) - 1;
            Console.ReadLine();
            List<string> attacks = AllAttacks(Pokemons[i]);
            

            RemoveDeadPlayers(ref Pokemons);
        }
    }
    // https://stackoverflow.com/questions/23437970/how-to-create-a-list-of-methods-then-execute-them
    List<Action> AllAttacks(Pokemon pokemon)
    {
        List<Action> attacks = new();

        if (typeof(DragonType) == pokemon.GetType())
        {
            Type type = typeof(DragonType);
            type = pokemon.GetType();
            attacks.Add(type.GetMethod("DragonTail"));
            attacks.Add($"DragonTail");
        }
        else if (typeof(FireType) == pokemon.GetType())
        {
            attacks.Add($"Flamethrower");
            attacks.Add($"Ember");
        }
        else if (typeof(WaterType) == pokemon.GetType())
        {
            attacks.Add($"WaterBomb");
            attacks.Add($"Spit");
        }
        else if (typeof(GrassType) == pokemon.GetType())
        {
            attacks.Add($"SeedBomb");
            attacks.Add($"GrassGrow");
        }
        //Special move
        if (typeof(Gibble) == pokemon.GetType())
        {
            attacks.Add($"Instakill");
        }
        else if (typeof(FireGuy) == pokemon.GetType())
        {
            attacks.Add($"Arson");
        }
        else if (typeof(FirePro) == pokemon.GetType())
        {
            attacks.Add($"Overheat");
        }
        else if (typeof(GrassMan) == pokemon.GetType())
        {
            attacks.Add($"SeadBomb");
        }
        else if (typeof(FishMan) == pokemon.GetType())
        {
            attacks.Add($"EatFish");
        }

        for (int i = 0; i < attacks.Count; i++)
        {
            Console.WriteLine($"{attacks[i]}");
        }
        return attacks;
    }

    public void Attack(Action metod)
    {
        metod();
    }

    void AllPokemonPrint(ref List<Pokemon> Pokemons)
    {
        for (int i = 0; i < Pokemons.Count; i++)
        {
            Console.WriteLine($"Name: {Pokemons[i].Name}\nHealth: {Pokemons[i].Health}\nID: {i+1}\n");
        }
    }

    void RemoveDeadPlayers(ref List<Pokemon> Pokemons)
    {
        for (int i = 0; i < Pokemons.Count; i++)
        {
            if (Pokemons[i].Health <= 0)
            {
                Pokemons.Remove(Pokemons[i]);
                i--;
            }
        }
    }

    void HowManyPlayers(ref List<Pokemon> Pokemons)
    {
        Global.Funktion.PrintString("Welcome to pokemon game");
        int howManyGamers = Global.Funktion.TypeInt("How many players should there be?", 2, int.MaxValue);
        Console.Clear();
        while (howManyGamers > 0)
        {
            howManyGamers--;
            int whatType = Global.Funktion.TypeInt($"What pokemon do you want!\n1 = Gibble\n2 = FireGuy\n3 = FirePro\n4 = GrassMan\n5 = FishMan", 1, 5);
            if (whatType == 1)
            {
                Pokemons.Add(new Gibble());
            }
            else if (whatType == 2)
            {
                Pokemons.Add(new FireGuy());
            }
            else if (whatType == 3)
            {
                Pokemons.Add(new FirePro());
            }
            else if (whatType == 4)
            {
                Pokemons.Add(new GrassMan());
            }
            else if (whatType == 5)
            {
                Pokemons.Add(new FishMan());
            }
            Console.Clear();
        }
    }
}
