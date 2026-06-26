using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.AccountReceivable
{
    class clsOtherAdjustment
    {
        public bool Init(System.Web.UI.Page objPage)
        {
            try
            {
                string strScript = string.Empty;
                string companyID = objPage.Request.QueryString["CompanyID"];
                clsClientScript objPageClient = new clsClientScript(objPage);
                #region PrintCreditDebit
                objPageClient.CsName = "f_printCreditDebit";
                objPageClient.IsOverride = "Y";
                strScript = @"  function f_printCreditDebit() {
            var currid = gridManager2.GetSelectRowKeyValue();
            var row = gridManager2.GetSelectedRow();

            var RecordStatus = row.get_cellByColumnKey(""RecordStatus"".toLowerCase()).get_value();
            var DocumentAmt = row.get_cellByColumnKey(""DocumentAmt"".toLowerCase()).get_value();
                var TaxInvoice = row.get_cellByColumnKey(""TaxInvoice"".toLowerCase()).get_value().toLowerCase();

                if (currid != null)
                {
                    if (DocumentAmt < 0)
                    {
                        result = currid;
                        if (TaxInvoice == ""y"")
                            sysf_opensubonewin(""../Payable/PayablePrint.aspx?"" + encodeURI(""ReportName=AR_ARAdjustmentDN_WKD&printtype=BCDN&lstno=&companyid={0}&AdjustmentID="" + currid), 1000, 720, ""yes"");
                        else
                            sysf_opensubonewin(""../Payable/PayablePrint.aspx?"" + encodeURI(""ReportName=AR_ARAdjustmentDM_WKD&printtype=BCDN&lstno=&companyid={1}&AdjustmentID="" + currid), 1000, 720, ""yes"");
                    }
                    else
                    {
                        if (TaxInvoice == ""y"")
                            sysf_opensubtwowin(""../Payable/PayablePrint.aspx?"" + encodeURI(""ReportName=AR_ARAdjustmentCN_WKD&printtype=BCDN&lstno=&companyid={2}&AdjustmentID="" + currid), 1000, 720, ""yes"");
                        else
                            sysf_opensubtwowin(""../Payable/PayablePrint.aspx?"" + encodeURI(""ReportName=AR_ARAdjustmentCM_WKD&printtype=BCDN&lstno=&companyid={3}&AdjustmentID="" + currid), 1000, 720, ""yes"");
                    }
                }
            }
                ";
                objPageClient.Script = strScript;
                objPageClient.FormatObject = new string[]
                   {
                        companyID,companyID,companyID,companyID
                   };
                objPageClient.RegisterStartupScript();
                #endregion

                return true;
            }
            catch (Exception Ex)
            {
                return false;
            }
        }
    }
}
