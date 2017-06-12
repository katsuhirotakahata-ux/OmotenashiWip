using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L3Biz.Interface.Api;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.Common.Constant;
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

        private string m_CdKaisya;
        private string m_CdTenpo;

        /// <summary>
        /// 更新有り来店通知IDリスト
        /// </summary>
        private List<string> m_UpdateRttList;
        #endregion

        #region メソッド

        private DateTime GetWashCompDate(string CdNyusyuko, string ddSgyoEd, string tmSgyoEd, string ddHyotei, string TmHkyoi) 
        {
            DateTime washCompDt = new DateTime();

            // 待ち判定
            if (CdNyusyuko == L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO_MACHI)
            {   // 待ちの場合
                washCompDt = DateTime.Parse(ddSgyoEd.Insert(4, "/").Insert(7, "/") + " " + tmSgyoEd.Insert(2, ":"));
            }
            else 
            {   // 預り作業の場合
                //設定値マスタから「外出時のN分前着工時間」を取得する
                var context = new L0ServiceContext(FUNC_ID, ServiceContext);
                SettingMasterModel setting = context.SettingMaster.GetSettingMaster(m_CdKaisya, m_CdTenpo, L3Constant.L03, L3Constant.CD_SETTING.BEFORE_SAGYO_START_TIME_SMB);

                //取得設定値チェック
                int beforeTime;
                if (setting == null)
                {
                    throw new InvalidOperationException("InvalidOperation Err (MC9L30901  SettingMaster)");
                }
                if (string.IsNullOrEmpty(setting.SettingValue) || string.IsNullOrWhiteSpace(setting.SettingValue) || !int.TryParse(setting.SettingValue, out beforeTime))
                {
                    throw new InvalidOperationException("InvalidOperation Err (MC9L30901  SettingMaster setting.SettingValue)");
                }

                washCompDt = DateTime.Parse(ddHyotei.Insert(4, "/").Insert(7, "/") + " " + TmHkyoi.Insert(2, ":")).AddMinutes(-1 * beforeTime);

            }
            
            return washCompDt;        
        }

        /// <summary>
        /// SMB洗車予約更新メイン関数
        /// </summary>
        public void SMBCarWashReserv(string kaisyaCd, string tenpoCd) 
        {
            m_CdKaisya = kaisyaCd;
            m_CdTenpo = tenpoCd;

            // 洗車予約をキャンセルする
            CancelCarWashReserv();

            // 洗車予約の実績ステータスを更新する
            UpdateCdJisekiStatus();

            // 洗車予約を作成する
            MakeCarWashReserv();

            return ;
        }

        /// <summary>
        /// 洗車予約キャンセル処理
        /// </summary>
        private void CancelCarWashReserv() 
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);

            // 来店予定TBLと洗車リストTBLを比較し、予約取消されたデータを削除する
            List<MC9L30901DTO> delCarWashReserv = DbContext.SMBCarWashReservation.SelectRemoveReserv(m_CdKaisya, m_CdTenpo);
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
        }

        /// <summary>
        /// 実績ステータス更新処理
        /// </summary>
        private void UpdateCdJisekiStatus()
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);

            // 来店予定TBLと洗車リストTBLを比較し、実績ステータスが変更されたデータを取得する
            List<MC9L30901DTOJiseki> changeJisekiSt = DbContext.SMBCarWashReservation.SelectChangeJisekiSt(m_CdKaisya, m_CdTenpo);
            if (changeJisekiSt != null)
            {
                // 更新件数分洗車予約作成処理を行う
                foreach (MC9L30901DTOJiseki info in changeJisekiSt)
                {
                    // 実績でサブエリアから上位テーブルに移動した車両は洗車実績を初期化する
                    if (info.FlVeWashPrev == FL_VEWASH.OFF && info.FlVeWash == FL_VEWASH.ON)
                    {
                        context.VehicleWash.ClearWorkActualWash(info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash);
                        Log.Info(string.Format("** ClearWorkActualWash ** CdKaisya={0} CdTenpo={1} ddWashPlan={2} noWash={3}",
                                                info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash));
                    }

                    // 作業ステータスが変更され、作業完了日時、引渡予定日時が変更されていない時
                    if ((info.DdSgyoEdWash == info.DdSgyoEdYoyaku && info.TmSgyoEdWash == info.TmSgyoEdYoyaku) &&
                        (info.DdHyoteiWash == info.DdHyoteiYoyaku && info.TmHyoteiWash == info.TmHyoteiYoyaku))
                    {
                        // 実績ステータスを更新する
                        DbContext.SMBCarWashReservation.UpdateJisekiSt(info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash, info.CdJisekiSt);
                        Log.Info(string.Format("** UpdateJisekiSt ** CdKaisya={0} CdTenpo={1} ddWashPlan={2} noWash={3} CdJisekiSt={4}",
                                                info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash, info.CdJisekiSt));
                    }
                }
            }
        }

        /// <summary>
        /// 洗車予約作成処理
        /// </summary>
        private void MakeCarWashReserv() 
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);

            // 来店予定TBLと洗車リストTBLを比較し、追加・更新されたデータを更新する
            List<MC9L30901DTO> carWashReserv = DbContext.SMBCarWashReservation.SelectCarWashResev(m_CdKaisya, m_CdTenpo);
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
                    if(info.CdRtt.HasValue)
                        m_UpdateRttList.Add(info.CdRtt.ToString());
                }
            }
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
