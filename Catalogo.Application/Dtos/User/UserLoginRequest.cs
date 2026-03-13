using System.ComponentModel.DataAnnotations;

namespace Catalogo.Application.Dtos.User;

public record UserLoginRequest(
    [Required(ErrorMessage = "Campo 'Username' é obrigatório.")] 
    string Username);