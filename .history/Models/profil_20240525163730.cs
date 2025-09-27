using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
public class AppUser : IdentityUser
{
    [PersonalData]
    [Display(Name = "Ad")]
    [Required(ErrorMessage = "Ad boş bırakılamaz")]
    [MinLength(2,ErrorMessage ="En az 2 karakter giriniz")]
    [MaxLength(20,ErrorMessage ="En fazla 20 karakter giriniz")]
    public string? Ad { get; set; }

    [Display(Name = "Soyad")]
    [PersonalData]
    [Required(ErrorMessage = "Soyad boş bırakılamaz")]
    public string? Soyad { get; set; }

    [Required(ErrorMessage = "Okul numarası boş bırakılamaz")]
    [StringLength(5)]
    [Display(Name = "Okul numarası")]
    public string OkulNumarasi { get; set; }
}