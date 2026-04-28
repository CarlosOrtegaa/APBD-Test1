namespace MovieRentalApi1.DTOs;

public class CreateRentalRequestDto
{
    public DateTime RentalDate { get; set; }

    public List<CreateRentalMovieDto> Movies { get; set; } = new();
}