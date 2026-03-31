using System;

namespace Pokemon;

public class FireGuy : FireType
{
    public void Arson(IDamageble target)
    {
        target.DealDamge(target, 200 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
