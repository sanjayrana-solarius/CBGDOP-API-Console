using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System.Threading;


namespace CBGDOP_API
{
    public sealed class clsScadaAPICall
    {
        static clsScadaAPICall _instance;

        public static clsScadaAPICall Instance
        {
            get { return _instance ?? (_instance = new clsScadaAPICall()); }
        }

        //private static HttpContext theContext;

        private clsScadaAPICall()
        { }

        public static void SaveScadaPushDataAPILog(string Min_Stg_Id, string Max_Stg_Id, string Header, string RequestBody, string ResponseBody, string StatusCode, string StatusMessage, string ResponseBatchId, HttpContextBase currentContext, string strArrStageId = "0")
        {
            clsObject theManager = new clsObject();
            theManager.Connection = DataMgr.GetConnection();
            clsUtility.Init_Hashtable();
            clsUtility.AddParameters("@Id", SqlDbType.Int, "0");
            clsUtility.AddParameters("@Min_Stg_Id", SqlDbType.Int, Min_Stg_Id.ToString());
            clsUtility.AddParameters("@Max_Stg_Id", SqlDbType.Int, Max_Stg_Id.ToString());
            clsUtility.AddParameters("@Header", SqlDbType.VarChar, Header.ToString());
            clsUtility.AddParameters("@RequestBody", SqlDbType.VarChar, RequestBody.ToString());
            clsUtility.AddParameters("@ResponseBody", SqlDbType.VarChar, ResponseBody.ToString());
            clsUtility.AddParameters("@StatusCode", SqlDbType.VarChar, StatusCode.ToString());
            clsUtility.AddParameters("@StatusMessage", SqlDbType.VarChar, StatusMessage.ToString());
            clsUtility.AddParameters("@ResponseBatchId", SqlDbType.VarChar, ResponseBatchId.ToString());
            clsUtility.AddParameters("@List_Stg_Id", SqlDbType.VarChar, strArrStageId.ToString());

            Int32 theRows = (Int32)theManager.ReturnObject(clsUtility.theParams, "Pr_SaveUpdatePushDataAPILog", clsUtility.ObjectEnum.ExecuteNonQuery);

        }

