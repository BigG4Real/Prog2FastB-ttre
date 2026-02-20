using System;

namespace Pokemon;

public abstract class Pokemon : IDamageble
{
    public float Health { get; protected set; }
    public string Name { get; protected set; }
    public float DamageAmount { get; protected set; }

    public static List<Pokemon> allPokemons = new List<Pokemon>();
    public Pokemon()
    {
        allPokemons.Add(this);
        Name = Global.Funktion.TypeString("What should the pokemons name be?");
        Health = Global.Funktion.TypeInt("What should be the pokemons health be?", 1, 100);
        DamageAmount = Global.Funktion.TypeInt("What should be the pokemons damge be?", 1, 100);
    }
    public virtual void TakeDamge(float amount)
    {
        Health -= amount;
    }
    public virtual void DealDamge(IDamageble damageble)
    {
        damageble.TakeDamge(DamageAmount);
    }
}