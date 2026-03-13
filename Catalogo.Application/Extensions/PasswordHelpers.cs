using System.Security.Cryptography;
using System.Text;

namespace Catalogo.Application.Extensions;

public static class PasswordHelpers
{
    public static string ConvertToSha256(this string texto)
    {
        byte[] bytesDeTexto = Encoding.UTF8.GetBytes(texto);
        
        byte[] bytesHash = SHA256.HashData(bytesDeTexto);
        
        return Convert.ToHexString(bytesHash).ToLower();
    }
}