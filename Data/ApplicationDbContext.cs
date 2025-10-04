using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RestauranteApp.Models;

namespace RestauranteApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // --- DbSets para cada uma das suas entidades ---
        public DbSet<ItemCardapio> ItensCardapio { get; set; }
        public DbSet<Ingrediente> Ingredientes { get; set; }
        public DbSet<SugestaoDoChefe> SugestoesDoChefe { get; set; }
        public DbSet<Atendimento> Atendimentos { get; set; } // DbSet para a classe base da herança
        public DbSet<ParceiroApp> ParceirosApp { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<Endereco> Enderecos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }

        // --- DbSets para as tabelas de junção N-N ---
        public DbSet<PedidoItem> PedidoItens { get; set; }
        public DbSet<ItemIngrediente> ItemIngredientes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // É ESSENCIAL chamar o método base ao herdar de IdentityDbContext
            base.OnModelCreating(builder);

            // --- Configuração das Chaves Primárias Compostas para tabelas de junção ---

            // Chave composta para a tabela PedidoItem (Pedido <-> ItemCardapio)
            builder.Entity<PedidoItem>()
                .HasKey(pi => new { pi.PedidoId, pi.ItemCardapioId });

            // Chave composta para a tabela ItemIngrediente (ItemCardapio <-> Ingrediente)
            builder.Entity<ItemIngrediente>()
                .HasKey(ii => new { ii.ItemCardapioId, ii.IngredienteId });


            // --- Configuração Explícita dos Relacionamentos ---

            // Relacionamento N-N: Pedido <-> ItemCardapio
            builder.Entity<PedidoItem>()
                .HasOne(pi => pi.Pedido)
                .WithMany(p => p.PedidoItens)
                .HasForeignKey(pi => pi.PedidoId);

            builder.Entity<PedidoItem>()
                .HasOne(pi => pi.ItemCardapio)
                .WithMany(i => i.PedidoItens)
                .HasForeignKey(pi => pi.ItemCardapioId);

            // Relacionamento N-N: ItemCardapio <-> Ingrediente
            builder.Entity<ItemIngrediente>()
                .HasOne(ii => ii.ItemCardapio)
                .WithMany(i => i.ItemIngredientes)
                .HasForeignKey(ii => ii.ItemCardapioId);

            builder.Entity<ItemIngrediente>()
                .HasOne(ii => ii.Ingrediente)
                .WithMany(i => i.ItemIngredientes)
                .HasForeignKey(ii => ii.IngredienteId);

            // Relacionamento 1-1: Pedido <-> Atendimento
            // A entidade Pedido tem um Atendimento, e o Atendimento tem um Pedido.
            // A chave estrangeira (PedidoId) está na tabela de Atendimento.
            builder.Entity<Pedido>()
                .HasOne(p => p.Atendimento)
                .WithOne(a => a.Pedido)
                .HasForeignKey<Atendimento>(a => a.PedidoId);


            // --- Configuração de Comportamento de Exclusão (Opcional, mas boa prática) ---

            // Exemplo: Impede que um usuário seja excluído se ele tiver pedidos associados.
            // Isso evita a perda de histórico de vendas.
            builder.Entity<AppUser>()
                .HasMany(u => u.Pedidos)
                .WithOne(p => p.AppUser)
                .OnDelete(DeleteBehavior.Restrict); // Muda o padrão de Cascade para Restrict

            // Exemplo: Se um usuário for excluído, seus endereços são excluídos juntos.
            builder.Entity<AppUser>()
                .HasMany(u => u.Enderecos)
                .WithOne(e => e.AppUser)
                .OnDelete(DeleteBehavior.Cascade); // Comportamento padrão, mas aqui fica explícito.
        }
    }
}