using FinanTech.DTOs;
using System.Text.Json;

namespace FinanTech.Services
{
    public class JsonReaderService
    {
        public List<ClientDto> ReadClients(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    throw new FileNotFoundException(
                        $"JSON file not found: {path}");
                }

                var json = File.ReadAllText(path);

                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<ClientDto>();
                }

                var clients = JsonSerializer.Deserialize<List<ClientDto>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                return clients ?? new List<ClientDto>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Invalid JSON format: {ex.Message}");
                return new List<ClientDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error reading JSON: {ex.Message}");
                return new List<ClientDto>();
            }
        }
    }
}