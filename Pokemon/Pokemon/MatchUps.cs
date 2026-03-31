using System;

namespace Multi
{   
    public abstract class MatchUps
    {
        public static float DmgMulti(Pokemon.IDamageble target, List<string> stronger, List<string> weaker)
        {
            float multi = 1;
            List<string> getType = target.Type(); 
            for (int i = 0; i < getType.Count; i++)
            { 
                for (int j = 0; j < stronger.Count; j++)
                {
                    if (getType[j] == stronger[i])
                    {
                        multi *= 2f;
                    }
                }
                for (int j = 0; j < weaker.Count; j++)
                {
                    if (getType[j] == weaker[i])
                    {
                        multi *= 2f;
                    }
                }
            }
            return multi;
        }
    }
}
