using System;

namespace ConsultantWebPage.Domain.Common
{
    public interface IActivatable
    {
        bool IsActive { get; }
        void Activate();
        void Deactivate();
    }
}
