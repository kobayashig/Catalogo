using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Catalogo.Application.Dtos.User;

public record UserLoginRequest(
    [Required(ErrorMessage = "Campo 'Username' é obrigatório.")] 
    string Username,
    [Required(ErrorMessage = "Campo 'Password' é obrigatório.")]
    string Password);