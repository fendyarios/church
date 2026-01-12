using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using church.Database.Enums;

namespace church.Database.Entities;

[Table(nameof(Church))]
public class Church
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public required string Code { get; set; }
    
    [Required]
    [StringLength(100)]
    public required string Name { get; set; }
    
    [Required]
    [StringLength(250)]
    public required string Address { get; set; }
    
    [Required]
    public required RecordStatus Status { get; set; } = RecordStatus.Active;
    
    public ICollection<Room> Rooms { get; } = new List<Room>();
}