#region Reference Library

using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.UI;
using IFCA.Framework.UI.Controls;
using IFCA.Framework.Utility.DataAccess;
using System;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

#endregion

namespace IFCA.Business.Customization.WKD.App_Code.LetterService.Printer
{
    public class clsPrintService
    {
        public DataTable GetMaintable
        (bool isMergeDoc, int letterID, string wherePhrase, string subWherePhrase, string mainSql, string subSql
            , int? conditionID, int userID
            , DataTable letterview
            , out string error)
        {
            error = null;
            DataTable Maintable = null;
            string strLetterTypeId = string.Empty;
            string strLanguange = string.Empty;
            string strMainSql = string.Empty;
            string strLstSort = string.Empty;

            try
            {
                strLetterTypeId = letterview.Rows[0]["LetterTypeId"].ToString();
                strLanguange = letterview.Rows[0]["Language"].ToString();
                strLstSort = DataAccessHelper.ExecuteScalar(string.Format("SELECT LstSort FROM Sys_List Where LstNo='{0}' AND LstOrder = -1", letterview.Rows[0]["LstNo"].ToString())).ToString();

                switch (strLetterTypeId)
                {
                    case "9004":
                        strMainSql = @"SELECT * FROM View_PSLetter15_Master_WKD WHERE " + wherePhrase;
                        break;
                    case "9005":
                    case "9006":
                        strMainSql = @"SELECT * FROM View_PSLetter1_Master_WKD WHERE " + wherePhrase;
                        break;
                    default:
                        error = "Maintable LetterTypeId " + letterview.Rows[0]["LetterTypeId"].ToString() + " is undefined";
                        break;
                };

                //Execute strMainSQL to return DataTable
                if (!string.IsNullOrEmpty(strMainSql))
                {
                    Maintable = DataAccessHelper.ExecuteDataTable(strMainSql);
                }

                //Maintable order by
                if (!string.IsNullOrEmpty(strLstSort) && Maintable != null)
                {
                    Maintable.DefaultView.Sort = strLstSort;
                    Maintable = Maintable.DefaultView.ToTable();
                }
            }
            catch (Exception Ex)
            {
                error = Ex.Message + Environment.NewLine + Ex.StackTrace;
            }
            return Maintable;
        }

        public DataTable GetSubtable
(bool isMergeDoc, int letterID, string wherePhrase, string subWherePhrase, string mainSql, string subSql
    , int? conditionID, int userID
    , DataTable letterview, DataTable subTable, DataRow drSubTable, string strSubTableIndex
    , out string error)
        {
            error = null;
            DataTable Subtable = null;
            string strLetterTypeId = string.Empty;
            string strLanguange = string.Empty;
            string strMainSql = string.Empty;
            string strLstSort = string.Empty;
            string strWherePhrase = string.Empty;
            string strSeqNo = string.Empty;

            try
            {
                strLetterTypeId = letterview.Rows[0]["LetterTypeId"].ToString();
                strLanguange = letterview.Rows[0]["Language"].ToString();

                object objLstSort = DataAccessHelper.ExecuteScalar(string.Format("SELECT LstSort FROM Sys_List Where LstNo='{0}' AND LstOrder = -1", drSubTable["BseNo"].ToString()));
                if (objLstSort != null)
                {
                    strLstSort = objLstSort.ToString();
                }
                strSeqNo = drSubTable["IsCustomiseSeqNo"].ToString();
                if (strSeqNo == "")
                {
                    strSeqNo = strSubTableIndex;
                }

                switch (strLetterTypeId)
                {
                    default:
                        error = "Subtable LetterTypeId.SubTableId " + letterview.Rows[0]["LetterTypeId"].ToString() + "." + drSubTable["SubTableID"].ToString() + " is undefined";
                        break;
                };

                //Execute strMainSQL to return DataTable
                if (!string.IsNullOrEmpty(strMainSql))
                {
                    Subtable = DataAccessHelper.ExecuteDataTable(strMainSql);
                }

                //Maintable order by
                if (Subtable != null)
                {
                    if (!string.IsNullOrEmpty(strLstSort))
                    {
                        Subtable.DefaultView.Sort = strLstSort;
                        Subtable = Subtable.DefaultView.ToTable();
                    }

                    string subTableName = string.Empty;
                    if (strSeqNo == "0")
                    {
                        subTableName = "OrderDetails";
                    }
                    else
                    {
                        subTableName = "OrderDetails" + strSeqNo;
                    }

                    Subtable.TableName = subTableName;
                }

            }
            catch (Exception Ex)
            {
                error = Ex.Message + Environment.NewLine + Ex.StackTrace;
            }
            return Subtable;
        }
    }
}