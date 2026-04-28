namespace MovieRentalApi1.DTOs;

public class RentalDto
{
    public int Id { get; set; }

    public DateTime RentalDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public string Status { get; set; } = null!;

    public List<MovieDto> Movies { get; set; } = new();
}