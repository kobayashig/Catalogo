using System.ComponentModel.DataAnnotations;
using Catalogo.Domain.Enums;

namespace Catalogo.Application.Dtos.User;

public record UserChangeRoleRequest(
    [Required(ErrorMessage = "Campo 'Username' é obrigatório.")] 
    string Username,
    [Required(ErrorMessage = "Campo 'Role' é obrigatório.")] 
    Roles Role);