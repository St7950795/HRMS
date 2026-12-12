using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml;
using HRMS_Main.ViewModels;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace HRMS_Main.Services
{
    public class DashboardExportService
    {
        private const string SheetNamespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

        public byte[] CreatePdf(Dashboard dashboard)
        {
            using (var document = new PdfDocument())
            using (var output = new MemoryStream())
            {
                document.Info.Title = "Admin dashboard - " + dashboard.Year;
                var titleFont = new XFont("Arial", 18, XFontStyle.Bold);
                var headerFont = new XFont("Arial", 10, XFontStyle.Bold);
                var bodyFont = new XFont("Arial", 9);
                const double margin = 35, rowHeight = 19;
                XGraphics graphics = null;
                double top = 0, pageWidth = 0, pageHeight = 0;

                Action startPage = () =>
                {
                    graphics?.Dispose();
                    var page = document.AddPage();
                    page.Size = PageSize.A4;
                    page.Orientation = PageOrientation.Landscape;
                    pageWidth = page.Width.Point;
                    pageHeight = page.Height.Point;
                    graphics = XGraphics.FromPdfPage(page);
                    graphics.DrawString(document.Info.Title, titleFont, XBrushes.Black, margin, margin + 17);
                    top = margin + 32;
                };

                try
                {
                    startPage();
                    foreach (var table in Tables(dashboard))
                    {
                        double cellWidth = (pageWidth - 2 * margin) / table.Columns.Length;
                        Action drawHeader = () =>
                        {
                            graphics.DrawString(table.Title, headerFont, XBrushes.Black, margin, top + 11);
                            top += rowHeight;
                            graphics.DrawRectangle(XBrushes.LightGray, margin, top, cellWidth * table.Columns.Length, rowHeight);
                            for (int column = 0; column < table.Columns.Length; column++)
                                graphics.DrawString(table.Columns[column], headerFont, XBrushes.Black,
                                    margin + column * cellWidth + 4, top + 13);
                            top += rowHeight;
                        };

                        if (top + 3 * rowHeight > pageHeight - margin) startPage();
                        drawHeader();
                        if (table.Rows.Count == 0)
                        {
                            graphics.DrawString("No records.", bodyFont, XBrushes.Black, margin + 4, top + 13);
                            top += rowHeight;
                        }
                        foreach (var row in table.Rows)
                        {
                            if (top + rowHeight > pageHeight - margin)
                            {
                                startPage();
                                drawHeader();
                            }
                            for (int column = 0; column < row.Length; column++)
                            {
                                var text = Format(row[column]).Replace('\r', ' ').Replace('\n', ' ');
                                if (graphics.MeasureString(text, bodyFont).Width > cellWidth - 8)
                                {
                                    while (text.Length > 0 && graphics.MeasureString(text + "…", bodyFont).Width > cellWidth - 8)
                                        text = text.Substring(0, text.Length - 1);
                                    text += "…";
                                }
                                graphics.DrawString(text, bodyFont, XBrushes.Black,
                                    margin + column * cellWidth + 4, top + 13);
                            }
                            top += rowHeight;
                        }
                        top += rowHeight;
                    }
                }
                finally
                {
                    graphics?.Dispose();
                }
                document.Save(output, false);
                return output.ToArray();
            }
        }

        public byte[] CreateExcel(Dashboard dashboard)
        {
            using (var output = new MemoryStream())
            {
                using (var zip = new ZipArchive(output, ZipArchiveMode.Create, true))
                {
                    WriteEntry(zip, "[Content_Types].xml",
                        @"<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">
                            <Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>
                            <Override PartName=""/xl/workbook.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml""/>
                            <Override PartName=""/xl/worksheets/dashboard.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>
                        </Types>");
                    WriteEntry(zip, "_rels/.rels",
                        @"<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
                            <Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""xl/workbook.xml""/>
                        </Relationships>");
                    WriteEntry(zip, "xl/workbook.xml",
                        @"<workbook xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main""
                            xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships"">
                            <sheets><sheet name=""Admin Dashboard"" sheetId=""1"" r:id=""rId1""/></sheets>
                        </workbook>");
                    WriteEntry(zip, "xl/_rels/workbook.xml.rels",
                        @"<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
                            <Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/dashboard.xml""/>
                        </Relationships>");

                    using (var stream = zip.CreateEntry("xl/worksheets/dashboard.xml").Open())
                    using (var xml = XmlWriter.Create(stream))
                    {
                        xml.WriteStartElement("worksheet", SheetNamespace);
                        xml.WriteStartElement("cols", SheetNamespace);
                        xml.WriteStartElement("col", SheetNamespace);
                        xml.WriteAttributeString("min", "1");
                        xml.WriteAttributeString("max", "6");
                        xml.WriteAttributeString("width", "24");
                        xml.WriteAttributeString("customWidth", "1");
                        xml.WriteEndElement();
                        xml.WriteEndElement();
                        xml.WriteStartElement("sheetData", SheetNamespace);
                        WriteRow(xml, "Admin Dashboard", dashboard.Year);
                        foreach (var table in Tables(dashboard))
                        {
                            WriteRow(xml);
                            WriteRow(xml, table.Title);
                            WriteRow(xml, table.Columns);
                            if (table.Rows.Count == 0) WriteRow(xml, "No records.");
                            foreach (var row in table.Rows) WriteRow(xml, row);
                        }
                        xml.WriteEndElement();
                        xml.WriteEndElement();
                    }
                }
                return output.ToArray();
            }
        }

        private static IEnumerable<ReportTable> Tables(Dashboard dashboard)
        {
            var summary = dashboard.AdminSummary;
            yield return new ReportTable("Summary", new[] { "Metric", "Total" }, new[]
            {
                new object[] { "Active employees", dashboard.People.Count },
                new object[] { "Attendance records", summary.AttendanceRecords },
                new object[] { "Present", summary.Present },
                new object[] { "Absent", summary.Absent },
                new object[] { "Working hours", summary.WorkingHours },
                new object[] { "Projects", summary.Projects },
                new object[] { "Clients", summary.Clients },
                new object[] { "Tasks", summary.Tasks },
                new object[] { "Completed tasks", summary.Completed }
            });
            yield return new ReportTable("Attendance", new[] { "Employee", "Date", "Check In", "Check Out", "Hours", "Status" },
                dashboard.Attendance.Select(row => new object[]
                {
                    row.Name, row.Date, row.CheckIn?.ToString("HH:mm"), row.CheckOut?.ToString("HH:mm"), row.Hours, row.Status
                }));
            yield return new ReportTable("Leave Requests", new[] { "Employee", "Type", "Start", "End", "Days", "Status" },
                dashboard.Leaves.Select(row => new object[] { row.Name, row.Type, row.Start, row.End, row.Days, row.Status }));
            yield return new ReportTable("Projects", new[] { "Project", "Manager", "Deadline", "Status" },
                dashboard.Projects.Select(row => new object[] { row.Name, row.Manager, row.Deadline, row.Status }));
            yield return new ReportTable("Tasks", new[] { "Task", "Project", "Deadline", "Status" },
                dashboard.Tasks.Select(row => new object[] { row.Name, row.Project, row.Deadline, row.Status }));
        }

        private static string Format(object value)
        {
            if (value is DateTime date) return date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        }

        private static void WriteRow(XmlWriter xml, params object[] cells)
        {
            xml.WriteStartElement("row", SheetNamespace);
            foreach (var cell in cells)
            {
                xml.WriteStartElement("c", SheetNamespace);
                if (cell is int || cell is decimal)
                {
                    xml.WriteElementString("v", SheetNamespace, Format(cell));
                }
                else
                {
                    xml.WriteAttributeString("t", "inlineStr");
                    xml.WriteStartElement("is", SheetNamespace);
                    xml.WriteStartElement("t", SheetNamespace);
                    xml.WriteAttributeString("xml", "space", null, "preserve");
                    xml.WriteString(new string(Format(cell).Where(XmlConvert.IsXmlChar).ToArray()));
                    xml.WriteEndElement();
                    xml.WriteEndElement();
                }
                xml.WriteEndElement();
            }
            xml.WriteEndElement();
        }

        private static void WriteEntry(ZipArchive zip, string path, string content)
        {
            using (var writer = new StreamWriter(zip.CreateEntry(path).Open()))
                writer.Write(content);
        }

        private class ReportTable
        {
            public ReportTable(string title, string[] columns, IEnumerable<object[]> rows)
            {
                Title = title;
                Columns = columns;
                Rows = rows.ToList();
            }

            public string Title { get; }
            public string[] Columns { get; }
            public List<object[]> Rows { get; }
        }
    }
}