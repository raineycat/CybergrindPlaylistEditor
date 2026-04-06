using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CGPG.PlaylistStructure;
using Microsoft.Win32;

namespace CGPG;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private static readonly Guid _dialogId = new("D06963F9-56DE-49C6-9C90-ACB17D9AD4B7");
    
    private MainWindowViewModel _viewModel;
    
    public MainWindow()
    {
        _viewModel = new MainWindowViewModel();
        DataContext = _viewModel;
        InitializeComponent();
    }

    private void OnOpenExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            ClientGuid = _dialogId,
            Title = "Open a playlist...",
            Filter = "Playlist files|*.json",
            CheckPathExists = true,
            FileName = "slot1.json"
        };

        if (dlg.ShowDialog() ?? false)
        {
            var text = File.ReadAllText(dlg.FileName);
            _viewModel.CurrentPlaylist = JsonSerializer.Deserialize<Playlist>(text);
        }
    }
    
    private void OnNewExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        _viewModel.CurrentPlaylist = new Playlist();
    }
    
    private void OnSaveCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = _viewModel.CurrentPlaylist != null;
    }
    
    private void OnSaveExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        var dlg = new SaveFileDialog
        {
            ClientGuid = _dialogId,
            Title = "Save your playlist...",
            Filter = "Playlist files|*.json",
            FileName = "slot1.json"
        };
        
        if (dlg.ShowDialog() ?? false)
        {
            var text = JsonSerializer.Serialize(_viewModel.CurrentPlaylist);
            File.WriteAllText(dlg.FileName, text);
        }
    }

    private void OnSongSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_viewModel.CurrentPlaylist == null)
            return;
        
        if (e.AddedItems.Count > 0)
        {
            _viewModel.SelectedSong = e.AddedItems[0] as SongIdentifier;
            _viewModel.CurrentPlaylist.Selected = _viewModel.CurrentPlaylist.Songs.IndexOf(_viewModel.SelectedSong!);
        }
        else
        {
            _viewModel.SelectedSong = null;
        }
    }

    private void OnChooseFileClicked(object sender, RoutedEventArgs e)
    {
        if (_viewModel.SelectedSong == null)
            return;
        
        var dlg = new OpenFileDialog
        {
            Title = "Open an audio file...",
            Filter = "Audio files|*.wav;*.mp3",
            CheckPathExists = true,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic)
        };

        if (dlg.ShowDialog() ?? false)
        {
            _viewModel.SelectedSong.Path = dlg.FileName;
            _viewModel.SelectedSong.Type = ReferenceType.FilePath;
        }
    }

    private void OnChooseAssetClicked(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(this, "Not implemented!");
    }
    
    private void OnAddSongFilesClicked(object sender, RoutedEventArgs e)
    {
        if (_viewModel.CurrentPlaylist == null)
            return;
        
        var dlg = new OpenFileDialog
        {
            Title = "Open an audio file...",
            Filter = "Audio files|*.wav;*.mp3",
            CheckPathExists = true,
            Multiselect = true,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic)
        };

        if (!(dlg.ShowDialog() ?? false))
            return;

        foreach (var path in dlg.FileNames)
        {
            _viewModel.CurrentPlaylist.Songs.Add(new SongIdentifier
            {
                Path = path,
                Type = ReferenceType.FilePath
            });   
        }
    }

    private void OnRemoveSongClicked(object sender, RoutedEventArgs e)
    {
        _viewModel.CurrentPlaylist?.Songs.Remove(_viewModel.SelectedSong!);
    }
    
    private void OnClearPlaylistClicked(object sender, RoutedEventArgs e)
    {
        _viewModel.CurrentPlaylist?.Songs.Clear();
    }
}