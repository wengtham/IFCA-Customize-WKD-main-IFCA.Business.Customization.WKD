using IFCA.Framework.UI;
using IFCA.Framework.Utility.DataAccess;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Web.UI.WebControls;

namespace IFCA.Business.Customization.WKD.Common
{
    public class clsSqlBuild
    {
        /// <summary>
        /// 数据操作类型
        /// </summary>
        public enum SqlType
        {
            Add,
            Update,
            Delete
        }

        public clsSqlBuild() { }
        /// <summary>
        /// 构建新增数据SQL
        /// </summary>
        /// <param name="tablename">表名</param>
        /// <param name="fields">字段集合</param>
        /// <returns></returns>
        public static string Add(string tablename, Dictionary<string, IDbField> fields)
        {
            return Build(tablename, fields, SqlType.Add, string.Empty);
        }
        /// <summary>
        /// 构建更新数据Sql
        /// </summary>
        /// <param name="tablename">表名</param>
        /// <param name="fields">字段集合</param>
        /// <returns></returns>
        public static string Update(string tablename, Dictionary<string, IDbField> fields)
        {
            return Build(tablename, fields, SqlType.Update, string.Empty);
        }
        /// <summary>
        /// 构建更新数据Sql
        /// </summary>
        /// <param name="tablename">表名</param>
        /// <param name="fields">字段集合</param>
        /// <param name="strCondition">筛选条件</param>
        /// <returns></returns>
        public static string Update(string tablename, Dictionary<string, IDbField> fields, string strCondition)
        {
            return Build(tablename, fields, SqlType.Update, strCondition);
        }
        /// <summary>
        /// 构建删除语句的Sql
        /// </summary>
        /// <param name="tablename">表名</param>
        /// <param name="strCondition">筛选条件</param>
        /// <returns></returns>
        public static string Delete(string tablename, string strCondition)
        {
            return Build(tablename, null, SqlType.Delete, strCondition);
        }

        #region Reference:CS-511 Generate SQL Without AutoLog
        public static string Add(string tablename, Dictionary<string, IDbField> fields, bool autoLog)
        {
            return Build(tablename, fields, SqlType.Add, string.Empty, autoLog);
        }

        public static string Update(string tablename, Dictionary<string, IDbField> fields, string strCondition, bool autoLog)
        {
            return Build(tablename, fields, SqlType.Update, strCondition, autoLog);
        }

        static string Build(string tablename, Dictionary<string, IDbField> fields, SqlType type, string strCondition, bool autoLog)
        {

            StringBuilder sqlBuild = new StringBuilder();
            switch (type)
            {
                case SqlType.Add:
                    sqlBuild.Append(string.Format("Insert [{0}] ", tablename));
                    break;
                case SqlType.Update:
                    sqlBuild.Append(string.Format("update [{0}] set ", tablename));
                    break;
                case SqlType.Delete:
                    sqlBuild.Append(string.Format("delete [{0}] ", tablename));
                    break;
            }
            List<string> colums = new List<string>();
            List<string> values = new List<string>();

            //auto add save user control log
            if (autoLog)
                AutoAddLog(fields, type);

            if (type != SqlType.Delete && fields.Count > 0)
            {
                foreach (string k in fields.Keys)
                {
                    if (type == SqlType.Add)
                    {
                        colums.Add("[" + k + "]");
                        values.Add(string.Format("{0}", fields[k].getValue()));
                    }
                    else
                        colums.Add(string.Format("[{0}]={1}", k, fields[k].getValue()));
                }
            }

            switch (type)
            {
                case SqlType.Add:
                    sqlBuild.AppendFormat("({0}) values ({1})", string.Join(",", colums.ToArray()), string.Join(",", values.ToArray()));
                    break;
                case SqlType.Update:
                    sqlBuild.Append(string.Join(",", colums.ToArray()));
                    if (!string.IsNullOrEmpty(strCondition))
                        sqlBuild.Append(" where " + strCondition);
                    break;
                case SqlType.Delete:
                    if (!string.IsNullOrEmpty(strCondition))
                        sqlBuild.Append(" where " + strCondition);
                    break;

            }
            if (type == SqlType.Add)
            {
                sqlBuild.Append("; select SCOPE_IDENTITY()");
            }
            return sqlBuild.ToString();
        }
        #endregion

