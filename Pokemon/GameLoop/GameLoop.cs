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
            int whoToHit = Global.Funktion.TypeInt($"Who should {Pokemons[i].Name} attack?", 1, Pokemons.Count + 1) - 1;
            Console.Clear();
            List<Action> attacks = AllAttacks(Pokemons[i], Pokemons[whoToHit]).ToList();
            attacks[Global.Funktion.TypeInt($"What attack should {Pokemons[i].Name} use?", 1, attacks.Count + 1) - 1]();
            RemoveDeadPlayers(ref Pokemons);
        }
    }
    // https://stackoverflow.com/questions/23437970/how-to-create-a-list-of-methods-then-execute-them
    HashSet<Action> AllAttacks(Pokemon pokemon, IDamageble target)
    {
        HashSet<Action> attacks = new();
        List<string> names = new();
        if (pokemon is DragonType dragon)
        {
            attacks.Add(() => dragon.DragonTail(target));
            names.Add($"DragonTail"); 
            attacks.Add(() => dragon.Outrage(target));
            names.Add($"Outrage"); 
        }
        else if (pokemon is FireType fire)
        {
            attacks.Add(() => fire.Flamethrower(target));
            names.Add($"Flamethrower"); 
            attacks.Add(() => fire.Ember(target));
            names.Add($"Ember"); 
        }
        else if (pokemon is WaterType water)
        {
            attacks.Add(() => water.WaterBomb(target));
            names.Add($"WaterBomb"); 
            attacks.Add(() => water.Spit(target));
            names.Add($"Spit"); 
        }
        else if (pokemon is GrassType grass)
        {
            attacks.Add(() => grass.SeedBomb(target));
            names.Add($"SeedBomb"); 
            attacks.Add(() => grass.GrassGrow(target));
            names.Add($"GrassGrow"); 
        }

        //Special move
        if (pokemon is Gibble gibble)
        {
            attacks.Add(() => gibble.Instakill(target));
            names.Add($"Instakill"); 
        }
        else if (pokemon is FireGuy fireGuy)
        {
            attacks.Add(() => fireGuy.Arson(target));
            names.Add($"Arson"); 
        }
        else if (pokemon is FirePro firePro)
        {
            attacks.Add(() => firePro.Overheat(target));
            names.Add($"Overheat"); 
        }
        else if (pokemon is GrassMan grassMan)
        {
            attacks.Add(() => grassMan.SeadBomb(target));
            names.Add($"SeedBomb"); 
        }
        else if (pokemon is FishMan fishMan)
        {
            attacks.Add(() => fishMan.EatFish());
            names.Add($"EatFish"); 
        }

        for (int i = 0; i < attacks.Count; i++)
        {
            Console.WriteLine($"{names[i]}");
        }
        return attacks;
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
        var pokemonMap = new Dictionary<int, Func<Pokemon>>
        {
            { 1, () => new Gibble() },
            { 2, () => new FireGuy() },
            { 3, () => new FirePro() },
            { 4, () => new GrassMan() },
            { 5, () => new FishMan() }
        };

        Global.Funktion.PrintString("Welcome to pokemon game");
        int howManyGamers = Global.Funktion.TypeInt("How many players should there be?", 2, int.MaxValue);
        Console.Clear();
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
}
