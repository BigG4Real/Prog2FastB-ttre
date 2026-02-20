using System;

namespace Pokemon;

public class GrassShit : Pokemon
{
    public override void TakeDamge(float amount)
    {
        Health -= amount * 9999;
    }
    public override void DealDamge(IDamageble damageble)
    {
        damageble.TakeDamge(DamageAmount * 0);
    }
}
