using IFCA.Business.Customization.WKD.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.PSFinance
{
    class clsLoanApply
    {
        public bool Init(IFCA.Web.UI.Page objPage)
        {
            try
            {
                if (objPage != null)
                {
                    clsClientScript objPageClient = new clsClientScript(objPage);
                    #region  WKD-130 print renotice billing
                    objPageClient.CsName = "f_Print";
                    objPageClient.IsOverride = "N";
                    string strScript = @"function f_Print() //打印
                                    {
                                        var row = gridManager2.GetSelectedRow();
                                        var sFilter = 'SaleLoanID in (' + gridManager2.GetValueByName(row, 'SaleLoanID') + ')';
                                        //sFilter = sFilter+' and FinancierID = ''+gridManager2.GetValueByName(row,'FinancierID')+''';
                                        if (sFilter.length != 0)
                                            {
                                               
                                                LetterPrinterWindow = sysf_opensubonewin('../Common/LetterTemplateSel.aspx?TypeID=9010&IsMergeDoc=true&WherePhrase=' + encodeURIComponent(JSEnc(sFilter)), '800', '400', 'yes');
                                            }
                                            else
                                            {
                                                LetterPrinterWindow = sysf_opensubonewin('9010', '800', '400', 'yes');
                                            }
                                            var sPath = '9010';
                                            if (sPath.indexOf('SmartClient') != -1)
                                                theTimeout = setTimeout('CloseLetterPrinterWindow()', 15000);
                                        }
                                        ";
                    objPageClient.Script = strScript;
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
