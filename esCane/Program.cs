namespace esCane
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cane cane1 = new Cane();
            cane1.Nome = "Ringhio";
            cane1.Razza = "Labrador";
            cane1.Proprietario = new persona();
            cane1.Proprietario.Nome = "Simone";
            cane1.Proprietario.Cognome = "Rossi";
            Console.WriteLine($"Il cane {cane1.Nome} di razza {cane1.Razza} appartiene a {cane1.Proprietario.Nome} {cane1.Proprietario.Cognome}");
        }
    }
}
