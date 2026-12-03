using System.Diagnostics;

namespace UrHajosJatek
{
    internal class Program
    {
        static int sor = 20;
        static int oszlop = 40;
        static char[,] palya = new char[sor, oszlop];
        static int jatekosHely = oszlop / 2;
        static Random r = new Random();
        static int pontSzam = 0;
        static bool jatekVege = false;
        static bool valtozas = false;
        static char ures = ' ';
        static char ellenseg = 'X';
        static char lovedek = '|';
        static char anyahajo = 'A';
        
        static void AlapHelyzet()
        {
            for (int i = 0; i < sor; i++)
            {
                for (int j = 0; j < oszlop; j++)
                {
                    palya[i, j] = ures;
                }
            }
            UjEllensegek();
        }


        static void UjEllensegek()
        {
            for (int i = 0; i < 3; i++)
            {
                int index = r.Next(0, oszlop);
                palya[0, index] = ellenseg;
            }
        }

        static void PalyaKirajzol()
        {
            Console.SetCursorPosition(0, 0);
            for (int i = 0; i < sor; i++)
            {
                for (int j = 0; j < oszlop; j++)
                {
                    if (i == sor - 1 && j == jatekosHely)
                    {
                        Console.Write(anyahajo);
                    }
                    else
                    {
                        Console.Write(palya[i, j]);
                    }
                }
                Console.WriteLine();
            }
            Console.Write($"Pontszám: {pontSzam}   (a/d: mozgás, w: lövés)      ");
        }

        static void Loves()
        {
            int sorLovedek = sor - 2;

            if (palya[sorLovedek, jatekosHely] == ellenseg)
            {
                palya[sorLovedek, jatekosHely] = ures;
                pontSzam++;
            }
            else
            {
                palya[sorLovedek, jatekosHely] = lovedek;
            }
        }

        static void LovedekMozgat()
        {
            for (int i = 0; i < sor; i++)
            {
                for (int j = 0; j < oszlop; j++)
                {
                    if (palya[i, j] == lovedek)
                    {
                        palya[i, j] = ures;

                        if (i > 0)
                        {
                            if (palya[i - 1, j] == ellenseg)
                            {
                                palya[i - 1, j] = ures;
                                pontSzam++;
                            }
                            else
                            {
                                palya[i - 1, j] = lovedek;
                            }
                        }
                    }
                }
            }
        }

        static void EllensegMozgat()
        {
            for (int i = sor - 2; i >= 0; i--)
            {
                for (int j = 0; j < oszlop; j++)
                {
                    if (palya[i, j] == ellenseg)
                    {
                        palya[i, j] = ures;

                        if (i + 1 == sor - 1)
                        {
                            jatekVege = true;
                            palya[i + 1, j] = ellenseg;
                        }
                        else if (palya[i + 1, j] == lovedek)
                        {
                            palya[i + 1, j] = ures;
                            pontSzam++;
                        }
                        else
                        {
                            palya[i + 1, j] = ellenseg;
                        }
                    }
                }
            }
            if (!jatekVege)
            {
                UjEllensegek();
            }
        }

        static void Bemenet()
        {
            while (Console.KeyAvailable)
            {
                ConsoleKey billentyu = Console.ReadKey(true).Key;

                if (billentyu == ConsoleKey.A && jatekosHely > 0)
                {
                    jatekosHely--;
                    valtozas = true;
                }
                else if (billentyu == ConsoleKey.D && jatekosHely < oszlop - 1)
                {
                    jatekosHely++;
                    valtozas = true;
                }
                else if (billentyu == ConsoleKey.W)
                {
                    Loves();
                    valtozas = true;
                }
            }
        }

        static void JatekCiklus()
        {
            Stopwatch ora = Stopwatch.StartNew();
            long utolsoEllensegLepes = 250;
            long utolsoLovedekLepes = 0;
            const int ellensegKozMs = 600;
            const int lovedekKozMs = 80;
            while (!jatekVege)
            {
                valtozas = false;
                long most = ora.ElapsedMilliseconds;
                Bemenet();
                if (most - utolsoLovedekLepes >= lovedekKozMs)
                {
                    LovedekMozgat();
                    utolsoLovedekLepes = most;
                    valtozas = true;
                }
                if (most - utolsoEllensegLepes >= ellensegKozMs)
                {
                    EllensegMozgat();
                    utolsoEllensegLepes = most;
                    valtozas = true;
                }
                if (valtozas)
                {
                    PalyaKirajzol();
                }
            }
        }

        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            Console.Clear();
            AlapHelyzet();
            PalyaKirajzol();
            JatekCiklus();
            Console.Clear();
            Console.WriteLine("\t    JÁTÉK VÉGE!");
            Console.WriteLine($"\tElért pontszámod: {pontSzam}");
        }
    }
}