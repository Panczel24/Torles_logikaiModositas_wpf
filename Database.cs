using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Torles_logikaiModositas
{
    internal class Database
    {
        private static string ConnectionString = "server=localhost; Database=librarydb; Uid=root; pwd=;";

        public static List<Book> GetBooks()
        {
            var books = new List<Book>();
            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "SELECT * FROM books";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string title = reader.GetString("title");
                            string author = reader.GetString("author");
                            int year = reader.GetInt32("year");
                            bool available = reader.GetBoolean("available");

                            books.Add(new Book(id, title, author, year, available));
                        }
                    }
                       
                }
            }
            return books;
        }


        public static void UpdateBook(int id, bool available)
        {
            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "UPDATE books SET available = @available WHERE id= @id";
                using(var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@available", available);

                    cmd.ExecuteNonQuery();
                }

            }

        }



        public static void Delete(int id)
        {
            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "DELETE FROM books WHERE id= @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                }
            }
        }
    }
}
