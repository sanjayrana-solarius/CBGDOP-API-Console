using log4net.Config;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.ServiceProcess;

namespace CBGDOP_API
{
    internal class Program
    {
        private static System.Timers.Timer _timer;
        static void Main(string[] args)
        {
            //if (Environment.UserInteractive)
            //{
            //    // Run as Console Application
            //    SchedulerService service = new SchedulerService();

            //    service.StartScheduler();

            //    Console.WriteLine("Scheduler Started...");
            //    Console.WriteLine("Press ENTER to stop.");

            //    Console.ReadLine();

            //    service.StopScheduler();
            //}
            //else
            //{
            //    // Run as Windows Service
            //    ServiceBase.Run( new SchedulerService());
            //}

            ServiceBase.Run(new SchedulerService());

        }

        
    }
}
