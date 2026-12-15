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
                            Console.Write('o');
                        }
                    }
                    else
                    {
                        Console.Write('.');
                    }
                }
            }
            Console.SetCursorPosition(0, aknaPalyaReteg.GetLength(0) + 2);
            Console.WriteLine("A bal felső mező az (1, 1). Az oszlopszám\r\njobbra, a sorszám lefelé nő. Bármelyik koordinátánál az 'exit' szó azonnal befejezi a játszmát. ");
        }
        static void Main(string[] args)
        {
            int szelesseg;
            int magassag;
            do
            {
                Console.WriteLine("Add meg a pálya szélességét(5-70)");
                szelesseg = int.Parse(Console.ReadLine());
                Console.WriteLine("Add meg a pálya magasságát(5-20)");
                magassag = int.Parse(Console.ReadLine());
                if (magassag * szelesseg < 10)
                {
                    Console.WriteLine("Nem elég nagy a pálya!");
                }
                if (!(szelesseg <= 70 && magassag <= 20 && szelesseg >= 5 && magassag >= 5))
                {
                    Console.WriteLine("A megadott méretek nem megfelelőek");
                }
            }
            while (!(szelesseg <= 70 && magassag <= 20 && szelesseg >= 5 && magassag >= 5) || magassag * szelesseg < 10);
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
            while (kivantAknaSzam > Math.Floor(aknaPalyaReteg.Length * 0.1) || kivantAknaSzam < 1);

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

            bool kilepette = false;
            int talalatokSzama = 0;
            int lovesekSzama = 0;
            while (!kilepette)
            {
                if (talalatokSzama == kivantAknaSzam)
                {
                    Console.WriteLine($"Találatok száma: {talalatokSzama}, lövések száma: {lovesekSzama}, hatékonység: {(lovesekSzama > 0 ? (double)talalatokSzama / lovesekSzama * 100 : 0)}%, maradék aknák: {kivantAknaSzam - talalatokSzama}db");

                    Console.WriteLine("Gratulálok, minden aknát megtaláltál!");
                    Console.ReadKey(true);
                    break;
                }
                Console.Clear();

                Console.WriteLine($"Találatok száma: {talalatokSzama}, lövések száma: {lovesekSzama}, hatékonység: {(lovesekSzama > 0 ? (double)talalatokSzama / lovesekSzama * 100 : 0)}%, maradék aknák: {kivantAknaSzam - talalatokSzama}db");
                Console.WriteLine("A bal felső mező az (1, 1). Az oszlopszám\r\njobbra, a sorszám lefelé nő. Bármelyik koordinátánál az 'exit' szó azonnal befejezi a játékot. ");
                Console.WriteLine("Írd be mi legyen az 'X' koordinátája a lövésnek ('exit' a kilépéshez)");
                string bemenet = Console.ReadLine();
                int lovesY;
                int lovesX;
                try
                {
                    lovesX = int.Parse(bemenet) - 1;

                }
                catch (FormatException)
                {
                    if (bemenet.ToLower() == "exit")
                    {
                        kilepette = true;
                        Console.WriteLine("Kilépett a játékból.");
                        break;
                    }
                    else if (bemenet.ToLower() == "map")
                    {
                        PalyaRajzolas(aknaPalyaReteg, lovesek);
                        Console.ReadKey(true);
                    }
                    continue;
                }

                Console.WriteLine("Írd be mi legyen az 'Y' koordinátája a lövésnek ('exit' a kilépéshez)");
                bemenet = Console.ReadLine();
                try
                {
                    lovesY = int.Parse(bemenet) - 1;

                }
                catch (FormatException)
                {
                    if (bemenet.ToLower() == "exit")
                    {
                        kilepette = true;
                        Console.WriteLine("Kilépett a játékból.");
                        break;
                    }
                    else if (bemenet.ToLower() == "map")
                    {
                        PalyaRajzolas(aknaPalyaReteg, lovesek);
                        Console.ReadKey(true);
                    }
                    continue;
                }

                if (lovesX < 0 || lovesX >= szelesseg || lovesY < 0 || lovesY >= magassag)
                {
                    Console.WriteLine("A koordináták a megadott pályán kívül vannak.");
                    continue;
                }
                if (lovesek[lovesY, lovesX])
                {
                    if (aknaPalyaReteg[lovesY, lovesX])
                    {
                        Console.WriteLine("Ezt az aknát már eltalálta!");
                    }
                    else
                    {
                        Console.WriteLine("Már lőttél ide!");
                    }

                    Console.ReadKey(true);
                    lovesekSzama++;
                    continue;
                }
                else
                {
                    lovesek[lovesY, lovesX] = true;

                    if (aknaPalyaReteg[lovesY, lovesX])
                    {
                        Console.WriteLine("Találat! Az akna semlegesítve");

                        talalatokSzama++;
                        lovesekSzama++;
                    }
                    else
                    {
                        Console.WriteLine("Nem talalat");
                        lovesekSzama++;
                        bool talaltAknat = false;
                        for (int i = 1; i < 4; i++)
                        {
                            try
                            {
                                if (aknaPalyaReteg[lovesY - i, lovesX] && !lovesek[lovesY - i, lovesX])
                                {
                                    Console.WriteLine($"Északra van {i} egységre egy akna");
                                    talaltAknat = true;
                                }
                            }
                            catch (IndexOutOfRangeException)
                            {
                            }
                            try
                            {
                                if (aknaPalyaReteg[lovesY - i, lovesX - i] && !lovesek[lovesY - i, lovesX - i])
                                {
                                    Console.WriteLine($"Észak-Nyugatra van {i} egységre egy akna");
                                    talaltAknat = true;
                                }
                            }
                            catch (IndexOutOfRangeException)
                            {
                            }
                            try
                            {
                                if (aknaPalyaReteg[lovesY - i, lovesX + i] && !lovesek[lovesY - i, lovesX + i])
                                {
                                    Console.WriteLine($"Észak-Keletre van {i} egységre egy akna");
                                    talaltAknat = true;
                                }
                            }
                            catch (IndexOutOfRangeException)
                            {
                            }


                            try
                            {
                                if (aknaPalyaReteg[lovesY + i, lovesX] && !lovesek[lovesY + i, lovesX])
                                {
                                    Console.WriteLine($"Délre van {i} egységre egy akna");
                                    talaltAknat = true;
                                }
                            }
                            catch (IndexOutOfRangeException)
                            {
                            }
                            try
                            {
                                if (aknaPalyaReteg[lovesY + i, lovesX - i] && !lovesek[lovesY + i, lovesX - i])
                                {
                                    Console.WriteLine($"Dél-Nyugatra van {i} egységre egy akna");
                                    talaltAknat = true;
                                }
                            }
                            catch (IndexOutOfRangeException)
                            {
                            }
                            try
                            {
                                if (aknaPalyaReteg[lovesY + i, lovesX + i] && !lovesek[lovesY + i, lovesX + i])
                                {
                                    Console.WriteLine($"Dél-Keletre van {i} egységre egy akna");
                                    talaltAknat = true;
                                }
                            }
                            catch (IndexOutOfRangeException)
                            {
                            }
                            try
                            {
                                if (aknaPalyaReteg[lovesY, lovesX - i] && !lovesek[lovesY, lovesX - i])
                                {
                                    Console.WriteLine($"Nyugatra van {i} egységre egy akna");
                                    talaltAknat = true;

                                }
                            }
                            catch (IndexOutOfRangeException)
                            {
                            }
                            try
                            {
                                if (aknaPalyaReteg[lovesY, lovesX + i] && !lovesek[lovesY, lovesX + i])
                                {
                                    Console.WriteLine($"Keletre van {i} egységre egy akna");
                                    talaltAknat = true;

                                }
                            }
                            catch (IndexOutOfRangeException)
                            {
                            }

                        }
                        if (!talaltAknat)
                        {
                            Console.WriteLine("A vizsgált mezőkön nincs akna.");
                        }
                        Console.ReadKey(true);
                    }
                }
            }
        }
    }
}
