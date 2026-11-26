using Energistics.DataAccess;
using Energistics.Etp.Common.Datatypes.ChannelData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Witsml200 = Energistics.DataAccess.WITSML200;

namespace Sperry.Witsml.Service.Models.ETP
{
    /// <summary>
    /// Provides extension methods that can be used with common Witsml types and interfaces.
    /// </summary>
    public static class Extensions
    {
        /// <summary>
        /// Initializes a new UID value if one was not specified.
        /// </summary>
        /// <typeparam name="T">The type of data object.</typeparam>
        /// <param name="dataObject">The data object.</param>
        /// <returns>The supplied UID if not null; otherwise, a generated UID.</returns>
        public static string NewUid<T>(this T dataObject) where T : IUniqueId
        {
            return string.IsNullOrEmpty(dataObject.Uid)
                ? Guid.NewGuid().ToString()
                : dataObject.Uid;
        }

        /// <summary>
        /// Initializes a new UUID value if one was not specified.
        /// </summary>
        /// <typeparam name="T">The type of data object.</typeparam>
        /// <param name="dataObject">The data object.</param>
        /// <returns>The supplied UUID if not null; otherwise, a generated UID.</returns>
        public static string NewUuid<T>(this T dataObject) where T : Witsml200.AbstractObject
        {
            return string.IsNullOrEmpty(dataObject.Uuid)
                ? Guid.NewGuid().ToString()
                : dataObject.Uuid;
        }

        /// <summary>
        /// Gets the value of the Version property for specified container object.
        /// </summary>
        /// <typeparam name="T">The data object type.</typeparam>
        /// <param name="dataObject">The data object.</param>
        /// <returns>The value of the Version property.</returns>
        public static string GetVersion<T>(this T dataObject) where T : IEnergisticsCollection
        {
            return (string)dataObject.GetType().GetProperty("Version")?.GetValue(dataObject, null);
        }

        /// <summary>
        /// Sets the value of the Version property for the specified container object.
        /// </summary>
        /// <typeparam name="T">The data object type.</typeparam>
        /// <param name="dataObject">The data object.</param>
        /// <param name="version">The version.</param>
        /// <returns>The data object instance.</returns>
        public static T SetVersion<T>(this T dataObject, string version) where T : IEnergisticsCollection
        {
            dataObject.GetType().GetProperty("Version")?.SetValue(dataObject, version);
            return dataObject;
        }

        /// <summary>
        /// Builds an emtpy Witsml query for the specified data object type and data schema version.
        /// </summary>
        /// <param name="connection">The Witsml connection.</param>
        /// <param name="type">The data object type.</param>
        /// <param name="version">The data schema version.</param>
        /// <returns>An <see cref="IEnergisticsCollection"/> instance.</returns>
        public static IEnergisticsCollection BuildEmptyQuery(this WITSMLWebServiceConnection connection, Type type, string version)
        {
            var method = connection?.GetType()
                .GetMethod("BuildEmptyQuery", BindingFlags.Static | BindingFlags.Public)?
                .MakeGenericMethod(type);

            var query = method?.Invoke(null, null) as IEnergisticsCollection;
            query?.SetVersion(version);

            return query;
        }

        /// <summary>
        /// Wraps the specified data object in a <see cref="List{TObject}"/>.
        /// </summary>
        /// <typeparam name="TObject">The type of data object.</typeparam>
        /// <param name="instance">The data object instance.</param>
        /// <returns>A <see cref="List{TObject}"/> instance containing a single item.</returns>
        public static List<TObject> AsList<TObject>(this TObject instance) where TObject : IUniqueId
        {
            return new List<TObject>() { instance };
        }

        /// <summary>
        /// Adds the item to the collection.
        /// </summary>
        /// <typeparam name="T">The item type.</typeparam>
        /// <param name="collection">The collection.</param>
        /// <param name="item">The item.</param>
        public static void Add<T>(this ICollection<T> collection, object item)
        {
            collection?.Add((T)item);
        }

        /// <summary>
        /// Adds the item to the collection.
        /// </summary>
        /// <typeparam name="T1">The item type.</typeparam>
        /// <typeparam name="T2">The base type.</typeparam>
        /// <param name="collection">The collection.</param>
        /// <param name="item">The item.</param>
        public static void Add<T1, T2>(this ICollection<T1> collection, T2 item) where T1 : T2
        {
            collection?.Add((T1)item);
        }

        /// <summary>
        /// Converts a nullable scaled index to an index nullable double value.
        /// </summary>
        /// <param name="index">The nullable scaled index.</param>
        /// <param name="scale">The scale factor value.</param>
        /// <param name="isTimeIndex">if set to <c>true</c> the index value is passed through, otherwise it is converted.</param>
        /// <returns>The converted index value</returns>
        public static double? IndexFromScale(this long? index, int scale, bool isTimeIndex = false)
        {
            return index?.IndexFromScale(scale, isTimeIndex);
        }

