namespace Pos.Domain.Abstractions;

/// <summary>Entidad con marca de creación. Se setea en código al insertar.</summary>
public interface IHasCreatedAt
{
    DateTime CreatedAt { get; set; }
}

/// <summary>Entidad con marca de actualización. El hook de SaveChanges la actualiza.</summary>
public interface IHasUpdatedAt
{
    DateTime UpdatedAt { get; set; }
}
