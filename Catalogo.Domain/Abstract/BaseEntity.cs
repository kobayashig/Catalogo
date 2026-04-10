namespace Catalogo.Domain.Abstract;

public class BaseEntity
{
    public Guid Id { get; private set; }
    public DateTime DtCriacao { get; protected set; }
    public bool IsAtivo { get; set; }
    
    protected  BaseEntity()
    {
        Id = Guid.NewGuid();
        DtCriacao = DateTime.Now;
        IsAtivo = true;
    }
    
    public void SetId(Guid id) => Id = id;
}