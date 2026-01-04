using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CS_PROJ_TEST_NEW.Models.Entities;

[Table("TBL_USERS")]
public class User
{
    [Key]
    [Column("ID")]
    public int ID { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("USERNAME")]
    public string USERNAME { get; set; } = string.Empty;

    [Required]
    [Column("PASSWORD")]
    public string PASSWORD { get; set; } = string.Empty;

    [Column("CREATED_AT")]
    public DateTime CREATED_AT { get; set; } = DateTime.UtcNow;
}
