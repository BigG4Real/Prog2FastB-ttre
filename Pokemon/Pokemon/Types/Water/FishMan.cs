using System;

namespace Pokemon;

public class FishMan : WaterType
{
    public void EatFish()
    {
        TakeDamge(-200);
    }
}
