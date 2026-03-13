using System.ComponentModel.DataAnnotations;
using Catalogo.Domain.Enums;

namespace Catalogo.Application.Dtos.User;

public record UserRegisterRequest(
    [Required(ErrorMessage = "Campo 'Username' é obrigatório.")]
    string Username,
    [Required(ErrorMessage = "Campo 'Password' é obrigatório.")]
    string Password,
    [Required(ErrorMessage = "Campo 'Role' é obrigatório.")]
    string Role);