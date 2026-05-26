/*This line imports the Entity Framework Core library.
 It gives you tools to work with a database using C# instead of raw SQL
*/
using Microsoft.EntityFrameworkCore;
using MVC_CRUD_Wep_App.Models;

namespace MVC_CRUD_Wep_App.Services
{
    /*
     * What is DbContext?
     * It’s the core class in EF Core
     * It represents your connection to the database
     * Think of it like: This class is my database manager
     */
    public class ApplicationDbContext: DbContext //class ApplicationDbContext inherits from DbContext
    {
        /*
        What’s happening: DbContextOptions contains configuration (like connection string, database type, etc.)
:                           base(options) passes those settings to the parent DbContext
        In simple terms:
        When this class is created, use these settings to connect to the database
        */
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
    }
}
