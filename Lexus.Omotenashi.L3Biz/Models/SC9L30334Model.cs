using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30334;
using Lexus.Omotenashi.L3Biz.Common;
using CD_MOKUTEKI = Lexus.Omotenashi.Common.Constant.L3Constant.DB_L2.CD_MOKUTEKI;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)モデル
    /// </summary>
    public class SC9L30334Model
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
        /// 退店チップ情報
        /// </summary>
        public TaitenCustomers[] taitenCustomers { get; set; }

        /// <summary>
        /// 退店者総件数
        /// </summary>
        public int CountClosedCustomer { get; set; }

        #endregion



        /// <summary>
        /// 退店チップ情報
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
            /// 来店時間（ゲートカメラ検知時間）
            /// </summary>
            public string DtKenti { get; set; }

            /// <summary>
            /// 来店日（ゲートカメラ検知時間）
            /// </summary>
            public string DtKentiDate { get; set; }

            /// <summary>
            /// 来店時間(ゲートカメラ検知時間)(画面保持用データ)
            /// </summary>
            public string DtKentiFull { get; set; }

            /// <summary>
            /// 表示用お名前
            /// </summary>
            public string DispName { get; set; }

            /// <summary>
            /// 担当SC社員名
            /// </summary>
            public string MjWtanto { get; set; }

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
            /// 来店目的
            /// </summary>
            public string MjUmokuteki { get; set; }

            /// <summary>
            /// 退店日時
            /// </summary>
            public string DdTaiten { get; set; }


            /// <summary>
            /// LTCフラグ
            /// </summary>
            public string KbLtc { get; set; }
        }

        /// <summary>
        /// 日付選択範囲
        /// </summary>
        public string DtDisplay { get; set; }

        /// <summary>
        /// 逆転メッセージ
        /// </summary>
        public string GyakutenMessage { get; set; }

        ///<summary>
        /// カレンダー過去日付選択不可期間
        /// </summary>
        public string CalendarNotSelectDate { get; set; }

        /// <summary>
        /// エラーメッセージ(ローカル用)
        /// </summary>
        public Dictionary<string, string> errMsg { get; set; }


        #region メソッド
        /// <summary>
        /// パラメータを設定
        /// </summary>
        public void setParameter(string kaisyaCd, string tenpoCd, List<SC9L30334_Visitor_DTO> visitorDTO)
        {
            CdKaisya = kaisyaCd;
            CdTenpo = tenpoCd;

            List<TaitenCustomers> tList = new List<TaitenCustomers>();
            if (visitorDTO != null && visitorDTO.Count > 0)
            {
                foreach (var visitor in visitorDTO)
                {
                    TaitenCustomers data = new TaitenCustomers();
                    data.CdRtt = visitor.CdRtt;
                    data.NoRchip = visitor.NoRchip;
                    data.CdCstmr = visitor.CdCstmr;
                    data.DtKentiDate = (visitor.DtKenti.ToString("yyyy/MM/dd"));
                    data.DtKenti = (visitor.DtKenti.ToString("H:mm"));
                    data.DtKentiFull = visitor.DtKenti.ToString();
                    data.DispName = visitor.KjOkyaku;
                    data.MjWtanto = visitor.MjWtanto;
                    data.MJSyamei = visitor.MjSyasyu;
                    data.MJColor = visitor.MjColor;
                    data.MJSyasyu = data.MJSyamei;
                    data.MJSyasyu = !string.IsNullOrEmpty(data.MJColor) ? data.MJSyasyu + " " + "(" + data.MJColor + ")" : data.MJSyasyu;
                    data.KjRikusim = visitor.KjRikusim;
                    data.KbnNouSyasyu = visitor.KbnNouSyasyu;
                    data.CdNoGyotai = visitor.CdNoGyotai;
                    data.NoNoseiri = visitor.NoNoseiri;
                    data.MjNoToroku = visitor.KjRikusim + " " + visitor.KbnNouSyasyu + " " + visitor.CdNoGyotai + " " + visitor.NoNoseiri;
                    data.MjUmokuteki = visitor.CdUmokuteki == CD_MOKUTEKI.NOTHING ? "" : visitor.MjUmokuteki;
                    data.DdTaiten = (visitor.DdTaiten.ToString("yyyyMMdd") == DateTime.Now.ToString("yyyyMMdd")) ? visitor.DdTaiten.ToString("H:mm")
                  : visitor.DdTaiten.ToString("yyyy/MM/dd HH:mm");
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
        #endregion

    }

}
