using System.Data;
using Microsoft.Data.SqlClient;
using Library.Application.DTOs;
using Library.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Library.Infrastructure.Repositories
{
    public class BookAdoNetRepository : IBookAdoNetRepository
    {
        private readonly string _connectionString;

        public BookAdoNetRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<List<BookWithCategoriesDto>> GetAllBooksWithCategoriesAsync()
        {
            var booksDict = new Dictionary<int, BookWithCategoriesDto>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("GetBooksWithCategories", connection)) // ✅ تأكدي من اسم SP
            {
                command.CommandType = CommandType.StoredProcedure;

                await connection.OpenAsync();

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var bookId = reader.GetInt32(reader.GetOrdinal("BookId"));

                        if (!booksDict.ContainsKey(bookId))
                        {
                            booksDict[bookId] = new BookWithCategoriesDto
                            {
                                Id = bookId,
                                Title = reader.GetString(reader.GetOrdinal("Title")),
                                Author = reader.GetString(reader.GetOrdinal("Author")),
                                Year = reader.GetInt32(reader.GetOrdinal("Year")),
                                Categories = new List<CategoryDto>()
                            };
                        }

                        // Add category if it exists
                        if (!reader.IsDBNull(reader.GetOrdinal("CategoryId")))
                        {
                            var categoryDto = new CategoryDto
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                                Name = reader.GetString(reader.GetOrdinal("CategoryName"))
                            };

                            booksDict[bookId].Categories.Add(categoryDto);
                        }
                    }
                }
            }

            return booksDict.Values.ToList();
        }
    }
}
