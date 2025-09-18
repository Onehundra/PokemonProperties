using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonProperties
{
    public class Trainer
    {
        //Auto property
        public string Name { get; private set; }
        private List<Pokemon> team = new List<Pokemon>();

        public Trainer(string name)
        {
            Name = name;
        }

        public void AddPokemon(Pokemon p)
        {
            team.Add(p);
        }

        public void ShowTeam()
        {
            Console.WriteLine($"{Name}s Team: ");
            foreach (Pokemon p in team)
            {
                Console.WriteLine(p.info());
            }
        }
    }
}
