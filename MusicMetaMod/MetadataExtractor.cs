using Id3;
using Id3.Frames;
using UnityEngine;

namespace MusicMetaMod;

public class MetadataExtractor
{
    public static bool HasEmbeddedMetadata(string filePath)
    {
        using var file = new Mp3(filePath);
        return file.HasTags;
    }


    public static ExtendedMetadata GetEmbeddedMetadata(string filePath)
    {
        using var file = new Mp3(filePath);
        var metadata = new ExtendedMetadata("", "", "", "", null);
        PictureFrame? coverImage = null;
        
        foreach (var tag in file.GetAllTags())
        {
            if(tag.Album.IsAssigned)
                metadata.AlbumName = tag.Album.Value.Trim('\0');
            if (tag.Title.IsAssigned)
                metadata.TrackName = tag.Title.Value.Trim('\0');
            if (tag.Artists.IsAssigned)
                metadata.ArtistName = string.Join(", ", tag.Artists.Value.Select(s => s.Trim('\0')));
            if (tag.Year.IsAssigned)
                metadata.ReleaseYear = tag.Year.Value.ToString();
            
            foreach (var pic in tag.Pictures)
            {
                if (coverImage != null)
                    break;
                
                // Pick image based on priority list I pulled out my ass
                switch (pic.PictureType)
                {
                    case PictureType.FrontCover:
                        coverImage = pic;
                        break;
                    case PictureType.Media:
                        coverImage = pic;
                        break;
                    case PictureType.BackCover:
                        coverImage = pic;
                        break;
                    default:
                        coverImage = pic;
                        break;
                }
            }
        }
        
        metadata.displayName = $"{metadata.ArtistName} - {metadata.TrackName}";
        
        if (coverImage != null)
        {
            // there's a random nul byte at the start?? for some reason? only sometimes?????
            var imageBytes = coverImage.PictureData[0] == 0 ? coverImage.PictureData[1..] : coverImage.PictureData;
            
            var tex = new Texture2D(2, 2);
            if (!tex.LoadImage(imageBytes))
            {
                throw new Exception("Failed to load cover image!");
            }

            var texRect = new Rect(0, 0, tex.width, tex.height);
            metadata.icon = Sprite.Create(tex, texRect, Vector2.one / 2f);
        }

        return metadata;
    }
}