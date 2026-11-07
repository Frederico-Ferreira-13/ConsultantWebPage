using System.Threading.Tasks;
using ConsultantWebPage.Application.DTOs;

namespace ConsultantWebPage.Application.interfaces;

public interface IPropertyImportService
{
    Task<ImportedPropertyData> ImportFromUrlAsync(string url);
}
