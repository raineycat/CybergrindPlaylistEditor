using System.ComponentModel;
using CGPG.PlaylistStructure;

namespace CGPG;

public class MainWindowViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public Playlist? CurrentPlaylist { get; set; }
    public SongIdentifier? SelectedSong { get; set; }
}