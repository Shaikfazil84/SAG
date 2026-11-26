/************************************************************************

   Extended WPF Toolkit

   Copyright (C) 2010-2012 Xceed Software Inc.

   This program is provided to you under the terms of the Microsoft Public
   License (Ms-PL) as published at http://wpftoolkit.codeplex.com/license 

   This program can be provided to you by Xceed Software Inc. under a
   proprietary commercial license agreement for use in non-Open Source
   projects. The commercial version of Extended WPF Toolkit also includes
   priority technical support, commercial updates, and many additional 
   useful WPF controls if you license Xceed Business Suite for WPF.

   Visit http://xceed.com and follow @datagrid on Twitter.

  **********************************************************************/

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Xceed.Wpf.Toolkit.Primitives;
using Xceed.Wpf.Toolkit;

namespace Halliburton.Visualization
{
  public class HalDateTimeUpDown : DateTimeUpDown
  {
    protected override void OnFormatStringChanged( string oldValue, string newValue )
    {
      if( string.IsNullOrEmpty( newValue ))
      {
        return;
      }
      else
      {
          base.OnFormatStringChanged(oldValue, newValue);
      }
    }
    public HalDateTimeUpDown() :base()
    {
    }   
  }
}
