using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.UI.Controls;
using IFCA.Framework.Utility.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;


namespace IFCA.Business.Customization.WKD.CashFlow
{
    class clsACPaymentBookEdit
    {
        public bool Init(System.Web.UI.Page objPage, string paymentType)
        {
            try
            {
                if (objPage != null)
                {
                    SysToolbar objToolBar = (SysToolbar)PageUtil.pf_FindControl(objPage, "SysToolBar2");
                    SysTabEdit objSysTabEdit = (SysTabEdit)PageUtil.pf_FindControl(objPage, "SysTabEdit1");
                    if (paymentType.ToLower() == "claim")
                    {
                        objSysTabEdit.TabNo = "AC.PaymentVerification_WKD";
                        objToolBar.TabNo = "AC.PaymentVerification_WKD";

                    }
                    else
                    {
                        objSysTabEdit.TabNo = "AC.PaymentEdit_WKD";
                        objToolBar.TabNo = "AC.PaymentEdit_WKD";

                    }

                }

                return true;
            }
            catch (Exception ex)
            { return false; }
        }

        public string Save(IFCA.Web.UI.Page objPage, string CurID)
        {
            try
            {
                SysTabEdit objSysTabEdit = (SysTabEdit)PageUtil.pf_FindControl(objPage, "SysTabEdit1");

                DropDownList drpProjectNo = (DropDownList)objSysTabEdit.FindControl("ProjectNo");
                TextBox BankAccNo = (TextBox)objSysTabEdit.FindControl("BankAccNo");

                string SQLCheck = string.Format(@"SELECT * FROM CB_Payment_WKD WHERE CBPaymentID = {0}", CurID);
                IDataReader Reader = DataAccessHelper.ExecuteReader(SQLCheck);
                if (Reader.Read())
                {
                    string strSQL_UpdateBookDetail = String.Format(@"UPDATE CB_Payment_WKD SET ProjectNo = {0}, BankAccNo='{1}' WHERE CBPaymentID = {2}", drpProjectNo != null && drpProjectNo.SelectedValue != "nnnnn" ? drpProjectNo.SelectedValue : "NULL", BankAccNo != null ? BankAccNo.Text : "NULL", CurID);
                    DataAccessHelper.ExecuteNonQuery(strSQL_UpdateBookDetail);
                }
                else
                {
                    string strSQL_AddBookDetail = String.Format(@"INSERT INTO CB_Payment_WKD (CBPaymentID,ProjectNo,BankAccNo) VALUES ('{0}',{1},'{2}') ", CurID, drpProjectNo != null && drpProjectNo.SelectedValue != "nnnnn" ? drpProjectNo.SelectedValue : "NULL", BankAccNo != null ? BankAccNo.Text : "NULL");
                    DataAccessHelper.ExecuteNonQuery(strSQL_AddBookDetail);
                }
                return "1";
            }
            catch (Exception ex)
            {
                objPage.ClientScript.RegisterStartupScript(GetType(), "", "<script language=javascript>alert('Fail to Save ');</script>");
                return "0";
            }
        }
    }
}
