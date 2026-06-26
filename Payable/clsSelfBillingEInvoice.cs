using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.Payable
{
    class clsSelfBillingEInvoice
    {
        public bool Init(IFCA.Web.UI.Page objPage)
        {
            try
            {
                if (objPage != null)
                {
                    clsClientScript objPageClient = new clsClientScript(objPage);
                    #region  WKD-127 
                    objPageClient.CsName = "f_PrintEInvoiceRpt";
                    objPageClient.IsOverride = "Y";
                    string strScript = @"function f_PrintEInvoiceRpt(result) {
                                            if (result == ""1"") {
                                                alert(""This Company is not enable E-Invoice!"");
                                                    return;
                                                }
                                                else if (result == ""2"")
                                                {
                                                    alert(""Transaction created is not between the company E-Invoice Start Date and End Date!"")
                                                    return;
                                                }


                                                var isPrintDraft = ""N"";

                                                if (selectids != """")
                                                {
                                                    sysf_opensubtwowin(""PayablePrint.aspx?"" + encodeURI(""ReportName=AP_SelfBillingEInvoice_WKD&printtype=EInvoice&lstno=&companyid="" + companyID + ""&APJournalIDs="" + selectids + ""&guids="" + generateGuid() + ""&isPrintDraft="" + isPrintDraft), 1000, 720, ""yes"");
                                                }
                                                else
                                                {
                                                    alert(""{0}"");
                                                    return false;
                                                }
                                            } ";
                    
                    objPageClient.Script = strScript;
                    objPageClient.FormatObject = new string[]
                    {
                      Strings.GetString("S1044")
                    };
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
