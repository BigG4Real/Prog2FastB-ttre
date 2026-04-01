using System;

namespace Pokemon;

public class FireType : Pokemon
{
    //Adds in the diffrent typings that the pokemons is. And also which types thier stronger and weaker aginst
    public FireType()
    {
        Types.Add("Fire");

        stronger.Add("Grass");
        weaker.Add("Water");
    }

    //These are abilitys and apply damge to the eneamy
    #region Attacks
    public void Flamethrower(IDamageble target)
    {
        target.DealDamge(target, 100 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    public void Ember(IDamageble target)
    {
        target.TakeDamge(20 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    #endregion
}
