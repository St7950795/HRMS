using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using HRMS_Main.Models;
using Profile = HRMS_Main.ViewModels.Profile;
using Database = HRMS_Main.Services.Database;

namespace HRMS_Main.PageHandlers
{
    public sealed class AdminDashboardService : DashboardService, IAdminDashboardService
    {
        public AdminDashboardModel FetchDashboard(Account account, int year)
        {
            using (var connection = Database.Open())
            {
                var dashboard = new AdminDashboardModel { Account = account, Year = year };
                dashboard.People = LoadDashboard(connection, dashboard);
                dashboard.AdminSummary = Read(connection, "dbo.Hrms_AdminDashboardSummary", account, year,
                    row => new AdminDashboardSummary
                    {
                        AttendanceRecords = row.GetInt32(0), Present = row.GetInt32(1), Absent = row.GetInt32(2),
                        ProductionHours = row.GetDecimal(3), OvertimeHours = row.GetDecimal(4),
                        BreakHours = row.GetDecimal(5), WorkingHours = row.GetDecimal(6),
                        Projects = row.GetInt32(7), Clients = row.GetInt32(8), Tasks = row.GetInt32(9),
                        Completed = row.GetInt32(10), OnHold = row.GetInt32(11),
                        InProgress = row.GetInt32(12), Pending = row.GetInt32(13), NewHires = row.GetInt32(14)
                    }).Single();
                dashboard.AdminSummary.Items = Read(connection, "dbo.Hrms_AdminDashboardItems", account, year,
                    row => new AdminDashboardItem { Category = Text(row, 0), Title = Text(row, 1), Date = row.GetDateTime(2) });
                return dashboard;
            }
        }

        public string AddProject(Account account, ProjectForm form)
        {
            if (account.Role != "Admin") return "Only admins can add projects.";
            if (string.IsNullOrWhiteSpace(form.Name) || form.Name.Length > 150 ||
                string.IsNullOrWhiteSpace(form.Client) || form.Client.Length > 150 ||
                form.Description == null || form.Description.Length > 1000 || form.Start > form.Deadline)
                return "Enter a project name, client, and valid dates.";

            using (var connection = Database.Open())
            using (var command = Database.Procedure("dbo.Hrms_AddProject", connection))
            {
                command.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = form.Name.Trim();
                command.Parameters.Add("@client", SqlDbType.NVarChar, 150).Value = form.Client.Trim();
                command.Parameters.Add("@description", SqlDbType.NVarChar, 1000).Value = form.Description.Trim();
                command.Parameters.Add("@start", SqlDbType.Date).Value = form.Start.Date;
                command.Parameters.Add("@deadline", SqlDbType.Date).Value = form.Deadline.Date;
                command.ExecuteNonQuery();
                return "Project added.";
            }
        }

        private const string SheetNamespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

        public byte[] CreatePdf(AdminDashboardModel dashboard)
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

        public byte[] CreateExcel(AdminDashboardModel dashboard)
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

        private static IEnumerable<ReportTable> Tables(AdminDashboardModel dashboard)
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

    public class DashboardService : IDashboardService
    {
        internal static List<T> FetchDirectory<T>(Account account, Func<SqlDataReader, T> map)
        {
            using (var connection = Database.Open())
                return Read(connection, "dbo.Hrms_ListPeople", account, DateTime.Today.Year, map);
        }

        protected static List<Profile> LoadDashboard(SqlConnection connection, Dashboard dashboard)
        {
            var account = dashboard.Account;
            int year = dashboard.Year;
            var people = Read(connection, "dbo.Hrms_ListPeople",
                account, year, ReadProfile);
            dashboard.Profile = people.First(person => person.Id == account.Id);
            dashboard.Attendance = Read(connection, "dbo.Hrms_ListAttendance",
                account, year, row => new AttendanceRow
                {
                    Name = Text(row, 0), Date = row.GetDateTime(1), CheckIn = Date(row, 2),
                    CheckOut = Date(row, 3), Hours = row.GetDecimal(4), Status = Text(row, 5)
                });
            dashboard.Leaves = Read(connection, "dbo.Hrms_ListLeave",
                account, year, row => new LeaveRow
                {
                    Id = row.GetInt32(0), UserId = row.GetInt32(1), Name = Text(row, 2), Type = Text(row, 3),
                    Start = row.GetDateTime(4), End = row.GetDateTime(5), Days = row.GetInt32(6), Status = Text(row, 7)
                });
            dashboard.LeaveTypes = Read(connection, "dbo.Hrms_ListLeaveTypes", account, year,
                row => new LeaveType { Id = row.GetInt32(0), Name = Text(row, 1) });
            var balance = Read(connection, "dbo.Hrms_LeaveBalance", account, year,
                row => new { Total = row.GetInt32(0), Used = row.GetInt32(1) }).Single();
            dashboard.TotalLeave = balance.Total;
            dashboard.UsedLeave = balance.Used;
            dashboard.Projects = Read(connection, "dbo.Hrms_ListProjects", account, year, ReadProject);
            dashboard.Tasks = Read(connection, "dbo.Hrms_ListTasks",
                account, year, row => new TaskRow
                {
                    Id = row.GetInt32(0), Name = Text(row, 1), Project = Text(row, 2),
                    Deadline = row.GetDateTime(3), Status = Text(row, 4)
                });
            return people;
        }

