using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using log4net;

namespace CBGDOP_API
{
    public sealed class LoggerDataPushAPI
    {
        static LoggerDataPushAPI _instance;

        public static LoggerDataPushAPI Instance
        {
            get { return _instance ?? (_instance = new LoggerDataPushAPI()); }
        }

        private LoggerDataPushAPI()
        { }

        private static ILog theLogger = LogManager.GetLogger("LoggerDataPushAPI");
        public static void LogDebug(string theMessage)
        {
            theLogger.Debug(theMessage);
        }
        public static void LogInfo(string theMessage)
        {
            theLogger.Info(theMessage);
        }
        public static void LogWarning(string theMessage)
        {
            theLogger.Warn(theMessage);
        }
        public static void LogError(string theMessage)
        {
            theLogger.Error(theMessage);
        }
        public static void LogFatal(string theMessage)
        {
            theLogger.Fatal(theMessage);
        }
    }
}