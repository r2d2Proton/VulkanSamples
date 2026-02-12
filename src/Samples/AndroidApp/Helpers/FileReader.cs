namespace AndroidApp.Helpers;

internal sealed class FileReader(string directoryPath)
{
#if DEBUG

    struct _LOADED_FILE
    {
        public string fullPath;
        public int length;
        public int processed;
        public int count;
    };

    static Dictionary<string, _LOADED_FILE> loadedFiles = new();

    static public void DumpLoadedFiles()
    {
        System.Diagnostics.Debug.WriteLine("=== LOADED FILES ===");

        foreach (KeyValuePair<string, _LOADED_FILE> kv in loadedFiles)
        {
            _LOADED_FILE f = kv.Value;
            System.Diagnostics.Debug.WriteLine(
                $"{f.fullPath} | length={f.length} | processed={f.processed} | count={f.count}");
        }

        System.Diagnostics.Debug.WriteLine("====================");
    }
#endif

    public ArraySegment<byte> ReadFile(string fileName)
    {
        string fullPath = Path.Combine(directoryPath, fileName);

        using Stream stream = FileSystem.OpenAppPackageFileAsync(fullPath).Result;
        using MemoryStream memoryStream = new();
        stream.CopyTo(memoryStream);

#if DEBUG
        // add fullPath to loadedFiles
        ref _LOADED_FILE entry = ref System.Runtime.InteropServices.CollectionsMarshal.GetValueRefOrAddDefault(loadedFiles, fullPath, out bool exists);

        if (!exists)
        {
            entry.fullPath = fullPath;
            entry.length = 0;
            entry.processed = 0;
            entry.count = 0;
        }

        entry.count++;
        entry.length = (int)memoryStream.Length;
        entry.processed += (int)memoryStream.Length;
#endif

        return new ArraySegment<byte>(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
    }
}
