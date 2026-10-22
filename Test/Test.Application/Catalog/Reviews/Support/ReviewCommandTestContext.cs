using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Catalog.Reviews.Create;
using Shop.Application.Catalog.Reviews.Edit;
using Shop.Application.Catalog.Reviews.ChangeStatus;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Reviews.Enums;
using Shop.Domain.Catalog.Reviews.Repository;

namespace Test.Application.Catalog.Reviews.Support
{
    internal sealed class ReviewCommandTestContext
    {
        public ICommentRepository Comments { get; } = Substitute.For<ICommentRepository>();
        public CreateCommentCommandHandler CreateHandler() => new(Comments);
        public EditCommentCommandHandler EditHandler() => new(Comments);
        public ChangeCommentStatusCommandHandler ChangeStatusHandler() => new(Comments);
        public CreateCommentCommand Create() => new ReviewCommandInput().Create();
        public EditCommentCommand Edit() => new ReviewCommandInput().Edit();
        public ChangeCommentStatusCommand ChangeStatus() => new ReviewCommandInput().ChangeStatus();

        public Comment ExistingComment(CommentStatus status = CommentStatus.Accepted)
        {
            var comment = new Comment(10, 42, "Original review");
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Entity identity is missing.");
            property.SetValue(comment, 84L);
            comment.ChangeStatus(status);
            Comments.GetTracking(84, Arg.Any<CancellationToken>()).Returns(comment);
            return comment;
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Comments);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}