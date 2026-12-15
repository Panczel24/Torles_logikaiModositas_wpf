using System;
using System.Collections.Generic;
using System.Text;

namespace Torles_logikaiModositas
{
    internal class Statisztika
    {
        private static List<Book> books = new List<Book>();
        public static void Run()
        {
            try
            {
                books = Database.GetBooks();

            }catch(Exception ex)
            {
                Console.WriteLine("hiba az adatbáziskapcsolódással");
                Environment.Exit(1);
            }

            KonyvekSzama();
            LegkorabbanMegjelent();
            KolcsonozhetoKonyvekSzama();
            SzerzoKonyvei();
        }


        private static void KonyvekSzama()
        {
            int db = books.Count();
            Console.WriteLine("a könyvek száma: "+db);
        }

        private static void LegkorabbanMegjelent()
        {
            Book konyv = books.OrderBy(b => b.Year).First();
            Console.WriteLine($"A legrégebbi könyv:${konyv.Title}, szerző: ${konyv.Author}, év: ${konyv.Year}");
        }

        private static void KolcsonozhetoKonyvekSzama()
        {
            int db = books.Count(b => b.Available);
            Console.WriteLine("kolcsonozhető könyvek száma: " + db);
        }

        private static void SzerzoKonyvei()
        {
            Console.WriteLine("add meg a szerző nevét: ");
            string szerzo = Console.ReadLine();

            List<Book> talalatok = books.Where(b => b.Author == szerzo).OrderBy(b=>b.Year).ToList();

            if (talalatok.Count > 0)
            {
                foreach (Book book in talalatok)
                {
                    Console.WriteLine($"{book.Title} - (${book.Year})");
                }

            }
            else
            {
                Console.WriteLine("nincs ilyen szerző az adatbázisban ");
            }

        }


    }
}
