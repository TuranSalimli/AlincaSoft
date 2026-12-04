namespace AlincaSoftApi.Entities;

public abstract class BaseEntity : BaseEntity<Guid>
{
}

public abstract class BaseEntity<T> where T : struct
{
    public T Id { get; set; }
}
