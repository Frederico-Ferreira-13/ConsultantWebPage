using System;
using System.Runtime.CompilerServices;

namespace ConsultantWebPage.Domain.Common;

/// <summary>
/// Criei esta classe base para representar as entidades
/// do domínio que possuem uma identidade única.
///
/// Todas as entidades com uma chave simples podem herdar
/// desta classe, evitando repetir a lógica de identidade
/// e comparação.
///
/// Ao contrário dos Value Objects, as entidades são
/// identificadas pelo seu tipo e pelo seu Id, e não
/// pelos valores das restantes propriedades.
/// </summary>
public abstract class Entity
{
    /// <summary>
    /// Identificador único da entidade.
    ///
    /// O valor pode ser atribuído pelo mecanismo de
    /// persistência, como o Entity Framework Core.
    /// </summary>
    public int Id { get; protected set; }

    /// <summary>
    /// Mantive o construtor protegido para permitir
    /// a criação das entidades através das classes
    /// derivadas e a sua materialização pelo EF Core.
    /// </summary>
    protected Entity()
    {
    }

    /// <summary>
    /// Criei este método para comparar duas entidades
    /// através da sua identidade.
    ///
    /// Duas entidades são iguais quando pertencem
    /// ao mesmo tipo e possuem o mesmo Id persistido.
    ///
    /// Entidades ainda sem Id apenas são iguais
    /// quando representam a mesma instância.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
            return true;

        if (obj is not Entity other)
            return false;

        if (GetType() != other.GetType())
            return false;

        if (Id <= 0 || other.Id <= 0)
            return false;

        return Id == other.Id;
    }

    /// <summary>
    /// Criei este método para gerar um código hash
    /// coerente com a comparação de igualdade.
    ///
    /// Para entidades persistidas, utilizo o tipo
    /// e o identificador.
    ///
    /// Para entidades sem Id, utilizo a identidade
    /// da instância em memória.
    /// </summary>
    public override int GetHashCode()
    {
        if (Id <= 0)
            return RuntimeHelpers.GetHashCode(this);

        return HashCode.Combine(GetType(), Id);
    }
}
