using Catalogo.Domain.Enums;

namespace Catalogo.Domain.Errors;

public record Result
{ 
    public bool IsSuccess { get ; } 
    public Error? Erro { get ; } 

    protected  Result ( bool isSuccess, Error? erro )
    { 
        IsSuccess = isSuccess; 
        Erro = erro; 
    } 

    public static Result Success () => new ( true, null); 
    public static Result Failure (Error erro) => new ( false , erro ?? throw new ArgumentNullException(nameof(erro)));
    public static implicit operator Result(Error erro) => Failure(erro); 
}

public record Result<T> : Result
{
    public T? Value { get; }
    
    private Result ( T valor ) : base ( true , null ) => Value = valor; 
    private Result ( Error erro ) : base ( false , erro ) { }
    public static implicit operator Result<T>(T value) => new (value);
    public static implicit operator Result<T>(Error error) => new (error); 
}

public  record  Error (ErrorType Code, string Type, string Description);

public  static  class  Errors
{
    public static Error UserConflict { get; } =
        new(ErrorType.Conflict, nameof(ErrorType.Conflict) , "Username ja existe.");
    
    public static Error UserNotFound { get; } =
        new(ErrorType.NotFound, nameof(ErrorType.NotFound), "Usuário não encontrado.");
    
    public static Error UserUnauthorized { get; } = 
        new(ErrorType.Unauthorized, nameof(ErrorType.Unauthorized), "Usuário não autorizado.");
    
    public static Error ClienteNotFound { get; } = 
        new(ErrorType.NotFound, nameof(ErrorType.NotFound), "Cliente não encontrado.");
}
        
        