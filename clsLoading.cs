using IFCA.Business.Customization.WKD.Common;
using System;

namespace IFCA.Business.Customization.WKD
{
    class clsLoading
    {

        public bool Init(System.Web.UI.Page objPage)
        {
            try
            {
                // Add diagnostic logging to help troubleshoot
                string pageName = objPage != null ? objPage.GetType().Name : "null";
                string pageUrl = objPage != null ? objPage.Request.Url.AbsolutePath : "null";
                System.Diagnostics.Debug.WriteLine($"clsLoading.Init called - PageType: {pageName}, URL: {pageUrl}");

                if (objPage != null)
                {
                    clsClientScript objPageClient = new clsClientScript(objPage);
                    objPageClient = new clsClientScript(objPage);

                    #region f_init
                    objPageClient.CsName = "f_init_override";
                    objPageClient.IsOverride = "N";

                    // Get values that need to be injected into JavaScript
                    string sessionID = objPage.Request.Cookies["IFCA.NET_SessionId"]?.Value ?? "";
                    string appName = System.Web.Hosting.HostingEnvironment.ApplicationVirtualPath.Substring(1);
                    string themesCurrentValue = "";

                    // Get SysThemes.Current value using reflection
                    try
                    {
                        var sysThemesType = Type.GetType("IFCA.Framework.UI.SysThemes, IFCA.Framework.UI");
                        if (sysThemesType != null)
                        {
                            var currentProperty = sysThemesType.GetProperty("Current", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                            if (currentProperty != null)
                            {
                                themesCurrentValue = currentProperty.GetValue(null) as string ?? "default";
                            }
                        }
                    }
                    catch
                    {
                        themesCurrentValue = "default";
                    }

                    String strScript1 = @"// Override f_init and intercept body.onload to disable session check
                    function f_init() {{
                        var SessionID = ""{0}"";
                        var AppName = ""{1}"";

                        // Multi-browser session check disabled to allow multiple browser instances
                        //if (SessionID == localStorage.getItem(AppName + ""_Session"")) {{
                        //    opentruloadingpage = true;
                        //    window.location.href = ""about:blank"";
                        //    alert(""App with same session already opened."");
                        //    return;
                        //}}

                        //localStorage.setItem(AppName + ""_Session"", SessionID);

                        var isOpera = !!window.opera || navigator.userAgent.indexOf(' OPR/') >= 0;
                        var isFirefox = typeof InstallTrigger !== 'undefined';
                        var isSafari = /constructor/i.test(window.HTMLElement) || (function (p) {{ return p.toString() === ""[object SafariRemoteNotification]""; }})(!window['safari'] || (typeof safari !== 'undefined' && safari.pushNotification));
                        var isIE = /*@cc_on!@*/false || !!document.documentMode;
                        var isEdge = !isIE && !!window.StyleMedia;
                        var isChrome = !!window.chrome && !!window.chrome.webstore;
                        var isBlink = (isChrome || isOpera) && !!window.CSS;

                        //if (isIE) {{
                        //    document.getElementById(""sysmain"").style.height = ""100%"";
                        //}} else {{
                        //    document.getElementById(""sysmain"").style.height = ""97.9%"";
                        //}}

                        function getQueryParam(name) {{
                            var url = window.location.search.substring(1);
                            var params = url.split('&');
                            for (var i = 0; i < params.length; i++) {{
                                var param = params[i].split('=');
                                if (param[0] === name) {{
                                    return decodeURIComponent(param[1]);
                                }}
                            }}
                            return """";
                        }}

                        var page = getQueryParam(""page"");
                        if (page != """") 
                        {{
                            switch (page) 
                            {{
                                 case ""home"":
                                 case ""portal"":
                                 case ""knowledge"":
                                 case ""document"":
                                 case ""calendar"":
                                 case ""assign"":
                                 case ""subs"":
                                 case ""form"":
                                 case ""newalert"":
                                 case ""newwait"":
                                 case ""newmail"":
                                 case ""newtask"":
                                          document.getElementById(""sysmain"").src = ""Themes/{2}/SysMainIM.aspx?page="" + page + ""&availWidth="" + screen.availWidth + ""&availHeight="" + screen.availHeight;
                                          break;
                                 case ""other"":
                                          var urlStr = window.location.toString();
                                          var otherUrlIndex = urlStr.indexOf(""otherUrl="");
                                          var otherurl = """";
                                          if (otherUrlIndex >= 0) {{
                                              otherurl = urlStr.substring(otherUrlIndex + 9);
                                          }}
                                          document.getElementById(""sysmain"").src = ""Themes/{2}/SysMainIM.aspx?page="" + page + ""&otherUrl="" + otherurl + ""&availWidth="" + screen.availWidth + ""&availHeight="" + screen.availHeight;
                                     break;
                            }}
                        }}
                        else 
                        {{
                            document.getElementById(""sysmain"").src = ""Themes/{2}/SysMain2.aspx?availWidth="" + screen.availWidth + ""&availHeight="" + screen.availHeight;
                        }}

                        if (typeof handle === 'function') {{
                            document.onkeydown = handle;
                        }}
                    }}";

                    // Format the script with actual values
                    strScript1 = string.Format(strScript1, sessionID, appName, themesCurrentValue);

                    // Use DOMContentLoaded to override before body.onload fires
                    string wrapperScript = @"
                    // Execute as soon as DOM is ready (before body.onload)
                    document.addEventListener('DOMContentLoaded', function() {{
                        // Define our custom f_init function
                        " + strScript1 + @"

                        // Remove the body onload attribute to prevent the inline f_init from being called
                        if (document.body && document.body.getAttribute('onload')) {{
                            document.body.removeAttribute('onload');
                        }}

                        // Call our custom f_init immediately
                        if (typeof f_init === 'function') {{
                            f_init();
                        }}
                    }});";

                    objPage.ClientScript.RegisterClientScriptBlock(
                        objPage.GetType(),
                        "f_init_override",
                        wrapperScript,
                        true);  // Add script tags automatically

                    // Handle OAIM PageMode RemindScript separately
                    string pageMode = objPage.Request.QueryString["PageMode"];
                    if (pageMode == "OAIM")
                    {
                        // Get RemindScript from page property using reflection
                        var remindScriptProperty = objPage.GetType().GetProperty("RemindScript",
                            System.Reflection.BindingFlags.Public |
                            System.Reflection.BindingFlags.NonPublic |
                            System.Reflection.BindingFlags.Instance);

                        if (remindScriptProperty != null)
                        {
                            string remindScript = remindScriptProperty.GetValue(objPage) as string;
                            if (!string.IsNullOrEmpty(remindScript))
                            {
                                objPage.ClientScript.RegisterStartupScript(
                                    objPage.GetType(),
                                    "RemindScript",
                                    remindScript,
                                    false);
                            }
                        }
                    }
                    #endregion
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}