using System;

namespace ConsultantWebPage.Domain.Common;

/// <summary>
/// Criei esta classe para representar as estatísticas
/// de utilização dos diferentes tipos de imóveis.
///
/// O objetivo é disponibilizar a quantidade de imóveis
/// associados a cada tipo, permitindo apresentar
/// estas informações em relatórios e dashboards.
///
/// Esta classe representa um resultado de consulta
/// e será posteriormente transferida para a Application.
/// </summary>
public class RealEstateTypeUsage
{
    public int TypeId { get; }
    public string TypeName { get; }
    public int Count { get; }

    public RealEstateTypeUsage(
        int typeId,
        string typeName,
        int count)
    {
        if (typeId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(typeId),
                "O identificador do tipo de imóvel deve ser positivo."
            );
        }

        if (string.IsNullOrWhiteSpace(typeName))
        {
            throw new ArgumentException(
                "O nome do tipo de imóvel é obrigatório.",
                nameof(typeName)
            );
        }

        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                "A quantidade de imóveis não pode ser negativa."
            );
        }

        TypeId = typeId;
        TypeName = typeName.Trim();
        Count = count;
    }
}
