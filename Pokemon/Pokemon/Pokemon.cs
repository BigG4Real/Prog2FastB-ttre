using System;
using System.Runtime.InteropServices;

namespace Pokemon;

//A abstaract class so that the pokemon cant be alone
// IDamgeble is an interface that will alow the pokemon to take damage
public abstract class Pokemon : IDamageble
{
    #region Varibles
    //The hit points the pokemon will have before the die
    public float Health { get; protected set; }
    //The name the pokemon will have
    public string Name { get; protected set; }
    //A list of all pokemons in the game
    //Used a list because it is easier to add stuff to it compared to a array
    public static List<Pokemon> allPokemons = new List<Pokemon>();
    //All of the Types the pokemon is
    public List<string> Types { get; protected set; } = new List<string>();
    //Which types the pokemon is stronger aginst
    public List<string> stronger { get; protected set; } = new List<string>();
    //Which types the pokemon is weaker aginst
    public List<string> weaker { get; protected set; } = new List<string>();
    #endregion

    #region Metod and regions
    //Construkter that runs when a pokemon is created
    public Pokemon()
    {
        //Adds the pokemon to all pokemons
        allPokemons.Add(this);
        //Ask for a name and check if its a valid input
        Name = Global.Funktion.TypeString("What should the pokemons name be?");
        //Ask for the amount of health anfd checks if its a value between 1 and 100
        Health = Global.Funktion.TypeInt("What should be the pokemons health be?", 1, 100);
    }
    //A metod to get all if the types
    public List<string> Type() => Types;
    //A overrideble metod which is the damge taken to the current pokemon
    public virtual void TakeDamge(float amount)
    {
        //Takes healt the subtract a amount
        Health -= amount;
    }
    //A overrideble metod which is the TakeDamage() but you can do damge by passing though a IDamageble parameter
    public virtual void DealDamge(IDamageble damageble, float amount)
    {
        //Makes the pokemon do TakeDamge()
        damageble.TakeDamge(amount);
    }
    #endregion
}