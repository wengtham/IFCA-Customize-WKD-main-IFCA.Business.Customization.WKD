using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.UI.Controls;
using IFCA.Framework.Utility.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace IFCA.Business.Customization.WKD.AccountReceivable
{
    class clsOtherAdjustmentEdit
    {
        public bool Init(System.Web.UI.Page objPage)
        {
            try
            {
                if (objPage != null)
                {
                    SysToolbar objToolBar = (SysToolbar)PageUtil.pf_FindControl(objPage, "SysToolBar1");
                    if (objToolBar != null)
                    {
                        objToolBar.TabNo = "AR.AdjustmentOfOtherDebtor_WKD";
                    }

                    SysTabEdit objSysTabEdit = (SysTabEdit)PageUtil.pf_FindControl(objPage, "SysTabEdit1");
                    if (objSysTabEdit != null)
                    {
                        objSysTabEdit.TabNo = "AR.AdjustmentOfOtherDebtor_WKD";
                    }

                    string strScript = string.Empty;
                    //string companyID = objPage.Request.QueryString["CompanyID"];
                    clsClientScript objPageClient = new clsClientScript(objPage);
                    #region WKD -60
                    objPageClient.CsName = "f_selectBank";
                    objPageClient.IsOverride = "N";
                    strScript = @"function f_selectBank(){                                        
                                        sysf_openselectwin('../common/DataSelect.aspx?SelLstNo=AR_BankAndAccNo_WKD', 500, 300, 'yes')
                                }";
                    objPageClient.Script = strScript;
                    objPageClient.RegisterStartupScript();
                    #endregion
                }

                return true;
            }
            catch (Exception Ex)
            {
                return false;
            }
        }

        public bool Save(System.Web.UI.Page objPage, DbTransaction tran, string curID)
        {
            try
            {


                //string sqlBillID = string.Format(@"SELECT BillID FROM AR_Trx(NOLOCK) WHERE DocumentNo = '{0}'", documentNo);
                //DataTable dtBillID = DataAccessHelper.ExecuteDataTable(sqlBillID);

                SysTabEdit objSysTabEdit = (SysTabEdit)PageUtil.pf_FindControl(objPage, "SysTabEdit1");
                //foreach (DataRow bill in dtBillID.Rows)
                //{
                HiddenField bAccID = (HiddenField)objSysTabEdit.FindControl("BankAndAccNoID");

                string sqlArTrx = clsSqlBuild.FromEditCustomizationWithAssignIDAndColumn(objSysTabEdit, "AR_Trx_WKD", false, curID, "BillID");
                if (!string.IsNullOrEmpty(sqlArTrx))
                    DataAccessHelper.ExecuteNonQuery(tran, sqlArTrx);
                //}

                return true;
            }
            catch (Exception ex)
            {
                //objPage.ClientScript.RegisterStartupScript(GetType(), "", "<script language=javascript>alert('Fail to Save ');</script>");
                return false;
            }
        }
    }
}

