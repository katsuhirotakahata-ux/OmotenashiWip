using System.Data;
using Lexus.Omotenashi.L3DbAccess.DTO;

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

        /// <summary>
        /// 動作選択画面: 車両情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <returns></returns>
        SC9L30406_DTO GetVehicleInfo(string kaisyaCd, decimal vclCd);

        /// <summary>
        /// 動作選択画面: 駐車場名称(PC表示名称)取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="pAreaCd">駐車エリアコード</param>
        /// <returns></returns>
        string GetPanamep(string kaisyaCd, string tenpoCd, string pAreaCd);
    }
}
