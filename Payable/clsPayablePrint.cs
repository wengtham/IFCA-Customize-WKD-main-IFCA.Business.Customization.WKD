using IFCA.Business.Customization.WKD.Common;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.Payable
{
    class clsPayablePrint
    {
        public string ReportParameter(System.Web.UI.Page objPage, IList<ReportParameter> objParameters, string objRptName)
        {
            string strNewRptName = objRptName;

            try
            {
                string companyid = objPage.Request.QueryString["companyid"].ToString();

                switch (objRptName.ToUpper())
                {

                    case "AP_SELFBILLINGEINVOICE_WKD":
                        clsReportFunction.RemoveReportParameter(objParameters, "AsAtDate");
                        clsReportFunction.RemoveReportParameter(objParameters, "QueryCriteria");
                        //clsReportFunction.RemoveReportParameter(objParameters, "ExecuteUserID");
                        //clsReportFunction.AddReportParameter(objParameters, "DateFormatString", SysContext.CurrentUICultureInfo.DateTimeFormat.ShortDatePattern);
                        //clsReportFunction.AddReportParameter(objParameters, "Language", IFCA.Framework.UI.SysContext.CurrentLanguage);
                        //clsReportFunction.AddReportParameter(objParameters, "CompanyID", objPage.Request.QueryString["companyid"].ToString());
                        objParameters.Add(new ReportParameter("APJournalID", objPage.Request.QueryString["APJournalIDs"].ToString()));
                        objParameters.Add(new ReportParameter("guids", objPage.Request.QueryString["guids"].ToString()));
                        objParameters.Add(new ReportParameter("isPrintDraft", objPage.Request.QueryString["isPrintDraft"].ToString()));
                        objParameters.Add(new ReportParameter("PrintType", objPage.Request.QueryString["printtype"].ToString()));
                        break;
                    
                }
            }
            catch (Exception ex) { }
            return strNewRptName;
        }
    }
}