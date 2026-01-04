namespace CS_PROJ_TEST_NEW.Models.DTOs.Teams
{
    public class TeamResponseDto
    {
        public int ID { get; set; }
        public string NAME { get; set; } = string.Empty;
        public int COUNTRY_ID { get; set; }
        public int LEAGUE_ID { get; set; }
        public int ASSOCIATION_ID { get; set; }
    }
}
