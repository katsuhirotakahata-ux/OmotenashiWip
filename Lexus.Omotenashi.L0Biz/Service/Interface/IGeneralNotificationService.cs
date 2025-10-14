using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface IGeneralNotificationService
    {      
        int Notify(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters = null);

        /// <summary>
        /// 重要メモ情報を直列化します。
        /// </summary>
        /// <param name="list">リスト</param>
        /// <returns>直列化したテキスト</returns>
        string ToParameterValue(List<ZyuyoMemoModel> list);
    }
}
