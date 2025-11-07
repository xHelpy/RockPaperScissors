using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        class Game
        {
            protected int ruch;
            protected int wygraneGracz = 0;
            protected int wygraneKomputer = 0;
            protected int maxwygrane = 0;
            protected int maxwygraneKomputer = 0;
            protected string gracz = "";


            public int startNewGame()
            {
                Console.WriteLine("Podaj Imie");
                gracz = Console.ReadLine();
                Console.WriteLine("\n Podaj limit wygranych rund: ");
                maxwygrane = int.Parse(Console.ReadLine());
                Console.WriteLine("\n*** Instrukcja Obsługi ***");
                Console.WriteLine("\n1 - Kamień");
                Console.WriteLine("\n2 - Papier");
                Console.WriteLine("\n3 - Nożyce");
                Console.WriteLine("\nx - Zakończ gre");
                Console.WriteLine("\nn - Nowa Gra");
                return 0;
            }

            public int getPlayerMove()
            {
                int ruch = int.Parse(Console.ReadLine());

                return ruch;
            }

            public int getComputerMove()
            {
                Random rand = new Random();
                int ruchKomputera = rand.Next(1, 4);

                return ruchKomputera;
            }

            public int showResults()
            {
                Console.WriteLine("*--------*");
                Console.WriteLine("Wygrane Rundy Gracza: " + wygraneGracz);
                Console.WriteLine("Wygrane Rundy Komputera: " + wygraneKomputer);
                if (wygraneGracz == maxwygrane)
                {
                    Console.WriteLine("Zwycięzca: Gracz");
                }
                else if (wygraneKomputer == maxwygrane)
                {
                    Console.WriteLine("Zwycięzca Komputer");
                } else
                {
                    Console.WriteLine("Remis!");
                }
                Console.WriteLine("*--------*");
                Console.WriteLine("Zacząć nową grę?: ");
                string typ = Console.ReadLine();
                if (typ == "n")
                {
                    wygraneGracz = 0;
                    wygraneKomputer = 0;
                    startNewGame();
                    playRound();
                }
                if (typ == "x")
                {
                    Console.WriteLine("Dziękujemy za grę!");
                }
                return 0;
            }


            public int playRound()
            {
               
                
                while (wygraneGracz < maxwygrane && wygraneKomputer < maxwygrane)
                {
                    int Wygrany = checkRoundWinner(getPlayerMove(), getComputerMove());

                    if (Wygrany == 1)
                    {
                        wygraneGracz++;
                    }
                    else if (Wygrany == 2)
                    {
                        wygraneKomputer++;
                    }

                }
                showResults();


                return 0;
            }

            public int checkRoundWinner(int a, int b)
            {
                if (a == 1 && b == 2)
                {
                    Console.WriteLine("Kamień vs Papier | Wygrywa Komputer");
                    return 2;
                    
                }
                if (a == 2 && b == 1)
                {
                    Console.WriteLine("Papier vs Kamień| Wygrywa Gracz");
                    return 1;

                }
                if (a == 1 && b == 1)
                {
                    Console.WriteLine("Kamień vs Kamień | Remis");
                    return 0;

                }
                if (a == 3 && b == 1)
                {
                    Console.WriteLine("Nożyce vs Papier| Wygrywa Gracz");
                    return 1;

                }
                if (a == 1 && b == 3)
                {
                    Console.WriteLine("Kamień vs Nożyce| Wygrywa Gracz");
                    return 1;

                }
                if (a == 2 && b == 3)
                {
                    Console.WriteLine("Papier vs Nożyce| Wygrywa Komputer");
                    return 2;

                }
                if (a == 3 && b == 2)
                {
                    Console.WriteLine("Nożyce vs Kamień| Wygrywa Komputer");
                    return 2;

                }
                if (a == 3 && b == 3)
                {
                    Console.WriteLine("Nożyce vs Nożyce| Remis");
                    return 0;

                }
                if (a == 2 && b == 2)
                {
                    Console.WriteLine("Papier vs Papier| Remis");
                    return 0;

                }
                return 0;
            }
        }
        static void Main(string[] args)
        {
            Game game = new Game();
            game.startNewGame();
                game.playRound();
        }
    }
}
