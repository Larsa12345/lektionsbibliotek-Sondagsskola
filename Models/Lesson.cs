using System.ComponentModel.DataAnnotations;

namespace Sondagsskola.Models;

public class Lesson
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Titel är obligatoriskt")] 
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Beskrivning är obligatoriskt")] 
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;


    [RegularExpression("^(3-5|6-9|10-12|13-17)$",
    ErrorMessage = "Välj en giltig åldersgrupp.")]
    [Required(ErrorMessage = "Åldersgrupp är obligatoriskt")]
    public string AgeGroup { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lärares namn är obligatoriskt")]
    [StringLength(100)]
    public string TeacherName { get; set; } = string.Empty;
    [StringLength(450)]
    public string? TeacherId { get; set; }

    public DateTime DateAdded { get; set; } = DateTime.Now;

    [Required]
    [StringLength(225)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [StringLength(225)]
    public string StoredFileName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public byte[] FileContent { get; set; } = Array.Empty<byte>();
}