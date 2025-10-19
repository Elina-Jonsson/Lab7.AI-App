using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7.AI_App
{
    // Generator class that is responsible for creating random characters
    internal class Generator
    {
        // Asked AI if it was better to have namePool & abilityPool in my method or as fields.

        // Arrays of possible character names & abilitys
        private static string[] namePool = { "Cecilia", "Lizbeth", "Kimmie", "Marko", "Sam", "Tykko" };
        private static string[] abilityPool = { "Osynlighet", "Flyga", "Eldkastare", "Läker snabbt", "Sköld", "Trippelattack" };

        // Random instance used for generating random values
        private static Random random = new Random();

        // Method that returns a  randomly generated character object
        public static Character RandomCharacter()
        {
            // Asked AI for help with the code that generates different types of enums (strength and speed)

            // Randomly generates a name, enum strength, enum speed, health & ability
            string name = namePool[random.Next(abilityPool.Length)];
            Traits.Strength strength = (Traits.Strength)random.Next(Enum.GetValues(typeof(Traits.Strength)).Length);
            Traits.Speed speed = (Traits.Speed)random.Next(Enum.GetValues(typeof(Traits.Speed)).Length);
            int hp = random.Next(20, 101);
            string ability = abilityPool[random.Next(abilityPool.Length)];

            // Returns a new character with the randomly generated attributes
            return new Character(name, speed, hp, strength, ability);

        }
    }
}
