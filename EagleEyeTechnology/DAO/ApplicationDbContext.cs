using EagleEyeTechnology.Models;
using Microsoft.EntityFrameworkCore;

namespace EagleEyeTechnology.DAO
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }

        public DbSet<Users> Users { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }



    }
}
