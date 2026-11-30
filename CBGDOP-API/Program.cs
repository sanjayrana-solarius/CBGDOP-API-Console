using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CBGDOP_API
{
    internal class Program
    {
        private static System.Timers.Timer _timer;
        static void Main(string[] args)
        {
            _timer = new System.Timers.Timer(240000);
            _timer.Elapsed += _timer_Elapsed;
            _timer.AutoReset = true;
            _timer.Enabled = true;
            //_timer.Start();

            Console.WriteLine("GobarDhan Portal DOP-API Process..");
            Console.ReadLine();

        }

        private static void _timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                Console.WriteLine("API Hit at:" + DateTime.Now);
                ScheduledTasks theTask = new ScheduledTasks();
                theTask.myTimerSchedulerPushData_Elapsed();
                //Console.WriteLine("Process Completed at" +DateTime.Now);

            }
            catch (Exception ex)
            {
                Logger.LogInfo(ex.StackTrace);
            }
        }
    }
}
