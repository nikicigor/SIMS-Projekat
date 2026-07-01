namespace SimsProj.Aplikacija.Repositories;

public static class SkladistePodataka
{
    private static readonly string DataDirectory = Path.Combine(
        Directory.GetCurrentDirectory(), "Data");

    public static string GetFilePath(string fileName)
    {
        Directory.CreateDirectory(DataDirectory);
        return Path.Combine(DataDirectory, fileName);
    }

    public static List<string[]> ReadAllRecords(string filePath, char delimiter = '|')
    {
        if (!File.Exists(filePath))
            return new List<string[]>();

        var lines = File.ReadAllLines(filePath);
        if (lines.Length <= 1)
            return new List<string[]>();

        return lines.Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => line.Split(delimiter))
            .ToList();
    }

    public static void WriteAllRecords(string filePath, string header, List<string> lines)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        var allLines = new List<string> { header };
        allLines.AddRange(lines);
        File.WriteAllLines(filePath, allLines);
    }

    public static void InitializeIfEmpty(string filePath, string header, List<string>? seedLines = null)
    {
        if (File.Exists(filePath)) return;

        var lines = new List<string> { header };
        if (seedLines != null)
            lines.AddRange(seedLines);
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        File.WriteAllLines(filePath, lines);
    }
}
