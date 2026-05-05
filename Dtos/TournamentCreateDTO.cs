using System.ComponentModel.DataAnnotations;

public class TournamentCreateDTO
{
    [Required]
    [MinLength(3)]
    public string Title { get; set; }

    public string Description { get; set; }

    public int MaxPlayers { get; set; }

    [FutureDate] // egen validering
    public DateTime Date { get; set; }
}
