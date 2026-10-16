using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Shop.Infrastructure.Persistent.Ef;

// Script generation and model comparison do not open a database connection.
using var context = new ShopContext(new DbContextOptionsBuilder<ShopContext>()
    .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ScriptOnly;Integrated Security=true;TrustServerCertificate=true").Options);

if (args.Length == 1 && args[0] == "--check")
{
    var pending = context.Database.HasPendingModelChanges();
    Console.WriteLine(pending ? "Model differs from the migration snapshot." : "Model matches the migration snapshot.");
    return pending ? 1 : 0;
}
if (args.Length != 2 || args[0] != "--output")
{
    Console.Error.WriteLine("Usage: --check | --output <sql-file>");
    return 2;
}
var output = Path.GetFullPath(args[1]);
Directory.CreateDirectory(Path.GetDirectoryName(output) ?? Directory.GetCurrentDirectory());
var script = context.GetService<IMigrator>().GenerateScript(options: MigrationsSqlGenerationOptions.Idempotent);
File.WriteAllText(output, script);
Console.WriteLine(output);
return 0;
