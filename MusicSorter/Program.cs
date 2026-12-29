using System;
using System.IO;

namespace MusicSorter
{
    class Program
    {
        static void Main(string[] args)
        {
            string sourcePath = args.Length > 0
                ? Path.GetFullPath(args[0])
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Music");

            if (!Directory.Exists(sourcePath))
            {
                Console.WriteLine("Music folder not found: " + sourcePath);
                Console.Write("Enter the path containing MP3 files (or press Enter to exit): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    return;

                sourcePath = Path.GetFullPath(input.Trim());
            }

            if (!Directory.Exists(sourcePath))
            {
                Console.WriteLine("Invalid folder: " + sourcePath);
                return;
            }

            MusicSorter sorter = new MusicSorter(sourcePath);

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Sort by Name Press 1");
                Console.WriteLine("Sort by Size Press 2");
                Console.WriteLine("Sort by Title Press 3");
                Console.WriteLine("Sort by Artist Press 4");
                Console.WriteLine("Sort by Album Press 5");
                Console.Write("Selection (or press Enter to exit): ");
                string selection = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(selection))
                    return;

                Console.Clear();

                if (selection == "1")
                    sorter.SortByName();
                else if (selection == "2")
                    sorter.SortBySize();
                else if (selection == "3")
                    sorter.SortByTitle();
                else if (selection == "4")
                    sorter.SortByArtist();
                else if (selection == "5")
                    sorter.SortByAlbum();
                else
                    Console.WriteLine("Please enter a number from 1 to 5.");
            }
        }
    }
}
