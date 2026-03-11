using Catalogo.Domain.Errors;
using OneOf;

namespace Catalogo.Application.Extensions;

public static class OneOfExtensions
{
    public static bool IsSuccess<TResult>(this OneOf<TResult, ErrorBase> obj) => obj.IsT0;
    public static TResult GetSuccessResult<TResult>(this OneOf<TResult, ErrorBase> obj) => obj.AsT0;
    public static ErrorBase GetError<TResult>(this OneOf<TResult, ErrorBase> obj) => obj.AsT1;
}