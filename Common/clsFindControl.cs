#region Reference Library

using IFCA.Framework.BL;
using IFCA.Framework.UI;
using IFCA.Framework.UI.Controls;
using IFCA.Framework.Utility.DataAccess;
using Infragistics.WebUI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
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

namespace IFCA.Business.Customization.WKD.Common
{
    public static class clsFindControl
    {
        /// <summary>
        /// Help to set the SysTabEdit.TabNo, SysToolBar.TabNo
        /// </summary>
        /// <param name="objPage">Page</param>
        /// <param name="tabControlId">SysTabEdit ID</param>
        /// <param name="toolbarControlId">SysToolbar ID</param>
        /// <param name="strTabNo">TabNo</param>
        /// <returns>SysTabEdit Control</returns>
        public static SysTabEdit SetSysTabNo(Page objPage, string tabControlId, string toolbarControlId, string strTabNo)
        {
            SysTabEdit objSysTab = null;
            if (!string.IsNullOrEmpty(tabControlId))
            {
                objSysTab = (SysTabEdit)clsFindControl.pf_FindControl(objPage, tabControlId);
                if (objSysTab != null)
                {
                    objSysTab.TabNo = strTabNo;
                }
            }


            if (!string.IsNullOrEmpty(toolbarControlId))
            {
                SysToolbar objSysToolbar = (SysToolbar)clsFindControl.pf_FindControl(objPage, toolbarControlId);
                if (objSysToolbar != null)
                {
                    objSysToolbar.TabNo = strTabNo;
                }
            }
            return objSysTab;
        }

        /// <summary>
        /// Help to set the SysList.LstNo, SysToolBar.LstNo, SysCondition.LstNo
        /// </summary>
        /// <param name="objPage">Page</param>
        /// <param name="listControlId">SysList ID</param>
        /// <param name="toolbarControlId">SysToolBar ID</param>
        /// <param name="conditionControlId">SysCondition ID</param>
        /// <param name="strLstNo">LstNo</param>
        /// <returns>SysList Control</returns>
        public static SysList SetSysLstNo(Page objPage, string listControlId, string toolbarControlId, string conditionControlId, string strLstNo)
        {
            SysList objSysLst = null;
            if (!string.IsNullOrEmpty(listControlId))
            {
                objSysLst = (SysList)clsFindControl.pf_FindControl(objPage, listControlId);
                if (objSysLst != null)
                {
                    objSysLst.LstNo = strLstNo;
                }
            }

            if (!string.IsNullOrEmpty(toolbarControlId))
            {
                SysToolbar objSysToolbar = (SysToolbar)clsFindControl.pf_FindControl(objPage, toolbarControlId);
                if (objSysToolbar != null)
                {
                    objSysToolbar.LstNo = strLstNo;
                }
            }

            if (!string.IsNullOrEmpty(conditionControlId))
            {
                SysCondition objSysCondition = (SysCondition)clsFindControl.pf_FindControl(objPage, conditionControlId);
                if (objSysCondition != null)
                {
                    objSysCondition.LstNo = strLstNo;
                }
            }
            return objSysLst;
        }

        /// <summary>
        /// Get the list of sys_ContextMenu with SysToolbar
        /// </summary>
        /// <param name="objPage">Page</param>
        /// <param name="toolbarControlId">SysToolbar ID</param>
        /// <returns>List of Control Menu</returns>
        public static string GetContextMnuNo(Page objPage, string toolbarControlId)
        {
            string ContextMnuNo = string.Empty;
            SysToolbar objToolBar = (SysToolbar)clsFindControl.pf_FindControl(objPage, toolbarControlId);
            if (objToolBar != null)
            {
                ContextMnuNo = clsFindControl.GetContextMnuNo(objToolBar.MenuNo, objToolBar.MenuClass);
            }
            return ContextMnuNo;
        }

        /// <summary>
        /// Get the list of Sys_ContextMenu with MnuNo and MnuClass
        /// </summary>
        /// <param name="mnuNo">MnuNo</param>
        /// <param name="mnuClass">MnuClass</param>
        /// <returns>List of Control Menu</returns>
        public static string GetContextMnuNo(string mnuNo, string mnuClass)
        {
            string ContextMnuNo = string.Empty;
            if (!string.IsNullOrEmpty(mnuNo) && !string.IsNullOrEmpty(mnuClass))
            {
                DataTable rs = DataAccessHelper.ExecuteDataset("select ContextMnuNo from Sys_ContextMenu  WHERE (MnuNo = '" + mnuNo + "') and MnuClass='" + mnuClass + "' order by SeqNo").Tables[0];
                foreach (DataRow row in rs.Rows)
                {
                    ContextMnuNo += "," + row["ContextMnuNo"].ToString();
                }
                ContextMnuNo = ContextMnuNo.Substring(1);
            }
            return ContextMnuNo;
        }

