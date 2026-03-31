using System;
using System.Runtime.InteropServices;

namespace Pokemon;

public abstract class Pokemon : IDamageble
{
    public float Health { get; protected set; }
    public string Name { get; protected set; }

    public static List<Pokemon> allPokemons = new List<Pokemon>();

    public List<string> Types { get; protected set; } = new List<string>();

    public List<string> stronger { get; protected set; } = new List<string>();
    public List<string> weaker { get; protected set; } = new List<string>();

    public Pokemon()
    {
        allPokemons.Add(this);
        Name = Global.Funktion.TypeString("What should the pokemons name be?");
        Health = Global.Funktion.TypeInt("What should be the pokemons health be?", 1, 100);
    }

    public List<string> Type() => Types;

    public virtual void TakeDamge(float amount)
    {
        Health -= amount;
    }
    public virtual void DealDamge(IDamageble damageble, float amount)
    {
        damageble.TakeDamge(amount);
    }

}