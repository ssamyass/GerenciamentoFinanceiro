using GerenciarFinanceiro.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciarFinanceiro.Data
{
    public class AppBDContext : DbContext
    {

        public AppBDContext(DbContextOptions<AppBDContext>options) : base(options)
        {          
  
        }   
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Transacao> Transacao { get; set; }
        public DbSet<Financeiro> Financas { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria
                {
                    CategoriaId = "educacao",
                    Nome ="Educação"
                },
                  new Categoria
                  {
                      CategoriaId = "salario",
                      Nome = "Salário"
                  },  new Categoria
                  {
                      CategoriaId = "viagem",
                      Nome = "Viagem"
                  },  new Categoria
                  {
                      CategoriaId = "mercado",
                      Nome = "Mercado"
                  }

                );

            modelBuilder.Entity<Transacao>().HasData(
                new Transacao
                {
                    TransacaoId = "ganho",
                    NomeTransacao = "Ganho"

                },
                   new Transacao
                   {
                       TransacaoId = "gasto",
                       NomeTransacao = "Gasto"

                   });

            base.OnModelCreating(modelBuilder);
        }
    }
}
