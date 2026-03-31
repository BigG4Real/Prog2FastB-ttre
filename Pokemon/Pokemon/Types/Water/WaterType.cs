using System;

namespace Pokemon;

public class WaterType : Pokemon
{
    public WaterType()
    {
        Types.Add("Water");
        
        stronger.Add("Grass");
        weaker.Add("Fire");
    }

    public void WaterBomb(IDamageble target)
    {
        target.DealDamge(target, 100 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    public void Spit(IDamageble target)
    {
        target.TakeDamge(20 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
