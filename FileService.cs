using System.IO;

namespace App
{
    public class FileService
    {
        private readonly string _root;
        public FileService(string root) => _root = root;

        public string LoadUserFile(string relativePath)
        {
            var full = Path.Combine(_root, relativePath); // intentionally unsafe
            if (!File.Exists(full)) return "NOT_FOUND";
            var content = File.ReadAllText(full);
            return "OK:" + content.Length;
        }
    }
}
