using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.CustomProperties;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Hal.Core.StringExtensions;
using Hal.Core.XML;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml;
using System.Xml.Linq;
using Condition = Sperry.MxS.Reporting.ReportDoc.Lib.Condition;
using Bold = DocumentFormat.OpenXml.Wordprocessing.Bold;
using Color = DocumentFormat.OpenXml.Wordprocessing.Color;
using DataTable = System.Data.DataTable;
using Drawing = DocumentFormat.OpenXml.Wordprocessing.Drawing;
using FontSize = DocumentFormat.OpenXml.Wordprocessing.FontSize;
using Hyperlink = DocumentFormat.OpenXml.Wordprocessing.Hyperlink;
using Justification = DocumentFormat.OpenXml.Wordprocessing.Justification;
using JustificationValues = DocumentFormat.OpenXml.Wordprocessing.JustificationValues;
using OXmlDrawing = DocumentFormat.OpenXml.Drawing;
using OXmlPIC = DocumentFormat.OpenXml.Drawing.Pictures;
using OXmlTable = DocumentFormat.OpenXml.Wordprocessing.Table;
using OXmlWordProc = DocumentFormat.OpenXml.Drawing.Wordprocessing;
using Paragraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using ParagraphProperties = DocumentFormat.OpenXml.Wordprocessing.ParagraphProperties;
using Path = System.IO.Path;
using Run = DocumentFormat.OpenXml.Wordprocessing.Run;
using RunProperties = DocumentFormat.OpenXml.Wordprocessing.RunProperties;
using Text = DocumentFormat.OpenXml.Wordprocessing.Text;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Reporting.ReportDoc.Interface;
using Sperry.MxS.Reporting.ReportDoc.Lib;
using Sperry.MxS.Reporting.ReportDoc;
using Sperry.MxS.Reporting.ReportDoc.Extensions;
using System.Net.Mime;
using Sperry.MxS.Reporting.Control.Lib.Chart;
using Sperry.MxS.Reporting.Control.Lib;
using Sperry.MxS.Reporting.Control.Forms;
using Sperry.MxS.Reporting.Infrastructure.Extensions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.Data.Common;
using Sperry.MxS.Reporting.Common.Interfaces.IServiceManager;
using Sperry.MxS.Reporting.Common.Constants.Routes.DataProvider;
using System.Xml.Serialization;
using Sperry.MxS.Core.Common.Models.Results;
using ScottPlot;
using Colors = ScottPlot.Colors;
using ScottPlot.Plottables;
using Infragistics.Controls.Charts;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Units;
using Sperry.MxS.Reporting.Common.Enums;
using ScottPlot.Colormaps;

namespace Hal.Core.ReportDoc.ReportGenerator
{
    /// <summary>
    /// ReportDoc Class - Main Word Document Reporing Class for the Common Ground .NET Framework
    /// </summary>
    /// <remarks>Report Generator uses the creates a new word document using the Template and Datasource provided</remarks>
    public class OpenXMLReportGenerator : BaseReportGenerator, IMxSInitializeReportDoc
    {
        // ************************************* STRUCTURES **************************************
        #region "Structures"
        #endregion

        // *************************************** ENUMS *****************************************
        #region "Enums"
        #endregion

        // ************************************ DLL IMPORTS **************************************
        #region "DLL Imports"
        #endregion

        // ********************************** PRIVATE VARIABLES **********************************
        #region "Private Variables"
        private const decimal PIXEL_TO_EMU = 9525;

        private WordprocessingDocument _doc;
        private string _docText;
        private readonly static List<XmlNodeList> _reportDocPropertyList = new List<XmlNodeList>();

        static List<TableJoin> tableJoins = new List<TableJoin>();
        static List<TableGrp> tableGroups = new List<TableGrp>();
        private List<string> ConditionsRemoveList = new List<string>();

        #endregion

        // ********************************* PROTECTED VARIABLES *********************************
        #region "Protected Variables"
        #endregion

        // ************************************** EVENTS *****************************************
        #region "Events"
        #endregion

        // ************************************* DELEGATES ***************************************
        #region "Delegates"
        #endregion

        // ************************************* PROPERTIES **************************************
        #region "Properties"

        /// <summary>
        /// IsDocumentProtected - Boolean Operator indicating if the current document is to be Locked from edits
        /// </summary>
        public bool IsDocumentProtected { get; set; }

        /// <summary>
        /// DocumentProtectedPassword - Password used to protect the current document from edits
        /// </summary>
        public string DocumentProtectedPassword { get; set; }

        #endregion

        // ************************************ CONSTRUCTORS *************************************
        #region "Constructors"

        /// <summary>
        /// OpenXMLReportGenerator - Open XML Report Generator Constructor
        /// </summary>
        public OpenXMLReportGenerator()
        {
        }

        private readonly ILogger _logger;
        private readonly ILoggerFactory _loggerFactory;
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;

        /// <summary>
        /// OpenXMLReportGenerator - Open XML Report Generator Constructor
        /// </summary>
        /// <param name="templatepath">String path for the location of the Report Template</param>
        /// <param name="savepath">Save Location of Exported File,  If left null file will save in users appData\Local\temp folder</param>
        /// <param name="enableLog"></param>
        /// <param name="docType">HalReport.FileFormatType - defaults to 'Docx'</param>
        /// <remarks>Open XML Report Generator Constructor</remarks>
        public OpenXMLReportGenerator(string templatepath, string savepath, bool enableLog, IMxSDataProviderCommunicator dataProviderCommunicator, MxSFileFormatType docType = MxSFileFormatType.Docx, ILoggerFactory loggerFactory = null)
        {
            if (loggerFactory != null)
            {
                _logger = loggerFactory.CreateLogger<OpenXMLReportGenerator>();
            }
            _loggerFactory = loggerFactory;
            InitializeReportDoc(templatepath, savepath, enableLog, docType);
            _dataProviderCommunicator = dataProviderCommunicator;
        }
        #endregion

        // ************************************ DESTRUCTORS **************************************
        #region "Destructors"
        #endregion

        // *********************************** PUBLIC METHODS ************************************
        #region "Public Methods"

