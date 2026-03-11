using Catalogo.Domain.Abstract;

namespace Catalogo.Domain.Entities;

public class Cliente : BaseEntity
{
    public string? Nome { get; set; }
    public DateTime? DtAtualizacao { get; set; }
    public DateTime DtNascimento { get; set; }
}