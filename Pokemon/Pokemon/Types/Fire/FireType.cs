using System;

namespace Pokemon;

public class FireType : Pokemon
{
    public FireType()
    {
        Types.Add("Fire");
        
        stronger.Add("Grass");
        weaker.Add("Water");
    }

    public void Flamethrower(IDamageble target)
    {
        target.DealDamge(target, 100 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
    public void Ember(IDamageble target)
    {
        target.TakeDamge(20 * Multi.MatchUps.DmgMulti(target, stronger, weaker));
    }
}
