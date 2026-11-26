using System;
using System.Data;

namespace Sperry.MxS.CoordSys.Common.Extensions
{
    public static class DataSetExtensions
    {
		public static bool DataTableExists(this DataSet dataset, string tableName)
		{
			if (dataset == null)
			{
				throw new ArgumentNullException("value");
			}

			if (dataset.Tables.Count == 0)
			{
				return false;
			}

			if (dataset.Tables.Contains(tableName))
			{
				return true;
			}

			return false;
		}
		public static DataTable GetDataTable(this DataSet dataset, string tableName)
		{
			if (dataset == null)
			{
				throw new ArgumentNullException("value");
			}

			if (dataset.Tables.Count == 0)
			{
				return null;
			}

			if (dataset.Tables.Contains(tableName))
			{
				return dataset.Tables[tableName];
			}

			return null;
		}

	}
}
