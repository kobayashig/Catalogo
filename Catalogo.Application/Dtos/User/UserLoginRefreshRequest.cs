using System.ComponentModel.DataAnnotations;

namespace Catalogo.Application.Dtos.User;

public record UserLoginRefreshRequest(
    [Required(ErrorMessage = "Campo 'RefreshToken' é obrigatório.")]string RefreshToken);