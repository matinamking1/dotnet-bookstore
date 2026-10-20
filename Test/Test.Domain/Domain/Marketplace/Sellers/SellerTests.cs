using Common.Domain.Exceptions;
using NSubstitute;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Services;
using Test.Domain.Domain.Marketplace.Sellers.Builder;

namespace Test.Domain.Domain.Marketplace.Sellers
{
    public class SellerTests
    {
        private const string NationalCode = "1234567891";
        private const string OtherNationalCode = "9876543210";

        public static IEnumerable<object?[]> InvalidInputs()
        {
            foreach (var code in new[]
                     {
                         null, "", " ", "123456789", "12345678901", "1234567890",
                         "1111111111", "0000000000", "abcdefghij", "۱۲۳۴۵۶۷۸۹۱", " 1234567891"
                     })
                yield return new object?[] { code, "Test Shop" };
            foreach (var name in new[] { null, "", " ", "\t\n", new string('a', 201) })
                yield return new object?[] { NationalCode, name };
        }

        [Fact]
        public void Constructor_ShouldCreatePendingSellerWithValidDefaults()
        {
            //Arrange
            var before = DateTime.UtcNow;

            //Acct
            var seller = new SellerBuilder().Build();

            //Assert
            Assert.Equal(NationalCode, seller.NationalCode);
            Assert.Equal(1L, seller.UserId);
            Assert.Equal("Test Shop", seller.ShopName);
            Assert.Equal(SellerStatus.Now, seller.SellerStatus);
            Assert.Equal(0L, seller.Version);
            Assert.Equal(0L, seller.Id);
            Assert.Equal(default(DateTime), seller.UpdatedAt);
            Assert.InRange(seller.CreatedAt, before, DateTime.UtcNow);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(200)]
        public void Constructor_ShouldAcceptTrimmedShopNameAtLengthBoundaries(int length)
        {
            //Arrange
            var name = new string('a', length);

            //Acct
            var seller = new SellerBuilder().SetShopName($"  {name}  ").Build();

            //Assert
            Assert.Equal(name, seller.ShopName);
        }

        [Fact]
        public void Constructor_ShouldPassInitializedSellerToDomainService()
        {
            //Arrange
            var service = ValidService();

            //Acct
            var seller = new Seller(NationalCode, 42, "  Book Shop  ", service);

            //Assert
            service.Received(1).CheckSellerInfo(Arg.Is<Seller>(x => ReferenceEquals(x, seller) &&
                                                                    x.UserId == 42 && x.ShopName == "Book Shop" &&
                                                                    x.NationalCode == NationalCode &&
                                                                    x.SellerStatus == SellerStatus.Now));
            service.DidNotReceive().NationalCodeIsExist(Arg.Any<string>());
        }

        [Theory]
        [MemberData(nameof(InvalidInputs))]
        public void Constructor_ShouldRejectInvalidInputsBeforeCallingService(string? code, string? name)
        {
            //Arrange
            var service = ValidService();

            //Acct
            Action action = () => new Seller(code!, 1, name!, service);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            service.DidNotReceive().CheckSellerInfo(Arg.Any<Seller>());
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(-1L)]
        [InlineData(long.MinValue)]
        public void Constructor_ShouldRejectInvalidUserIdBeforeCallingService(long userId)
        {
            //Arrange
            var service = ValidService();

            //Acct
            Action action = () => new Seller(NationalCode, userId, "Shop", service);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            service.DidNotReceive().CheckSellerInfo(Arg.Any<Seller>());
        }

        [Fact]
        public void Constructor_ShouldRejectSellerWhenServiceRejectsInformation()
        {
            //Arrange
            var builder = new SellerBuilder().SetServiceCheckSellerInfo(false);

            //Acct
            Action action = () => builder.Build();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
        }

        [Fact]
        public void Constructor_ShouldPropagateDomainServiceFailure()
        {
            //Arrange
            var service = ValidService();
            var failure = new InvalidOperationException("Service unavailable");
            service.CheckSellerInfo(Arg.Any<Seller>()).Returns(_ => throw failure);

            //Acct
            Action action = () => new Seller(NationalCode, 1, "Shop", service);

            //Assert
            Assert.Same(failure, Assert.Throws<InvalidOperationException>(action));
        }

