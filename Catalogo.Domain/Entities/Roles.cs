using System.ComponentModel.DataAnnotations;
using Catalogo.Domain.Abstract;

namespace Catalogo.Domain.Entities;

public class Roles : BaseEntity
{
    [Required]
    public string Nome { get; set; }
    [Required]
    public string Descricao { get; set; }
}