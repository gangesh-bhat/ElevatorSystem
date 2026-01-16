//using ElevatorSystem.Domain;
//using ElevatorSystem.Services.Interfaces;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ElevatorSystem.Services
//{
//    public class ElevatorServiceFactory : IElevatorServiceFactory
//    {
//        private readonly ILoggingService _logger;

//        public ElevatorServiceFactory(ILoggingService logger)
//        {
//            _logger = logger;
//        }

//        public IElevatorService Create(Elevator elevator) => new ElevatorService(elevator, _logger);
//    }
//}
