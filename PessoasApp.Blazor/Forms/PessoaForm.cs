using System.ComponentModel.DataAnnotations;

namespace PessoasApp.Blazor.Forms
{
    public class PessoaForm
    {
        [MaxLength(150, ErrorMessage = "O nome deve ter no minimo {1} caracteres.")]
        [MinLength(6, ErrorMessage = "O nome deve ter pelo menos {1} caracteres.")]
        [Required(ErrorMessage = "Por favor, informe o nome da pessoa.")]
        public string? Nome { get; set; }
        [EmailAddress(ErrorMessage = "Informe um endereço de email válido.")]
        [Required(ErrorMessage = "Por favor, informe o email da pessoa.")]
        public string? Email { get; set; }
    }
}
