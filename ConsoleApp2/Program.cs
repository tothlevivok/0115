namespace ConsoleApp2
{
    public class Program
    {
        static ServerConnection server = new ServerConnection("http://localhost:3000");
        static async Task Main(string[] args)
        {
            await WriteAll();
        }

        private static async Task WriteAll()
        {
            Console.WriteLine("[1] - Regisztráció");
            Console.WriteLine("[2] - Bejelentkezés");
            Console.WriteLine("[3] - Létrehozás");

            int option = int.Parse(Console.ReadLine());

            switch (option)
            {
                case 1:
                    await RegisterUser();
                    break;
                case 2:
                    await Login();
                    break;
                case 3:
                    await CreateArtwork();
                    break;
                default:
                    Console.WriteLine("Érvénytelen opció");
                    break;
            }

            await WriteAll();
        }


        private static async Task RegisterUser()
        {
            Console.WriteLine("Felhasználónév: ");
            string username = Console.ReadLine();
            Console.WriteLine("Jelszó: ");
            string password = Console.ReadLine();
            await server.Register(username, password);
            Console.WriteLine("Sikeres regisztráció!");
        }

        private static async Task<bool> Login()
        {
            Console.WriteLine("Felhasználónév: ");
            string username = Console.ReadLine();
            Console.WriteLine("Jelszó: ");
            string password = Console.ReadLine();
            bool logined = await server.Login(username, password);
            Console.WriteLine(logined ? "Sikeres bejelentkezés!" : "Sikertelen bejelentkezés!");
            return logined;
        }

        private static async Task CreateArtwork()
        {
            Console.WriteLine("Cím: ");
            string title = Console.ReadLine();
            Console.WriteLine("Érték: ");
            int value = int.Parse(Console.ReadLine());
            await server.createArtwork(title, value);
            Console.WriteLine("Műalkotás létrehozva!");
        }
    }
}
