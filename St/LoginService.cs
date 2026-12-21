using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using HRMS_Main.Models;
using Database = HRMS_Main.Services.Database;

namespace HRMS_Main.PageHandlers
{
    public class LoginService : ILoginService
    {
        private const string PasswordPrefix = "pbkdf2-sha256:";
        private const int Iterations = 600000;

        public Account SignIn(LoginModel request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password) ||
                request.Email.Length > 256 || request.Password.Length > 1024) return null;

            var account = ReadAccount(null, request.Email.Trim());
            if (account == null) return null;

            string storedPassword = ReadPasswordHash(account);
            return storedPassword != null && PasswordMatches(request.Password, storedPassword) ? account : null;
        }

        public Account FindAccount(int id)
        {
            return ReadAccount(id, null);
        }

        public OrganizationBrand LoadBrand()
        {
            using (var connection = Database.Open())
            using (var command = Database.Procedure("dbo.Hrms_LoadBrand", connection))
            using (var row = command.ExecuteReader())
            {
                return row.Read() ? new OrganizationBrand { Name = row.IsDBNull(0) ? null : row.GetString(0), Logo = row.IsDBNull(1) ? null : row.GetString(1) } : null;
            }
        }

        public string GoogleSignInUrl(string state)
        {
            if (string.IsNullOrWhiteSpace(ClientId) || string.IsNullOrWhiteSpace(ClientSecret) ||
                string.IsNullOrWhiteSpace(RedirectUri)) return null;

            var query = HttpUtility.ParseQueryString("");
            query["client_id"] = ClientId;
            query["redirect_uri"] = RedirectUri;
            query["response_type"] = "code";
            query["scope"] = "openid email";
            query["state"] = state;
            query["prompt"] = "select_account";
            return "https://accounts.google.com/o/oauth2/v2/auth?" + query;
        }

        public async Task<Account> SignInWithGoogle(string code)
        {
            using (var google = new WebClient { Encoding = Encoding.UTF8 })
            {
                var request = new NameValueCollection
                {
                    ["code"] = code,
                    ["client_id"] = ClientId,
                    ["client_secret"] = ClientSecret,
                    ["redirect_uri"] = RedirectUri,
                    ["grant_type"] = "authorization_code"
                };
                var json = new JavaScriptSerializer();
                var reply = await google.UploadValuesTaskAsync(new Uri("https://oauth2.googleapis.com/token"), request);
                var token = json.Deserialize<GoogleToken>(Encoding.UTF8.GetString(reply));
                if (string.IsNullOrWhiteSpace(token?.access_token)) return null;
                google.Headers[HttpRequestHeader.Authorization] = "Bearer " + token.access_token;
                var profile = await google.DownloadStringTaskAsync(new Uri("https://openidconnect.googleapis.com/v1/userinfo"));
                var account = json.Deserialize<GoogleProfile>(profile);
                if (account == null || !account.email_verified || string.IsNullOrWhiteSpace(account.email) ||
                    !account.email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase)) return null;

                return ReadAccount(null, account.email);
            }
        }

        private static string ClientId => Environment.GetEnvironmentVariable("HRMS_GOOGLE_CLIENT_ID");
        private static string ClientSecret => Environment.GetEnvironmentVariable("HRMS_GOOGLE_CLIENT_SECRET");
        private static string RedirectUri => ConfigurationManager.AppSettings["GoogleRedirectUri"];

        private static Account ReadAccount(int? id, string email)
        {
            using (var connection = Database.Open())
            using (var command = Database.Procedure("dbo.Hrms_FindIdentity", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = (object)id ?? DBNull.Value;
                command.Parameters.Add("@email", SqlDbType.NVarChar, 256).Value = (object)email ?? DBNull.Value;
                using (var row = command.ExecuteReader())
                {
                    if (!row.Read()) return null;
                    var account = new Account
                    {
                        Id = row.GetInt32(0), Name = row.GetString(1), Email = row.GetString(2),
                        Role = row.GetString(3), DepartmentId = row.IsDBNull(4) ? (int?)null : row.GetInt32(4)
                    };
                    return row.Read() ? null : account;
                }
            }
        }

        private static string ReadPasswordHash(Account account)
        {
            using (var connection = Database.Open())
            using (var command = Database.Procedure("dbo.Hrms_FindPasswordHash", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = account.Id;
                command.Parameters.Add("@email", SqlDbType.NVarChar, 256).Value = account.Email;
                return command.ExecuteScalar() as string;
            }
        }

        public static string HashPassword(string password)
        {
            var salt = new byte[16];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
            return PasswordPrefix + Convert.ToBase64String(salt) + ":" +
                Convert.ToBase64String(DerivePassword(password, salt));
        }

        private static bool PasswordMatches(string password, string stored)
        {
            if (!stored.StartsWith(PasswordPrefix, StringComparison.Ordinal)) return false;

            var parts = stored.Substring(PasswordPrefix.Length).Split(':');
            if (parts.Length != 2) return false;
            try
            {
                var salt = Convert.FromBase64String(parts[0]);
                var hash = Convert.FromBase64String(parts[1]);
                return salt.Length == 16 && hash.Length == 32 && EqualBytes(DerivePassword(password, salt), hash);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] DerivePassword(string password, byte[] salt)
        {
            using (var key = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                return key.GetBytes(32);
        }

        private static bool EqualBytes(byte[] first, byte[] second)
        {
            if (first.Length != second.Length) return false;
            int difference = 0;
            for (int i = 0; i < first.Length; i++) difference |= first[i] ^ second[i];
            return difference == 0;
        }

        private class GoogleToken { public string access_token { get; set; } }
        private class GoogleProfile
        {
            public string email { get; set; }
            public bool email_verified { get; set; }
        }
    }
}
