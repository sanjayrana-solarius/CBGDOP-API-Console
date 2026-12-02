using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml;

namespace CBGDOP_API
{
    public class ScheduledTasks
    {

        public ScheduledTasks() {}

        
        //[AutomaticRetry(Attempts = 10)]
        //public void ExecuteScheduledTasks()
        //{
        //    try
        //    {
        //        // Your actual business logic here
        //        myTimerSchedulerPushData_Elapsed();

        //    }
        //    catch (Exception err)
        //    {
        //        Logger.LogError(string.Format("Error Description:{0}/r/n Stack:{1}", err.Message.ToString(), err.StackTrace.ToString()));

        //    }
        //}

        private System.Data.DataSet GetSchedulerSTGDataSync(Int32 theReadStatus)
        {
            clsObject theManager = new clsObject();
            clsUtility.Init_Hashtable();
            clsUtility.AddParameters("@ReadStatus", SqlDbType.Int, theReadStatus.ToString());
            System.Data.DataSet theDS = (System.Data.DataSet)theManager.ReturnObject(clsUtility.theParams, "Pr_Scheduler_STGDataSync", clsUtility.ObjectEnum.DataSet);

            return theDS;
        }

        public System.Data.DataSet GetSchedulerPushDataList(Int32 theReadStatus)
        {
            clsObject theManager = new clsObject();
            clsUtility.Init_Hashtable();
            clsUtility.AddParameters("@ReadStatus", SqlDbType.Int, theReadStatus.ToString());
            System.Data.DataSet theDS = (System.Data.DataSet)theManager.ReturnObject(clsUtility.theParams, "Pr_Scheduler_GetPushDataList", clsUtility.ObjectEnum.DataSet);

            return theDS;
        }
        public void myTimerSchedulerPushData_Elapsed()
        {
            Logger.LogInfo("API Batch Process Started");
            string strRequestBody = "";
            StringBuilder sbRequest = new StringBuilder();
            Dictionary<string, string> objCollectionRequestHeaders = new Dictionary<string, string>();
            Dictionary<string, object> objCollectionRequestForm = new Dictionary<string, object>();
            HttpResponseMessage res = null;

            try
            {
                Logger.LogInfo("API Data Sync Process Started");
                DataSet theDS = GetSchedulerSTGDataSync(0);

                bool IsPushDataOnAPIEnable = ((ConfigurationManager.AppSettings["IsPushDataOnAPIEnable"] != null && ConfigurationManager.AppSettings["IsPushDataOnAPIEnable"].ToString() == "1") ? true : false);
                if (IsPushDataOnAPIEnable == true)
                {

                    string SCADA_Current_Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
                    string SCADA_PushData_Api_Url = ConfigurationManager.AppSettings["SCADA_PushData_Api_Url"];
                    string SCADA_Device_Id = ConfigurationManager.AppSettings["SCADA_Device_Id"];
                    string SCADA_Shared_Secret_key = ConfigurationManager.AppSettings["SCADA_Shared_Secret_key"];
                    string SCADA_Signature = "";

                    XmlDocument xmlDocRequests = new XmlDocument();
                    //Console.WriteLine(ConfigurationManager.AppSettings["ProjectBaseDir"] + "\\APIRequest.xml");
                    Logger.LogInfo(ConfigurationManager.AppSettings["ProjectBaseDir"] + "\\APIRequest.xml");

                    xmlDocRequests.Load(ConfigurationManager.AppSettings["ProjectBaseDir"] + "\\APIRequest.xml");
                    XmlNode nodeRequest = xmlDocRequests.DocumentElement.SelectSingleNode("/Requests");

                    System.Data.DataSet dsPushDataList = GetSchedulerPushDataList(0);

                    //PushData Start
                    DataTable dtPushDataList = dsPushDataList.Tables[0];

                    Logger.LogInfo("DOP API Batch Process Started");
                    foreach (DataRow dr in dtPushDataList.Rows)
                    {
                        try
                        {
                            if (Convert.ToInt32(dr["Id"]) > 0)
                            {
                                SCADA_Current_Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

                                string readingAt = dr["readingAt_With_Format"].ToString();
                                //readingAt = DateTime.Now.ToString("yyyy-MM-dd") + "T" + DateTime.Now.ToString("HH:mm:ss") + "+05:30";

                                nodeRequest = xmlDocRequests.DocumentElement.SelectSingleNode("/Requests/Scada/PushData");

                                string StgId = dr["StgId"].ToString();
                                sbRequest = new StringBuilder();
                                sbRequest.Append(nodeRequest.InnerText);
                                sbRequest.Replace("{0}", readingAt);
                                sbRequest.Replace("{1}", dr["moisture_mg_m3"].ToString());
                                sbRequest.Replace("{2}", dr["methane_mole_percent"].ToString());
                                sbRequest.Replace("{3}", dr["h2s_mg_m3"].ToString());
                                sbRequest.Replace("{4}", dr["totalSulphurIncludingH2s_mg_m3"].ToString());
                                sbRequest.Replace("{5}", dr["co2N2O2_mole_percent"].ToString());
                                sbRequest.Replace("{6}", dr["co2_mole_percent"].ToString());
                                sbRequest.Replace("{7}", dr["oxygen_mole_percent"].ToString());
                                sbRequest.Replace("{8}", dr["fresh_slurry_flow_scm_hr"].ToString());
                                sbRequest.Replace("{9}", dr["raw_biogas_flow_scm_hr"].ToString());
                                sbRequest.Replace("{10}", dr["purified_biogas_flow_scm_hr"].ToString());
                                sbRequest.Replace("{11}", dr["dispatch_flow_kg_hr"].ToString());
                                sbRequest.Replace("{12}", dr["slurry_FlowTotalizer_scm"].ToString());
                                sbRequest.Replace("{13}", dr["raw_FlowTotalizer_scm"].ToString());
                                sbRequest.Replace("{14}", dr["purified_FlowTotalizer_scm"].ToString());
                                sbRequest.Replace("{15}", dr["dispatch_flowTotalizer_kg"].ToString());
                                strRequestBody = sbRequest.ToString();
                                strRequestBody = JsonConvert.SerializeObject(JsonConvert.DeserializeObject(strRequestBody));

                                SCADA_Signature = clsCommonOperations.CreateSCADASignature(SCADA_Shared_Secret_key, SCADA_Current_Timestamp, strRequestBody);
                                objCollectionRequestHeaders = new Dictionary<string, string>();
                                //objCollectionRequestHeaders.Add("Content-Type", "application/json");
                                objCollectionRequestHeaders.Add("X-SCADA-Device-Id", SCADA_Device_Id);
                                objCollectionRequestHeaders.Add("X-SCADA-Timestamp", SCADA_Current_Timestamp);
                                objCollectionRequestHeaders.Add("X-SCADA-Signature", SCADA_Signature);


                                res = clsScadaAPICall.SendPostRequest(SCADA_PushData_Api_Url, objCollectionRequestHeaders, strRequestBody, StgId, StgId);
                            }
                        }
                        catch (Exception err)
                        {
                            //Logger.LogInfo(string.Format("Error Description:{0}/r/n Stack:{1}/r/n Inner Exception:{2}/r/n Full Exception:{3}", err.Message.ToString(), err.StackTrace.ToString(), (err.InnerException != null ? err.InnerException.ToString() : "No Inner Exception"), err.ToString()));
                            continue;
                        }
                    }
                    //Payment Data Start
                    Logger.LogInfo("API Batch Process Complete.");
                }
                //myTimerSchedulerPushData.Start();
            }
            catch (Exception err)
            {
                //Console.WriteLine(string.Format("Error Description:{0}/r/n Stack:{1}", err.Message.ToString(), err.StackTrace.ToString()));
                Logger.LogInfo(string.Format("Error Description:{0}/r/n Stack:{1}/r/n Inner Exception:{2}/r/n Full Exception:{3}", err.Message.ToString(), err.StackTrace.ToString(), (err.InnerException != null ? err.InnerException.ToString() : "No Inner Exception"), err.ToString()));
                //myTimerSchedulerPushData.Start();
            }
        }

        

    }
}