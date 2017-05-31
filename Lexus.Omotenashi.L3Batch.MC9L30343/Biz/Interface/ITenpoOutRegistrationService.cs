using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.MC9L30343Biz.Interface
{
    public interface ITenpoOutRegistrationService
    {
        /// <summary>
        /// 退店登録処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="execDateTime">処理日時</param>
        /// <param name="tenpoOutDateTime">退店日時</param>
        /// <returns>終了コード</returns>
        void Regist(string kaisyaCode, string tenpoCd, DateTime execDateTime, DateTime tenpoOutDateTime);
    }
}
