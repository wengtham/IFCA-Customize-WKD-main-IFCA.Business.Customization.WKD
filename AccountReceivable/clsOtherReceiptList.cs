using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.AccountReceivable
{
    class clsOtherReceiptList
    {
        public bool Init(System.Web.UI.Page objPage)
        {
            try
            {
                if (objPage != null)
                {
                    string strScript = string.Empty;
                    string companyID = objPage.Request.QueryString["CompanyID"];
                    clsClientScript objPageClient = new clsClientScript(objPage);
                    #region WKD -12
                    objPageClient.CsName = "f_Preview";
                    objPageClient.IsOverride = "N";
                    strScript = @"function f_Preview(){                                        
                                        if (f_getSelectRowId()==null||f_getSelectRowId()==""""){
                                            alert('{1}');
                                        }
                                        else{
                                            var sFilter=""CBReceiptID in (""+f_getSelectRowId()+"")"";
                                            sysf_opensubtwowin(""../CashFlow/ACPaymentListPrint.aspx?companyid={0}&lstNo=Ac.Receipt&listID=SysList1&ReportName=CBReceiptVoucher_WKD&RefTable=CB_Receipt&RefRecordID=""+gridManager2.GetSelectRowKeyValue()+""&whereT=""+encodeURIComponent(JSEnc(sFilter)), 1000, 720, ""yes"");
                                        }
                                         }";
                    objPageClient.Script = strScript;
                    objPageClient.FormatObject = new string[]
                    {
                        companyID, Strings.GetString("S1044")
                    };
                    objPageClient.RegisterStartupScript();
                    #endregion
                }
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
    }
}
