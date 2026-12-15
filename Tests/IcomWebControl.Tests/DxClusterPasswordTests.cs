using System.Reflection;
using System.Text.Json;
using Icom_Web_Control.Controllers;
using Icom_Web_Control.Models;
using Icom_Web_Control.Services;

namespace IcomWebControl.Tests;

/// <summary>
/// DX cluster password handling: prompt detection, the separate credential
/// store, and keeping the password out of settings, backups and the page HTML.
/// Ported from YWC (826cc520 + #579).
/// </summary>
public class DxClusterPasswordTests
{
    [Theory]
    [InlineData("password:")]
    [InlineData("Password: ")]
    [InlineData("Please enter your password:")]
    [InlineData("Enter password")]
    [InlineData("password?")]
    public void Password_prompts_are_seen(string line)
        => Assert.True(DxClusterService.IsPasswordPrompt(line));

    [Theory]
    [InlineData("login:")]
    [InlineData("Please enter your call:")]
    [InlineData("DX de G4ABC:     14025.0  K1ABC        forgot my password again, sorry   1234Z")]
    [InlineData("")]
    public void Other_lines_are_not(string line)
        => Assert.False(DxClusterService.IsPasswordPrompt(line));

    [Fact]
    public void Settings_page_never_embeds_saved_password_and_offers_replace_and_clear()
    {
        var page = File.ReadAllText(Path.Combine(RepoRoot(), "Pages/Settings.cshtml"));
        Assert.DoesNotContain("Settings.DxClusterPassword", page);
        Assert.Contains("DxClusterPasswordInput", page);
        Assert.Contains("value=\"\"", page);
        Assert.Contains("Model.DxClusterHasPassword", page);
        Assert.Contains("ClearDxClusterPassword", page);

        var model = File.ReadAllText(Path.Combine(RepoRoot(), "Pages/Settings.cshtml.cs"));
        Assert.Contains("_dxClusterCredentials.ClearPassword()", model);
        Assert.Contains("_dxClusterCredentials.SavePassword(DxClusterPasswordInput)", model);
    }

    [Fact]
    public void ApplicationSettings_json_never_contains_dx_cluster_password()
    {
        var json = JsonSerializer.Serialize(new ApplicationSettings());
        Assert.DoesNotContain("DxClusterPassword", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Store_save_reload_and_clear_roundtrip()
    {
        var dir = Path.Combine(Path.GetTempPath(), $"iwc-dxcred-{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        try
        {
            var path = Path.Combine(dir, DxClusterCredentialsStore.FileName);
            var store = new DxClusterCredentialsStore(path);

            Assert.False(store.HasPassword());
            Assert.Equal("", store.LoadPassword());

            store.SavePassword("  secret-pass  ");
            Assert.True(store.HasPassword());
            Assert.Equal("secret-pass", store.LoadPassword());
            Assert.True(File.Exists(path));

            // Fresh instance reads from disk.
            var reloaded = new DxClusterCredentialsStore(path);
            Assert.True(reloaded.HasPassword());
            Assert.Equal("secret-pass", reloaded.LoadPassword());

            reloaded.ClearPassword();
            Assert.False(reloaded.HasPassword());
            Assert.Equal("", reloaded.LoadPassword());
            Assert.False(File.Exists(path));
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    [Fact]
    public void Full_backup_never_includes_the_credential_file()
    {
        var field = typeof(BackupController).GetField("AllowedFiles", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(field);
        var allowed = Assert.IsAssignableFrom<IEnumerable<string>>(field!.GetValue(null));
        Assert.DoesNotContain(allowed, n => n.Equals(DxClusterCredentialsStore.FileName, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Password_is_never_written_to_the_logs()
    {
        var service = File.ReadAllText(Path.Combine(RepoRoot(), "Services/DxClusterService.cs"));
        Assert.DoesNotContain("AppendLogFile($\">> {password", service);
        Assert.DoesNotContain("{Password}", service);
        Assert.Contains("AppendLogFile(\">> (password)\")", service);
    }

    private static string RepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "Icom_Web_Control.csproj"))) return dir.FullName;
        throw new DirectoryNotFoundException($"No Icom_Web_Control.csproj above {AppContext.BaseDirectory}.");
    }
}
