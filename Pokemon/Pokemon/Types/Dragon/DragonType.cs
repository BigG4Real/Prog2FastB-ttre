using System;

namespace Pokemon;

public class DragonType : Pokemon
{
    public DragonType()
    {
        Types.Add("Dragon");

        stronger.Add("Dragon");
    }

    public void Outrage(IDamageble target)
    {
        target.TakeDamge(100 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    public void DragonTail(IDamageble target)
    {
        target.TakeDamge(20 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
