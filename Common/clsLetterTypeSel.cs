using IFCA.Framework.Utility.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFCA.Business.Customization.WKD.Common
{
    class clsLetterTypeSel
    {
        public string Init(IFCA.Web.UI.Page objPage, string LetterTypeID, string strWherePhrase, string IsPost, string PostBillDate, string LastInterestDate)
        {
            try
            {
                string WherePhrase = strWherePhrase;
                switch (LetterTypeID)
                {
                    #region WKD-130
                    case "9005":
                    case "9006":
                        WherePhrase = string.Empty;
                        IDataReader dr = null;
                        string strSQL = string.Empty;
                        if (objPage.Request.QueryString["WherePhrase"].Contains("interestid"))
                        {
                            strSQL = string.Format(
                                            @"select s.UnitID from AR_Interest (nolock) i inner join AR_Debtor (nolock) d on d.DebtorID=i.DebtorID
                                        inner join PS_Sale (nolock) s on s.SaleID=d.RefRecordID inner join ps_unit (nolock) u on u.unitid = s.UnitID
                                        and d.RefTable='PS_Sale' where i.{0}", objPage.Request.QueryString["WherePhrase"] + " order by u.unitno");

                        }
                        else
                        {
                            if (IsPost.ToLower() == "n")
                                strSQL = string.Format(
                                                @"SELECT UnitID  from 
                                            (
	                                            select D.DebtorAcct AS debtoraccount,A.Name AS DebtorName,I.DocumentDate,I.DocumentDesc,'Active' as recordstatusstringcode,
		                                               u.CompanyID,u.Name as CompanyName,u.CompanyNo,u.ProjectID,u.ProjectNo,u.ProjectName,u.PhaseID,u.PhaseDesc ,u.PhaseDesc as PhaseName,
		                                               u.PhaseNo,u.BlockID,u.BlockNo,u.BlockName ,u.UnitID,u.UnitNo 
	                                            from AR_Interest (nolock) I
	                                            inner join AR_Debtor (nolock) D on D.DebtorID=I.DebtorID 
	                                            inner join CF_Account (nolock) A on A.AccountID=D.AccountID 
	                                            inner join PS_Sale (nolock) S on S.SaleID=D.RefRecordID AND D.RefTable='PS_Sale'
	                                            INNER JOIN View_PS_UnitWithName (nolock) U ON U.UnitID=S.UnitID 
	                                            WHERE S.RecordStatus IN ('sale','sign')
                                            ) A where {0} order by UnitNo", objPage.Request.QueryString["WherePhrase"]);
                            else
                                strSQL = string.Format(
                                                @"SELECT UnitID  from 
                                            (
                                                select D.DebtorAcct AS debtoraccount,A.Name AS DebtorName,I.DocumentDate,I.DocumentDesc,'Active' as recordstatusstringcode,
                                                       u.CompanyID,u.Name as CompanyName,u.CompanyNo,u.ProjectID,u.ProjectNo,u.ProjectName,u.PhaseID,u.PhaseDesc ,u.PhaseDesc as PhaseName,
                                                       u.PhaseNo,u.BlockID,u.BlockNo,u.BlockName ,u.UnitID,u.UnitNo 
                                                from AR_Interest (nolock) I
                                                inner join AR_Debtor (nolock) D on D.DebtorID=I.DebtorID 
                                                inner join CF_Account (nolock) A on A.AccountID=D.AccountID 
                                                inner join PS_Sale (nolock) S on S.SaleID=D.RefRecordID AND D.RefTable='PS_Sale'
                                                INNER JOIN View_PS_UnitWithName (nolock) U ON U.UnitID=S.UnitID 
                                                WHERE S.RecordStatus IN ('sale','sign')
                                                and exists(select 1 from AR_InterestDetail (nolock) dd 
                                                           inner join AR_Trx (nolock) t on t.BillID=dd.PostBillID 
                                                           where  dd.InterestID=I.InterestID and t.RecordStatus not In ('voided','inactive') and t.DocumentNo is not null
                                                           --and t.BalanceAmt>0
                                                )
                                            ) A where {0} order by UnitNo", objPage.Request.QueryString["WherePhrase"]);
                        }
                        dr = DataAccessHelper.ExecuteReader(strSQL);
                        while (dr.Read())
                        {
                            WherePhrase = WherePhrase + string.Format("UnitID={0} and IsPost={1} and PostBillDate={2} and LastInterestDate={3}", dr["UnitID"].ToString(), IsPost, PostBillDate, LastInterestDate) + "$";
                        }
                        dr.Close();
                        if (string.IsNullOrEmpty(WherePhrase))
                            WherePhrase = string.Format("UnitID={0} and IsPost={1} and PostBillDate={2} and LastInterestDate={3}", "0", IsPost, PostBillDate, LastInterestDate) + "$";
                        break;
                    #endregion
                    default:
                        break;

                }


                return WherePhrase;
            }
            catch (Exception Ex)
            {
                return strWherePhrase;
            }
        }


    }
}
