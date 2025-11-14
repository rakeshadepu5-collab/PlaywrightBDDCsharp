using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace PlaywrightTests.Utils
{
    public record Creds(string Email, string Password);

    public static class CredentialStore
    {
        private static string GetWorkDirectory()
        {
            return Directory.GetCurrentDirectory();
        }

        // Save email and password in a JSON file
        public static async Task SaveAsync(string email, string password)
        {
            var filePath = Path.Combine(GetWorkDirectory(), $"lastUser_{DateTime.Now:yyyyMMddHHmmss}.json");
            var json = JsonSerializer.Serialize(new Creds(email, password));
            await File.WriteAllTextAsync(filePath, json);
            Console.WriteLine($"[INFO] Saved creds in: {Path.GetFileName(filePath)}");
        }

        // Read data (last created file)
        public static async Task<Creds?> LoadAsync()
        {
            var dir = GetWorkDirectory();
            var files = Directory.GetFiles(dir, "lastUser_*.json");
            if (files.Length == 0) return null;

            // bring latest file
            var latest = files.OrderByDescending(f => f).First();
            var json = await File.ReadAllTextAsync(latest);
            return JsonSerializer.Deserialize<Creds>(json);
        }
    }
}

