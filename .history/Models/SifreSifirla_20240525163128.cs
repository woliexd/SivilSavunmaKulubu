using System.ComponentModel.DataAnnotations;

public class SifreSifirla:SifreTemel
{
    [Required(ErrorMessage ="Email boş bırakılamaz")]
    public string Email { get; set; }
    [Required(ErrorMessage ="Token boş bırakılamaz")]
    public string Token { get; set; }   
}