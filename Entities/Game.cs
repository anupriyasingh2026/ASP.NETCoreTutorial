using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace CoreTutorial.Entities;

public class Game
{
    [Required]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public required string Name { get; set; } = "";

    [Required]
    [StringLength(20)]
    public required string Genre { get; set; } = "";
   
    [Range(1,100)]
    [Column(TypeName = "decimal(18, 2)")] 
    public decimal Price { get; set; }
    public DateTime ReleaseDate { get; set; }
    
    [Url]
    [StringLength(100)]
    public required string ImageUri { get; set; }
}
