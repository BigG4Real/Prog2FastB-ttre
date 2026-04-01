using System;

namespace Pokemon;

//A type of pokemon
public class FirePro : FireType
{
    //A spical attack only for the pokemon
    //It deals damage
    public void Overheat(IDamageble target)
    {
        target.DealDamge(target, 200 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
