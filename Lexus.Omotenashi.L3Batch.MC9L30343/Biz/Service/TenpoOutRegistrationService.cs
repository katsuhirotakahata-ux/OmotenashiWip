using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.MC9L30343Biz.Interface;
using Lexus.Omotenashi.MC9L30343Biz.Service;
using Lexus.Omotenashi.MC9L30343DbAccess;

namespace Lexus.Omotenashi.MC9L30343Biz.Service
{
    #region サービスコンテキスト
    public partial class MC9L30343ServiceContext : BaseServiceContext
    {
        private ITenpoOutRegistrationService _TenpoOut = null;
        public ITenpoOutRegistrationService TenpoOut
        {
            get { return _TenpoOut ?? (_TenpoOut = new TenpoOutRegistrationService(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.MC9L30343Biz.Service
{
    public class TenpoOutRegistrationService : BaseService<MC9L30343ServiceContext, MC9L30343DbAccessContext>, ITenpoOutRegistrationService
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public TenpoOutRegistrationService(MC9L30343ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 変数

        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "MC9L30901";

        #endregion

        #region メソッド

        #region 公開メソッド
        /// <summary>
        /// 退店登録処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="execDateTime">処理日時</param>
        /// <param name="tenpoOutDateTime">退店日時</param>
        /// <returns>終了コード</returns>
        public void Regist(string kaisyaCd, string tenpoCd, DateTime execDateTime, DateTime tenpoOutDateTime)
        {
            Log.Trace("Regist start.");

            // 外出エリア以外に存在する未退店客データを取得する

            // 外出エリアのメインチップ以外のデータを取得する

            // 退店登録処理を行う
            int cnt = DbContext.TenpoOut.UpdateDtTaiten(kaisyaCd, tenpoCd, execDateTime, tenpoOutDateTime);
            Log.Info(string.Format("update count = :{0}", cnt));


            // 予約画面の退店ステータスを更新する

#if false
            // 予約ステータス変更API実行
            if (strchipKbn == L3Constant.DB.KB_RCHIP.PARENT)
            {
                // 予約画面用
                var l0context = new L0ServiceContext(ServiceContext.ProgramId, ServiceContext);

                (来店通知ID)
                l0context.ReservationsCustomer.Leave(registOutside.RttCd);
            }
#endif

            // 受付画面の退店ステータスを更新する
#if false
            // 来店画面用        (来店通知ID)
            l0context.NotifyVisitInfomationService.Leave(decimal.Parse(id), null, PgConst.UketsukeTaitenCalcel.TAITEN_CANCEL);
#endif

            Log.Trace("Regist end.");

            return ;
        }
        #endregion 公開メソッド

        #endregion メソッド
    }
}
