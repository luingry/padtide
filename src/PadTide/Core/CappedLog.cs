using System.IO;

namespace PadTide.Core
{
    /// <summary>Appends to a text log that never grows past a limit: a full log becomes ".old" and a new one starts.</summary>
    public static class CappedLog
    {
        public const long MaxBytes = 256 * 1024;

        public static void Append(string path, string text)
        {
            var log = new FileInfo(path);
            if (log.Exists && log.Length >= MaxBytes)
            {
                var previous = path + ".old";
                File.Delete(previous);
                File.Move(path, previous);
            }
            File.AppendAllText(path, text);
        }
    }
}
