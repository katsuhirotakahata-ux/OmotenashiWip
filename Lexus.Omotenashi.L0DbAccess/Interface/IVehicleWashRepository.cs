using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IVehicleWashRepository
    {
        /// <summary>
        /// 予約IDを採番する
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        int GetMaxWashNoAssign(string kaisyaCd, string tenpoCd, string ddWashPlan);

        /// <summary>
        /// 予約を登録する
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        int SetReserv(TVWL315T_DTO data);

        /// <summary>
        /// 予約をキャンセルする
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        int UpdateReservCancel(string kaisyaCd, string tenpoCd, VehicleWashRepository.ResevCancelDiv div, string washPlan, int? no_wash, decimal? cdYoyaku, decimal? rttId);

    }
}
