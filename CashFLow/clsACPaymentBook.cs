using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.CashFlow
{
    class clsACPaymentBook
    {
        public bool Init(IFCA.Web.UI.Page objPage, string bseno)
        {
            try
            {
                string strScript = string.Empty;
                clsClientScript objPageClient = new clsClientScript(objPage);

                #region f_PrintPVDormant_WKD
                objPageClient.CsName = "f_PrintPVDormant_WKD";
                objPageClient.IsOverride = "N";
                strScript = @" function f_PrintPVDormant_WKD() 
                               {

                                var row = gridManager2.GetSelectedRow();
                                if (row == null) {
                                   MessageCollection.Tip =""{0}"";
                                   MessageShow(MessageCollection);
                                   return false;
                                }

                                var CBPaymentID = gridManager2.GetValueByName(row, ""CBPaymentID"");

                                sysf_opensubtwowin(""ACPaymentListPrint.aspx?companyid=""+document.getElementById(""ctl00_RightSearch_CompanyID"").value+""&ReportName=CB_PVWithoutCheque_Dormant_WKD&RefTable=CB_Payment&whereT=""+CBPaymentID,1000,720,""yes"");        
                            }
                    ";
                objPageClient.Script = strScript;
                objPageClient.FormatObject = new string[] { Strings.GetString("MustSelectPayment") };
                objPageClient.RegisterStartupScript();
                #endregion

                #region f_CustomBeforeMenu
                objPageClient.CsName = "f_CustomBeforeMenu";
                objPageClient.IsOverride = "Y";
                strScript = @" function f_CustomBeforeMenu(btn, row) 
                               {
                                var thisRecordStatus = """";
                                if (row != null) {
                                thisRecordStatus = gridManager2.GetValueByName(row, ""RecordStatus"");
                                }

                                if (btn == ""PrintHDA"" && row != null) {
                                var hda = gridManager2.GetValueByName(row, ""HDAReferenceNo"") == null ? """" : gridManager2.GetValueByName(row, ""HDAReferenceNo"");

                                var rs = gridManager2.GetValueByName(row, ""RecordStatus"");
                                if (hda != null && hda != """" && rs.toLowerCase() != ""voided"")
                                    return 0;
                                else return 1;
                                }
                                else if (btn == ""PaymentProofList"")
                                {
                                    return 0;
                                }
                                else if (btn == ""PrintRA"")
                                {
                                    return 0;
                                }
                                else if ((btn == ""PrintPVDormant_WKD"" && thisRecordStatus == ""Verified"") || (btn == ""PrintPVDormant_WKD"" && thisRecordStatus == ""Active"")
                                        || (btn == ""PrintPC_WKD"" && thisRecordStatus == ""Verified"") || (btn == ""PrintPC_WKD"" && thisRecordStatus == ""Active"")
                                        || (btn == ""PrintPV_WKD"" && thisRecordStatus == ""Verified"") || (btn == ""PrintPV_WKD"" && thisRecordStatus == ""Active"")
                                        || (btn == ""PrintGrpPV_WKD"" && thisRecordStatus == ""Verified"") || (btn == ""PrintGrpPV_WKD"" && thisRecordStatus == ""Active""))

                                {
                                    return 0;
                                }
                                else return -1;
                            }
                    ";
                objPageClient.Script = strScript;
                objPageClient.FormatObject = new string[] { };
                objPageClient.RegisterStartupScript();
                #endregion

                #region f_PrintCheque
                objPageClient.CsName = "f_PrintCheque";
                objPageClient.IsOverride = "Y";
                strScript = @"function f_PrintCheque() 
                {
                    var CBPaymentID = """";
                    var element = gridManager2.GetElements()[0];
                    if (element == undefined) return;
                    var grid = gridManager2.GetGrid(element.Grid);
                    var rows = gridManager2.GetCheckedRows();
                    var len = rows.length;
                    for (var i = 0; i < len; i++)
                    {

                        var row = rows[i];
                        if (CBPaymentID == """")
                            CBPaymentID = gridManager2.GetValueByName(row, ""CBPaymentID"");
                        else
                            CBPaymentID = CBPaymentID + "","" + gridManager2.GetValueByName(row, ""CBPaymentID"");
                    }
                    if (CBPaymentID == """")
                    {
                        MessageCollection.Tip = ""{0}!"";
                        MessageShow(MessageCollection);
                        return false;
                    }

                    var companyid = document.getElementById(""ctl00_RightSearch_CompanyID"").value;
                    sysf_opensubtwowin(""ACPaymentListPrint.aspx?companyid="" + document.getElementById(""ctl00_RightSearch_CompanyID"").value + ""&ReportName=CB_PaymentVoucherSummaryCheque_WKD&RefTable=CB_Payment&RefrecordID="" + CBPaymentID, 1000, 720, ""yes"");
                }";
                objPageClient.Script = strScript;
                objPageClient.FormatObject = new string[] { Strings.GetString("MustSelectPayment") };
                objPageClient.RegisterStartupScript();
                #endregion

                #region f_PrintPC_WKD
                objPageClient.CsName = "f_PrintPC_WKD";
                objPageClient.IsOverride = "N";
                strScript = @" function f_PrintPC_WKD() 
                               {
                                var CBPaymentID = """";
                                var element = gridManager2.GetElements()[0];
                                if (element == undefined) return;
                                var rows = gridManager2.GetCheckedRows();
                                var len = rows.length;
                                var row;

                                for (var i = 0; i < len; i++)
                                {
                                    row = rows[i];
                    
                                    if (CBPaymentID == """")
                                        CBPaymentID = gridManager2.GetValueByName(row, ""CBPaymentID"");
                                    else
                                        CBPaymentID = CBPaymentID + "","" + gridManager2.GetValueByName(row, ""CBPaymentID"");
                                }
                                if (CBPaymentID == """")
                                {
                                    MessageCollection.Tip = ""{0}!"";
                                    MessageShow(MessageCollection);
                                    return false;
                                }

                                sysf_opensubtwowin(""ACPaymentListPrint.aspx?companyid=""+document.getElementById(""ctl00_RightSearch_CompanyID"").value+""&ReportName=CB_PVWithoutCheque_PettyCash_WKD&RefTable=CB_Payment&whereT=""+CBPaymentID,1000,720,""yes"");        
                            }
                    ";
                objPageClient.Script = strScript;
                objPageClient.FormatObject = new string[] { Strings.GetString("MustSelectPayment") };
                objPageClient.RegisterStartupScript();
                #endregion

                #region f_PrintWC
                objPageClient.CsName = "f_PrintWC";
                objPageClient.IsOverride = "Y";
                strScript = @"function f_PrintWC() 
                {
                    var row = gridManager2.GetSelectedRow();
                                if (row == null) {
                                   MessageCollection.Tip =""{0}"";
                                   MessageShow(MessageCollection);
                                   return false;
                                }

                                var CBPaymentID = gridManager2.GetValueByName(row, ""CBPaymentID"");

                    var companyid = document.getElementById(""ctl00_RightSearch_CompanyID"").value;
                    sysf_opensubtwowin(""ACPaymentListPrint.aspx?companyid=""+document.getElementById(""ctl00_RightSearch_CompanyID"").value+""&ReportName=CB_PVWithoutCheque_WKD_2&RefTable=CB_Payment&whereT=""+CBPaymentID,1000,720,""yes"");        
                    }";
                objPageClient.Script = strScript;
                objPageClient.FormatObject = new string[] { Strings.GetString("MustSelectPayment") };
                objPageClient.RegisterStartupScript();
                #endregion

                #region  WKD-36  
                objPageClient.CsName = "f_PrintPV_WKD";
                objPageClient.IsOverride = "Y";
                strScript = @"function f_PrintPV_WKD() 
                                        { 
                                            var CBPaymentID = """";
                                            var element = gridManager2.GetElements()[0];
                                            if (element == undefined) return;

                                            var grid = gridManager2.GetGrid(element.Grid);
                                            //var len = objTable.length;

                                            var rows = gridManager2.GetCheckedRows();
                                            var len = rows.length;
                                            var row;

                                            for (var i = 0; i < len; i++) {
                                                //row = grid.Rows.getRow(i-1);
                                                row = rows[i];
                                                //if (objTable.Rows[i].cells[1].childNodes[0].childNodes[0].checked)
                                                //{
                                                if (CBPaymentID == """")
                                                    CBPaymentID = gridManager2.GetValueByName(row, ""CBPaymentID"");
                                                else
                                                    CBPaymentID = CBPaymentID + "","" + gridManager2.GetValueByName(row, ""CBPaymentID"");
                                                //}
                                            }
                                            if (CBPaymentID == """") {
                                                MessageCollection.Tip =""Please Select A Payment!"";
                                                MessageShow(MessageCollection);
                                                return false;
                                            }
                                               var companyid = document.getElementById(""ctl00_RightSearch_CompanyID"").value;
                                               sysf_opensubtwowin(""ACPaymentListPrint.aspx?companyid=""+companyid+""&ReportName=CB_PVWithoutCheque_WKD&RefTable=CB_Payment&RefrecordID="" + CBPaymentID, 1000, 720, ""yes"")

                                         }   ";
                objPageClient.Script = strScript;
                objPageClient.FormatObject = new string[] { };
                objPageClient.RegisterStartupScript();
                #endregion

                #region  WKD-37  
                objPageClient.CsName = "f_PrintGrpPV_WKD";
                objPageClient.IsOverride = "Y";
                strScript = @"function f_PrintGrpPV_WKD() 
                                        { 
                                            var CBPaymentID = """";
                                            var element = gridManager2.GetElements()[0];
                                            if (element == undefined) return;

                                            var grid = gridManager2.GetGrid(element.Grid);
                                            //var len = objTable.length;

                                            var rows = gridManager2.GetCheckedRows();
                                            var len = rows.length;
                                            var row;

                                            for (var i = 0; i < len; i++) {
                                                //row = grid.Rows.getRow(i-1);
                                                row = rows[i];
                                                //if (objTable.Rows[i].cells[1].childNodes[0].childNodes[0].checked)
                                                //{
                                                if (CBPaymentID == """")
                                                    CBPaymentID = gridManager2.GetValueByName(row, ""CBPaymentID"");
                                                else
                                                    CBPaymentID = CBPaymentID + "","" + gridManager2.GetValueByName(row, ""CBPaymentID"");
                                                //}
                                            }
                                            if (CBPaymentID == """") {
                                                MessageCollection.Tip =""Please Select A Payment!"";
                                                MessageShow(MessageCollection);
                                                return false;
                                            }
                                               var companyid = document.getElementById(""ctl00_RightSearch_CompanyID"").value;
                                               sysf_opensubtwowin(""ACPaymentListPrint.aspx?companyid=""+companyid+""&ReportName=CB_PVWithoutCheque_Group_WKD&RefTable=CB_Payment&RefrecordID="" + CBPaymentID, 1000, 720, ""yes"")

                                         }   ";
                objPageClient.Script = strScript;
                objPageClient.FormatObject = new string[] { };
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
