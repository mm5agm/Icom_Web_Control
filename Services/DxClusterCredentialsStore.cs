using System.Text.Json;

namespace Icom_Web_Control.Services
{
    /// <summary>
    /// Stores the DX cluster password in its own JSON file (<c>dxcluster-credentials.json</c>)
    /// beside the app's other data files, separate from <c>appsettings.user.json</c>.
    /// Follows the same design as <c>CallsignLookupSettingsStore</c>: the saved password is
    /// never sent back to the browser, excluded from settings exports, full backups and
    /// diagnostic logs, and preserved when importing a backup that omits it.
    /// </summary>
    public sealed class DxClusterCredentialsStore
    {
        public const string FileName = "dxcluster-credentials.json";

        private readonly string _path;
        private readonly object _lock = new();
        private string? _cached;

        public DxClusterCredentialsStore(string path) => _path = path;

        public static string DefaultPath() => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MM5AGM", "Icom Web Control", FileName);

        /// <summary>Returns the saved DX cluster password, or <c>""</c> when none is stored.</summary>
        public string LoadPassword()
        {
            lock (_lock)
            {
                if (_cached is not null) return _cached;
                try
                {
                    if (File.Exists(_path))
                    {
                        var f = JsonSerializer.Deserialize<FileShape>(File.ReadAllText(_path));
                        if (f is not null)
                            return _cached = (f.Password ?? "").Trim();
                    }
                }
                catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
                {
                }
                return _cached = "";
            }
        }

        /// <summary>True when a non-empty password is stored.</summary>
        public bool HasPassword() => LoadPassword().Length > 0;

        /// <summary>
        /// Saves a new password, or clears the stored password when <paramref name="password"/>
        /// is null or whitespace.
        /// </summary>
        public void SavePassword(string? password)
        {
            lock (_lock)
            {
                var trimmed = (password ?? "").Trim();
                if (trimmed.Length == 0)
                {
                    if (File.Exists(_path))
                        File.Delete(_path);
                    _cached = "";
                    return;
                }

                var dir = Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);
                var tmp = _path + ".tmp";
                File.WriteAllText(tmp, JsonSerializer.Serialize(new FileShape { Password = trimmed }));
                File.Move(tmp, _path, overwrite: true);
                _cached = trimmed;
            }
        }

        /// <summary>Clears any saved password.</summary>
        public void ClearPassword() => SavePassword("");

        private sealed class FileShape
        {
            public string? Password { get; set; }
        }
    }
}
