using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IFCA.Business.Customization.WKD.Common
{
    /// <summary>
    /// ClsClientScript Helper for register client script
    /// _IsOverride=Y, Provide template [OverrideCsName]() to replace the override method name
    /// var {0} = {1};
    ///     {1} = {2};
    /// </summary>
    public class clsClientScript
    {
        private List<string> objOverrideList = new List<string>();

        #region Properties
        private Type _CsType;
        private ClientScriptManager _CsManager;

        private string _CsName = string.Empty;
        private StringBuilder _AdditionalScript;

        private string _Script = string.Empty;
        private string _IsOverride = "N";
        private string _OverrideCsName = string.Empty;

        private string[] _FormatObject;
        private string _FormattedScript = string.Empty;

        private System.Web.UI.Page _ObjPage;

        public Type CsType
        {
            get { return _CsType; }
            set { _CsType = value; }
        }

        public ClientScriptManager CsManager
        {
            get { return _CsManager; }
            set { _CsManager = value; }
        }

        public string CsName
        {
            get { return _CsName; }
            set
            {
                Clear();
                _CsName = value;
            }
        }

        /// <summary>
        /// IsOverride=Y
        /// Please put in the [OverrideCsName] inside the script, this will trigger the original method
        /// </summary>
        public string IsOverride
        {
            get { return _IsOverride; }
            set
            {
                if (value.ToUpper() == "Y" && !string.IsNullOrEmpty(CsName))
                {
                    _OverrideCsName = "Org_" + CsName + (GetOverrideCsNameId("Org_" + CsName) + 1);
                    objOverrideList.Add(OverrideCsName);
                }
                _IsOverride = value;
            }
        }
        public string OverrideCsName
        {
            get { return _OverrideCsName; }
        }

        /// <summary>
        /// Value to be replace at the script {n}
        /// </summary>
        public string[] FormatObject
        {
            get { return _FormatObject; }
            set { _FormatObject = value; }
        }

        /// <summary>
        /// For register additional script to be load as RegisterClientScriptBlock
        /// before register the script
        /// </summary>
        public StringBuilder AdditionalScript
        {
            get { return _AdditionalScript = InitStrBuilder(_AdditionalScript); }
            set { _AdditionalScript = value; }
        }

        /// <summary>
        /// IsOverride=Y
        /// Please put in the [OverrideCsName] inside the script, this will trigger the original method
        /// </summary>
        public string Script
        {
            get { return _Script; }
            set
            {
                _FormattedScript = string.Empty;
                _Script = value;
            }
        }
        public System.Web.UI.Page ObjPage
        {
            get { return _ObjPage; }
            set
            {
                _ObjPage = value;
            }
        }

        /// <summary>
        /// Script after formatted
        /// </summary>
        public string FormattedScript
        {
            get
            {
                if (string.IsNullOrEmpty(_FormattedScript))
                {
                    #region String.Format script based on FormatObject
                    _FormattedScript = _Script;
                    if (FormatObject != null)
                    {
                        _FormattedScript = Format(_FormattedScript, FormatObject);
                    }
                    #endregion

                    #region Override Script Template Format
                    if (IsOverride.ToUpper() == "Y")
                    {
                        StringBuilder strOverrideTemplate = new StringBuilder();
                        strOverrideTemplate.AppendLine("var {0} = {1};");
                        strOverrideTemplate.AppendLine("    {1} = {2};");

                        _FormattedScript = Format(strOverrideTemplate.ToString(), new string[] { OverrideCsName, CsName, _FormattedScript });
                        _FormattedScript = _FormattedScript.Replace("[OverrideCsName]", OverrideCsName + ".apply(this, arguments);");
                    }
                    #endregion
                }
                return _FormattedScript;
            }
        }
        #endregion

        #region Constructor
        public clsClientScript()
        {

        }
        /// <summary>
        /// Already define CsManager,CsType base on objPage
        /// </summary>
        /// <param name="objPage"></param>
        public clsClientScript(System.Web.UI.Page objPage)
        {
            ObjPage = objPage;
            CsManager = objPage.ClientScript;
            CsType = objPage.GetType();
        }

        /// <summary>
        /// Already define CsManager,CsType base on objPage
        /// </summary>
        /// <param name="objPage"></param>
        public clsClientScript(IFCA.Web.UI.Page objPage)
        {
            ObjPage = objPage;
            CsManager = objPage.ClientScript;
            CsType = objPage.GetType();
        }

        /// <summary>
        /// Already define CsManager,CsType base on objPage
        /// </summary>
        /// <param name="objPage"></param>
        public clsClientScript(System.Web.UI.UserControl objPage)
        {
            CsManager = objPage.Page.ClientScript;
            CsType = objPage.GetType();
        }
        #endregion

        #region Public Method
        public void Clear()
        {
            _CsName = string.Empty;
            _IsOverride = "N";
            _OverrideCsName = string.Empty;
            _Script = string.Empty;
            _AdditionalScript = null;
            _FormattedScript = string.Empty;
            _FormatObject = null;
        }

        /// <summary>
        /// Use for RegisterStartupScript
        /// </summary>
        /// <returns>Status of Register Script</returns>
        public string RegisterStartupScript()
        {
            string strReturn = string.Empty;
            string strRegisterCsName = CheckRegisterCsName();
            if (!_CsManager.IsStartupScriptRegistered(CsType, strRegisterCsName))
            {
                RegisterAdditionalScript();
                StringBuilder _StrBuilderCS = new StringBuilder();
                _StrBuilderCS.AppendLine("<script language=\"javascript\" type=\"text/javascript\">");
                _StrBuilderCS.AppendLine(FormattedScript);
                _StrBuilderCS.AppendLine("</script>");
                CsManager.RegisterStartupScript(CsType, strRegisterCsName, _StrBuilderCS.ToString());
                strReturn = "RegisterStartupScript Success:" + strRegisterCsName;
            }
            else
            {
                strReturn = "RegisterStartupScript Fail:" + strRegisterCsName;
            }
            return strReturn;
        }

        /// <summary>
        /// Use for RegisterClientScriptBlock
        /// </summary>
        /// <returns>Status of Register Script</returns>
        public string RegisterClientScriptBlock()
        {
            string strReturn = string.Empty;
            string strRegisterCsName = CheckRegisterCsName();
            if (!_CsManager.IsClientScriptBlockRegistered(CsType, strRegisterCsName))
            {
                RegisterAdditionalScript();
                StringBuilder _StrBuilderCS = new StringBuilder();
                _StrBuilderCS.AppendLine("<script language=\"javascript\" type=\"text/javascript\"> ");
                _StrBuilderCS.AppendLine(FormattedScript);
                _StrBuilderCS.AppendLine("</script>");
                CsManager.RegisterClientScriptBlock(CsType, strRegisterCsName, _StrBuilderCS.ToString());
                strReturn = "RegisterClientScriptBlock Success:" + strRegisterCsName;
            }
            else
            {
                strReturn = "RegisterClientScriptBlock Fail:" + strRegisterCsName;
            }
            return strReturn;
        }

        /// <summary>
        /// Register Customize Button Accessright Script
        /// CustomizeSetButtonAcc('ContextMenuNo',0);
        /// CustomizeSetButtonAcc('ContextMenuNo',1);
        /// 'ContextMenuNo' - ContextMenuNo that want to be set
        /// 0 - Disabled
        /// 1 - Enabled
        /// </summary>
        /// <returns></returns>
        public string RegisterCustomizeButtonAccScript(string objToolBarId)
        {
            string ContextMnuNo = clsFindControl.GetContextMnuNo(ObjPage, objToolBarId);
            string strReturn = string.Empty;
            string strRegisterCsName = "CustomizeSetButtonAcc";
            string strCustomizeButtonAccScript = @"function CustomizeSetButtonAcc(PubPriveSet, Acc)
                                                   {
                                                     try {
                                                            var ctxMenu = '" + ContextMnuNo + @"';
                                                            var isCtxMenu = 'Y';
                                                            var currMenu = ctxMenu.split(',');
                                                            if(ctxMenu == '')
                                                            {
                                                                isCtxMenu = 'N';
                                                            }
                                                            var isPubPrive = 'Y';
                                                            if (typeof PubPrive == 'undefined') {
                                                                isPubPrive = 'N';
                                                            }
                                                           
                                                            var currPubPrive = '';
                                                            if(isPubPrive == 'Y')
                                                            {
                                                                currPubPrive = PubPrive.split('');
                                                            }

                                                            var setMenu = PubPriveSet.split(',');
                                                            for(var iSet=0;iSet<setMenu.length; iSet++)
                                                            {
                                                                if(isCtxMenu == 'Y')
                                                                {
                                                                    for(var iCurr=0;iCurr<currMenu.length; iCurr++)
                                                                    {
                                                                        if(currMenu[iCurr] != '_accessdenied')
                                                                        {
                                                                            if(currMenu[iCurr].toLowerCase()==setMenu[iSet].toLowerCase())
                                                                            {
                                                                                if(document.getElementById(setMenu[iSet])!=null)
                                                                                {
                                                                                    document.getElementById(setMenu[iSet]).disabled=Acc;
                                                                                    if(isPubPrive == 'Y')
                                                                                    {                                                                            
                                                                                        currPubPrive[iCurr] = Acc;
                                                                                    }
                                                                                    break;
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    if(document.getElementById(setMenu[iSet])!=null)
                                                                    {
                                                                        document.getElementById(setMenu[iSet]).disabled=Acc;
                                                                        continue;
                                                                    }
                                                                }
                                                            }
                                                            
                                                            if (isCtxMenu == 'Y' && isPubPrive == 'Y') {
                                                                PubPrive = currPubPrive.join('');
                                                            }
                                                      }catch (ex) {}
                                                    }";

            if (!_CsManager.IsClientScriptBlockRegistered(CsType, strRegisterCsName))
            {
                StringBuilder _StrBuilderCS = new StringBuilder();
                _StrBuilderCS.AppendLine("<script language=\"javascript\" type=\"text/javascript\"> ");
                _StrBuilderCS.AppendLine(strCustomizeButtonAccScript);
                _StrBuilderCS.AppendLine("</script>");
                CsManager.RegisterClientScriptBlock(CsType, strRegisterCsName, _StrBuilderCS.ToString());
                strReturn = "RegisterClientScriptBlock Success:" + strRegisterCsName;
            }
            else
            {
                strReturn = "RegisterClientScriptBlock Fail:" + strRegisterCsName;
            }
            return strReturn;
        }

        /// <summary>
        /// Register Script for SetCustomizeExtField
        /// </summary>
        /// <param name="objCustomizeExtFieldId">HiddenFieldID</param>
        /// <returns></returns>
        public string RegisterSetCustomizeExtFieldScript(string objCustomizeExtFieldId)
        {
            string strReturn = string.Empty;
            string strRegisterCsName = "SetCustomizeExtField";
            string strCustomizeExtFieldScript = @"function SetCustomizeExtField(objField, objValue, objSplit, objSplitValue) {
                                                        var currCustomizeExtField = document.getElementById('" + objCustomizeExtFieldId + @"').value;
                                                        var newCustomizeExtField = '';
                                                        var isFound = 'N';

                                                        var varSplit = currCustomizeExtField.split(objSplit);
                                                        varSplit = $.grep(varSplit, function(n) { return (n) });
                                                        for (iSplitIdx = 0; iSplitIdx < varSplit.length; iSplitIdx++) {
                                                            var varGetValue = varSplit[iSplitIdx].split(objSplitValue);
                                                            varGetValue = $.grep(varGetValue, function(n) { return (n) });

                                                            if (varGetValue[0] == objField) {
                                                                newCustomizeExtField += objField + objSplitValue + objValue + objSplit;
                                                                isFound = 'Y';
                                                            }
                                                            else {
                                                                newCustomizeExtField += varSplit[iSplitIdx] + objSplit;
                                                            }
                                                        }
                                                        if (isFound == 'N') {
                                                            newCustomizeExtField += objField + objSplitValue + objValue + objSplit;
                                                        }
                                                        document.getElementById('" + objCustomizeExtFieldId + @"').value = newCustomizeExtField;
                                                    }";

            if (!_CsManager.IsClientScriptBlockRegistered(CsType, strRegisterCsName))
            {
                StringBuilder _StrBuilderCS = new StringBuilder();
                _StrBuilderCS.AppendLine("<script language=\"javascript\" type=\"text/javascript\"> ");
                _StrBuilderCS.AppendLine(strCustomizeExtFieldScript);
                _StrBuilderCS.AppendLine("</script>");
                CsManager.RegisterClientScriptBlock(CsType, strRegisterCsName, _StrBuilderCS.ToString());
                strReturn = "RegisterClientScriptBlock Success:" + strRegisterCsName;
            }
            else
            {
                strReturn = "RegisterClientScriptBlock Fail:" + strRegisterCsName;
            }
            return strReturn;
        }
        #endregion

        #region Private Method
        private StringBuilder InitStrBuilder(StringBuilder strBuilder)
        {
            if (strBuilder == null)
            {
                strBuilder = new StringBuilder();
            }
            return strBuilder;
        }

        /// <summary>
        /// Use for get the overrideMethodId
        /// Org_Test1, Org_Test2
        /// </summary>
        /// <param name="strOverrideCsName"></param>
        /// <returns></returns>
        private int GetOverrideCsNameId(string strOverrideCsName)
        {
            string findStr = string.Empty;
            foreach (string findLst in objOverrideList)
            {
                if (findLst.StartsWith(strOverrideCsName))
                {
                    findStr = findLst;
                }
            }

            int intCount = 0;
            if (!String.IsNullOrEmpty(findStr))
            {
                Int32.TryParse(findStr.Replace(strOverrideCsName, string.Empty), out intCount);
            }

            return intCount;
        }

        private string CheckRegisterCsName()
        {
            string strReturn = CsName;
            if (IsOverride.ToUpper() == "Y")
            {
                strReturn = OverrideCsName;
            }
            return strReturn;
        }

        /// <summary>
        /// Use for Replace the {n} at the script
        /// </summary>
        /// <param name="strScript"></param>
        /// <param name="objFormatItem">string[] object to replace</param>
        /// <returns></returns>
        private string Format(string strScript, string[] objFormatItem)
        {
            string strFormatScript = strScript;
            int TotalItem = objFormatItem.Length;

            for (int i = 0; i < TotalItem; i++)
            {
                strFormatScript = strFormatScript.Replace("{" + i + "}", objFormatItem[i].ToString());
            }
            return strFormatScript;
        }

        /// <summary>
        /// Register additional script at block
        /// </summary>
        private void RegisterAdditionalScript()
        {
            StringBuilder _StrBuilderCS = new StringBuilder();
            if (_AdditionalScript != null && _AdditionalScript.Length > 0)
            {
                _StrBuilderCS.AppendLine(AdditionalScript.ToString());
                CsManager.RegisterClientScriptBlock(CsType, CsName + "AdditionalScript", _StrBuilderCS.ToString());
            }
        }
        private static string GenerateNewURL(string strNewURL, string strCurrQuery, string strFromPage)
        {
            string strNewUrlLink = string.Empty;

            if (!string.IsNullOrEmpty(strNewURL))
            {
                if (string.IsNullOrEmpty(strCurrQuery))
                {
                    //If current not have query paramter
                    strNewUrlLink = strNewURL + "?Frm=" + strFromPage;
                }
                else
                {
                    //Already have query parameter
                    strNewUrlLink = strNewURL + strCurrQuery + "&Frm=" + strFromPage;
                }
            }
            return strNewUrlLink;
        }
        #endregion

        #region Static Public Method
        public static bool TransferToNewURL(System.Web.UI.Page objPage, string strTransferType, string strNewURL, string strFromPage)
        {
            string strNewUrlLink = string.Empty;
            bool boolResult = false;

            try
            {
                if (string.IsNullOrEmpty(strTransferType))
                    strTransferType = "Transfer";

                //Generate the new url to transfer
                strNewUrlLink = GenerateNewURL(strNewURL, objPage.Request.Url.Query, strFromPage);

                #region Execution of the transfer
                //http://stackoverflow.com/questions/224569/server-transfer-vs-response-redirect
                //https://support.microsoft.com/en-us/kb/312629
                if (!string.IsNullOrEmpty(strNewUrlLink))
                {
                    switch (strTransferType.ToUpper())
                    {
                        case "TRANSFER":
                        case "TRANSFERWITHTRUE":
                            objPage.Server.TransferRequest(strNewUrlLink, true);
                            break;
                        case "TRANSFERWITHFALSE":
                            objPage.Server.TransferRequest(strNewUrlLink, false);
                            break;
                        case "REDIRECT":
                        case "REDIRECTWITHFALSE":
                            objPage.Response.Redirect(strNewUrlLink, false);
                            break;
                        case "REDIRECTWITHTRUE":
                            objPage.Response.Redirect(strNewUrlLink, true);
                            break;
                        case "EXECUTE":
                        case "EXECUTEWITHTRUE":
                            //Transfer to new page with current page element still can access
                            objPage.Server.Execute(strNewUrlLink);
                            break;
                        case "EXECUTEWITHFALSE":
                            //Transfer to new page without change on the url link
                            objPage.Server.Execute(strNewUrlLink, false);
                            break;
                    }
                }
                #endregion

                boolResult = true;
            }
            catch (Exception ex)
            {
                boolResult = false;
            }
            return boolResult;
        }
        #endregion
    }
}