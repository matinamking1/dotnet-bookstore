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

    }
}
