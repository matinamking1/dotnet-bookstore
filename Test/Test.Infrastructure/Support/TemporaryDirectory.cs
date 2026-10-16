namespace Test.Infrastructure.Support
{
    internal sealed class TemporaryDirectory : IDisposable
    {
        private const string Prefix = "KetabKhone_Infrastructure_";
        public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Prefix + Guid.NewGuid().ToString("N"));
        private readonly List<string> _junctions = new();

        public TemporaryDirectory() => Directory.CreateDirectory(Path);

        public void CreateJunction(string link, string target)
        {
            ValidateChild(link); ValidateChild(target);
            var start = new System.Diagnostics.ProcessStartInfo("cmd.exe")
            {
                Arguments = $"/d /c mklink /J \"{link}\" \"{target}\"",
                UseShellExecute = false, CreateNoWindow = true, WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden,
                RedirectStandardOutput = true, RedirectStandardError = true
            };
            using var process = System.Diagnostics.Process.Start(start) ?? throw new InvalidOperationException("Cannot create test junction");
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            if (!process.WaitForExit(10000)) { process.Kill(); throw new TimeoutException("Test junction creation timed out"); }
            if (process.ExitCode != 0) throw new IOException(output + error);
            _junctions.Add(link);
        }

        private void ValidateChild(string path)
        {
            if (!System.IO.Path.GetFullPath(path).StartsWith(Path + System.IO.Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Test path outside temporary directory");
        }

        public void Dispose()
        {
            var fullPath = System.IO.Path.GetFullPath(Path);
            var parent = System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(System.IO.Path.GetTempPath()));
            var name = System.IO.Path.GetFileName(fullPath);
            if (!string.Equals(System.IO.Path.GetDirectoryName(fullPath), parent, StringComparison.OrdinalIgnoreCase) ||
                !name.StartsWith(Prefix, StringComparison.Ordinal) || !Guid.TryParseExact(name[Prefix.Length..], "N", out _))
                throw new InvalidOperationException("Refusing cleanup outside the generated test directory");
            // Remove links without traversing their targets before recursive cleanup of this test's directory.
            foreach (var link in _junctions.AsEnumerable().Reverse())
                if (Directory.Exists(link)) Directory.Delete(link, false);
            if (Directory.Exists(fullPath)) Directory.Delete(fullPath, true);
        }
    }

    public sealed class WindowsFactAttribute : FactAttribute
    {
        public WindowsFactAttribute()
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1)) Skip = "Requires the Windows storage/decoder implementation.";
        }
    }

    public sealed class WindowsTheoryAttribute : TheoryAttribute
    {
        public WindowsTheoryAttribute()
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1)) Skip = "Requires the Windows storage/decoder implementation.";
        }
    }
}
