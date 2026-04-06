using System.ComponentModel.DataAnnotations;

namespace CGPG.PlaylistStructure;

public enum LoopMode
{
    [Display(Name = "Repeat whole playlist")]
    RepeatPlaylist,
    
    [Display(Name = "Repeat single song")]
    RepeatSingle
}