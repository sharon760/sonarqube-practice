using System;
using System.Threading.Tasks;

namespace App
{
    public class Program
    {
        // Valid entry point for .NET 6/7/8
        public static async Task Main(string[] args)
        {
            Console.WriteLine("Sonar practice app starting...");

            // (1) Hard-coded secret usage (will fix later)
            Console.WriteLine($"Secret length: {Secrets.API_KEY.Length}");

            // (2) HTTP no-timeout + blocking (inside HttpFetcher)
            var fetcher = new HttpFetcher();
            var text = await fetcher.GetTextAsync("https://example.com");
            Console.WriteLine($"Fetched {text.Length} chars");

            // (3) Regex without timeout (inside RegexUtil)
            string notes = "../en/AgentModule/FileDownload.ashx?agentId=NewAgent&photoId=11111111-1111-1111-1111-111111111111";
            string replaced = RegexUtil.ReplaceAgentId(notes, "NewAgent", "00000000-0000-0000-0000-000000000000");
            Console.WriteLine(replaced);

            // (4) Weak crypto (inside CryptoUtil)
            Console.WriteLine($"MD5 of 'hello' = {CryptoUtil.HashMd5("hello")}");

            // (5) Path traversal (inside FileService)
            var fs = new FileService("/tmp/appdata");
            Console.WriteLine($"Load file result: {fs.LoadUserFile("../../etc/passwd").StartsWith("OK")}");
        }
    }
}
