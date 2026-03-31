using System;

namespace Pokemon;

public class GrassMan : GrassType
{
    public void SeadBomb(IDamageble target)
    {
        target.DealDamge(target, 200 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
