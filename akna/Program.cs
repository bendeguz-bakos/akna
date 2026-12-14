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
            Console.WriteLine("A bal felső mező az (1, 1). Az oszlopszám\r\njobbra, a sorszám lefelé nő. Bármelyik koordinátánál az exit azonnal befejezi a játékot, a map mutatja a térképet. ");
        }
        static void Allapot(int lovesSzam, int talalat, int aknak)
        {
            Console.WriteLine($"Lövések: {lovesSzam} | Megmaradt aknák: {aknak - talalat} | Hatékonyság: {(lovesSzam == 0 ? 0 : 100.0 * talalat / lovesSzam):0.#}%");
        }
        static int Beker(string kerdes, int max, bool[,] akna, bool[,] lovesek, int lovesSzam, int talalat, int aknak)
        {
            while (true)
            {
                Console.WriteLine(kerdes);
                string valasz = Console.ReadLine().ToLower();
                if (valasz == "exit") return 0;
                if (valasz == "map")
                {
                    PalyaRajzolas(akna, lovesek);
                    Allapot(lovesSzam, talalat, aknak);
                    continue;
                }
                int szam = int.Parse(valasz);
                if (szam >= 1 && szam <= max) return szam;
            }
        }
        static void Main(string[] args)
        {
            byte szelesseg;
            byte magassag;
            do
            {
                Console.WriteLine("Add meg a pálya szélességét(5-70)");
                szelesseg = byte.Parse(Console.ReadLine());
            }
            while (szelesseg < 5 || szelesseg > 70);
            do
            {
                Console.WriteLine("Add meg a pálya magasságát(5-20)");
                magassag = byte.Parse(Console.ReadLine());
            }
            while (magassag < 5 || magassag > 20);
            bool[,] aknaPalyaReteg = new bool[magassag, szelesseg];
            bool[,] lovesek = new bool[magassag, szelesseg];
            Random vel = new Random();

            int kivantAknaSzam = 0;
            do
            {
                Console.WriteLine($"A pálya mérete {aknaPalyaReteg.Length} cella.Hány aknát szeretnél? (1-{Math.Floor(aknaPalyaReteg.Length * 0.1)})");
                kivantAknaSzam = int.Parse(Console.ReadLine());
                if (kivantAknaSzam < 1 || kivantAknaSzam > Math.Floor(aknaPalyaReteg.Length * 0.1))
                {
                    Console.WriteLine("A megadott akna mennyiség nem megfelelő");
                }
            }
            while (kivantAknaSzam < 1 || kivantAknaSzam > Math.Floor(aknaPalyaReteg.Length * 0.1));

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
            Console.WriteLine("A bal felső mező az (1, 1). Az oszlopszám\r\njobbra, a sorszám lefelé nő. Bármelyik koordinátánál az exit azonnal befejezi a játékot, a map mutatja a térképet. ");

            int lovesSzam = 0;
            int talalat = 0;
            Allapot(lovesSzam, talalat, kivantAknaSzam);

            bool kilepette = false;
            while (!kilepette)
            {
                int lovesX = Beker("Írd be mi legyen az 'X' koordinátája a lövésnek (exit a kilépéshez)", szelesseg, aknaPalyaReteg, lovesek, lovesSzam, talalat, kivantAknaSzam);
                if (lovesX == 0)
                {
                    kilepette = true;
                    break;
                }

                int lovesY = Beker("Írd be mi legyen az 'Y' koordinátája a lövésnek (exit a kilépéshez)", magassag, aknaPalyaReteg, lovesek, lovesSzam, talalat, kivantAknaSzam);
                if (lovesY == 0)
                {
                    kilepette = true;
                    break;
                }

                bool marLott = lovesek[lovesY - 1, lovesX - 1];
                bool akna = aknaPalyaReteg[lovesY - 1, lovesX - 1];
                lovesSzam++;
                if (akna && !marLott)
                {
                    talalat++;
                }

                lovesek[lovesY - 1, lovesX - 1] = true;
                PalyaRajzolas(aknaPalyaReteg, lovesek);
                Allapot(lovesSzam, talalat, kivantAknaSzam);

                if (akna && marLott)
                {
                    Console.WriteLine("Ezt az aknát már eltalálta!");
                }
                else if (akna)
                {
                    Console.WriteLine("Találat! Az akna semlegesítve.");
                }
                else
                {
                    Console.WriteLine("Üres mező.");
                    string[,] iranyok = { { "északnyugatra", "északra", "északkeletre" }, { "nyugatra", "", "keletre" }, { "délnyugatra", "délre", "délkeletre" } };
                    bool vanAkna = false;
                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            int y = lovesY - 1 + i;
                            int x = lovesX - 1 + j;
                            if (y >= 0 && y < magassag && x >= 0 && x < szelesseg && aknaPalyaReteg[y, x] && !lovesek[y, x])
                            {
                                Console.WriteLine($"Akna {iranyok[i + 1, j + 1]}.");
                                vanAkna = true;
                            }
                        }
                    }
                    if (!vanAkna) Console.WriteLine("A vizsgált mezőkön nincs akna.");
                }

                if (talalat == kivantAknaSzam)
                {
                    Console.WriteLine("Gratulálok, győzött! Minden aknát semlegesített.");
                    break;
                }
            }
        }
    }
}