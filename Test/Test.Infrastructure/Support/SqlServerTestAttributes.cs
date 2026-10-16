namespace Test.Infrastructure.Support
{
    public sealed class SqlServerFactAttribute : FactAttribute
    {
        public SqlServerFactAttribute()
        {
            if (Environment.GetEnvironmentVariable("KETABKHONE_TEST_LOCALDB") != "1")
                Skip = "Opt in with KETABKHONE_TEST_LOCALDB=1; uses a disposable LocalDB database only.";
        }
    }

    public sealed class SqlServerTheoryAttribute : TheoryAttribute
    {
        public SqlServerTheoryAttribute()
        {
            if (Environment.GetEnvironmentVariable("KETABKHONE_TEST_LOCALDB") != "1")
                Skip = "Opt in with KETABKHONE_TEST_LOCALDB=1; uses a disposable LocalDB database only.";
        }
    }
}
