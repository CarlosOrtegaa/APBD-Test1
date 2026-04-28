namespace MovieRentalApi1.DTOs;

public class CreateRentalMovieDto
{
    public string Title { get; set; } = null!;

    public decimal RentalPrice { get; set; }
}