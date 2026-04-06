using System.ComponentModel.DataAnnotations;

namespace CGPG.PlaylistStructure;

public enum ReferenceType
{
    [Display(Name = "Unity addressable asset ID")]
    UnityAsset,
    
    [Display(Name = "Local file path")]
    FilePath
}