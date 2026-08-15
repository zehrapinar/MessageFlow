using MessageFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace MessageFlow.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<MessageLog> MessageLogs { get; set; }
        public DbSet<AppSetting> AppSettings { get; set; }
    }
}