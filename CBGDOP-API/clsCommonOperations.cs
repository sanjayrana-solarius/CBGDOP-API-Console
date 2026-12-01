using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.IO;
using System.Net.Http;
using System.Drawing;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System.Xml;
using System.Reflection;
using System.Globalization;
using System.Windows;
using System.Security.Policy;
//using MaxMind.GeoIP2;
using System.Security.Cryptography;


namespace CBGDOP_API
{
    public sealed class clsCommonOperations
    {
        static clsCommonOperations _instance;

        public static clsCommonOperations Instance
        {
            get { return _instance ?? (_instance = new clsCommonOperations()); }
        }

        private clsCommonOperations()
        { }

        public static string RemoveSpecialCharacters(string str)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in str)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '.' || c == '_')
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
        public static DataTable AjaxGridMvcFilter(DataTable dt, string strOriginalString)
        {
            DataColumnCollection columns = dt.Columns;

            DataTable dtRet = new DataTable();
            dtRet = dt;

            strOriginalString = HttpUtility.UrlDecode(strOriginalString);
            if (strOriginalString.Contains("?") && (strOriginalString.Contains("grid-filter") || strOriginalString.Contains("grid-column")))
            {
                string strfilter = "1=1 ";
                string strSortColumnName = "";
                string strSortDirection = "";
                string[] strArrOriginalString = strOriginalString.Split('?')[1].ToString().Split('&');
                foreach (string str in strArrOriginalString)
                {
                    if (str.Contains("grid-filter"))
                    {
                        string[] arrgridfilter = str.Replace("__", "_").Split('=')[1].ToString().Split('_');


                        if (columns.Contains(arrgridfilter[0]))
                        {

                            strfilter += "and " + arrgridfilter[0];
                            if (arrgridfilter[1] == "1")
                            {
                                strfilter += "='" + arrgridfilter[2] + "'";
                            }
                            else if (arrgridfilter[1] == "2")
                            {
                                strfilter += " Like '%" + arrgridfilter[2] + "%'";
                            }
                            else if (arrgridfilter[1] == "3")
                            {
                                strfilter += " Like '" + arrgridfilter[2] + "%'";
                            }
                            else if (arrgridfilter[1] == "4")
                            {
                                strfilter += " Like '%" + arrgridfilter[2] + "'";
                            }
                        }
                    }
                    if (str.Contains("grid-column"))
                    {
                        strSortColumnName = str.Replace("__", "_").Split('=')[1].ToString();
                    }
                    if (str.Contains("grid-dir"))
                    {
                        strSortDirection = str.Replace("__", "_").Split('=')[1].ToString();
                    }
                }

                DataView dv = new DataView(dt);
                dv.RowFilter = strfilter;
                if (strSortColumnName.Trim() != "" && strSortDirection.Trim() != "")
                {
                    if (columns.Contains(strSortColumnName))
                    {
                        dv.Sort = strSortColumnName + " " + (strSortDirection == "0" ? "ASC" : "DESC");
                    }
                }
                dtRet = dv.ToTable();

            }
            return dtRet;
        }
                
        public static DataTable GetYears()
        {
            DataTable DT = new DataTable();
            DT.Columns.Add("Id", typeof(string));
            DT.Columns.Add("Name", typeof(string));
            int InitialYear = 2023;
            int LastYear = DateTime.Now.Year;
            for (int i = InitialYear; i <= LastYear; i++)
            {
                DT.Rows.Add(i.ToString(), i.ToString());
            }
            return DT;
        }
        public static DataTable GetMonths()
        {
            DataTable DT = new DataTable();
            DT.Columns.Add("Id", typeof(string));
            DT.Columns.Add("Name", typeof(string));
            int InitialMonth = 1;
            int LastMonth = 12;
            for (int i = InitialMonth; i <= LastMonth; i++)
            {
                string fullMonthName = new DateTime(DateTime.Now.Year, i, 1).ToString("MMMM", System.Globalization.CultureInfo.CreateSpecificCulture("en"));
                DT.Rows.Add((i < 10 ? "0" + i.ToString() : i.ToString()), fullMonthName);
            }
            return DT;
        }

        public static bool IsDate(string tempDate)
        {
            DateTime frDMDateValue;
            var formats = new[] { "dd/MM/yyyy", "yyyy-MM-dd" };
            if (DateTime.TryParseExact(tempDate, formats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out frDMDateValue))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsEmailValid(string email)
        {
            bool ret = true;
            string regex = @"^[^@\s]+@[^@\s]+\.(com|co|net|org|gov|edu|io|af|cu|esu)$";
            if (System.Configuration.ConfigurationManager.AppSettings["EmailRegex"] == null)
            {
                regex = (string.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["EmailRegex"]) ? regex : System.Configuration.ConfigurationManager.AppSettings["EmailRegex"]);
                string[] arrEmail = email.Split(',');
                foreach (string strEmail in arrEmail)
                {
                    if (strEmail.Trim() != "")
                    {
                        ret = Regex.IsMatch(strEmail.Trim(), regex, RegexOptions.IgnoreCase);
                    }
                    if (ret == false)
                    {
                        break;
                    }
                }
            }
            else if (System.Configuration.ConfigurationManager.AppSettings["EmailRegex"] != "")
            {
                regex = (string.IsNullOrEmpty(System.Configuration.ConfigurationManager.AppSettings["EmailRegex"]) ? regex : System.Configuration.ConfigurationManager.AppSettings["EmailRegex"]);
                string[] arrEmail = email.Split(',');
                foreach (string strEmail in arrEmail)
                {
                    if (strEmail.Trim() != "")
                    {
                        ret = Regex.IsMatch(strEmail.Trim(), regex, RegexOptions.IgnoreCase);
                    }
                    if (ret == false)
                    {
                        break;
                    }
                }
            }
            else
            {
                ret = true;
            }

            return ret;
        }

        public static DataTable FilterDataTable(DataTable table, string filter)
        {
            DataView dv = new DataView(table);
            dv.RowFilter = filter;
            return dv.ToTable();
        }
        public static void Delete(IEnumerable<DataRow> rows)
        {
            foreach (var row in rows)
            {
                row.Delete();
            }
        }
        public static string GetPhysicalPath(string path, HttpContext theContext)
        {
            //if (Path.IsPathRooted(path))
            //{
            //    return path;
            //}

            if (Path.GetPathRoot(path).IndexOf(":") > -1)
            {
                return path;
            }

            return theContext.Server.MapPath(path);
        }

        public static void ToCSV(DataTable dtDataTable, string strFilePath)
        {
            StreamWriter sw = new StreamWriter(strFilePath, false);

            IEnumerable<string> columnNames = dtDataTable.Columns.Cast<DataColumn>().
                                              Select(column => column.ColumnName);
            sw.WriteLine(string.Join(",", columnNames));


            foreach (DataRow row in dtDataTable.Rows)
            {
                IEnumerable<string> fields = row.ItemArray.Select(field => string.Concat("\"", field.ToString().Replace("\"", "\"\""), "\""));
                sw.WriteLine(string.Join(",", fields));
            }
            sw.Close();

            //foreach (DataColumn col in dtDataTable.Columns)
            //{
            //    sw.Write(col.ColumnName + ",");
            //}
            //sw.WriteLine();

            //foreach (DataRow row in dtDataTable.Rows)
            //{
            //    foreach (DataColumn col in dtDataTable.Columns)
            //    {
            //        sw.Write(row[col] + ",");
            //    }
            //    sw.WriteLine();
            //}
            //sw.Close();

            //headers
            //for (int i = 0; i < dtDataTable.Columns.Count; i++)
            //{
            //    sw.Write(dtDataTable.Columns[i].ToString());
            //    if (i < dtDataTable.Columns.Count - 1)
            //    {
            //        sw.Write(",");
            //    }
            //}
            //sw.Write(sw.NewLine);
            //foreach (DataRow dr in dtDataTable.Rows)
            //{
            //    for (int i = 0; i < dtDataTable.Columns.Count; i++)
            //    {
            //        if (!Convert.IsDBNull(dr[i]))
            //        {
            //            string value = dr[i].ToString();
            //            if (value.Contains(','))
            //            {
            //                value = String.Format("\"{0}\"", value.ToString());
            //                sw.Write(value.ToString());
            //            }
            //            else
            //            {
            //                sw.Write(dr[i].ToString());
            //            }
            //        }
            //        if (i < dtDataTable.Columns.Count - 1)
            //        {
            //            sw.Write(",");
            //        }
            //    }
            //    sw.Write(sw.NewLine);
            //}
            //sw.Close();
        }

        public static string GetUnMaskedValue(string MaskedValue)
        {
            string UnMaskedValue = MaskedValue;
            UnMaskedValue = UnMaskedValue.Replace(" ", "");
            UnMaskedValue = UnMaskedValue.Replace("(", "");
            UnMaskedValue = UnMaskedValue.Replace(")", "");
            UnMaskedValue = UnMaskedValue.Replace("-", "");
            UnMaskedValue = UnMaskedValue.Trim();

            return UnMaskedValue;
        }              

        public static DateTime GetCurrentIndianDateTime()
        {
            DateTime utcNow = DateTime.UtcNow;
            TimeZoneInfo indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, indiaTimeZone);
            return indianTime;
        }

        public static List<T> ToModelList<T>(DataTable dt) where T : new()
        {
            List<T> modelList = new List<T>();
            if (dt == null || dt.Rows.Count == 0)
            {
                return modelList;
            }

            // Get properties of the target model type
            PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // Get column names from the DataTable
            List<string> columnNames = dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();

            foreach (DataRow row in dt.Rows)
            {
                T model = new T();
                foreach (PropertyInfo prop in properties)
                {
                    // Check if a column with the same name as the property exists in the DataTable
                    if (columnNames.Contains(prop.Name))
                    {
                        object value = row[prop.Name];

                        // Handle DBNull values and type conversion
                        if (value != DBNull.Value)
                        {
                            try
                            {
                                // Convert the value to the property's type
                                object convertedValue = Convert.ChangeType(value, prop.PropertyType);
                                prop.SetValue(model, convertedValue, null);
                            }
                            catch (InvalidCastException)
                            {
                                // Handle cases where direct conversion fails (e.g., enum types)
                                // You might need more specific handling here based on your model's types
                                //Console.WriteLine($"Warning: Could not convert '{value}' to type '{prop.PropertyType.Name}' for property '{prop.Name}'.");
                                Logger.LogInfo($"Warning: Could not convert '{value}' to type '{prop.PropertyType.Name}' for property '{prop.Name}'.");

                            }
                        }
                        else if (prop.PropertyType.IsValueType && Nullable.GetUnderlyingType(prop.PropertyType) == null)
                        {
                            // If it's a non-nullable value type and DBNull, set to default value
                            prop.SetValue(model, Activator.CreateInstance(prop.PropertyType), null);
                        }
                        // If it's a nullable value type or a reference type, it remains null
                    }
                }
                modelList.Add(model);
            }
            return modelList;
        }

        public static string FormatDateWithOrdinal(DateTime date)
        {
            string suffix = GetDaySuffix(date.Day);
            // Custom format: "d" for day without leading zero, "MMMM" for full month name, "yyyy" for four-digit year
            string format = $"d{suffix} MMMM yyyy";
            string strDate = date.Day.ToString() + suffix + date.ToString(" MMMM yyyy");
            return strDate;
        }

        // Helper function to get the ordinal suffix for a day
        public static string GetDaySuffix(int day)
        {
            if (day % 100 >= 11 && day % 100 <= 19)
                return "th";

            switch (day % 10)
            {
                case 1:
                    return "st";
                case 2:
                    return "nd";
                case 3:
                    return "rd";
                default:
                    return "th";
            }
        }

        public static string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            // Convert the first character to uppercase and concatenate with the rest of the string
            return char.ToUpper(input[0]) + input.Substring(1);
        }
        public static string GetClientIpAddress(HttpRequestBase request)
        {
            string ip = request.Headers["X-Forwarded-For"];

            if (!string.IsNullOrEmpty(ip))
            {
                // In case of multiple IPs, take the first one
                ip = ip.Split(',')[0].Trim();
            }
            else
            {
                ip = request.UserHostAddress;
            }

            // Convert IPv6 loopback to IPv4 loopback
            if (ip == "::1")
            {
                ip = "127.0.0.1";
            }

            return ip;
        }

        public static bool IsUserFromIndia(string ip)
        {
            if (ip == "127.0.0.1" || ip == "::1")
            {
                return true;
            }
            string url = $"http://ip-api.com/json/{ip}?fields=countryCode";

            using (WebClient client = new WebClient())
            {
                var json = client.DownloadString(url);
                dynamic data = JsonConvert.DeserializeObject(json);

                return data.countryCode == "IN";
            }
        }

        //Create SCADA Signature
        public static string CreateSCADASignature(string sharedSecretKey, string timestamp, string minifiedJsonBody)
        {
            string Signature = "";
            // Message = X-SCADA-Timestamp + "." + Minified_JSON_Body
            string message = timestamp + "." + minifiedJsonBody;

            byte[] keyBytes = Encoding.UTF8.GetBytes(sharedSecretKey);
            byte[] messageBytes = Encoding.UTF8.GetBytes(message);

            using (var hmac = new HMACSHA256(keyBytes))
            {
                byte[] hash = hmac.ComputeHash(messageBytes);

                // Hex(HMAC-SHA256)
                Signature = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                return Signature;
                //return BitConverter
                //    .ToString(hash)
                //    .Replace("-", "")
                //    .ToLowerInvariant();
            }
        }

    }

    public class MemoryPostedFile : HttpPostedFileBase
    {
        private readonly byte[] fileBytes;

        public MemoryPostedFile(byte[] fileBytes, string fileName = null)
        {
            this.fileBytes = fileBytes;
            this.FileName = fileName;
            this.InputStream = new MemoryStream(fileBytes);
        }

        public override int ContentLength => fileBytes.Length;

        public override string FileName { get; }

        public override Stream InputStream { get; }
    }
    class MemoryFile : HttpPostedFileBase
    {
        Stream stream;
        string contentType;
        string fileName;

        public MemoryFile(Stream stream, string contentType, string fileName)
        {
            this.stream = stream;
            this.contentType = contentType;
            this.fileName = fileName;
        }

        public override int ContentLength
        {
            get { return (int)stream.Length; }
        }

        public override string ContentType
        {
            get { return contentType; }
        }

        public override string FileName
        {
            get { return fileName; }
        }

        public override Stream InputStream
        {
            get { return stream; }
        }

        public override void SaveAs(string filename)
        {
            using (var file = File.Open(filename, FileMode.CreateNew))
                stream.CopyTo(file);
        }
    }
    //public static class BitmapExtension
    //{
    //    public static byte[] BitmapToByteArray(this Bitmap bitmap)
    //    {
    //        using (MemoryStream ms = new MemoryStream())
    //        {
    //            bitmap.Save(ms, ImageFormat.Png);
    //            return ms.ToArray();
    //        }
    //    }
    //}

}
