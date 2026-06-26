#region Reference Library

using IFCA.Business.Customization.WKD.AccountReceivable;
using IFCA.Business.Customization.WKD.App_Code.LetterService.Printer;
using IFCA.Business.Customization.WKD.CashFlow;
using IFCA.Business.Customization.WKD.Common;
using IFCA.Business.Customization.WKD.Payable;
using IFCA.Business.Customization.WKD.PSAccount;
using IFCA.Business.Customization.WKD.PSFinance;
using IFCA.Business.Customization.WKD.ReportPrint;
using IFCA.Business.Customization.WKD.Systems;
using IFCA.Framework.BL;
using IFCA.Framework.UI;
using IFCA.Framework.UI.Controls;
using IFCA.Framework.Utility.DataAccess;
using Infragistics.WebUI;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

#endregion

namespace IFCA.Business.Customization.WKD
{
    public class Initialize
    {
        public bool Init(IFCA.Web.UI.Page objPage, string strBseNo)
        {
            try
            {
                string strFormName = pf_GetPageName(objPage);

                switch (strFormName.ToUpper())
                {
                    #region WKD-6
                    case "ACOTHERRECEIPT":
                        clsACOtherReceipt objACOtherReceipt = new clsACOtherReceipt();
                        objACOtherReceipt.Init(objPage);
                        break;
                    #endregion
                    #region WKD-52
                    case "SYSORGANIZATION":
                        clsSysOrganization objSysOrganization = new clsSysOrganization();
                        objSysOrganization.Init(objPage);
                        break;
                    #endregion
                    #region WKD-10
                    case "OTHERBILLLIST":
                        clsOtherBillList objOtherBillList = new clsOtherBillList();
                        objOtherBillList.Init(objPage);
                        break;
                    #endregion
                    #region WKD-36
                    case "ACPAYMENTBOOKEDIT":
                        clsACPaymentBookEdit objACPaymentBookEdit = new clsACPaymentBookEdit();
                        objACPaymentBookEdit.Init(objPage, strBseNo);
                        break;
                    #endregion
                    #region WKD-8
                    case "DEBITNOTELIST":
                        clsDebitNoteList objDebitNoteList = new clsDebitNoteList();
                        objDebitNoteList.Init(objPage);
                        break;
                    #endregion
                    #region WKD-7
                    case "ACPAYMENTBOOK":
                        clsACPaymentBook objAcPaymentBook = new clsACPaymentBook();
                        objAcPaymentBook.Init(objPage, "");
                        break;
                    #endregion
                    #region WKD-127
                    case "SELFBILLINGEINVOICE":
                        clsSelfBillingEInvoice objSelfBillingEInvoice = new clsSelfBillingEInvoice();
                        objSelfBillingEInvoice.Init(objPage);
                        break;
                    #endregion
                    #region WKD-130 Print Renotice Billing
                    case "LOANAPPLY":
                        clsLoanApply objLoanApply = new clsLoanApply();
                        objLoanApply.Init(objPage);
                        break;
                    #endregion
                    case "ARCHARGEBILLLIST":
                        clsARChargeBillList objARChargeBillList = new clsARChargeBillList();
                        objARChargeBillList.Init(objPage);
                        break;
                    #region WKD-202
                    case "LOADING":
                        clsLoading objLoading = new clsLoading();
                        objLoading.Init(objPage);
                        break;
                    #endregion

                    default:
                        break;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Init(System.Web.UI.Page objPage, string strBseNo)
        {
            try
            {
                string strFormName = pf_GetPageName(objPage);
                switch (strFormName.ToUpper())
                {
                    #region WKD-61
                    case "OTHERBILLEDIT":
                        clsOtherBillEdit objOtherBillEdit = new clsOtherBillEdit();
                        objOtherBillEdit.Init(objPage);
                        break;
                    #endregion
                    #region WKD-60
                    case "OTHERADJUSTMENTEDIT":
                        clsOtherAdjustmentEdit objOtherAdjustmentEdit = new clsOtherAdjustmentEdit();
                        objOtherAdjustmentEdit.Init(objPage);
                        break;
                    #endregion
                    #region WKD-12
                    case "OTHERRECEIPTLIST":
                        clsOtherReceiptList objOtherReceiptList = new clsOtherReceiptList();
                        objOtherReceiptList.Init(objPage);
                        break;
                    #endregion
                    #region WKD-13
                    case "OTHERADJUSTMENT":
                        clsOtherAdjustment objOtherAdjustment = new clsOtherAdjustment();
                        objOtherAdjustment.Init(objPage);
                        break;
                    #endregion
                    default:
                        break;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool InitIgnorePrinted(IFCA.Web.UI.Page objPage, string strBseNo)
        {
            try
            {
                string strFormName = pf_GetPageName(objPage);
                switch (strFormName.ToUpper())
                {
                    #region WKD-70 To Bypass Printed Document Not allowed to save again issue
                    case "ACPAYMENTBOOKEDIT":
                        return true;
                    #endregion
                    default:
                        break;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }
        public string GetChangeValue(object obj, object objGet)
        {
            string returnvl = string.Empty;
            if (obj != null)
            {
                string getValue = objGet.ToString();
                string convert = obj.ToString();

                switch (getValue.ToUpper())
                {
                    case "LETTERTEMPLATESEL1":
                        if (convert == "9010")
                            returnvl = "35";
                        else
                            returnvl = convert;
                        break;
                    case "LETTERTEMPLATESEL2":
                        if (convert == "32")
                            returnvl = "9008";
                        else if (convert == "33")
                            returnvl = "9009";
                        else if (convert == "32,33")
                            returnvl = "9008,9009";
                        else if (convert == "35")
                            returnvl = "9010";
                        else
                            returnvl = convert;
                        break;
                    case "GETLETTERPRINTCLIENTPATHSTRUNITSALE":
                        returnvl = @"SELECT LetterTypeID FROM CF_LetterType(NOLOCK) WHERE LetterName in ('Sales Form', 'UnitSignContract', 'Loan Application Reminder 1', 'Letter Of Offer', 'Letter Of Offer (Bulk Purchases)', 'AdivceLettertoSolicitor', 'BuyHouseAccount','PartPaymentLetter WKD')";
                        break;
                    case "GETLETTERPRINTCLIENTPATHSTR":
                        returnvl = @"SELECT LetterTypeID FROM CF_LetterType WHERE LetterName in ('Interest Statement','Interest Advice','Interest Statement WKD','Interest Advice WKD')";
                        break;
                    default:
                        returnvl = convert;
                        break;
                }
            }

            return returnvl;
        }
        public string GetChangeValue(string obj, string objGet, string IDs)
        {
            string returnvl = string.Empty;
            if (obj != null)
            {
                switch (objGet.ToUpper())
                {
                    case "SP_PRO_LETTERINTERESTSTATEMENT":
                        if (!obj.Contains("sp_pro_LetterInterestStatement_Print_WKD"))
                            obj = obj.Replace("sp_pro_LetterInterestStatement_Print", "sp_pro_LetterInterestStatement_Print_WKD");
                        return obj;
                    case "SP_GET_PSLETTER33_MASTER":
                        if (!obj.Contains("sp_Get_PSLetter33_Master_WKD"))
                            obj = obj.Replace("sp_Get_PSLetter33_Master", "sp_Get_PSLetter33_Master_WKD");
                        return obj;
                    case "SP_GET_PSLETTER32_MASTER":
                        if (!obj.Contains("sp_Get_PSLetter32_Master_WKD"))
                            obj = obj.Replace("sp_Get_PSLetter32_Master", "sp_Get_PSLetter32_Master_WKD");
                        return obj;
                    case "VIEW_PSLETTER32_SUB":
                        if (!obj.Contains("View_PSLetter32_Sub_WKD"))
                            obj = obj.Replace("View_PSLetter32_Sub", "View_PSLetter32_Sub_WKD");
                        return obj;
                    case "PROC_PSLETTER35_MASTER":
                        if (!obj.Contains("Proc_PSLetter35_Master_WKD"))
                            obj = obj.Replace("Proc_PSLetter35_Master", "Proc_PSLetter35_Master_WKD");
                        return obj;
                    default:
                        returnvl = obj;
                        break;
                }
            }

            return returnvl;
        }
        public string InitLetter(IFCA.Web.UI.Page objPage, string LetterTypeID, string strWherePhrase, string IsPost, string PostBillDate, string LastInterestDate)
        {
            try
            {
                string result = strWherePhrase;
                string strFormName = pf_GetPageName(objPage);
                switch (strFormName.ToUpper())
                {
                    #region WKD_130
                    case "LETTERTYPESEL":
                        clsLetterTypeSel objLetterTypeSel = new clsLetterTypeSel();
                        result = objLetterTypeSel.Init(objPage, LetterTypeID, strWherePhrase, IsPost, PostBillDate, LastInterestDate);
                        break;
                    #endregion
                    default:
                        break;
                }
                return result;
            }
            catch (Exception Ex)
            {
                return strWherePhrase;
            }
        }

        #region Report Customization
        public string ReportParameter(IFCA.Web.UI.Page objPage, IList<ReportParameter> objParameters, string objRptName)
        {
            string strNewRptName = objRptName;
            string strFormName = pf_GetPageName(objPage);
            try
            {
                if (!string.IsNullOrEmpty(strFormName))
                {
                    switch (strFormName.ToUpper())
                    {
                        default:
                            break;
                    };
                }
            }
            catch
            {
            }
            return strNewRptName;
        }

        public string ReportParameter(System.Web.UI.Page objPage, IList<ReportParameter> objParameters, string objRptName)
        {
            string strNewRptName = objRptName;
            string strFormName = pf_GetPageName(objPage);
            try
            {
                if (!string.IsNullOrEmpty(strFormName))
                {
                    switch (strFormName.ToUpper())
                    {
                        case "REPORTSHOW":
                            clsReportShow objReportShow = new clsReportShow();
                            strNewRptName = objReportShow.ReportParameter(objPage, objParameters, objRptName);
                            break;
                        case "ACPAYMENTLISTPRINT": //WKD-56
                            clsACPaymentListPrint objACPaymentListPrint = new clsACPaymentListPrint();
                            objRptName = objACPaymentListPrint.ReportParameter(objPage, objParameters, objRptName);
                            break;
                        case "PAYABLEPRINT": //WKD-127
                            clsPayablePrint objPayablePrint = new clsPayablePrint();
                            objRptName = objPayablePrint.ReportParameter(objPage, objParameters, objRptName);
                            break;

                        default:
                            break;
                    };
                }
            }
            catch (Exception ex)
            {
            }
            return strNewRptName;
        }

        #endregion

        #region Letter Customization
        public string GetChangeValueLetter(object obj, object objGet)
        {
            string returnvl = obj.ToString();
            if (obj != null)
            {
                string getValue = objGet.ToString();
                string convert = obj.ToString();

                switch (getValue.ToUpper())
                {
                    #region WKD-130

                    case "SETOLDLETTERNAME":
                        switch (obj.ToString().ToLower())
                        {
                            case "progress billing (cash purchaser) (wkd)":
                                returnvl = "progress billing (cash purchaser)";
                                break;
                            case "progress billing (financier) (wkd)":
                                returnvl = "progress billing (financier)";
                                break;
                        }
                        break;
                    #endregion
                    case "SETOLDLETTERTYPEID":
                        DataSet letterName;
                        //WKD-129 = 9029
                        if (convert == "9005" || convert == "9006" || convert == "9009" || convert == "9008" || convert == "9010")
                        {
                            string sql = string.Format(@"SELECT LetterName, ApplicationID FROM CF_LetterType WHERE LetterTypeID={0} AND BseNo LIKE '%_WKD'", convert);
                            object tempName = DataAccessHelper.ExecuteDataset(sql);
                            if (tempName != null)
                            {
                                letterName = tempName as DataSet;

                                string letterID = string.Empty;
                                string sql2 = string.Format(@"SELECT LetterTypeID FROM CF_LetterType WHERE LetterName LIKE '{0}' AND LetterTypeID < 8000 and ApplicationID = '{1}'", letterName.Tables[0].Rows[0][0].ToString().Replace("WKD", "").Trim(), letterName.Tables[0].Rows[0][1]);
                                object tempID = DataAccessHelper.ExecuteScalar(sql2);
                                if (tempID != null)
                                {
                                    letterID = tempID.ToString();
                                    returnvl = letterID;
                                }
                                else
                                    returnvl = convert;
                            }
                            else
                                returnvl = convert;
                        }
                        else if (convert == "35")
                        {
                            string sql = string.Format(@"SELECT LetterName,ApplicationID FROM CF_LetterType WHERE LetterTypeID={0}", convert);
                            object tempName = DataAccessHelper.ExecuteDataset(sql);
                            if (tempName != null)
                            {
                                letterName = tempName as DataSet;

                                string letterID = string.Empty;
                                string sql2 = string.Format(@"SELECT LetterTypeID FROM CF_LetterType WHERE LetterName LIKE '{0}' AND LetterTypeID >= 8000 AND ApplicationID = '{1}'", letterName.Tables[0].Rows[0][0], letterName.Tables[0].Rows[0][1]);
                                object tempID = DataAccessHelper.ExecuteScalar(sql2);
                                if (tempID != null)
                                {
                                    letterID = tempID.ToString();
                                    returnvl = letterID;
                                }
                                else
                                    returnvl = convert;
                            }
                            else
                                returnvl = convert;
                        }

                        else
                            returnvl = convert;

                        break;
                    #endregion


                    default:
                        returnvl = convert;
                        break;
                }
            }

            return returnvl;
        }
        /// <summary>
        /// For change override the lettertypeid
        /// </summary>
        /// <param name="letterTypeID">LetterTypeId</param>
        /// <returns>CustomizeLetterTypeID</returns>
        public string ChangeLetterTypeID(string letterTypeID)
        {
            string strLetterTypeID = letterTypeID;

            switch (letterTypeID)
            {
                default:
                    break;
            };

            return strLetterTypeID;
        }
        public string CheckLetterTypeSetup(string objToCustomize, string objToChange, string Oldstring)
        {
            string strReturn = Oldstring;

            switch (objToChange.ToUpper())
            {
                case "ISMERGEDOC":
                    object objMerge = DataAccessHelper.ExecuteScalar("SELECT COUNT(1) FROM CF_LetterSubTable WHERE RecordStatus='Active' AND LetterTypeID=" + objToCustomize + " GROUP BY LetterTypeID HAVING COUNT(*) > 1");
                    if (objMerge != null && objMerge.ToString() != "0")
                    {
                        strReturn = "Y";
                    }
                    else
                    {
                        strReturn = "N";
                    }
                    break;

                default:
                    break;
            }
           ;
            return strReturn;
        }
        /// <summary>
        /// MLSB-177 For change override the BseReadTable
        /// </summary>
        /// <param name="BseReadTable"></param>
        /// <returns></returns>
        public string ChangeBseReadTable(string BseReadTable)
        {
            string strBseReadTable = BseReadTable;

            switch (BseReadTable)
            {
                default:
                    break;
            };

            return strBseReadTable;
        }

        /// <summary>
        /// Customise letter type main table, call from AppCode.LetterService.PrintService.cs
        /// At CF_LetterType.IsCustomise=Y and IsCustomiseMainTable=Y
        /// </summary>
        /// <param name="strClass"></param>
        /// <param name="strFunction"></param>
        /// <param name="isMergeDoc"></param>
        /// <param name="letterID"></param>
        /// <param name="wherePhrase"></param>
        /// <param name="subWherePhrase"></param>
        /// <param name="mainSql"></param>
        /// <param name="subSql"></param>
        /// <param name="conditionID"></param>
        /// <param name="userID"></param>
        /// <param name="letterview"></param>
        /// <param name="error"></param>
        /// <returns></returns>
        public DataTable GetLetterPrintServiceMaintable
        (string strClass, string strFunction,
            bool isMergeDoc, int letterID, string wherePhrase, string subWherePhrase, string mainSql, string subSql
            , int? conditionID, int userID
            , DataTable letterview
            , out string error)
        {
            error = null;
            DataTable MainTable = null;
            try
            {
                switch (strFunction.ToUpper())
                {
                    case "GETLETTERDATABYLETTERID_MAINTABLE":
                        clsPrintService objPrintService = new clsPrintService();
                        MainTable = objPrintService.GetMaintable(isMergeDoc, letterID, wherePhrase, subWherePhrase, mainSql,
                            subSql, conditionID, userID, letterview
                            , out error);
                        break;

                    default:
                        error = "strFunction " + strFunction + " is undefined";
                        break;
                };
            }
            catch (Exception Ex)
            {
                error = Ex.Message + Environment.NewLine + Ex.StackTrace;
            }

            return MainTable;
        }

        public DataTable GetLetterPrintServiceSubtable
        (string strClass, string strFunction,
            bool isMergeDoc, int letterID, string wherePhrase, string subWherePhrase, string mainSql, string subSql
            , int? conditionID, int userID
            , DataTable letterview, DataTable subTable, DataRow drSubTable, string strSubTableIndex
            , out string error)
        {
            error = null;
            DataTable MainTable = null;
            try
            {
                switch (strFunction.ToUpper())
                {
                    case "GETLETTERDATABYLETTERID_SUBTABLE":
                        clsPrintService objPrintService = new clsPrintService();
                        MainTable = objPrintService.GetSubtable(isMergeDoc, letterID, wherePhrase, subWherePhrase, mainSql,
                            subSql, conditionID, userID, letterview, subTable, drSubTable, strSubTableIndex
                            , out error);
                        break;

                    default:
                        error = "strFunction " + strFunction + " is undefined";
                        break;
                };
            }
            catch (Exception Ex)
            {
                error = Ex.Message + Environment.NewLine + Ex.StackTrace;
            }

            return MainTable;
        }


        #region Server Transfer Customization
        /// <summary>
        /// Can Refer from SG Customization
        /// </summary>
        /// <param name="objPage"></param>
        /// <param name="strTransferType"></param>
        /// <returns></returns>
        public bool ServerTransfer(IFCA.Web.UI.Page objPage, string strTransferType)
        {
            try
            {
                bool bolResult = true;
                if (string.IsNullOrEmpty(strTransferType))
                    strTransferType = "Transfer";
                strTransferType = strTransferType.ToUpper();

                string strCurrURLLink = objPage.Request.RawUrl;
                string strUrlQuery = objPage.Request.Url.Query; //Get current URL Query
                string strNewUrlLink = string.Empty;

                string strFormName = pf_GetPageName(objPage);
                switch (strFormName.ToUpper())
                {
                    default:
                        bolResult = false;
                        break;
                }
                return bolResult;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        #endregion

        #region Dynamic Reflection Customization
        /// <summary>
        /// Reference PSSale/UnitSale.aspx
        /// </summary>
        /// <param name="objPage"></param>
        /// <param name="objMethod"></param>
        /// <param name="param"></param>
        public void SetMsgBox(IFCA.Web.UI.Page objPage, object objMethod, object[] param)
        {
            clsPropertiesInfo.PropertySet(objMethod, param[0].ToString(), param[1]);
        }

        /// <summary>
        /// ECO-436
        /// </summary>
        /// <param name="objPage"></param>
        /// <param name="objMethod"></param>
        /// <param name="param"></param>
        public void SetReportControl(IFCA.Web.UI.Page objPage, object objMethod, object[] param)
        {
            object rptName = clsPropertiesInfo.PropertyValue(objMethod, "RdlReportName");
            if (rptName != null)
            {
                switch (rptName.ToString().ToUpper())
                {
                    default:
                        break;
                };
            }
        }

        public void SetReportControl(System.Web.UI.Page objPage, object objMethod, object[] param)
        {
            object rptName = clsPropertiesInfo.PropertyValue(objMethod, "RdlReportName");
            if (rptName != null)
            {
                switch (rptName.ToString().ToUpper())
                {
                    default:
                        break;
                };
            }
        }
        #endregion

        #region  For append into the list of the fields that control by the form layout
        /// <summary>
        /// Reference ECO-299: For append into the list of the fields that control by the form layout
        /// </summary>
        /// <param name="objPage">Object Page</param>
        /// <param name="objFields">List of the fields that not able to acees</param>
        /// <param name="strTabNo">Change check base on TabNo</param>
        /// <returns></returns>
        public string CustomizeSysTabEditRevokeFieldNames(Page objPage, List<string> objFields, SysTabEdit objTabEdit)
        {
            string strReturn = string.Empty;

            if (objPage != null)
            {
                switch (objTabEdit.TabNo.ToUpper())
                {
                    default:
                        break;
                }
            }
            return strReturn;
        }

        #endregion

        #region Standard Find Control for Customization
        private static Control pf_FindControl(Control root, string id)
        {
            try
            {

                Control ctl = root;
                LinkedList<Control> ctls = new LinkedList<Control>();
                while (ctl != null)
                {
                    if (ctl.ID == id)
                        return ctl;
                    foreach (Control child in ctl.Controls)
                    {
                        if (child.ID == id)
                            return child;
                        if (child.HasControls())
                            ctls.AddLast(child);
                    }
                    ctl = ctls.First.Value;
                    ctls.Remove(ctl);
                }
                return null;
            }
            catch (Exception Ex)
            {
                return pf_FindControlRecursive(root, id);
            }
        }
      

        private static Control pf_FindControlRecursive(Control container, string name)
        {
            if (container.ID == name)
                return container;

            foreach (Control ctrl in container.Controls)
            {
                Control foundCtrl = pf_FindControlRecursive(ctrl, name);
                if (foundCtrl != null)
                    return foundCtrl;
            }
            return null;
        }

        public static string pf_GetPageName(Page objPage)
        {
            FileInfo fi = new FileInfo(objPage.MapPath(objPage.AppRelativeVirtualPath));
            return fi.Name.Replace(".aspx", "");
        }

        public static string pf_GetPageName(System.Web.UI.UserControl objPage)
        {
            FileInfo fi = new FileInfo(objPage.MapPath(objPage.AppRelativeVirtualPath));
            return fi.Name.Replace(".ascx", "");
        }

        #endregion
        public bool Save(System.Web.UI.Page objPage, string documentNo)
        {
            try
            {
                string strFormName = pf_GetPageName(objPage);
                switch (strFormName.ToUpper())
                {
                    #region WKD-60
                    case "OTHERBILLEDIT":
                        clsOtherBillEdit objOtherBillEdit = new clsOtherBillEdit();
                        objOtherBillEdit.Save(objPage, documentNo);
                        break;
                    #endregion
                    //#region WKD-61
                    //case "OTHERADJUSTMENTEDIT":
                    //    clsOtherAdjustmentEdit objOtherAdjustmentEdit = new clsOtherAdjustmentEdit();
                    //    objOtherAdjustmentEdit.Save(objPage, documentNo);
                    //    break;
                    //#endregion
                    default:
                        break;
                }

                return true;
            }
            catch (Exception Ex)
            {
                return false;
            }
        }
        public bool SaveAdjustment(System.Web.UI.Page objPage, DbTransaction tran, object value, object value2)
        {
            try
            {
                string strFormName = pf_GetPageName(objPage);
                switch (strFormName.ToUpper())
                {
                    #region WKD-60
                    case "OTHERADJUSTMENTEDIT":
                        clsOtherAdjustmentEdit objOtherAdjustmentEdit = new clsOtherAdjustmentEdit();
                        objOtherAdjustmentEdit.Save(objPage, tran, value2.ToString());
                        break;
                    #endregion
                    default:
                        break;
                }

                return true;
            }
            catch (Exception Ex)
            {
                return false;
            }
        }
        public bool Save(IFCA.Web.UI.Page objPage, string strBseNo, string saleID)
        {
            try
            {
                string strFormName = pf_GetPageName(objPage);
                switch (strFormName.ToUpper())
                {
                    #region WKD-36
                    case "ACPAYMENTBOOKEDIT":
                        clsACPaymentBookEdit objACPaymentBookEdit = new clsACPaymentBookEdit();
                        objACPaymentBookEdit.Save(objPage, strBseNo);
                        break;
                    #endregion
                    default:
                        break;
                }
                return true;
            }
            catch (Exception Ex)
            {
                return false;
            }
        }
    }
}