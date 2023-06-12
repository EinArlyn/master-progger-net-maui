using Microsoft.EntityFrameworkCore;

namespace GPTAppAPI.Data.Context
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options) {}
    }
}
