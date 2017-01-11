using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Transaction;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Api
{
    public interface IVehicleDeliveryRepository
    {
        /// <summary>
        /// 納車登録
        /// </summary>
        /// <param name="dto">車両ステータスDTO</param>
        /// <returns>更新件数</returns>
        int SetNosya(VehicleStatusT_DTO dto);

        /// <summary>
        /// 納車取消
        /// </summary>
        /// <param name="dto">車両ステータスDTO</param>
        /// <returns>更新件数</returns>
        int SetCancelNosya(VehicleStatusT_DTO dto);

         /// <summary>
        /// 車両移動履歴へのレコード追加
        /// </summary>
        /// <param name="dto">車両移動履歴DTO</param>
        void InsertVehicleMoveHistory(VehicleMoveHistoryT_DTO dto);

        /// <summary>
        /// 車両情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <returns>車両ステータスDTO</returns>
        VehicleStatusT_DTO GetVehicleInfo(string kaisyaCd, decimal vclCd);
    }
}
