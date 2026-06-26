#region Reference Library

using IFCA.Framework.BL;
using IFCA.Framework.UI;
using IFCA.Framework.UI.Controls;
using IFCA.Framework.Utility.DataAccess;
using Infragistics.WebUI;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

#endregion

namespace IFCA.Business.Customization.WKD.Common
{
    public static class clsReportFunction
    {
        #region Function for Report Parameter List

        /// <summary>
        /// For Remove report parameters from Report Parameter List
        /// </summary>
        /// <param name="objReportParameters">Current Parameter List</param>
        /// <param name="objRemoveParam">Paramter to remove</param>
        public static void RemoveReportParameter(IList<ReportParameter> objReportParameters, string objFindParam)
        {
            foreach (ReportParameter findRP in objReportParameters)
            {
                if (string.Compare(findRP.Name.ToString(), objFindParam, true) == 0)
                {
                    objReportParameters.Remove(findRP);
                    break;
                }
            }
        }

        /// <summary>
        /// For Get report parameters from Report Parameter List
        /// </summary>
        /// <param name="objReportParameters">Current Parameter List</param>
        /// <param name="objFindParam">Parameter to find</param>
        /// <returns>Parameter value</returns>
        public static string GetReportParameterValue(IList<ReportParameter> objReportParameters, string objFindParam)
        {
            string strReturn = string.Empty;
            foreach (ReportParameter findRP in objReportParameters)
            {
                if (string.Compare(findRP.Name.ToString(), objFindParam, true) == 0)
                {
                    strReturn = findRP.Values[0];
                    break;
                }
            }
            return strReturn;
        }

        /// <summary>
        /// For Update report parameters value
        /// </summary>
        /// <param name="objReportParameters">Current Parameter List</param>
        /// <param name="objFindParam">Parameter to find</param>
        /// <param name="objUpdateValue">Value to be update</param>
        public static void SetReportParameterValue(IList<ReportParameter> objReportParameters, string objFindParam, string objParamValue)
        {
            foreach (ReportParameter findRP in objReportParameters)
            {
                if (string.Compare(findRP.Name.ToString(), objFindParam, true) == 0)
                {
                    findRP.Values[0] = objParamValue;
                    break;
                }
            }
        }

        /// <summary>
        /// Check for the report parameter already exists or not
        /// </summary>
        /// <param name="objReportParameters">Current Parameter List</param>
        /// <param name="objFindParam">Parameter to find</param>
        /// <returns></returns>
        public static bool FindReportParameter(IList<ReportParameter> objReportParameters, string objFindParam)
        {
            bool isFound = false;
            foreach (ReportParameter findRP in objReportParameters)
            {
                if (string.Compare(findRP.Name.ToString(), objFindParam, true) == 0)
                {
                    isFound = true;
                    break;
                }
            }
            return isFound;
        }

        /// <summary>
        /// For add new report parameter will check is exists or not
        /// </summary>
        /// <param name="objReportParameters">Current Parameter List</param>
        /// <param name="objFindParam">New Parameter Name</param>
        /// <param name="objAddValue">New Parameter Value</param>
        public static void AddReportParameter(IList<ReportParameter> objReportParameters, string objFindParam, string objParamValue)
        {
            if (FindReportParameter(objReportParameters, objFindParam))
            {
                SetReportParameterValue(objReportParameters, objFindParam, objParamValue);
            }
            else
            {
                objReportParameters.Add(new ReportParameter(objFindParam, objParamValue));
            }
        }

        /// <summary>
        /// For append report parameters value
        /// </summary>
        /// <param name="objReportParameters">Current Parameter List</param>
        /// <param name="objFindParam">Parameter to find</param>
        /// <param name="objAppendValue">Value to be append</param>
        public static void AppendReportParameterValue(IList<ReportParameter> objReportParameters, string objFindParam, string objParamValue)
        {
            foreach (ReportParameter findRP in objReportParameters)
            {
                if (string.Compare(findRP.Name.ToString(), objFindParam, true) == 0)
                {
                    findRP.Values[0] = findRP.Values[0] + objParamValue;
                    break;
                }
            }
        }

        /// <summary>
        /// For change parameter name from Report Parameter List
        /// </summary>
        /// <param name="objReportParameters">Current Parameter List</param>
        /// <param name="objFindParam">Parameter to find</param>
        /// <param name="objParamName">Parameter name to be replace</param>
        public static void SetReportParameterName(IList<ReportParameter> objReportParameters, string objFindParam, string objParamName)
        {
            foreach (ReportParameter findRP in objReportParameters)
            {
                if (string.Compare(findRP.Name.ToString(), objFindParam, true) == 0)
                {
                    findRP.Name = objParamName;
                    break;
                }
            }
        }

        #endregion

        #region Function for Add Company Information

        /// <summary>
        /// For add company information to Report Parameter List
        /// Return value of SELECT TOP 1 * FROM dbo.View_CF_Company Where CompanyId={0} AND RecordStatus='Active'
        /// </summary>
        /// <param name="objReportParameters">Current Parameter List</param>
        /// <param name="strCompanyId">CompanyId</param>
        /// <param name="strParamName">Parameter Field Name</param>
        /// <param name="strColumnName">AccountNo,CompanyName</param>
        /// <param name="strDisplayFormat">{0}-{1}</param>
        public static void AddCompanyInfo(IList<ReportParameter> objReportParameters, string strCompanyId, string strParamName, string strColumnName, string strDisplayFormat)
        {
            string[] strArrColumnName = strColumnName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            string strDisplayValue = string.Empty;

            if (!string.IsNullOrEmpty(strCompanyId))
            {
                DataTable objReader = DataAccessHelper.ExecuteDataTable(string.Format("SELECT * FROM dbo.View_CF_Company Where CompanyId={0} AND RecordStatus='Active'", strCompanyId));
                if (objReader != null && objReader.Rows.Count > 0)
                {
                    //Populate value from View_CF_Company
                    for (int i = 0; i <= strArrColumnName.Length - 1; i++)
                    {
                        if (objReader.Rows[0][strArrColumnName[i]] != null)
                        {
                            strArrColumnName[i] = objReader.Rows[0][strArrColumnName[i]].ToString();
                        }
                    }
                    //Format the display value
                    strDisplayValue = string.Format(strDisplayFormat, strArrColumnName);
                }

                //Add into report parameters
                if (!string.IsNullOrEmpty(strDisplayValue))
                {
                    AddReportParameter(objReportParameters, strParamName, strDisplayValue);
                }
            }
        }

        #endregion
    }
}
