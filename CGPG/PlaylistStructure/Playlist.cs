using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace CGPG.PlaylistStructure;

public class Playlist : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    
    [JsonPropertyName("_ids")]
    public ObservableCollection<SongIdentifier> Songs { get; set; } = [];    
    
    [JsonPropertyName("_loopMode")]
    public LoopMode Loop { get; set; }
    
    [JsonPropertyName("_selected")]
    public int Selected { get; set; }
    
    [JsonPropertyName("_shuffled")]
    public bool Shuffle { get; set; }
}