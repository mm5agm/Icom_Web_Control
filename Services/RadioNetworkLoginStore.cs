using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace Icom_Web_Control.Services
{
    /// <summary>
    /// The radio's Network User ID and password, encrypted in a file of their own on this
    /// computer. They are never sent to a browser, logged, or put in a settings export or
    /// full backup (BackupController copies only the files it names).
    ///
    /// They are kept with the address they were typed for and never sent to another, so
    /// changing the address (here, or by importing settings) means typing them again.
    ///
    /// On Windows the key is tied to the Windows account, so a copied file can't be read
    /// elsewhere. Other systems have nothing to tie it to: the key is a file only this
    /// user can read, beside the login.
    /// </summary>
    public sealed class RadioNetworkLoginStore
    {
        public const string FileName = "radio-network-login.json";
        public const string KeyFolder = "radio-network-key";

        /// <summary>The longest the radio takes for either (IC-7300MK2 Basic Manual, SET > Network).</summary>
        public const int MaxLength = 16;

        public sealed record Login(string Host, string User, string Password)
        {
            // A record prints its contents, and this must never reach a log.
            public override string ToString() => "(login)";
        }

        private readonly string _path;
        private readonly Lazy<IDataProtector> _protector;
        private readonly object _lock = new();
        private bool _loaded;
        private Login? _login;

        public RadioNetworkLoginStore(string folder)
        {
            _path = Path.Combine(folder, FileName);
            _protector = new Lazy<IDataProtector>(() =>
            {
                var keys = Directory.CreateDirectory(Path.Combine(folder, KeyFolder));
                if (!OperatingSystem.IsWindows())
                    keys.UnixFileMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;
                return DataProtectionProvider.Create(keys, b =>
                {
                    if (OperatingSystem.IsWindows()) b.ProtectKeysWithDpapi();
                }).CreateProtector("IWC radio network login");
            });
        }

        public static string DefaultFolder() => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MM5AGM", "Icom Web Control");

        /// <summary>Goes up at every change, so the network link knows to sign in afresh.</summary>
        public int Version { get; private set; }

        /// <summary>The login saved for this address, or null if there is none.</summary>
        public Login? For(string? host) =>
            Load() is { } l && string.Equals(l.Host, (host ?? "").Trim(), StringComparison.OrdinalIgnoreCase) ? l : null;

        /// <summary>
        /// The login to use at an address: what was typed, with the saved one filling a
        /// box left blank if it was saved for that same address. Or what is wrong.
        /// </summary>
        public (Login? Login, string? Problem) Resolve(string host, string? typedUser, string? typedPassword)
        {
            typedUser = (typedUser ?? "").Trim();
            typedPassword ??= "";
            var saved = For(host);
            if (typedUser.Length == 0 && typedPassword.Length == 0)
                return saved != null ? (saved, null)
                    : (null, Load() != null
                        ? "The saved user ID and password are for a different address. Enter them again for this one."
                        : "Enter the radio's Network User ID and password.");
            var user = typedUser.Length > 0 ? typedUser : saved?.User;
            var password = typedPassword.Length > 0 ? typedPassword : user == saved?.User ? saved?.Password : null;
            return Problem(user, password) is { } problem ? (null, problem) : (new Login(host.Trim(), user!, password!), null);
        }

        /// <summary>The saved login, or null if there is none or it can't be read here (copied from another PC or account).</summary>
        private Login? Load()
        {
            lock (_lock)
            {
                if (_loaded) return _login;
                _loaded = true;
                try
                {
                    if (File.Exists(_path) && JsonSerializer.Deserialize<FileShape>(File.ReadAllText(_path))?.Login is { Length: > 0 } saved
                        && JsonSerializer.Deserialize<string[]>(_protector.Value.Unprotect(saved)) is { Length: 3 } all)
                        _login = new Login(all[0], all[1], all[2]);
                }
                catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException or CryptographicException) { }
                return _login;
            }
        }

        public void Save(Login login)
        {
            lock (_lock)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
                var tmp = _path + ".tmp";
                File.WriteAllText(tmp, JsonSerializer.Serialize(new FileShape
                {
                    Login = _protector.Value.Protect(JsonSerializer.Serialize(new[] { login.Host, login.User, login.Password }))
                }));
                if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(tmp, UnixFileMode.UserRead | UnixFileMode.UserWrite);
                File.Move(tmp, _path, overwrite: true);
                _login = login;
                _loaded = true;
                Version++;
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                if (File.Exists(_path)) File.Delete(_path);
                _login = null;
                _loaded = true;
                Version++;
            }
        }

        /// <summary>What is wrong with a user ID or password as typed, or null. Never repeats what was typed.</summary>
        public static string? Problem(string? user, string? password)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password))
                return "Enter both the radio's Network User ID and its password.";
            if (user.Length > MaxLength || password.Length > MaxLength)
                return $"The radio's user ID and password can be no longer than {MaxLength} characters.";
            if (user.Concat(password).Any(c => c is <= ' ' or > '~' or '\\'))
                return "The radio's user ID and password can't have spaces, backslashes or accented letters in them.";
            return null;
        }

        private sealed class FileShape
        {
            public string? Login { get; set; }
        }
    }
}
