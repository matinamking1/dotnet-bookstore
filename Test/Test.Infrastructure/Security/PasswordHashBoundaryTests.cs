using System.Globalization;
using System.Security.Cryptography;
using Shop.Infrastructure.Security;

namespace Test.Infrastructure.Security
{
    public class PasswordHashBoundaryTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void Missing_passwords_cannot_create_hashes(string? password) =>
            Assert.ThrowsAny<ArgumentException>(() => new Pbkdf2PasswordHasher().Hash(password!));

        [Theory]
        [InlineData("PBKDF2-SHA256$abc$bad$bad")]
        [InlineData("PBKDF2-SHA256$99999$bad$bad")]
        [InlineData("PBKDF2-SHA256$2000001$bad$bad")]
        [InlineData("PBKDF2-SHA256$100000$$")]
        [InlineData("PBKDF2-SHA256$100000$AQ==$AQ==")]
        [InlineData("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!")]
        [InlineData("unknown-format")]
        public void Invalid_work_factor_payload_or_legacy_value_never_verifies(string hash) =>
            Assert.False(new Pbkdf2PasswordHasher().Verify(hash, "password"));

        [Fact]
        public void Missing_credentials_and_excessively_long_base64_fields_are_rejected()
        {
            var hasher = new Pbkdf2PasswordHasher();
            Assert.False(hasher.Verify(null!, "password"));
            Assert.False(hasher.Verify("hash", null!));
            Assert.False(hasher.Verify("PBKDF2-SHA256$100000$" + new string('A', 89) + "$AQ==", "password"));
            Assert.False(hasher.Verify("PBKDF2-SHA256$100000$AQ==$" + new string('A', 89), "password"));
            var validSalt = Convert.ToBase64String(new byte[16]);
            Assert.False(hasher.Verify($"PBKDF2-SHA256$100000${validSalt}$AQ==", "password"));
        }

        [Theory]
        [InlineData(100000)]
        [InlineData(2000000)]
        public void Supported_iteration_boundaries_verify_against_an_independent_reference_hash(int iterations)
        {
            var salt = Enumerable.Range(0, 16).Select(x => (byte)x).ToArray();
            var expected = Rfc2898DeriveBytes.Pbkdf2("رمز-کتاب", salt, iterations, HashAlgorithmName.SHA256, 32);
            var stored = $"PBKDF2-SHA256${iterations.ToString(CultureInfo.InvariantCulture)}${Convert.ToBase64String(salt)}${Convert.ToBase64String(expected)}";
            var hasher = new Pbkdf2PasswordHasher();
            Assert.True(hasher.Verify(stored, "رمز-کتاب"));
            Assert.False(hasher.Verify(stored, "رمز-اشتباه"));
        }

        [Fact]
        public void Unicode_password_and_stored_format_do_not_depend_on_current_culture()
        {
            var original = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
                var hasher = new Pbkdf2PasswordHasher();
                var stored = hasher.Hash("I-کتاب-🔒");
                Assert.StartsWith("PBKDF2-SHA256$600000$", stored);
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fa-IR");
                Assert.True(hasher.Verify(stored, "I-کتاب-🔒"));
                Assert.False(hasher.Verify(stored, "i-کتاب-🔒"));
            }
            finally { CultureInfo.CurrentCulture = original; }
        }

        [Fact]
        public void Legacy_md5_api_retains_its_historical_uppercase_ascii_format_only_for_compatibility()
        {
#pragma warning disable CS0618 // Compatibility assertion for the intentionally obsolete API; no persisted credential is created.
            Assert.Equal("5F4DCC3B5AA765D61D8327DEB882CF99", Shop.Infrastructure.Security.Legacy.PasswordHelper.EncodePasswordMd5("password"));
#pragma warning restore CS0618
        }
    }
}
