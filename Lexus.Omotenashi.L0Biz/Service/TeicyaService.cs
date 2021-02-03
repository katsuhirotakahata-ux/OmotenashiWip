using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Table;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0Biz.Service
{

    #region 引数

    /// <summary>
    /// 呈茶指示データクラス
    /// </summary>
    public class ServingInstructInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal rttCd { get; set; }

        /// <summary>
        /// チップNo(1～99)
        /// </summary>
        public decimal chipNo { get; set; }

        /// <summary>
        /// 呈茶指示区分(0:取り消し 1:登録　2:呈茶応対)
        /// </summary>
        public string instructKbn { get; set; }
    }

    /// <summary>
    /// 呈茶実績データクラス
    /// </summary>
    public class ServingResultInfo
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal RttCd { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal RchipNo { get; set; }

        /// <summary>
        /// お客様情報配列
        /// </summary>
        public CustomerTeicyaInfo[] CustomerTeicyaInfoArray { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string TAreaCd { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        public string TableNo { get; set; }
    }

    /// <summary>
    /// お客様呈茶情報
    /// </summary>
    public class CustomerTeicyaInfo
    {
        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CstmrCd { get; set; }

        /// <summary>
        /// 呈茶不要区分（1：不要、0：呈茶）
        /// </summary>
        public string HuyoKbn { get; set; }

        /// <summary>
        /// ドリンクID
        /// </summary>
        public string DrinkId { get; set; }

        /// <summary>
        /// ドリンクID2(呈茶2個目)
        /// </summary>
        public string DrinkId2 { get; set; }
    }

    /// <summary>
    /// 呈茶実績クラス
    /// </summary>
    public class TeicyaActual
    {
        /// <summary>
        /// 呈茶実績日時
        /// </summary>
        public string dtTeicyaActual { get; set; }

        /// <summary>
        /// 削除可能フラグ
        /// </summary>
        public string fgDelete { get; set; }

        /// <summary>
        /// 呈茶情報
        /// </summary>
        public List<TeicyaInfo> teicyaInfo { get; set; }
    }

    /// <summary>
    /// 呈茶情報クラス
    /// </summary>
    public class TeicyaInfo
    {
        /// <summary>
        /// ドリンク名称
        /// </summary>
        public string mjDrink;

        /// <summary>
        /// ドリンク名称2(呈茶2個目)
        /// </summary>
        public string mjDrink2;

        /// <summary>
        /// 続柄名称
        /// </summary>
        public string mjZokugara;

        /// <summary>
        /// 顧客ＩＤ
        /// </summary>
        public decimal cstmrId;
    }

    #endregion

    public class TeicyaService : BaseService<L0ServiceContext, L0DbAccessContext>, ITeicyaService
    {

        #region 定数
        public enum ErrCode
        {
            OK = 0,                            /* Errなし                    */
            DELETED = 5001                      /* 削除済み                 */
        }

        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }


        #endregion

        #region コンストラクタ
        public TeicyaService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {

        }
        #endregion

        #region メソッド

        #region 呈茶指示登録 メソッド
        /// <summary>
        /// 呈茶指示
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <returns></returns>
        public int SetSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo[] sevInfo, bool TeicyaHuyoClear = false)
        {
            int err = (int)ErrCode.OK;
            var watch = Stopwatch.StartNew();

            Log.Trace(string.Format("Set TeicyaSijiService Begin. kaisyaCd:{0}, tenpoCd:{1}"
                        , kaisyaCd, tenpoCd));

            // 必須項目チェック
            IsParameter(kaisyaCd, tenpoCd, sevInfo);

            // 現時刻取得
            DateTime now = DateTime.Now;

            //更新件数取得
            int count = sevInfo.Count<ServingInstructInfo>();

            // 更新+登録ループ開始
            for (int i = 0; i < count;i++ )
            {
                // 呈茶ステータス更新
                if (UpdateTeicyaSiji(kaisyaCd, tenpoCd, sevInfo[i], now) == 0)
                    //更新0件の場合はError
                    throw new ApplicationException("DB  Update Err (SC9L30310 UpdateTeicyaSiji " 
                                                        + " kaisyaCd:"            + kaisyaCd 
                                                        + " tenpoCd:"             + tenpoCd
                                                        + " sevinfo.rttCd:"       + sevInfo[i].rttCd.ToString()
                                                        + " sevinfo.chipNo:"      + sevInfo[i].chipNo.ToString()
                                                        + " sevinfo.instructKbn:" + sevInfo[i].instructKbn);

                // 呈茶指示履歴登録
                if (InsertTeicyaSiji(kaisyaCd, tenpoCd, sevInfo[i], now) == 0)
                    //登録0件の場合はError
                    throw new ApplicationException("DB  Insert Err (SC9L30310 InsertTeicyaSiji "
                                                        + " kaisyaCd:"            + kaisyaCd
                                                        + " tenpoCd:"             + tenpoCd
                                                        + " sevinfo.rttCd:"       + sevInfo[i].rttCd.ToString()
                                                        + " sevinfo.chipNo:"      + sevInfo[i].chipNo.ToString()
                                                        + " sevinfo.instructKbn:" + sevInfo[i].instructKbn);

                // 呈茶不要解除
                if (TeicyaHuyoClear == true) 
                {
                    if (this.DbContext.TeicyaRepository.UpdateTeicyaHuyoCancel(kaisyaCd, tenpoCd, sevInfo[i].rttCd, now) == 0)
                        //登録0件の場合はError
                        throw new ApplicationException("DB Insert Err (SC9L30310 UpdateTeicyaHuyoCancel "
                                                            + " kaisyaCd:" + kaisyaCd
                                                            + " tenpoCd:" + tenpoCd
                                                            + " sevinfo.rttCd:" + sevInfo[i].rttCd.ToString());
                }

            }

            Log.Trace(string.Format("Set TeicyaSijiService End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return err;
        }

        /// <summary>
        /// 呈茶指示Cancel
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="sevInfo">呈茶指示データクラス</param>
        /// <returns></returns>
        public int SetSijiCancel(string kaisyaCd, string tenpoCd, ServingInstructInfo[] sevInfo)
        {
            int err = (int)ErrCode.OK;
            var watch = Stopwatch.StartNew();

            Log.Trace(string.Format("Set TeicyaSijiCancelService Begin. kaisyaCd:{0}, tenpoCd:{1}"
                        , kaisyaCd, tenpoCd));

            // 必須項目チェック
            IsParameter(kaisyaCd, tenpoCd, sevInfo);

            // 現時刻取得
            DateTime now = DateTime.Now;

            //更新件数取得
            int count = sevInfo.Count<ServingInstructInfo>();

            // 更新+登録ループ開始
            for (int i = 0; i < count; i++)
            {
                // 呈茶ステータス更新
                if (UpdateTeicyaSiji(kaisyaCd, tenpoCd, sevInfo[i], sevInfo[i].instructKbn, now) == 0)
                    //更新0件の場合はError
                    throw new ApplicationException("DB  Update Err (SC9L30310 UpdateTeicyaSiji "
                                                        + " kaisyaCd:" + kaisyaCd
                                                        + " tenpoCd:" + tenpoCd
                                                        + " sevinfo.rttCd:" + sevInfo[i].rttCd.ToString()
                                                        + " sevinfo.chipNo:" + sevInfo[i].chipNo.ToString()
                                                        + " sevinfo.instructKbn:" + sevInfo[i].instructKbn);
            }

            Log.Trace(string.Format("Set TeicyaSijiCancelService End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return err;
        }

        /// <summary>
        /// 呈茶指示情報を更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        private int UpdateTeicyaSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo sevInfo, DateTime now)
        {
            // 呈茶指示区分
            string KbTeicyaSiji = (sevInfo.instructKbn == L3Constant.DB.KB_TSIJIOPR.REGIST) ? L3Constant.DB.KB_TSIJI.DOING :
                                  (sevInfo.instructKbn == L3Constant.DB.KB_TSIJIOPR.ANSWERED) ? L3Constant.DB.KB_TSIJI.CHECKED : L3Constant.DB.KB_TSIJI.NONE;

            int ret = this.DbContext.TeicyaRepository.UpdateTeicyaSiji(kaisyaCd, tenpoCd, sevInfo.rttCd, sevInfo.chipNo, KbTeicyaSiji, now);

            return ret;
        }

        /// <summary>
        /// 呈茶指示情報を更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <param name="KbTecyaSiji"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        private int UpdateTeicyaSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo sevInfo, string KbTeicyaSiji, DateTime now)
        {
            int ret = this.DbContext.TeicyaRepository.UpdateTeicyaSiji(kaisyaCd, tenpoCd, sevInfo.rttCd, sevInfo.chipNo, KbTeicyaSiji, now);
            return ret;
        }



        /// <summary>
        /// 呈茶指示履歴テーブルを追加する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sevInfo"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        private int InsertTeicyaSiji(string kaisyaCd, string tenpoCd, ServingInstructInfo sevInfo, DateTime now)
        {
            int ret = this.DbContext.TeicyaRepository.InsertTeicyaSiji(kaisyaCd, tenpoCd, sevInfo.rttCd, sevInfo.chipNo, sevInfo.instructKbn, now);

            return ret;
        }

        #endregion

        #region 呈茶実績登録 メソッド
        /// <summary>
        /// 呈茶実績登録
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        public int SetJisseki(CommonParameter cp, ServingResultInfo arg)
        {
            Log.Info(cp.TraceStart(MethodBase.GetCurrentMethod().Name));

            // 入力チェック
            IsServingResultInfo(cp, arg);

            // 設定値マスタの情報を取得
            Log.Trace(cp.TraceProgress("GetSettingMaster"));
            cp.GetSettingMaster(L3Constant.L03, this.ServiceContext);
            // 設定値マスタ: 次回呈茶予定までの間隔
            var nextTeicyaTime = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.NEXT_TEICYA_TIME);
            // 設定値マスタ: 時間経過による呈茶必要
            var isTeicyaTime = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.IS_TEICYA_TIME);

            // 設定値マスタ取得項目の確認ログ
            Log.Trace(string.Format("Setting Master Data isTeicya:'{0}' nextTeicya:'{1}'", isTeicyaTime, nextTeicyaTime));

            // ドリンクマスタを取得する
            List<TVWL303MModel> L303MModel = this.ServiceContext.TVWL303MService.GetTableAll(cp.cdKaisya, cp.cdTenpo);

            // 来店者_店内情報を更新する
            if (UpdateVisitorTenpoInfo(cp.cdKaisya, cp.cdTenpo, arg, nextTeicyaTime, isTeicyaTime) == 0)
            {
                throw new ApplicationException(
                    string.Format("DB  Update Err (AC9L30310 UpdateVisitorTenpoInfo kaisyaCd:'{0}' tenpoCd:'{1}' rttCd:'{2}' teicyaSijiKb:'{3}' nextTeicyaTime:'{4}' isTeicyaTime:'{5}'"
                                                                                  , cp.cdKaisya, cp.cdTenpo, arg.RttCd, L3Constant.DB.KB_TSIJI.NONE, nextTeicyaTime, isTeicyaTime));
            }

            // 呈茶実績履歴に登録するSEQを順序から取得
            Log.Trace(cp.TraceProgress("GetNextSeqNumber"));
            int nextSeq = DbContext.TeicyaRepository.GetNextSeq();
            Log.Trace(string.Format("Next Sequence: '{0}'", nextSeq));

            // 呈茶実績履歴に登録する店内エリアコードとテーブルNoを取得
            Log.Trace(cp.TraceProgress("GetVisitorTenpoAreaInfo"));
            TeicyaAreaDTO dto = DbContext.TeicyaRepository.GetVisitorTenpoAreaInfo(cp.cdKaisya, cp.cdTenpo, arg.RttCd, arg.RchipNo);
            string tAreaCd = dto.CdTarea;
            string tableNoCd = dto.CdTableNo;
            Log.Trace(string.Format("TAreaCd:'{0}' TableNoCd:'{1}'", tAreaCd, tableNoCd));

            // 実績履歴に登録する次回呈茶予定日時を取得する
            List<TeicyaJissekiDeleteDTO> jisseki = this.DbContext.TeicyaRepository.GetNextTeicya(cp.cdKaisya, cp.cdTenpo, arg.RttCd);

            // お客様情報配列の配列長だけ実行
            for (int i = 0; i < arg.CustomerTeicyaInfoArray.Length; i++)
            {
                // 来店者/同伴者ステータスを更新する
                if (UpdateVisitorStatus(cp.cdKaisya, cp.cdTenpo, arg, arg.CustomerTeicyaInfoArray[i]) == 0)
                {
                    throw new ApplicationException(
                        string.Format("DB  Update Err (AC9L30310 UpdateVisitorStatus kaisyaCd:'{0}' tenpoCd:'{1}' rttCd:'{2}' cstmrCd:'{3}' drinkCd:'{4}' drinkCd2:'{5}'"
                                         , cp.cdKaisya, cp.cdTenpo, arg.RttCd, arg.CustomerTeicyaInfoArray[i].CstmrCd, arg.CustomerTeicyaInfoArray[i].DrinkId, arg.CustomerTeicyaInfoArray[i].DrinkId2));
                }

                // 呈茶実績履歴を追加する
                Log.Trace(string.Format("CstmrCd:'{0}' DrinkId:'{1}' DrinkId2:'{2}' DtNTeicya:'{3}'", arg.CustomerTeicyaInfoArray[i].CstmrCd, arg.CustomerTeicyaInfoArray[i].DrinkId, arg.CustomerTeicyaInfoArray[i].DrinkId2, jisseki.ElementAt(0).DtNTeicya));
                InsertTeicyaActualHistory(cp.cdKaisya, cp.cdTenpo, arg, arg.CustomerTeicyaInfoArray[i], nextSeq, tAreaCd, tableNoCd, jisseki.ElementAt(0).DtNTeicya,
                    GetDrinkName(arg.CustomerTeicyaInfoArray[i].DrinkId, "PC", L303MModel),
                    GetDrinkName(arg.CustomerTeicyaInfoArray[i].DrinkId, "AW", L303MModel),
                    GetDrinkName(arg.CustomerTeicyaInfoArray[i].DrinkId2, "PC", L303MModel),
                    GetDrinkName(arg.CustomerTeicyaInfoArray[i].DrinkId2, "AW", L303MModel));
            }

            Log.Info(cp.TraceEnd());
            return (int)ErrCode.OK;
        }

        /// <summary>
        /// ドリンク名を取得する
        /// </summary>
        /// <returns></returns>
        private string GetDrinkName(string cdDrink, string type, List<TVWL303MModel> L303MModel) 
        {
            string drinkName = null;

            // ドリンク名を取得する
            List<TVWL303MModel> target = L303MModel.Where(o => o.cdDrink == cdDrink).ToList();
            if (target.Count > 0)
            {
                if (type == "PC")
                {
                    drinkName = target[0].mjDrinkPC;
                }
                else if (type == "AW")
                {
                    drinkName = target[0].mjDrinkAW;
                }
            }

            return drinkName;
        }

        /// <summary>
        /// 呈茶実績削除
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public int DeleteJisseki(CommonParameter cp, decimal rttCd)
        {
            Log.Info(cp.TraceStart(MethodBase.GetCurrentMethod().Name));

            // 入力チェック
            IsParameter310(cp.cdKaisya, cp.cdTenpo);

            // 呈茶実績履歴を取得する
            List<TeicyaJissekiDeleteDTO> jisseki = DbContext.TeicyaRepository.GetLatestTeicyaJisseki(cp.cdKaisya, cp.cdTenpo, rttCd);

            // 呈茶実績履歴がないか先頭レコードが削除されている場合はエラー5001
            if (jisseki.Count < 1 || jisseki.Where(s => s.CdSeq == jisseki.ElementAt(0).CdSeq && s.KbDelete == L3Constant.DB.KB_DELETE.DELETE).Count() > 0)
            {
                return (int)ErrCode.DELETED;
            }

            // 呈茶実績履歴を論理削除する
            decimal delSeq = jisseki.ElementAt(0).CdSeq;
            if (UpdateTeicyaActualHistoryDel(cp.cdKaisya, cp.cdTenpo, rttCd, delSeq) == 0)
            {
                throw new ApplicationException(
                    string.Format("DB  Update Err (AC9L30310 UpdateTeicyaActualHistoryDel kaisyaCd:'{0}' tenpoCd:'{1}' rttCd:'{2}' delSeq:'{3}'"
                                                                                  , cp.cdKaisya, cp.cdTenpo, rttCd, delSeq));
            }

            decimal noSeq = 0;
            DateTime? oldNextTeicya = null;
            foreach (TeicyaJissekiDeleteDTO data in jisseki)
            {
                // 今回削除したデータは対象外
                if (delSeq != data.CdSeq)
                {
                    // 論理削除されていない最初のデータの次回呈茶日時を使う
                    if (noSeq != data.CdSeq && data.KbDelete == L3Constant.DB.KB_DELETE.NO_DELETE)
                    {
                        noSeq = data.CdSeq;
                        oldNextTeicya = data.DtNTeicya;
                        break;
                    }
                }
            }

            // 来店者_店内情報を更新する
            if (UpdateVisitorTenpoInfoNextTeicya(cp.cdKaisya, cp.cdTenpo, rttCd, oldNextTeicya) == 0)
            {
                throw new ApplicationException(
                    string.Format("DB  Update Err (AC9L30310 UpdateVisitorTenpoInfoNextTeicya kaisyaCd:'{0}' tenpoCd:'{1}' rttCd:'{2}' oldNextTeicya:'{3}'"
                                                                                  , cp.cdKaisya, cp.cdTenpo, rttCd, oldNextTeicya));
            }
            
            // 論理削除した呈茶履歴の顧客IDの数だけ実行
            var deljisseki = jisseki.Where(s => s.CdSeq == delSeq);     // 削除対象の呈茶実績
            for (int i = 0; i < deljisseki.Count(); i++)
            {
                TeicyaJissekiDeleteDTO newjisseki = new TeicyaJissekiDeleteDTO();
                // 有効なレコードが無い場合
                if (noSeq == 0 || jisseki.Where(s => s.CdSeq == noSeq && s.CdCstmr == deljisseki.ElementAt(i).CdCstmr).Count() == 0)
                {
                    // nullで更新されるようにする
                    newjisseki = new TeicyaJissekiDeleteDTO();
                    newjisseki.CdCstmr = deljisseki.ElementAt(i).CdCstmr;
                }
                else
                {
                    newjisseki = (TeicyaJissekiDeleteDTO)jisseki.Where(s => s.CdSeq == noSeq && s.CdCstmr == deljisseki.ElementAt(i).CdCstmr).Single();      // 最新になる実績
                }
                // 来店者/同伴者ステータスを更新する
                if (UpdateVisitorStatus(cp.cdKaisya, cp.cdTenpo, rttCd, newjisseki) == 0)
                {
                    throw new ApplicationException(
                        string.Format("DB  Update Err (AC9L30310 UpdateVisitorStatus kaisyaCd:'{0}' tenpoCd:'{1}' rttCd:'{2}' cstmrCd:'{3}' drinkCd:'{4}' drinkCd2:'{5}'"
                                         , cp.cdKaisya, cp.cdTenpo, rttCd, newjisseki.CdCstmr, newjisseki.CdDrink, newjisseki.CdDrink2));
                }

            }

            Log.Info(cp.TraceEnd());
            return (int)ErrCode.OK;
        }
        /// <summary>
        /// 呈茶実績登録APIの入力チェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="sr">呈茶実績データクラス</param>
        private void IsServingResultInfo(CommonParameter cp, ServingResultInfo sr)
        {
            // 共通キークラス
            if (cp == null)
            {
                throw new ArgumentException("Argment Err (AC9L30310 CommonParameter)");
            }
            // 会社コード
            if (String.IsNullOrEmpty(cp.cdKaisya))
            {
                throw new ArgumentException("Argment Err (AC9L30310 kaisyaCd)");
            }
            // 店舗コード
            if (String.IsNullOrEmpty(cp.cdTenpo))
            {
                throw new ArgumentException("Argment Err (AC9L30310 tenpoCd)");
            }

            // 呈茶実績データクラス
            if (sr == null)
            {
                throw new ArgumentException("Argment Err (AC9L30310 ServingResultInfo)");
            }
            // お客様情報配列
            if (sr.CustomerTeicyaInfoArray == null)
            {
                throw new ArgumentException("Argment Err (AC9L30310 CustomerInfoArray)");
            }

            for (int i = 0; i < sr.CustomerTeicyaInfoArray.Length; i++)
            {
                // ドリンクID
                if (String.IsNullOrEmpty(sr.CustomerTeicyaInfoArray[i].DrinkId))
                {
                    throw new ArgumentException(string.Format("Argment Err (AC9L30310 DrinkId[{0}]:)", i));
                }
                // 呈茶不要区分
                if (String.IsNullOrEmpty(sr.CustomerTeicyaInfoArray[i].HuyoKbn))
                {
                    throw new ArgumentException(string.Format("Argment Err (AC9L30310 HuyoKbn[{0}]:)", i));
                }
            }
        }

        /// <summary>
        /// 来店者_店内情報を更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sr"></param>
        /// <param name="nextTeicyaTime"></param>
        /// <param name="isTeicyaTime"></param>
        /// <returns></returns>
        private int UpdateVisitorTenpoInfo(string kaisyaCd, string tenpoCd,
            ServingResultInfo sr, string nextTeicyaTime, string isTeicyaTime)
        {
            int ret = this.DbContext.TeicyaRepository.UpdateVisitorTenpoInfo(kaisyaCd, tenpoCd,
                sr.RttCd, sr.RchipNo, L3Constant.DB.KB_TSIJI.NONE, nextTeicyaTime, isTeicyaTime);

            return ret;
        }

        /// <summary>
        /// 来店者_店内情報を更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="nextTeicyaTime"></param>
        /// <returns></returns>
        private int UpdateVisitorTenpoInfoNextTeicya(string kaisyaCd, string tenpoCd, decimal RttCd, DateTime? nextTeicyaTime)
        {
            int ret = this.DbContext.TeicyaRepository.UpdateVisitorTenpoNextTeicya(kaisyaCd, tenpoCd, RttCd ,nextTeicyaTime);

            return ret;
        }

        /// <summary>
        /// 来店者/同伴者ステータスを更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sr"></param>
        /// <param name="ci"></param>
        /// <returns></returns>
        private int UpdateVisitorStatus(string kaisyaCd, string tenpoCd,
            ServingResultInfo sr, CustomerTeicyaInfo ci)
        {
            int ret = this.DbContext.TeicyaRepository.UpdateVisitorStatus(kaisyaCd, tenpoCd, sr.RttCd, ci.CstmrCd, ci.HuyoKbn, ci.DrinkId, ci.DrinkId2);
            if (ret == 0) 
            {
                ret = this.DbContext.TeicyaRepository.CreateVisitor(kaisyaCd, tenpoCd, sr.RttCd, ci.CstmrCd, ci.HuyoKbn, ci.DrinkId, ci.DrinkId2);
            }

            return ret;
        }

        /// <summary>
        /// 来店者/同伴者ステータスを更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sr"></param>
        /// <param name="ci"></param>
        /// <returns></returns>
        private int UpdateVisitorStatus(string kaisyaCd, string tenpoCd, decimal RttCd, TeicyaJissekiDeleteDTO jisseki)
        {
            string kbTHuyo = "";
            string flNothing =  (jisseki.CdDrink == null ? "1" : "0");
            int ret = 0;
            if (jisseki.CdDrink != null && jisseki.CdDrink == "00")
            {
                kbTHuyo = L3Constant.DB.KB_THUYO.UN_NECESSARY;
            }
            else
            {
                kbTHuyo = L3Constant.DB.KB_THUYO.NECESSARY;
            }
            if (flNothing == "1")
            {
                ret = this.DbContext.TeicyaRepository.UpdateVisitorStatusDel(kaisyaCd, tenpoCd, RttCd, jisseki.CdCstmr, kbTHuyo, jisseki.CdDrink, jisseki.CdDrink2, null);
            }
            else
            {
                ret = this.DbContext.TeicyaRepository.UpdateVisitorStatusDel(kaisyaCd, tenpoCd, RttCd, jisseki.CdCstmr, kbTHuyo, jisseki.CdDrink, jisseki.CdDrink2, jisseki.DtTeicya);
            }

            return ret;
        }

        /// <summary>
        /// 呈茶実績履歴テーブルを追加する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sr"></param>
        /// <param name="ci"></param>
        private void InsertTeicyaActualHistory(string kaisyaCd, string tenpoCd,
            ServingResultInfo sr, CustomerTeicyaInfo ci, int nextSeq, string tAreaCd, string tableNoCd, DateTime? nextTeicya
            , string drinkNamePC, string drinkNameAW, string drinkNamePC2, string drinkNameAW2)
        {
            int ret = this.DbContext.TeicyaRepository.InsertTeicyaActualHistory(kaisyaCd, tenpoCd,
                sr.RttCd, ci.CstmrCd, ci.DrinkId, drinkNamePC, drinkNameAW, tAreaCd, tableNoCd, nextSeq, sr.RchipNo, ci.DrinkId2, drinkNamePC2, drinkNameAW2, nextTeicya);
        }

        /// <summary>
        /// 呈茶実績履歴テーブルを論理削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sr"></param>
        /// <param name="ci"></param>
        private int UpdateTeicyaActualHistoryDel(string kaisyaCd, string tenpoCd, decimal rttId, decimal Seq)
        {
            int ret = this.DbContext.TeicyaRepository.UpdateTeicyaActualHistoryDel(kaisyaCd, tenpoCd, rttId, Seq);

            return ret;
        }

        /// <summary>
        /// 呈茶実績登録(変更前)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        public int SetJisseki(string kaisyaCd, string tenpoCd, ServingResultInfo arg)
        {
            return 0;
        }

        #endregion

        #region 呈茶実績情報取得　メソッド
        /// <summary>
        /// 呈茶実績情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="getCnt"></param>
        /// <returns></returns>
        public List<TeicyaActual> GetTeicyaActual(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo, int getCnt)
        {
            var watch = Stopwatch.StartNew();

            Log.Trace(string.Format("Set GetTeicyaActual Begin. kaisyaCd:'{0}', tenpoCd:'{1}', rttId:'{2}', chipNo:'{3}', getCnt:'{4}'"
                        , kaisyaCd, tenpoCd, rttId, chipNo, getCnt));

            // 入力チェック
            IsParameter(kaisyaCd, tenpoCd);

            // 戻り値のクラス
            List<TeicyaActual> TeicyaList = new List<TeicyaActual>();

            // 来店通知IDより来店者リストを取得する
            List<TeicyaServiceCustomerDTO> retCstmr = this.DbContext.TeicyaRepository.GetTeicyaCustomer(kaisyaCd, tenpoCd, rttId);

            // 顧客名称の生成
            List<decimal> cstmr = new List<decimal>();                                      // 顧客IDリスト
            Dictionary<decimal, string> dicCustomer = new Dictionary<decimal, string>();    // 顧客情報リスト
            for (int i = 0; i < retCstmr.Count; i++)
            {
                dicCustomer.Add(retCstmr[i].CdCstmr, (i == 0 ? "本人" : "お連れ様" + i.ToString()));
                cstmr.Add(retCstmr[i].CdCstmr);
            }

            // 来店者が0件の時は空データを渡す
            if (retCstmr.Count <= 0)
            {
                Log.Trace(string.Format("GetTeicyaActual End. elapsed:{0} Number of TeicyaList: '{1}'", watch.Elapsed.ToString("s'.'ffff"), TeicyaList.Count));
                return CreateEmptyTeitya(dicCustomer);
            }

            //来店通知IDより呈茶実績情報を取得する。
            List<TeicyaServiceJissekiDTO> retJisseki = this.DbContext.TeicyaRepository.GetTeicyaJisseki(kaisyaCd, tenpoCd, cstmr);

            TeicyaActual data = new TeicyaActual();
            List<TeicyaInfo> TeicyaInfoList = new List<TeicyaInfo>();

            // 呈茶実績が0件の時は空データを渡す
            if (retJisseki.Count > 0)
            {
                decimal intseq = -1;
                int intJisseki = 0;
                foreach (TeicyaServiceJissekiDTO tj in retJisseki)
                {
                    //Seq変更時にTeicyaActualを生成
                    if (intseq != tj.CdSeq)
                    {
                        if (TeicyaInfoList.Count != 0)
                        {
                            CheckDrinkRireki(ref TeicyaInfoList, dicCustomer, ref data, ref TeicyaList);
                        }

                        intseq = tj.CdSeq;
                        TeicyaInfoList = new List<TeicyaInfo>();
                        data = new TeicyaActual();
                        if (tj.DtTeicya.Date == DateTime.Now.Date)
                        {
                            // 当日の呈茶履歴は時間
                            data.dtTeicyaActual = tj.DtTeicya.ToString("HH:mm");
                        }
                        else
                        {
                            // 過去or未来の呈茶履歴は日付
                            data.dtTeicyaActual = tj.DtTeicya.ToString("MM/dd");
                        }

                        // 削除可能フラグを立てる
                        data.fgDelete = "0";
                        if (intJisseki == 0)
                        {
                            data.fgDelete = (tj.KbDelete == "0" && (tj.DtTeicya.Date == DateTime.Now.Date) ? "1" : "0");
                        }
                    }

                    if (tj.KbDelete == "0")
                    {
                        TeicyaInfo ti = new TeicyaInfo();
                        ti.cstmrId = tj.CdCstmr;
                        ti.mjDrink = tj.MjDnameA;
                        ti.mjDrink2 = tj.MjDnameA2 ?? "";
                        ti.mjZokugara = dicCustomer[tj.CdCstmr];
                        TeicyaInfoList.Add(ti);
                    }

                    intJisseki += 1;
                    if (intJisseki == retJisseki.Count && TeicyaInfoList.Count != 0)
                    {
                        CheckDrinkRireki(ref TeicyaInfoList, dicCustomer, ref data, ref TeicyaList);
                    }

                    // 件数チェック
                    if (getCnt <= TeicyaList.Count())
                    {
                        break;
                    }
                }
            }
            else
            {
                // 空データを返す
                TeicyaList = CreateEmptyTeitya(dicCustomer);
            }

            Log.Trace(string.Format("GetTeicyaActual End. elapsed:{0} Number of TeicyaList: '{1}'", watch.Elapsed.ToString("s'.'ffff"), TeicyaList.Count));

            return TeicyaList;
        }

        /// <summary>
        /// お客様0件か呈茶実績0件の時の初期化
        /// </summary>
        /// <returns></returns>
        private List<TeicyaActual> CreateEmptyTeitya(Dictionary<decimal, string> dicCustomer)
        {
 
            List<TeicyaActual> TeicyaList = new List<TeicyaActual>();

            // 空の呈茶リストを作成
            List<TeicyaInfo> TeicyaInfoList = new List<TeicyaInfo>();

            TeicyaActual data = new TeicyaActual();
            data.dtTeicyaActual = string.Empty;
            data.fgDelete = "0";

            //本人+同伴者分の情報を格納する
            foreach (decimal key in dicCustomer.Keys)
            {
                TeicyaInfo tiNone = new TeicyaInfo();
                tiNone.cstmrId = key;
                tiNone.mjDrink = "-";
                tiNone.mjDrink2 = "";
                tiNone.mjZokugara = dicCustomer[key];
                TeicyaInfoList.Add(tiNone);
            }
            data.teicyaInfo = TeicyaInfoList;

            TeicyaList.Add(data);

            return TeicyaList;
        }


        /// <summary>
        /// 呈茶実績に要素を追加
        /// </summary>
        /// <param name="TeicyaInfoList">呈茶リスト</param>
        /// <param name="dicCustomer">同伴者情報</param>
        /// <param name="data">呈茶実績</param>
        /// <param name="TeicyaList">呈茶実績情報リスト</param>
        private void CheckDrinkRireki(ref List<TeicyaInfo> TeicyaInfoList
                                        , Dictionary<decimal, string> dicCustomer
                                        , ref TeicyaActual data
                                        , ref List<TeicyaActual> TeicyaList)
        {
            bool blnChange = false;
            //呈茶なしの場合はハイフン
            if (TeicyaInfoList.Count != dicCustomer.Count)
            {
                foreach (decimal key in dicCustomer.Keys)
                {
                    blnChange = false;
                    foreach (TeicyaInfo Nonetarget in TeicyaInfoList)
                    {
                        if (Nonetarget.cstmrId == key)
                        {
                            blnChange = true;
                            break;
                        }
                    }
                    //dictionaryに存在しない場合はハイフンを追加
                    if (!blnChange)
                    {
                        TeicyaInfo tiNone = new TeicyaInfo();
                        tiNone.cstmrId = key;
                        tiNone.mjDrink = "-";
                        tiNone.mjDrink2 = "";
                        tiNone.mjZokugara = dicCustomer[key];
                        TeicyaInfoList.Add(tiNone);
                    }
                }
            }
            data.teicyaInfo = TeicyaInfoList;
            TeicyaList.Add(data);
        }
        
        
        #endregion


        #region 呈茶アラート設定
        public bool SetTeicyaAlert(string kaisyaCd, string tenpoCd, decimal rttCd, DateTime? dtNTeicya, string tsijiKb, string flFTeicya, string flNTeicya)
        {
            var watch = Stopwatch.StartNew();

            Log.Trace(string.Format("Set SetTeicyaAlert Begin. kaisyaCd:{0}, tenpoCd:{1}"
                        , kaisyaCd, tenpoCd));

            // 必須項目チェック
            //IsParameter(kaisyaCd, tenpoCd, sevInfo);

            // 現時刻取得
            DateTime now = DateTime.Now;


            int ret = this.DbContext.TeicyaRepository.UpdateSetTeicyaAlert(kaisyaCd, tenpoCd, rttCd, dtNTeicya, tsijiKb, flFTeicya, flNTeicya, now);

            Log.Trace(string.Format("Set SetTeicyaAlert End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return ret > 0;
        }
        #endregion

        /// <summary>
        /// 必須項目のチェック
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="oparationKb"></param>
        private void IsParameter(string kaisyaCd, string tenpoCd, ServingInstructInfo[] sevInfo)
        {
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30310 kaisyaCd)");
            }

            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (SC9L30310 tenpoCd)");
            }

            if (sevInfo == null || checkSev(sevInfo))
            {
                throw new ArgumentException("Argment Err (SC9L30310 sevInfo)");
            }
        }


        private void IsParameter(string kaisyaCd, string tenpoCd)
        {
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30338 kaisyaCd)");
            }

            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (SC9L30338 tenpoCd)");
            }

        }

        private void IsParameter310(string kaisyaCd, string tenpoCd)
        {
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30310 kaisyaCd)");
            }

            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (SC9L30310 tenpoCd)");
            }

        }

        /// <summary>
        /// 呈茶指示データクラスNULLチェック
        /// </summary>
        /// <param name="sevInfo"></param>
        /// <returns></returns>
        private bool checkSev(ServingInstructInfo[] sevInfo)
        {
            // チェックフラグ
            bool flag = false;
            try
            {
                // ループ開始
                for (int i = 0; i < sevInfo.Count<ServingInstructInfo>(); i++)
                {
                    if (UtilIsNullOrEmpty(sevInfo[i].instructKbn))
                    {
                        flag = true;
                        break;
                    }
                }
                return flag;
            }
            catch (Exception)
            {
                return false;
            }
        }


        /// <summary>
        /// Null、空文字チェック
        /// </summary>
        /// <param name="str">対象文字列</param>
        /// <param name="isTrim">対象文字列をトリムしてからチェックするかどうか</param>
        /// <returns>Null、空文字の場合：true／それ以外：false</returns>
        public static bool UtilIsNullOrEmpty(string str, bool isTrim = false)
        {
            var target = str;
            if (target == null)
            {
                return true;
            }

            if (isTrim)
            {
                target = target.Trim();
            }
            return (target == string.Empty);
        }


        #endregion

        #region "ログ出力"
        /// <summary>
        /// Sqlログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="SqlName"></param>
        private void SqlTraceLog(LogDiv logdiv, string sqlName)
        {
            // 共通メッセージ
            string msg = "funcid:" + (this.ProgramId == null ? "<null>" : this.ProgramId) + ", userid:" + UserId;
            switch (logdiv)
            {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + sqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + sqlName + "]");
                    break;
            }
        }

        /// <summary>
        /// 例外ログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="errCode"></param>
        /// <param name="sqlName"></param>
        /// <param name="ex"></param>
        private void ExceptionErrLog(int errCode, string sqlName, Exception ex)
        {
            // 例外発生時のログ
            string msg = String.Format("{0},ErrCode={1}:Sequence Error Exception=[{2},{3},{4}]",
                                       (this.ProgramId == null ? "funcid:<null>" : this.ProgramId) + ",userid:" + UserId,
                                        errCode.ToString("D4"),
                                        ex.GetType().ToString(),
                                        ex.Message,
                                        ex.StackTrace);
            Log.Trace(msg);
        }
        #endregion
    }
}
