using System;
//A thing that can be claaed from anywhere
namespace Multi
{   
    public static class MatchUps
    {
        //Calculate the Damge Multiplier aginst the diffrent types
        public static float DmgMulti(Pokemon.IDamageble target, List<string> stronger, List<string> weaker)
        {
            //Begins at 1 because then it will not change any damge 
            float multi = 1;
            //Gets all of the types in the target pokemon
            List<string> getType = target.Type();
            //Makes a loop and check what those types are stronger and weaker aginst
            for (int i = 0; i < getType.Count; i++)
            {
                //Makes a loop to check all of the types and if its stronger aginst them
                for (int j = 0; j < stronger.Count; j++)
                {
                    //Checks if the eneamy pokemon have any of the stronger aginst type
                    if (getType[j] == stronger[i])
                    {
                        //Makes the damge dubble
                        multi *= 2f;
                    }
                }
                //Makes a loop to check all of the types and if its weaker aginst them
                for (int j = 0; j < weaker.Count; j++)
                {
                    //Checks if the eneamy pokemon have any of the weaker aginst type
                    if (getType[j] == weaker[i])
                    {
                        //Half the damge amount
                        multi *= 0.5f;
                    }
                }
            }
            //Returns the damge multiplier
            return multi;
        }
    }
}
