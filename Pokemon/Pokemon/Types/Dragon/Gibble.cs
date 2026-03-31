using System;

namespace Pokemon;

public class Gibble : DragonType
{
    public void Instakill(IDamageble target)
    {
        target.DealDamge(target, 99999 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
