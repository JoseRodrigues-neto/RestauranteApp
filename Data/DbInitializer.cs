using Microsoft.EntityFrameworkCore;
using RestauranteApp.Models;
using System.Linq;

namespace RestauranteApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Garante que o banco de dados está criado. Se não estiver, ele cria.
            context.Database.EnsureCreated();

            // VERIFICAÇÃO: Se já existirem itens no cardápio, ele para a execução aqui.
            // Isso previne que os dados sejam inseridos toda vez que a aplicação inicia.
            if (context.ItensCardapio.Any())
            {
                return;   // O banco de dados já foi populado (seeded).
            }

            // --- CRIAR ITENS DO CARDÁPIO ---
            var itens = new ItemCardapio[]
            {
                new ItemCardapio{Nome="Feijoada Completa", Descricao="Acompanha arroz, couve, farofa e laranja", PrecoBase=45.00m, Periodo=Periodo.Almoço},
                new ItemCardapio{Nome="Bife à Parmegiana", Descricao="Com arroz e fritas", PrecoBase=42.00m, Periodo=Periodo.Almoço},
                new ItemCardapio{Nome="Risoto de Camarão", Descricao="Cremoso risoto com camarões frescos", PrecoBase=55.00m, Periodo=Periodo.Jantar},
                new ItemCardapio{Nome="Pizza Margherita", Descricao="Clássica pizza com molho, muçarela e manjericão", PrecoBase=40.00m, Periodo=Periodo.Jantar}
            };
            context.ItensCardapio.AddRange(itens);
            context.SaveChanges(); // Salva os itens para que possamos usar seus IDs abaixo

            // --- CRIAR MESAS ---
            var mesas = new Mesa[]
            {
                new Mesa{Numero=1, Capacidade=4},
                new Mesa{Numero=2, Capacidade=2},
                new Mesa{Numero=3, Capacidade=6}
            };
            context.Mesas.AddRange(mesas);

            // --- CRIAR SUGESTÕES PARA O DIA DE HOJE ---
            var sugestoes = new SugestaoDoChefe[]
            {
                // Pega o ID do primeiro item de almoço que criamos e define como sugestão
                new SugestaoDoChefe{Dia=DateTime.Today, ItemCardapioId = itens.First(i => i.Periodo == Periodo.Almoço).Id},
                // Pega o ID do primeiro item de jantar que criamos e define como sugestão
                new SugestaoDoChefe{Dia=DateTime.Today, ItemCardapioId = itens.First(i => i.Periodo == Periodo.Jantar).Id}
            };
            context.SugestoesDoChefe.AddRange(sugestoes);

            // Salva todas as outras alterações (mesas e sugestões)
            context.SaveChanges();
        }
    }
}