using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Duyuru
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    [Required]
    public string Baslik { get; set; }
    
[Required]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Kısa Bilgi")]
    public string KisaBilgi { get; set; }

    [Required]
    [DataType(DataType.MultilineText)]
    public string Detay { get; set; }
    [Required]
    public DateTime YayinBaslamaTarihi { get; set; }

    [Required]
    public DateTime EklenmeTarihi { get; set; }
    public Duyuru()
    {
        this.EklenmeTarihi = DateTime.Now;
        this.YayinBaslamaTarihi = DateTime.Now;
    }

}