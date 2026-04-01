using System;

namespace Pokemon;

//A type of pokemon
public class GrassMan : GrassType
{
    //A spical attack only for the pokemon
    //It deals damage
    public void SeadBomb(IDamageble target)
    {
        target.DealDamge(target, 200 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
