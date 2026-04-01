using System;

namespace Pokemon;

public class GrassType : Pokemon
{
    //Adds in the diffrent typings that the pokemons is. And also which types thier stronger and weaker aginst
    public GrassType()
    {
        Types.Add("Grass");

        stronger.Add("Water");
        weaker.Add("Fire");
    }

    //These are abilitys and apply damge to the eneamy
    #region Attacks
    public void SeedBomb(IDamageble target)
    {
        target.DealDamge(target, 100 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    public void GrassGrow(IDamageble target)
    {
        target.TakeDamge(20 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    #endregion
}
