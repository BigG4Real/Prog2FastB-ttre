using System;

namespace Pokemon;

public class FirePro : FireType
{
    public void Overheat(IDamageble target)
    {
        target.DealDamge(target, 200 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
