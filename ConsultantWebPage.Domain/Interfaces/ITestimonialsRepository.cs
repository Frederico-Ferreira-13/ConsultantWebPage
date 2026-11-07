using System.Collections.Generic;
using System.Threading.Tasks;
using ConsultantWebPage.Domain.Common;
using ConsultantWebPage.Domain.Entities;

namespace ConsultantWebPage.Domain.Interfaces;

public interface ITestimonialsRepository : IGenericRepository<Testimonials>
{
    Task<Result<IEnumerable<Testimonials>>>
        GetVisibleByConsultantIdAsync(
            int consultantId);

    Task<Result<IEnumerable<Testimonials>>>
        GetLatestVisibleByConsultantIdAsync(
            int consultantId,
            int count);

    Task<Result<IEnumerable<Testimonials>>>
        GetNotVisibleByConsultantIdAsync(
            int consultantId);
}
