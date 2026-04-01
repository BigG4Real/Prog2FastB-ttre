using System;

namespace Pokemon;

//A type of pokemon
public class FishMan : WaterType
{
    //A spical ability only for that pokemon
    //It heals the pokemon
    public void EatFish()
    {
        TakeDamge(-200);
    }
}
