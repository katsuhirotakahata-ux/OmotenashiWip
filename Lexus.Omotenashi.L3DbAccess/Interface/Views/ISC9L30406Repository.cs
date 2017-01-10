using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    /// <summary>
    /// 動作選択リポジトリ
    /// </summary>
    public interface ISC9L30406Repository : IL3BaseRepository
    {
        /// <summary>
        /// 顧客・車両情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="prevParkingArea">移動元</param>
        /// <param name="nextParkingArea">移動先</param>
        /// <param name="tanmatuID">端末ID</param>
        /// <returns>取得レコード</returns>
        DataTable GetViewInfo(string cdKaisya, string cdTenpo, string cdRtt, string prevParkingArea, string nextParkingArea, string tanmatuID);
    }
}
