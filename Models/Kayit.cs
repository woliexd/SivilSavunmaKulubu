using System.ComponentModel.DataAnnotations;

public class Kayit:ProfilTemel
{
   

    [Required(ErrorMessage = "Email Boş bırakılamaz")]
    [EmailAddress]
    public string Email { get; set; }

    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Şifre Boş bırakılamaz")]
    public string Sifre { get; set; }

    [DataType(DataType.Password)]
    [Required(ErrorMessage = "Şifre Tekrarı Boş bırakılamaz")]
    [Compare("Sifre")]
    [Display(Name = "Şifre Takrarı")]
    public string SifreTekrari { get; set; }
}