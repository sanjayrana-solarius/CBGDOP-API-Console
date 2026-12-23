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
using System.Timers;
using System.Threading;

namespace CBGDOP_API
{
    public class SchedulerService : ServiceBase
    {
        private static System.Timers.Timer _timer;
        private static int isRunning = 0;

        public SchedulerService()
        {
            ServiceName = "CBG-DOPService";
        }

        protected override void OnStart(string[] args)
        {
            // Application base directory
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string ProjectBaseDir = ConfigurationManager.AppSettings["ProjectBaseDir"];
            // Create Logs folder if it does not exist
            string logFolder = Path.Combine(basePath, "ApplicationLogs");
            if (!Directory.Exists(logFolder))
            {
                Directory.CreateDirectory(logFolder);
            }
            // Set working directory
            Environment.CurrentDirectory = basePath;
            // Initialize log4net
            FileInfo configFile = new FileInfo(
                Path.Combine(ProjectBaseDir, "log4net.config")
            );
            XmlConfigurator.Configure(configFile);

            StartScheduler();
        }

        public void StartScheduler()
        {
            Int32 interval = Convert.ToInt32((ConfigurationManager.AppSettings["TimerInterval"] == null && ConfigurationManager.AppSettings["TimerInterval"].ToString() == "") ? "240000" : ConfigurationManager.AppSettings["TimerInterval"].ToString());
            _timer = new System.Timers.Timer(interval);
            _timer.Elapsed += _timer_Elapsed;
            _timer.AutoReset = true;
            _timer.Enabled = true;
            _timer.Start();

            Logger.LogInfo("GobarDhan Portal DOP-API Process Start at.. " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            Console.WriteLine("GobarDhan Portal DOP-API Process, Please don't close this window...");
            Console.ReadLine();
        }

        private static void _timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (Interlocked.Exchange(ref isRunning, 1) == 1)
            {
                return;
            }
            try
            {
                Logger.LogInfo("API Hit at:" + DateTime.Now.ToString());
                //Console.WriteLine("API Hit at:" + DateTime.Now);
                ScheduledTasks theTask = new ScheduledTasks();
                theTask.myTimerSchedulerPushData_Elapsed();
                //Console.WriteLine("Process Completed at" +DateTime.Now);

            }
            catch (Exception err)
            {
                Logger.LogInfo(string.Format("Error Description:{0}/r/n Stack:{1}/r/n Inner Exception:{2}/r/n Full Exception:{3}", err.Message.ToString(), err.StackTrace.ToString(), (err.InnerException != null ? err.InnerException.ToString() : "No Inner Exception"), err.ToString()));
            }
            finally
            {
                Interlocked.Exchange(ref isRunning, 0);
            }
        }

        protected override void OnStop()
        {
            StopScheduler();
        }

        public void StopScheduler()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Elapsed -= _timer_Elapsed;
                _timer.Dispose();
                _timer = null;
            }
        }
    }
}