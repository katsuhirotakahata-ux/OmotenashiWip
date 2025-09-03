using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Util.Interface
{
    /// <summary>
    /// App.Config設定値取得
    /// </summary>
    public interface IAppSettingsProvider
    {
        string GetString(string key);
        int[] GetIntArray(string key);
    }
}
