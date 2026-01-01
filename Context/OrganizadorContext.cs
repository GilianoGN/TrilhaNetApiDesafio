using Microsoft.EntityFrameworkCore;
using TrilhaNetApiDesafio.Models;

namespace TrilhaNetApiDesafio.Context
{
    public class OrganizadorContext : DbContext
    {
        public OrganizadorContext(DbContextOptions<OrganizadorContext> options) : base(options)
        {
        }

        public DbSet<Tarefa> Tarefas { get; set; }
    }
}