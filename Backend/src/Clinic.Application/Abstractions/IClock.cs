using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Application.Abstractions
{
   
    public interface IClock
    {
         DateTime Now { get; }
        DateOnly Today { get; }

    }
}
