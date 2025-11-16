using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Tamagotch.Models;
using Tamagotch.Views;
using static System.Net.Mime.MediaTypeNames;


namespace Tamagotch.Controllers
{

    public static class PetController
    {
        private static readonly Random rng = new Random();

        public static Pet SelectPet()
        {

            string[] animals = ["Cat", "Dog", "Rabbit", "Fish", "Duck", "Dragon"];
            int index = 0;
            ConsoleKey key;

            do
            {
                Console.Clear();
                PetView.ShowColored(animals[index]);

                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.RightArrow)
                {
                    index = (index + 1) % animals.Length;
                }
                else if (key == ConsoleKey.LeftArrow)
                {
                    index = (index - 1 + animals.Length) % animals.Length;
                }
            } while (key != ConsoleKey.Enter);
            Console.Clear();

            Console.WriteLine($"Wybrałes {animals[index]}");

            Console.WriteLine("Wpisz imie dla swojego pupila: ");

            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
                name = animals[index] + " Burek";


            PetView.ShowColored(animals[index]);
            Console.WriteLine();
            Console.WriteLine($"###{name}###");
            



            return new Pet
            {

                Type = animals[index],
                Name = name,
            };



        }
        public static class PetAction
        {
            public static void Feed(Pet p)
            {
                p.Stats.Hunger = PetStats.Clamp(p.Stats.Hunger + 3, 0, 10);
                p.Stats.Happiness = PetStats.Clamp(p.Stats.Happiness + 1, 0, 10);
                p.Stats.Cleanliness = PetStats.Clamp(p.Stats.Cleanliness - 1, 0, 10);


            }
            public static void Sleep(Pet p)
            {
                p.Stats.Energy = PetStats.Clamp(p.Stats.Energy + 3, 0, 10);
                p.Stats.Happiness = PetStats.Clamp(p.Stats.Happiness - 1, 0, 10);
                p.Stats.Cleanliness = PetStats.Clamp(p.Stats.Cleanliness - 1, 0, 10);


            }
            public static void Play(Pet p)
            {
                p.Stats.Energy = PetStats.Clamp(p.Stats.Energy - 3, 0, 10);
                p.Stats.Happiness = PetStats.Clamp(p.Stats.Happiness + 3, 0, 10);
                p.Stats.Hunger = PetStats.Clamp(p.Stats.Hunger - 2, 0, 10);

            }

            public static void Clean(Pet p)
            {
                p.Stats.Energy = PetStats.Clamp(p.Stats.Energy - 1, 0, 10);
                p.Stats.Happiness = PetStats.Clamp(p.Stats.Happiness - 1, 0, 10);
                p.Stats.Hunger = PetStats.Clamp(p.Stats.Hunger - 1, 0, 10);
                p.Stats.Cleanliness = PetStats.Clamp(p.Stats.Cleanliness + 5, 0, 10);
                p.Stats.Health = PetStats.Clamp(p.Stats.Health + 1, 0, 10);

            }
            public static void Medicate(Pet p)
            {
                if (p.Stats.Sickness)
                {
                    p.Stats.Sickness = false;
                    p.Stats.Health = PetStats.Clamp(p.Stats.Health + 2, 0, 10);
                    p.Stats.Happiness = PetStats.Clamp(p.Stats.Happiness - 1, 0, 10);
                }

            }
        }

