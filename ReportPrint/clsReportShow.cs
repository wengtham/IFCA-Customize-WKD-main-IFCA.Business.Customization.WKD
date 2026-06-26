using IFCA.Business.Customization.WKD.Common;
using IFCA.Framework.Utility.DataAccess;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace IFCA.Business.Customization.WKD.ReportPrint
{
    public class clsReportShow
    {
        public string ReportParameter(System.Web.UI.Page objPage, IList<ReportParameter> objParameters, string objRptName)
        {
            string strNewRptName = objRptName;
            try
            {
                switch (objRptName)
                {
                    default:
                        break;
                };
            }
            catch
            {
            }

            return strNewRptName;
        }
    }
}
