using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halliburton.Visualization
{
    public static class SperryUtils
    {
		public static Uri ConstructUri(string strUri)
		{
			try
			{
				if (strUri.StartsWith("ftp://"))
				{
					return new Uri(CleanStrFTPUri(strUri));
				}
			}
			catch { }
			return new Uri(strUri);
		}

		public static Uri ConstructUri(string strUri, UriKind uriKind)
		{
			try
			{
				if (strUri.StartsWith("ftp://"))
				{
					return new Uri(CleanStrFTPUri(strUri), uriKind);
				}
			}
			catch { }
			return new Uri(strUri, uriKind);
		}

		private static string CleanStrFTPUri(string strUri)
		{
			string ftp = "ftp://";
			string filePath = strUri.Substring(strUri.IndexOf(ftp) + ftp.Length).Replace("//", "/");
			return ftp + filePath;
		}

		public static string ProductRegistryBasePath
		{
			get
			{
				return "SOFTWARE\\IDAS";
			}
		}
	}
}
