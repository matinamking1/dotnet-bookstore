using Shop.Domain.Shared.ValueObject;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Enums;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Geography.Cities.Services;
using Shop.Domain.Identity.Roles;
using Shop.Domain.Identity.Roles.Services;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Services;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.DomainServices
{
    public class DomainServiceTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public DomainServiceTests(SqlTestDatabase database) => _database = database;

        [SqlServerTheory]
        [InlineData("seed-book", true, false)]
        [InlineData("seed-root", false, true)]
        [InlineData("missing", false, false)]
        public async Task Slug_checks_use_the_correct_catalog_table(string slug, bool bookExists, bool categoryExists)
        {
            await using var session = await _database.OpenSession();
            Assert.Equal(bookExists, session.Get<IBookDomainService>().SlugIsExist(new Slug(slug)));
            Assert.Equal(categoryExists, session.Get<ICategoryDomainService>().SlugIsExist(new Slug(slug)));
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerTheory]
        [InlineData("valid", true)]
        [InlineData("reversed", false)]
        [InlineData("missing-root", false)]
        [InlineData("missing-child", false)]
        [InlineData("missing-leaf", false)]
        [InlineData("non-root", false)]
        public async Task Category_hierarchy_requires_an_existing_root_and_both_parent_links(string scenario, bool expected)
        {
            await using var session = await _database.OpenSession();
            var root = _database.CategoryId; var child = _database.ChildId; var leaf = _database.LeafId;
            switch (scenario)
            {
                case "reversed": (child, leaf) = (leaf, child); break;
                case "missing-root": root = long.MaxValue; break;
                case "missing-child": child = long.MaxValue; break;
                case "missing-leaf": leaf = long.MaxValue; break;
                case "non-root": root = _database.ChildId; child = _database.LeafId; break;
            }
            Assert.Equal(expected, session.Get<IBookDomainService>().CategoryHierarchyIsValid(root, child, leaf));
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task User_email_and_phone_checks_distinguish_registered_and_missing_values()
        {
            await using var session = await _database.OpenSession();
            var service = session.Get<IUserDomainService>();
            Assert.True(service.IsEmailExist("seed@example.com"));
            Assert.False(service.IsEmailExist("missing@example.com"));
            Assert.False(service.IsPhoneNumberExist("09123456789"));
            var user = new User("Name", "Family", "09123456789", "phone@example.com", "test-hash", Gender.None, service);
            session.Context.Add(user);
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
            Assert.True(service.IsPhoneNumberExist("09123456789"));
            Assert.False(service.IsPhoneNumberExist("09123456788"));
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task City_validation_requires_state_and_supports_excluding_the_city_being_edited()
        {
            await using var session = await _database.OpenSession();
            var service = session.Get<ICityDomainService>();
            Assert.True(service.CityIsValidForState(_database.StateId, "New city"));
            Assert.False(service.CityIsValidForState(long.MaxValue, "New city"));
            Assert.False(service.CityIsValidForState(_database.StateId, "Seed city"));
            Assert.True(service.CityIsValidForState(_database.StateId, "Seed city", _database.CityId));
            Assert.False(service.CityIsValidForState(_database.StateId, "Seed city", long.MaxValue));
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task Role_titles_are_checked_against_persisted_roles()
        {
            await using var session = await _database.OpenSession();
            var service = session.Get<IRoleDomainService>();
            Assert.False(service.TitleIsExist("Catalog admin"));
            session.Context.Add(new Role("Catalog admin", service));
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
            Assert.True(service.TitleIsExist("Catalog admin"));
            Assert.False(service.TitleIsExist("Other role"));
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerFact]
        public async Task Seller_check_requires_a_user_and_rejects_duplicate_user_or_national_code()
        {
            await using var session = await _database.OpenSession();
            var service = session.Get<ISellerDomainService>();
            var user = User.Register("new-seller@example.com", "test-hash", session.Get<IUserDomainService>());
            session.Context.Add(user);
            await session.Context.SaveChangesAsync();
            session.Context.ChangeTracker.Clear();
            Assert.True(service.NationalCodeIsExist("1234567891"));
            Assert.False(service.NationalCodeIsExist("9876543210"));
            Assert.True(service.CheckSellerInfo(Candidate(user.Id, "9876543210")));
            Assert.False(service.CheckSellerInfo(Candidate(long.MaxValue, "9876543210")));
            Assert.False(service.CheckSellerInfo(Candidate(_database.UserId, "9876543210")));
            Assert.False(service.CheckSellerInfo(Candidate(user.Id, "1234567891")));
            Assert.Throws<ArgumentNullException>(() => service.CheckSellerInfo(null!));
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        // Only constructs an unpersisted candidate; the service under test is always the real SQL implementation.
        private static Seller Candidate(long userId, string nationalCode) => new(nationalCode, userId, "Candidate", new CandidateService());
        private sealed class CandidateService : ISellerDomainService
        {
            public bool CheckSellerInfo(Seller seller) => true;
            public bool NationalCodeIsExist(string nationalCode) => false;
        }
    }
}