        [Fact]
        public void Edit_ShouldUpdateDetailsAndTimestampAndIncrementVersion()
        {
            //Arrange
            var seller = new SellerBuilder().Build();
            seller.ChangeStatus(SellerStatus.Accepted);
            var version = seller.Version;
            var createdAt = seller.CreatedAt;
            var service = ValidService();
            var before = DateTime.UtcNow;

            //Acct
            seller.Edit(OtherNationalCode, "  Changed Shop  ", service);

            //Assert
            Assert.Equal(OtherNationalCode, seller.NationalCode);
            Assert.Equal("Changed Shop", seller.ShopName);
            Assert.Equal(1L, seller.UserId);
            Assert.Equal(SellerStatus.Accepted, seller.SellerStatus);
            Assert.Equal(createdAt, seller.CreatedAt);
            Assert.InRange(seller.UpdatedAt, before, DateTime.UtcNow);
            Assert.Equal(version + 1, seller.Version);
            service.Received(1).NationalCodeIsExist(OtherNationalCode);
            service.DidNotReceive().CheckSellerInfo(Arg.Any<Seller>());
        }

        [Theory]
        [InlineData(1)]
        [InlineData(200)]
        public void Edit_ShouldAcceptTrimmedShopNameAtLengthBoundaries(int length)
        {
            //Arrange
            var seller = new SellerBuilder().Build();
            var name = new string('a', length);
            var service = ValidService();

            //Acct
            seller.Edit(NationalCode, $"  {name}  ", service);

            //Assert
            Assert.Equal(name, seller.ShopName);
            Assert.Equal(1L, seller.Version);
        }

        [Fact]
        public void Edit_ShouldSkipDuplicateCheckWhenNationalCodeIsUnchanged()
        {
            //Arrange
            var seller = new SellerBuilder().Build();
            var service = ValidService();
            service.NationalCodeIsExist(Arg.Any<string>()).Returns(true);
            service.ClearReceivedCalls();

            //Acct
            seller.Edit(NationalCode, "Changed Shop", service);

            //Assert
            Assert.Equal("Changed Shop", seller.ShopName);
            Assert.Equal(NationalCode, seller.NationalCode);
            Assert.Equal(1L, seller.Version);
            service.DidNotReceive().NationalCodeIsExist(Arg.Any<string>());
        }

        [Theory]
        [MemberData(nameof(InvalidInputs))]
        public void Edit_ShouldPreserveStateAndSkipServiceWhenInputsAreInvalid(string? code, string? name)
        {
            //Arrange
            var seller = AcceptedSeller();
            var snapshot = Snapshot(seller);
            var service = ValidService();

            //Acct
            Action action = () => seller.Edit(code!, name!, service);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(snapshot, Snapshot(seller));
            service.DidNotReceive().NationalCodeIsExist(Arg.Any<string>());
            service.DidNotReceive().CheckSellerInfo(Arg.Any<Seller>());
        }

        [Fact]
        public void Edit_ShouldPreserveStateWhenNationalCodeBelongsToAnotherSeller()
        {
            //Arrange
            var seller = AcceptedSeller();
            var snapshot = Snapshot(seller);
            var service = ValidService();
            service.NationalCodeIsExist(OtherNationalCode).Returns(true);

            //Acct
            Action action = () => seller.Edit(OtherNationalCode, "Changed Shop", service);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(snapshot, Snapshot(seller));
            service.Received(1).NationalCodeIsExist(OtherNationalCode);
        }

        [Fact]
        public void Edit_ShouldPropagateServiceFailureWithoutChangingState()
        {
            //Arrange
            var seller = AcceptedSeller();
            var snapshot = Snapshot(seller);
            var service = ValidService();
            var failure = new InvalidOperationException("Service unavailable");
            service.NationalCodeIsExist(OtherNationalCode).Returns(_ => throw failure);

            //Acct
            Action action = () => seller.Edit(OtherNationalCode, "Changed Shop", service);

            //Assert
            Assert.Same(failure, Assert.Throws<InvalidOperationException>(action));
            Assert.Equal(snapshot, Snapshot(seller));
        }

        public static IEnumerable<object[]> StatusTransitions() =>
            from original in Enum.GetValues<SellerStatus>()
            from target in Enum.GetValues<SellerStatus>()
            select new object[] { original, target };

