using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CS_PROJ_TEST_NEW.Models.Entities
{
    [Table("TBL_TEAMS")]
    public class Team
    {
        [Key]
        [Column("ID")]
        public int ID { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("NAME")]
        public string NAME { get; set; } = string.Empty;

        [Column("COUNTRY_ID")]
        public int COUNTRY_ID { get; set; }
       
        [Column("LEAGUE_ID")]
        public int LEAGUE_ID { get; set; }

        [Column("ASSOCIATION_ID")]
        public int ASSOCIATION_ID { get; set; }
    }
}
