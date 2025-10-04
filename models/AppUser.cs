 
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;  
using System.ComponentModel.DataAnnotations;  

namespace RestauranteApp.Models  
{
    public class AppUser : IdentityUser
    {
        [PersonalData]
        public string NomeCompleto { get; set; }
        [PersonalData]
        public string Telefone { get; set; }

        // >>> PROPRIEDADES FALTANTES QUE CAUSAM O ERRO CS1061 <<<
        public virtual ICollection<Pedido> Pedidos { get; set; }
        public virtual ICollection<Endereco> Enderecos { get; set; }

        // Boa prática: inicializar coleções no construtor
        public AppUser()
        {
            Pedidos = new HashSet<Pedido>();
            Enderecos = new HashSet<Endereco>();
        }
    }
}