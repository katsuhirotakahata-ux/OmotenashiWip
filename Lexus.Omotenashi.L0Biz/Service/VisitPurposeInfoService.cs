using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 来店目的情報操作サービス
    /// </summary>
    public class VisitPurposeInfoService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitPurposeInfoService
    {
        #region コンストラクタ
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public VisitPurposeInfoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 公開関数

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
        public int UpdateCarWashReservInfo(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string ddRaiten, WashWaitInfo washWaitInfo)
        {



            return 0;
        }




        #endregion

        #region 非公開関数



        #endregion
    }
}
