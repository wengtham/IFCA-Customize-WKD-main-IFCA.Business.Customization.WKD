using IFCA.Business.Customization.WKD.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;

namespace IFCA.Business.Customization.WKD.Systems
{
    class clsSysOrganization
    {
        public bool Init(IFCA.Web.UI.Page objPage)
        {
            try
            {

                if (objPage != null)
                {
                    string strScript = string.Empty;

                    #region WKD-52
                    string applicationCode = objPage.Request.QueryString["ApplicationCode"];
                    strScript = @"
                            function f_getComp(id,treenodeid)
                            {
                                 document.all.ContentFrame.src = 'SysCompany_WKD.aspx?ApplicationCode=applicationCode&ID='+id+'&TreeNodeID='+treenodeid;
                                 document.all.ObjID.value = id;
                                 document.all.CurrentType.value = 'SysCompany_WKD.aspx';
                                 document.all.BseNo.value = 'CF.Account';
                                 document.all.LstNo.value = 'CF.Account.1';
                            }
                            ";

                    strScript = strScript.Replace("applicationCode", applicationCode);

                    String csName = "f_getComp";
                    Type csType = this.GetType();
                    ClientScriptManager cs = objPage.ClientScript;
                    if (!cs.IsClientScriptBlockRegistered(csType, csName))
                    {
                        StringBuilder csText = new StringBuilder();
                        csText.Append("<script type=\"text/javascript\"> ");
                        csText.Append(strScript);
                        csText.Append("</script>");
                        cs.RegisterStartupScript(csType, csName, csText.ToString());
                    }
                    #endregion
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