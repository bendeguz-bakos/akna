namespace akna
{
    internal class Program
    {
        static void PalyaRajzolas(bool[,] aknaPalyaReteg, bool[,] lovesek)
        {
            Console.Clear();
            for (int i = 0; i < aknaPalyaReteg.GetLength(0); i++)//x
            {
                for (int j = 0; j < aknaPalyaReteg.GetLength(1); j++)//y
                {
                    Console.SetCursorPosition(j, i);
                    if (lovesek[i, j])
                    {
                        if (aknaPalyaReteg[i, j])
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write('X');
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        else
                        {
                            Console.Write('#');
                        }
                    }
                    else
                    {
                        Console.Write('~');
                    }
                }
            }
            Console.SetCursorPosition(0, aknaPalyaReteg.GetLength(0) + 2);
            Console.WriteLine("A bal felső mező az (1, 1). Az oszlopszám\r\njobbra, a sorszám lefelé nő. Bármelyik koordinátánál a −1 azonnal befejezi a já tékot. ");
        }
        static void Main(string[] args)
        {
            byte szelesseg;
            byte magassag;
            do
            {
                Console.WriteLine("Add meg a pálya szélességét(5-70)");
                szelesseg = byte.Parse(Console.ReadLine());
                Console.WriteLine("Add meg a pálya magasságát(5-20)");
                magassag = byte.Parse(Console.ReadLine());
                if (magassag * szelesseg < 10)
                {
                    Console.WriteLine("Nem elég nagy a pálya!");
                }
                if (!(szelesseg <= 70 && magassag <= 20 && szelesseg >= 1 && magassag >= 1))
                {
                    Console.WriteLine("A megadott méretek nem megfelelőek");
                }
            }
            while (!(szelesseg <= 70 && magassag <= 20 && szelesseg >= 1 && magassag >= 1) || magassag * szelesseg < 10);
            bool[,] aknaPalyaReteg = new bool[magassag, szelesseg];
            bool[,] lovesek = new bool[magassag, szelesseg];
            Random vel = new Random();

            int kivantAknaSzam = 0;
            do
            {

                if (kivantAknaSzam > Math.Floor(aknaPalyaReteg.Length * 0.1))
                {
                    Console.WriteLine("A megadott akna mennyiség nem megfelelő");
                }
                Console.WriteLine($"A pálya mérete {aknaPalyaReteg.Length} cella.Hány aknát szeretnél? (1-{Math.Floor(aknaPalyaReteg.Length * 0.1)})");
                kivantAknaSzam = int.Parse(Console.ReadLine());
            }
            while (kivantAknaSzam > Math.Floor(aknaPalyaReteg.Length * 0.1));

            byte aknakSzama = 0;
            for (int i = 0; i < aknaPalyaReteg.GetLength(0); i++)
            {
                for (int j = 0; j < aknaPalyaReteg.GetLength(1); j++)
                {
                    aknaPalyaReteg[i, j] = false;
                }
            }

            do
            {
                int aknaX = vel.Next(0, szelesseg);
                int aknaY = vel.Next(0, magassag);
                if (!aknaPalyaReteg[aknaY, aknaX])
                {
                    aknaPalyaReteg[aknaY, aknaX] = true;
                    aknakSzama++;
                }
            } while (aknakSzama < kivantAknaSzam);
            Console.Clear();
            for (int i = 0; i < aknaPalyaReteg.GetLength(0); i++)
            {
                for (int j = 0; j < aknaPalyaReteg.GetLength(1); j++)
                {
                    Console.SetCursorPosition(j, i);
                    Console.Write('~');
                }
            }
            Console.SetCursorPosition(0, magassag + 2);
            Console.WriteLine("A bal felső mező az (1, 1). Az oszlopszám\r\njobbra, a sorszám lefelé nő. Bármelyik koordinátánál a −1 azonnal befejezi a játékot. ");
            bool kilepette = false;
            while (!kilepette)
            {
                Console.WriteLine("Írd be mi legyen az 'X' koordinátája a lövésnek (-1 a kilépéshez)");
                int lovesX = int.Parse(Console.ReadLine());
                if (lovesX == -1)
                {
                    kilepette = true;
                    break;
                }

                Console.WriteLine("Írd be mi legyen az 'Y' koordinátája a lövésnek (-1 a kilépéshez)");
                int lovesY = int.Parse(Console.ReadLine());
                if (lovesY == -1)
                {
                    kilepette = true;
                    break;
                }

                if (lovesX < 1 || lovesX > szelesseg || lovesY < 1 || lovesY > magassag)
                {
                    Console.WriteLine("A koordináták a megadott pályán kívül vannak.");
                    continue;
                }

                lovesek[lovesY - 1, lovesX - 1] = true;
                PalyaRajzolas(aknaPalyaReteg, lovesek);

            }
        }
    }
}
