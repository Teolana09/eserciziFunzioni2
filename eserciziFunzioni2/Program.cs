
namespace eserciziFunzioni2
{
    internal class Program
    {
        static string PasswordRobusta(string password)
        {
            
            string pulita = password.Trim();

           
            if (pulita.Length < 8)
            {
                return "La password è troppo corta (minimo 8 caratteri).";
            }

            
            if (pulita.ToLower() == "password")
            {
                return "La password non è solida (non usare 'password').";
            }

            return "La password è robusta.";
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Progetto 2 Funzioni 08/02/2026");
            Console.WriteLine("Inserisci una password:");

            string pass = Console.ReadLine();

            
            string risultato = PasswordRobusta(pass);
            Console.WriteLine(risultato);

           
            
        }
    }
}