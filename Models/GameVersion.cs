
namespace DBFZVersionManager.Models
{
    public class GameVersion
    {
        public string VersionNumber { get; set; }

        public string ManifestId { get; set; }

        public string? Description { get; set; }

        public string? ReleaseDate { get; set; }

        public GameVersion(
            string versionNumber,
            string manifestId,
            string? description = null,
            string? releaseDate = null)
        {
            VersionNumber = versionNumber;
            ManifestId = manifestId;
            Description = description;
            ReleaseDate = releaseDate;
        }
        public string DisplayText
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Description))
                {
                    return VersionNumber + " - " + Description;
                }

                return VersionNumber;
            }
        }
    }
}
