using System;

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
            AllPokemonPrint(ref Pokemons);
            Pokemons[i].DealDamge(Pokemons[Global.Funktion.TypeInt("What pokemon to hit?", 1, Pokemons.Count + 1) - 1]);
            RemoveDeadPlayers(ref Pokemons);
        }
    }

    void AllPokemonPrint(ref List<Pokemon> Pokemons)
    {
        for (int i = 0; i < Pokemons.Count; i++)
        {
            Console.WriteLine($"Name: {Pokemons[i].Name}\nHealth: {Pokemons[i].Health}\nDamge: {Pokemons[i].DamageAmount}\nID: {i+1}\n");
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
        Global.Funktion.PrintString("WELCOME TO SHIT POKEMON GAME!!");
        int howManyGamers = Global.Funktion.TypeInt("HOW MANY GAMERS SHOULD THERE BE????", 2, int.MaxValue);
        while (howManyGamers > 0)
        {
            howManyGamers--;
            int whatType = Global.Funktion.TypeInt($"WHAT POKEMON DO YOU WANT!\n1 = FireGuy\n2 = Snorelax\n3 = GrassShit", 1, 3);
            if (whatType == 1)
            {
                Pokemons.Add(new FireGuy());
            }
            else if (whatType == 2)
            {
                Pokemons.Add(new Snorelax());
            }
            else if (whatType == 3)
            {
                Pokemons.Add(new GrassShit());
            }
        }
    }
}