        public Profile FindProfile(Account account, int profileId)
        {
            using (var connection = Database.Open())
            using (var command = Database.Procedure("dbo.Hrms_FindProfile", connection))
            {
                AddAccount(command, account);
                command.Parameters.Add("@profile", SqlDbType.Int).Value = profileId;
                using (var row = command.ExecuteReader()) return row.Read() ? ReadProfile(row) : null;
            }
        }

        public ProjectRow FindProject(Account account, int projectId)
        {
            using (var connection = Database.Open())
            using (var command = Database.Procedure("dbo.Hrms_FindProject", connection))
            {
                AddAccount(command, account);
                command.Parameters.Add("@project", SqlDbType.Int).Value = projectId;
                using (var row = command.ExecuteReader()) return row.Read() ? ReadProject(row) : null;
            }
        }

        public string RequestLeave(Account account, LeaveForm form)
        {
            if (form.Start > form.End || (form.End - form.Start).TotalDays > 365 ||
                string.IsNullOrWhiteSpace(form.Reason) || form.Reason.Length > 1000)
                return "Enter a valid date range and a reason of up to 1,000 characters.";

            using (var connection = Database.Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            using (var command = Database.Procedure("dbo.Hrms_RequestLeave", connection, transaction))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = account.Id;
                command.Parameters.Add("@type", SqlDbType.Int).Value = form.TypeId;
                command.Parameters.Add("@from", SqlDbType.Date).Value = form.Start.Date;
                command.Parameters.Add("@to", SqlDbType.Date).Value = form.End.Date;
                command.Parameters.Add("@reason", SqlDbType.NVarChar, 1000).Value = form.Reason.Trim();
                bool saved = (int)command.ExecuteScalar() == 1;
                transaction.Commit();
                return saved ? "Leave request submitted." : "Check your leave balance and existing requests for those dates.";
            }
        }

        public string DecideLeave(Account account, int leaveId, bool approve)
        {
            using (var connection = Database.Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            using (var command = Database.Procedure("dbo.Hrms_DecideLeave", connection, transaction))
            {
                AddAccount(command, account);
                command.Parameters.Add("@leave", SqlDbType.Int).Value = leaveId;
                command.Parameters.Add("@approve", SqlDbType.Bit).Value = approve;
                command.Parameters.Add("@status", SqlDbType.NVarChar, 10).Value = approve ? "Approved" : "Rejected";
                command.Parameters.Add("@reviewer", SqlDbType.NVarChar, 256).Value = account.Name;
                bool saved = (int)command.ExecuteScalar() == 1;
                transaction.Commit();
                return saved ? "Leave decision saved." : "The request could not be updated. Check its status, access, and leave balance.";
            }
        }

        public string RecordAttendance(Account account, DateTime now, bool checkOut)
        {
            using (var connection = Database.Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            using (var command = Database.Procedure("dbo.Hrms_RecordAttendance", connection, transaction))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = account.Id;
                command.Parameters.Add("@today", SqlDbType.Date).Value = now.Date;
                command.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
                command.Parameters.Add("@out", SqlDbType.Bit).Value = checkOut;
                bool saved = (int)command.ExecuteScalar() == 1;
                transaction.Commit();
                return saved ? (checkOut ? "Checked out." : "Checked in.") : "Today's attendance could not be updated.";
            }
        }

        public string CompleteTask(Account account, int taskId)
        {
            using (var connection = Database.Open())
            using (var command = Database.Procedure("dbo.Hrms_CompleteTask", connection))
            {
                AddAccount(command, account);
                command.Parameters.Add("@task", SqlDbType.Int).Value = taskId;
                return (int)command.ExecuteScalar() == 1 ? "Task completed." : "The task could not be updated.";
            }
        }

        protected static List<T> Read<T>(SqlConnection connection, string procedure, Account account, int year, Func<SqlDataReader, T> map)
        {
            var items = new List<T>();
            using (var command = Database.Procedure(procedure, connection))
            {
                AddAccount(command, account);
                command.Parameters.Add("@start", SqlDbType.Date).Value = new DateTime(year, 1, 1);
                command.Parameters.Add("@end", SqlDbType.Date).Value = new DateTime(year + 1, 1, 1);
                using (var row = command.ExecuteReader())
                    while (row.Read()) items.Add(map(row));
            }
            return items;
        }

        private static void AddAccount(SqlCommand command, Account account)
        {
            command.Parameters.Add("@id", SqlDbType.Int).Value = account.Id;
            command.Parameters.Add("@role", SqlDbType.NVarChar, 20).Value = account.Role;
            command.Parameters.Add("@department", SqlDbType.Int).Value = (object)account.DepartmentId ?? DBNull.Value;
        }

        private static Profile ReadProfile(SqlDataReader row)
        {
            return new Profile
            {
                Id = row.GetInt32(0), Name = Text(row, 1), Email = Text(row, 2), Phone = Text(row, 3),
                Department = Text(row, 4), Designation = Text(row, 5), Joined = row.GetDateTime(6), Picture = Text(row, 7)
            };
        }

        private static ProjectRow ReadProject(SqlDataReader row)
        {
            return new ProjectRow
            {
                Id = row.GetInt32(0), Name = Text(row, 1), Manager = Text(row, 2), Deadline = row.GetDateTime(3),
                Status = Text(row, 4), Picture = Text(row, 5)
            };
        }

        protected static string Text(SqlDataReader row, int column) => row.IsDBNull(column) ? "" : row.GetString(column);
        private static DateTime? Date(SqlDataReader row, int column) => row.IsDBNull(column) ? (DateTime?)null : row.GetDateTime(column);
    }
}
