using System.ComponentModel;
using System.Text.Json.Serialization;

namespace CGPG.PlaylistStructure;

public class SongIdentifier : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    
    [JsonPropertyName("path")] 
    public string Path { get; set; } = "";

    [JsonPropertyName("type")] 
    public ReferenceType Type { get; set; } = ReferenceType.FilePath;

    [JsonIgnore]
    public string SongName => Type switch
    {
        ReferenceType.FilePath => System.IO.Path.GetFileNameWithoutExtension(Path),
        ReferenceType.UnityAsset => Path,
        _ => "???"
    };
}