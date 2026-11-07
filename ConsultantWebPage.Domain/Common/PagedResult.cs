using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsultantWebPage.Domain.Common;

/// <summary>
/// Criei esta classe genérica para representar resultados
/// de consultas que necessitam de paginação.
///
/// O objetivo é permitir devolver apenas uma parte dos
/// registos encontrados, juntamente com as informações
/// necessárias para navegar entre páginas.
///
/// Posso utilizar esta estrutura para imóveis, leads,
/// utilizadores ou outros resultados da aplicação.
/// </summary>
/// <typeparam name="T">
/// Tipo dos elementos devolvidos na página.
/// </typeparam>
public class PagedResult<T>
{
    public IEnumerable<T> Items { get; }
    public int TotalCount { get; }
    public int Page { get; }
    public int PageSize { get; }

    public int TotalPages =>
        (int)Math.Ceiling((double)TotalCount / PageSize);

    public bool HasNext => Page < TotalPages;
    public bool HasPrevious =>
        TotalPages > 0 && Page > 1;

   public PagedResult(
        IEnumerable<T> items,
        int totalCount,
        int page,
        int pageSize)
    {
        if (items is null)
        {
            throw new ArgumentNullException(nameof(items));
        }

        if (totalCount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(totalCount),
                totalCount,
                "O total de registos não pode ser negativo."
            );
        }

        if (page <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(page),
                page,
                "O número da página deve ser superior a zero."
            );
        }

        if (pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageSize),
                pageSize,
                "O tamanho da página deve ser superior a zero."
            );
        }

        // Crio uma cópia da sequência para garantir
        // que os elementos ficam materializados e
        // não dependem de uma execução posterior.
        Items = Array.AsReadOnly(items.ToArray());

        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }
}
