using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContactSystem.Application.Entities;

public abstract class Entity : Entity<Guid>
{
}

public abstract class Entity<TKey> where TKey : struct
{
    public TKey Id { get; set; }

    public DateTime CreatedTime { get; set; }

    public DateTime UpdatedTime { get; set; }
}