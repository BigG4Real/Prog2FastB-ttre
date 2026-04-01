using System;

namespace Pokemon;

//An interface that evrey pokemon will have to be able to have an esier time dealing damge and checking types
public interface IDamageble
{
    //A list of all of the types
    public List<string> Type();
    //A metod that will subtract a x amount of health of the pokemon
    public void TakeDamge(float amount);
    //A metod that will subtract a x amount of health of a spefic pokemon
    public void DealDamge(IDamageble damageble, float multi);
}
