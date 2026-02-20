using System;

namespace Pokemon;

public class Snorelax : Pokemon
{
    public Snorelax()
    {
        Health = Health * 10;
    }
    public override void TakeDamge(float amount)
    {
        Health -= amount / 10;
    }
}
