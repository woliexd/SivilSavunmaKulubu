using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Etkinlik
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string EtkinlikAd { get; set; }
    [Required]
    [DataType(DataType.DateTime)]
    public DateTime TarihSaat { get; set; }
    [Required]
    public string Yer { get; set; }
    [Required]
    [DataType(DataType.MultilineText)]
    public string Detay { get; set; }
    [Required]
    [DataType(DataType.ImageUrl)]
    public string Gorsel { get; set; }
}