using Biblioteca.Models;
using System.Globalization;

namespace Biblioteca.Data;

public static class RatingSeed
{
    public static void Seed(LibraryContext context, string path)
    {
        if (context.Rating.Any())
            return;

        var ratings = File.ReadLines(path)
            .Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line =>
            {
                var values = line.Split(',');

                return new Rating
                {
                    ReaderId = int.Parse(values[0]),
                    BookID = int.Parse(values[1]),
                    Stars = float.Parse(
                        values[2], CultureInfo.InvariantCulture)
                };
            })
            .ToList();

        context.Rating.AddRange(ratings);
        context.SaveChanges();

        Console.WriteLine(
            $"Evaluari importate: {ratings.Count}");
    }
}