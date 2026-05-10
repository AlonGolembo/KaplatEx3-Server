using KaplatEx3_Server;
using System;
using System.Threading.Tasks;

namespace KaplatEx2_Client
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Hello! This is a server console!\n");

            Book book = new Book();
            List<Genre> myGenres = new List<Genre>();
            myGenres.Add(Genre.PROFESSIONAL);
            myGenres.Add(Genre.NOVEL);

            book.genre = myGenres;
            foreach (Genre g in book.genre)
            {
                Console.WriteLine(g);
            }
        }
    }
}