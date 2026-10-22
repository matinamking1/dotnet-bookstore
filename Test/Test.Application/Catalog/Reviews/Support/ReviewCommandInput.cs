using Shop.Application.Catalog.Reviews.Create;
using Shop.Application.Catalog.Reviews.Edit;
using Shop.Application.Catalog.Reviews.ChangeStatus;
using Shop.Domain.Catalog.Reviews.Enums;

namespace Test.Application.Catalog.Reviews.Support
{
    internal sealed class ReviewCommandInput
    {
        public long Id { get; set; } = 84;
        public long UserId { get; set; } = 10;
        public long BookId { get; set; } = 42;
        public string? Text { get; set; } = "Updated review";
        public CommentStatus Status { get; set; } = CommentStatus.Accepted;

        // Null-forgiving deliberately constructs invalid input for rejection tests.
        public CreateCommentCommand Create() => new(UserId, BookId, Text!);
        public EditCommentCommand Edit() => new(Id, UserId, BookId, Text!);
        public ChangeCommentStatusCommand ChangeStatus() => new(Id, Status);

        public static IEnumerable<ReviewCommandInput> ValidTextInputs()
        {
            yield return new();
            yield return new() { Text = "12345" };
            yield return new() { Text = " 12345 " };
            yield return new() { Text = "نظر درباره کتاب" };
            yield return new() { Text = new string('t', 4000) };
            yield return new() { Text = "  " + new string('t', 4000) + "  " };
        }

        public static IEnumerable<(ReviewCommandInput Input, string Property)> InvalidTextInputs()
        {
            foreach (var text in new string?[]
                     {
                         null, "", " ", "\t\r\n", "a", "1234", " 1234 ", new string('t', 4001),
                         "  " + new string('t', 4001) + "  "
                     })
                yield return (new() { Text = text }, "Text");
            foreach (var id in new[] { 0L, -1L, long.MinValue })
            {
                yield return (new() { UserId = id }, "UserId");
                yield return (new() { BookId = id }, "BookId");
            }
        }
    }
}