        public static HttpResponseMessage SendPostRequest(string theApiUrl, Dictionary<string, string> objCollectionRequestHeaders, string theBody, string Min_Stg_Id = "0", string Max_Stg_Id = "0", string strArrStageId = "0")
        {
            //theContext = currentContext;

            string SCADA_Current_Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            string SCADA_Device_Id = ConfigurationManager.AppSettings["SCADA_Device_Id"];
            string SCADA_Shared_Secret_key = ConfigurationManager.AppSettings["SCADA_Shared_Secret_key"];
            string SCADA_Signature = "";

            SCADA_Signature = clsCommonOperations.CreateSCADASignature(SCADA_Shared_Secret_key, SCADA_Current_Timestamp, theBody);
            objCollectionRequestHeaders = new Dictionary<string, string>();
            //objCollectionRequestHeaders.Add("Content-Type", "application/json");
            objCollectionRequestHeaders.Add("X-SCADA-Device-Id", SCADA_Device_Id);
            objCollectionRequestHeaders.Add("X-SCADA-Timestamp", SCADA_Current_Timestamp);
            objCollectionRequestHeaders.Add("X-SCADA-Signature", SCADA_Signature);

            string apiUrl = theApiUrl;

            string inputJson = theBody;
            HttpClient client = new HttpClient();
            HttpContent inputContent = new StringContent(inputJson, Encoding.UTF8, "application/json");
            // add the headers to the request
            foreach (KeyValuePair<string, string> theHeader in objCollectionRequestHeaders)
            {
                inputContent.Headers.Add(theHeader.Key, theHeader.Value);
            }

            HttpResponseMessage response = client.PostAsync(apiUrl, inputContent).Result;


            //Accepted
            //var jsonResponse = "{\"status\": \"Accepted\",\"message\": \"Telemetry batch queued successfully for processing\",\"batchId\": \"58616f2c-30c9-4b11-8b22-4c708fb0d6f5\",\"processedCount\": 1,\"readings\": [{\"readingAt\": \"2026-07-03T11:00:00+05:30\",\"ch4Pct\": 96.8,\"dispatchFlow\": 12450.75,\"isAnomaly\": false,\"anomalyType\": \"Normal\"}]}";
            //HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.Accepted)
            //{
            //    Content = new StringContent(JsonConvert.SerializeObject(JsonConvert.DeserializeObject(jsonResponse)), Encoding.UTF8, "application/json")
            //};

            //Unauthorized
            //var jsonResponse = "{\"error\": \"Unauthorized\",\"message\": \"Invalid SCADA request signature\"}";
            //HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
            //{
            //    Content = new StringContent(JsonConvert.SerializeObject(JsonConvert.DeserializeObject(jsonResponse)), Encoding.UTF8, "application/json")
            //};

            //Bad Request
            //string jsonResponse = "{\"error\": \"Bad Request\",\"message\": \"methane_mole_percent must be >= 95.0\"}";
            //HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.BadRequest)
            //{
            //    Content = new StringContent(JsonConvert.SerializeObject(JsonConvert.DeserializeObject(jsonResponse)), Encoding.UTF8, "application/json")
            //};

            string Header = "";
            string RequestBody = "";
            string ResponseBody = "";
            string StatusCode = "";
            string StatusMessage = "";
            string ResponseBatchId = "";

            StatusCode = ((int)response.StatusCode).ToString();

            var apiResult = response.Content.ReadAsStringAsync().Result;
            string jsonResult = (apiResult == null ? "" : apiResult.ToString());
            
            RequestBody = theBody;
            ResponseBody = jsonResult;
            Header = JsonConvert.SerializeObject(objCollectionRequestHeaders);            

            dynamic resultRes = JsonConvert.DeserializeObject<dynamic>(ResponseBody);            

            if (StatusCode == ((int)HttpStatusCode.Accepted).ToString())
            {
                if (resultRes != null && (resultRes.message != null || resultRes.status != null))
                {
                    StatusMessage = (!string.IsNullOrEmpty(resultRes.message.ToString()) ? resultRes.message.ToString() : resultRes.status.ToString());
                    ResponseBatchId = (!string.IsNullOrEmpty(resultRes.batchId.ToString()) ? resultRes.batchId.ToString() : "");
                }
            }
            else
            {
                if (resultRes != null && (resultRes.message != null || resultRes.error != null))
                {
                    StatusMessage = (!string.IsNullOrEmpty(resultRes.message.ToString()) ? resultRes.message.ToString() : resultRes.error.ToString());
                }
            }            

            string strRequestMethod = "Post";

            string strEnd = "---------------------------------------------------------------------------------------------";
            LoggerDataPushAPI.LogInfo(string.Format("Data Push API: \nRequest Method:- {0}\nRequest URL:- {1}\nRequest Header:- {2}\nRequest Data:- {3}\nResponse Data:- {4}\nResponse Code:- [{5}]\nResponse Message:- {6}\nID:- {7}\n{8}", strRequestMethod, apiUrl, Header, RequestBody.ToString(), ResponseBody.ToString(), StatusCode, StatusMessage, strArrStageId, strEnd));
            //SaveScadaPushDataAPILog(Min_Stg_Id, Max_Stg_Id, Header, RequestBody, ResponseBody, StatusCode, StatusMessage, ResponseBatchId, theContext.Request.RequestContext.HttpContext);
            SaveScadaPushDataAPILog(Min_Stg_Id, Max_Stg_Id, Header, RequestBody, ResponseBody, StatusCode, StatusMessage, ResponseBatchId, null,strArrStageId);
            return response;
        }
        
    }
}