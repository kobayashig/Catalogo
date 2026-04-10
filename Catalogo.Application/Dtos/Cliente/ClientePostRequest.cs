using System.ComponentModel.DataAnnotations;

namespace Catalogo.Application.Dtos.Cliente;

public record ClientePostRequest(
    [Required(AllowEmptyStrings = false, ErrorMessage = "Campo 'Nome' é obrigatório.")]
    string? Nome,
    [Required(ErrorMessage = "Campo 'DtNascimento' é obrigatório.")]
    DateTime DtNascimento
    );