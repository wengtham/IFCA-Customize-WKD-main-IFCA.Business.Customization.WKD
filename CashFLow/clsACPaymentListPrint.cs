using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.UI;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.CashFlow
{
    class clsACPaymentListPrint
    {
        public string ReportParameter(System.Web.UI.Page objPage, IList<ReportParameter> objParameters, string objRptName)
        {
            string strNewRptName = objRptName;
            try
            {
                switch (objRptName.ToUpper())
                {
                    //WKD-56
                    case "AR_DELIVERYORDER_WKD":
                        clsReportFunction.RemoveReportParameter(objParameters, "AsAtDate");
                        clsReportFunction.RemoveReportParameter(objParameters, "QueryCriteria");
                        //clsReportFunction.RemoveReportParameter(objParameters, "CompanyName");
                        //clsReportFunction.RemoveReportParameter(objParameters, "ReportTitle");
                        //clsReportFunction.RemoveReportParameter(objParameters, "ExecuteUserID");
                        //clsReportFunction.AddReportParameter(objParameters, "DateFormatString", SysContext.CurrentUICultureInfo.DateTimeFormat.ShortDatePattern);
                        //clsReportFunction.AddReportParameter(objParameters, "Language", IFCA.Framework.UI.SysContext.CurrentLanguage);
                        //clsReportFunction.AddReportParameter(objParameters, "CompanyID", objPage.Request.QueryString["companyid"].ToString());
                        clsReportFunction.AddReportParameter(objParameters, "BillID", objPage.Request.QueryString["BillID"].ToString());


                        break;
                    default:
                        break;
                };
            }
            catch
            {
            }

            return strNewRptName;
        }
    }
}
