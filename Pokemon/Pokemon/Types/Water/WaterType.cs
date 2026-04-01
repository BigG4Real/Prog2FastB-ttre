using System;

namespace Pokemon;

public class WaterType : Pokemon
{
    //Adds in the diffrent typings that the pokemons is. And also which types thier stronger and weaker aginst
    public WaterType()
    {
        Types.Add("Water");

        stronger.Add("Grass");
        weaker.Add("Fire");
    }

    //These are abilitys and apply damge to the eneamy
    #region Attacks
    public void WaterBomb(IDamageble target)
    {
        target.DealDamge(target, 100 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    public void Spit(IDamageble target)
    {
        target.TakeDamge(20 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    #endregion
}