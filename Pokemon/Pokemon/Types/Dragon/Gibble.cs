using System;

namespace Pokemon;

//A type of pokemon
public class Gibble : DragonType
{
    //A spical attack only for the pokemon
    //It deals damage
    public void Instakill(IDamageble target)
    {
        target.DealDamge(target, 99999 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
