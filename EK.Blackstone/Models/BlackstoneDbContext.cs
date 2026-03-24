using EK.Blackstone.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EK.Blackstone.Models
{
    public class BlackstoneDbContext : DbContext
    {
        public BlackstoneDbContext() { }
        public BlackstoneDbContext(DbContextOptions<BlackstoneDbContext> options) : base(options) { }

        public DbSet<AboutPage> AboutPages { get; set; }
        public DbSet<BookMessage> BookMessages { get; set; }
        public DbSet<BookPage> BookPages { get; set; }
        //public DbSet<BookProcessItem> BookProcessItems { get; set; }
        public DbSet<ContactMessages> ContactMessages { get; set; }
        public DbSet<ContactPage> ContactPages { get; set; }
        public DbSet<HomePage> HomePages { get; set; }
        public DbSet<RoomPage> RoomPages { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
