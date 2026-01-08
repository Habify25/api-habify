using Microsoft.EntityFrameworkCore;

namespace Habify.Api.Data
{
    public class HabifyDbContext : DbContext
    {
        //Constructor
        public HabifyDbContext(DbContextOptions<HabifyDbContext> options) : base(options)
        {
        }

        //Creating tables with DbSet

        //Foreign Key --> defining relationships

    }
}