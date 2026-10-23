using System.Data;
using Dapper;
using Shop.Query.Catalog.Authors.Show.DTOs;

namespace Test.Query.Catalog.Authors.Show
{
    public class AuthorDetailsMappingTests
    {
        [Theory]
        [InlineData(null, 0)]
        [InlineData("Biography", 3)]
        public void Parse_WhenDapperReadsRow_MapsEveryField(string? biography, int count)
        {
            //Arrange
            using var table = new DataTable();
            table.Columns.Add("Id", typeof(long));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Slug", typeof(string));
            table.Columns.Add("Biography", typeof(string));
            table.Columns.Add("BookCount", typeof(int));
            table.Rows.Add(42L, "Author", "author-slug", (object?)biography ?? DBNull.Value, count);
            using var reader = table.CreateDataReader();
            var parse = reader.GetRowParser<AuthorDetailsDto>();
            Assert.True(reader.Read());

            //Acct
            var result = parse(reader);

            //Assert
            Assert.Equal(42L, result.Id);
            Assert.Equal("Author", result.Name);
            Assert.Equal("author-slug", result.Slug);
            Assert.Equal(biography, result.Biography);
            Assert.Equal(count, result.BookCount);
        }
    }
}