        public static void RunGame(Pet pet)
        {

            Console.Clear();
            PetView.ShowColored(pet.Type);
            Console.WriteLine();

            int left = 0;
            int y0 = Console.CursorTop;
            int yEnergy = y0 + 0;
            int yHealth = y0 + 1;
            int yHappiness = y0 + 2;
            int yHunger = y0 + 3;
            int yClean = y0 + 4;

            int yHelp = y0 + 6;

            PetView.ShowBarAt("Energy", pet.Stats.Energy, 10, left, yEnergy);
            PetView.ShowBarAt("Health", pet.Stats.Health, 10, left, yHealth);
            PetView.ShowBarAt("Happiness", pet.Stats.Happiness, 10, left, yHappiness);
            PetView.ShowBarAt("Hunger", pet.Stats.Hunger, 10, left, yHunger);
            PetView.ShowBarAt("Cleanliness", pet.Stats.Cleanliness, 10, left, yClean);
       




            TimeSpan tEnergy = TimeSpan.FromSeconds(4.0);
            TimeSpan tHealth = TimeSpan.FromSeconds(4.5);
            TimeSpan tHappiness = TimeSpan.FromSeconds(3.0);
            TimeSpan tHunger = TimeSpan.FromSeconds(2.0);
            TimeSpan tCleanloss = TimeSpan.FromSeconds(3.0);
            TimeSpan tSickness = TimeSpan.FromSeconds(4.0);

       
            DateTime nextEnergy = DateTime.UtcNow + tEnergy;
            DateTime nextHealth = DateTime.UtcNow + tHealth;
            DateTime nextHappiness = DateTime.UtcNow + tHappiness;
            DateTime nextHunger = DateTime.UtcNow + tHunger;
            DateTime nextC = DateTime.UtcNow + tCleanloss;
            DateTime nextS = DateTime.UtcNow + tSickness;



            bool running = true; 
            while (running && pet.Stats.Health > 0 && pet.Stats.Energy > 0)
            {
                

                var now = DateTime.UtcNow;
                if(now > nextEnergy)
                {
                    pet.Stats.Energy = PetStats.Clamp(pet.Stats.Energy-1,0,10);
                    PetView.ShowBarAt("Energy",pet.Stats.Energy, 10, left, yEnergy);
                    nextEnergy += tEnergy;
                }
                if (now >= nextHunger)
                {
                    pet.Stats.Hunger = PetStats.Clamp(pet.Stats.Hunger + 1,0,10);
                    PetView.ShowBarAt("Hunger", pet.Stats.Hunger, 10, left, yHunger);
                    nextHunger += tHunger;
                }
                if (now >= nextC)
                {
                    pet.Stats.Cleanliness = PetStats.Clamp(pet.Stats.Cleanliness - 1,0,10);
                    PetView.ShowBarAt("Cleanliness", pet.Stats.Cleanliness, 10, left, yClean);
                    nextC += tCleanloss;
                }
                if(now > nextHealth)
                {
                    if(!pet.Stats.Sickness && (pet.Stats.Cleanliness <= 3 || pet.Stats.Hunger >= 8 ))
                    {
                        if(new Random().Next(3) == 0) pet.Stats.Sickness = true;
                    }
                    nextS += tSickness;
                }


                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    switch (key)
                    {
                        case ConsoleKey.Q: PetAction.Feed(pet); break;
                        case ConsoleKey.W: PetAction.Sleep(pet); break;
                        case ConsoleKey.E: PetAction.Play(pet); break;
                        case ConsoleKey.R: PetAction.Clean(pet); break;
                        case ConsoleKey.T: PetAction.Medicate(pet); break;
                        case ConsoleKey.Y: running = false; break;

                    }

                    PetView.ShowBarAt("Energy", pet.Stats.Energy, 10, left, yEnergy);
                    PetView.ShowBarAt("Health", pet.Stats.Health, 10, left, yHealth);
                    PetView.ShowBarAt("Happiness", pet.Stats.Happiness, 10, left, yHappiness);
                    PetView.ShowBarAt("Hunger", pet.Stats.Hunger, 10, left, yHunger);
                    PetView.ShowBarAt("Cleanliness", pet.Stats.Cleanliness, 10, left, yClean);
                }
                Thread.Sleep(30);

                if (now >= nextHealth)
                {
                    int healthPenalty = 0;
                    if (pet.Stats.Hunger >= 8) healthPenalty++;
                    if (pet.Stats.Energy <= 2) healthPenalty++;
                    if (pet.Stats.Cleanliness <= 3) healthPenalty++;
                    if (pet.Stats.Sickness) healthPenalty++;

                    if (healthPenalty > 0)
                        pet.Stats.Health = PetStats.Clamp(pet.Stats.Health - healthPenalty, 0, 10);

                    PetView.ShowBarAt("Health", pet.Stats.Health, 10, left, yHealth);
                    nextHealth += tHealth;   
                }

                if (now >= nextHappiness)
                {
                    int moodPenalty = 0;
                    if (pet.Stats.Hunger >= 7) moodPenalty++;
                    if (pet.Stats.Energy <= 2) moodPenalty++;
                    if (pet.Stats.Cleanliness <= 3) moodPenalty++;

                    if (moodPenalty > 0)
                        pet.Stats.Happiness = PetStats.Clamp(pet.Stats.Happiness - moodPenalty, 0, 10);

                    PetView.ShowBarAt("Happiness", pet.Stats.Happiness, 10, left, yHappiness);
                    nextHappiness += tHappiness;
                }

                
                if (now >= nextS)
                {
                    if (!pet.Stats.Sickness && (pet.Stats.Cleanliness <= 3 || pet.Stats.Hunger >= 8))
                        if (rng.Next(3) == 0) pet.Stats.Sickness = true;

                    nextS += tSickness;
                }


            }
            Console.SetCursorPosition(0, yHelp +2);
            Console.WriteLine("game over");
        }

       
    }
}


        

    


