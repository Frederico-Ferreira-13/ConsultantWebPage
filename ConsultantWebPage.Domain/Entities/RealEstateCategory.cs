using System;
using ConsultantWebPage.Domain.Common;

namespace ConsultantWebPage.Domain.Entities;

/// <summary>
/// Criei esta classe para representar a associação
/// entre um imóvel e uma categoria.
///
/// O objetivo é permitir que um imóvel pertença
/// a várias categorias e que a mesma categoria
/// seja utilizada por vários imóveis.
///
/// A associação é identificada pela combinação
/// de RealEstateId e CategoriesId.
///
/// Mantenho temporariamente a herança de Entity
/// devido às dependências do repositório genérico.
/// </summary>
public class RealEstateCategory : Entity
{
    public int RealEstateId { get; private set; }

    public int CategoriesId { get; private set; }

    public virtual RealEstate? RealEstate { get; private set; }

    public virtual Category? Category { get; private set; }

    private RealEstateCategory()
    {
    }

    private RealEstateCategory(
        int realEstateId,
        int categoriesId)
    {
        RealEstateId = realEstateId;
        CategoriesId = categoriesId;
    }

    public static Result<RealEstateCategory> Create(
        int realEstateId,
        int categoriesId)
    {
        // Valido o identificador do imóvel.
        if (realEstateId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador do imóvel é inválido."
            );
        }

        // Valido o identificador da categoria.
        if (categoriesId <= 0)
        {
            return Error.Validation(
                ErrorCodes.Input.Invalid,
                "O identificador da categoria é inválido."
            );
        }

        // Crio a associação depois de validar
        // os identificadores recebidos.
        var association = new RealEstateCategory(
            realEstateId,
            categoriesId
        );

        return Result<RealEstateCategory>.Success(
            association
        );
    }

    /// <summary>
    /// Criei este método para verificar se a associação
    /// corresponde a um imóvel e categoria específicos.
    ///
    /// É útil para identificar associações existentes
    /// sem depender de um identificador individual.
    /// </summary>
    public bool Matches(int realEstateId, int categoriesId)
    {
        return RealEstateId == realEstateId &&
               CategoriesId == categoriesId;
    }

    /// <summary>
    /// Sobrescrevi a igualdade herdada de Entity
    /// porque esta classe utiliza uma chave composta.
    ///
    /// Duas associações são consideradas iguais
    /// quando possuem os mesmos identificadores
    /// de imóvel e categoria.
    ///
    /// Não utilizo o Id herdado de Entity.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not RealEstateCategory other)
        {
            return false;
        }

        // Uma associação com identificadores
        // incompletos não possui identidade válida.
        if (RealEstateId <= 0 || CategoriesId <= 0 ||
            other.RealEstateId <= 0 || other.CategoriesId <= 0)
        {
            return false;
        }

        return RealEstateId == other.RealEstateId &&
               CategoriesId == other.CategoriesId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            typeof(RealEstateCategory),
            RealEstateId,
            CategoriesId
        );
    }
}
