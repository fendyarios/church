using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using church.Database.Enums;

namespace church.Database.Entities;

[Table(nameof(Room))]
public class Room
{
    private Church? _church;
    
    [Key]
    public int Id { get; set; }
    
    [Required]
    public required int ChurchId { get; set; }
    
    [Required]
    [StringLength(50)]
    public required string Code { get; set; }
    
    [Required]
    [StringLength(150)]
    public required string Description { get; set; }
    
    [Required]
    [StringLength(150)]
    public required string Location { get; set; }
    
    [Required]
    public required RecordStatus Status { get; set; } = RecordStatus.Active;
    
    public Church Church
    {
        get => _church ?? throw new InvalidOperationException("Uninitialized property: " + nameof(Church));
        set => _church = value;
    }
}