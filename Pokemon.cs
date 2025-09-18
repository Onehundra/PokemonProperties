using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonProperties
{
    public class Pokemon
    {

        // Auto properties
        public string Name { get; set; }
        public int Level { get; set; }

        //Private field encapsulation, HELT PRIVAT, kan vara ändras inom den egna klassen
        private int hp;


        //Property med private backing field
        public int Hp
        {
            get { return hp; }
            set
            {   
                if (value < 0)
                {
                    Console.WriteLine("Cant be less than 0");
                }
                else
                {
                    hp = value;
                }
            }
        }

        public Pokemon(string name, int level, int startHp)
        {
            Name = name;
            Level = level;
            hp = startHp;
        }

        public string info()
        {
            return $"{Name} is level {Level} and HP: {hp}";
        }
       
        
         public void Evolution(Pokemon pokemon, string name)
        {
            pokemon.Name = name;
        }


    
    }
    
}
