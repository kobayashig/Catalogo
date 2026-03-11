using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Catalogo.Application.Dtos.User;

public record UserLoginRequest([Required(ErrorMessage = "É necessário informar o usuário!")]string Usuario);