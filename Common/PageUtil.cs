using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI;

namespace IFCA.Business.Customization.WKD.Common
{
    public class PageUtil
    {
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
    }
}
