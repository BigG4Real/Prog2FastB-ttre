using System;

namespace Pokemon;

//A type of pokemon
public class FireGuy : FireType
{
    //A spical attack only for the pokemon
    //It deals damage
    public void Arson(IDamageble target)
    {
        target.DealDamge(target, 200 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