        #region Reference Jira:IOI-2891 Customization Save base on BdtWriteTable.BdtWriteField

        /// <summary>
        /// 从TabEdit生成 Sql语句, already assign the primary key value after add 
        /// </summary>
        /// <param name="edit"></param>
        /// <param name="BdtWriteTable"></param>
        /// <param name="issaveLog"></param>
        /// <returns></returns>
        public static string FromEditCustomization(IFCA.Framework.UI.Controls.SysTabEdit edit, string BdtWriteTable, bool issaveLog)
        {
            return FromEditCustomization(edit, BdtWriteTable, issaveLog, null);
        }

        /// <summary>
        /// 从TabEdit生成 Sql语句
        /// </summary>
        /// <param name="edit"></param>
        /// <param name="isSaveLog"></param>
        /// <param name="otherField"></param>
        /// <returns></returns>
        public static string FromEditCustomization(IFCA.Framework.UI.Controls.SysTabEdit edit, string BdtWriteTable, bool isSaveLog, Dictionary<string, IDbField> otherField)
        {
            string strListSQL = string.Empty;
            if (string.IsNullOrEmpty(edit.PrimaryKeyValue) || edit.PrimaryKeyValue.Equals("0"))
            {
                return strListSQL;
            }

            string strInsertSQL = string.Empty;
            string strUpdateSQL = string.Empty;
            string strCustomizationSave = @"IF NOT EXISTS(SELECT * FROM {0}(NOLOCK) WHERE {1}={2})
                                        BEGIN
                                                {3}
                                        END
                                        ELSE
                                        BEGIN
                                                {4}
                                        END;";

            //Mainly for customise the extend column only
            //List all the table first
            string strListWriteTable = string.Format(@"SELECT DISTINCT a.BdtWriteTable FROM syscolumns (nolock),
                                        (SELECT Bt.BdtWriteTable, Bt.BdtWriteField 
                                        FROM Sys_Tab AS T (nolock)
                                        INNER JOIN Sys_Base AS B (nolock) ON T.TabBseNo = B.BseNo
                                        INNER JOIN Sys_BaseDt AS Bt (nolock) ON B.BseNo = Bt.BdtBseNo AND B.BseWriteTable <> Bt.BdtWriteTable
                                        WHERE T.TabNo = '{0}'
                                        AND Bt.BdtWriteField <> '' AND Bt.BdtWriteTable <> '') a 
                                        WHERE  id= OBJECT_ID(a.BdtWriteTable) AND name = a.BdtWriteField
                                        ORDER BY a.BdtWriteTable", edit.TabNo);
            if (!string.IsNullOrEmpty(BdtWriteTable))
            {
                strListWriteTable = string.Format(@"SELECT DISTINCT a.BdtWriteTable FROM syscolumns (nolock),
                                        (SELECT Bt.BdtWriteTable, Bt.BdtWriteField 
                                        FROM Sys_Tab AS T (nolock)
                                        INNER JOIN Sys_Base AS B (nolock) ON T.TabBseNo = B.BseNo
                                        INNER JOIN Sys_BaseDt AS Bt (nolock) ON B.BseNo = Bt.BdtBseNo AND B.BseWriteTable <> Bt.BdtWriteTable
                                        WHERE T.TabNo = '{0}'
                                        AND Bt.BdtWriteField <> '' AND Bt.BdtWriteTable <> '') a 
                                        WHERE  id= OBJECT_ID(a.BdtWriteTable) AND name = a.BdtWriteField AND a.BdtWriteTable='{1}'
                                        ORDER BY a.BdtWriteTable", edit.TabNo, BdtWriteTable);
            }

            //Get Primary Key for main table
            string WriteKey = string.Empty;
            string writeTable = string.Empty;
            string strSql = string.Format(@"
            SELECT 
             Sys_base.BseIDField,
             Sys_Base.BseWriteTable 
             FROM sys_tab
             Left join Sys_Base
            on Sys_Tab.TabBseNo = Sys_Base.BseNo
              where sys_tab.tabNo ='{0}'", edit.TabNo);
            using (IDataReader dr2 = DataAccessHelper.ExecuteReader(strSql))
            {
                while (dr2.Read())
                {
                    writeTable = dr2[1].ToString();
                    WriteKey = dr2[0].ToString();
                }
            }
            //Insert foreign key
            if (otherField != null)
            {
                if (!otherField.ContainsKey(WriteKey))
                {
                    otherField.Add(WriteKey, new DbField(edit.PrimaryKeyValue));
                }
            }
            else
            {
                otherField = new Dictionary<string, IDbField>();
                otherField.Add(WriteKey, new DbField(edit.PrimaryKeyValue));
            }

            string strBdtWriteTable = string.Empty;
            using (IDataReader dr = DataAccessHelper.ExecuteReader(strListWriteTable))
            {
                while (dr.Read())
                {
                    strBdtWriteTable = dr[0].ToString();
                    Dictionary<string, IDbField> fields = GetDbFieldsFromEditCustomization(edit, strBdtWriteTable, isSaveLog, otherField);

                    strInsertSQL = Add(strBdtWriteTable, fields, isSaveLog);
                    fields.Remove(WriteKey); //Update no need to update the foreign key
                    strUpdateSQL = Update(strBdtWriteTable, fields, string.Format("{0}={1}", WriteKey, edit.PrimaryKeyValue), isSaveLog);
                    //Populate the insert statements
                    strListSQL += string.Format(strCustomizationSave, strBdtWriteTable, WriteKey, edit.PrimaryKeyValue, strInsertSQL, strUpdateSQL);
                }
            }
            return strListSQL;
        }

        /// <summary>
        /// 从TabEdit 生成Dictionary对象
        /// </summary>
        /// <param name="edit"></param>
        /// <param name="autoAddLog"></param>
        /// <param name="otherField"></param>
        /// <returns></returns>
        public static Dictionary<string, IDbField> GetDbFieldsFromEditCustomization(IFCA.Framework.UI.Controls.SysTabEdit edit, string BdtWriteTable, bool autoAddLog, Dictionary<string, IDbField> otherField)
        {
            if (string.IsNullOrEmpty(edit.TabNo))
                throw new Exception("TabNo is Null");
            string tabid = edit.UniqueID + "$";

            string columnname = string.Empty;

            System.Collections.Specialized.NameValueCollection forms = System.Web.HttpContext.Current.Request.Form;
            Dictionary<string, IDbField> fields = new Dictionary<string, IDbField>();

            using (IDataReader dr = DataAccessHelper.ExecuteReader(string.Format(@"SELECT DISTINCT a.BdtWriteTable, syscolumns.name FROM syscolumns (nolock),
                                                                    (SELECT Bt.BdtWriteTable, Bt.BdtWriteField 
                                                                    FROM Sys_Tab AS T (nolock)
                                                                    INNER JOIN Sys_Base AS B (nolock) ON T.TabBseNo = B.BseNo
                                                                    INNER JOIN Sys_BaseDt AS Bt (nolock) ON B.BseNo = Bt.BdtBseNo AND B.BseWriteTable <> Bt.BdtWriteTable
                                                                    WHERE T.TabNo = '{0}' AND Bt.BdtWriteTable = '{1}'
                                                                    AND Bt.BdtWriteField <> '' AND Bt.BdtWriteTable <> '') a 
                                                                    WHERE  id= OBJECT_ID(a.BdtWriteTable) AND name = a.BdtWriteField", edit.TabNo, BdtWriteTable)))
            {
                while (dr.Read())
                {
                    columnname = dr["name"].ToString().ToLower();
                    System.Web.UI.Control editcontrol = edit.FindControl(columnname);
                    if (editcontrol != null)
                    {

                        switch (editcontrol.GetType().Name.ToLower())
                        {
                            case "webcurrencyedit":
                                fields.Add(columnname, new DbField(((Infragistics.WebUI.WebDataInput.WebNumericEdit)editcontrol).Value));
                                break;
                            case "webdatechooser":
                                Infragistics.WebUI.WebSchedule.WebDateChooser dateChoose = (Infragistics.WebUI.WebSchedule.WebDateChooser)editcontrol;
                                if (!string.IsNullOrEmpty(dateChoose.Value.ToString()))
                                    fields.Add(columnname, new DbField(Convert.ToDateTime(dateChoose.Value).ToString("yyyy-MM-dd")));
                                break;
                            case "dropdownlist":
                                DropDownList dd = (DropDownList)editcontrol;
                                if (dd.SelectedValue.Equals("nnnnn", StringComparison.CurrentCultureIgnoreCase))
                                    //if (!string.IsNullOrEmpty(forms[tabid + columnname]))
                                    //    fields.Add(columnname, new DbField(forms[tabid + columnname].Replace("'", "''")));
                                    //else
                                    fields.Add(columnname, new DbField(""));
                                else
                                    fields.Add(columnname, new DbField(dd.SelectedValue));
                                break;
                            case "checkbox":
                                CheckBox cb = (CheckBox)editcontrol;
                                if (cb.Checked)
                                    fields.Add(columnname, new DbField("Y"));
                                else
                                    fields.Add(columnname, new DbField("N"));
                                break;
                            default:
                                if (forms[tabid + columnname] != null)
                                    fields.Add(columnname, new DbField(forms[tabid + columnname].Replace("'", "''")));
                                break;
                        }
                    }
                }
            }

            if (otherField != null)
            {
                //如果在其他更新里面,重复填入了字段对象,则已最后一次输入为准
                foreach (string k in otherField.Keys)
                {
                    if (fields.ContainsKey(k))
                        fields[k] = otherField[k];
                    else
                        fields.Add(k, otherField[k]);
                }
            }
            //Add AutoLog Field
            if (string.IsNullOrEmpty(edit.PrimaryKeyValue) || edit.PrimaryKeyValue.Equals("0"))
                if (autoAddLog)
                    AutoAddLog(fields, SqlType.Add);
                else if (autoAddLog)
                    AutoAddLog(fields, SqlType.Update);

            return fields;
        }
        #endregion

        #region Reference Jira:IOI-5204 Assign new PrimaryKeyValue after add
        /// <summary>
        /// Assign the primary key value for the sysTab edit during add
        /// </summary>
        /// <param name="edit"></param>
        /// <param name="BdtWriteTable"></param>
        /// <param name="issaveLog"></param>
        /// <param name="ForeignKeyID"></param>
        /// <returns></returns>
        public static string FromEditCustomizationWithAssignID(IFCA.Framework.UI.Controls.SysTabEdit edit, string BdtWriteTable, bool issaveLog, string ForeignKeyID)
        {
            //Assign PrimaryKeyValue to SysTabEdit
            if (edit.PrimaryKeyValue != ForeignKeyID)
            {
                edit.PrimaryKeyValue = ForeignKeyID;
            }
            return FromEditCustomization(edit, BdtWriteTable, issaveLog, null);
        }
        #endregion

        #region Reference JIRA:WKD-56 Assign new PrimaryKeyValue and Column
        public static string FromEditCustomizationWithAssignIDAndColumn(IFCA.Framework.UI.Controls.SysTabEdit edit, string BdtWriteTable, bool issaveLog, string ForeignKeyID, string column)
        {
            //Assign PrimaryKeyValue to SysTabEdit
            //if (edit.PrimaryKeyValue != ForeignKeyID)
            //{
            //    edit.PrimaryKeyValue = ForeignKeyID;
            //}
            return FromEditCustomizationWithColumn(edit, BdtWriteTable, issaveLog, null, column, ForeignKeyID);
        }

        /// <summary>
        /// 从TabEdit生成 Sql语句
        /// </summary>
        /// <param name="edit"></param>
        /// <param name="BdtWriteTable"></param>
        /// <param name="isSaveLog"></param>
        /// <param name="otherField"></param>
        /// <param name="column"></param>
        /// <returns></returns>
        public static string FromEditCustomizationWithColumn(IFCA.Framework.UI.Controls.SysTabEdit edit, string BdtWriteTable, bool isSaveLog, Dictionary<string, IDbField> otherField, string column, string ForeignKeyID)
        {
            string strListSQL = string.Empty;
            if (string.IsNullOrEmpty(ForeignKeyID) || ForeignKeyID.Equals("0"))
            {
                return strListSQL;
            }

            string strInsertSQL = string.Empty;
            string strUpdateSQL = string.Empty;
            string strCustomizationSave = @"IF NOT EXISTS(SELECT * FROM {0}(NOLOCK) WHERE {1}={2})
                                        BEGIN
                                                {3}
                                        END
                                        ELSE
                                        BEGIN
                                                {4}
                                        END;";

            //Mainly for customise the extend column only
            //List all the table first
            string strListWriteTable = string.Format(@"SELECT DISTINCT a.BdtWriteTable FROM syscolumns (nolock),
                                        (SELECT Bt.BdtWriteTable, Bt.BdtWriteField 
                                        FROM Sys_Tab AS T (nolock)
                                        INNER JOIN Sys_Base AS B (nolock) ON T.TabBseNo = B.BseNo
                                        INNER JOIN Sys_BaseDt AS Bt (nolock) ON B.BseNo = Bt.BdtBseNo AND B.BseWriteTable <> Bt.BdtWriteTable
                                        WHERE T.TabNo = '{0}'
                                        AND Bt.BdtWriteField <> '' AND Bt.BdtWriteTable <> '') a 
                                        WHERE  id= OBJECT_ID(a.BdtWriteTable) AND name = a.BdtWriteField
                                        ORDER BY a.BdtWriteTable", edit.TabNo);
            if (!string.IsNullOrEmpty(BdtWriteTable))
            {
                strListWriteTable = string.Format(@"SELECT DISTINCT a.BdtWriteTable FROM syscolumns (nolock),
                                        (SELECT Bt.BdtWriteTable, Bt.BdtWriteField 
                                        FROM Sys_Tab AS T (nolock)
                                        INNER JOIN Sys_Base AS B (nolock) ON T.TabBseNo = B.BseNo
                                        INNER JOIN Sys_BaseDt AS Bt (nolock) ON B.BseNo = Bt.BdtBseNo AND B.BseWriteTable <> Bt.BdtWriteTable
                                        WHERE T.TabNo = '{0}'
                                        AND Bt.BdtWriteField <> '' AND Bt.BdtWriteTable <> '') a 
                                        WHERE  id= OBJECT_ID(a.BdtWriteTable) AND name = a.BdtWriteField AND a.BdtWriteTable='{1}'
                                        ORDER BY a.BdtWriteTable", edit.TabNo, BdtWriteTable);
            }

            //Get Primary Key for main table
            string WriteKey = string.Empty;
            string writeTable = string.Empty;
            string strSql = string.Format(@"
            SELECT 
             Sys_base.BseIDField,
             Sys_Base.BseWriteTable 
             FROM sys_tab
             Left join Sys_Base
            on Sys_Tab.TabBseNo = Sys_Base.BseNo
              where sys_tab.tabNo ='{0}'", edit.TabNo);
            using (IDataReader dr2 = DataAccessHelper.ExecuteReader(strSql))
            {
                while (dr2.Read())
                {
                    writeTable = dr2[1].ToString();
                    //WriteKey = dr2[0].ToString();
                    WriteKey = column;
                }
            }
            //Insert foreign key
            if (otherField != null)
            {
                if (!otherField.ContainsKey(WriteKey))
                {
                    otherField.Add(WriteKey, new DbField(ForeignKeyID));
                }
            }
            else
            {
                otherField = new Dictionary<string, IDbField>();
                otherField.Add(WriteKey, new DbField(ForeignKeyID));
            }

            string strBdtWriteTable = string.Empty;
            using (IDataReader dr = DataAccessHelper.ExecuteReader(strListWriteTable))
            {
                while (dr.Read())
                {
                    strBdtWriteTable = dr[0].ToString();
                    Dictionary<string, IDbField> fields = GetDbFieldsFromEditCustomization(edit, strBdtWriteTable, isSaveLog, otherField);

                    strInsertSQL = Add(strBdtWriteTable, fields, isSaveLog);
                    fields.Remove(WriteKey); //Update no need to update the foreign key
                    strUpdateSQL = Update(strBdtWriteTable, fields, string.Format("{0}={1}", WriteKey, ForeignKeyID), isSaveLog);
                    //Populate the insert statements
                    strListSQL += string.Format(strCustomizationSave, strBdtWriteTable, WriteKey, ForeignKeyID, strInsertSQL, strUpdateSQL);
                }
            }
            return strListSQL;
        }
        #endregion

        /// <summary>
        /// 构建Sql
        /// </summary>
        /// <param name="tablename">表名</param>
        /// <param name="fields">字段集合</param>
        /// <param name="type">sql语句类型</param>
        /// <param name="strCondition">筛选条件</param>
        /// <returns></returns>
        static string Build(string tablename, Dictionary<string, IDbField> fields, SqlType type, string strCondition)
        {

            StringBuilder sqlBuild = new StringBuilder();
            switch (type)
            {
                case SqlType.Add:
                    sqlBuild.Append(string.Format("Insert [{0}] ", tablename));
                    break;
                case SqlType.Update:
                    sqlBuild.Append(string.Format("update [{0}] set ", tablename));
                    break;
                case SqlType.Delete:
                    sqlBuild.Append(string.Format("delete [{0}] ", tablename));
                    break;
            }
            List<string> colums = new List<string>();
            List<string> values = new List<string>();

            //auto add save user control log
            AutoAddLog(fields, type);
            if (type != SqlType.Delete && fields.Count > 0)
            {
                foreach (string k in fields.Keys)
                {
                    if (type == SqlType.Add)
                    {
                        colums.Add("[" + k + "]");
                        values.Add(string.Format("{0}", fields[k].getValue()));
                    }
                    else
                        colums.Add(string.Format("[{0}]={1}", k, fields[k].getValue()));
                }
            }

            switch (type)
            {
                case SqlType.Add:
                    sqlBuild.AppendFormat("({0}) values ({1})", string.Join(",", colums.ToArray()), string.Join(",", values.ToArray()));
                    break;
                case SqlType.Update:
                    sqlBuild.Append(string.Join(",", colums.ToArray()));
                    if (!string.IsNullOrEmpty(strCondition))
                        sqlBuild.Append(" where " + strCondition);
                    break;
                case SqlType.Delete:
                    if (!string.IsNullOrEmpty(strCondition))
                        sqlBuild.Append(" where " + strCondition);
                    break;
            }
            if (type == SqlType.Add)
            {
                //sqlBuild.Append(string.Format(";select IDENT_CURRENT('{0}')", tablename));
                //SPS-6771
                sqlBuild.Append("; select SCOPE_IDENTITY()");
            }
            return sqlBuild.ToString();
        }

        /// <summary>
        /// 从TabEdit 生成sql
        /// </summary>
        /// <param name="edit"></param>
        /// <returns></returns>
        public static string FromEdit(IFCA.Framework.UI.Controls.SysTabEdit edit)
        {
            return FromEdit(edit, true);
        }
        /// <summary>
        /// 从tabedit生成sql,且是否需要自动生成操作记录列
        /// </summary>
        /// <param name="edit"></param>
        /// <param name="issaveLog"></param>
        /// <returns></returns>
        public static string FromEdit(IFCA.Framework.UI.Controls.SysTabEdit edit, bool issaveLog)
        {
            return FromEdit(edit, issaveLog, null);
        }

        /// <summary>
        /// 从TabEdit 生成Dictionary对象
        /// </summary>
        /// <param name="edit"></param>
        /// <param name="autoAddLog"></param>
        /// <param name="otherField"></param>
        /// <returns></returns>
        public static Dictionary<string, IDbField> GetDbFieldsFromEdit(IFCA.Framework.UI.Controls.SysTabEdit edit, bool autoAddLog, Dictionary<string, IDbField> otherField)
        {
            if (string.IsNullOrEmpty(edit.TabNo))
                throw new Exception("TabNo is Null");
            string tabid = edit.UniqueID + "$";

            string columnname = string.Empty;

            System.Collections.Specialized.NameValueCollection forms = System.Web.HttpContext.Current.Request.Form;
            Dictionary<string, IDbField> fields = new Dictionary<string, IDbField>();

            using (IDataReader dr = DataAccessHelper.ExecuteReader(string.Format(@" SELECT a.*,syscolumns.name FROM syscolumns (nolock),(SELECT bsewritetable,BseIdField FROM sys_base (nolock) INNER JOIN sys_tab  (nolock) ON sys_tab.TabBseNo = sys_base.BseNo
AND  sys_tab.tabno='{0}') a WHERE  id= OBJECT_ID(a.bsewritetable)", edit.TabNo)))
            {
                while (dr.Read())
                {
                    columnname = dr["name"].ToString().ToLower();
                    System.Web.UI.Control editcontrol = edit.FindControl(columnname);
                    if (editcontrol != null)
                    {

                        switch (editcontrol.GetType().Name.ToLower())
                        {
                            case "webcurrencyedit":
                                fields.Add(columnname, new DbField(((Infragistics.WebUI.WebDataInput.WebNumericEdit)editcontrol).Value));
                                break;
                            case "webdatechooser":
                                Infragistics.WebUI.WebSchedule.WebDateChooser dateChoose = (Infragistics.WebUI.WebSchedule.WebDateChooser)editcontrol;
                                if (!string.IsNullOrEmpty(dateChoose.Value.ToString()))
                                    fields.Add(columnname, new DbField(Convert.ToDateTime(dateChoose.Value).ToString("yyyy-MM-dd")));
                                break;
                            case "dropdownlist":
                                DropDownList dd = (DropDownList)editcontrol;
                                if (dd.SelectedValue.Equals("nnnnn", StringComparison.CurrentCultureIgnoreCase))
                                    if (!string.IsNullOrEmpty(forms[tabid + columnname]))
                                        fields.Add(columnname, new DbField(forms[tabid + columnname].Replace("'", "''")));
                                    else
                                        fields.Add(columnname, new DbField(""));
                                else
                                    fields.Add(columnname, new DbField(dd.SelectedValue));
                                break;
                            case "checkbox":
                                CheckBox cb = (CheckBox)editcontrol;
                                if (cb.Checked)
                                    fields.Add(columnname, new DbField("Y"));
                                else
                                    fields.Add(columnname, new DbField("N"));
                                break;
                            default:
                                if (forms[tabid + columnname] != null)
                                    fields.Add(columnname, new DbField(forms[tabid + columnname].Replace("'", "''")));
                                break;
                        }

                    }

                }
            }

            if (otherField != null)
            {
                //如果在其他更新里面,重复填入了字段对象,则已最后一次输入为准
                foreach (string k in otherField.Keys)
                {
                    if (fields.ContainsKey(k))
                        fields[k] = otherField[k];
                    else
                        fields.Add(k, otherField[k]);
                }

            }
            //Add AutoLog Field
            if (string.IsNullOrEmpty(edit.PrimaryKeyValue) || edit.PrimaryKeyValue.Equals("0"))
                if (autoAddLog)
                    AutoAddLog(fields, SqlType.Add);
                else if (autoAddLog)
                    AutoAddLog(fields, SqlType.Update);

            return fields;

        }

        /// <summary>
        /// 从TabEdit生成 Sql语句
        /// </summary>
        /// <param name="edit"></param>
        /// <param name="isSaveLog"></param>
        /// <param name="otherField"></param>
        /// <returns></returns>
        public static string FromEdit(IFCA.Framework.UI.Controls.SysTabEdit edit, bool isSaveLog, Dictionary<string, IDbField> otherField)
        {

            Dictionary<string, IDbField> fields = GetDbFieldsFromEdit(edit, isSaveLog, otherField);
            string WriteKey = string.Empty;
            string writeTable = string.Empty;

            string strSql = string.Format(@"
            SELECT 
             Sys_base.BseIDField,
             Sys_Base.BseWriteTable 
             FROM sys_tab
             Left join Sys_Base
            on Sys_Tab.TabBseNo = Sys_Base.BseNo
              where sys_tab.tabNo ='{0}'", edit.TabNo);
            using (IDataReader dr = DataAccessHelper.ExecuteReader(strSql))
            {
                while (dr.Read())
                {
                    writeTable = dr[1].ToString();
                    WriteKey = dr[0].ToString();
                }
            }
            //if add
            if (string.IsNullOrEmpty(edit.PrimaryKeyValue) || edit.PrimaryKeyValue.Equals("0"))
                return Add(writeTable, fields);
            else
                return Update(writeTable, fields, string.Format("{0}={1}", WriteKey, edit.PrimaryKeyValue));
        }

        /// <summary>
        /// 自动增加表记录字段
        /// </summary>
        /// <param name="fields"></param>
        /// <param name="type"></param>
        static void AutoAddLog(Dictionary<string, IDbField> fields, SqlType type)
        {

            if (type == SqlType.Add || type == SqlType.Update)
            {
                if (!fields.ContainsKey("modifyuserid"))
                    fields.Add("modifyuserid", new DbField(SysContext.CurrentUserId));
                if (!fields.ContainsKey("modifydate"))
                    fields.Add("modifydate", new DbField(DateTime.Now));
            }

            if (type == SqlType.Add)
            {
                if (!fields.ContainsKey("createuserid"))
                    fields.Add("createuserid", new DbField(SysContext.CurrentUserId));
                if (!fields.ContainsKey("createdate"))
                    fields.Add("createdate", new DbField(DateTime.Now));
            }
        }

        /// <summary>
        /// 简单Fill填充数据
        /// </summary>
        /// <param name="fromObj"></param>
        /// <param name="condition"></param>
        /// <param name="columnsName"></param>
        /// <returns></returns>
        public static Dictionary<string, IDbField> Fill(string fromObj, string condition, params string[] columnsName)
        {
            return Fill(fromObj, condition, null, columnsName);
        }
        /// <summary>
        /// 简单Fill填充数据
        /// </summary>
        /// <param name="fromObj"></param>
        /// <param name="condition"></param>
        /// <param name="trans"></param>
        /// <param name="columnsName"></param>
        /// <returns></returns>
        public static Dictionary<string, IDbField> Fill(string fromObj, string condition, DbTransaction trans, params string[] columnsName)
        {
            if (string.IsNullOrEmpty(condition))
                throw new Exception("conditon not be empty");
            DataTable dt = null;
            if (trans != null)
                dt = DataAccessHelper.ExecuteDataset(trans, string.Format("select * from {0} where {1}", fromObj, condition)).Tables[0];
            else
                dt = DataAccessHelper.ExecuteDataset(string.Format("select * from {0} where {1}", fromObj, condition)).Tables[0];

            Dictionary<string, IDbField> fields = new Dictionary<string, IDbField>();

            using (dt)
            {
                if (dt.Rows.Count > 0)
                {
                    if (columnsName != null && columnsName.Length > 0)
                        foreach (string _name in columnsName)
                        {
                            fields.Add(_name.ToLower(), new DbField(dt.Rows[0][_name]));
                        }
                    else
                    {
                        foreach (DataColumn cl in dt.Columns)
                        {
                            fields.Add(cl.ColumnName.ToLower(), new DbField(dt.Rows[0][cl.ColumnName]));
                        }
                    }
                }
            }
            return fields;
        }
    }

    /// <summary>
    /// 字段类型基类
    /// </summary>
    public interface IDbField
    {
        string getValue();
        void setValue(object obj);
        object getInputValue();
    }
    /// <summary>
    /// 普通字段类型,
    /// <para>符合:名称+值都可以使用该类型</para>
    /// </summary>
    public class DbField : IDbField
    {
        private object Value;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="value"></param>
        public DbField(object value)
        {
            Value = value;
        }
        /// <summary>
        /// 获取拼Sql的值
        /// </summary>
        /// <returns></returns>
        public string getValue()
        {
            return string.IsNullOrEmpty(Value.ToString()) ? "Null" : "'" + Value.ToString().Replace("'", "''") + "'";
        }

        /// <summary>
        /// 获取用户输入的值
        /// </summary>
        /// <returns></returns>
        public object getInputValue()
        {
            return Value;
        }

        /// <summary>
        /// 设置值
        /// </summary>
        public void setValue(object o)
        {
            Value = o;
        }

        public override string ToString()
        {
            return getInputValue().ToString();
        }
    }
    /// <summary>
    /// 计算字段类型
    /// <para>符合:名称+计算条件 都可以使用该类型</para>
    /// </summary>
    public class DbExpression : IDbField
    {
        private string Expression = "Null";

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="exp">计算公式</param>
        public DbExpression(string exp)
        {
            Expression = exp;
        }

        /// <summary>
        /// 获取拼Sql的值
        /// </summary>
        /// <returns></returns>
        public string getValue()
        {
            return Expression;
        }

        /// <summary>
        /// 获取用户输入的值
        /// </summary>
        /// <returns></returns>
        public object getInputValue()
        {
            return getValue();
        }

        /// <summary>
        /// 设置值
        /// </summary>
        public void setValue(object o)
        {
            Expression = o.ToString();
        }
    }
}
