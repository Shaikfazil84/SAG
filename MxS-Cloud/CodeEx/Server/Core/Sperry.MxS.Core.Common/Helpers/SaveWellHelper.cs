using Newtonsoft.Json.Linq;
using Sperry.MxS.Core.Common.Helper;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.JsonDiff;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Sperry.MxS.Core.Common.Helpers
{
    public static class SaveWellHelper
    {
        public static UpdateWellPayload GetUpdateWellPayload(Well existingWell, Well updatedWell, string savingFrom, string email)
        {
            updatedWell.AddForeignKey();
            JObject existingJObj = existingWell.GetJObject(true);
            JObject newJObj = updatedWell.GetJObject(true);
            List<ChangeInfo> changes = GetJsonChanges(existingJObj, newJObj, email);

            WellUpdates wellUpdates = new WellUpdates()
            {
                EntitiesToAdd = changes.Where(a => a.ChangeType == ChangeType.Add).ToList(),
                EntitiesToDelete = changes.Where(a => a.ChangeType == ChangeType.Delete).ToList(),
                UpdateQuerys = GetSQLUpdateQueries(changes.Where(a => a.ChangeType == ChangeType.Update).ToList()),
            };

            UpdateWellPayload updateWellPayload = new UpdateWellPayload
            {
                WellId = updatedWell.Id,
                InsiteWellId = updatedWell.InsiteWellId,
                LockedBy = updatedWell.LockedBy,
                SaveFrom = savingFrom,
                Payload = GZipCompression.SerializeAndCompress(wellUpdates)
            };
            return updateWellPayload;
        }


        private static List<ChangeInfo> GetJsonChanges(JObject existingData, JObject newData, string email)
        {
            List<ChangeInfo> changes = new List<ChangeInfo>();
            CompareJsonObjects(existingData, newData, "Well", changes, email);
            return changes;
        }

        private static void CompareJsonObjects(JObject existingData, JObject newData, string currentPath, List<ChangeInfo> changes, string email = "", bool checkId = false)
        {
            if (checkId)
            {
                Guid existingDataId = existingData.Value<Guid>("Id");
                Guid newDataId = newData.Value<Guid>("Id");

                if (existingDataId != newDataId)
                {
                    changes.Add(new ChangeInfo(currentPath.Split('.').Last(), ChangeType.Delete, existingData.ToString(), "", existingDataId));
                    changes.Add(new ChangeInfo(currentPath.Split('.').Last(), ChangeType.Add, "", newData.ToString(), existingDataId));
                    return;
                }
            }

            foreach (var property in newData.Properties())
            {
                string propertyName = property.Name;
                //IgnorePropertiesHelper.ByProperty.TryGetValue(currentPath.Split('.').Last(), out List<string> value);
                //if (!propertyName.Equals("State") && !propertyName.Equals("$id") && !propertyName.Equals("$ref") && !value.Contains(propertyName))
                //{
                    string propertyPath = string.IsNullOrEmpty(currentPath) ? propertyName : currentPath + "." + propertyName;

                    if (existingData.TryGetValue(propertyName, out JToken value1))
                    {
                        JToken value2 = property.Value;

                        if (value1.Type == JTokenType.Null && value2.Type == JTokenType.Object)
                        {
                            changes.Add(new ChangeInfo(propertyPath.Split('.').Last(), ChangeType.Add, "", property.Value.ToString(), property.Value.Value<Guid>("Id")));
                        }
                        else if (value1.Type == JTokenType.Object && value2.Type == JTokenType.Null)
                        {
                            changes.Add(new ChangeInfo(propertyPath.Split('.').Last(), ChangeType.Delete, value1.ToString(), "", value1.Value<Guid>("Id")));
                        }
                        else if (!JToken.DeepEquals(value1, value2))
                        {
                            if (value2.Type == JTokenType.Object && value1.Type == JTokenType.Object)
                            {
                                CompareJsonObjects((JObject)value1, (JObject)value2, propertyPath, changes, checkId:true);
                            }
                            else if (value2.Type == JTokenType.Array && value1.Type == JTokenType.Array)
                            {
                                CompareJsonArrays((JArray)value1, (JArray)value2, propertyPath, changes);
                            }
                            else if (value2.Type == JTokenType.Date && (value1.Type == JTokenType.Date || value1.Type == JTokenType.Null))
                            {
                                string d1 = value1.ToString();
                                string d2 = value2.ToString();
                                if (d1 != d2)
                                {
                                    DateTime date2 = Convert.ToDateTime(value2);
                                    changes.Add(new ChangeInfo(propertyPath, ChangeType.Update, value1.ToString(), date2.ToString("MM-dd-yyyy HH:mm:ss.fff"), newData.Value<Guid>("Id")));
                                }
                            }
                            else if (propertyName == "LastEditedBy" && (value2.Type == JTokenType.Null || value2.ToString() == ""))
                            {
                                changes.Add(new ChangeInfo(propertyPath, ChangeType.Update, value1.ToString(), email, newData.Value<Guid>("Id")));
                            }
                            else
                            {
                                changes.Add(new ChangeInfo(propertyPath, ChangeType.Update, value1.ToString(), value2.ToString(), newData.Value<Guid>("Id")));
                            }
                        }
                    }
                    else
                    {
                        changes.Add(new ChangeInfo(propertyPath.Split('.').Last(), ChangeType.Add, "", property.Value.ToString(), property.Value.Value<Guid>("Id")));
                    }
                //}
            }
        }

        private static void CompareJsonArrays(JArray arr1, JArray arr2, string currentPath, List<ChangeInfo> changes)
        {
            Dictionary<Guid, JToken> dict = new Dictionary<Guid, JToken>();

            foreach (JToken item2 in arr2)
            {
                Guid id = item2.Value<Guid>("Id");
                dict[id] = item2;
            }

            foreach (JToken item1 in arr1)
            {
                Guid id = item1.Value<Guid>("Id");

                if (dict.TryGetValue(id, out JToken item2))
                {
                    if (item1.Type == JTokenType.Object && item2.Type == JTokenType.Object)
                    {
                        CompareJsonObjects((JObject)item1, (JObject)item2, currentPath, changes);
                    }
                    else if (item1.Type == JTokenType.Array && item2.Type == JTokenType.Array)
                    {
                        CompareJsonArrays((JArray)item1, (JArray)item2, currentPath, changes);
                    }
                    else if (!JToken.DeepEquals(item1, item2))
                    {
                        if (item2 == null)
                        {
                            changes.Add(new ChangeInfo(currentPath.Split('.').Last(), ChangeType.Delete, item1.ToString(), "", id));
                        }
                        else
                        {
                            changes.Add(new ChangeInfo(currentPath, ChangeType.Update, item1.ToString(), item2.ToString(), id));
                        }
                    }

                    dict.Remove(id);
                }
                else
                {
                    changes.Add(new ChangeInfo(currentPath.Split('.').Last(), ChangeType.Delete, item1.ToString(), "", id));
                }
            }

            foreach (JToken item2 in dict.Values)
            {
                changes.Add(new ChangeInfo(currentPath.Split('.').Last(), ChangeType.Add, "", item2.ToString(), item2.Value<Guid>("Id")));
            }
        }

        private static List<string> GetSQLUpdateQueries(List<ChangeInfo> changeInfos)
        {
            List<string> queries = new List<string>();
            Dictionary<string, List<ChangeInfo>> tableBasedChangeInfos = new Dictionary<string, List<ChangeInfo>>();

            foreach (ChangeInfo changeInfo in changeInfos)
            {
                string[] pathSplit = changeInfo.Path.Split('.');
                string tableName = "Well";

                if (pathSplit.Length > 1)
                {
                    PropertyNameHelper.PropertyToTableName.TryGetValue(pathSplit[pathSplit.Length - 2], out tableName);
                }

                string key = tableName + "|" + changeInfo.Id.ToString();

                if (tableBasedChangeInfos.TryGetValue(key, out List<ChangeInfo> existingChangeInfos))
                {
                    existingChangeInfos.Add(changeInfo);
                }
                else
                {
                    tableBasedChangeInfos[key] = new List<ChangeInfo> { changeInfo };
                }
            }

            foreach (KeyValuePair<string, List<ChangeInfo>> table in tableBasedChangeInfos)
            {
                string[] keySplit = table.Key.Split('|');
                string tableName = keySplit[0];

                StringBuilder queryBuilder = new StringBuilder();
                queryBuilder.Append($"UPDATE [{tableName}] SET ");

                List<string> updateStatements = new List<string>();

                foreach (ChangeInfo changeInfo in table.Value)
                {
                    string value = changeInfo.NewValue;

                    if (value == "")
                    {
                        value = "NULL";
                    }
                    else
                    {
                        value = value.Replace("'", "''").Replace("{", "{{").Replace("}", "}}");
                        value = $"'{value}'";
                    }

                    updateStatements.Add($"[{changeInfo.Path.Split('.').Last()}] = {value}");
                }

                queryBuilder.Append(string.Join(", ", updateStatements));
                queryBuilder.Append($" WHERE [Id] = '{keySplit[1]}';");

                queries.Add(queryBuilder.ToString());
            }

            return queries;
        }
    }
}
