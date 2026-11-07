using System;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta entidade para representar os imóveis
/// adicionados aos favoritos pelos utilizadores.
///
/// O objetivo é associar um utilizador a um imóvel
/// e registar a data em que essa associação foi criada.
///
/// Cada utilizador pode guardar vários imóveis,
/// mas não deve guardar o mesmo imóvel duas vezes.
///
/// A prevenção de duplicados será garantida
/// pela Application e pela base de dados.
/// </summary>
public class Favorite : Entity
{
    public int FavoriteId => Id;

    public int UserId { get; private set; }
    public int RealEstateId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public virtual Users? User { get; private set; }

    public virtual RealEstate? RealEstate { get; private set; }

    private Favorite() { }

    private Favorite(int userId, int realEstateId)
    {
        UserId = userId;
        RealEstateId = realEstateId;
        CreatedAt = DateTime.UtcNow;
    }

    public static Result<Favorite> Create(int userId, int realEstateId)
    {
        if (userId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do utilizador é inválido."
            );
        }

        if (realEstateId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do imóvel é inválido."
            );
        }

        var favorite = new Favorite(
            userId,
            realEstateId
        );

        return Result<Favorite>.Success(favorite);
    }
}
