using System;
using System.Collections.Generic;
using System.Text;

namespace Torles_logikaiModositas
{
    internal class Book
    {
        public Book(int id, string title, string author, int year, bool available)
        {
            Id = id;
            Title = title;
            Author = author;
            Year = year;
            Available = available;
        }

        public int Id { get; }
        public string Title { get; }
        public string Author {  get; }
        public int Year {  get; }
        public bool Available { get; }
    }
}
