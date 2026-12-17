using System.Text.Json;

namespace LibraryManagementSystem.Application.Seeders.Models;

public static class InitialDataLoader
{
	public static InitialDataModel Load()
	{
		var filePath = Path.Combine(AppContext.BaseDirectory, "Configuration", "initial-data.json");
		if (!File.Exists(filePath)) throw new FileNotFoundException("Initial data JSON file was not found.", filePath);

		var json = File.ReadAllText(filePath);
		var options = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		};
		var data = JsonSerializer.Deserialize<InitialDataModel>(json, options);

		return data ?? throw new InvalidOperationException("Initial data JSON file is empty or invalid.");
	}
}