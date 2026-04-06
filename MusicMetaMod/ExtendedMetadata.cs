using UnityEngine;

namespace MusicMetaMod;

public class ExtendedMetadata : Playlist.SongMetadata
{
    public string TrackName { get; set; }
    public string AlbumName { get; set; }
    public string ArtistName { get; set; }
    public string ReleaseYear { get; set; }
    
    public ExtendedMetadata(string trackName, string albumName, string artistName, string releaseYear, Sprite? icon) 
        : base("", icon)
    {
        TrackName = trackName;
        AlbumName = albumName;
        ArtistName = artistName;
        ReleaseYear = releaseYear;
    }
}