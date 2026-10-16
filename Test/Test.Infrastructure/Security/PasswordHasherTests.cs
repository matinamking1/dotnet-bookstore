using Shop.Infrastructure.Security;
using System.Security.Cryptography;
using System.Text;
namespace Test.Infrastructure.Security
{
    public class PasswordHasherTests
    {
        [Fact]
        public void Password_hashes_are_salted_and_verify_without_changing_legacy_hashes()
        {
            var hasher = new Pbkdf2PasswordHasher();
            var first = hasher.Hash("A-test-password");
            var second = hasher.Hash("A-test-password");
            Assert.NotEqual(first, second);
            Assert.True(hasher.Verify(first, "A-test-password"));
            Assert.False(hasher.Verify(first, "wrong"));
            Assert.True(hasher.Verify(Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes("legacy"))), "legacy"));
            Assert.False(hasher.Verify("PBKDF2-SHA256$999999999$bad$bad", "password"));
            Assert.False(hasher.Verify("PBKDF2-SHA256$600000$bad$bad", "password"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("PBKDF2-SHA256$-1$bad$bad")]
        [InlineData("PBKDF2-SHA256$600000$bad$bad$extra")]
        public void Invalid_stored_formats_do_not_verify(string storedHash) =>
            Assert.False(new Pbkdf2PasswordHasher().Verify(storedHash, "password"));

        [Fact]
        public void Excessive_stored_payload_is_rejected_before_parsing() =>
            Assert.False(new Pbkdf2PasswordHasher().Verify("PBKDF2-SHA256$600000$" + new string('$', 10000), "password"));
    }
}
