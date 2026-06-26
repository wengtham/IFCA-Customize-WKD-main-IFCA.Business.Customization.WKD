using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

//https://www.newtonsoft.com/json/help/html/JObjectProperties.htm
namespace IFCA.Business.Customization.WKD.Common
{
    public static class clsJSONParam
    {
        public static JObject DeserializeJSONParam(string strJSONParam)
        {
            JObject jObj = JsonConvert.DeserializeObject(strJSONParam) as JObject;
            return jObj;
        }
        public static string SerializeJSONParam(object objValue)
        {
            return JsonConvert.SerializeObject(objValue);
        }
        public static object GetParamValue(string strJSONParam, string strName)
        {
            object objResult = null;
            try
            {
                JObject jObj = DeserializeJSONParam(strJSONParam);
                if (jObj != null)
                {
                    foreach (JProperty Property in jObj.Properties())
                    {
                        if (Property.Name.ToUpper() == strName.ToUpper())
                        {
                            objResult = Property.Value;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return objResult;
        }
        public static object GetParamValue(JObject jObj, string strName)
        {
            object objResult = null;
            try
            {
                if (jObj != null)
                {
                    foreach (JProperty Property in jObj.Properties())
                    {
                        if (Property.Name == strName)
                        {
                            objResult = Property.Value;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return objResult;
        }

        public static JObject AddParamValue(JObject jObj, object objAdd)
        {
            jObj.Add(objAdd);
            return jObj;
        }
        public static string AddParamValue(string strJSONParam, object objAdd)
        {
            JObject jObj;
            if (!String.IsNullOrEmpty(strJSONParam))
            {
                jObj = JsonConvert.DeserializeObject(strJSONParam) as JObject;
            }
            else
            {
                jObj = new JObject();
            }

            jObj.Add(objAdd);
            return JsonConvert.SerializeObject(jObj);
        }
    }
}
