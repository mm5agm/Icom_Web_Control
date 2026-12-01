using Icom_Web_Control.Models;

namespace Icom_Web_Control.Services
{
    public interface ISettingsService
    {
        Task<ApplicationSettings> GetSettingsAsync();
        Task SaveSettingsAsync(ApplicationSettings settings);

        /// <summary>Absolute path to the user settings file on disk.</summary>
        string GetSettingsFilePath();

        /// <summary>Drop the in-memory cache so the next GetSettingsAsync re-reads from disk.
        /// Used after an import overwrites the file externally.</summary>
        void InvalidateCache();

        /// <summary>
        /// True when this start found no IWC settings file: a new installation.
        /// IWC then opens on the Settings page so the person can choose the
        /// radio's port before anything else.
        /// </summary>
        bool IsFirstRun => false;
    }
}