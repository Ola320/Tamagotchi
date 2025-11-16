using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tamagotch.Models
{
    public class PetStats
    {
        public int Happiness { get; set; } = 10;
        public int Energy { get; set; } = 10;
        public int Hunger { get; set; } = 10;
        public int Health { get; set; } = 10;

        public int Cleanliness { get; set; }

        public bool Sickness { get; set; } = false;

        public static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }
            if (value > max) { return max; }

            return value;
        }
    }
}
