using System.Threading.Tasks;
using HRMS_Main.Models;

namespace HRMS_Main.Interfaces
{
    public interface IAuthService
    {
        Account SignIn(LoginRequest request);
        Account FindAccount(int id);
        OrganizationBrand LoadBrand();
        string GoogleSignInUrl(string state);
        Task<Account> SignInWithGoogle(string code);
    }
}
