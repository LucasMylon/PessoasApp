using Microsoft.EntityFrameworkCore;
using PessoasApp.Api.Entities;

namespace PessoasApp.Api.Contexts
{
    public class DataContext : DbContext
    {
        public DbSet<Pessoa> Pessoas { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("DbPessoasApp");
        }
    }
}