        /// <summary>
        /// Initialize Report Doc
        /// </summary>
        /// <param name="templatepath"></param>
        /// <param name="savepath"></param>
        /// <param name="docType"></param>
        /// <param name="enableLog"></param>
        public void InitializeReportDoc(string templatepath, string savepath, bool enableLog, MxSFileFormatType docType = MxSFileFormatType.Docx)
        {
            try
            {
                //bIsMasterReport = !string.IsNullOrEmpty(savepath);
                AddinBase.ErrorMessages = new List<string>();
                if (!WinFileSystem.Exists(templatepath))
                    throw new FileNotFoundException();

                string fileName = WinFileSystem.GetFileName(templatepath);
                Extension = WinFileSystem.GetExtension(templatepath);

                FileFormatType = docType;

                if (fileName != null && Extension != null)
                {
                    fileName = fileName.Replace(" ", "_");

                    SaveLocation = string.IsNullOrEmpty(savepath) ? Path.Combine(SavePath, fileName.Replace(Extension, "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + Extension)) : savepath;

                    TemplatePath = templatepath;
                    SavePath = WinFileSystem.GetDirectoryName(string.IsNullOrEmpty(savepath) ? SaveLocation : savepath);

                    string randomName = Path.GetRandomFileName();
                    NewFileLocation = WinFileSystem.Copy(TemplatePath, Path.Combine(SavePath, randomName.Replace(WinFileSystem.GetExtension(randomName), Extension)));

                    //AddInUtil.RemoveDependency(NewFileLocation);
                    GetDocument(NewFileLocation);

                }
            }
            catch (Exception exception)
            {
                _logger.LogCritical(exception, "Error on InitializeReportDoc");
                //LoggingSingleton.Instance.LogMessage(exception, enableLog);
                AddinBase.ErrorMessages.Add(exception.Message);
            }

        }


        /// <summary>
        /// CreateReport Method - Creates the report using the provided XML Data file
        /// </summary>
        /// <param name="xmlDataFile">String - Full Path and File name of XML File containing report data</param>
        /// <param name="chartInfo"></param>
        /// <remarks>Creates the report using the provided XML Data file</remarks>
        /// <returns>HalReport</returns>
        public HalReport CreateReport(string xmlDataFile, IEnumerable<ChartInfo> chartInfo)
        {
            return CreateReport(xmlDataFile, true, chartInfo);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlDataFile"></param>
        /// <param name="enableLog"></param>
        /// <param name="chartInfo"></param>
        /// <returns></returns>
        public HalReport CreateReport(string xmlDataFile, bool enableLog, IEnumerable<ChartInfo> chartInfo)
        {
            ReturnValue = new HalReport { ResultMessage = MxSReportResultMessage.NoErrors };

            try
            {
                if (String.IsNullOrEmpty(xmlDataFile))
                {
                    ReturnValue.ResultMessage = MxSReportResultMessage.XMLFile;
                    ReturnValue.ErrorMessages.Add("The provided XML file path cannot be null or empty.");
                }

                if (!AddinBase.IsValidXML(xmlDataFile, enableLog))
                {
                    ReturnValue.ResultMessage = MxSReportResultMessage.XMLFile;
                    ReturnValue.ErrorMessages.Add("The XML file is Invalid.");
                }

                if (ReturnValue.ResultMessage == MxSReportResultMessage.NoErrors)
                {
                    using (var xml = new XMLHelper())
                    {
                        xml.XmlFileName = xmlDataFile;
                        MainDataSet = xml.TransformXMLToDataSet(enableLog);
                        if (MainDataSet != null)
                        {
                            ProcessDocument(enableLog, chartInfo);
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogCritical(exception, "Error on CreateReport");
                //LoggingSingleton.Instance.LogMessage(exception, enableLog);
                ReturnValue.ErrorMessages.Add(exception.ToString());
            }
            finally
            {
                if (ReturnValue.ResultMessage == MxSReportResultMessage.NoErrors)
                {
                    ReturnValue.ReturnUri = new Uri(SaveLocation);
                }
            }
            return ReturnValue;
        }

        /// <summary>
        /// CreateReport Method - Create the report using the provided DataSet
        /// </summary>
        /// <param name="dataSet">The data set.</param>
        /// <param name="chartInfo"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <remarks>Create the report using the provided DataSet</remarks>
        /// <returns>HalReport</returns>
        public HalReport CreateReport(DataSet dataSet, IEnumerable<ChartInfo> chartInfo)
        {
            return CreateReport(dataSet, true, chartInfo);
        }

        /// <summary>
        /// CreateReport Method - Create the report using the provided DataSet
        /// </summary>
        /// <param name="dataSet">The data set.</param>
        /// <param name="enableLog"></param>
        /// <param name="chartInfo"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <remarks>Create the report using the provided DataSet</remarks>
        /// <returns>HalReport</returns>
        public HalReport CreateReport(DataSet dataSet, bool enableLog, IEnumerable<ChartInfo> chartInfo)
        {
            ReturnValue = new HalReport { ResultMessage = MxSReportResultMessage.NoErrors };
            try
            {
                if (dataSet == null)
                {
                    ReturnValue.ResultMessage = MxSReportResultMessage.DataLoading;
                    ReturnValue.ErrorMessages.Add("The provided DataSet cannot be null.");
                }

                if (dataSet != null)
                {
                    MainDataSet = dataSet;
                    ProcessDocument(enableLog, chartInfo);
                }
            }
            catch (Exception exception)
            {
                _logger.LogCritical(exception, "Error on CreateReport");
                //LoggingSingleton.Instance.LogMessage(exception, enableLog);
            }
            finally
            {
                if (ReturnValue.ResultMessage == MxSReportResultMessage.NoErrors)
                {
                    ReturnValue.ReturnUri = new Uri(SaveLocation);
                }
            }
            return ReturnValue;
        }

        /// <summary>
        /// CreateReport Method - Create the report using the provided DataTable
        /// <para>The Columns names in the DataTable must match the Field Names</para>
        /// </summary>
        /// <param name="dataTable">DataTable - DataTable containing the Field values to use in the report</param>
        /// <param name="enableLog"></param>
        /// <remarks>Create the report using the provided DataTable</remarks>
        /// <returns>HalReport</returns>
        public HalReport CreateReport(DataTable dataTable, bool enableLog)
        {
            ReturnValue = new HalReport { ResultMessage = MxSReportResultMessage.NoErrors };

            try
            {
                if (dataTable == null)
                {
                    ReturnValue.ResultMessage = MxSReportResultMessage.DataLoading;
                    ReturnValue.ErrorMessages.Add("The provided DataSet cannot be null.");
                }
                else
                {
                    MainDataSet.Tables.Add(dataTable);
                    ProcessDocument(enableLog, null);
                }
            }
            catch (Exception exception)
            {
                _logger.LogCritical(exception, "Error on CreateReport");
                //LoggingSingleton.Instance.LogMessage(exception, enableLog);

                ReturnValue.ResultMessage = MxSReportResultMessage.DataLoading;
                ReturnValue.ErrorMessages.Add(exception.Message);
            }
            finally
            {
                if (ReturnValue.ResultMessage == MxSReportResultMessage.NoErrors)
                {
                    ReturnValue.ReturnUri = new Uri(SaveLocation);
                }
            }
            return ReturnValue;
        }
        /*
        /// <summary>
        /// CreateReport Method - Create the report using the provided DataView
        /// <para>The Columns names in the DataView must match the Field Names</para>
        /// </summary>
        /// <param name="dataView">DataView - DataView containing the Field values to use in the report</param>
        /// <remarks>Create the report using the provided DataView</remarks>
        /// <returns>HalReport</returns>
        public HalReport CreateReport(DataView dataView)
        {
            ReturnValue = new HalReport { ResultMessage = HalReport.ReportResultMessage.NoErrors };

            try
            {
                if (dataView == null)
                {
                    ReturnValue.ResultMessage = HalReport.ReportResultMessage.DataLoading;
                    ReturnValue.ErrorMessages.Add("The provided DataSet cannot be null.");
                }
                else
                {
                    DataTable dataTable = dataView.Table;
                    MainDataSet.Tables.Add(dataTable);
                    ProcessDocument();
                }
            }
            catch (Exception exception)
            {
                ReturnValue.ResultMessage = HalReport.ReportResultMessage.DataLoading;
                ReturnValue.ErrorMessages.Add(exception.Message);
            }
            finally
            {
                if (ReturnValue.ResultMessage == HalReport.ReportResultMessage.NoErrors)
                {
                    ReturnValue.ReturnUri = new Uri(SaveLocation);
                }
            }
            return ReturnValue;
        }

        /// <summary>
        /// CreateReport Method - Create the report using the provided IDataReader
        /// <para>The Columns names in the IDataReader must match the Field Names</para>
        /// </summary>
        /// <param name="dataReader">IDataReader - IDataReader containing the Field values to use in the report</param>
        /// <remarks>Create the report using the provided IDataReader</remarks>
        /// <returns>HalReport</returns>
        public HalReport CreateReport(IDataReader dataReader)
        {
            ReturnValue = new HalReport { ResultMessage = HalReport.ReportResultMessage.NoErrors };

            try
            {
                DataTable dataTable = new DataTable();
                dataTable.Load(dataReader);
                MainDataSet.Tables.Add(dataTable);
                ProcessDocument();
            }
            catch (Exception exception)
            {
                ReturnValue.ResultMessage = HalReport.ReportResultMessage.DataLoading;
                ReturnValue.ErrorMessages.Add(exception.Message);
            }
            finally
            {
                if (ReturnValue.ResultMessage == HalReport.ReportResultMessage.NoErrors)
                {
                    ReturnValue.ReturnUri = new Uri(SaveLocation);
                }
            }
            return ReturnValue;
        }
        */
        /// <summary>
        /// Dispose Method 
        /// </summary>
        /// <remarks>Dispose Method</remarks>
        public void Dispose()
        {
            _reportDocPropertyList.Clear();
            //Report.Close();

            if (WinFileSystem.Exists(NewFileLocation))
            {
                WinFileSystem.Delete(NewFileLocation);
            }

            //AddInUtil.RemoveDependency(SaveLocation);
        }

        /// <summary>
        /// FindTemplates - returns a list of all Templates that fit the criteria 
        /// </summary>
        /// <param name="templatePath">String path for initial location to search</param>
        /// <param name="searchCriteria">String search Criteria</param>
        /// <param name="searchSubDirectories">Boolean expresion used to search sub directories</param>
        /// <param name="enableLog"></param>
        /// <returns>List<![CDATA[<]]>string<![CDATA[>]]> of all Templates that fit the criteria </returns>
        /// <remarks>List of all Templates that fit the criteria </remarks>
        public static List<HalSearch> FindTemplates(string templatePath, string searchCriteria, bool enableLog, bool searchSubDirectories = false)
        {
            var returnList = new List<HalSearch>();
            var directoryInfo = new DirectoryInfo(templatePath);

            try
            {
                FileInfo[] files = directoryInfo.GetFiles("*.docx", searchSubDirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
                foreach (var file in files)
                {
                    var returnSearch = new HalSearch();
                    try
                    {
                        returnSearch.ResultMessage = HalSearch.SearchResultMessage.Success;

                        using (WordprocessingDocument document = WordprocessingDocument.Open(file.FullName, false))
                        {
                            var keywordText = document.PackageProperties.Keywords;

                            if (!string.IsNullOrEmpty(keywordText))
                            {
                                List<string> keywords = keywordText.Split(';').ToList();

                                if (keywords.Any(x => x.Trim().ToUpper() == searchCriteria.ToUpper()))
                                {
                                    returnSearch.ReturnUri = new Uri(file.FullName);
                                    returnList.Add(returnSearch);
                                }
                            }

                            // Code removed here...
                        }

                    }
                    catch (Exception exception)
                    {
                        //LoggingSingleton.Instance.LogMessage(exception, enableLog);
                        returnSearch.ResultMessage = HalSearch.SearchResultMessage.Failed;
                        returnSearch.Message = exception.Message;
                        returnList.Add(returnSearch);
                        //continue
                    }

                }
            }
            catch (Exception exception)
            {
                //LoggingSingleton.Instance.LogMessage(MxSLogLevel.Error, "OpenXMLReportGenerator", "FindTemplates - " + exception.Message + " | " + exception.StackTrace, enableLog);
                var returnSearch = new HalSearch
                {
                    ResultMessage = HalSearch.SearchResultMessage.Failed,
                    Message = exception.Message
                };
                returnList.Add(returnSearch);
            }
            return returnList;
        }

        /// <summary>
        /// Export DataSet to location as Excel document
        /// </summary>
        /// <param name="dataSet">Dataset to export</param>
        /// <param name="exportFileName">Export File Name</param>
        public static HalReport ExportDataSet(DataSet dataSet, string exportFileName)
        {
            var returnValue = new HalReport { ResultMessage = MxSReportResultMessage.NoErrors };


            var fileName = WinFileSystem.GetFileName(exportFileName);
            var extension = WinFileSystem.GetExtension(exportFileName);
            if (fileName == null || extension == null)
                return null;

            string savePath = Path.GetTempPath();
            fileName = fileName.Replace(" ", "_");

            var destination = Path.Combine(savePath, fileName.Replace(extension, "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + extension));

            var workbook = SpreadsheetDocument.Create(destination, SpreadsheetDocumentType.Workbook);

            using (workbook)
            {
                var workbookPart = workbook.AddWorkbookPart();

                workbook.WorkbookPart.Workbook = new DocumentFormat.OpenXml.Spreadsheet.Workbook();

                workbook.WorkbookPart.Workbook.Sheets = new DocumentFormat.OpenXml.Spreadsheet.Sheets();

                foreach (DataTable table in dataSet.Tables)
                {

                    var sheetPart = workbook.WorkbookPart.AddNewPart<WorksheetPart>();
                    var sheetData = new DocumentFormat.OpenXml.Spreadsheet.SheetData();
                    sheetPart.Worksheet = new DocumentFormat.OpenXml.Spreadsheet.Worksheet(sheetData);

                    var sheets = workbook.WorkbookPart.Workbook.GetFirstChild<DocumentFormat.OpenXml.Spreadsheet.Sheets>();
                    string relationshipId = workbook.WorkbookPart.GetIdOfPart(sheetPart);

                    uint sheetId = 1;
                    if (sheets.Elements<DocumentFormat.OpenXml.Spreadsheet.Sheet>().Any())
                    {
                        sheetId =
                            sheets.Elements<DocumentFormat.OpenXml.Spreadsheet.Sheet>().Select(s => s.SheetId.Value).Max() + 1;
                    }

                    var sheet = new DocumentFormat.OpenXml.Spreadsheet.Sheet() { Id = relationshipId, SheetId = sheetId, Name = FormatTableName(table.TableName) };
                    sheets.Append(sheet);

                    var headerRow = new DocumentFormat.OpenXml.Spreadsheet.Row();
                    var metadataRow = new DocumentFormat.OpenXml.Spreadsheet.Row();
                    var hasMetadata = false;

                    var columns = new List<string>();
                    foreach (DataColumn column in table.Columns)
                    {
                        columns.Add(column.ColumnName);

                        var cell = new DocumentFormat.OpenXml.Spreadsheet.Cell
                        {
                            DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.InlineString,
                            InlineString = new DocumentFormat.OpenXml.Spreadsheet.InlineString() { Text = new DocumentFormat.OpenXml.Spreadsheet.Text(column.ColumnName) }
                        };
                        headerRow.AppendChild(cell);

                        if (!string.IsNullOrEmpty(column.Namespace))
                            hasMetadata = true;

                        var metadata = new DocumentFormat.OpenXml.Spreadsheet.Cell
                        {
                            DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.InlineString,
                            InlineString = new DocumentFormat.OpenXml.Spreadsheet.InlineString() { Text = new DocumentFormat.OpenXml.Spreadsheet.Text(string.Format("({0})", column.Namespace)) }
                        };
                        metadataRow.AppendChild(metadata);

                    }

                    sheetData.AppendChild(headerRow);

                    if (hasMetadata)
                        sheetData.AppendChild(metadataRow);

                    foreach (DataRow dsrow in table.Rows)
                    {
                        var newRow = new DocumentFormat.OpenXml.Spreadsheet.Row();
                        foreach (String col in columns)
                        {
                            var cell = new DocumentFormat.OpenXml.Spreadsheet.Cell
                            {
                                DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.InlineString,
                                InlineString = new DocumentFormat.OpenXml.Spreadsheet.InlineString() { Text = new DocumentFormat.OpenXml.Spreadsheet.Text(dsrow[col].ToString()) }
                            };
                            newRow.AppendChild(cell);
                        }

                        sheetData.AppendChild(newRow);
                    }

                }
                returnValue.ReturnUri = new Uri(destination);
            }

            return returnValue;
        }

        private static string FormatTableName(string tableName)
        {
            return tableName.Replace("\'", "").Replace("\"", "").Replace(">", "").Replace("<", "").Replace("&", "");
        }

        /// <summary>
        /// QueryTemplate - returns a list of all attributes used in the Template
        /// </summary>
        /// <param name="templatePath">String path for initial location to search</param>
        /// <param name="enableLog"></param>
        /// <returns>Dictionary<![CDATA[<]]>string<![CDATA[>]], ![CDATA[<]]>string<![CDATA[>]]> of all attributes used in the Template </returns>
        /// <remarks>List of all attributes used in the Template </remarks>
        public static HalQuery QueryTemplate(string templatePath, bool enableLog)
        {
            var queryTableColumns = new List<QueryTableColumn>();
            var queryImages = new List<QueryImage>();
            var conditionalExpressions = new List<QueryConditionalExpressions>();
            var subReports = new List<QuerySubReport>();

            try
            {
                var file = new Uri(templatePath);
                if (string.IsNullOrEmpty(file.AbsolutePath))
                    return null;

                using (var doc = WordprocessingDocument.Open(file.LocalPath, false))
                {
                    GetCustomXMLParts(doc, enableLog);

                    // Since MS Word 2010 the SimpleField element is not longer used. It has been replaced by a combination of
                    // Run elements and a FieldCode element. This method will convert the new format to the old SimpleField-compliant format.
                    foreach (var headerPart in doc.MainDocumentPart.HeaderParts)
                        ConvertFieldCodes(headerPart.Header);

                    foreach (var footerPart in doc.MainDocumentPart.FooterParts)
                        ConvertFieldCodes(footerPart.Footer);

                    ConvertFieldCodes(doc.MainDocumentPart.Document);

                    // Loads Conditional Expressions (Formulas and Conditions) 
                    // Also loads the 
                    conditionalExpressions = ProcessXMLParts(doc, enableLog);

                    // Finds all tables within the document and runs through each one looking for Simple fields and Images 
                    var tbls = doc.MainDocumentPart.Document.Body.Descendants<OXmlTable>().ToList();
                    foreach (var tbl in tbls)
                    {
                        var tableProperties = tbl.Descendants<TableProperties>().FirstOrDefault();

                        if (tableProperties != null && tableProperties.TableCaption != null)
                        {
                            if (tableProperties.TableCaption != null && string.IsNullOrEmpty(tableProperties.TableCaption.Val))
                                continue;

                            string tableTitle = tableProperties.TableCaption.Val.ToString();

                            if (tableTitle.Contains("|"))
                                tableTitle = tableTitle.Left("|");

                            // Gets all Simple Fields from the current table
                            var sFields = tbl.Descendants<SimpleField>().ToList();
                            foreach (var sField in sFields.Where(sField => !string.IsNullOrEmpty(sField.Instruction.Value)))
                            {
                                string columnName = sField.Instruction.Value.Replace(" MERGEFIELD ", string.Empty).Trim().Replace(@"\* MERGEFORMAT", string.Empty).Trim();

                                if (tableTitle.Contains("DynamicTable:"))
                                {
                                    columnName = tableTitle.Left(":");
                                    tableTitle = tableTitle.Right(":");
                                }

                                if (string.IsNullOrEmpty(columnName) || columnName.Contains('~'))
                                    continue;


                                if (conditionalExpressions.Any(x => x.TableName == tableTitle && x.ExpressionName == columnName))
                                    continue;

                                // Traverses down from the Group and Table Joins to get original table
                                var parentTable = FindParent(tableTitle, ref columnName);

                                var queryTableColumn = new QueryTableColumn
                                {
                                    TableName = parentTable,
                                    ColumnName = columnName
                                };

                                if (queryTableColumns.FirstOrDefault(x => x.TableName == queryTableColumn.TableName && x.ColumnName == queryTableColumn.ColumnName) == null)
                                    queryTableColumns.Add(queryTableColumn);
                            }


                            // Gets all Images from the current table
                            var imageList = tbl.Descendants<OXmlWordProc.Inline>().ToList();
                            foreach (var inline in imageList.Where(inline => !string.IsNullOrEmpty(inline.DocProperties.Title.Value)))
                            {
                                string imageName = inline.DocProperties.Title.Value.Replace("StandAlone:", string.Empty).Trim().Replace(@"Units:", string.Empty).Trim();
                                if (string.IsNullOrEmpty(imageName) || imageName.Contains('~'))
                                    continue;

                                // Traverses down from the Group and Table Joins to get original table
                                var parentTable = FindParent(tableTitle, ref imageName);

                                var queryImage = new QueryImage
                                {
                                    TableName = parentTable,
                                    ImageName = imageName,
                                    XSize = decimal.Round(Convert.ToDecimal(inline.Extent.Cx / 914400.0), 4),
                                    YSize = decimal.Round(Convert.ToDecimal(inline.Extent.Cy / 914400.0), 4)
                                };

                                if (queryImages.FirstOrDefault(x => x.TableName == queryImage.TableName && x.ImageName == queryImage.ImageName && x.XSize == queryImage.XSize && x.YSize == queryImage.YSize) == null)
                                    queryImages.Add(queryImage);

                            }
                        }
                    }


                    // List all Simple Fields from Main Document
                    var simpleFields = doc.MainDocumentPart.Document.Descendants<SimpleField>().ToList();
                    // Inline Image Tags
                    var imageList2 = doc.MainDocumentPart.Document.Descendants<OXmlWordProc.Inline>().ToList();

                    //<Header>
                    foreach (var headerPart in doc.MainDocumentPart.HeaderParts)
                    {
                        simpleFields.AddRange(headerPart.Header.Descendants<SimpleField>());
                        imageList2.AddRange(headerPart.Header.Descendants<OXmlWordProc.Inline>());
                    }
                    //</Header>

                    //<Footer>
                    foreach (var footerPart in doc.MainDocumentPart.FooterParts)
                    {
                        simpleFields.AddRange(footerPart.Footer.Descendants<SimpleField>());
                        imageList2.AddRange(footerPart.Footer.Descendants<OXmlWordProc.Inline>());
                    }
                    foreach (var sField in simpleFields.Where(sField => !string.IsNullOrEmpty(sField.Instruction.Value)))
                    {

                        string columnName = sField.Instruction.Value.Replace("StandAlone:", string.Empty).Trim().Replace(@"Units:", string.Empty).Trim();
                        columnName = columnName.Replace("MERGEFIELD", string.Empty).Trim().Replace(@"\* MERGEFORMAT", string.Empty).Trim();
                        if (string.IsNullOrEmpty(columnName))
                            continue;

                        if (columnName.StartsWith("SUBREPORT:"))
                        {
                            subReports.Add(GetSubReportFromName(columnName));
                            continue;
                        }

                        if (!columnName.Contains('~'))
                            continue;

                        string tableTitle = columnName.Left("~");

                        // Traverses down from the Group and Table Joins to get original table
                        var parentTable = FindParent(tableTitle, ref columnName);

                        var queryTableColumn = new QueryTableColumn
                        {
                            TableName = parentTable,
                            ColumnName = columnName.Right("~")
                        };
                        if (queryTableColumns.FirstOrDefault(x => x.TableName == queryTableColumn.TableName && x.ColumnName == queryTableColumn.ColumnName) == null)
                            queryTableColumns.Add(queryTableColumn);
                    }

                    foreach (var inline in imageList2.Where(inline => inline.DocProperties != null && inline.DocProperties.Title != null && !string.IsNullOrEmpty(inline.DocProperties.Title.Value)))
                    {
                        var queryImage = new QueryImage
                        {
                            XSize = decimal.Round(Convert.ToDecimal(inline.Extent.Cx / 914400.0), 4),
                            YSize = decimal.Round(Convert.ToDecimal(inline.Extent.Cy / 914400.0), 4)
                        };

                        string imageName = inline.DocProperties.Title.Value.Replace("SA:", string.Empty).Trim().Replace("StandAlone:", string.Empty).Trim().Replace(@"Units:", string.Empty).Trim();
                        if (string.IsNullOrEmpty(imageName) || imageName.Contains('~'))
                        {
                            string tableTitle = imageName.Left("~");
                            imageName = imageName.Right("~");
                            // Traverses down from the Group and Table Joins to get original table
                            var parentTable = FindParent(tableTitle, ref imageName);

                            queryImage.TableName = parentTable;
                            queryImage.ImageName = imageName.Right("~");
                        }
                        else
                        {
                            queryImage.ImageName = imageName;
                        }

                        if (queryImages.FirstOrDefault(x => x.ImageName == queryImage.ImageName && x.XSize == queryImage.XSize && x.YSize == queryImage.YSize) == null)
                            queryImages.Add(queryImage);
                    }
                }
            }
            catch (Exception exception)
            {
                //LoggingSingleton.Instance.LogMessage(exception, enableLog);
            }

            return new HalQuery
            {
                ConditionalExpressions = conditionalExpressions,
                ImageDefinition = queryImages,
                TableDefinition = queryTableColumns,
                SubReports = subReports
            };
        }

        #endregion

        // *********************************** PRIVATE METHODS ***********************************
        #region "Private Methods"
        private void GetDocument(string path)
        {
            _doc = WordprocessingDocument.Open(path, true);
        }

        private void ReplaceMergeFieldInRow(SimpleField simpleField, string replaceText)
        {
            var someRun = new Run();

            var simpleFieldRuns = simpleField.Descendants<Run>().FirstOrDefault();

            if (simpleFieldRuns != null && simpleFieldRuns.Any())
            {
                if (simpleFieldRuns.RunProperties != null)
                {
                    someRun.RunProperties = (RunProperties)simpleFieldRuns.RunProperties.CloneNode(true);
                }
            }

            //someRun.Append(new Text(replaceText));
            ParseTextForBreaks(someRun, replaceText);

            OpenXmlElement parent = simpleField.Parent;
            ReplaceFieldWithRun(parent, simpleField, someRun);
        }

        private void ParseTextForBreaks(Run run, string textualData)
        {
            if (string.IsNullOrEmpty(textualData))
            {
                return;
            }

            string[] newLineArray = { Environment.NewLine };
            string[] textArray = textualData.Split(newLineArray, StringSplitOptions.None);

            bool first = true;

            foreach (var line in textArray)
            {
                if (!first)
                {
                    run.Append(new Break());
                }

                first = false;

                var txt = new Text { Text = line };
                run.Append(txt);
            }
        }

        // A field can sit directly inside a run (e.g. «SA:Name» on the cover page). Replacing it with a
        // new Run there would nest a run inside a run (invalid OOXML -> Word "unreadable content"), so in
        // that case splice the replacement run's content into the existing run instead.
        private void ReplaceFieldWithRun(OpenXmlElement parent, OpenXmlElement field, Run replacementRun)
        {
            if (parent is Run)
            {
                foreach (var child in replacementRun.ChildElements.Where(c => !(c is RunProperties)).ToList())
                {
                    parent.InsertBefore((OpenXmlElement)child.CloneNode(true), field);
                }
                field.Remove();
            }
            else
            {
                parent.ReplaceChild(replacementRun, field);
            }
        }

        private void ReplaceUnknownFields(OpenXmlUnknownElement unknownElement, string replaceText)
        {
            var someRun = new Run();
            //someRun.Append(new Text(replaceText));
            ParseTextForBreaks(someRun, replaceText);
            var parent = unknownElement.Parent;
            ReplaceFieldWithRun(parent, unknownElement, someRun);
        }

        private DataSet ProcessDataSet()
        {
            // Get a list of all the Group (Table) Names
            var grps = GetMergeGroupNames();

            foreach (var grp in grps)
            {
                // If the Table does not exist in the DataSet
                if (!MainDataSet.DataTableExists(grp))
                {
                    // Get the Base Table Name by removing the Pipe (|) and everything after it
                    var grpName = grp.Left("|");

                    // Make sure the Base table exists
                    if (MainDataSet.DataTableExists(grpName))
                    {
                        // Get the Base Table
                        var tbl = MainDataSet.GetDataTable(grpName);

                        // Copy the base Table
                        var newTable = tbl.Copy();

                        // Make the Table name match the Group name
                        newTable.TableName = grp;

                        // Add the new table to the DataSet
                        MainDataSet.Tables.Add(newTable);
                    }
                }
            }

            return MainDataSet;
        }

        private IEnumerable<string> GetMergeGroupNames()
        {
            var tblProps = _doc.MainDocumentPart.Document.Body.Descendants<TableProperties>().ToList();
            // return (from tblProp in tblProps where tblProp.TableCaption != null select tblProp.TableCaption.Val).Select(dummy => (string)dummy).ToList();
            return (from tblProp in tblProps where tblProp.TableCaption != null select tblProp.TableCaption.Val).Select(dummy => (string)dummy).ToList();
        }

        //private string StripMailMergeTags(string codeText)
        //{
        //    string sTempName = codeText.Replace("MERGEFIELD ", string.Empty);
        //    sTempName = sTempName.Replace("MERGEFORMAT ", string.Empty);
        //    sTempName = sTempName.Replace(@"\*", string.Empty);
        //    sTempName = sTempName.Right(":").Trim();

        //    return sTempName;
        //}

        private void ConvertPartToSimpleField()
        {
            foreach (var headerPart in _doc.MainDocumentPart.HeaderParts)
            {
                ConvertFieldCodes(headerPart.Header);
            }

            foreach (var footerPart in _doc.MainDocumentPart.FooterParts)
            {
                ConvertFieldCodes(footerPart.Footer);
            }

            if (ConvertFieldCodes(_doc.MainDocumentPart.Document))
            {
                SetDirty(_doc.MainDocumentPart);
            }
        }

        // Final safety net: a run must never contain another run (invalid OOXML -> Word "unreadable
        // content"). Promote any nested run's content into its parent run.
        private void SanitizeNestedRuns()
        {
            SanitizeDocumentPart(_doc.MainDocumentPart.Document);
            foreach (var headerPart in _doc.MainDocumentPart.HeaderParts)
            {
                SanitizeDocumentPart(headerPart.Header);
            }
            foreach (var footerPart in _doc.MainDocumentPart.FooterParts)
            {
                SanitizeDocumentPart(footerPart.Footer);
            }
        }

        private static void SanitizeDocumentPart(OpenXmlElement root)
        {
            FlattenNestedRuns(root);
            FixMisplacedRowProperties(root);
            RemoveDuplicateVmlShapeTypes(root);
            RemoveConsecutivePageBreaks(root);
        }

        private static void FlattenNestedRuns(OpenXmlElement root)
        {
            if (root == null)
            {
                return;
            }
            // Repeat to handle runs nested more than one level deep.
            while (true)
            {
                var nested = root.Descendants<Run>().Where(r => r.Parent is Run).ToList();
                if (nested.Count == 0)
                {
                    break;
                }
                foreach (var inner in nested)
                {
                    var parentRun = (Run)inner.Parent;
                    foreach (var child in inner.ChildElements.Where(c => !(c is RunProperties)).ToList())
                    {
                        parentRun.InsertBefore((OpenXmlElement)child.CloneNode(true), inner);
                    }
                    inner.Remove();
                }
            }
        }

        // A table row's properties (<w:trPr>) must precede its cells; some row-build paths append it
        // after the cells, which is invalid OOXML. Move it to the front of the row.
        private static void FixMisplacedRowProperties(OpenXmlElement root)
        {
            if (root == null)
            {
                return;
            }
            foreach (var row in root.Descendants<TableRow>().ToList())
            {
                var trPr = row.Elements<TableRowProperties>().FirstOrDefault();
                if (trPr == null || row.FirstChild == trPr)
                {
                    continue;
                }
                trPr.Remove();
                var tblPrEx = row.Elements<TablePropertyExceptions>().FirstOrDefault();
                if (tblPrEx != null)
                {
                    tblPrEx.InsertAfterSelf(trPr);
                }
                else
                {
                    row.InsertAt(trPr, 0);
                }
            }
        }

        // The VML text-box shapetype (id "_x0000_t202") gets defined once per merged sub-report, so the
        // combined document ends up with duplicate ids -> Word "unreadable content". Keep the first
        // definition per part and drop the rest (shapes reference it by id, which still resolves).
        private static void RemoveDuplicateVmlShapeTypes(OpenXmlElement root)
        {
            if (root == null)
            {
                return;
            }
            var seen = new HashSet<string>();
            foreach (var shapeType in root.Descendants().Where(e => e.LocalName == "shapetype").ToList())
            {
                var idAttribute = shapeType.GetAttributes().FirstOrDefault(a => a.LocalName == "id");
                var id = idAttribute.Value;
                if (string.IsNullOrEmpty(id))
                {
                    continue;
                }
                if (!seen.Add(id))
                {
                    shapeType.Remove();
                }
            }
        }

        // A page break that immediately follows another page break, with no text/drawing/picture
        // between them, renders as a blank page (some templates contain such duplicates). Remove the
        // redundant trailing breaks and keep the first.
        private static void RemoveConsecutivePageBreaks(OpenXmlElement root)
        {
            if (root == null)
            {
                return;
            }
            bool contentSinceBreak = true; // keep the first page break
            var redundant = new List<Break>();
            foreach (var el in root.Descendants())
            {
                if (el is Break br && br.Type != null && br.Type.Value == BreakValues.Page)
                {
                    if (!contentSinceBreak)
                    {
                        redundant.Add(br);
                    }
                    contentSinceBreak = false;
                }
                else if (el is DocumentFormat.OpenXml.Wordprocessing.Text t && !string.IsNullOrWhiteSpace(t.Text))
                {
                    contentSinceBreak = true;
                }
                else if (el is Drawing || el is DocumentFormat.OpenXml.Wordprocessing.Picture)
                {
                    contentSinceBreak = true;
                }
            }
            foreach (var br in redundant)
            {
                br.Remove();
            }
        }

        // Removes 0-byte image parts and any relationships that target them from the saved .docx at the
        // package (zip) level. Safety net in case an empty image part slips through image insertion.
        private static void RemoveEmptyImagePartsFromFile(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                {
                    return;
                }
                using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite))
                using (var archive = new System.IO.Compression.ZipArchive(fileStream, System.IO.Compression.ZipArchiveMode.Update))
                {
                    var emptyImageParts = archive.Entries
                        .Where(e => e.Length == 0 && IsImagePartName(e.FullName))
                        .Select(e => e.FullName)
                        .ToList();
                    if (emptyImageParts.Count == 0)
                    {
                        return;
                    }

                    var relEntries = archive.Entries
                        .Where(e => e.FullName.EndsWith(".rels", StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    foreach (var relEntry in relEntries)
                    {
                        string content;
                        using (var reader = new StreamReader(relEntry.Open()))
                        {
                            content = reader.ReadToEnd();
                        }
                        string updated = content;
                        foreach (var part in emptyImageParts)
                        {
                            string fileName = Regex.Escape(Path.GetFileName(part));
                            updated = Regex.Replace(
                                updated,
                                "<Relationship\\b[^>]*Target=\"[^\"]*" + fileName + "\"[^>]*/>",
                                string.Empty);
                        }
                        if (updated != content)
                        {
                            string relName = relEntry.FullName;
                            relEntry.Delete();
                            var newEntry = archive.CreateEntry(relName);
                            using (var writer = new StreamWriter(newEntry.Open(), new UTF8Encoding(false)))
                            {
                                writer.Write(updated);
                            }
                        }
                    }

                    foreach (var part in emptyImageParts)
                    {
                        var entry = archive.GetEntry(part);
                        if (entry != null)
                        {
                            entry.Delete();
                        }
                    }
                }
            }
            catch
            {
                // best effort; never block the report
            }
        }

        private static bool IsImagePartName(string name)
        {
            string lower = name.ToLowerInvariant();
            return lower.EndsWith(".jpg") || lower.EndsWith(".jpeg") || lower.EndsWith(".png")
                || lower.EndsWith(".gif") || lower.EndsWith(".emf") || lower.EndsWith(".wmf")
                || lower.EndsWith(".bmp") || lower.EndsWith(".tiff") || lower.EndsWith(".tif");
        }

        // A part serialized via a UTF-16 StringWriter declares encoding="utf-16" but is stored as UTF-8
        // bytes (common for the ReportDoc customXml). Word honors the declaration and rejects the part
        // as unreadable content. Rewrite the declaration to utf-8 to match the actual bytes.
        private static void FixMismatchedXmlEncoding(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                {
                    return;
                }
                using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite))
                using (var archive = new System.IO.Compression.ZipArchive(fileStream, System.IO.Compression.ZipArchiveMode.Update))
                {
                    var xmlParts = archive.Entries
                        .Where(e => e.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
                        .ToList();
                    foreach (var part in xmlParts)
                    {
                        byte[] bytes;
                        using (var ms = new MemoryStream())
                        {
                            using (var s = part.Open())
                            {
                                s.CopyTo(ms);
                            }
                            bytes = ms.ToArray();
                        }
                        // Stored as single-byte text (first byte '<', no UTF-16 BOM) but declares utf-16.
                        if (bytes.Length < 4 || bytes[0] != 0x3C)
                        {
                            continue;
                        }
                        int headLen = Math.Min(80, bytes.Length);
                        string head = Encoding.ASCII.GetString(bytes, 0, headLen);
                        if (head.IndexOf("encoding=\"utf-16\"", StringComparison.OrdinalIgnoreCase) < 0)
                        {
                            continue;
                        }
                        string content = Encoding.UTF8.GetString(bytes);
                        content = Regex.Replace(content, "encoding=\"utf-16\"", "encoding=\"utf-8\"", RegexOptions.IgnoreCase);
                        string partName = part.FullName;
                        part.Delete();
                        var newEntry = archive.CreateEntry(partName);
                        using (var writer = new StreamWriter(newEntry.Open(), new UTF8Encoding(false)))
                        {
                            writer.Write(content);
                        }
                    }
                }
            }
            catch
            {
                // best effort; never block the report
            }
        }

        private void ProcessDocument(bool enableLog, IEnumerable<ChartInfo> chartInfo)
        {
            try
            {
                ConditionsRemoveList = new List<string>();

                ConvertPartToSimpleField();

                if (String.IsNullOrEmpty(TemplatePath) || !WinFileSystem.Exists(TemplatePath))
                {
                    ReturnValue.ResultMessage = MxSReportResultMessage.TemplateFile;
                    ReturnValue.ErrorMessages.Add("The provided Template file path cannot be null or empty.");
                }

                GetCustomXMLParts(_doc, enableLog);
                //</Populate reportDocPropertyList>

                ReplaceToc();
                ProcessTables(enableLog);
                ProcessConditions(enableLog);

                //CreateFieldsFromData() called again because ReplaceRemainingFields() could reveal an image field 
                CreateFieldsFromData();
                InsertPictures();
                ReplaceImageObjects(enableLog, chartInfo);
                ReplaceRemainingFields(enableLog);

                ChangeCustomFilePropertiesPart();

                SanitizeNestedRuns();

                _doc.MainDocumentPart.Document.Save();

                if (IsDocumentProtected)
                {
                    var docProtection = new ReportDocProtection();
                    docProtection.ApplyDocumentProtection(_doc, DocumentProtectedPassword);
                }

                _doc.Close();

                File.Delete(SaveLocation);
                File.Move(base.NewFileLocation, SaveLocation);

                // Safety net: strip any 0-byte image parts (and their orphaned relationships) that may
                // have slipped through, so Word never sees unreadable content in the downloaded file.
                RemoveEmptyImagePartsFromFile(SaveLocation);

                // A customXml part can declare encoding="utf-16" while being stored as UTF-8 bytes;
                // Word rejects the mismatch as unreadable content. Correct the declaration to match.
                FixMismatchedXmlEncoding(SaveLocation);
            }
            catch (Exception exception)
            {
                //LoggingSingleton.Instance.LogMessage(exception, enableLog);
                _logger.LogCritical(exception, "Error on ProcessDocument");


                if (ReturnReport == null)
                {
                    ReturnReport = new HalReport();
                }

                ReturnReport.ResultMessage = MxSReportResultMessage.SavedFile;
                ReturnReport.ErrorMessages.Add(exception.Message);
            }
        }

        private static void GetCustomXMLParts(WordprocessingDocument doc, bool enableLog)
        {
            //<Populate reportDocPropertyList>
            using (var util = new OpenXmlAddinBase(doc))
            {
                List<Tuple<string, string, string>> allProperties = util.ReadAllCustomProperties(enableLog);

                if (allProperties != new List<Tuple<string, string, string>>())
                {
                    Tuple<string, string, string> reportDocProperty = allProperties.Find(x => x.Item1.ToUpper() == "REPORTDOC");

                    if (reportDocProperty != null)
                    {
                        var reportDocCustomProperties = AddinBase.DeserializeClass<ReportDocProperty>(reportDocProperty.Item3);

                        var xml = new XmlDocument();
                        XMLHelper.LoadXmlSafely(xml, reportDocCustomProperties.Value, enableLog);
                        _reportDocPropertyList.Clear();

                        foreach (XmlNode xNode in xml.ChildNodes)
                        {
                            if (xNode.Name != "ReportDoc")
                            {
                                continue;
                            }

                            _reportDocPropertyList.Add(xNode.ChildNodes);
                        }
                    }
                }
            }
        }

        private void ChangeCustomFilePropertiesPart()
        {
            if (_doc.CustomFilePropertiesPart != null && _doc.CustomFilePropertiesPart.Properties != null)
            {
                var props = from n in _doc.CustomFilePropertiesPart.Properties.Elements<CustomDocumentProperty>()
                                // where n.Name == "Solution ID"
                            select n;
                foreach (var prop in props)
                {
                    DocumentFormat.OpenXml.VariantTypes.VTLPWSTR value = prop.GetFirstChild<DocumentFormat.OpenXml.VariantTypes.VTLPWSTR>();
                    value.Text = null;
                }
            }
        }

        private void ProcessConditions(bool enableLog)
        {
            List<Tuple<string, bool>> conditionResults = new List<Tuple<string, bool>>();

            /*<Get Conditions>*/
            List<Condition> conditions = GetConditionsFromTemplate();
            foreach (Condition condition in conditions)
            {
                try
                {
                    if (MainDataSet.DataTableExists(condition.Table))
                    {
                        DataTable dataTable = MainDataSet.Tables[condition.Table].Copy();

                        if (dataTable.Rows.Count < 1)
                        {
                            conditionResults.Add(new Tuple<string, bool>(condition.Name, false));
                        }
                        else
                        {
                            TableFormula tableFormula = CreateDataTableFormula(enableLog, condition, dataTable);

                            if (dataTable.Columns.Contains(tableFormula.FormulaName))
                            {
                                if (condition.EvaluateAllRows)
                                {
                                    bool conditionTrueFalse = false;

                                    foreach (DataRow row in dataTable.Rows)
                                    {
                                        bool.TryParse(row[tableFormula.FormulaName].ToString(), out conditionTrueFalse);

                                        if (conditionTrueFalse)
                                        {
                                            break;
                                        }
                                    }

                                    conditionResults.Add(new Tuple<string, bool>(condition.Name, conditionTrueFalse));
                                }
                                else
                                {
                                    bool conditionTrueFalse;
                                    bool.TryParse(dataTable.Rows[0][tableFormula.FormulaName].ToString(), out conditionTrueFalse);

                                    conditionResults.Add(new Tuple<string, bool>(condition.Name, conditionTrueFalse));
                                }
                            }
                            else
                            {
                                conditionResults.Add(new Tuple<string, bool>(condition.Name, false));
                            }

                        }
                    }
                    else
                    {
                        conditionResults.Add(new Tuple<string, bool>(condition.Name, false));
                    }

                }
                catch (Exception exception)
                {
                    //LoggingSingleton.Instance.LogMessage(exception, enableLog);
                    _logger.LogCritical(exception, "Error on ProcessConditions");
                    AddinBase.ErrorMessages.Add(exception.Message);
                }
            }
            /*</Get Conditions>*/

            List<SimpleField> simpleFields = _doc.MainDocumentPart.Document.Body.Descendants<SimpleField>().Where(x => x.InnerText.Contains("CONDITION")).ToList();
            List<Run> runs = _doc.MainDocumentPart.Document.Body.Descendants<Run>().Where(x => x.InnerText.Contains("«BEGIN_CONDITION:") || x.InnerText.Contains("«END_CONDITION:")).ToList();

            /*<Replaces all Condition == false tags with a <ReportDocDeleteMe> to be replaced by RegEx later> */
            foreach (var simpleField in simpleFields)
            {
                string fieldText = simpleField.InnerText;

                if (string.IsNullOrEmpty(fieldText))
                {
                    fieldText = simpleField.Instruction;
                }

                var conditionResult = conditionResults.Find(x => fieldText.Contains("CONDITION:" + x.Item1 + "»") ||
                                                                 simpleField.Instruction == String.Format(" MERGEFIELD BEGIN_CONDITION:{0} \\* MERGEFORMAT ", x.Item1) ||
                                                                 simpleField.Instruction == String.Format(" MERGEFIELD END_CONDITION:{0} \\* MERGEFORMAT ", x.Item1));

                RemoveConditionField(simpleField, fieldText, conditionResult);
            }
            /*</Replaces all Condition == false tags with a <ReportDocDeleteMe> to be replaced by RegEx later> */

            //simpleFields = _doc.MainDocumentPart.Document.Body.Descendants<SimpleField>().Where(x => x.InnerText.Contains("CONDITION")).ToList();
            //for (int i = 0; i < simpleFields.Count; i++)
            //{
            //    simpleFields[i].Remove();
            //}

            /*<Deletes all Conditional tags that are left> */
            for (int runIndex = runs.Count - 1; runIndex >= 0; --runIndex)
            {
                string runText = runs[runIndex].InnerText;

                if (runText.StartsWith(" MERGEFIELD "))
                {
                    runs[runIndex].Remove();
                    continue;
                }

                runs[runIndex].RemoveAllChildren<Text>();
            }
            /*</Deletes all Conditional tags that are left> */

            /*<Find and delete all Runs and Paragraphs between the 'ReportDocDeletMe' tags>*/

            if (ConditionsRemoveList.Count > 0)
            {
                SetDocText();

                var xml = new XmlDocument();
                xml.LoadXml(_docText);
                try
                {
                    var mainChildNodes = xml.ChildNodes;

                    /*<Get Document Node>*/
                    XmlNode documentNode = null;
                    for (var index = 0; index < mainChildNodes.Count; ++index)
                    {
                        if (mainChildNodes[index].LocalName == "document")
                        {
                            documentNode = mainChildNodes[index];
                            break;
                        }
                    }

                    if (documentNode == null)
                    {
                        return;
                    }
                    /*</Get Document Node>*/

                    /*<Get Body Node>*/
                    XmlNode bodyNode = null;
                    for (var index = 0; index < documentNode.ChildNodes.Count; ++index)
                    {
                        if (documentNode.ChildNodes[index].LocalName == "body")
                        {
                            bodyNode = documentNode.ChildNodes[index];
                            break;
                        }
                    }

                    if (bodyNode == null)
                    {
                        return;
                    }
                    /*</Get Body Node>*/

                    // var bodyNode = documentNode.ChildNodes[0];
                    var bodyChildNodes = bodyNode.ChildNodes;

                    foreach (string conditionName in ConditionsRemoveList)
                    {
                        bool isDeleting = false;
                        for (int index = bodyChildNodes.Count - 1; index >= 0; --index)
                        {
                            if (bodyChildNodes[index].InnerText == string.Format("<ReportDocDeleteMe{0}>", conditionName))
                            {
                                bodyNode.RemoveChild(bodyChildNodes[index]);
                                break;
                            }
                            else if (bodyChildNodes[index].InnerText.Contains(string.Format("<ReportDocDeleteMe{0}>", conditionName)))
                            {
                                var childNodes = bodyChildNodes[index].ChildNodes;

                                bool isDeletingChild = false;
                                for (int childIndex = 0; childIndex < childNodes.Count; ++childIndex)
                                {
                                    if (childNodes[childIndex].InnerText == string.Format("<ReportDocDeleteMe{0}>", conditionName))
                                    {
                                        isDeletingChild = true;
                                    }

                                    if (isDeletingChild)
                                    {
                                        bodyChildNodes[index].RemoveChild(childNodes[childIndex]);
                                        --childIndex;
                                    }
                                }

                                break;
                            }

                            if (isDeleting)
                            {
                                bodyNode.RemoveChild(bodyChildNodes[index]);
                                continue;
                            }

                            if (bodyChildNodes[index].InnerText == string.Format("</ReportDocDeleteMe{0}>", conditionName))
                            {
                                bodyNode.RemoveChild(bodyChildNodes[index]);
                                isDeleting = true;
                            }
                            else if (bodyChildNodes[index].InnerText.Contains(string.Format("</ReportDocDeleteMe{0}>", conditionName)))
                            {
                                var childNodes = bodyChildNodes[index].ChildNodes;

                                bool isDeletingChild = false;
                                for (int childIndex = childNodes.Count - 1; childIndex >= 0; --childIndex)
                                {
                                    if (childNodes[childIndex].InnerText == string.Format("</ReportDocDeleteMe{0}>", conditionName))
                                    {
                                        isDeletingChild = true;
                                    }

                                    if (isDeletingChild && childNodes[childIndex].Name != "w:pPr")
                                    {
                                        bodyChildNodes[index].RemoveChild(childNodes[childIndex]);
                                    }
                                }

                                isDeleting = true;
                            }
                        }
                    }
                }
                catch (Exception exception)
                {
                    _logger.LogCritical(exception, "Error on ProcessConditions");
                    //LoggingSingleton.Instance.LogMessage(exception, enableLog);
                }

                _docText = xml.InnerXml;

                WriteDocTextToFile();

                List<Paragraph> reportDeleteMeParagraphs = _doc.MainDocumentPart.Document.Body.Descendants<Paragraph>().Where(x => x.InnerText.Contains("ReportDocDeleteMe")).ToList();
                foreach (var paragraph in reportDeleteMeParagraphs)
                {
                    paragraph.Remove();
                }
            }

            /*<Find and delete all Runs and Paragraphs between the 'ReportDocDeletMe' tags>*/
        }

        private void RemoveConditionField(SimpleField simpleField, string fieldText, Tuple<string, bool> conditionResult)
        {
            if (conditionResult == null || conditionResult.Item2)
            {
                Paragraph x = simpleField.Ancestors<Paragraph>().FirstOrDefault();
                if (x.InnerText == simpleField.InnerText)
                {
                    x.Remove();
                }
                else
                {
                    simpleField.Remove();
                }
                //ReplaceMergeFieldInRow(simpleField, string.Empty);
                //continue;
            }
            if (conditionResult != null && !conditionResult.Item2)
            {
                if (fieldText.Contains("BEGIN_CONDITION:"))
                {
                    ConditionsRemoveList.Add(conditionResult.Item1);
                    ReplaceMergeFieldInRow(simpleField, string.Format("<ReportDocDeleteMe{0}>", conditionResult.Item1));
                }
                else if (fieldText.Contains("END_CONDITION:"))
                {
                    ReplaceMergeFieldInRow(simpleField, string.Format("</ReportDocDeleteMe{0}>", conditionResult.Item1));
                }

            }
        }

        private static TableFormula CreateDataTableFormula(bool enableLog, Condition condition, DataTable dataTable)
        {
            var tableFormula = new TableFormula
            {
                FormulaName = "CONDITION_" + condition.Name,
                Formula = string.Format("iif({0},true,false)", condition.ConditionDescription),
                FormulaType = "Bool",
                Table = condition.Table
            };

            OpenXmlAddinBase.CreateDataTableFormula(dataTable, tableFormula, enableLog);
            return tableFormula;
        }

        private static List<Condition> GetConditionsFromTemplate()
        {
            List<Condition> conditions = new List<Condition>();
            foreach (var reportDocProperty in _reportDocPropertyList)
            {
                foreach (XmlNode xNodeReportDoc in reportDocProperty)
                {
                    if (xNodeReportDoc.Name.ToUpper().Contains("CONDITION"))
                    {
                        conditions.AddRange(OpenXmlAddinBase.DeserializeClass<List<Condition>>(xNodeReportDoc.InnerText));
                    }
                }
            }

            return conditions;
        }

        private void SetDocText()
        {
            _doc.MainDocumentPart.Document.Save();
            using (StreamReader sr = new StreamReader(_doc.MainDocumentPart.GetStream()))
            {
                _docText = sr.ReadToEnd();
            }
        }

        private void WriteDocTextToFile()
        {
            using (StreamWriter sw = new StreamWriter(_doc.MainDocumentPart.GetStream(FileMode.Create)))
            {
                sw.Write(_docText);
            }

            _doc.Package.Close();

            GetDocument(NewFileLocation);
        }

        private void ProcessTables(bool enableLog)
        {
            // Do we have a valid DataSet
            if (MainDataSet != null)
            {
                Dictionary<string, List<ColumnSort>> columnSorts = new Dictionary<string, List<ColumnSort>>();
                Dictionary<string, List<ColumnFilter>> columnFilters = new Dictionary<string, List<ColumnFilter>>();
                try
                {


                    using (OpenXmlAddinBase util = new OpenXmlAddinBase(_doc))
                    {
                        //<Find or create the meta_data Table>
                        MetaData = MainDataSet.GetDataTable("meta_data");
                        var metadataColumns = new List<string>
                    {
                        "table",
                        "table_label",
                        "field",
                        "label",
                        "unit_label",
                        "precision",
                        "decimal_places",
                        "number_format",
                        "is_image",
                        "data_type",
                        "format",
                        "dynamic_hide_column",
                        "dynamic_column_width"
                    };
                        if (MetaData == null)
                        {
                            MetaData = new DataTable("meta_data");
                            MetaData.Namespace = "meta_data";

                            foreach (var metadataColumn in metadataColumns)
                            {
                                MetaData.Columns.Add(metadataColumn);
                            }

                            MainDataSet.Tables.Add(MetaData);
                        }
                        else
                        {
                            foreach (var metadataColumn in metadataColumns)
                            {
                                if (MetaData.Columns[metadataColumn] == null)
                                {
                                    MetaData.Columns.Add(metadataColumn);
                                }
                            }
                        }
                        //</Find or create the meta_data Table>

                        MainDataSet = util.AddCustomDataTables(MainDataSet, enableLog);


                        MainDataSet = ProcessDataSet();
                        List<Condition> Conditions = GetConditionsFromTemplate();

                        // Tell the Utility Class that the User wants to Exclude certain Tables from the Report
                        //util.CustomExcludeTables = tablesToExclude;

                        List<Tuple<string, string, string>> allProperties = util.ReadAllCustomProperties(enableLog);

                        if (allProperties != new List<Tuple<string, string, string>>())
                        {
                            Tuple<string, string, string> reportDocProperty = allProperties.Find(x => x.Item1.ToUpper() == "REPORTDOC");

                            if (reportDocProperty != null)
                            {
                                ReportDocProperty reportDocCustomProperties = OpenXmlAddinBase.DeserializeClass<ReportDocProperty>(reportDocProperty.Item3);

                                XmlDocument xml = new XmlDocument();
                                XMLHelper.LoadXmlSafely(xml, reportDocCustomProperties.Value, enableLog);

                                foreach (XmlNode xNode in xml.ChildNodes)
                                {
                                    if (xNode.Name != "ReportDoc")
                                    {
                                        continue;
                                    }

                                    XmlNodeList xmlReportDoc = xNode.ChildNodes;

                                    foreach (XmlNode xNodeReportDoc in xmlReportDoc)
                                    {
                                        if (xNodeReportDoc.Name.ToUpper().Contains("-SORT"))
                                        {
                                            List<ColumnSort> columnSort = OpenXmlAddinBase.DeserializeClass<List<ColumnSort>>(xNodeReportDoc.InnerText);

                                            if (string.IsNullOrEmpty(columnSort.ToString()) && columnSorts.ContainsKey(xNodeReportDoc.Name))
                                            {
                                                columnSorts.Remove(xNodeReportDoc.Name);
                                            }
                                            else
                                            {
                                                if (columnSorts.ContainsKey(xNodeReportDoc.Name))
                                                {
                                                    columnSorts[xNodeReportDoc.Name] = columnSort;
                                                }
                                                else
                                                {
                                                    columnSorts.Add(xNodeReportDoc.Name, columnSort);
                                                }
                                            }
                                        }

                                        if (xNodeReportDoc.Name.ToUpper().Contains("-FILTER"))
                                        {
                                            List<ColumnFilter> columnFilter = OpenXmlAddinBase.DeserializeClass<List<ColumnFilter>>(xNodeReportDoc.InnerText);

                                            if (string.IsNullOrEmpty(columnFilter.ToString()) && columnSorts.ContainsKey(xNodeReportDoc.Name))
                                            {
                                                columnFilters.Remove(xNodeReportDoc.Name);
                                            }
                                            else
                                            {
                                                if (columnFilters.ContainsKey(xNodeReportDoc.Name))
                                                {
                                                    columnFilters[xNodeReportDoc.Name] = columnFilter;
                                                }
                                                else
                                                {
                                                    columnFilters.Add(xNodeReportDoc.Name, columnFilter);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        List<OXmlTable> tbls = _doc.MainDocumentPart.Document.Body.Descendants<OXmlTable>().ToList();
                        foreach (OXmlTable tbl in tbls)
                        {
                            var tableProperties = tbl.Descendants<TableProperties>().FirstOrDefault();

                            string tableTitle = string.Empty;

                            if (tableProperties.TableCaption != null)
                            {
                                tableTitle = tableProperties.TableCaption.Val.ToString();
                            }

                            if (tableTitle.Contains("DynamicTable"))
                            {
                                SetupDynamicTable(tbl, tableTitle);
                            }

                            Dictionary<string, List<ColumnFilter>> specificColumnFilters = columnFilters.Where(x => x.Key.Contains(string.Format("{0}-", tableTitle.Replace("|", ".")))).ToDictionary(y => y.Key, y => y.Value);
                            Dictionary<string, List<ColumnSort>> specificColumnSorts = columnSorts.Where(x => x.Key.Contains(string.Format("{0}-", tableTitle.Replace("|", ".")))).ToDictionary(y => y.Key, y => y.Value);

                            UpdateTableInformation(tbl, specificColumnFilters, specificColumnSorts, Conditions, enableLog);
                        }

                        /*Update Table Aggregate Fields*/
                        UpdateTableAggregateFields(enableLog);
                    }
                }
                catch (Exception exception)
                {
                    _logger.LogCritical(exception, "Error on ProcessTables");
                    //LoggingSingleton.Instance.LogMessage(exception, enableLog);

                }
            }

        }

        private void SetupDynamicTable(OXmlTable tbl, string tableTitle)
        {
            tableTitle = tableTitle.Replace("DynamicTable:", "").Left("|");
            DataTable dataTable = MainDataSet.Tables[tableTitle];

            var hiddenColumns = new List<string>();

            if (MainDataSet.Tables["meta_data"] != null)
            {
                var foundRows = MainDataSet.Tables["meta_data"].Select(string.Format("table='{0}'", tableTitle));

                foreach (DataRow row in foundRows)
                {
                    if (row["dynamic_hide_column"] != null && row["dynamic_hide_column"].ToString().ToUpper() == "TRUE")
                    {
                        hiddenColumns.Add(row["field"].ToString());
                    }
                }
            }

            if (dataTable == null)
            {
                return;
            }

            var rows = tbl.Descendants<TableRow>();
            RunProperties originalMergeTextProperties = null;
            TableCell tableCell = new TableCell();
            bool hasRepeatHeader = false;

            if (rows.First().Descendants<Run>().Any())
            {
                tableCell = rows.First().Descendants<TableCell>().FirstOrDefault().CloneNode(true) as TableCell;

                //<Assign hasRepeatHeader>
                var tableRowProperty = rows.FirstOrDefault().Descendants<TableRowProperties>();

                foreach (var headerSubProperty in tableRowProperty.FirstOrDefault())
                {
                    if (headerSubProperty as TableHeader != null)
                    {
                        hasRepeatHeader = true;
                    }
                }
                //</Assign hasRepeatHeader>
            }

            Run originalMergeRun;
            if (rows.Last().Descendants<Run>().Any())
            {
                originalMergeRun = rows.Last().Descendants<Run>().First();
                originalMergeTextProperties = originalMergeRun.RunProperties;
            }

            for (int index = rows.Count() - 1; index >= 0; --index)
            {
                tbl.RemoveChild(rows.Last());
            }

            var tableProperties = new TableProperties();
            foreach (var props in tbl.Descendants<TableProperties>())
            {
                foreach (var prop in props)
                {
                    tbl.AppendChild(prop.CloneNode(true));
                }
            }

            tbl.AppendChild(tableProperties);

            var headerCells = new List<TableCell>();
            var mergeCells = new List<TableCell>();
            int colCount = 0;

            /*<Make merge fields>*/
            foreach (DataColumn column in dataTable.Columns)
            {
                if (hiddenColumns.Contains(column.ColumnName))
                {
                    continue;
                }

                TableCell tblCell = tableCell.CloneNode(true) as TableCell;

                bool showT1Column = true;
                bool showT2Column = true;
                if (column.ColumnName.Contains("TableRowNumber"))
                {
                    if (column.ColumnName.Contains("t1."))
                    {
                        showT1Column = false;
                    }
                    else if (column.ColumnName.Contains("t2."))
                    {
                        showT2Column = false;
                    }

                    if (showT1Column && showT2Column)
                    {
                        break;
                    }
                    else
                    {
                        continue;
                    }
                }

                if ((column.ColumnName.Contains("t1.") && !showT1Column) || (column.ColumnName.Contains("t2.") && !showT2Column))
                {
                    continue;
                }

                if (tableCell == null)
                    break;

                List<SimpleField> orignalHeaderFields = tblCell.Descendants<SimpleField>().ToList();
                foreach (SimpleField field in orignalHeaderFields)
                {
                    string columnName = field.Instruction.Value.Replace(" MERGEFIELD ", string.Empty).Trim().Replace(@"\* MERGEFORMAT", string.Empty).Trim();

                    if (columnName.Contains("[Label]"))
                    {
                        var headerRun = new Run(new Text(columnName.Replace("[Label]", column.Caption.Replace("t1.", "").Replace("t2.", ""))));
                        field.Parent.ReplaceChild(headerRun, field);
                    }
                    if (columnName.Contains("[Unit]"))
                    {
                        DataRow metaData = MetaData.Select(string.Format("table='{0}' and field = '{1}'", dataTable.TableName, column)).FirstOrDefault();

                        if (metaData != null)
                        {
                            string unitLabel = metaData["unit_label"].ToString();
                            if (!string.IsNullOrEmpty(unitLabel))
                            {
                                var unitRun = new Run(new Text(columnName.Replace("[Unit]", unitLabel)));
                                field.Parent.ReplaceChild(unitRun, field);
                            }
                        }
                    }
                }

                headerCells.Add(tblCell);

                string instructionText = String.Format(" MERGEFIELD  {0}  \\* MERGEFORMAT ", column.ColumnName);
                var simpleField = new SimpleField() { Instruction = instructionText };

                var run = new Run();

                var text = new Text { Text = String.Format("«{0}»", column.ColumnName) };
                run.AppendChild(text);

                simpleField.AppendChild(run);

                var mergeRun = new Run(simpleField);

                var mergeParagraph = new Paragraph();
                var mergeParagraphProperties = new ParagraphProperties();

                if (originalMergeTextProperties != null)
                {
                    var fieldRuns = simpleField.Descendants<Run>();

                    if (fieldRuns.Any())
                    {
                        fieldRuns.First().RunProperties = (RunProperties)originalMergeTextProperties.CloneNode(true);
                    }

                    mergeParagraphProperties.AppendChild(originalMergeTextProperties.CloneNode(true));

                    if (column.DataType != typeof(string))
                    {
                        mergeParagraphProperties.AppendChild(new Justification { Val = JustificationValues.Right });
                        mergeParagraph.AppendChild(mergeParagraphProperties);
                    }
                }


                mergeParagraph.AppendChild(mergeRun);

                var mergeCell = new TableCell(mergeParagraph);
                mergeCell.AppendChild(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Auto }));

                mergeCells.Add(mergeCell);

                if (++colCount > 62) //63 is the maximum number of columns
                {
                    break;
                }
            }
            /*</Make merge fields>*/
            if (headerCells.Count > 0)
            {
                var headerRow = new TableRow();
                var mergeRow = new TableRow();

                headerRow.Append(headerCells);
                mergeRow.Append(mergeCells);

                if (hasRepeatHeader)
                {
                    headerRow.Append(new TableHeader());
                }

                tbl.AppendChild(headerRow);
                tbl.AppendChild(mergeRow);
            }
        }

        private void UpdateTableInformation(OXmlTable table, Dictionary<string, List<ColumnFilter>> columnFilters, Dictionary<string, List<ColumnSort>> columnSorts, List<Condition> cachedConditions, bool enableLog)
        {
            try
            {
                string tableTitle = string.Empty;
                string originalTableTitle = string.Empty;

                List<TableRow> rows = table.Descendants<TableRow>().ToList();
                List<Condition> conditions = cachedConditions.Clone();
                Dictionary<string, string> conditionFormulaMapping = new Dictionary<string, string>();

                TableRowProperties dataRowProperties = null;

                int rowToClone = 1;

                TableDescription tableDescription = table.Descendants<TableDescription>().FirstOrDefault();
                if (tableDescription != null)
                {
                    string descriptionText = tableDescription.Val;
                    var descriptions = descriptionText.Split('|');
                    string templateRow = descriptions.FirstOrDefault(x => x.Contains("TemplateRow:"));
                    if (!string.IsNullOrEmpty(templateRow))
                    {
                        int.TryParse(templateRow.Replace("TemplateRow:", "").Trim(), out rowToClone);
                    }
                }

                if (rows.Count >= 2 && rows[rowToClone].TableRowProperties != null)
                {
                    dataRowProperties = rows[rowToClone].TableRowProperties.CloneNode(true) as TableRowProperties;
                }

                if (table != null && table.Descendants<TableProperties>().FirstOrDefault().TableCaption != null)
                {
                    originalTableTitle = table.Descendants<TableProperties>().FirstOrDefault().TableCaption.Val.ToString();
                    tableTitle = originalTableTitle.Left("|");

                    if (tableTitle.Contains("DynamicTable:"))
                    {
                        tableTitle = tableTitle.Replace("DynamicTable:", "");
                    }
                }

                if (!string.IsNullOrEmpty(tableTitle))
                {
                    int rowNumber = 1;

                    DataTable mydt = MainDataSet.Tables[tableTitle];

                    DataTable metadataStringFormat = null;

                    if (MetaData != null)
                    {
                        if (MetaData.Columns["table"] != null && MetaData.Columns["field"] != null && MetaData.Columns["number_format"] != null)
                        {
                            DataRow[] rowsStringFormat = MetaData.Select(string.Format("table='{0}' and (number_format is not null or (data_type is not null and format is not null))", tableTitle));

                            if (rowsStringFormat.Length > 0)
                            {
                                metadataStringFormat = rowsStringFormat.CopyToDataTable();
                            }
                        }
                    }

                    if (mydt != null)
                    {
                        mydt = FilterSortDataTable(mydt, columnSorts, columnFilters);
                    }

                    if (mydt != null && mydt.Rows.Count > 0)
                    {
                        Boolean hasTotalRow = false;
                        Regex rgx = new Regex(@"\«.*?\»");

                        if (rows.Count > 2)
                        {
                            hasTotalRow = true;
                        }

                        TableRow templateRow = null;

                        foreach (var condition in conditions)
                        {
                            if (condition.Table == tableTitle)
                            {
                                if (!conditionFormulaMapping.ContainsKey(condition.Table + "_" + condition.Name))
                                {
                                    var tableFormula = CreateDataTableFormula(enableLog, condition, mydt);
                                    conditionFormulaMapping.Add(condition.Table + "_" + condition.Name, tableFormula.FormulaName);
                                }
                            }
                        }

                        foreach (DataRow row in mydt.Rows)
                        {
                            if (rows.Count <= 1)
                            {
                                continue;
                            }

                            templateRow = rows[rowToClone];
                            var clonedRow = (TableRow)templateRow.Clone();
                            var cells = clonedRow.Descendants<TableCell>().ToList();
                            //var runs = cells[0].Descendants<Run>().ToList();

                            //List<TableCell> myCells = new List<TableCell>();
                            var tableRow = new TableRow();
                            foreach (var cell in cells)
                            {
                                var newCell = (TableCell)cell.Clone();


                                var inlineParts = newCell.Descendants<OXmlWordProc.Inline>().ToList();
                                foreach (var inlinePart in inlineParts)
                                {
                                    if (string.IsNullOrEmpty(inlinePart.DocProperties.Title) || !row.Table.Columns.Contains(inlinePart.DocProperties.Title))
                                    {
                                        //inlinePart.Parent.RemoveChild(inlinePart);
                                        continue;
                                    }



                                    string fileName = row[inlinePart.DocProperties.Title].ToString();
                                    Boolean deleteImageObject = true;

                                    if (File.Exists(fileName))
                                    {
                                        var imagePart = inlinePart.Descendants<OXmlDrawing.Blip>().FirstOrDefault();

                                        ScaleImage(new FileInfo(fileName), inlinePart);

                                        ReplaceImage(imagePart, new FileInfo(fileName), enableLog);
                                        deleteImageObject = false;
                                        inlinePart.DocProperties.Title = "";
                                    }

                                    if (deleteImageObject)
                                    {
                                        //newCell.RemoveChild(inlinePart);
                                    }

                                }
                                /*<Replace Simple Fields>*/
                                List<SimpleField> simpleFields = newCell.Descendants<SimpleField>().ToList();
                                foreach (var simpleField in simpleFields)
                                {
                                    string columnName = simpleField.Instruction.Value.Replace(" MERGEFIELD ", string.Empty).Trim().Replace(@"\* MERGEFORMAT", string.Empty).Trim();

                                    if (columnName.Contains("StandAlone:") || columnName.Contains("SA:") || columnName.Contains("Units:"))
                                        continue;

                                    if (columnName == string.Empty)
                                    {
                                        columnName = simpleField.InnerText.Replace("«", string.Empty).Replace("»", string.Empty);
                                    }

                                    string replaceText = string.Empty;

                                    if (mydt.Columns.Contains(columnName))
                                    {
                                        replaceText = row[columnName].ToString();
                                    }

                                    if (columnName == "RowNumber")
                                    {
                                        replaceText = rowNumber++.ToString(CultureInfo.InvariantCulture);
                                    }

                                    if (columnName.Contains("CONDITION:"))
                                    {
                                        //Process conditions inside the table as the "ProcessCondition" method doesn't support data tables and losses references for table and data row
                                        string fieldText = simpleField.InnerText;

                                        if (string.IsNullOrEmpty(fieldText))
                                        {
                                            fieldText = simpleField.Instruction;
                                        }
                                        var condition = conditions.Find(x => fieldText.Contains("CONDITION:" + x.Name + "»") ||
                                                 simpleField.Instruction == String.Format(" MERGEFIELD BEGIN_CONDITION:{0} \\* MERGEFORMAT ", x.Name) ||
                                                 simpleField.Instruction == String.Format(" MERGEFIELD END_CONDITION:{0} \\* MERGEFORMAT ", x.Name));

                                        if (condition != null && conditionFormulaMapping.ContainsKey(condition.Table + "_" + condition.Name))
                                        {
                                            var formulaColumnName = conditionFormulaMapping[condition.Table + "_" + condition.Name];
                                            bool conditionTrueFalse;
                                            bool.TryParse(row[formulaColumnName].ToString(), out conditionTrueFalse);
                                            var conditionResult = new Tuple<string, bool>(condition.Name, conditionTrueFalse);


                                            RemoveConditionField(simpleField, fieldText, conditionResult);
                                        }

                                        continue;

                                    }

                                    if (metadataStringFormat != null)
                                    {
                                        DataRow[] formatRows = metadataStringFormat.Select(string.Format("field='{0}'", columnName));
                                        if (formatRows.Length > 0)
                                        {
                                            try
                                            {
                                                string stringFormat = formatRows[0]["number_format"].ToString();
                                                if (!string.IsNullOrEmpty(stringFormat))
                                                {
                                                    if (replaceText.IsNumeric())
                                                    {
                                                        decimal replaceNumber;
                                                        decimal.TryParse(replaceText, out replaceNumber);
                                                        replaceText = replaceNumber.ToString(stringFormat);
                                                    }
                                                    else
                                                    {
                                                        //replaceText = replaceText.ToString("MM/dd/yyyy");

                                                    }
                                                }
                                            }
                                            catch (Exception exception)
                                            {
                                                //LoggingSingleton.Instance.LogMessage(exception, enableLog);

                                                //suppress error, continue
                                            }

                                            try
                                            {
                                                string dataType = formatRows[0]["data_type"].ToString();
                                                string format = formatRows[0]["format"].ToString();

                                                if (!string.IsNullOrEmpty(dataType) && !string.IsNullOrEmpty(format))
                                                {
                                                    switch (dataType.ToUpper())
                                                    {
                                                        case "DATE":
                                                            DateTime replaceDate;
                                                            DateTime.TryParse(replaceText, out replaceDate);

                                                            replaceText = replaceDate.ToString(format);
                                                            break;

                                                        case "NUMBER":
                                                            decimal replaceNumber;
                                                            decimal.TryParse(replaceText, out replaceNumber);

                                                            replaceText = replaceNumber.ToString(format);
                                                            break;
                                                    }

                                                }

                                            }
                                            catch (Exception exception)
                                            {
                                                //LoggingSingleton.Instance.LogMessage(exception, enableLog);

                                                //suppress error, continue
                                            }
                                        }
                                    }

                                    replaceText = NumberFormatFromColumnName(columnName, replaceText);

                                    ReplaceMergeFieldInRow(simpleField, replaceText);
                                }
                                /*</Replace Simple Fields>*/

                                /*<Replace Tags in Runs>*/
                                List<Run> cellRuns = newCell.Descendants<Run>().Where(x => x.InnerText.Contains("«")).ToList();

                                foreach (var run in cellRuns)
                                {
                                    string replaceText = run.InnerText;

                                    MatchCollection matches = rgx.Matches(replaceText);

                                    foreach (Match match in matches)
                                    {
                                        string columnName = match.ToString().Replace("«", string.Empty).Replace("»", string.Empty);

                                        if (columnName.Contains("StandAlone:") || columnName.Contains("SA:") || columnName.Contains("Units:") || columnName.Contains("CONDITION:"))
                                            continue;

                                        if (columnName == "RowNumber")
                                        {
                                            replaceText = rowNumber++.ToString(CultureInfo.InvariantCulture);
                                        }
                                        else
                                        {
                                            if (mydt.Columns.Contains(columnName))
                                            {
                                                replaceText = ReplaceMailMergeValue(match, replaceText, row[match.ToString().Replace("«", string.Empty).Replace("»", string.Empty)].ToString());
                                            }
                                            else
                                            {
                                                replaceText = replaceText.Replace(match.ToString(), string.Empty);
                                            }
                                        }
                                    }

                                    if (run.InnerText != replaceText)
                                    {
                                        run.RemoveAllChildren<Text>();
                                        run.AppendChild(new Text(replaceText));
                                    }
                                }

                                /*</Replace Tags in Runs>*/

                                tableRow.Append(newCell);
                            }

                            if (hasTotalRow)
                            {
                                //Insert Row before last row
                                table.InsertBefore(tableRow, rows[rows.Count - 1]);
                            }
                            else
                            {
                                //Insert row at end
                                if (dataRowProperties != null)
                                {
                                    // trPr must be the first child of a table row (before the cells);
                                    // appending it after the cells is invalid OOXML -> Word "unreadable content".
                                    tableRow.InsertAt((OpenXmlElement)dataRowProperties.CloneNode(true), 0);
                                }

                                table.AppendChild(tableRow);
                            }
                        }

                        if (templateRow != null)
                        {
                            templateRow.Remove();
                        }
                    }

                }
            }
            catch (Exception exception)
            {
                //LoggingSingleton.Instance.LogMessage(exception, enableLog);

            }


        }

        private string NumberFormatFromColumnName(string columnName, string replaceText)
        {
            try
            {
                decimal replaceNumber;
                if (!decimal.TryParse(replaceText, out replaceNumber))
                {
                    return replaceText;
                }

                string numberFormat = string.Empty;

                var numberFormatSplit = columnName.Split(new string[] { "__" }, StringSplitOptions.None);
                if (numberFormatSplit.Count() > 1)
                {
                    numberFormat = numberFormatSplit.LastOrDefault();

                    if (!string.IsNullOrEmpty(numberFormat))
                    {
                        const string pattern = "[CcDcEeFfGgNnPp][0-9]?[0-9]?";

                        var match = Regex.Matches(numberFormat, pattern);

                        if (match.Count == 0)
                        {
                            return replaceText;
                        }
                    }
                }

                if (string.IsNullOrEmpty(numberFormat))
                {
                    return replaceText;
                }

                return replaceNumber.ToString(numberFormat);
            }
            catch (Exception)
            {
                return replaceText;
            }
        }

        private void CreateFieldsFromData()
        {
            SetDocText();

            Regex rgx = new Regex(@"\<w:t\>&lt;IMAGE-(.*?)&gt;\<\/w:t\>");

            MatchCollection matches = rgx.Matches(_docText);

            // make matches unique ** speed **
            foreach (var match in matches)
            {
                string fieldText = match.ToString().Replace(@"<w:t>&lt;", "").Replace(@"&gt;</w:t>", "");
                string instructionText = String.Format(" MERGEFIELD  {0}  \\* MERGEFORMAT", fieldText);
                SimpleField simpleField1 = new SimpleField() { Instruction = instructionText };

                Run run = new Run();

                RunProperties runProperties = new RunProperties();
                NoProof noProof = new NoProof();

                runProperties.Append(noProof);
                Text text1 = new Text();
                text1.Text = String.Format("«{0}»", fieldText);

                run.Append(runProperties);
                run.Append(text1);

                simpleField1.Append(run);

                Paragraph paragraph = new Paragraph();
                paragraph.Append(new OpenXmlElement[] { simpleField1 });

                _docText = _docText.Replace(match.ToString(), paragraph.InnerXml);
            }

            WriteDocTextToFile();
        }

        private DataTable FilterSortDataTable(DataTable tbl, Dictionary<string, List<ColumnSort>> columnSorts, Dictionary<string, List<ColumnFilter>> columnFilters)
        {
            //<Filter tbl>
            StringBuilder filterString = new StringBuilder();
            int tabCount = 0;

            foreach (var grpFilter in columnFilters)
            {
                foreach (ColumnFilter columnFilter in grpFilter.Value)
                {

                    if (columnFilter != null && columnFilter.Column != null && !string.IsNullOrEmpty(columnFilter.Column.DisplayName))
                    {
                        string tabs = String.Concat(Enumerable.Repeat("\t", tabCount));

                        if (columnFilter.OpenParen == "(")
                        {
                            filterString.AppendLine(string.Format("{0}{1}", tabs, "("));
                            tabs = String.Concat(Enumerable.Repeat("\t", ++tabCount));
                        }

                        if (!tbl.Columns.Contains(columnFilter.Column.DisplayName))
                            continue;

                        Type dataColumnType = tbl.Columns[columnFilter.Column.DisplayName].DataType;
                        Decimal result;

                        if (dataColumnType == typeof(decimal) && decimal.TryParse(columnFilter.Value, out result))
                        {
                            filterString.AppendLine(string.Format("{0}{1} {2} {3}", tabs, columnFilter.Column.DisplayName, columnFilter.Operator, result));
                        }
                        else
                        {
                            filterString.AppendLine(string.Format("{0}{1} {2} {3}", tabs, columnFilter.Column.DisplayName, columnFilter.Operator, WrapStringInQuotes(columnFilter.Value)));
                        }

                        if (!string.IsNullOrEmpty(columnFilter.AndOr))
                        {
                            filterString.AppendLine(string.Format("{0}{1}", tabs, columnFilter.AndOr));
                        }

                        if (columnFilter.CloseParen == ")")
                        {
                            tabs = String.Concat(Enumerable.Repeat("\t", --tabCount));
                            filterString.AppendLine(string.Format("{0}{1}", tabs, ")"));
                        }
                    }
                }
            }

            if (filterString != new StringBuilder() && !string.IsNullOrEmpty(filterString.ToString()))
            {
                string tblName = tbl.TableName;
                DataRow[] drTablView = tbl.Select(filterString.ToString());

                if (drTablView.Any())
                {
                    tbl = drTablView.CopyToDataTable();
                    tbl.TableName = tblName;
                }
                else
                {
                    tbl = tbl.Clone();
                    //tbl.Clear();
                    tbl.TableName = tblName;
                }
            }
            // </Filter tbl>

            // <Sort tbl>
            string sortString = null;
            foreach (var grpSort in columnSorts)
            {
                string grpToSort = grpSort.Key.Contains("-SORT.") ? grpSort.Key.Replace("-SORT.", "|") : grpSort.Key.Replace("-SORT", "");

                if (grpToSort.Contains("."))
                {
                    var splitGrpToSort = grpToSort.Split('.');
                    int tableNumber = 0;

                    if (splitGrpToSort.Length > 1 && int.TryParse(splitGrpToSort.Last(), out tableNumber))
                    {
                        grpToSort = string.Join(".", splitGrpToSort.Take(splitGrpToSort.Length - 1));
                    }
                }

                if (tbl.TableName == XMLHelper.XMLEscapeCharsToSpecialChars(grpToSort))
                {
                    foreach (ColumnSort columnSort in grpSort.Value)
                    {
                        if (columnSort.Column != null && !string.IsNullOrEmpty(columnSort.Column.DisplayName) && tbl.Columns.Contains(columnSort.Column.DisplayName))
                        {
                            sortString += string.Format("{0} {1}, ", columnSort.Column.DisplayName, columnSort.Sort);
                        }
                    }

                    sortString = sortString != null && sortString.Length > 2 ? sortString.Substring(0, sortString.Length - 2) : string.Empty;
                    break;
                }
            }

            if (!string.IsNullOrEmpty(sortString))
            {
                DataView dataView = tbl.DefaultView;

                if (sortString != null)
                {
                    dataView.Sort = sortString.Replace("Ascending", "ASC").Replace("Descending", "DESC");
                }

                DataTable tempTbl = dataView.ToTable();

                foreach (DataColumn column in tbl.Columns)
                {
                    if (!string.IsNullOrEmpty(column.Expression))
                    {
                        tempTbl.Columns[column.ColumnName].Expression = column.Expression;
                    }
                }

                tbl = tempTbl;
            }
            // </Sort tbl>


            //<RunningTotals>
            if (tbl.Rows.Count > 0)
            {

                foreach (var reportDocProperty in _reportDocPropertyList)
                {
                    foreach (XmlNode xNodeReportDoc in reportDocProperty)
                    {
                        if (xNodeReportDoc.Name.ToUpper().Contains("TABLEFORMULA"))
                        {
                            List<TableFormula> runningTotals = OpenXmlAddinBase.DeserializeClass<List<TableFormula>>(xNodeReportDoc.InnerText);

                            foreach (var runningTotal in runningTotals)
                            {
                                if (runningTotal.Table == tbl.TableName && runningTotal.Formula.ToUpper().Contains("RUNNINGTOTAL"))
                                {

                                    string runningColumn = runningTotal.Formula;
                                    runningColumn = runningColumn.ToUpper().Replace("RUNNINGTOTAL", string.Empty).Trim();
                                    runningColumn = runningColumn.Replace(")", "").Replace("(", "").Replace("-", "");
                                    runningColumn = runningColumn.Replace("[", "").Replace("]", "");
                                    runningColumn = runningColumn.Replace("'", "").Trim();

                                    string columnName = runningTotal.FormulaName;

                                    double runningValue = 0;
                                    for (int rowIndex = 0; rowIndex < tbl.Rows.Count; rowIndex++)
                                    {
                                        double cellValue;
                                        double.TryParse(tbl.Rows[rowIndex][runningColumn].ToString(), out cellValue);

                                        if (rowIndex == 0)
                                        {
                                            runningValue = cellValue;
                                            tbl.Rows[rowIndex][columnName] = runningValue;
                                        }
                                        else
                                        {
                                            runningValue += cellValue;
                                            tbl.Rows[rowIndex][columnName] = runningValue;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                //</RunningTotals>

            }
            return tbl;
        }

        private string ReplaceMailMergeValue(Match match, string cellValue, string replaceValue)
        {
            string emptyCell = cellValue.Replace(match.ToString(), string.Empty);

            if (emptyCell == "\r\a")
            {
                cellValue = cellValue.Replace(emptyCell, string.Empty);
            }

            if (!string.IsNullOrEmpty(cellValue))
                cellValue = cellValue.Replace(match.ToString(), replaceValue);//.Replace(emptyCell, string.Empty);

            return cellValue;
        }

        private string WrapStringInQuotes(string columnValue)
        {
            return "'" + columnValue.Replace("\"", "").Replace("'", "") + "'";
        }

        private void ReplaceRemainingFields(bool enableLog)
        {
            ConvertPartToSimpleField();

            /*<Replace Simple Fields>*/
            List<SimpleField> docSimpleFields = new List<SimpleField>();
            List<OpenXmlUnknownElement> openXmlUnknownElements = new List<OpenXmlUnknownElement>();

            try
            {
                //<Header>
                foreach (var headerPart in _doc.MainDocumentPart.HeaderParts)
                {
                    openXmlUnknownElements.AddRange(headerPart.Header.Descendants<OpenXmlUnknownElement>().Where(x => x.LocalName == "fldSimple"));
                    docSimpleFields.AddRange(headerPart.Header.Descendants<SimpleField>());
                }
                //</Header>

                //<Footer>
                foreach (var footerPart in _doc.MainDocumentPart.FooterParts)
                {
                    openXmlUnknownElements.AddRange(footerPart.Footer.Descendants<OpenXmlUnknownElement>().Where(x => x.LocalName == "fldSimple"));
                    docSimpleFields.AddRange(footerPart.Footer.Descendants<SimpleField>());
                }
                //</Footer>

                //<Body>
                openXmlUnknownElements.AddRange(_doc.MainDocumentPart.Document.Descendants<OpenXmlUnknownElement>().Where(x => x.LocalName == "fldSimple"));
                docSimpleFields.AddRange(_doc.MainDocumentPart.Document.Descendants<SimpleField>());
                //</Body>

            }
            catch (Exception ex)
            {

            }
            foreach (var simpleField in docSimpleFields)
            {
                try
                {
                    if (simpleField.InnerXml.Contains("Sum(ABOVE)") || simpleField.InnerXml.Contains("Max(ABOVE)")
                         || simpleField.InnerXml.Contains("Min(ABOVE)") || simpleField.InnerXml.Contains("Avg(ABOVE)")
                         || simpleField.InnerXml.Contains("IMAGE-")
                        || (simpleField.Instruction.InnerText.Contains("PAGE") && string.IsNullOrEmpty(GetFieldValue(simpleField, enableLog))))
                    {
                        continue;
                    }

                    if (simpleField.InnerXml.Contains("SUBREPORT:"))
                    {
                        ProcessSubreportSimpleField(simpleField, enableLog);
                    }
                    else
                    {
                        ReplaceMergeFieldInRow(simpleField, GetFieldValue(simpleField, enableLog));
                    }
                }
                catch (Exception exc)
                {
                    //LoggingSingleton.Instance.LogMessage(exc, enableLog);
                    _logger.LogCritical(exc, "ReplaceRemainingFields");

                    AddinBase.ErrorMessages.Add(exc.Message);
                }
            }

            foreach (var openXmlUnknownElement in openXmlUnknownElements)
            {
                try
                {
                    if (openXmlUnknownElement.InnerXml == "" || openXmlUnknownElement.InnerXml.Contains("Sum(ABOVE)") || openXmlUnknownElement.InnerXml.Contains("Max(ABOVE)")
                         || openXmlUnknownElement.InnerXml.Contains("Min(ABOVE)") || openXmlUnknownElement.InnerXml.Contains("Avg(ABOVE)")
                        || openXmlUnknownElement.InnerXml.Contains("PAGE") || openXmlUnknownElement.InnerXml.Contains("IMAGE-"))
                    {
                        continue;
                    }

                    if (openXmlUnknownElement.OuterXml.Contains("SUBREPORT:"))
                    {
                        ProcessSubreportUnknownElement(openXmlUnknownElement, enableLog);
                    }
                    else
                    {
                        ReplaceUnknownFields(openXmlUnknownElement, GetFieldValue(openXmlUnknownElement, enableLog));
                    }
                }
                catch (Exception exc)
                {
                    //LoggingSingleton.Instance.LogMessage(exc, enableLog);
                    _logger.LogCritical(exc, "ReplaceRemainingFields");
                    AddinBase.ErrorMessages.Add(exc.Message);
                }
            }

            //<Setting Document to Update when Open if there are Word Formulas>
            var containsDirtyFormulas = _doc.MainDocumentPart.Document.Descendants<OpenXmlElement>().Where(x => !string.IsNullOrEmpty(x.InnerText) && x.InnerText.Contains("ABOVE"));

            if (containsDirtyFormulas.Any())
            {
                var updateFields = new UpdateFieldsOnOpen { Val = new OnOffValue(true) };
                DocumentSettingsPart settingsPart = _doc.MainDocumentPart.GetPartsOfType<DocumentSettingsPart>().FirstOrDefault();
                if (settingsPart != null)
                {
                    settingsPart.Settings.PrependChild(updateFields);
                    settingsPart.Settings.Save();
                }
            }
            //</Setting Document to Update when Open if there are Word Formulas>
        }

        private void ProcessSubreportSimpleField(SimpleField simpleField, bool enableLog)
        {
            try
            {
                string subreportName = simpleField.Instruction;
                subreportName = subreportName.Replace("SUBREPORT:", "").Replace("MERGEFIELD", "").Replace(@"\* MERGEFORMAT", "").Trim();

                AltChunk subreportAltChunk = GetSubreport(subreportName);

                if (subreportAltChunk != null)
                {
                    //simpleField.Parent.InsertAfter(subreportAltChunk, simpleField);
                    simpleField.Parent.Parent.InsertBefore(subreportAltChunk, simpleField.Parent);
                }
            }
            catch (Exception exc)
            {
                //LoggingSingleton.Instance.LogMessage(MxSLogLevel.Error, "OpenXMLReportGenerator", "ProcessSubreportSimpleField - " + exc.Message + " | " + exc.StackTrace, enableLog);
                _logger.LogCritical("OpenXMLReportGenerator", "ProcessSubreportSimpleField - " + exc.Message + " | " + exc.StackTrace);
                AddinBase.ErrorMessages.Add(exc.Message);
            }

            ReplaceMergeFieldInRow(simpleField, string.Empty);
        }

        private void ProcessSubreportUnknownElement(OpenXmlUnknownElement unknownElement, bool enableLog)
        {
            try
            {
                string subreportName = unknownElement.OuterXml;

                string regexPattern = @"MERGEFIELD(.*?)MERGEFORMAT";
                Regex regexText = new Regex(regexPattern);
                MatchCollection matches = regexText.Matches(subreportName);

                if (matches.Count > 0)
                {
                    subreportName = matches[0].ToString().Replace("SUBREPORT:", "").Replace("MERGEFIELD", "").Replace(@"\* MERGEFORMAT", "").Trim();
                }

                AltChunk subreportAltChunk = GetSubreport(subreportName);

                if (subreportAltChunk != null)
                {
                    //This may be a little weak, I'm just not sure what the unknownElement could be.  Works in my test examples
                    unknownElement.Parent.Parent.Parent.InsertAfter(subreportAltChunk, unknownElement.Parent.Parent);
                }
            }
            catch (Exception exc)
            {
                //LoggingSingleton.Instance.LogMessage(exc, enableLog);
                _logger.LogCritical(exc, "OpenXMLReportGenerator", "ProcessSubreportUnknownElement");
                AddinBase.ErrorMessages.Add(exc.Message);
            }

            var someRun = new Run();
            someRun.Append(new Text(""));
            OpenXmlElement parent = unknownElement.Parent;
            parent.ReplaceChild(someRun, unknownElement);

        }

        private AltChunk GetSubreport(string subreportName)
        {
            foreach (var reportDocProperty in _reportDocPropertyList)
            {
                foreach (XmlNode xNodeReportDoc in reportDocProperty)
                {
                    if (xNodeReportDoc.Name != "Subreport")
                    {
                        continue;
                    }

                    var subreports = OpenXmlAddinBase.DeserializeClass<List<Subreport>>(xNodeReportDoc.InnerText);

                    Subreport subreport = subreports.FirstOrDefault(x => x.SubreportName == subreportName);

                    if (subreport != null)
                    {
                        string fileName = string.Format("{0}.{1}", subreport.SubreportNamespace, subreport.SubreportName);

                        if (!fileName.Contains(".doc"))
                        {
                            fileName = fileName + ".docx";
                        }

                        string filePath = SavePath + @"\" + fileName;

                        if (!string.IsNullOrEmpty(subreport.SubreportName))
                        {
                            if (!WinFileSystem.Exists(filePath))
                                return null;

                            string altChunkId = "AltChunkId" + new Random((int)DateTime.Now.Ticks).Next(0, 1000000000);

                            AlternativeFormatImportPart chunk = _doc.MainDocumentPart.AddAlternativeFormatImportPart(AlternativeFormatImportPartType.WordprocessingML, altChunkId);

                            chunk.FeedData(File.Open(filePath, FileMode.Open));

                            AltChunk altChunk = new AltChunk();

                            altChunk.Id = altChunkId;

                            return altChunk;

                        }
                    }
                }
            }

            return null;
        }

        private void UpdateTableAggregateFields(bool enableLog)
        {
            List<SimpleField> simpleFields = _doc.MainDocumentPart.Document.Body.Descendants<SimpleField>().ToList();
            try
            {
                foreach (var simpleField in simpleFields)
                {
                    string fieldText = simpleField.InnerText;

                    if (string.IsNullOrEmpty(fieldText))
                    {
                        fieldText = simpleField.Instruction;
                    }

                    if (fieldText.ToUpper().Contains(@"=")
                        &&
                        (
                            fieldText.ToUpper().Contains(@"SUM(ABOVE)") ||
                            fieldText.ToUpper().Contains(@"AVERAGE(ABOVE)") ||
                            fieldText.ToUpper().Contains(@"MAX(ABOVE)") ||
                            fieldText.ToUpper().Contains(@"MIN(ABOVE)")
                        )
                        &&
                        fieldText.ToUpper().Contains(@"\* MERGEFORMAT")
                        )
                    {
                        simpleField.Dirty = true;
                    }

                }
            }
            catch (Exception exception)
            {
                //LoggingSingleton.Instance.LogMessage(exception, enableLog);
                _logger.LogCritical(exception, "Error on UpdateTableAggregateFields");
            }
        }

        private string GetFieldValue(OpenXmlElement openXmlElement, bool enableLog)
        {
            if (openXmlElement == null || string.IsNullOrEmpty(openXmlElement.InnerText))
            {
                return string.Empty;
            }

            string columnName = openXmlElement.InnerText.Replace("«", string.Empty).Replace("»", string.Empty);
            if (columnName == string.Empty)
            {
                columnName = openXmlElement.OuterXml;
            }

            if (columnName.Contains("StandAlone:") || columnName.Contains("SA:") || columnName.Contains("Units:"))
            {
                if ((openXmlElement as SimpleField) != null)
                {
                    columnName = (openXmlElement as SimpleField).Instruction.Value;
                }
                if ((openXmlElement.Parent as SimpleField) != null)
                {
                    columnName = (openXmlElement.Parent as SimpleField).Instruction.Value;
                }
                else if ((openXmlElement.Parent.Parent as SimpleField) != null)
                {
                    columnName = (openXmlElement.Parent.Parent as SimpleField).Instruction.Value;
                }
                else if (openXmlElement.OuterXml.Contains("MERGEFIELD"))
                {
                    string regexPattern = @"MERGEFIELD(.*?)MERGEFORMAT";
                    Regex regexText = new Regex(regexPattern);
                    MatchCollection matches = regexText.Matches(openXmlElement.OuterXml);

                    if (matches.Count > 0)
                    {
                        columnName = matches[0].ToString();
                    }
                }
                else
                {
                    try
                    {
                        string regexPattern = @"MERGEFIELD(.*?)~" + columnName.Right(":");
                        Regex regexText = new Regex(regexPattern);
                        MatchCollection matches = regexText.Matches(openXmlElement.Parent.Parent.InnerXml);

                        if (matches.Count > 0)
                        {
                            columnName = matches[0].ToString();
                        }

                    }
                    catch (Exception exception)
                    {
                        //LoggingSingleton.Instance.LogMessage(exception, enableLog);
                        _logger.LogCritical(exception, "Error on GetFieldValue");
                        //Continue
                    }
                }
            }

            if (columnName.Contains("Units:") || columnName.Contains("StandAlone:") ||
                columnName.Contains("SA:") || columnName.Contains("ReportDoc-"))
            {
                string sTempName = columnName.Replace("MERGEFIELD", string.Empty);
                sTempName = sTempName.Replace("MERGEFORMAT", string.Empty);
                sTempName = sTempName.Replace(@"\*", string.Empty).Trim();

                //<Units>
                if (MetaData != null && sTempName.StartsWith("Units:"))
                {
                    string field = sTempName.Right(":");
                    string tableName = field.Left("~");
                    string labelName = field.Right("~");
                    DataTable tbl = MainDataSet.GetDataTable(tableName);

                    if (tbl != null)
                    {
                        if (field.IndexOf('.') > 0)
                        {
                            labelName = field.Substring(field.Length - field.Reverse().IndexOf('.'));
                        }
                    }
                    List<DataRow> metadataRows = (from rows in MetaData.AsEnumerable()
                                                  where rows.Field<string>("table") == tableName &&
                                                        rows.Field<string>("field") == labelName
                                                  select rows).ToList();

                    if (metadataRows.Any())
                    {
                        string unitLabel = metadataRows[0].Get<string>("unit_label", enableLog);
                        return unitLabel;
                    }
                }
                //</Units>

                //<StandAlone>
                if (sTempName.StartsWith("StandAlone:") || columnName.Contains("SA:"))
                {
                    foreach (var reportDocProperty in _reportDocPropertyList)
                    {
                        foreach (XmlNode xNodeReportDoc in reportDocProperty)
                        {
                            string xNodeName = xNodeReportDoc.Name.Replace("-", ":");
                            if (xNodeReportDoc.Attributes != null && xNodeReportDoc.Attributes.Count > 0)
                            {
                                if (xNodeReportDoc.Attributes.GetNamedItem("name").ToString().Length > 0)
                                    xNodeName = xNodeReportDoc.Attributes.GetNamedItem("name").InnerXml;
                            }
                            if (sTempName == xNodeName)
                            {
                                sTempName = xNodeReportDoc.InnerText;
                                break;
                            }
                        }
                    }

                    string field = sTempName.Right("-").Right(":");
                    string tableName = field.Left("~");
                    string labelName = field.Right("~");

                    DataTable tbl = MainDataSet.GetDataTable(tableName);

                    string standAlone = string.Empty;

                    if (tbl != null && (tbl.Rows.Count > 0) && tbl.Columns.Contains(labelName))
                    {
                        standAlone = tbl.Rows[0].Get<string>(labelName, enableLog);

                        string dataType = null;
                        string format = null;

                        List<DataRow> metadataRows = (from rows in MetaData.AsEnumerable()
                                                      where rows.Field<string>("table") == tableName &&
                                                            rows.Field<string>("field") == labelName
                                                      select rows).ToList();
                        if (metadataRows.Any())
                        {
                            dataType = metadataRows[0].Get<string>("data_type", enableLog);
                            format = metadataRows[0].Get<string>("format", enableLog);
                        }

                        try
                        {

                            if (!string.IsNullOrEmpty(dataType) && !string.IsNullOrEmpty(format))
                            {
                                switch (dataType.ToUpper())
                                {
                                    case "DATE":
                                        DateTime replaceDate;
                                        DateTime.TryParse(standAlone, out replaceDate);

                                        standAlone = replaceDate.ToString(format);
                                        break;

                                    case "NUMBER":
                                        decimal replaceNumber;
                                        decimal.TryParse(standAlone, out replaceNumber);

                                        standAlone = replaceNumber.ToString(format);
                                        break;
                                }

                            }

                            standAlone = NumberFormatFromColumnName(labelName, standAlone);

                        }
                        catch (Exception exception)
                        {
                            //LoggingSingleton.Instance.LogMessage(exception, enableLog);
                            _logger.LogCritical(exception, "Error on GetFieldValue");
                            //suppress error, continue
                        }
                    }


                    return standAlone;
                }

                //</StandAlone>

                //<ReportDoc Tags>
                if (sTempName.StartsWith("ReportDoc-"))
                {
                    if (MainDataSet.Tables["from_app"] != null && MainDataSet.Tables["from_app"].Rows.Count > 0)
                    {
                        if (MainDataSet.Tables["from_app"].Columns[sTempName] != null)
                        {
                            string reportDocValue = MainDataSet.Tables["from_app"].Rows[0][sTempName].ToString();
                            return reportDocValue;
                        }
                    }
                }
                //</ReportDoc Tags>

            }
            return string.Empty;
        }

        private string ConvertStringToHex(string asciiString)
        {
            string hex = "";
            foreach (char c in asciiString)
            {
                int tmp = c;
                hex += String.Format("{0:x2}", (uint)System.Convert.ToUInt32(tmp.ToString()));
            }
            return hex;
        }

        private string ConvertHexToString(string hexValue)
        {
            string StrValue = "";
            while (hexValue.Length > 0)
            {
                StrValue += System.Convert.ToChar(System.Convert.ToUInt32(hexValue.Substring(0, 2), 16)).ToString();
                hexValue = hexValue.Substring(2, hexValue.Length - 2);
            }
            return StrValue;
        }

        private void ReplaceToc()
        {
            SimpleField tableOfContents = _doc.MainDocumentPart.Document.Body.Descendants<SimpleField>().FirstOrDefault(b => b.InnerText.Contains("ReportDoc-TOC"));

            if (tableOfContents != null)
            {
                OpenXmlElement parent = tableOfContents.Parent;

                if (parent != null)
                {
                    SdtBlock sdtBlock = GenerateTableOfContents();

                    parent.ReplaceChild(sdtBlock, tableOfContents);
                }
            }
        }

        // Creates an SdtBlock instance and adds its children.
        private SdtBlock GenerateTableOfContents()
        {
            SdtBlock sdtBlock1 = new SdtBlock();

            SdtProperties sdtProperties1 = new SdtProperties();
            SdtId sdtId1 = new SdtId() { Val = -1533185764 };

            SdtContentDocPartObject sdtContentDocPartObject1 = new SdtContentDocPartObject();
            DocPartGallery docPartGallery1 = new DocPartGallery() { Val = "Table of Contents" };
            DocPartUnique docPartUnique1 = new DocPartUnique();

            sdtContentDocPartObject1.Append(docPartGallery1);
            sdtContentDocPartObject1.Append(docPartUnique1);

            sdtProperties1.Append(sdtId1);
            sdtProperties1.Append(sdtContentDocPartObject1);

            SdtEndCharProperties sdtEndCharProperties1 = new SdtEndCharProperties();

            RunProperties runProperties1 = new RunProperties();
            RunFonts runFonts1 = new RunFonts() { Ascii = "Calibri", HighAnsi = "Calibri", EastAsia = "SimSun", ComplexScript = "Times New Roman" };
            SmallCaps smallCaps1 = new SmallCaps() { Val = false };
            NoProof noProof1 = new NoProof();
            Color color1 = new Color() { Val = "auto" };
            FontSize fontSize1 = new FontSize() { Val = "22" };
            FontSizeComplexScript fontSizeComplexScript1 = new FontSizeComplexScript() { Val = "22" };
            Languages languages1 = new Languages() { Val = "en-US", EastAsia = "en-US" };

            runProperties1.Append(runFonts1);
            runProperties1.Append(smallCaps1);
            runProperties1.Append(noProof1);
            runProperties1.Append(color1);
            runProperties1.Append(fontSize1);
            runProperties1.Append(fontSizeComplexScript1);
            runProperties1.Append(languages1);

            sdtEndCharProperties1.Append(runProperties1);

            SdtContentBlock sdtContentBlock1 = new SdtContentBlock();

            Paragraph paragraph1 = new Paragraph() { RsidParagraphAddition = "007843E7", RsidRunAdditionDefault = "007843E7" };

            ParagraphProperties paragraphProperties1 = new ParagraphProperties();
            ParagraphStyleId paragraphStyleId1 = new ParagraphStyleId() { Val = "TOCHeading" };

            paragraphProperties1.Append(paragraphStyleId1);

            Run run1 = new Run();
            Text text1 = new Text();
            text1.Text = "Contents";

            run1.Append(text1);
            BookmarkEnd bookmarkEnd1 = new BookmarkEnd() { Id = "0" };

            paragraph1.Append(paragraphProperties1);
            paragraph1.Append(run1);
            paragraph1.Append(bookmarkEnd1);

            Paragraph paragraph2 = new Paragraph() { RsidParagraphAddition = "007843E7", RsidRunAdditionDefault = "007843E7" };

            ParagraphProperties paragraphProperties2 = new ParagraphProperties();
            ParagraphStyleId paragraphStyleId2 = new ParagraphStyleId() { Val = "TOC1" };

            ParagraphMarkRunProperties paragraphMarkRunProperties1 = new ParagraphMarkRunProperties();
            RunFonts runFonts2 = new RunFonts() { AsciiTheme = ThemeFontValues.MinorHighAnsi, HighAnsiTheme = ThemeFontValues.MinorHighAnsi, EastAsiaTheme = ThemeFontValues.MinorEastAsia, ComplexScriptTheme = ThemeFontValues.MinorBidi };
            Color color2 = new Color() { Val = "auto" };
            Kern kern1 = new Kern() { Val = (UInt32Value)0U };
            FontSize fontSize2 = new FontSize() { Val = "22" };
            FontSizeComplexScript fontSizeComplexScript2 = new FontSizeComplexScript() { Val = "22" };

            paragraphMarkRunProperties1.Append(runFonts2);
            paragraphMarkRunProperties1.Append(color2);
            paragraphMarkRunProperties1.Append(kern1);
            paragraphMarkRunProperties1.Append(fontSize2);
            paragraphMarkRunProperties1.Append(fontSizeComplexScript2);

            paragraphProperties2.Append(paragraphStyleId2);
            paragraphProperties2.Append(paragraphMarkRunProperties1);

            Run run2 = new Run();
            FieldChar fieldChar1 = new FieldChar() { FieldCharType = FieldCharValues.Begin };
            fieldChar1.Dirty = true;

            run2.Append(fieldChar1);

            Run run3 = new Run();
            FieldCode fieldCode1 = new FieldCode() { Space = SpaceProcessingModeValues.Preserve };
            fieldCode1.Text = " TOC \\o \"1-5\" \\h \\z \\u ";

            run3.Append(fieldCode1);

            Run run4 = new Run();
            FieldChar fieldChar2 = new FieldChar() { FieldCharType = FieldCharValues.Separate };

            run4.Append(fieldChar2);

            Hyperlink hyperlink1 = new Hyperlink() { History = true, Anchor = "_Toc368323595" };

            Run run5 = new Run() { RsidRunProperties = "0097188B" };

            RunProperties runProperties2 = new RunProperties();
            RunStyle runStyle1 = new RunStyle() { Val = "Hyperlink" };

            runProperties2.Append(runStyle1);
            Text text2 = new Text();
            text2.Text = "Contents";

            run5.Append(runProperties2);
            run5.Append(text2);

            Run run6 = new Run();

            RunProperties runProperties3 = new RunProperties();
            WebHidden webHidden1 = new WebHidden();

            runProperties3.Append(webHidden1);
            TabChar tabChar1 = new TabChar();

            run6.Append(runProperties3);
            run6.Append(tabChar1);

            Run run7 = new Run();

            RunProperties runProperties4 = new RunProperties();
            WebHidden webHidden2 = new WebHidden();

            runProperties4.Append(webHidden2);
            FieldChar fieldChar3 = new FieldChar() { FieldCharType = FieldCharValues.Begin };

            run7.Append(runProperties4);
            run7.Append(fieldChar3);

            Run run8 = new Run();

            RunProperties runProperties5 = new RunProperties();
            WebHidden webHidden3 = new WebHidden();

            runProperties5.Append(webHidden3);
            FieldCode fieldCode2 = new FieldCode() { Space = SpaceProcessingModeValues.Preserve };
            fieldCode2.Text = " PAGEREF _Toc368323595 \\h ";

            run8.Append(runProperties5);
            run8.Append(fieldCode2);

            Run run9 = new Run();

            RunProperties runProperties6 = new RunProperties();
            WebHidden webHidden4 = new WebHidden();

            runProperties6.Append(webHidden4);

            run9.Append(runProperties6);

            Run run10 = new Run();

            RunProperties runProperties7 = new RunProperties();
            WebHidden webHidden5 = new WebHidden();

            runProperties7.Append(webHidden5);
            FieldChar fieldChar4 = new FieldChar() { FieldCharType = FieldCharValues.Separate };

            run10.Append(runProperties7);
            run10.Append(fieldChar4);

            Run run11 = new Run();

            RunProperties runProperties8 = new RunProperties();
            WebHidden webHidden6 = new WebHidden();

            runProperties8.Append(webHidden6);
            Text text3 = new Text();
            text3.Text = "1";

            run11.Append(runProperties8);
            run11.Append(text3);

            Run run12 = new Run();

            RunProperties runProperties9 = new RunProperties();
            WebHidden webHidden7 = new WebHidden();

            runProperties9.Append(webHidden7);
            FieldChar fieldChar5 = new FieldChar() { FieldCharType = FieldCharValues.End };

            run12.Append(runProperties9);
            run12.Append(fieldChar5);

            hyperlink1.Append(run5);
            hyperlink1.Append(run6);
            hyperlink1.Append(run7);
            hyperlink1.Append(run8);
            hyperlink1.Append(run9);
            hyperlink1.Append(run10);
            hyperlink1.Append(run11);
            hyperlink1.Append(run12);

            paragraph2.Append(paragraphProperties2);
            paragraph2.Append(run2);
            paragraph2.Append(run3);
            paragraph2.Append(run4);
            paragraph2.Append(hyperlink1);

            Paragraph paragraph3 = new Paragraph() { RsidParagraphAddition = "007843E7", RsidRunAdditionDefault = "007843E7" };

            Run run13 = new Run();

            RunProperties runProperties10 = new RunProperties();
            Bold bold1 = new Bold();
            BoldComplexScript boldComplexScript1 = new BoldComplexScript();
            NoProof noProof2 = new NoProof();

            runProperties10.Append(bold1);
            runProperties10.Append(boldComplexScript1);
            runProperties10.Append(noProof2);
            FieldChar fieldChar6 = new FieldChar() { FieldCharType = FieldCharValues.End };

            run13.Append(runProperties10);
            run13.Append(fieldChar6);

            paragraph3.Append(run13);

            sdtContentBlock1.Append(paragraph1);
            sdtContentBlock1.Append(paragraph2);
            sdtContentBlock1.Append(paragraph3);

            sdtBlock1.Append(sdtProperties1);
            sdtBlock1.Append(sdtEndCharProperties1);
            sdtBlock1.Append(sdtContentBlock1);
            return sdtBlock1;
        }

        private void SetDirty(MainDocumentPart mainPart)
        {
            DocumentSettingsPart documentSettingsPart = mainPart.GetPartsOfType<DocumentSettingsPart>().FirstOrDefault();
            if (documentSettingsPart != null)
            {
                documentSettingsPart.Settings.AppendChild(new UpdateFieldsOnOpen() { Val = true });
            }
        }

        private void InsertPictures()
        {
            if (MainDataSet.Tables["Plot"] == null)
            {
                return;
            }

            List<Run> tagRuns = _doc.MainDocumentPart.Document.Body.Descendants<Run>().Where(x => x.InnerText != null && x.InnerText.Contains("«")).ToList();

            //Dictionary<string, ImagePart> imageDictionary = new Dictionary<string, ImagePart>(); 
            List<Tuple<string, string, ImagePart>> imageSpecs = new List<Tuple<string, string, ImagePart>>();

            MainDocumentPart mainPart = _doc.MainDocumentPart;

            foreach (DataRow row in MainDataSet.Tables["Plot"].Rows)
            {
                string imageName = row["Name"].ToString();
                string imagePath = row["Path"].ToString();

                // Only create an image part when the source file exists; otherwise an empty 0-byte
                // part is left behind with an orphaned relationship, which Word rejects as unreadable
                // content ("Document1" recovery).
                if (!File.Exists(imagePath))
                {
                    continue;
                }

                ImagePart imagePart = mainPart.AddImagePart(ImagePartType.Jpeg);

                try
                {
                    using (FileStream stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    {
                        imagePart.FeedData(stream);
                    }

                    imageSpecs.Add(new Tuple<string, string, ImagePart>(imageName, imagePath, imagePart));
                }
                catch (Exception ex)
                {
                    // Feeding failed - remove the empty part so it does not corrupt the document.
                    mainPart.DeletePart(imagePart);
                }
            }

            foreach (Run tagRun in tagRuns)
            {
                if (tagRun.InnerText.Contains("IMAGE-"))
                {
                    //string innerText = tagRun.InnerText;
                    //SearchAndReplace(@"\<(.*?)\>", innerText);

                    string fieldText = tagRun.InnerText.Replace("IMAGE-", "").Replace("«", "").Replace("»", "");

                    if (imageSpecs.Any(x => x.Item1 == fieldText))
                    // if (imageDictionary.ContainsKey(fieldText))
                    {
                        long widthEMU;
                        long heightEMU;
                        GetImageEMU(imageSpecs.First(x => x.Item1 == fieldText).Item2, out widthEMU, out heightEMU);

                        string rela = mainPart.GetIdOfPart(imageSpecs.First(x => x.Item1 == fieldText).Item3);
                        Drawing pic = GetDrawing(_doc, rela, widthEMU, heightEMU);
                        //Drawing pic = GetDrawing(wordprocessingDocument, mainPart.GetIdOfPart(imageDictionary[fieldText]), null, null);// widthEMU, heightEMU);
                        tagRun.Parent.ReplaceChild(new Run(pic), tagRun);
                    }
                    else
                    {
                        tagRun.Parent.ReplaceChild(new Run(new Text("")), tagRun);
                    }
                }
                //Drawing pic = GetDrawing(wordprocessingDocument, mainPart.GetIdOfPart(imagePart));
                //tagRun.Parent.ReplaceChild(new Run(pic), tagRun);
            }
        }

        private void GetImageEMU(string imagePath, out long widthEMU, out long heightEMU)
        {
            var img = new Bitmap(imagePath);

            var widthPx = img.Width;
            var heightPx = img.Height;
            var horzRezDpi = img.HorizontalResolution;
            var vertRezDpi = img.VerticalResolution;
            const int emusPerInch = 914400;
            var widthEmus = (long)(widthPx / horzRezDpi * emusPerInch);
            var heightEmus = (long)(heightPx / vertRezDpi * emusPerInch);
            var maxWidthEmus = (long)(emusPerInch * 7);
            if (widthEmus > maxWidthEmus)
            {
                var ratio = (heightEmus * 1.0m) / widthEmus;
                widthEmus = maxWidthEmus;
                heightEmus = (long)(widthEmus * ratio);
            }

            widthEMU = widthEmus;
            heightEMU = heightEmus;
        }

        private Drawing GetDrawing(WordprocessingDocument wordDoc, string relationshipId, Int64Value imgWidthEMU = null, Int64Value imgHeightEMU = null)
        {
            imgWidthEMU = imgWidthEMU ?? 990000L;
            imgHeightEMU = imgHeightEMU ?? 792000L;
            // Define the reference of the image.
            var element =
                new Drawing(
                    new OXmlWordProc.Inline(
                        //new DW.Extent() { Cx = 990000L, Cy = 792000L },
                        new OXmlWordProc.Extent() { Cx = imgWidthEMU, Cy = imgHeightEMU },
                        new OXmlWordProc.EffectExtent()
                        {
                            LeftEdge = 0L,
                            TopEdge = 0L,
                            RightEdge = 0L,
                            BottomEdge = 0L
                        },
                        new OXmlWordProc.DocProperties()
                        {
                            Id = (UInt32Value)1U,
                            Name = "Picture 1"
                        },
                        new OXmlWordProc.NonVisualGraphicFrameDrawingProperties(
                            new OXmlDrawing.GraphicFrameLocks() { NoChangeAspect = true }),
                        new OXmlDrawing.Graphic(
                            new OXmlDrawing.GraphicData(
                                new OXmlPIC.Picture(
                                    new OXmlPIC.NonVisualPictureProperties(
                                        new OXmlPIC.NonVisualDrawingProperties()
                                        {
                                            Id = (UInt32Value)0U,
                                            Name = "Something.jpg"
                                        },
                                        new OXmlPIC.NonVisualPictureDrawingProperties()),
                                    new OXmlPIC.BlipFill(
                                        new OXmlDrawing.Blip(
                                            new OXmlDrawing.BlipExtensionList(
                                                new OXmlDrawing.BlipExtension()
                                                {
                                                    Uri =
                                                        "{28A0092B-C50C-407E-A947-70E740481C1C}"
                                                })
                                            )
                                        {
                                            Embed = relationshipId,
                                            CompressionState =
                                                OXmlDrawing.BlipCompressionValues.Print
                                        },
                                        new OXmlDrawing.Stretch(
                                            new OXmlDrawing.FillRectangle())),
                                    new OXmlPIC.ShapeProperties(
                                        new OXmlDrawing.Transform2D(
                                            new OXmlDrawing.Offset() { X = 0L, Y = 0L },
                                            //new A.Extents() { Cx = 990000L, Cy = 792000L }),
                                            new OXmlDrawing.Extents() { Cx = imgWidthEMU, Cy = imgHeightEMU }),
                                        new OXmlDrawing.PresetGeometry(
                                            new OXmlDrawing.AdjustValueList()
                                            )
                                        { Preset = OXmlDrawing.ShapeTypeValues.Rectangle }))
                                )
                            { Uri = "http://schemas.openxmlformats.org/drawingml/2006/picture" })
                        )
                    {
                        DistanceFromTop = (UInt32Value)0U,
                        DistanceFromBottom = (UInt32Value)0U,
                        DistanceFromLeft = (UInt32Value)0U,
                        DistanceFromRight = (UInt32Value)0U,
                        EditId = "50D07946"
                    });

            // Append the reference to body, the element should be in a Run.
            //wordDoc.MainDocumentPart.Document.Body.AppendChild(new Paragraph(new Run(element)));
            return element;
        }

        public System.Windows.Window Owner { get; set; }

        private void ShowChartConfig(string xmlDefinition, string chartFileName)
        {
            AddInUtilChartConfig form = new AddInUtilChartConfig(MainDataSet, xmlDefinition);

            Sperry.MxS.Reporting.Common.Models.Chart.DTO.ChartProperties chartProperties;
            using (StringReader stringReader = new StringReader(xmlDefinition))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(Sperry.MxS.Reporting.Common.Models.Chart.DTO.ChartProperties));
                chartProperties = (Sperry.MxS.Reporting.Common.Models.Chart.DTO.ChartProperties)serializer.Deserialize(stringReader);
            }
            ScottPlot.Plot myPlot = new Plot();
            string tableName = chartProperties.GridDataName;
            Sperry.MxS.Reporting.Common.Models.Chart.DTO.SeriesPropertiesList seriesPropertiesList = chartProperties.SeriesList;
            double xMin = double.MaxValue;
            double xMax = double.MinValue;
            double yMin = double.MaxValue;
            double yMax = double.MinValue;
            foreach (var seriesNode in seriesPropertiesList.Series)
            {
                double[] xAxis = { };
                double[] yAxis = { };
                string yAxisTitle = seriesNode.Title;
                string valueMemberPath = seriesNode.ValueMemberPath;
                string labelMemberPath = seriesNode.LabelMemberPath;
                MxSSeriesType selectedSeriesType = seriesNode.SelectedSeriesType;
                if (labelMemberPath != null && valueMemberPath != null)
                {
                    try
                    {
                        xAxis = MainDataSet.GetDataTable(tableName)
                            .AsEnumerable()
                            .Where(row => row[labelMemberPath] != DBNull.Value)
                            .Select(row => Convert.ToDouble(row[labelMemberPath]))
                            .ToArray();

                        yAxis = MainDataSet.GetDataTable(tableName)
                            .AsEnumerable()
                            .Where(row => row[valueMemberPath] != DBNull.Value)
                            .Select(row => Convert.ToDouble(row[valueMemberPath]))
                            .ToArray();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogCritical(ex.Message);
                    }

                    ScottPlot.Color color = GetColor(seriesNode);
                    Scatter scatter = myPlot.Add.Scatter(xAxis, yAxis, color);
                    scatter.LineWidth = seriesNode.SelectedLineWeight;
                    scatter.Label = yAxisTitle;
                    scatter.MarkerStyle.Size = chartProperties.PieLabelSize;
                    if (xAxis != null && xAxis.Any() && yAxis != null && yAxis.Any())
                    {
                        List<double> xAxisList = xAxis.ToList();
                        List<double> yAxisList = yAxis.ToList();
                        double currentXmin = xAxisList.Min();
                        double currentXmax = xAxisList.Max();
                        double currentYmin = yAxisList.Min();
                        double currentYmax = yAxisList.Max();
                        if (xMin > currentXmin)
                        {
                            xMin = currentXmin;
                        }
                        if (xMax < currentXmax)
                        {
                            xMax = currentXmax;
                        }
                        if (yMin > currentYmin)
                        {
                            yMin = currentYmin;
                        }
                        if (yMax < currentYmax)
                        {
                            yMax = currentYmax;
                        }
                    }

                    if (seriesNode.IsDash)
                    {
                        SetDashLine(scatter, seriesNode.DashType);
                    }
                    string legendName = yAxisTitle.ToLower();
                    if (seriesNode.SelectedColor.R == 255 && seriesNode.SelectedColor.G == 255 && seriesNode.SelectedColor.B == 255)
                    {
                        MarkerTypeOpen(selectedSeriesType, scatter);
                        scatter.MarkerStyle.Size = 8;
                        if (scatter.MarkerStyle.Shape == MarkerShape.OpenDiamond)
                        {
                            scatter.MarkerStyle.Size = 10;
                        }
                        if (legendName.Contains("solution"))
                        {
                            scatter.MarkerStyle.Size = 12;
                        }
                    }
                    else
                    {
                        MarkerTypeFilled(selectedSeriesType, scatter);
                        scatter.MarkerStyle.Size = 8;
                        if (scatter.MarkerStyle.Shape == MarkerShape.FilledDiamond)
                        {
                            scatter.MarkerStyle.Size = 10;
                        }
                        if (legendName.Contains("solution"))
                        {
                            scatter.MarkerStyle.Size = 12;
                        }
                    }
                }
                else
                {
                    double defaultXaxis = double.NaN;
                    double defaultYaxis = double.NaN;
                    ScottPlot.Color color = GetColor(seriesNode);
                    Scatter scatter = myPlot.Add.Scatter(defaultXaxis, defaultYaxis, color);
                    scatter.LineWidth = seriesNode.SelectedLineWeight;
                    scatter.Label = yAxisTitle;
                    scatter.MarkerStyle.Size = chartProperties.PieLabelSize;
                    if (seriesNode.IsDash)
                    {
                        SetDashLine(scatter, seriesNode.DashType);
                    }

                    if (seriesNode.SelectedColor.R == 255 && seriesNode.SelectedColor.G == 255 && seriesNode.SelectedColor.B == 255)
                    {
                        MarkerTypeOpen(selectedSeriesType, scatter);
                        scatter.MarkerStyle.Size = 8;
                    }
                    else
                    {
                        MarkerTypeFilled(selectedSeriesType, scatter);
                        scatter.MarkerStyle.Size = 8;
                    }
                }
            }
            ScottPlot.TickGenerators.NumericAutomatic tickGenX = new ScottPlot.TickGenerators.NumericAutomatic();
            tickGenX.TargetTickCount = 10;
            myPlot.Axes.Bottom.TickGenerator = tickGenX;
            ScottPlot.TickGenerators.NumericAutomatic tickGenY = new ScottPlot.TickGenerators.NumericAutomatic();
            tickGenY.TargetTickCount = 12;
            myPlot.Axes.Left.TickGenerator = tickGenY;
            bool isIfsChart = chartProperties.GridDataName != null && chartProperties.GridDataName.StartsWith("IFSChart", StringComparison.OrdinalIgnoreCase);
            // For IFS charts we match the UI: tight X-axis fit, but wider Y-axis (Inc uses 0-100, Azi uses 0-360) so subtle inclination changes look flat like the UI.
            string ifsGrid = (chartProperties.GridDataName ?? string.Empty).ToLowerInvariant();
            bool isIfsInc = isIfsChart && ifsGrid.Contains("inc") && !ifsGrid.Contains("dposition");
            bool isIfsAzi = isIfsChart && ifsGrid.Contains("azi");
            double xMinValue = isIfsChart ? RoundDownToNiceStep(xMin, xMax - xMin) : RoundDownToNearestPowerOf10(xMin);
            double xMaxValue = isIfsChart ? RoundUpToNiceStep(xMax, xMax - xMin) : RoundUpToNearestPowerOf10(xMax);
            double difference = yMax - yMin;
            if (difference != double.NegativeInfinity && difference != double.PositiveInfinity)
            {
                double yMinValue;
                double yMaxValue;
                if (isIfsInc)
                {
                    yMinValue = 0;
                    yMaxValue = 100;
                }
                else if (isIfsAzi)
                {
                    yMinValue = 0;
                    yMaxValue = 360;
                }
                else if (isIfsChart)
                {
                    yMinValue = RoundDownToNiceStep(yMin, difference);
                    yMaxValue = RoundUpToNiceStep(yMax, difference);
                }
                else
                {
                    yMinValue = Math.Floor(yMin / CalculateYMultiple(difference)) * CalculateYMultiple(difference);
                    yMaxValue = Math.Ceiling(yMax / CalculateYMultiple(difference)) * CalculateYMultiple(difference);
                }
                if (yMinValue == 0.997)
                {
                    yMinValue = yMinValue - 0.001;
                    yMaxValue += 0.001;
                }
                myPlot.Axes.SetLimits(xMinValue, xMaxValue, yMinValue, yMaxValue);
            }
            myPlot.Axes.Bottom.TickLabelStyle.Rotation = chartProperties.XAxisAngle;
            int actulInterval = chartProperties.XAxisIntervalNumber;
            double? minInterval = chartProperties.XAxisMax - chartProperties.XAxisMin > 1000 ? (chartProperties.XAxisMax - chartProperties.XAxisMin) / 1000 : 1;
            if (actulInterval > minInterval && actulInterval > 5)
            {
                myPlot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericFixedInterval(actulInterval);
                if (chartProperties.XAxisAngle == 0)
                {
                    myPlot.Axes.Bottom.TickLabelStyle.Rotation = 90;
                }
            }
            if (chartProperties.XAxisMin != null && chartProperties.XAxisMax != null)
            {
                myPlot.Axes.SetLimitsX((double)chartProperties.XAxisMin, (double)chartProperties.XAxisMax);
            }
            myPlot.Axes.Bottom.TickLabelStyle.OffsetX = 5f;
            if (chartProperties.XAxisText != null)
            {
                myPlot.XLabel($"{form.ViewModel.XAxisLabelWithUnit} {Environment.NewLine}", 10);
            }
            if (chartProperties.YAxisMin != null && chartProperties.YAxisMax != null)
            {
                myPlot.Axes.SetLimitsY((double)chartProperties.YAxisMin, (double)chartProperties.YAxisMax);
            }
            if (chartProperties.YAxisTitle != null)
            {
                myPlot.YLabel(chartProperties.YAxisTitle, 12);
            }
            myPlot.Axes.Left.MajorTickStyle.Width = 0.0f;
            myPlot.Axes.Left.MinorTickStyle.Width = 0.0f;
            myPlot.Axes.Bottom.MajorTickStyle.Width = 0.0f;
            myPlot.Axes.Bottom.MinorTickStyle.Width = 0.0f;
            myPlot.Grid.MajorLineColor = Colors.Grey;
            myPlot.Axes.FrameColor(Colors.Grey);
            myPlot.Axes.FrameWidth(1.0f);
            myPlot.Axes.Left.Label.FontName = ScottPlot.Fonts.Default;
            myPlot.Axes.Bottom.Label.FontName = ScottPlot.Fonts.Default;
            myPlot.Legend.BackgroundFill.Color = Colors.WhiteSmoke;
            myPlot.Legend.ShadowFill.Color = Colors.WhiteSmoke.WithOpacity(.5);
            myPlot.Legend.IsVisible = false;
            myPlot.Legend.Font.Size = 12f;
            myPlot.Legend.Location = ScottPlot.Alignment.UpperRight;
            if (chartProperties.ShowLegendOption)
            {
                var legimg = myPlot.GetLegendImage();
                var legimgbyte = byteArrayToImage(legimg.GetImageBytes());
                Bitmap bmp = new Bitmap(1100 + (int)legimg.Size.Width, 450);
                Graphics gfx = Graphics.FromImage(bmp);
                gfx.Clear(System.Drawing.Color.White);
                var barr = myPlot.GetImageBytes(1100, 450, ImageFormat.Jpeg);
                System.Drawing.Image scimg = byteArrayToImage(barr);
                gfx.DrawImage(scimg, 0, 0);
                gfx.DrawImage(legimgbyte, 1100 - 20, 30);
                bmp.Save(chartFileName);
            }
            else
            {
                myPlot.SavePng(chartFileName, 1100, 450);
            }
        }

        private ScottPlot.Color GetColor(Sperry.MxS.Reporting.Common.Models.Chart.DTO.SeriesProperties seriesNode)
        {
            ScottPlot.Color color = new ScottPlot.Color();
            if ((seriesNode.SelectedColor.R > 0 || seriesNode.SelectedColor.G > 0 || seriesNode.SelectedColor.B > 0) && seriesNode.SelectedColor.A > 0)
            {
                color = new ScottPlot.Color(seriesNode.SelectedColor.R / 255, seriesNode.SelectedColor.G / 255, seriesNode.SelectedColor.B / 255, seriesNode.SelectedColor.A / 255);
            }
            else
            {
                List<Sperry.MxS.Reporting.Common.Models.Chart.DTO.SeriesProperties> seriesProperties = EmbeddedResourceHelper.ReadResource<List<Sperry.MxS.Reporting.Common.Models.Chart.DTO.SeriesProperties>>("DefualtColor.json");
                foreach (Sperry.MxS.Reporting.Common.Models.Chart.DTO.SeriesProperties seriesProperty in seriesProperties)
                {
                    if (seriesNode.Title == seriesProperty.Title)
                    {
                        seriesNode.SelectedColor.R = seriesProperty.SelectedColor.R;
                        seriesNode.SelectedColor.G = seriesProperty.SelectedColor.G;
                        seriesNode.SelectedColor.B = seriesProperty.SelectedColor.B;
                        seriesNode.SelectedColor.A = seriesProperty.SelectedColor.A;
                        color = new ScottPlot.Color(seriesNode.SelectedColor.R / 255, seriesNode.SelectedColor.G / 255, seriesNode.SelectedColor.B / 255, seriesNode.SelectedColor.A / 255);
                        break;
                    }
                }
                if ((seriesNode.SelectedColor.R == 0 && seriesNode.SelectedColor.G == 0 && seriesNode.SelectedColor.B == 0) && seriesNode.SelectedColor.A == 0)
                {
                    seriesNode.SelectedColor.R = 255;
                    seriesNode.SelectedColor.G = 5;
                    seriesNode.SelectedColor.B = 26;
                    seriesNode.SelectedColor.A = 255;
                    color = new ScottPlot.Color(seriesNode.SelectedColor.R / 255, seriesNode.SelectedColor.G / 255, seriesNode.SelectedColor.B / 255, seriesNode.SelectedColor.A / 255);
                }
            }
            return color;
        }

        static double CalculateYMultiple(double difference)
        {
            try
            {
                if (difference >= 0.0000 && difference < 0.0050)
                {
                    return 0.0005;
                }
                else if (difference >= 0.0050 && difference < 0.0100)
                {
                    return 0.001;
                }
                else if (difference >= 0.010 && difference < 0.050)
                {
                    return 0.005;
                }
                else if (difference >= 0.050 && difference < 0.1)
                {
                    return 0.01;
                }
                else if (difference >= 0.10 && difference < 0.50)
                {
                    return 0.05;
                }
                else if (difference >= 0.50 && difference < 0)
                {
                    return 0.1;
                }
                else if (difference >= 0 && difference < 5)
                {
                    return 0.5;
                }
                else if (difference >= 5 && difference < 10)
                {
                    return 1;
                }
                else if (difference >= 10 && difference < 50)
                {
                    return 5;
                }
                else if (difference >= 50 && difference < 100)
                {
                    return 10;
                }
                else if (difference >= 100 && difference < 500)
                {
                    return 50;
                }
                else if (difference >= 500 && difference < 1000)
                {
                    return 100;
                }
                else if (difference >= 1000 && difference < 5000)
                {
                    return 500;
                }
                else if (difference >= 5000 && difference < 10000)
                {
                    return 1000;
                }
                else if (difference >= 10000 && difference < 50000)
                {
                    return 5000;
                }
                else if (difference >= 50000 && difference < 100000)
                {
                    return 10000;
                }
                else if (difference >= 100000 && difference < 500000)
                {
                    return 50000;
                }
                else if (difference >= 500000 && difference < 1000000)
                {
                    return 100000;
                }
                else if (difference >= 1000000 && difference < 5000000)
                {
                    return 500000;
                }
                else if (difference >= 5000000 && difference < 10000000)
                {
                    return 1000000;
                }
                else
                {
                    throw new Exception($"y range is very high. value : {difference}");
                }
            }
            catch (Exception e) 
            {
                return 0.0;
            }
        }

        private void SetDashLine(Scatter scatter, int? dashType)
        {
            switch (dashType)
            {
                case 2:
                    LinePattern denselyDashedPattern = LinePattern.DenselyDashed;
                    scatter.LinePattern = denselyDashedPattern;
                    break;
                case 3:
                    LinePattern dashedPattern = LinePattern.Dashed;
                    scatter.LinePattern = dashedPattern;
                    break;
                case 4:
                    LinePattern dottePpattern = LinePattern.Dotted;
                    scatter.LinePattern = dottePpattern;
                    break;
                default:
                    LinePattern defaaultDashedPattern = LinePattern.DenselyDashed;
                    scatter.LinePattern = defaaultDashedPattern;
                    break;
            }

        }

        private void MarkerTypeFilled(MxSSeriesType selectedSeriesType, Scatter scatter)
        {
            switch (selectedSeriesType)
            {
                case MxSSeriesType.LineCircle:
                    scatter.MarkerStyle.Shape = MarkerShape.FilledCircle;
                    break;
                case MxSSeriesType.LineDiamond:
                    scatter.MarkerStyle.Shape = MarkerShape.FilledDiamond;
                    scatter.MarkerStyle.Size = 15;
                    break;
                case MxSSeriesType.LineTriangle:
                    scatter.MarkerStyle.Shape = MarkerShape.FilledTriangleDown;
                    break;
                case MxSSeriesType.LineHexagram:
                    break;
                case MxSSeriesType.LineSquare:
                    scatter.MarkerStyle.Shape = MarkerShape.FilledSquare;
                    break;
                case MxSSeriesType.LinePyramid:
                    scatter.MarkerStyle.Shape = MarkerShape.FilledTriangleUp;
                    break;
                case MxSSeriesType.LinePentagon:
                    break;
                case MxSSeriesType.LineTetragon:
                    scatter.MarkerStyle.Shape = MarkerShape.FilledSquare;
                    break;
                default:
                    scatter.MarkerStyle.Shape = MarkerShape.None;
                    break;
            }
        }

        private void MarkerTypeOpen(MxSSeriesType selectedSeriesType, Scatter scatter)
        {
            switch (selectedSeriesType)
            {
                case MxSSeriesType.LineCircle:
                    scatter.MarkerStyle.Shape = MarkerShape.OpenCircle;
                    break;
                case MxSSeriesType.LineDiamond:
                    scatter.MarkerStyle.Shape = MarkerShape.OpenDiamond;
                    scatter.MarkerStyle.Size = 15;
                    break;
                case MxSSeriesType.LineTriangle:
                    scatter.MarkerStyle.Shape = MarkerShape.OpenTriangleDown;
                    break;
                case MxSSeriesType.LineHexagram:
                    break;
                case MxSSeriesType.LineSquare:
                    scatter.MarkerStyle.Shape = MarkerShape.OpenSquare;
                    break;
                case MxSSeriesType.LinePyramid:
                    scatter.MarkerStyle.Shape = MarkerShape.OpenTriangleUp;
                    break;
                case MxSSeriesType.LinePentagon:
                    break;
                case MxSSeriesType.LineTetragon:
                    scatter.MarkerStyle.Shape = MarkerShape.OpenDiamond;
                    break;
                default:
                    scatter.MarkerStyle.Shape = MarkerShape.None;
                    break;
            }
        }

        public double RoundDownToNearestPowerOf10(double number)
        {
            if (number == 0)
                return 0;
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(Math.Abs(number))));
            if (magnitude == 0)
                return 0;
            double roundedNumber = Math.Floor(number / magnitude) * magnitude;
            if (roundedNumber > 0.0 && roundedNumber < 500.0)
            {
                roundedNumber = 0.0;
            }
            return roundedNumber;
        }


        public double RoundUpToNearestPowerOf10(double number)
        {
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(Math.Abs(number))));
            if (magnitude == 0)
                return 0;
            double roundedNumber = Math.Ceiling(number / magnitude) * magnitude;
            return roundedNumber;
        }

        // Nice-step rounding used for IFS charts so axes tightly fit the data (matches web UI ECharts behavior).
        // For data range 17000-22000, returns 17000 and 22000 instead of 10000 and 30000.
        private static double CalculateNiceStep(double range)
        {
            if (range <= 0 || double.IsNaN(range) || double.IsInfinity(range)) return 1;
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(range)));
            double normalized = range / magnitude;
            double step = normalized < 2 ? magnitude / 10 : normalized < 5 ? magnitude / 5 : magnitude / 2;
            return step > 0 ? step : 1;
        }

        public double RoundDownToNiceStep(double number, double range)
        {
            double step = CalculateNiceStep(range);
            return Math.Floor(number / step) * step;
        }

        public double RoundUpToNiceStep(double number, double range)
        {
            double step = CalculateNiceStep(range);
            return Math.Ceiling(number / step) * step;
        }

        private static System.Drawing.Image byteArrayToImage(byte[] byteArrayIn)
        {
            try
            {
                MemoryStream ms = new MemoryStream(byteArrayIn, 0, byteArrayIn.Length);
                ms.Write(byteArrayIn, 0, byteArrayIn.Length);
                return System.Drawing.Image.FromStream(ms, true);//Exception occurs here
            }
            catch { }
            return null;
        }

        private void ReplaceImageObjects(bool enableLog, IEnumerable<ChartInfo> chartInfo)
        {
            List<OXmlWordProc.Inline> tagShapes = _doc.MainDocumentPart.Document.Body.Descendants<OXmlWordProc.Inline>().ToList();

            foreach (var header in _doc.MainDocumentPart.HeaderParts)
            {
                tagShapes.AddRange(header.Header.Descendants<OXmlWordProc.Inline>());
            }

            foreach (var footer in _doc.MainDocumentPart.FooterParts)
            {
                tagShapes.AddRange(footer.Footer.Descendants<OXmlWordProc.Inline>());
            }

            bool deleteImageObject = true;

            foreach (OXmlWordProc.Inline tagShape in tagShapes)
            {
                deleteImageObject = true;

                string title = tagShape.DocProperties.Title;
                if (!string.IsNullOrEmpty(title))
                {
                    if (title.StartsWith("SA:"))
                    {
                        string field = title.Right("-").Right(":");
                        string tableName = field.Left("~");
                        string labelName = field.Right("~");
                        DataTable tbl = MainDataSet.GetDataTable(tableName);
                        if (tbl != null)
                        {
                            if (tbl.Columns.Contains(labelName) && !string.IsNullOrEmpty(tbl.Columns[labelName].Namespace)
                                && string.IsNullOrEmpty(tbl.Columns[labelName].Expression))
                            {
                                tableName = tbl.Columns[labelName].Namespace;
                            }

                            if (field.IndexOf('.') > 0)
                            {
                                labelName = field.Substring(field.Length - field.Reverse().IndexOf('.'));
                            }
                        }

                        tbl = MainDataSet.GetDataTable(tableName);
                        if (tbl != null && (tbl.Rows.Count > 0) && tbl.Columns.Contains(labelName))
                        {
                            string standAlone = tbl.Rows[0].Get<string>(labelName, enableLog);
                            if (!string.IsNullOrEmpty(standAlone))
                            {
                                if (File.Exists(standAlone))
                                {
                                    OXmlDrawing.Blip blip = tagShape.Descendants<OXmlDrawing.Blip>().FirstOrDefault();
                                    ScaleImage(new FileInfo(standAlone), tagShape);
                                    ReplaceImage(blip, new FileInfo(standAlone), enableLog);
                                    deleteImageObject = false;

                                }
                            }
                        }
                    }
                    else
                    {
                        if (title.StartsWith("CHART:"))
                        {
                            bool isChartReplaced = false;

                            foreach (var reportDocProperty in _reportDocPropertyList)
                            {
                                foreach (XmlNode xNodeReportDoc in reportDocProperty)
                                {
                                    if (xNodeReportDoc.Name.ToUpper().Contains("CHARTS"))
                                    {
                                        ObservableCollection<MyKeyValuePair> charts = XMLHelper.DeserializeClass<ObservableCollection<MyKeyValuePair>>(xNodeReportDoc.InnerText);
                                        OverrideDefaultSettinga(charts, chartInfo);
                                        foreach (var chart in charts)
                                        {
                                            try
                                            {
                                                string chartName = title.Replace("CHART:", "");
                                                if (chart.Key == chartName)
                                                {
                                                    string chartFileName = string.Format("{0}{1}{2}.png", System.IO.Path.GetTempPath(), chartName, new Random().Next(0, 10000).ToString(CultureInfo.InvariantCulture));
                                                    File.Delete(chartFileName);

                                                    if (Application.Current != null)
                                                    {
                                                        Application.Current.Dispatcher.Invoke(() => ShowChartConfig(chart.Value, chartFileName));
                                                    }
                                                    else
                                                    {
                                                        ShowChartConfig(chart.Value, chartFileName);
                                                        //Thread newWindowThread = new Thread(() => ShowChartConfig(chart.Value, chartFileName));
                                                        //newWindowThread.SetApartmentState(ApartmentState.STA);
                                                        //newWindowThread.IsBackground = true;
                                                        //newWindowThread.Start();
                                                        //newWindowThread.Join();
                                                    }

                                                    //TODO: put some type of fail safe here!
                                                    while (!File.Exists(chartFileName))
                                                    {
                                                        Thread.Sleep(200);
                                                    }
                                                    if (File.Exists(chartFileName))
                                                    {
                                                        OXmlDrawing.Blip blip = tagShape.Descendants<OXmlDrawing.Blip>().FirstOrDefault();

                                                        FileInfo chartFileInfo = new FileInfo(chartFileName);
                                                        ScaleImage(chartFileInfo, tagShape);

                                                        ReplaceImage(blip, chartFileInfo, enableLog);
                                                        deleteImageObject = false;

                                                        File.Delete(chartFileName);
                                                    }

                                                    isChartReplaced = true;
                                                    break;
                                                }
                                            }
                                            catch (Exception exception)
                                            {
                                                _logger.LogCritical(exception, "Error on ReplaceImageObjects");
                                                //LoggingSingleton.Instance.LogMessage(exception, enableLog);
                                            }

                                        }
                                    }
                                }

                                if (isChartReplaced)
                                {
                                    break;
                                }
                            }

                        }
                        else
                        {
                            DataTable plots = MainDataSet.GetDataTable("Plot");

                            if (plots != null)
                            {
                                DataRow[] plotRow = plots.Select("Name = '" + title.Trim() + "'");

                                if ((plotRow.GetUpperBound(0) > -1))
                                {
                                    FileInfo fileInfo = new FileInfo(plotRow[0]["path"].ToString());

                                    if (fileInfo.Exists)
                                    {
                                        OXmlDrawing.Blip blip = tagShape.Descendants<OXmlDrawing.Blip>().FirstOrDefault();
                                        ScaleImage(fileInfo, tagShape);
                                        ReplaceImage(blip, fileInfo, enableLog);
                                        deleteImageObject = false;
                                    }
                                }
                            }
                        }
                    }

                }
                else
                {
                    deleteImageObject = false;
                }

                if (deleteImageObject)
                {
                    tagShape.Parent.Parent.Parent.RemoveChild(tagShape.Parent.Parent);
                }
            }
        }

        void OverrideDefaultSettinga(ObservableCollection<MyKeyValuePair> chartConfigSettings, IEnumerable<ChartInfo> chartInfo)
        {
            if (chartInfo != null && chartInfo.Any())
            {
                foreach (var chartConfig in chartConfigSettings)
                {
                    var chartValueToOverride = chartInfo.FirstOrDefault(i =>
                        i.ChartName.Equals(chartConfig.Key));
                    if (chartValueToOverride != null)
                    {
                        var configXml = chartConfig.Value;
                        var configDocument = XDocument.Parse(configXml);

                        UpdateNodeValue(configDocument, "YaxisMin", chartValueToOverride.YAxisMin);

                        UpdateNodeValue(configDocument, "YaxisMax", chartValueToOverride.YAxisMax);

                        UpdateNodeValue(configDocument, "MinimumValue", chartValueToOverride.XAxisMin);

                        UpdateNodeValue(configDocument, "MaximumValue", chartValueToOverride.XAxisMax);

                        UpdateNodeValue(configDocument, "XAxisIntervalNumber", chartValueToOverride.XAxisIntervalNumber);

                        chartConfig.Value = configDocument.ToString();
                    }
                }
            }
        }

        private static void UpdateNodeValue(XDocument configDocument, string name, double? value)
        {
            var root = configDocument.Root;
            if (root == null)
            {
                return;
            }

            var element = root.Descendants().FirstOrDefault(
                e => e.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (value.HasValue)
            {
                if (element == null)
                {
                    // IFS chart configs omit axis nodes; create the node so the override is applied.
                    element = new XElement(root.Name.Namespace + name);
                    root.Add(element);
                }
                else if (element.FirstAttribute != null && element.FirstAttribute.Name != null && element.FirstAttribute.Name.LocalName.Equals("nil"))
                {
                    element.FirstAttribute.Value = "false";
                }
                element.Value = Convert.ToString(value.Value, CultureInfo.InvariantCulture);
            }
            else
            {
                element?.Remove();
            }
        }

        private void ScaleImage(FileInfo fileInfo, OXmlWordProc.Inline tagShape)
        {
            System.Drawing.Size imageSize = GetImageSize(fileInfo);

            decimal lengthRatio = (tagShape.Extent.Cx / PIXEL_TO_EMU) / imageSize.Width;

            tagShape.Extent.Cy = (int)(imageSize.Height * PIXEL_TO_EMU * lengthRatio);

            var transform2D = tagShape.Descendants<DocumentFormat.OpenXml.Drawing.Transform2D>().FirstOrDefault();
            transform2D.Extents.Cy = tagShape.Extent.Cy;
            transform2D.Extents.Cx = tagShape.Extent.Cx;
        }

        private System.Drawing.Size GetImageSize(FileInfo imageFile)
        {
            try
            {
                using (var img = System.Drawing.Image.FromFile(imageFile.FullName))
                {
                    return new System.Drawing.Size(img.Width, img.Height);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error gestting image size for file: {FileName}", imageFile.FullName);
                return new System.Drawing.Size();
            }
        }

        /// <summary>
        /// To replace an image in a document
        /// 1. Add an ImagePart to the document.
        /// 2. Edit the Blip element to refer to the new ImagePart.
        /// </summary>
        /// <param name="blipElement">Open XML Drawing Blip</param>
        /// <param name="newImg">File Info for the new Image to replace</param>
        /// <param name="enableLog"></param>
        private void ReplaceImage(OXmlDrawing.Blip blipElement, FileInfo newImg, bool enableLog)
        {
            string rid = AddImagePart(blipElement, newImg, enableLog);
            blipElement.Embed.Value = rid;
        }

        /// <summary>
        /// Add ImagePart to the document.
        /// </summary>
        private string AddImagePart(OXmlDrawing.Blip blipElement, FileInfo newImg, bool enableLog)
        {
            ImagePartType type;
            switch (newImg.Extension.ToLower())
            {
                case ".jpeg":
                case ".jpg":
                    type = ImagePartType.Jpeg;
                    break;
                case ".png":
                    type = ImagePartType.Png;
                    break;
                default:
                    type = ImagePartType.Bmp;
                    break;
            }

            ImagePart newImgPart = null;
            string rId = null;

            try
            {
                var element = blipElement.Ancestors<OpenXmlElement>().ToList().FindLast(x => x.InnerText != null);

                if (element.IsOfType<Header>())
                {
                    newImgPart = ((Header)element).HeaderPart.AddImagePart(type);
                    using (FileStream stream = newImg.OpenRead())
                    {
                        newImgPart.FeedData(stream);
                    }
                    rId = ((Header)element).HeaderPart.GetIdOfPart(newImgPart);
                }
                else if (element.IsOfType<Footer>())
                {
                    newImgPart = ((Footer)element).FooterPart.AddImagePart(type);
                    using (FileStream stream = newImg.OpenRead())
                    {
                        newImgPart.FeedData(stream);
                    }
                    rId = ((Footer)element).FooterPart.GetIdOfPart(newImgPart);
                }
                else
                {
                    newImgPart = _doc.MainDocumentPart.AddImagePart(type);
                    using (FileStream stream = newImg.OpenRead())
                    {
                        newImgPart.FeedData(stream);
                    }
                    rId = _doc.MainDocumentPart.GetIdOfPart(newImgPart);
                }
            }
            catch (Exception exception)
            {
                //LoggingSingleton.Instance.LogMessage(exception, enableLog);
                _logger.LogCritical(exception, "Error on AddImagePart");

                AddinBase.ErrorMessages.Add(exception.Message);
            }

            return rId;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="templatePath"></param>
        /// <returns></returns>
        public static Dictionary<string, ChartProperties> GetChartSettingsFromTemplate(string templatePath)
        {
            var result = new Dictionary<string, ChartProperties>();
            using (var doc = WordprocessingDocument.Open(templatePath, true))
            {
                var reportPropertyList = GetXmparts(doc, false);
                var tagShapes = doc.MainDocumentPart.Document.Body.Descendants<OXmlWordProc.Inline>().ToList();
                foreach (OXmlWordProc.Inline tagShape in tagShapes)
                {
                    string title = tagShape.DocProperties.Title;
                    if (!string.IsNullOrWhiteSpace(title) && title.StartsWith("CHART:"))
                    {
                        foreach (var reportDocProperty in reportPropertyList)
                        {
                            foreach (XmlNode xNodeReportDoc in reportDocProperty)
                            {
                                if (xNodeReportDoc.Name.ToUpper().Contains("CHARTS"))
                                {
                                    var charts = XMLHelper.DeserializeClass<List<MyKeyValuePair>>(xNodeReportDoc
                                        .InnerText);

                                    foreach (var chart in charts)
                                    {
                                        var chartSettings = XMLHelper.DeserializeClass<ChartProperties>(chart.Value);
                                        result[chart.Key] = chartSettings;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }

        static List<XmlNodeList> GetXmparts(WordprocessingDocument doc, bool enableLog)
        {
            var reportPropertyList = new List<XmlNodeList>();
            using (var util = new OpenXmlAddinBase(doc))
            {
                List<Tuple<string, string, string>> allProperties = util.ReadAllCustomProperties(enableLog);

                if (allProperties != new List<Tuple<string, string, string>>())
                {
                    Tuple<string, string, string> reportDocProperty = allProperties.Find(x => x.Item1.ToUpper() == "REPORTDOC");

                    if (reportDocProperty != null)
                    {
                        var reportDocCustomProperties = AddinBase.DeserializeClass<ReportDocProperty>(reportDocProperty.Item3);

                        var xml = new XmlDocument();
                        XMLHelper.LoadXmlSafely(xml, reportDocCustomProperties.Value, enableLog);
                        reportPropertyList.Clear();

                        foreach (XmlNode xNode in xml.ChildNodes)
                        {
                            if (xNode.Name != "ReportDoc")
                            {
                                continue;
                            }

                            reportPropertyList.Add(xNode.ChildNodes);
                        }
                    }
                }
            }
            return reportPropertyList;
        }
        private static List<QueryConditionalExpressions> ProcessXMLParts(WordprocessingDocument doc, bool enableLog)
        {
            var reportDoList = new List<XmlNodeList>();
            var conditionsExpressions = new List<QueryConditionalExpressions>();

            //<Populate reportDoList>
            using (var util = new OpenXmlAddinBase(doc))
            {
                List<Tuple<string, string, string>> allProperties = util.ReadAllCustomProperties(enableLog);

                if (allProperties != new List<Tuple<string, string, string>>())
                {
                    Tuple<string, string, string> reportDocProperty = allProperties.Find(x => x.Item1.ToUpper() == "REPORTDOC");

                    if (reportDocProperty != null)
                    {
                        var reportDocCustomProperties = OpenXmlAddinBase.DeserializeClass<ReportDocProperty>(reportDocProperty.Item3);

                        var xml = new XmlDocument();
                        XMLHelper.LoadXmlSafely(xml, reportDocCustomProperties.Value, enableLog);

                        reportDoList.AddRange(from XmlNode xNode in xml.ChildNodes where xNode.Name == "ReportDoc" select xNode.ChildNodes);
                    }
                }
            }
            //</Populate reportDoList>

            foreach (var xNodeReportDoc in reportDoList.SelectMany(reportDocProperty => reportDocProperty.Cast<XmlNode>()))
            {
                if (xNodeReportDoc.Name.ToUpper().Contains("TABLEJOIN"))
                {
                    tableJoins = AddinBase.DeserializeClass<List<TableJoin>>(xNodeReportDoc.InnerText);
                }
                if (xNodeReportDoc.Name.ToUpper().Contains("TABLEGROUP"))
                {
                    tableGroups = AddinBase.DeserializeClass<List<TableGrp>>(xNodeReportDoc.InnerText);
                }

                if (xNodeReportDoc.Name.ToUpper().Contains("CONDITION"))
                {
                    var conditions = AddinBase.DeserializeClass<List<Condition>>(xNodeReportDoc.InnerText);
                    foreach (var condition in conditions.Where(condition => conditionsExpressions.FirstOrDefault(x => x.ConditionalExpression == condition.ConditionDescription && x.ExpressionType == "Condition") == null))
                    {
                        conditionsExpressions.Add(new QueryConditionalExpressions()
                        {
                            TableName = condition.Table,
                            ExpressionName = condition.Name,
                            ConditionalExpression = condition.ConditionDescription,
                            ExpressionType = "Condition"
                        });
                    }
                }
                if (xNodeReportDoc.Name.ToUpper().Contains("TABLEFORMULA"))
                {
                    var tableFormulas = AddinBase.DeserializeClass<List<TableFormula>>(xNodeReportDoc.InnerText);
                    foreach (var formula in tableFormulas.Where(formula => conditionsExpressions.FirstOrDefault(x => x.ConditionalExpression == formula.Formula && x.ExpressionType == "Formula") == null))
                    {
                        conditionsExpressions.Add(new QueryConditionalExpressions()
                        {
                            TableName = formula.Table,
                            ExpressionName = formula.FormulaName,
                            ConditionalExpression = formula.Formula,
                            ExpressionType = "Formula"
                        });
                    }
                }
            }
            return conditionsExpressions;
        }
        private static string FindParent(string tableTitle, ref string columnName)
        {
            tableTitle = FindParentJoin(tableTitle, ref columnName);
            tableTitle = FindParentGroup(tableTitle, ref columnName);
            return tableTitle;
        }
        private static string FindParentJoin(string tableTitle, ref string columnName)
        {

            var availableTables = tableJoins.FirstOrDefault(x => x.TableName == tableTitle);

            if (availableTables != null && (columnName.StartsWith("t1.") || columnName.StartsWith("t2.")))
            {
                if (columnName.StartsWith("t1."))
                {
                    columnName = columnName.Remove(0, 3);
                    tableTitle = availableTables.ATableName;
                }
                if (columnName.StartsWith("t2."))
                {
                    columnName = columnName.Remove(0, 3);
                    tableTitle = availableTables.BTableName;
                }
                tableTitle = FindParentJoin(tableTitle, ref columnName);
            }
            return tableTitle;
        }
        private static string FindParentGroup(string tableTitle, ref string columnName)
        {

            var availableTables = tableGroups.FirstOrDefault(x => x.TableName == tableTitle);

            if (availableTables != null)
            {
                columnName = columnName.Remove(0, 3);
                tableTitle = availableTables.ATableName;

                tableTitle = FindParentGroup(tableTitle, ref columnName);
            }
            return tableTitle;
        }

        /// <summary>
        /// Since MS Word 2010 the SimpleField element is not longer used. It has been replaced by a combination of
        /// Run elements and a FieldCode element. This method will convert the new format to the old SimpleField-compliant 
        /// format.
        /// </summary>
        /// <param name="mainElement">OpenXML Element</param>
        /// <remarks>It has been replaced by a combination of
        /// Run elements and a FieldCode element. This method will convert the new format to the old SimpleField-compliant 
        /// format.</remarks>
        private static bool ConvertFieldCodes(OpenXmlElement mainElement)
        {
            bool setToDirty = false;
            SdtBlock[] sdtBlocks = mainElement.Descendants<SdtBlock>().ToArray();
            var sdtBlockRuns = sdtBlocks.Length == 0 ? null : sdtBlocks.FirstOrDefault().Descendants<Run>().ToList();

            //  search for all the Run elements 
            List<Run> runs = mainElement.Descendants<Run>().ToList();
            if (runs.Count == 0) return false;

            if (sdtBlockRuns != null && sdtBlockRuns.Count != 0)
            {
                /*<Remove SdtBlockTOC runs>*/
                int startRunIndex = 0;
                int endRunIndex = 0;
                int tocRunIndex = 0;
                bool inToc = false;
                for (int index = 0; index < runs.Count; index++)
                {
                    if (runs[index] == sdtBlockRuns[tocRunIndex])
                    {
                        if (!inToc)
                        {
                            startRunIndex = index;
                        }
                        else if (index - startRunIndex == sdtBlockRuns.Count - 1)
                        {
                            endRunIndex = index;
                            break;
                        }
                        inToc = true;
                        ++tocRunIndex;
                    }
                    else
                    {
                        startRunIndex = 0;
                        inToc = false;
                        tocRunIndex = 0;
                    }

                }

                if (endRunIndex - startRunIndex == sdtBlockRuns.Count - 1)
                {
                    runs.RemoveRange(startRunIndex, sdtBlockRuns.Count);
                    setToDirty = true;
                }
                /*</Remove SdtBlockTOC runs>*/
            }

            Dictionary<OpenXmlElement, Run[]> newfields = new Dictionary<OpenXmlElement, Run[]>();

            int cursor = 0;
            do
            {
                Run run = runs[cursor];

                if (run.HasChildren && run.Descendants<FieldChar>().Any()
                    && (run.Descendants<FieldChar>().First().FieldCharType & FieldCharValues.Begin) == FieldCharValues.Begin)
                {
                    List<Run> innerRuns = new List<Run>();
                    innerRuns.Add(run);

                    //  loop until we find the 'end' FieldChar
                    bool found = false;
                    string instruction = null;
                    RunProperties runprop = null;
                    do
                    {
                        cursor++;
                        if (cursor >= runs.Count)
                            break;

                        run = runs[cursor];

                        innerRuns.Add(run);
                        if (run.HasChildren && run.Descendants<FieldCode>().Any())
                            instruction += run.GetFirstChild<FieldCode>().Text;
                        if (run.HasChildren && run.Descendants<FieldChar>().Any()
                            && (run.Descendants<FieldChar>().First().FieldCharType & FieldCharValues.End) == FieldCharValues.End)
                        {
                            found = true;
                        }
                        if (run.HasChildren && run.Descendants<RunProperties>().Any())
                            runprop = run.GetFirstChild<RunProperties>();

                    } while (found == false && cursor < runs.Count);

                    /* Removed because of an issue found when Table of Contents is in the file.  Throughs an error above when cursor goes past runs length */
                    //  something went wrong : found Begin but no End. Throw exception
                    //if (!found)
                    //    throw new Exception("Found a Begin FieldChar but no End !");

                    if (!string.IsNullOrEmpty(instruction) && instruction.Contains("MERGEFIELD"))
                    {
                        // Build the SimpleField at paragraph level. Wrapping it in a Run produces
                        // <w:r><w:fldSimple>...</w:fldSimple></w:r>, which is invalid OOXML (a run cannot
                        // contain a field) and makes Word report "unreadable content".
                        SimpleField simplefield = new SimpleField();
                        simplefield.Instruction = instruction;

                        if (innerRuns.Any(x => x.InnerText.Contains("«")))
                        {
                            simplefield.AppendChild((Run)innerRuns.First(x => x.InnerText.Contains("«")).Clone());
                        }
                        else if (runprop != null)
                        {
                            simplefield.AppendChild(new Run((RunProperties)runprop.CloneNode(true)));
                        }

                        newfields.Add(simplefield, innerRuns.ToArray());
                    }
                }

                cursor++;
            } while (cursor < runs.Count);

            //  replace all FieldCodes by old-style SimpleFields
            foreach (KeyValuePair<OpenXmlElement, Run[]> kvp in newfields)
            {
                int length = kvp.Value.Length;
                kvp.Value[0].Parent.ReplaceChild(kvp.Key, kvp.Value[0]);
                for (int i = 1; i < length; i++)
                    if (kvp.Value[i].Parent != null)
                        kvp.Value[i].Remove();
            }

            return setToDirty;
        }


        private static QuerySubReport GetSubReportFromName(string columnName)
        {
            var querySubreport = new QuerySubReport();
            string name = columnName.Replace("SUBREPORT:", string.Empty).Trim();

            foreach (var reportDocProperty in _reportDocPropertyList)
            {
                foreach (XmlNode xNodeReportDoc in reportDocProperty)
                {
                    if (xNodeReportDoc.Name != "Subreport")
                    {
                        continue;
                    }

                    var subreports = OpenXmlAddinBase.DeserializeClass<List<Subreport>>(xNodeReportDoc.InnerText);

                    Subreport subreport = subreports.FirstOrDefault(x => x.SubreportName == name);

                    if (subreport != null)
                    {
                        querySubreport.Namespace = subreport.SubreportNamespace;
                        querySubreport.ReportName = subreport.SubreportName;

                        return querySubreport;
                    }
                }
            }
            return null;
        }


        #endregion

        // ********************************** PROTECTED METHODS **********************************
        #region "Protected Methods"
        #endregion

        // ********************************** INTERNAL METHODS ***********************************
        #region "Internal Methods"
        #endregion

        // ********************************** INTERNAL CLASSES ***********************************
        #region "Internal Classes"
        #endregion




    }
}

