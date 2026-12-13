using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using HRMS_Main.Model;
using HRMS_Main.Service;

namespace HRMS_Main.Controllers
{
    public abstract class FmPage : DashboardPage
    {
        protected const int MaxFmUploadBytes = 3 * 1024 * 1024;

        protected void ShowFmMessage(string message)
        {
            var status = (PlaceHolder)Master.FindControl("ContentPlaceHolder1").FindControl("FmStatus");
            status.Controls.Add(new LiteralControl("<p class=\"alert alert-info\" role=\"status\">"
                + HttpUtility.HtmlEncode(message) + "</p>"));
        }

        protected static bool TryFmDate(string value, out DateTime date) =>
            DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

        protected static void RenderEventDay(DayRenderEventArgs day, IEnumerable<AddEvent> events)
        {
            foreach (var item in events)
            {
                if (!TryFmDate(item.date, out DateTime date) || date != day.Day.Date) continue;
                day.Cell.BackColor = Regex.IsMatch(item.Eventcolor ?? "", @"\A#[0-9A-Fa-f]{6}\z")
                    ? ColorTranslator.FromHtml(item.Eventcolor) : Color.PeachPuff;
                day.Cell.Controls.Add(new LiteralControl("<br />" + HttpUtility.HtmlEncode(item.Eventtitle)));
            }
        }

        protected static void BindFmChoices(DropDownList list, object values, string text, string value)
        {
            list.DataSource = values;
            list.DataTextField = text;
            list.DataValueField = value;
            list.DataBind();
        }

        protected void BindTrainingChoices(Trainingservice service, DropDownList trainers,
            DropDownList types, DropDownList roles)
        {
            BindFmChoices(trainers, service.fetchtrainer(), "fname", "trainerid");
            BindFmChoices(types, service.fetchtrainingtype(), "trainingtype", "trainingtypeid");
            BindFmChoices(roles, service.fetchrole(), "Rolename", "Roleid");
        }

        protected Training ReadTraining(string trainer, string type, string role, string cost,
            string description, string status, string start, string end)
        {
            if (!int.TryParse(trainer, out int trainerId) || !int.TryParse(type, out int typeId) ||
                !int.TryParse(role, out int roleId) || !double.TryParse(cost, out double amount) ||
                !(amount >= 0 && amount <= 9999999.99) || !TryFmDate(start, out DateTime startDate) ||
                !TryFmDate(end, out DateTime endDate) || endDate < startDate || description.Length > 100)
            {
                ShowFmMessage("Choose a trainer, training type and role, and enter a valid cost, description and date range.");
                return null;
            }

            return new Training
            {
                trainerid = trainerId, trainingtypeid = typeId, Roleid = roleId,
                trainingcost = amount, description = description.Trim(), status = status,
                startDate = start, EndDate = end
            };
        }

        protected static bool IsFmUpload(HttpPostedFile file, bool image)
        {
            if (file == null || file.ContentLength <= 0 || file.ContentLength > MaxFmUploadBytes)
                return false;
            string extension = Path.GetExtension(Path.GetFileName(file.FileName)).ToLowerInvariant();
            return image ? new[] { ".jpg", ".jpeg", ".png" }.Contains(extension)
                : new[] { ".pdf", ".docx" }.Contains(extension);
        }

        protected void SaveFmUpload(HttpPostedFile file, Action<string> save)
        {
            string key = StoreFmUpload(file);
            try
            {
                save(key);
            }
            catch
            {
                DeleteFmUpload(key);
                throw;
            }
        }

        protected string StoreFmUpload(HttpPostedFile file)
        {
            string key = Guid.NewGuid().ToString("N") + Path.GetExtension(Path.GetFileName(file.FileName)).ToLowerInvariant();
            string path = FmUploadPath(key);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            try
            {
                file.SaveAs(path);
                return key;
            }
            catch
            {
                File.Delete(path);
                throw;
            }
        }

        protected void DeleteFmUpload(string key)
        {
            string path = FmUploadPath(key);
            if (path != null) File.Delete(path);
        }

        protected void SendFmUpload(string key, bool image, bool preview = false)
        {
            string path = FmUploadPath(key);
            if (path == null || !File.Exists(path))
                throw new HttpException(404, "File unavailable.");

            Response.Clear();
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            bool inlinePdf = preview && string.Equals(Path.GetExtension(key), ".pdf", StringComparison.OrdinalIgnoreCase);
            Response.ContentType = image || inlinePdf ? MimeMapping.GetMimeMapping(key) : "application/octet-stream";
            if (!image && !inlinePdf)
                Response.AddHeader("Content-Disposition", "attachment; filename=\"document" + Path.GetExtension(key) + "\"");
            Response.TransmitFile(path);
            Response.End();
        }

        private string FmUploadPath(string key)
        {
            if (string.IsNullOrEmpty(key) || !Guid.TryParseExact(Path.GetFileNameWithoutExtension(key), "N", out _) ||
                key != Path.GetFileName(key))
                return null;
            return Path.Combine(Server.MapPath("~/App_Data/FmUploads"), key);
        }
    }
}
