using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Halliburton.Visualization
{
    public enum HalMessageBoxResult
    {     
        Cancel,
        Close,
        Yes,
        No,
        Ok
    }

    public enum HalMessageBoxButtons
    {
        YesNo,
        YesNoCancel,
        OKCancel,
        OKClose,
        OK,
        Close
    }

    public enum HalMessageBoxImage
    {
        Error,
        OK,
        Alert,
        Question,
        Default
    }

}
