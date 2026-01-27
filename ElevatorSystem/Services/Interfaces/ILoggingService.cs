using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorSystem.Services.Interfaces
{
    public interface ILoggingService
    {
        Task Log(string message);
    }
}
