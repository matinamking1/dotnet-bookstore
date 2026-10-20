using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.Geography.States;
using Test.Domain.Domain.Geography.States.Builder;

namespace Test.Domain.Domain.Geography.States
{
    public class StateTests
    {
        [Theory]
        [InlineData("  تهران  ", "تهران")]
        [InlineData("  New  State  ", "New  State")]
        public void Constructor_ShouldCreateState_WithTrimmedName(string input, string expected)
        {
            //Arrange
            var builder = new StateBuilder().SetName(input);

            //Acct
            var state = builder.Build();

            //Assert
            Assert.Equal(expected, state.Name);
            Assert.Equal(0L, state.Id);
        }

        [Theory]
        [InlineData(false, 1)]
        [InlineData(false, 100)]
        [InlineData(true, 1)]
        [InlineData(true, 100)]
        public void State_ShouldAcceptBoundaryNameLengthsAfterTrimming(bool edit, int length)
        {
            //Arrange
            var name = new string('n', length);
            var state = new StateBuilder().Build();

            //Acct
            if (edit) state.Edit($"  {name}  ");
            else state = new StateBuilder().SetName($"  {name}  ").Build();

            //Assert
            Assert.Equal(name, state.Name);
        }

        public static IEnumerable<object?[]> InvalidNames()
        {
            foreach (var edit in new[] { false, true })
            foreach (var name in new[] { null, "", "   ", "\t\r\n", new string('n', 101) })
                yield return new object?[] { edit, name };
        }

        [Theory]
        [MemberData(nameof(InvalidNames))]
        public void State_ShouldRejectInvalidName_WithoutChangingExistingState(bool edit, string? name)
        {
            //Arrange
            var state = StoredState();
            var createdAt = state.CreatedAt;

            //Acct
            // Null deliberately exercises the runtime domain guard.
            Action act = edit ? () => state.Edit(name!) : () => new StateBuilder().SetName(name!).Build();

            //Assert
            Assert.Throws<InvalidDomainException>(act);
            Assert.Equal("Test State", state.Name);
            Assert.Equal(42L, state.Id);
            Assert.Equal(createdAt, state.CreatedAt);
        }

        [Fact]
        public void Edit_ShouldUpdateTrimmedName_AndPreserveIdentityAndCreationTime()
        {
            //Arrange
            var state = StoredState();
            var createdAt = state.CreatedAt;

            //Acct
            state.Edit("  Updated State  ");

            //Assert
            Assert.Equal("Updated State", state.Name);
            Assert.Equal(42L, state.Id);
            Assert.Equal(createdAt, state.CreatedAt);
        }

        [Fact]
        public void Edit_ShouldAllowUnchangedName()
        {
            //Arrange
            var state = StoredState();
            var createdAt = state.CreatedAt;

            //Acct
            state.Edit("  Test State  ");

            //Assert
            Assert.Equal("Test State", state.Name);
            Assert.Equal(42L, state.Id);
            Assert.Equal(createdAt, state.CreatedAt);
        }

        [Fact]
        public void Edit_ShouldAllowValidUpdateAfterRejectedAttempt_AndPreserveInternalWhitespace()
        {
            //Arrange
            var state = StoredState();
            var createdAt = state.CreatedAt;
            Action invalidEdit = () => state.Edit(new string('n', 101));

            //Acct
            var error = Record.Exception(invalidEdit);

            //Assert
            Assert.IsType<InvalidDomainException>(error);
            Assert.Equal("Test State", state.Name);

            //Acct
            state.Edit("  New  State  ");

            //Assert
            Assert.Equal("New  State", state.Name);
            Assert.Equal(42L, state.Id);
            Assert.Equal(createdAt, state.CreatedAt);
        }

        private static State StoredState()
        {
            var state = new StateBuilder().Build();
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(state, 42L);
            return state;
        }
    }
}