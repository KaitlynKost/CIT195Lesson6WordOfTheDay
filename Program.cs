using System;
using System.IO;
namespace WordOfTheDay
{
    internal class Program
    {
        static void Main()
        {
            int choice = Menu();
            while (choice != 5)
            {
                switch (choice)
                {
                    case 1:
                        // Will create if it doesn't exist or add to existing file
                        AppendToFile();
                        break;
                    case 2:
                        ReadFile();
                        break;
                    case 3:
                        ReadToArray();
                        break;
                    case 4:
                        try
                        {
                            string path = "Words.txt";
                            if (File.Exists(path))
                            {
                                File.Delete(path);
                                Console.WriteLine("File deleted successfully.");
                            }
                            else
                            {
                                Console.WriteLine("File does not exist.");
                            }
                        }
                        catch (IOException ex)
                        {
                            Console.WriteLine("An error occurred: " + ex.Message);
                        }
                        break;
                }
                choice = Menu();
            }

        }
        static int Menu()
        {
            Console.WriteLine("Enter your choice:\n1. Add Word\n2. Read All\n" +
                "3. Read Current Word\n4. Delete File\n5. Exit");
            int choice = 0;
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 5)
            {
                Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");
            }
            return choice;
        }
        static void AppendToFile()
        {
            string path = "Words.txt";
            Console.WriteLine("Enter word of the day: ");
            string newString = Console.ReadLine();
            while (newString == null || newString == string.Empty)
            {
                Console.WriteLine("Please enter a valid word: ");
                newString = Console.ReadLine();
            }
            newString += (": ");
            bool boolVar = true;
            int c = 1;
            do{
                Console.WriteLine("Enter word definition:");
                string tempString = Console.ReadLine();
                while (tempString == null || tempString == string.Empty)
                {
                    Console.WriteLine("Please enter a valid definition: ");
                    tempString = Console.ReadLine();
                }
                string textToAdd = ((c) + (". ") + (tempString) + (" "));
                newString += textToAdd;
                Console.WriteLine("Would you like to add another definition? ('y' for yes, else for no)");
                string answerGiven = Console.ReadLine();
                while (answerGiven == null || answerGiven == string.Empty)
                {
                    Console.WriteLine("Add another definition? Enter 'y' for yes, else for no");
                    answerGiven = Console.ReadLine().ToLower();
                }
                if (answerGiven == "y")
                {
                    c++;
                }
                else
                {
                    newString += ("\n");
                    boolVar = false;
                }
                
            } while (boolVar == true);  
            

            try
            {
                File.AppendAllText(path, newString);
                Console.WriteLine("Text appended successfully.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            return;
        }
        static void ReadFile()
        {
            string path = "Words.txt";
            try
            {
                if (File.Exists(path))
                {
                    string content = File.ReadAllText(path);
                    Console.WriteLine("File Content:\n" + content);
                }
                else
                {
                    Console.WriteLine("File does not exist.");
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            return;

        }
        static void ReadToArray()
        {
            string path = "Words.txt";
            try
            {
                if (File.Exists(path))
                {
                    string[] lines = File.ReadAllLines(path);
                    string lastWord = lines[lines.Length - 1];
                    Console.WriteLine(lastWord);
                }
                else
                {
                    Console.WriteLine("File does not exist.");
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }
}