using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// LTCフラグ更新
    /// </summary>
    class BC9L09913Service : BaseService<L0ServiceContext, L0DbAccessContext>, IBC9L09913Service
    {

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public BC9L09913Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// LTCフラグ更新
        /// </summary>
        public void UpdateLtc()
        {
            //LTCフラグを0で更新する
            this.DbContext.BC9L09913.UpdateNoLtcCustomer();
            //LTCフラグを1で更新する
            this.DbContext.BC9L09913.UpdateLtcCustomer();
        }

        /// <summary>
        /// LTCフラグを取得
        /// </summary>
        /// <returns>LTCフラグ</returns>
        public string GetLtcFlg()
        {
            // LTCフラグを取得
            return this.DbContext.BC9L09913.GetLtcFlg();
        }
    }
}