        /// <summary>
        /// Converts a scaled index to an index double value.
        /// </summary>
        /// <param name="index">The scaled index.</param>
        /// <param name="scale">The scale factor value.</param>
        /// <param name="isTimeIndex">if set to <c>true</c> the index value is passed through, otherwise it is converted.</param>
        /// <returns>The converted index value</returns>
        public static double IndexFromScale(this long index, int scale, bool isTimeIndex = false)
        {
            return isTimeIndex
                ? index
                : index * Math.Pow(10, -scale);
        }

        /// <summary>
        /// Converts a nullable index value to a nullable scaled long value.
        /// </summary>
        /// <param name="index">The nullable index value to be scaled.</param>
        /// <param name="scale">The scale factor value.</param>
        /// <param name="isTimeIndex">if set to <c>true</c> the index value is passed through, otherwise it is converted.</param>
        /// <returns>The converted, scaled index value</returns>
        public static long? IndexToScale(this double? index, int scale, bool isTimeIndex = false)
        {
            return index?.IndexToScale(scale, isTimeIndex);
        }

        /// <summary>
        /// Converts an index value to a scaled long value.
        /// </summary>
        /// <param name="index">The index value to be scaled.</param>
        /// <param name="scale">The scale factor value.</param>
        /// <param name="isTimeIndex">if set to <c>true</c> the index value is passed through, otherwise it is converted.</param>
        /// <returns>The converted, scaled index value</returns>
        public static long IndexToScale(this double index, int scale, bool isTimeIndex = false)
        {
            return Convert.ToInt64(
                (isTimeIndex
                    ? index
                    : index * Math.Pow(10, scale))
            );
        }

        /// <summary>
        /// Applies a time zone offset to the current <see cref="Timestamp"/> instance.
        /// </summary>
        /// <param name="value">The timestamp value.</param>
        /// <param name="offset">The offset time span.</param>
        /// <returns>A <see cref="DateTimeOffset"/> instance, or null.</returns>
        public static DateTimeOffset? ToOffsetTime(this Timestamp? value, TimeSpan? offset)
        {
            if (!value.HasValue || !offset.HasValue)
                return value;

            return ((DateTimeOffset)value.Value).ToOffsetTime(offset);
        }

        /// <summary>
        /// Converts the <see cref="Timestamp"/> to unix time microseconds.
        /// </summary>
        /// <param name="timestamp">The timestamp.</param>
        /// <returns>The timestamp in unix time microseconds</returns>
        public static long ToUnixTimeMicroseconds(this Timestamp timestamp)
        {
            return ((DateTimeOffset)timestamp).ToUnixTimeMicroseconds();
        }

        /// <summary>
        /// Converts the <see cref="Timestamp"/> to unix time microseconds.
        /// </summary>
        /// <param name="timestamp">The timestamp.</param>
        /// <returns>The timestamp in unix time microseconds</returns>
        public static long? ToUnixTimeMicroseconds(this Timestamp? timestamp)
        {
            return timestamp?.ToUnixTimeMicroseconds();
        }

        /// <summary>
        /// Gets the last changed date time in microseconds.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>The last changed date time in microseconds.</returns>
        public static long GetLastChangedMicroseconds(this Witsml200.AbstractObject entity)
        {
            return entity?.Citation?.LastUpdate?.ToUnixTimeMicroseconds() ?? 0;
        }
        public static int GetScale(this IChannelMetadataRecord record)
        {
            return record.Indexes.Cast<IIndexMetadataRecord>()
                       .FirstOrDefault()?
                       .Scale ?? 0;
        }

        /// <summary>
        /// Clone list object
        /// </summary>
        /// <typeparam name="T">The type of list</typeparam>
        /// <param name="listToClone">object instance</param>
        /// <returns></returns>
        public static IList<T> Clone<T>(this IList<T> listToClone) where T : ICloneable
        {
            return listToClone.Select(item => (T)item.Clone()).ToList();
        }

        /// <summary>
        /// Checks the passed <see cref="value"/> is Json string or not
        /// </summary>
        /// <param name="value">string</param>
        /// <returns>true/false</returns>
        public static bool IsJsonString(this string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;

            var json = value.Trim();

            return json.StartsWith("{") && json.EndsWith("}") ||
                   json.StartsWith("[") && json.EndsWith("]");
        }

        /// <summary>
        /// It returns double number after rounding up to defined precision
        /// </summary>
        /// <param name="number">Number</param>
        /// <param name="precision">Precision</param>
        /// <returns></returns>
        public static double RoundValueToPrecision(this object number, int precision)
        {
            return Math.Round(Convert.ToDouble(number), precision);
        }
    }
}
