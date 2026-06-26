using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.CashFlow
{
    class clsACOtherReceipt
    {
        public bool Init(IFCA.Web.UI.Page objPage)
        {
            try
            {
                if (objPage != null)
                {
                    clsClientScript objPageClient = new clsClientScript(objPage);
                    #region  WKD-6  
                    objPageClient.CsName = "f_PrintOfficialReceipt";
                    string strScript = @"function f_PrintOfficialReceipt() 
                                        { 

                                            if( f_getSelectRowId()==null||f_getSelectRowId()=="""")
                                            {
                                                alert(""{0}"");
                                             }
                                            else
                                               {
                                                    var sFilter = ""CBReceiptID in ("" + f_getSelectRowId() + "")"";
                                                    sysf_opensubtwowin(""ACPaymentListPrint.aspx?companyid="" + companyID + ""&lstNo=Ac.Receipt&listID=SysList1&ReportName=CBReceiptVoucher_WKD&RefTable=CB_Receipt&RefRecordID="" + gridManager2.GetSelectRowKeyValue() + ""&whereT="" + encodeURIComponent(JSEnc(sFilter)), 1000, 720, ""yes"");
                                                }
                                         }   ";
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
