using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using CD_MOKUTEKI = Lexus.Omotenashi.Common.Constant.L3Constant.DB_L2.CD_MOKUTEKI;
using CD_MAINTSTAT = Lexus.Omotenashi.Common.Constant.L3Constant.DB.CD_MAINTSTAT;
using CD_WASHSTAT = Lexus.Omotenashi.Common.Constant.L3Constant.DB.CD_WASHSTAT;
using CD_WIPESTAT = Lexus.Omotenashi.Common.Constant.L3Constant.DB.CD_WIPESTAT;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L3Biz.Models.SC9L30341
{
    /// <summary>
    /// 退店チップ情報
    /// </summary>
    public class TaitenCustomer
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal NoRchip { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        public string KbRchip { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CdCstmr { get; set; }
    }

    /// <summary>
    /// お客様行先管理画面(外出客リストタブ)モデル
    /// </summary>
    public class SC9L30341Model
    {
        #region 変数

        /// <summary>
        /// 処理結果
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// サービス表示区分
        /// </summary>
        public string KbServiceDisp { get; set; }

        /// <summary>
        /// 退店チップ情報
        /// </summary>
        public TaitenCustomers[] taitenCustomers { get; set; }

        /// <summary>
        /// 洗車管理有無区分 (0:洗車なし 1:洗車あり)
        /// </summary>
        public string WashManage { get; set; }

        #endregion

        /// <summary>
        /// 外出チップ情報
        /// </summary>
        public class TaitenCustomers
        {
            /// <summary>
            /// 来店通知ID
            /// </summary>
            public decimal CdRtt { get; set; }

            /// <summary>
            /// チップNo
            /// </summary>
            public decimal NoRchip { get; set; }

            /// <summary>
            /// 顧客ID
            /// </summary>
            public decimal CdCstmr { get; set; }

            /// <summary>
            /// 来店時間(ゲートカメラ検知時間)
            /// </summary>
            public string DtKenti { get; set; }

            /// <summary>
            /// 来店時間(ゲートカメラ検知時間)(画面保持用データ)
            /// </summary>
            public string DtKentiFull { get; set; }

            /// <summary>
            /// 戻り日時
            /// </summary>
            public string DtUModori { get; set; }

            /// <summary>
            /// 戻り年月日(画面保持用データ)
            /// </summary>
            public string DtUModoriFull { get; set; }

            /// <summary>
            /// 戻り年月日(画面保持用データ)
            /// </summary>
            public string DdUModori { get; set; }

            /// <summary>
            /// 戻り時分(画面保持用データ)
            /// </summary>
            public string TmUModori { get; set; }

            /// <summary>
            /// 使用者名漢字
            /// </summary>
            public string KjSiyo { get; set; }

            /// <summary>
            /// 使用者カナ姓
            /// </summary>
            public string KnSiyosei { get; set; }

            /// <summary>
            /// 使用者カナ名
            /// </summary>
            public string KnSiyomei { get; set; }

            /// <summary>
            /// 表示用お名前
            /// </summary>
            public string DispName { get; set; }

            /// <summary>
            /// 担当SC社員名
            /// </summary>
            public string MjWtanto { get; set; }

            /// <summary>
            /// 担当TS社員名
            /// </summary>
            public string MjTStanto { get; set; }

            /// <summary>
            /// 車名
            /// </summary>
            public string MJSyamei { get; set; }

            /// <summary>
            /// 色
            /// </summary>
            public string MJColor { get; set; }

            /// <summary>
            /// 車種
            /// </summary>
            public string MJSyasyu { get; set; }

            /// <summary>
            /// 陸支名称
            /// </summary>
            public string KjRikusim { get; set; }

            /// <summary>
            /// 陸支車種区分
            /// </summary>
            public string KbnNouSyasyu { get; set; }

            /// <summary>
            /// 業態コード
            /// </summary>
            public string CdNoGyotai { get; set; }

            /// <summary>
            /// 整理ナンバー
            /// </summary>
            public string NoNoseiri { get; set; }

            /// <summary>
            /// 登録番号
            /// </summary>
            public string MjNoToroku { get; set; }

            /// <summary>
            /// 登録番号 (陸支 + 車種区分)
            /// </summary>
            public string MjNoToroku1 { get; set; }

            /// <summary>
            /// 登録番号 (業態 + 整理番号)
            /// </summary>
            public string MjNoToroku2 { get; set; }

            /// <summary>
            /// 来店目的
            /// </summary>
            public string MjUmokuteki { get; set; }

            /// <summary>
            /// 作業状況
            /// </summary>
            public string MjSttsWork { get; set; }

            /// <summary>
            /// 初期行先エリアコード
            /// </summary>
            public string CdTAreaShoki { get; set; }

            /// <summary>
            /// 戻り時フロアコード
            /// </summary>
            public string CdTFloor { get; set; }

            /// <summary>
            /// 遅延ﾌﾗｸﾞ
            /// </summary>
            public string flgTien { get; set; }

            /// <summary>
            /// 鍵区分
            /// </summary>
            public string KbVekey { get; set; }

            /// <summary>
            /// 駐車エリアコード
            /// </summary>
            public string CdPArea { get; set; }

            /// <summary>
            /// 駐車場名称(PC表示名称)
            /// </summary>
            public string MjPArea { get; set; }

            /// <summary>
            /// 備考
            /// </summary>
            public string MjBiko { get; set; }

            /// <summary>
            /// 車両ID
            /// </summary>
            public string CdVcl { get; set; }

            /// <summary>
            /// 顔画像(S)パス
            /// </summary>
            public string MjSkaoImg { get; set; }
            /// <summary>
            /// LTCフラグ
            /// </summary>
            public string KbLtc { get; set; }

            /// <summary>
            /// データ更新日時
            /// </summary>
            public string DtKosin { get; set; }
        }

        /// <summary>
        /// エラーメッセージ(ローカル用)
        /// </summary>
        public Dictionary<string, string> errMsg { get; set; }


        #region メソッド
        /// <summary>
        /// パラメータを設定
        /// </summary>
        public void setParameter(List<SC9L30341_Visitor_DTO> visitorDTO, string washManage,string kaisyaCd)
        {
            //セルフ洗車モードが有効か？
            var isSelfWashEnabled = L0Constant.TVWL003MConst.L0.WashManageKbn.SELF.Equals(washManage);

            List<TaitenCustomers> tList = new List<TaitenCustomers>();
            if (visitorDTO != null && visitorDTO.Count > 0)
            {
                foreach (var visitor in visitorDTO)
                {
                    TaitenCustomers data = new TaitenCustomers();

                    DateTime? DtUmotoriWork = Util.ConvDbDate(visitor.DdUModori, visitor.TMUmodori);
                    DateTime DTUmotori = new DateTime();
                    if(DtUmotoriWork != null)
                    {
                        DTUmotori = (DateTime)DtUmotoriWork;
                    }

                    data.CdRtt        = visitor.CdRtt;
                    data.NoRchip      = visitor.NoRchip;
                    data.CdCstmr      = visitor.CdCstmr;
                    data.DtKenti      = (visitor.DtKenti.ToString("yyyyMMdd") == DateTime.Now.ToString("yyyyMMdd")) ? visitor.DtKenti.ToString("H:mm")
                                      : visitor.DtKenti.ToString("M/dd");
                    data.DtUModori    = convert(visitor.DdUModori, visitor.TMUmodori);
                    data.DdUModori    = visitor.DdUModori;
                    data.TmUModori    = visitor.TMUmodori;
                    data.DtKentiFull  = visitor.DtKenti.ToString();
                    data.KnSiyosei    = visitor.KnOkyakusei;
                    data.KnSiyomei    = visitor.KnOkyakumei;
                    data.KjSiyo       = visitor.KjOkyaku;
                    data.DispName     = visitor.KjOkyaku;
                    data.MjWtanto     = visitor.MjWtanto;
                    data.MjTStanto    = visitor.MjTStanto;
                    data.MJSyamei     = visitor.MjSyasyu;
                    data.MJColor      = visitor.MjColor;
                    data.MJSyasyu     = data.MJSyamei;
                    data.MJSyasyu     = !string.IsNullOrEmpty(data.MJColor) ? data.MJSyasyu + " " + "(" + data.MJColor + ")" : data.MJSyasyu;
                    data.KjRikusim    = visitor.KjRikusim;
                    data.KbnNouSyasyu = visitor.KbnNouSyasyu;
                    data.CdNoGyotai   = visitor.CdNoGyotai;
                    data.NoNoseiri    = visitor.NoNoseiri;
                    data.MjNoToroku1 = visitor.KjRikusim + " " + visitor.KbnNouSyasyu;
                    data.MjNoToroku2 = visitor.CdNoGyotai + " " + visitor.NoNoseiri;
                    data.MjSkaoImg   = Util.GetImagePath(visitor.MjSkaoImg);
                    data.MjUmokuteki  = visitor.CdUmokuteki == CD_MOKUTEKI.NOTHING ? "" : visitor.MjUmokuteki;

                    DateTime? DtHYotei = Util.ConvDbDate(visitor.DdHYotei, visitor.TmHYotei);

                    data.MjSttsWork    = isSelfWashEnabled && (visitor.CdUmokuteki == CD_MOKUTEKI.WASH) ? ""
                                       : ConvUtil.IsWorkComplete(visitor.CdUmokuteki, visitor.CdMntStts, visitor.CdWashStts, visitor.CdWipeStts, !visitor.DtDisabled.HasValue, washManage) ? "完了"
                                       : (DtHYotei < DateTime.Now) && (visitor.CdUmokuteki == CD_MOKUTEKI.SERVICE) && (visitor.CdMntStts != CD_MAINTSTAT.COMPLETE) ? "作業遅延"
                                       : (DtHYotei < DateTime.Now) && (visitor.CdUmokuteki == CD_MOKUTEKI.WASH) && (visitor.CdWashStts != CD_WIPESTAT.COMPLETE)    ? "作業遅延"
                                       : ConvUtil.GetJissekiWorkStatusText(visitor.CdUmokuteki, visitor.CdMntStts, visitor.CdWashStts, visitor.CdWipeStts);

                    data.flgTien       = isSelfWashEnabled && (visitor.CdUmokuteki == CD_MOKUTEKI.WASH) ? "0"
                                       : (DtHYotei < DateTime.Now) && (visitor.CdUmokuteki == CD_MOKUTEKI.SERVICE) && (visitor.CdMntStts != CD_MAINTSTAT.COMPLETE) ? "1"
                                       : (DtHYotei < DateTime.Now) && (visitor.CdUmokuteki == CD_MOKUTEKI.WASH) && (visitor.CdWashStts != CD_WIPESTAT.COMPLETE)    ? "1"
                                       : "0";

                    data.KbVekey    = visitor.KbVekey;
                    data.CdPArea    = visitor.CdPArea;
                    data.MjPArea    = visitor.MjPArea;
                    data.MjBiko     = visitor.MjBiko;
                    data.CdVcl      = visitor.CdVcl;
                    data.DtKosin    = (visitor.DtKosin.ToString("yyyyMMdd") == DateTime.Now.ToString("yyyyMMdd")) ? visitor.DtKosin.ToString("H:mm")
                                      : visitor.DtKosin.ToString("M/dd");
                    if (visitor.CdCstmr != 0)
                    {
                        L0DbAccessContext l0DbCon = new L0DbAccessContext("SC9L30334");
                        data.KbLtc = l0DbCon.CustomerDetails.GetLtcFlag(visitor.CdCstmr, kaisyaCd);
                    }
                    tList.Add(data);
                }
                taitenCustomers = tList.ToArray();
            }
        }

        /// <summary>
        /// パラメータを設定
        /// </summary>
        private string convert(string date, string time) 
        {
            string result = "";
            string workTime = "";

            if (string.IsNullOrEmpty(time))
            {   // 時間が設定されていない場合
                workTime = "--:--";
            }
            else
            {   // 時間が設定されている場合
                workTime = time.Substring(0, 2) + ":" + time.Substring(2, 2);
        }

            if (string.IsNullOrEmpty(date))
            {   // 日付が空の場合
                result = "--:--";
            }
            else if (date == DateTime.Now.ToString("yyyyMMdd"))
            {   // 日付が当日の場合
                result = workTime;
            }
            else
            {   // 日付が当日以外の場合
                result = date.Substring(4, 2) + "/" + date.Substring(6, 2) + " "+ workTime;
            }

            return result;
        }

        #endregion

    }

    /// <summary>
    /// 外出エリア情報
    /// </summary>
    public class OutTAreaCode
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string CdTArea { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        public string CdTFloor { get; set; }
    }

    /// <summary>
    /// ロケ情報マスタ取得
    /// </summary>
    public class PAreaMasterCode
    {
        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        public string CdPArea { get; set; }

        /// <summary>
        /// 駐車エリア名称
        /// </summary>
        public string MjPArea { get; set; }
    }
}
