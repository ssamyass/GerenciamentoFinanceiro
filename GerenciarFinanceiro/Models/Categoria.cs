using System.ComponentModel.DataAnnotations;

namespace GerenciarFinanceiro.Models
{
    public class Categoria
    {
        public string CategoriaId { get; set; }
        [Required(ErrorMessage ="Digite a categoria")]
        public string Nome { get; set; }
    }
}
