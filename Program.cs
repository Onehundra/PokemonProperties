namespace PokemonProperties
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pokemon p = new Pokemon("Pikachu", 1, 100);

            Trainer trainer = new Trainer("Ash");

            p.Hp = 55;

            trainer.AddPokemon(p);

            trainer.ShowTeam();
            
            
        }
    }
}
