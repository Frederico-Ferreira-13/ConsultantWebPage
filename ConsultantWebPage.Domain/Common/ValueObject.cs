using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsultantWebPage.Domain.Common;

/// <summary>
/// Criei esta classe base para representar os Value Objects
/// utilizados no domínio da aplicação.
///
/// Ao contrário das entidades, que possuem uma identidade
/// própria, os Value Objects são identificados pelos valores
/// das suas propriedades.
///
/// Utilizo esta classe para centralizar a lógica de igualdade,
/// evitando repetir o mesmo comportamento em objetos como
/// Money, Address, ContactInfo e StarRating.
/// </summary>
public abstract class ValueObject
{
    /// <summary>
    /// Criei este método abstrato para obrigar cada Value Object
    /// a indicar as propriedades que definem a sua igualdade.
    ///
    /// Cada classe derivada deve devolver os componentes
    /// relevantes para a comparação.
    ///
    /// Utilizo object? porque algumas propriedades podem
    /// ser opcionais e conter valores null.
    /// </summary>
    protected abstract IEnumerable<object?> GetEqualityComponents();

     public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
            return true;

        if (obj is not ValueObject other)
            return false;

        if (GetType() != other.GetType())
            return false;

        return GetEqualityComponents()
            .SequenceEqual(other.GetEqualityComponents());
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();

        // Incluo o tipo concreto para distinguir
        // Value Objects de classes diferentes.
        hash.Add(GetType());

        // Adiciono cada componente que participa
        // na comparação de igualdade.
        foreach (var component in GetEqualityComponents())
        {
            hash.Add(component);
        }

        return hash.ToHashCode();
    }
}
