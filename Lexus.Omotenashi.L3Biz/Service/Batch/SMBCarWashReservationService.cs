using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L3Biz.Interface.Api;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using FL_VEWASH = Lexus.Omotenashi.Common.Constant.L0Constant.TVWL026MConst.FL_VEWASH;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISMBCarWashReservationService _SMBCarWashReservation = null;
        public ISMBCarWashReservationService SMBCarWashReservation
        {
            get { return _SMBCarWashReservation ?? (_SMBCarWashReservation = new SMBCarWashReservationService(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class SMBCarWashReservationService : BaseService<L3ServiceContext, L3DbAccessContext>, ISMBCarWashReservationService
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SMBCarWashReservationService(L3ServiceContext context)
            : base(context)
        {
            m_UpdateRttList = new List<string>();
        }
        #endregion

        #region 変数

        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "MC9L30901";


        /// <summary>
        /// 更新有り来店通知IDリスト
        /// </summary>
        private List<string> m_UpdateRttList;

#if false
        /// <summary>
        /// 項目コード：会社コード
        /// </summary>
        private const string KAISYA_CD_CODE = "001";

        /// <summary>
        /// 項目コード：店舗コード
        /// </summary>
        private const string TENPO_CD_CODE = "002";

        /// <summary>
        /// 項目コード：洗車計画日
        /// </summary>
        private const string WASHPLAN_DD_CODE = "003";

        /// <summary>
        /// 項目コード：洗車No
        /// </summary>
        private const string WASH_NO_CODE = "004";

        /// <summary>
        /// 項目コード：予約ID
        /// </summary>
        private const string YOYAKU_CD_CODE = "005";

        /// <summary>
        /// 項目コード：来店通知ID
        /// </summary>
        private const string RTT_CD_CODE = "006";

        /// <summary>
        /// 項目サイズ：会社コード
        /// </summary>
        private const int KAISYA_CD_SIZE = 2;

        /// <summary>
        /// 項目サイズ：店舗コード
        /// </summary>
        private const int TENPO_CD_SIZE = 3;

        /// <summary>
        /// 項目サイズ：洗車計画日
        /// </summary>
        private const int WASHPLAN_DD_SIZE = 8;

        /// <summary>
        /// 項目サイズ：洗車No
        /// </summary>
        private const int WASH_NO_SIZE = 4;

        /// <summary>
        /// 項目サイズ：予約ID
        /// </summary>
        private const int YOYAKU_CD_SIZE = 10;

        /// <summary>
        /// 項目サイズ：来店通知ID
        /// </summary>
        private const int RTT_CD_SIZE = 10;

        /// <summary>
        /// デフォルトの年月日
        /// </summary>
        private const string DEFAULT_DD = "20000101";

        /// <summary>
        /// デフォルトの数値
        /// </summary>
        private const string DEFAULT_NO = "0";
#endif
        #endregion

        #region メソッド

        private DateTime GetWashCompDate(string CdNyusyuko, string ddSgyoEd, string tmSgyoEd, string ddHyotei, string TmHkyoi) 
        {
            DateTime washCompDt = new DateTime();

            // 待ち判定
            if (CdNyusyuko == "10")
            {   // 待ちの場合
                washCompDt = DateTime.Parse(ddSgyoEd.Insert(4, "/").Insert(7, "/") + " " + tmSgyoEd.Insert(2, ":"));
            }
            else 
            {   // 預り作業の場合
                // 作業完了予定日時を洗車完了予定日時に設定する
                washCompDt = DateTime.Parse(ddHyotei.Insert(4, "/").Insert(7, "/") + " " + TmHkyoi.Insert(2, ":")).AddMinutes(-45);
            }
            
            return washCompDt;        
        }

        /// <summary>
        /// SMB洗車予約更新メイン関数
        /// </summary>
        public void SMBCarWashReserv(string kaisyaCd, string tenpoCd) 
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);

            // 来店予定TBLと洗車リストTBLを比較し、予約取消されたデータを削除する
            List<MC9L30901DTO> delCarWashReserv = DbContext.SMBCarWashReservation.SelectRemoveReserv(kaisyaCd, tenpoCd);
            if (delCarWashReserv != null)
            {
                // 更新件数分洗車予約作成処理を行う
                foreach (MC9L30901DTO info in delCarWashReserv)
                {
                    // 洗車予約のキャンセルを行う
                    context.VehicleWash.SetReservWashCancelSMB(info.CdKaisya, info.CdTenpo, info.CdVcl, info.CdYoyaku);
                    Log.Info(string.Format("** SetReservWashCancelSMB ** CdKaisya={0} CdTenpo={1} CdVcl={2} CdYoyaku={3}", 
                                            info.CdKaisya, info.CdTenpo, info.CdVcl, info.CdYoyaku));
                }
            }

            // 来店予定TBLと洗車リストTBLを比較し、実績ステータスが変更されたデータを取得する
            List<MC9L30901DTO> changeJisekiSt = DbContext.SMBCarWashReservation.SelectChangeJisekiSt(kaisyaCd, tenpoCd);
            if (changeJisekiSt != null)
            {
                // 更新件数分洗車予約作成処理を行う
                foreach (MC9L30901DTO info in changeJisekiSt)
                {
                    // 実績でサブエリアから上位テーブルに移動した車両は洗車実績を初期化する
                    if (info.FlVeWashPrev == FL_VEWASH.OFF && info.FlVeWash == FL_VEWASH.ON)
                    {
                        context.VehicleWash.ClearWorkActualWash(info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash);
                        Log.Info(string.Format("** ClearWorkActualWash ** CdKaisya={0} CdTenpo={1} ddWashPlan={2} noWash={3}",
                                                info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash));

                    }

                    // 実績ステータスを更新する
                    DbContext.SMBCarWashReservation.UpdateJisekiSt(info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash, info.CdJisekiSt);
                    Log.Info(string.Format("** UpdateJisekiSt ** CdKaisya={0} CdTenpo={1} ddWashPlan={2} noWash={3} CdJisekiSt={4}",
                                            info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash, info.CdJisekiSt));
                }
            }

            // 来店予定TBLと洗車リストTBLを比較し、追加・更新されたデータを更新する
            List<MC9L30901DTO> carWashReserv = DbContext.SMBCarWashReservation.SelectCarWashResev(kaisyaCd, tenpoCd);
            if (carWashReserv != null)
            {
                DateTime dtWashComp = new DateTime();

                // 更新件数分洗車予約作成処理を行う
                foreach (MC9L30901DTO info in carWashReserv)
                {
                    // 洗車完了予定日時取得
                    dtWashComp = this.GetWashCompDate(info.CdNyusyuko, info.DdSgyoEd, info.TmSgyoEd, info.DdHyotei, info.TmHkyoi);

                    // 洗車予約作成を行う
                    context.VehicleWash.SetReservWashSMB(info.CdKaisya, info.CdTenpo, info.CdYoyaku, info.CdVcl, info.CdRtt,
                                                         dtWashComp, info.DdSgyoEd, info.TmSgyoEd, info.DdHyotei, info.TmHkyoi,
                                                         info.CdJisekiSt);
                    Log.Info(string.Format(@"** SetReservWashSMB ** CdKaisya={0} CdTenpo={1} CdYoyaku={2} CdVcl={3} CdRtt={4}
                                                dtWashComp={5} DdSgyoEd={6} TmSgyoEd={7} DdHyotei={8} TmHkyoi={9} CdJisekiSt={10}",
                                                info.CdKaisya, info.CdTenpo, info.CdYoyaku, info.CdVcl, info.CdRtt,
                                                dtWashComp, info.DdSgyoEd, info.TmSgyoEd, info.DdHyotei, info.TmHkyoi, info.CdJisekiSt));

                    // 更新された洗車予約リストに追加する
                    m_UpdateRttList.Add(info.CdRtt.ToString());
                }
            }
            
            return ;
        }

        /// <summary>
        /// 更新有り来店通知IDリスト 取得関数
        /// </summary>
        public List<string> GetUpdateCdRttList()
        {
            return m_UpdateRttList;
        }

        #endregion メソッド
    }

}
