using System;
//All of the metods can be reached by typing Global.Funktion.NameOfMetod
namespace Global
{
    /// <summary>
    /// Small things that are used evreywhere in the project. Like the users inputs
    /// </summary>
    public abstract class Funktion
    {
        /// <summary>
        /// Makes the user type a string that will be returned if valid. Also asks a quastion with the prama.
        /// </summary>
        /// <returns>A string</returns>
        public static string TypeString(string qusation = null)
        {
            //Makes a string where the input will be
            string input = "";
            //Makes a loop so the user needs to input a correct string
            while (true)
            {
                //Fall on if a dev have forgoten to put a qusation
                if (qusation == null) { Console.WriteLine("Type a string!"); }
                //If there is no use of the fall on then the program will print the normal quastion
                else { Console.WriteLine(qusation); }
                //Reads what the user is typing
                input = Console.ReadLine();
                //Checks if the input is correct and not any invalid stuff
                if (!string.IsNullOrEmpty(input))
                {
                    //Give back the text as a string
                    return input;
                }
                else
                {
                    //Says that the input was invalid
                    Console.WriteLine("Invalid input!");
                    //User needs to press enter to continue making a string
                    Console.ReadLine();
                }
            }
        }
        /// <summary>
        /// Makes the user type a number that will be returned if valid. Also asks a quastion with the prama.
        /// </summary>
        /// <returns>A int</returns>
        public static int TypeInt(string qusation = null, int min = 0, int max = 0)
        {
            //Makes a string where the input will be
            string input = "";
            //Then the string will be converted to a number
            int number;
            //Makes a loop so the user needs to input a correct string
            while (true)
            {
                //Fall on if a dev have forgoten to put a qusation
                if (qusation == null) { Console.WriteLine("Type a number!"); }
                //If there is no use of the fall on then the program will print the normal quastion
                else { Console.WriteLine(qusation); }
                //Reads what the user is typing
                input = Console.ReadLine();
                //Checks if the input is correct and not any invalid stuff
                if (int.TryParse(input, out number) && number >= min && number <= max)
                {
                    //Give back the number as a int
                    return number;
                }
                else if (number < min && number > max)
                {
                    //Says that the input was invalid
                    Console.WriteLine("Not in the valid range");
                    //User needs to press enter to continue making a number
                    Console.ReadLine();
                }
                else
                {
                    //Says that the input was invalid
                    Console.WriteLine($"Invalid input! >:(");
                    //User needs to press enter to continue making a number
                    Console.ReadLine();
                }
                //Clear all of the text on the screen
                Console.Clear();
            }
        }
        /// <summary>
        /// Prints a string
        /// </summary>
        public static void PrintString(string printThis)
        {
            //Clear all of the text on the screen
            Console.Clear();
            //Prints the parameter
            Console.WriteLine($"{printThis}");
            //User needs to press enter to continue
            Console.ReadLine();
            //Returns incase there is any memory leak
            return;
        }
    }

}