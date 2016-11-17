using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30304Repository
    {
        /// <summary>
        /// 呈茶マスタ取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>選択可能な飲物リスト</returns>
        DataTable GetTeicyaMaster(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// お客様情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaotutiCds">顔通知IDの集合</param>
        /// <returns>お客様情報</returns>
        DataTable GetCustomerData(string kaisyaCd, string tenpoCd, int rttCd);

        /// <summary>
        /// 店内エリア内のテーブルNoの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>テーブルNo</returns>
        DataTable GetTableNo(string kaisyaCd, string tenpoCd, string tAreaCd);
    }
}
