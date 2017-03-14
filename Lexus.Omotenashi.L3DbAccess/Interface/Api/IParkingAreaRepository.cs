using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Transaction;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Api
{
    public interface IParkingAreaRepository
    {
        /// <summary>
        /// 駐車場エリア登録(車両、駐車場情報取得)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="nextPAreaCd">移動先駐車エリアコード</param>
        /// <returns>駐車エリア登録DTOのリスト</returns>
        AC9L30401_DTO GetVehicleInfo(string kaisyaCd, decimal vclCd, string nextPAreaCd);

        /// <summary>
        /// 駐車場エリア登録(車両ステータス更新)
        /// </summary>
        /// <param name="dto">車両ステータスDTO</param>
        /// <param name="currentSttsWork">変更前作業ステータス</param>
        /// <param name="purpose">受付時来店目的コード</param>
        /// <param name="smbKb">SMB関連区分</param>
        /// <param name="KbParea">現在の駐車場区分</param>
        /// <param name="nextPAreaKb">移動先駐車場区分</param>
        /// <returns>更新件数</returns>
        int UpdatePargkingArea(VehicleStatusT_DTO dto, string currentSttsWork, string purpose, string smbKb, string KbParea, string nextPAreaKb);

        /// <summary>
        /// 車両移動履歴テーブルにカラム挿入
        /// </summary>
        /// <param name="dto">車両移動履歴DTO</param>
        void InsertParkingMoveHistory(VehicleMoveHistoryT_DTO dto);

        /// <summary>
        /// 回送指示履歴テーブルにカラム挿入
        /// </summary>
        /// <param name="dto">回送指示履歴DTO</param>
        void InsertKaisoMoveHistory(KaisoHistoryT_DTO dto);
    }
}