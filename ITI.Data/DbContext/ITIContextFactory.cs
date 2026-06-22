using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ITI.Data.DbContext;

public class ITIContextFactory : IDesignTimeDbContextFactory<ITIContext>
{
    public ITIContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException("Set ConnectionStrings__DefaultConnection before using dotnet ef.");
        return new ITIContext(new DbContextOptionsBuilder<ITIContext>().UseSqlServer(connection).Options);
    }
}
