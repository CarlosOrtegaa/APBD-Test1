using Microsoft.Data.SqlClient;
using MovieRentalApi1.DTOs;

namespace MovieRentalApi1.Repositories;

public class CustomerRepository
{
    private readonly string _connectionString;

    public CustomerRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task<CustomerRentalsDto?> GetCustomerRentals(int customerId)
    {
        await using var connection = new SqlConnection(_connectionString);

        const string sql = @"
SELECT
    c.first_name,
    c.last_name,
    r.rental_id,
    r.rental_date,
    r.return_date,
    s.name AS status_name,
    m.title,
    ri.price_at_rental
FROM Customer c
JOIN Rental r ON c.customer_id = r.customer_id
JOIN Status s ON r.status_id = s.status_id
JOIN Rental_Item ri ON r.rental_id = ri.rental_id
JOIN Movie m ON ri.movie_id = m.movie_id
WHERE c.customer_id = @Id
ORDER BY r.rental_id;
";

        await using var command = new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@Id", customerId);

        await connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();

        CustomerRentalsDto? customer = null;

        var rentalsDictionary = new Dictionary<int, RentalDto>();

        while (await reader.ReadAsync())
        {
            if (customer == null)
            {
                customer = new CustomerRentalsDto
                {
                    FirstName = reader.GetString(0),
                    LastName = reader.GetString(1)
                };
            }

            var rentalId = reader.GetInt32(2);

            if (!rentalsDictionary.ContainsKey(rentalId))
            {
                rentalsDictionary[rentalId] = new RentalDto
                {
                    Id = rentalId,
                    RentalDate = reader.GetDateTime(3),
                    ReturnDate = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                    Status = reader.GetString(5)
                };

                customer.Rentals.Add(rentalsDictionary[rentalId]);
            }

            rentalsDictionary[rentalId].Movies.Add(new MovieDto
            {
                Title = reader.GetString(6),
                PriceAtRental = reader.GetDecimal(7)
            });
        }

        return customer;
    }

    public async Task AddRental(int customerId, CreateRentalRequestDto request)
    {
        await using var connection = new SqlConnection(_connectionString);

        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            const string insertRentalSql = @"
INSERT INTO Rental (customer_id, rental_date, return_date, status_id)
OUTPUT INSERTED.rental_id
VALUES (@CustomerId, @RentalDate, NULL, 1);
";

            await using var rentalCommand =
                new SqlCommand(insertRentalSql, connection, (SqlTransaction)transaction);

            rentalCommand.Parameters.AddWithValue("@CustomerId", customerId);
            rentalCommand.Parameters.AddWithValue("@RentalDate", request.RentalDate);

            var rentalId = (int)await rentalCommand.ExecuteScalarAsync();

            foreach (var movie in request.Movies)
            {
                const string movieSql = @"
SELECT movie_id
FROM Movie
WHERE title = @Title;
";

                await using var movieCommand =
                    new SqlCommand(movieSql, connection, (SqlTransaction)transaction);

                movieCommand.Parameters.AddWithValue("@Title", movie.Title);

                var movieIdResult = await movieCommand.ExecuteScalarAsync();

                if (movieIdResult == null)
                {
                    throw new Exception($"Movie '{movie.Title}' not found.");
                }

                var movieId = (int)movieIdResult;

                const string insertRentalItemSql = @"
INSERT INTO Rental_Item (rental_id, movie_id, price_at_rental)
VALUES (@RentalId, @MovieId, @PriceAtRental);
";

                await using var rentalItemCommand =
                    new SqlCommand(insertRentalItemSql, connection, (SqlTransaction)transaction);

                rentalItemCommand.Parameters.AddWithValue("@RentalId", rentalId);
                rentalItemCommand.Parameters.AddWithValue("@MovieId", movieId);
                rentalItemCommand.Parameters.AddWithValue("@PriceAtRental", movie.RentalPrice);

                await rentalItemCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}