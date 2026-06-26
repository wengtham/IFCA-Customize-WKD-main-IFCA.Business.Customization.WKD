using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.BL;
using IFCA.Framework.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.Payable
{
    class clsDebitNoteList
    {
        public bool Init(IFCA.Web.UI.Page objPage)
        {
            try
            {
                if (objPage != null)

                {
                    string strScript = string.Empty;
                    string adjustType = objPage.Request.QueryString["Name"];
                    string companyId = objPage.Request.QueryString["companyID"];
                    //string reportName = objPage.Request.QueryString["strReportname"];
                    string reportName = (objPage.Request.QueryString["strReportname"] == null ? "" : objPage.Request.QueryString["strReportname"]);
                    string pType = "";

                    if (adjustType == "Bosom" || adjustType == "OnBehalfDN" || adjustType == "Exterior")
                    {
                        pType = "DN";
                        reportName = "AP_APJournalVoucherPrintDN_WKD";
                    }
                    clsClientScript objPageClient = new clsClientScript(objPage);
                    #region WKD-8/WKD-9

                    strScript = @"function f_print() {
                                var selectids = gridManager2.GetSelectedRowIds();
                                var userid = ""{1}"";
                                var language = ""{2}"";
                                var AdjustType = ""{3}"";
                                var PType;
                                var reportname = document.getElementById(""ctl00_ListContent_strReportname"").value;
                                if(reportname == ""AP_APJournalVoucherPrintCN"")
                                    reportname = ""AP_APJournalVoucherPrintCN_WKD"";

                                if (AdjustType == ""Bosom"" || AdjustType == ""OnBehalfDN"" || AdjustType == ""Exterior"")
                                {
                                    PType = ""DN"";
                                    reportname = ""AP_APJournalVoucherPrintDN_WKD"";
                                }
                                else PType = ""CN"";

                                if (selectids != """")
                                {
                                    var companyid = {5};
                                    sysf_opensubtwowin(""PayablePrint.aspx?ReportName="" + reportname + ""&printtype="" + PType + ""&companyid="" + companyid + ""&APJournalIDs="" + selectids + ""&guids="" + generateGuid(), 1000, 720, ""yes"");
                                }
                                else
                                {
                                    alert('<%=APCommonService.GetString(""{0}"") %>');
                                    return false;
                                }
                            } ";
                    objPageClient.Script = strScript;
                    objPageClient.FormatObject = new string[] { Strings.GetString("S1044"), SysContext.CurrentUserId, SysContext.CurrentLanguage, adjustType, reportName, companyId };
                    objPageClient.RegisterStartupScript();
                    #endregion
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}