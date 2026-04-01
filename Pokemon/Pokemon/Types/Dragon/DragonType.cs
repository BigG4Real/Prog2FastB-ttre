using System;

namespace Pokemon;

public class DragonType : Pokemon
{
    //Adds in the diffrent typings that the pokemons is. And also which types thier stronger and weaker aginst
    public DragonType()
    {
        Types.Add("Dragon");

        stronger.Add("Dragon");
    }

    //These are abilitys and apply damge to the eneamy
    #region Attacks
    public void Outrage(IDamageble target)
    {
        target.TakeDamge(100 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    public void DragonTail(IDamageble target)
    {
        target.TakeDamge(20 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    #endregion
}
