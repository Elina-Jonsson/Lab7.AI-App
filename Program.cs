namespace Lab7.AI_App
{
    internal class Program
    {

        static void Main(string[] args)
        {
            // Print a welcome message and menu options to the user
            Console.WriteLine("Slumpa fram din egna karaktär!");
            Console.WriteLine("Välj ett utav alternativen.");
            Console.WriteLine("1. Skapa en ny karaktär");
            Console.WriteLine("2. Visa alla karaktärer");
            Console.WriteLine("3. Avsluta \n");

            // Start a loop to keep the program running until the user chooses to exit
            bool runMenu = true;

            while (runMenu)
            {
                // Read user input from the console
                string choice = Console.ReadLine();

                // Handle different user choices using a switch statement
                switch (choice)
                {
                    case "1":
                        // Call method to create a new character and add it to the list
                        Character.CreateCharacter();
                        break;
                    case "2":
                        // Call method to display all created characters
                        Character.ShowCharacter();
                        break;
                    case "3":
                        // Exit the loop and end the program
                        runMenu = false;
                        break;

                    default:
                        // If the user enters anything other than 1, 2 or 3
                        Console.WriteLine("Ogiltigt val, tryck på en annan tanget.");
                        break;
                }
            }
        }
    }
}
