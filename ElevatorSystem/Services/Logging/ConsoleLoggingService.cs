using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElevatorSystem.Services.Interfaces;

namespace ElevatorSystem.Services.Logging
{
    public class ConsoleLoggingService : ILoggingService
    {
        public async Task Log(string message) => await Task.Run(() => Console.WriteLine($"[LOG] {DateTime.Now:HH:mm:ss} {message}"));
    }
}
