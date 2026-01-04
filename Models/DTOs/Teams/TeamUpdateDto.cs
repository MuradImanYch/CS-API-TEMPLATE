using System.ComponentModel.DataAnnotations;

namespace CS_PROJ_TEST_NEW.Models.DTOs.Teams
{
    public class TeamUpdateDto
    {
        [Required]
        [MaxLength(50)]
        public string NAME { get; set; } = string.Empty;

        [Required]
        public int COUNTRY_ID { get; set; }

        [Required]
        public int LEAGUE_ID { get; set; }

        [Required]
        public int ASSOCIATION_ID { get; set; }
    }
}
