using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// IC9L30909_エリア情報一覧取得IFのデータアクセスInterface
    /// </summary>
    public interface IIC9L30909Repository
    {
        /// <summary>
        /// 洗車拭上実績登録
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vehicleCd">車両ID</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="statusCd">ステータスコード</param>
        /// <returns>エリア情報</returns>
        int UpdateCarWashWipeUp(string kaisyaCd, string tenpoCd, string vehicleCd, string notifyVisitCd, string statusCd);
    }
}
