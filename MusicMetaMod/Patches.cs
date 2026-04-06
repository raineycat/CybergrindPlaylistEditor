using HarmonyLib;

namespace MusicMetaMod;

[HarmonyPatch]
public static class Patches
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(CustomMusicPlaylistEditor), nameof(CustomMusicPlaylistEditor.GetSongMetadataFromFilepath))]
    public static bool FixSongMetadata(Playlist.SongIdentifier id, ref Playlist.SongMetadata __result, ref CustomMusicPlaylistEditor __instance)
    {
        if (id.type != Playlist.SongIdentifier.IdentifierType.File)
            return true;

        var filePath = id.path;
        if (MetadataExtractor.HasEmbeddedMetadata(filePath))
        {
            __result = MetadataExtractor.GetEmbeddedMetadata(filePath);
            if (__result.icon == null)
                __result.icon = __instance.defaultIcon;
            return false;
        }
        
        return true;
    }
}