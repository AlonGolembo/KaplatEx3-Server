namespace KaplatEx3_Server
{
    public class Utils
    {
        public static List<Genre> ParseGenres(string genres)
        {
            List<Genre> parsedGenres = new List<Genre>();

            if (!string.IsNullOrEmpty(genres))
            {
                // Split by comma and remove any accidental whitespace
                string[] genreStrings = genres.Split(',', StringSplitOptions.TrimEntries);

                foreach (var gStr in genreStrings)
                {
                    // Try to convert the string to the Genre enum (case-sensitive by default)
                    if (Enum.TryParse<Genre>(gStr, out Genre genre))
                    {
                        parsedGenres.Add(genre);
                    }
                    else
                    {
                        return null;
                    }
                }
            }

            return parsedGenres;
        }
    }
}
