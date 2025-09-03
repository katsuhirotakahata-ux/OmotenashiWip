using System;
using System.Linq;
using System.Text;
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Util.Interface;

namespace Lexus.Omotenashi.L0Biz.Util
{
    /// <summary>
    /// App.Config設定値取得
    /// </summary>
    public class AppSettingsProvider : IAppSettingsProvider
    {
        public string GetString(string key)
        {
            return (string)Properties.Settings.Default[key];
        }

        public int[] GetIntArray(string key)
        {
            return Properties.Settings.Default[key] as int[] ?? null;
        }
    }
}
