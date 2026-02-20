using System;

namespace Pokemon;

public class FireGuy : Pokemon
{
    public override void DealDamge(IDamageble damageble)
    {
        damageble.TakeDamge(DamageAmount * 1000);
    }
}
