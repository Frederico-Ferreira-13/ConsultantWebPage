using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsultantWebPage.Domain.Common
{
    public interface ISoftDeletable
    {
        bool IsDeleted { get; }

        DateTime? DeletedAt { get; }

        void Delete();
    }
}