        [Theory]
        [MemberData(nameof(StatusTransitions))]
        public void ChangeStatus_ShouldAcceptDefinedStatusAndUpdateVersionAndTimestamp(SellerStatus original,
            SellerStatus target)
        {
            //Arrange
            var seller = new SellerBuilder().Build();
            seller.ChangeStatus(original);
            var version = seller.Version;
            var createdAt = seller.CreatedAt;
            var before = DateTime.UtcNow;

            //Acct
            seller.ChangeStatus(target);

            //Assert
            Assert.Equal(target, seller.SellerStatus);
            Assert.Equal(version + 1, seller.Version);
            Assert.InRange(seller.UpdatedAt, before, DateTime.UtcNow);
            Assert.Equal(createdAt, seller.CreatedAt);
            Assert.Equal(NationalCode, seller.NationalCode);
            Assert.Equal("Test Shop", seller.ShopName);
            Assert.Equal(1L, seller.UserId);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(4)]
        [InlineData(int.MinValue)]
        [InlineData(int.MaxValue)]
        public void ChangeStatus_ShouldRejectUndefinedStatusWithoutChangingState(int status)
        {
            //Arrange
            var seller = AcceptedSeller();
            var snapshot = Snapshot(seller);

            //Acct
            Action action = () => seller.ChangeStatus((SellerStatus)status);

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(snapshot, Snapshot(seller));
        }

        [Fact]
        public void EnsureCanSell_ShouldAllowAcceptedSellerWithoutMutatingState()
        {
            //Arrange
            var seller = AcceptedSeller();
            var snapshot = Snapshot(seller);

            //Acct
            seller.EnsureCanSell();

            //Assert
            Assert.Equal(snapshot, Snapshot(seller));
        }

        [Theory]
        [InlineData(SellerStatus.Now)]
        [InlineData(SellerStatus.InActive)]
        [InlineData(SellerStatus.Rejected)]
        public void EnsureCanSell_ShouldRejectUnapprovedSellerWithoutChangingState(SellerStatus status)
        {
            //Arrange
            var seller = new SellerBuilder().Build();
            seller.ChangeStatus(status);
            var snapshot = Snapshot(seller);

            //Acct
            Action action = () => seller.EnsureCanSell();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(snapshot, Snapshot(seller));
        }

        [Fact]
        public void ParticipateInSale_ShouldIncrementVersionWithoutChangingSellerDetails()
        {
            //Arrange
            var seller = AcceptedSeller();
            var version = seller.Version;
            var updatedAt = seller.UpdatedAt;
            var createdAt = seller.CreatedAt;

            //Acct
            seller.ParticipateInSale();

            //Assert
            Assert.Equal(version + 1, seller.Version);
            Assert.Equal(SellerStatus.Accepted, seller.SellerStatus);
            Assert.Equal(updatedAt, seller.UpdatedAt);
            Assert.Equal(createdAt, seller.CreatedAt);
            Assert.Equal(NationalCode, seller.NationalCode);
            Assert.Equal("Test Shop", seller.ShopName);
            Assert.Equal(1L, seller.UserId);
        }

        [Theory]
        [InlineData(SellerStatus.Now)]
        [InlineData(SellerStatus.InActive)]
        [InlineData(SellerStatus.Rejected)]
        public void ParticipateInSale_ShouldRejectUnapprovedSellerWithoutChangingState(SellerStatus status)
        {
            //Arrange
            var seller = new SellerBuilder().Build();
            seller.ChangeStatus(status);
            var snapshot = Snapshot(seller);

            //Acct
            Action action = () => seller.ParticipateInSale();

            //Assert
            Assert.Throws<InvalidDomainException>(action);
            Assert.Equal(snapshot, Snapshot(seller));
        }

        [Fact]
        public void ParticipateInSale_ShouldIncrementVersionForEachSale()
        {
            //Arrange
            var seller = AcceptedSeller();
            var version = seller.Version;

            //Acct
            seller.ParticipateInSale();
            seller.ParticipateInSale();

            //Assert
            Assert.Equal(version + 2, seller.Version);
        }

        private static ISellerDomainService ValidService()
        {
            var service = Substitute.For<ISellerDomainService>();
            service.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
            service.ClearReceivedCalls();
            return service;
        }

        private static Seller AcceptedSeller()
        {
            var seller = new SellerBuilder().Build();
            seller.ChangeStatus(SellerStatus.Accepted);
            return seller;
        }

        private static object[] Snapshot(Seller seller) => new object[]
        {
            seller.Id, seller.CreatedAt, seller.UserId, seller.NationalCode,
            seller.ShopName, seller.SellerStatus, seller.UpdatedAt, seller.Version
        };
    }
}