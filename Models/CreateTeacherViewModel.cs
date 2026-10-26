using System.ComponentModel.DataAnnotations;

namespace Sondagsskola.Models;

public class CreateTeacherViewModel
{
    [Required(ErrorMessage = "E-postadress är obligatorisk.")]
    [EmailAddress(ErrorMessage = "Ange en giltig e-postadress.")]
    [StringLength(256)]
    [Display(Name = "E-postadress")]
    public string Email { get; set; } = string.Empty;


    [Required(ErrorMessage = "Lösenord är obligatoriskt.")]
    [StringLength(
        100,
        MinimumLength = 8,
        ErrorMessage = "Lösenordet måste innehålla minst 8 tecken.")]
    [DataType(DataType.Password)]
    [Display(Name = "Lösenord")]
    public string Password { get; set; } = string.Empty;
}