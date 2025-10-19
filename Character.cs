using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7.AI_App
{
    // Represents a character with various traits and abilities
    public class Character
    {
        // Properties that define the character's identity and attributes
        public string Name { get; set; }
        public Traits.Speed Speed { get; set; }
        public int HP { get; set; }
        public Traits.Strength Strength { get; set; }
        public string Ability { get; set; }

        // Constructor: creates a new Character with specified values
        public Character(string name, Traits.Speed speed, int hp, Traits.Strength strength, string ability)
        {
            Name = name;
            Speed = speed;
            HP = hp;
            Strength = strength;
            Ability = ability;
            

        }

        // Method that displays the character's information to the console

        public void PrintInfo()
        {
            //Used AI to change the text color
            Console.ForegroundColor = ConsoleColor.DarkMagenta;

            Console.WriteLine("-----_____-----_____-----_____-----_____-----");
            Console.WriteLine($"Namn: {Name}");
            Console.WriteLine($"Styrka: {Strength}");
            Console.WriteLine($"Snabbhet: {Speed}");
            Console.WriteLine($"Hälsa: {HP}hp");
            Console.WriteLine($"Talang: {Ability}");
            Console.WriteLine("-----_____-----_____-----_____-----_____-----");

            Console.ResetColor();
            Console.WriteLine();
        }

        // Static list that stores all created characters
        public static List<Character> characterList = new List<Character>();

        // Static method that creates a new character using the Generator class,
        // adds it to the list, and prints its info
        public static void CreateCharacter()
        {
            Character newCharacter = Generator.RandomCharacter();
            characterList.Add(newCharacter);
            Console.WriteLine("En ny karaktär är skapad! \n");
            newCharacter.PrintInfo();
            Console.WriteLine("Välj 1 , 2 för att fortsätta eller 3 för att avsluta.");

        }

        // Static method that shows all characters in the list
        public static void ShowCharacter()
        {
            Console.Clear();
            if (characterList.Count == 0)
            {
                Console.WriteLine("Finns inga karaktärer att visa");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine($"Det finns totalt {characterList.Count} karaktärer i listan: \n ");

                foreach (var character in characterList)
                {
                    character.PrintInfo();
                    Console.WriteLine();
                }
            }


        }
    }
}
