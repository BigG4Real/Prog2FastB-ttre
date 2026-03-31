using System;

namespace Pokemon;

public class GrassType : Pokemon
{
    public GrassType()
    {
        Types.Add("Grass");
        
        stronger.Add("Water");
        weaker.Add("Fire");
    }

    public void SeedBomb(IDamageble target)
    {
        target.DealDamge(target, 100 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    public void GrassGrow(IDamageble target)
    {
        target.TakeDamge(20 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
