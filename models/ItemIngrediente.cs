namespace RestauranteApp.Models
{
    // Tabela de junção para o relacionamento N-N entre ItemCardapio e Ingrediente
    public class ItemIngrediente
    {
        public int ItemCardapioId { get; set; }
        public virtual ItemCardapio ItemCardapio { get; set; }

        public int IngredienteId { get; set; }
        public virtual Ingrediente Ingrediente { get; set; }
    }
}