        /// <summary>
        /// For the HTML Component get value from the hidden field at the screen
        /// IsValueA=A;IsValueB=B;
        /// </summary>
        /// <param name="strCustomizeExtField">Value of the hidden textbox of CustomizeExtField</param>
        /// <param name="strGetField">Field that want to get value</param>
        /// <param name="charSplit">SeperateSplit</param>
        /// <param name="charSplitValue">ValueSplit</param>
        /// <param name="strIsNull">IsNull value</param>
        /// <returns></returns>
        public static string GetValueByCustomizeExtField(string strCustomizeExtField, string strGetField, string charSplit, string charSplitValue, string strIsNull)
        {
            string strReturn = string.Empty;
            if (!string.IsNullOrEmpty(strIsNull))
            {
                strReturn = strIsNull;
            }

            string[] strSplit = strCustomizeExtField.Split(new string[] { charSplit }, StringSplitOptions.RemoveEmptyEntries);
            string[] strGetValue;
            foreach (string strValueList in strSplit)
            {
                strGetValue = strValueList.Split(new string[] { charSplitValue }, StringSplitOptions.RemoveEmptyEntries);
                if (string.Compare(strGetValue[0], strGetField, true) == 0)
                {
                    strReturn = strGetValue[1];
                    break;
                }
            }
            return strReturn;
        }

        #region IFCANET4.0
        /// <summary>
        /// Help to set the SysList.LstNo, SysToolBar.LstNo, SysCondition.LstNo
        /// </summary>
        /// <param name="objPage">Page</param>
        /// <param name="listControlId">SysList ID</param>
        /// <param name="toolbarControlId">SysToolBar ID</param>
        /// <param name="conditionControlId">SysCondition ID</param>
        /// <param name="strLstNo">LstNo</param>
        /// <returns>SysList Control</returns>
        public static SysList2 SetSysLstNo2(Page objPage, string listControlId, string toolbarControlId, string conditionControlId, string strLstNo)
        {
            SysList2 objSysLst = null;
            if (!string.IsNullOrEmpty(listControlId))
            {
                objSysLst = (SysList2)clsFindControl.pf_FindControl(objPage, listControlId);
                if (objSysLst != null)
                {
                    objSysLst.LstNo = strLstNo;
                }
            }

            if (!string.IsNullOrEmpty(toolbarControlId))
            {
                SysToolbar objSysToolbar = (SysToolbar)clsFindControl.pf_FindControl(objPage, toolbarControlId);
                if (objSysToolbar != null)
                {
                    objSysToolbar.LstNo = strLstNo;
                }
            }

            if (!string.IsNullOrEmpty(conditionControlId))
            {
                SysCondition objSysCondition = (SysCondition)clsFindControl.pf_FindControl(objPage, conditionControlId);
                if (objSysCondition != null)
                {
                    objSysCondition.LstNo = strLstNo;
                }
            }
            return objSysLst;
        }

        #endregion

        #region Standard Find Control for Customization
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

        public static string pf_GetParentName(Page objPage)
        {
            string parentName = objPage.AppRelativeTemplateSourceDirectory;
            return parentName.Replace("~/", "").Replace("/", "");
        }

        public static Control pf_FindControl(Control root, string id)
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
        #endregion
    }

    public static class clsPropertiesInfo
    {
        #region Dynamic Reflection properties
        public static bool PropertySet(object objMethod, string propName, object Value)
        {
            try
            {
                Type t = objMethod.GetType();
                foreach (PropertyInfo info in t.GetProperties())
                {
                    if (info.Name == propName && info.CanWrite)
                    {
                        info.SetValue(objMethod, Value, null);
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        }

        public static Object PropertyValue(this object obj, string name)
        {
            foreach (String part in name.Split('.'))
            {
                if (obj == null) { return null; }

                Type type = obj.GetType();
                PropertyInfo info = type.GetProperty(part);
                if (info == null) { return null; }

                obj = info.GetValue(obj, null);
            }
            return obj;
        }
        #endregion
    }
}
