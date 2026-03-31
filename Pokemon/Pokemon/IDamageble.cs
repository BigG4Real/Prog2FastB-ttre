using System;

namespace Pokemon;

public interface IDamageble
{
    public List<string> Type();
    public void TakeDamge(float amount);
    public void DealDamge(IDamageble damageble, float multi);
}
