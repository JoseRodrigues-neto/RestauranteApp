using RestauranteApp.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }
    // Propriedades de navegação
    public virtual ICollection<Pedido> Pedidos { get; set; }
    public virtual ICollection<Endereco> Enderecos { get; set; }
    public virtual ICollection<Reserva> Reservas { get; set; }
}