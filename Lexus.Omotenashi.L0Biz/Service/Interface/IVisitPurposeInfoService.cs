using Lexus.Omotenashi.L0Biz.Models.VehicleWash;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// 来店目的情報操作サービスのインターフェース
    /// </summary>
    public interface IVisitPurposeInfoService
    {
        /// <summary>
        /// 洗車予約情報の更新関数
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="ddRaiten">来店年月日(YYYYMMDD)</param>
        /// <param name="washWaitInfo">洗車待ち時間情報</param>
        /// <returns></returns>
        int UpdateCarWashReservInfo(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string ddRaiten,
            WashWaitInfo washWaitInfo);
    }
}
