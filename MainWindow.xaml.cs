
using DBFZVersionManager.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Diagnostics;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace DBFZVersionManager
{
    public partial class MainWindow : Window

    {
        private List<GameVersion> versions = new List<GameVersion>();
        private ObservableCollection<GameVersion> downloadedVersions =
            new ObservableCollection<GameVersion>();

        public MainWindow()
        {
            InitializeComponent();

            // Set default download location
            string projectDirectory = Directory.GetParent(
                AppContext.BaseDirectory
                )!.Parent!.Parent!.Parent!.FullName;

            DownloadLocationText.Text = Path.Combine(
                projectDirectory,
                "Downloads"
                );

            // Create Download folder if it doesn't exist
            Directory.CreateDirectory(DownloadLocationText.Text);

            LoadSettings();
            LoadVersionsFromFile();
            ScanDownloadedVersions();
        }

        // Open Download Folder Button
        private void OpenDownloadedFolder_Click (
            object sender,
            RoutedEventArgs e)
        {
            GameVersion? selectedVersion = DownloadedVersionsList.SelectedItem as GameVersion;

            if (selectedVersion == null)
            {
                MessageBox.Show(
                    "Please select a downloaded version first.",
                    "No Version Selected"
                    );

                return;
            }

            string folderPath = Path.Combine(
                DownloadLocationText.Text,
                selectedVersion.VersionNumber + "-" + selectedVersion.ManifestId
                );

            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show(
                    "The downloaded version folder could not be found.",
                    "Folder Not Found"
                    );

                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = folderPath,
                UseShellExecute = true,
            });
        }    
        
        // Delete Button
        private void DeleteDownloadedVersion_Click(
            object sender,
            RoutedEventArgs e)
        {
            GameVersion? selectedVersion = DownloadedVersionsList.SelectedItem as GameVersion;

            if (selectedVersion == null)
            {
                MessageBox.Show(
                    "Please select a downloaded version first.",
                    "No Version Selected"
                    );

                return;
            }

            string folderPath = Path.GetFullPath(
                Path.Combine(
                    DownloadLocationText.Text,
                    selectedVersion.VersionNumber + "-" +
                    selectedVersion.ManifestId
                    )
                );

            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show(
                    "The downloaded version folder could not be found.",
                    "Folder Not Found"
                    );

                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to delete DBFZ " +
                selectedVersion.VersionNumber +
                "?\n\nThis will permanently delete its downloaded files.",
                "Confirm Deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
                );

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                Directory.Delete(folderPath, true);

                ScanDownloadedVersions();

                StatusText.Text = "DBFZ" + selectedVersion.VersionNumber + " was deleted successfully.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not delete the downloaded version.\n\n" +
                    ex.Message,
                    "Deletion Failed"
                    );
            }
        }

        // Refresh Button
        private void RefreshDownloadedVersions_Click(
                object sender,
                RoutedEventArgs e)
        {
            ScanDownloadedVersions();

            StatusText.Text = "Downloaded versions refreshed.";
        }

        
        // Scan Button
        private void ScanDownloadedVersions()
        {
            string downloadLocation = DownloadLocationText.Text;

            if (!Directory.Exists(downloadLocation))
            {
                return;
            }

            string[] downloadedFolders = Directory.GetDirectories(
                downloadLocation
                );

            downloadedVersions.Clear();

            foreach (string folder in downloadedFolders)
            {
                string folderName = Path.GetFileName(folder);

                GameVersion? matchingVersion = versions?.FirstOrDefault(
                    version => folderName == version.VersionNumber + "-" + version.ManifestId
                    );

                if (matchingVersion != null)
                {
                    downloadedVersions.Add( matchingVersion );
                }
            }

            StatusText.Text = "Found " + downloadedFolders.Length + " downloaded versions.";
            
            DownloadedVersionsList.ItemsSource = downloadedVersions;
        }
            
        // Reads Game Versions Info
        private void LoadVersionsFromFile()
        {
            string filePath = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "versions.json"
            );

            string json = File.ReadAllText(filePath);

            List<GameVersion>? loadedVersions =
                JsonSerializer.Deserialize<List<GameVersion>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

            if (loadedVersions != null)
            {
                versions = loadedVersions;
                VersionSelector.ItemsSource = versions;
            }
        }
        
        // Browse Button
        private void BrowseGameInstallLocation_Click(
            object sender,
            RoutedEventArgs e )
        {
            OpenFolderDialog dialog = new OpenFolderDialog
            {
                Title = "Select DBFZ Install Folder",
                Multiselect = false
            };

            bool? result = dialog.ShowDialog(this);

            if (result == true)
            {
                GameInstallLocationText.Text = dialog.FolderName;
            }
        }

        // Settings
        private AppSettings appSettings = new AppSettings();

        private readonly string settingsDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DBFZVersionManager"
            );

        private string SettingsFilePath => Path.Combine(
            settingsDirectory,
            "Settings.json"
            );

        private void LoadSettings()
        {
            if (!File.Exists(SettingsFilePath))
            {
                return;
            }

            try
            {
                string json = File.ReadAllText(SettingsFilePath);

                AppSettings? loadedSettings =
                    JsonSerializer.Deserialize<AppSettings>(json);

                if (loadedSettings != null)
                {
                    appSettings = loadedSettings;

                    GameInstallLocationText.Text =
                        appSettings.GameInstallLocation;
                }
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show(
                        "Could not load application settings.\n\n" + ex.Message,
                        "Settings Error"
                        );
                }
            }
        }

        private void SaveSettings()
        {
            try
            {
                appSettings.GameInstallLocation = GameInstallLocationText.Text;

                Directory.CreateDirectory(settingsDirectory);

                string json = JsonSerializer.Serialize(
                    appSettings,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }
                    );

                File.WriteAllText(SettingsFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save application settings.\n\n" + ex.Message,
                    "Settings Error"
                    );
            }
                
            
        }


        // Validate Button
        private void ValidateGameInstallLocation_Click(
            object sender,
            RoutedEventArgs e)
        {
            string installPath = GameInstallLocationText.Text;

            if (!Directory.Exists(installPath))
            {
                MessageBox.Show(
                    "The selected installation folder does not exist.",
                    "Invalid Folder",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                    );

                return;
            }

            string gameExecutable = Path.Combine(
                installPath,
                "RED",
                "Binaries",
                "Win64",
                "RED-Win64-Shipping.exe"
                );

            if (!File.Exists(gameExecutable))
            {
                MessageBox.Show(
                    "The Game could not be found in this folder. Make sure you seleted the main game installation directory.",
                    "RED-Win64-Shipping.exe Not Found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                    );

                return;
            }

            SaveSettings();

            MessageBox.Show(
                "DBFZ installation successfully verified!",
                "Validation Successful",
                MessageBoxButton.OK,
                MessageBoxImage.Information
                );
        }

        // Install Button
        private async void InstallButton_Click(object sender, RoutedEventArgs e)
        {
            // Get the selected game version
            GameVersion? selectedVersion =
                VersionSelector.SelectedItem as GameVersion;

            if (selectedVersion == null)
            {
                StatusText.Text = "Please select a game version first.";
                return;
            }

            // Find DepotDownloader
            string depotPath = Path.Combine(
                AppContext.BaseDirectory,
                "DepotDownloader",
                "DepotDownloader.exe"
            );

            if (!File.Exists(depotPath))
            {
                StatusText.Text = "DepotDownloader could not be found.";
                return;
            }

            // Create a separate download directory
            string downloadDirectory = Path.Combine(
                DownloadLocationText.Text,
                selectedVersion.VersionNumber + "-" + selectedVersion.ManifestId
            );

            // Configure DepotDownloader
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = depotPath,
                WorkingDirectory = Path.GetDirectoryName(depotPath)!,
                UseShellExecute = false,
                RedirectStandardOutput = false,
                RedirectStandardError = false,
                RedirectStandardInput = false,
                CreateNoWindow = false
            };

            // Use Steam QR code authentication
            startInfo.ArgumentList.Add("-qr");

            // Game application
            startInfo.ArgumentList.Add("-app");
            startInfo.ArgumentList.Add("678950");

            // Game depot
            startInfo.ArgumentList.Add("-depot");
            startInfo.ArgumentList.Add("678951");

            // Historical manifest
            startInfo.ArgumentList.Add("-manifest");
            startInfo.ArgumentList.Add(selectedVersion.ManifestId);

            // Validate downloaded files
            startInfo.ArgumentList.Add("-validate");

            // Download destination
            startInfo.ArgumentList.Add("-dir");
            startInfo.ArgumentList.Add(downloadDirectory);

            // Update interface
            InstallButton.IsEnabled = false;
            DownloadProgress.IsIndeterminate = true;
            DownloadProgress.Value = 0;
            StatusText.Text = "Starting download...";

            try
            {
                // create the download directory
                Directory.CreateDirectory(downloadDirectory);

                using Process process = new Process
                {
                    StartInfo = startInfo
                };

                // Start DepotDownloader
                process.Start();

                // Wait for DepotDownloader to finish
                await process.WaitForExitAsync();

                DownloadProgress.IsIndeterminate = false;

                if (process.ExitCode == 0)
                {
                    DownloadProgress.Value = 100;
                    StatusText.Text = "Download completed successfully!";
                    
                    ScanDownloadedVersions();

                    MessageBoxResult result = MessageBox.Show(
                        "DBFZ" + selectedVersion.VersionNumber +
                        " has been downloaded successfully.\n\n" +
                        "Would you like to install this version now?\n\n" +
                        "Your current installation will be replaced.",
                        "Install Downloaded Version",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question
                        );

                    if (result != MessageBoxResult.Yes)
                    {
                        StatusText.Text =
                            "Download completed. Installation cancelled. " +
                            "Downloaded files were kept.";

                        return;
                    }

                    string installPath = GameInstallLocationText.Text;

                    if (Process.GetProcessesByName("steam").Length > 0)
                    {
                        MessageBox.Show(
                            "Please close Steam before installing a historical DBFZ version.",
                            "Steam Is Running",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning
                            );

                        StatusText.Text = "Installation cancelled. Close Steam first.";
                        return;
                    }

                        if (!Directory.Exists(installPath))
                    {
                        StatusText.Text = "Invalid game installation directory.";

                        MessageBox.Show(
                            "Please select and validate your DBFZ installation directory.",
                            "Invalid Installion Directory"
                            );

                        return;
                    }

                    try
                    {
                        InstallButton.IsEnabled = false;
                        DownloadProgress.IsIndeterminate = true;
                        StatusText.Text = "Installing DBFZ version...";

                        await InstallDownloadedVersionAsync(
                            downloadDirectory,
                            installPath);

                        DownloadProgress.IsIndeterminate = false;
                        DownloadProgress.Value = 100;

                        StatusText.Text =
                            "DBFZ " + selectedVersion.VersionNumber +
                            " installed successfully!";

                        MessageBox.Show(
                            "DBFZ " + selectedVersion.VersionNumber +
                            " was installed successfully!",
                            "Installation Complete",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information
                            );
                        
                    }

                    catch (Exception ex)
                    {
                        DownloadProgress.IsIndeterminate = false;
                        StatusText.Text = "Installation failed.";

                        MessageBox.Show(
                            "Could not install the selceted DBFZ version.\n\n" +
                            ex.Message,
                            "Installaion Failed",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                            );
                    }
                }
                else
                {
                    StatusText.Text =
                        "Download failed. Exit code: " + process.ExitCode;

                    MessageBox.Show(
                        "DepotDownloader encountered an error.\n\n" +
                        "Exit code: " + process.ExitCode,
                        "Download Failed"
                    );
                }
            }
            catch (Exception ex)
            {
                DownloadProgress.IsIndeterminate = false;
                StatusText.Text = "Download failed.";

                MessageBox.Show(
                    "An error occurred:\n\n" + ex.Message,
                    "Error"
                );
            }
            finally
            {
                InstallButton.IsEnabled = true;
            }
        }

        // Install Method
        private async Task InstallDownloadedVersionAsync(
            string downloadDirectory,
            string installPath)
        {
            string stagingPath = installPath + ".staging";
            string oldInstallPath = installPath + ".old";

            string downloadedExecutable = Path.Combine(
                downloadDirectory,
                "RED",
                "Binaries",
                "Win64",
                "RED-Win64-Shipping.exe"
                );

            if (!File.Exists(downloadedExecutable))
            {
                throw new Exception(
                    "The downloaded version does not contain the DBFZ executable."
                    );
            }

            if (!Directory.Exists(installPath))
            {
                throw new Exception(
                    "The current DBFZ installation directory could not be found."
                    );
            }

            if (Directory.Exists(stagingPath) ||
                Directory.Exists(oldInstallPath))
            {
                throw new Exception(
                "A previous installation operation left temporary folders behind. " +
                "Please inspect it before continuing:\n\n" +
                    stagingPath + "\n" + oldInstallPath
                );
            }
                await Task.Run(() =>
            {
                CopyDirectory(downloadDirectory, stagingPath);

                string stagedExecutable = Path.Combine(
                    stagingPath,
                    "RED",
                    "Binaries",
                    "Win64",
                    "RED-Win64-Shipping.exe"
                    );

                if (!File.Exists(stagedExecutable))
                {
                    Directory.Delete(stagingPath, true );

                    throw new Exception(
                        "The staged game files are incomplete."
                        );
                }

                try
                {
                    Directory.Move(installPath, oldInstallPath);
                    Directory.Move(stagingPath, installPath);
                }
                catch
                {
                    if (!Directory.Exists(installPath) &&
                         Directory.Exists(oldInstallPath))
                    {
                        Directory.Move(oldInstallPath, installPath);
                    }

                    throw;
                }

                try
                {
                    Directory.Delete(oldInstallPath, true);
                }
                catch
                {
                    // the new install is already in place
                }
            });
        }

        private void CopyDirectory(string source, string destination)
        {
            Directory.CreateDirectory(destination);

            foreach (string file in Directory.GetFiles(source))
            {
                string fileName = Path.GetFileName(file);
                string destinationFile = Path.Combine(destination, fileName);

                File.Copy(file, destinationFile, true);
            }

            foreach (string directory in Directory.GetDirectories(source))
            {
                string directoryName = Path.GetFileName(directory);

                if (directoryName == ".DepotDownloader")
                    continue;
           

                string destinationDirectory = Path.Combine(
                    destination,
                    directoryName
                    );

                CopyDirectory(directory, destinationDirectory);
            }
        }

        private void VersionSelector_SelectionChanged(
            object sender,
            System.Windows.Controls.SelectionChangedEventArgs e)
        {
            GameVersion? selectedVersion =
                VersionSelector.SelectedItem as GameVersion;

            if (selectedVersion == null)
            {
                ReleaseDateText.Text = "Select a version";
                ManifestIdText.Text = "Select a version";
                return;
            }

            ReleaseDateText.Text = selectedVersion.ReleaseDate;
            ManifestIdText.Text = selectedVersion.ManifestId;
        }

        // Find Download Folder Button
        private void BrowseDownloadLocation_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFolderDialog dialog = new OpenFolderDialog
            {
                Title = "Select Download Location",
                InitialDirectory = DownloadLocationText.Text,
                Multiselect = false
            };

            bool? result = dialog.ShowDialog(this);

            if (result == true)
            {
                DownloadLocationText.Text = dialog.FolderName;
            }
        }
    }
}