using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.AccountReceivable
{
    class clsOtherBillList
    {
        public bool Init(IFCA.Web.UI.Page objPage)
        {
            try
            {
                string strScript = string.Empty;
                string companyID = objPage.Request.QueryString["CompanyID"];
                clsClientScript objPageClient = new clsClientScript(objPage);
                #region WKD-10
                objPageClient.CsName = "f_Printview";
                objPageClient.IsOverride = "Y";
                strScript = @" function f_Printview() {

            var SelectedItems = f_getSelectRowId(""NormalInvoice"");

            if (SelectedItems == null || SelectedItems == """")
                {
                    alert('{1}');
                }
                else
                {
                    sysf_opensubtwowin(""../CashFlow/ACPaymentListPrint.aspx?companyid={0}&ReportName=AR_DebtorInvoice_WKD&BillID="" + SelectedItems, 1000, 720, ""yes"");
                }
            }
                ";
                objPageClient.Script = strScript;
                 objPageClient.FormatObject = new string[]
                    {
                        companyID, Strings.GetString("S1044")
                    };
                objPageClient.RegisterStartupScript();
                #endregion

                #region WKD-11-PrintTaxInvoice
                objPageClient.CsName = "f_PrintTaxInvoice";
                objPageClient.IsOverride = "Y";
                strScript = @" function f_PrintTaxInvoice() {
            var SelectedItems = f_getSelectRowId(""TaxInvoice"");

            if (SelectedItems == null || SelectedItems == """")
                {
                    alert(""Please Select A Record !"");
                }
                else
                {
                    sysf_opensubtwowin(""../CashFlow/ACPaymentListPrint.aspx?companyid={0}&ReportName=AR_DebtorTaxInvoice_WKD&BillID="" + SelectedItems, 1000, 720, ""yes"");
                }
            }
                ";
                objPageClient.Script = strScript;
                objPageClient.FormatObject = new string[]
                   {
                        companyID
                   };
                objPageClient.RegisterStartupScript();
                #endregion

                #region WKD -56 PrintDO
                objPageClient.CsName = "f_PrintDO_WKD";
                objPageClient.IsOverride = "N";
                strScript = @"function f_PrintDO_WKD(){     
                                   var SelectedItems = f_getSelectRowId(""NormalInvoice"");

            if (SelectedItems == null || SelectedItems == """")
                {
                    alert('{1}');
                }
                else
                {
                    sysf_opensubtwowin(""../CashFlow/ACPaymentListPrint.aspx?companyid={0}&ReportName=AR_DeliveryOrder_WKD&BillID="" + SelectedItems, 1000, 720, ""yes"");
                }
            }
                ";
                objPageClient.Script = strScript;
                objPageClient.FormatObject = new string[]
                   {
                        companyID, Strings.GetString("S1044")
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
