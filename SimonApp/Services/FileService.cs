using SimonSaysApp.Models;
using System.Text;

namespace SimonSaysApp.Services;

public class FileService
{
    private readonly string filePath = Path.Combine(FileSystem.AppDataDirectory, "results.txt");

    public async Task SaveResultAsync(GameResult result)
    {
        string line = result.ToString();
        await File.AppendAllTextAsync(filePath, line + Environment.NewLine);
    }

    public async Task<List<GameResult>> LoadResultsAsync()
    {
        var list = new List<GameResult>();
        if (!File.Exists(filePath))
            return list;

        var lines = await File.ReadAllLinesAsync(filePath);
        foreach (var line in lines)
        {
            // Простое преобразование обратно — можно оставить как строку
            // Для полного восстановления объекта можно парсить через разделители
            list.Add(new GameResult { PlayerName = line });
        }
        return list;
    }
}
