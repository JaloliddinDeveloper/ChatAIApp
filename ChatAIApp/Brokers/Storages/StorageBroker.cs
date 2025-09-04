using ChatAIApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ChatAIApp.Brokers.Storages
{
    public class StorageBroker:DbContext
    {
        private readonly IConfiguration configuration;

        public StorageBroker(IConfiguration configuration)=>
            this.configuration = configuration;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connection = this.configuration
                .GetConnectionString("DefaultConnection");

            optionsBuilder.UseSqlServer(connection);
        }

        public DbSet<ChatMessage> ChatMessages { get; set; }
    }
}
