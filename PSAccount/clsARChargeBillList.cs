using IFCA.Business.Customization.WKD.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.PSAccount
{
    class clsARChargeBillList
    {
        public bool Init(IFCA.Web.UI.Page objPage)
        {
            try
            {
                if (objPage != null)
                {
                    clsClientScript objPageClient = new clsClientScript(objPage);

                    string strScript = "";

                    #region Overwrite f_PrintBilling SW-8965
                    objPageClient.CsName = "f_PrintBilling";
                    objPageClient.IsOverride = "Y";
                    strScript = @"function()
                                {

                                selectedRows = gridManager2.GetCheckedOnlyRows();
                                if(selectedRows.length>0)
                                {
                                    var results1="""";
                                    var results2="""";
                                    //alert(""1"");
                                    for (var i = 0; i < selectedRows.length; i++)
                                    {
                                            if (gridManager2.GetValueByName(selectedRows[i], ""BankPayAmt"") > 0.00 ) 
                                            {
                                                if (results1 == """") {
                                                    results1 = ""'"" + gridManager2.GetValueByName(selectedRows[i], ""BillID"") + ""'"";
                                                } else {
                                                    results1 = results1 + "",'"" + gridManager2.GetValueByName(selectedRows[i], ""BillID"") + ""'"";
                                                }
                                             }
                                            if (gridManager2.GetValueByName(selectedRows[i], ""CustomerPayAmt"") > 0.00 ) 
                                            {
                                                if (results2 == """") {
                                                    results2 = ""'""+gridManager2.GetValueByName(selectedRows[i],""BillID"")+""'"";
                                                } else {
                                                    results2 = results2 + "",'""+ gridManager2.GetValueByName(selectedRows[i],""BillID"")+""'"";
                                                }
                                             }
                                        }
                                        
                                        results1 = results1.replace(/,'null',|'null'/g,'');
                                        if(results1.length != 0 && results1.length != 1)
                                        {
                                            results1 = results1.replace(/'/g,""""); 
                                        }
                                        if(results1.indexOf("","") == 0)
                                            results1 = results1.substring(1,results1.length);
                                        param = results1 + ""|"" + results2;                    
                                        if (results1!="""" && results2!="""")
                                        {
                                             sysf_opensubonewin(""LetterTemplateSelect.aspx?LetterStrs=9008,9009"",400,300,""no"");
                                        }
                                        else if (results1!="""" && results2=="""")
                                        {
                                             sysf_opensubonewin(""LetterTemplateSelect.aspx?LetterStrs=9008"",400,300,""no"");
                                        }
                                        else if (results1=="""" && results2!="""")
                                        {
                                             sysf_opensubonewin(""LetterTemplateSelect.aspx?LetterStrs=9009"",400,300,""no"");                        
                                        }
                                }
                                else
                                {
                                    if (PrintFiler==""1=1"")
                                    {
                                        alert(""Please define search criteria."");
                                    }
                                    else
                                    {   
                                        var currentKey =gridManager2.GetSelectRowKeyValue(0); 
                                        if(currentKey!=null&&currentKey!="""")
                                        {
                                            //var filter=GetFilter(CustomeFilter);
                                            var filter=PrintFiler;
                                            PageMethods.select(filter,function (result) {
                                                param="""";
                                                sysf_opensubonewin(""LetterTemplateSelect.aspx?LetterStrs="" +result,400,300,""no"");
                                           });
                                        }
                                        else
                                        {
                                            alert('<%=Strings.GetString(""S109421"")%>');
                                        }
                                    }
                                }
                                }";
                    objPageClient.Script = strScript;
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
