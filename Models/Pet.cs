using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tamagotch.Models
{
    public class Pet
    {
        public string? Name {  get; set; }
        public string Type { get; set; }

        public PetStats Stats { get; set; } = new PetStats();
    }
}
