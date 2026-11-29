using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sports_Hub.Models
{
    public class Team
    {
        [Key]
        public int TeamId { get; set; }

        [Required]
        [Display(Name = "Team Name")]
        public string TeamName { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Stadium { get; set; } = string.Empty;

        public double Wins { get; set; }

        public double Losses { get; set; }

        public double winPercentage
        {
            get
            {
                if (Wins + Losses == 0)
                {
                    return 0;
                }
                else { return Wins / (Wins + Losses) * 100; }

            }
        }

        [ForeignKey("League")]
        [Display(Name = "League")]
        public int LeagueId { get; set; }

        public League? League { get; set; }
    }
}

