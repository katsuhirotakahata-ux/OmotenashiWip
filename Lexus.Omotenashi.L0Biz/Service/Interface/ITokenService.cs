
namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ITokenService
    {

        string IssueToken(string userId, string atscExpiration);
    }
}
