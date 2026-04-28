namespace MovieRentalApi1.DTOs;

public class CustomerRentalsDto
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public List<RentalDto> Rentals { get; set; } = new();
}