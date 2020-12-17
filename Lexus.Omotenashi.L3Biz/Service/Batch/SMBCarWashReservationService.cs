using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Interface.Api;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using FL_VEWASH = Lexus.Omotenashi.Common.Constant.L0Constant.TVWL026MConst.FL_VEWASH;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISMBCarWashReservationService _SMBCarWashReservation = null;
        public ISMBCarWashReservationService SMBCarWashReservation
        {
            get { return _SMBCarWashReservation ?? (_SMBCarWashReservation = BizProxy<ISMBCarWashReservationService>.Create(new SMBCarWashReservationService(this))); }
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
            m_UpdateYoyakuIdCnt = 0;
            m_L0ServiceContext = new L0ServiceContext(FUNC_ID, ServiceContext);
        }
        #endregion

        #region 変数

        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "MC9L30901";

        private string m_CdKaisya;
        private string m_CdTenpo;

        private L0ServiceContext m_L0ServiceContext;
        private string m_WashManageKbn = "";

        /// <summary>
        /// 更新有り来店通知IDリスト
        /// </summary>
        private List<string> m_UpdateRttList;

        // 不具合-098 2020/12/14 mod start
        /// <summary>
        /// 更新有り予約ID件数
        /// </summary>
        private int m_UpdateYoyakuIdCnt;
        // 不具合-098 2020/12/14 mod end
        #endregion

        #region メソッド
        private DateTime GetWashCompDate(string cdKaisya, string cdTenpo, string CdNyusyuko, string ddSgyoEd, string tmSgyoEd, string ddHyotei, string TmHkyoi, string KbSensha) 
        {
            DateTime washCompDt = new DateTime();

            // 待ち判定
            if (CdNyusyuko == L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO_MACHI)
            {   // 待ちの場合
                // おもてなし-1300 mod start
                //washCompDt = DateTime.Parse(ddSgyoEd.Insert(4, "/").Insert(7, "/") + " " + tmSgyoEd.Insert(2, ":"));
                // 洗車区分がエンジニア洗車の場合
                if (KbSensha == L3Constant.DB_L1.KB_SENSHA.SENSHA_ENGINEER) 
                {
                    washCompDt = DateTime.Parse(ddSgyoEd.Insert(4, "/").Insert(7, "/") + " " + tmSgyoEd.Insert(2, ":"));
                }
                // 洗車区分がエンジニア洗車以外の場合
                else
                {
                    washCompDt = DateTime.Parse(ddHyotei.Insert(4, "/").Insert(7, "/") + " " + TmHkyoi.Insert(2, ":"));
                }
                // おもてなし-1300 mod end
            }
            else 
            {   // 預り作業の場合
                //設定値マスタから「外出時のN分前着工時間」を取得する
                var context = new L0ServiceContext(FUNC_ID, ServiceContext);
                SettingMasterModel setting = context.SettingMaster.GetSettingMaster(cdKaisya, cdTenpo, L3Constant.L03, L3Constant.CD_SETTING.BEFORE_SAGYO_START_TIME_SMB);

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
        /// クラス内共通データの作成
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public void SetCommonKeyData(string CdKaisya, string CdTenpo)
        {
            // 会社コード
            m_CdKaisya = CdKaisya;

            // 店舗コード
            m_CdTenpo = CdTenpo;

            SettingMasterModel SettingData;

            // 洗車管理有無区分
            SettingData = m_L0ServiceContext.SettingMaster.GetSettingMaster(m_CdKaisya, m_CdTenpo, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);
            if (null != SettingData)
            {
                m_WashManageKbn = SettingData.SettingValue;
            }
        }

        /// <summary>
        /// 洗車管理区分
        /// </summary>
        /// <returns></returns>
        public string GetWashManageKbn() 
        {
            return m_WashManageKbn;
        }


        /// <summary>
        /// 洗車予約削除対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<MC9L30901Model> GetCancelCarWashReserv(string kaisyaCd, string tenpoCd)
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);
            List<MC9L30901Model> delCarWashReservModel = null;

            // 来店予定TBLと洗車リストTBLを比較し、予約取消されたデータを削除する
            List<MC9L30901DTO> delCarWashReservDTO = DbContext.SMBCarWashReservation.SelectRemoveReserv(kaisyaCd, tenpoCd);
            if (delCarWashReservDTO != null)
            {

                delCarWashReservModel = new List<MC9L30901Model>();

                // 変換
                DbUtil.SetDTOListValueFromDTOList<MC9L30901Model, MC9L30901DTO>(delCarWashReservModel, delCarWashReservDTO);
            }

            return delCarWashReservModel;
        }

        /// <summary>
        /// 洗車予約削除処理
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public void CancelCarWashReserv(MC9L30901Model info) 
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);

            Log.Info(string.Format("** SetReservWashCancelSMB ** CdKaisya={0} CdTenpo={1} CdVcl={2} CdYoyaku={3}",
                                    info.CdKaisya, info.CdTenpo, info.CdVcl, info.CdYoyaku));

            // 洗車予約のキャンセルを行う
            context.VehicleWash.SetReservWashCancelSMB(info.CdKaisya, info.CdTenpo, info.CdVcl, info.CdYoyaku);
        }

        /// <summary>
        /// 実績ステータス更新対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<MC9L30901ModelJiseki> GetUpdateCdJisekiStatus(string kaisyaCd, string tenpoCd)
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);
            List<MC9L30901ModelJiseki> changeJisekiStModel = null;

            // 来店予定TBLと洗車リストTBLを比較し、実績ステータスが変更されたデータを取得する
            List<MC9L30901DTOJiseki> changeJisekiStDTO = DbContext.SMBCarWashReservation.SelectChangeJisekiSt(kaisyaCd, tenpoCd);
            if (changeJisekiStDTO != null)
            {
                changeJisekiStModel = new List<MC9L30901ModelJiseki>();

                // 変換
                DbUtil.SetDTOListValueFromDTOList<MC9L30901ModelJiseki, MC9L30901DTOJiseki>(changeJisekiStModel, changeJisekiStDTO);
            }

            return changeJisekiStModel;
        }

        /// <summary>
        /// 実績ステータス更新処理
        /// </summary>
        /// <param name="info">作業実績ステータス情報</param>
        /// <returns></returns>
        public void UpdateCdJisekiStatus(MC9L30901ModelJiseki info, string washmanagekbn)
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);
            bool disabledTimeflag = false;

            // 実績でサブエリアから上位テーブルに移動した車両は洗車実績を初期化する
            if (info.FlVeWashPrev == FL_VEWASH.OFF && info.FlVeWash == FL_VEWASH.ON)
            {
                Log.Info(string.Format("** ClearWorkActualWash ** CdKaisya={0} CdTenpo={1} ddWashPlan={2} noWash={3}",
                                        info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash));

                context.VehicleWash.ClearWorkActualWash(info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash);
            }

            // 作業ステータスが変更され、作業完了日時、引渡予定日時が変更されていない時
            if ((info.DdSgyoEdWash == info.DdSgyoEdYoyaku && info.TmSgyoEdWash == info.TmSgyoEdYoyaku) &&
                (info.DdHyoteiWash == info.DdHyoteiYoyaku && info.TmHyoteiWash == info.TmHyoteiYoyaku))
            {
                Log.Info(string.Format("** UpdateJisekiSt ** CdKaisya={0} CdTenpo={1} ddWashPlan={2} noWash={3} CdJisekiSt={4}",
                                        info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash, info.CdJisekiSt));

                // 入出庫区分が入庫預り かつ 洗車管理有無区分がセルフ洗車の場合、削除指定日時を洗車計画日+0時0分0秒で更新するフラグを立てる
                if ((L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO_AZUKARI == info.CdNyushukko) &&
                    (L0Constant.TVWL003MConst.L0.WashManageKbn.SELF == washmanagekbn))
                {
                    disabledTimeflag = true;
                }

                // 実績ステータスを更新する
                DbContext.SMBCarWashReservation.UpdateJisekiSt(info.CdKaisya, info.CdTenpo, info.ddWashPlan, info.noWash, info.CdJisekiSt, disabledTimeflag);
            }
        }

        /// <summary>
        /// 洗車予約作成対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<MC9L30901Model> GetMakeCarWashReserv(string kaisyaCd, string tenpoCd)
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);
            List<MC9L30901Model> makeCarWashReservModel = null;

            // 来店予定TBLと洗車リストTBLを比較し、追加・更新されたデータを更新する
            List<MC9L30901DTO> makeCarWashReservDTO = DbContext.SMBCarWashReservation.SelectCarWashResev(kaisyaCd, tenpoCd);
            if (makeCarWashReservDTO != null)
            {
                makeCarWashReservModel = new List<MC9L30901Model>();

                // 変換
                DbUtil.SetDTOListValueFromDTOList<MC9L30901Model, MC9L30901DTO>(makeCarWashReservModel, makeCarWashReservDTO);
            }

            return makeCarWashReservModel;
        }

        /// <summary>
        /// 洗車予約作成処理
        /// </summary>
        /// <param name="info">作業実績ステータス情報</param>
        /// <returns></returns>
        public void MakeCarWashReserv(CommonKey ck, MC9L30901Model info)
        {
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);

            DateTime dtWashComp = new DateTime();

            // 洗車完了予定日時取得
            // おもてなし-1300 mod start
            //dtWashComp = this.GetWashCompDate(ck.KaisyaCd, ck.TenpoCd, info.CdNyusyuko, info.DdSgyoEd, info.TmSgyoEd, info.DdHyotei, info.TmHkyoi);
            dtWashComp = this.GetWashCompDate(ck.KaisyaCd, ck.TenpoCd, info.CdNyusyuko, info.DdSgyoEd, info.TmSgyoEd, info.DdHyotei, info.TmHkyoi, info.KbSensha);
            // おもてなし-1300 mod end

            // おもてなし-1300 add start
            // 対象が洗車なしの場合削除日時を設定する
            if (info.KbSensha == L3Constant.DB_L1.KB_SENSHA.SENSHA_NONE)
            {
                info.DtDisable = DateTime.Now;
            }
            else
            {
                info.DtDisable = null;
            }
            // おもてなし-1300 add end

            Log.Info(string.Format(@"** SetReservWashSMB ** CdKaisya={0} CdTenpo={1} CdYoyaku={2} CdVcl={3} CdRtt={4}
                                        dtWashComp={5} DdSgyoEd={6} TmSgyoEd={7} DdHyotei={8} TmHkyoi={9} CdJisekiSt={10}",
                                        info.CdKaisya, info.CdTenpo, info.CdYoyaku, info.CdVcl, info.CdRtt,
                                        dtWashComp, info.DdSgyoEd, info.TmSgyoEd, info.DdHyotei, info.TmHkyoi, info.CdJisekiSt));

            // 洗車予約作成を行う
            //おもてなし-1232 引数：洗車キャンセル情報追加
            // おもてなし-1300 mod start
            //context.VehicleWash.SetReservWashSMB(info.CdKaisya, info.CdTenpo, info.CdYoyaku, info.CdVcl, info.CdRtt,
            //                                        dtWashComp, info.DdSgyoEd, info.TmSgyoEd, info.DdHyotei, info.TmHkyoi,
            //                                        info.CdJisekiSt, info.DtDisable, info.FlRestore);
            context.VehicleWash.SetReservWashSMB(info.CdKaisya, info.CdTenpo, info.CdYoyaku, info.CdVcl, info.CdRtt,
                                        dtWashComp, info.DdSgyoEd, info.TmSgyoEd, info.DdHyotei, info.TmHkyoi,
                                        info.CdJisekiSt, info.DtDisable, info.FlRestore, info.KbSensha);
            // おもてなし-1300 mod end
            // 更新された洗車予約リストに追加する
            if (info.CdRtt.HasValue)
                m_UpdateRttList.Add(info.CdRtt.ToString());

            // 不具合-098 2020/12/14 mod start
            // 更新された洗車予約リストに追加する
            if (!info.CdYoyaku.Equals(null))
                m_UpdateYoyakuIdCnt++;
            // 不具合-098 2020/12/14 mod end

        }


        /// <summary>
        /// 更新有り来店通知IDリスト 取得関数
        /// </summary>
        public List<string> GetUpdateCdRttList()
        {
            return m_UpdateRttList;
        }


        // 不具合-098 2020/12/14 mod start
        /// <summary>
        /// 更新有り予約ID件数 取得関数
        /// </summary>
        public int GetUpdateYoyakuIdCnt()
        {
            return m_UpdateYoyakuIdCnt;
        }
        // 不具合-098 2020/12/14 mod end

        #endregion メソッド
    }

}
