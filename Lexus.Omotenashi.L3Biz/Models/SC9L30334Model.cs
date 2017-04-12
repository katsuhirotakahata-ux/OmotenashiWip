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
            /// 来店時間
            /// </summary>
            //public DateTime DtUketsike { get; set; }
            public string DtUketsike { get; set; }

            /// <summary>
            /// お客様名同一フラグ
            /// </summary>
            public string KbOnaji { get; set; }

            /// <summary>
            /// お客様名漢字
            /// </summary>
            public string KjMeigi { get; set; }

            /// <summary>
            /// お客様カナ姓
            /// </summary>
            public string KnMeigise { get; set; }

            /// <summary>
            /// お客様カナ名
            /// </summary>
            public string KnMeigime { get; set; }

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
            /// 新規フラグ
            /// </summary>
            public string FgNew { get; set; }

            /// <summary>
            /// 表示用お名前
            /// </summary>
            public string DispName { get; set; }

            /// <summary>
            /// 担当SC社員名
            /// </summary>
            public string KjTanscmei { get; set; }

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
        }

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
                    data.DtUketsike = visitor.DtUketsike.ToString("H:mm");
                    data.KbOnaji = visitor.KbOnaji;
                    data.KnMeigise = visitor.KnOkyakuse;
                    data.KnMeigime = visitor.KnOkyakume;
                    data.KjMeigi = visitor.KjOkyaku;
                    data.KnSiyosei = visitor.KnSiyosei;
                    data.KnSiyomei = visitor.KnSiyomei;
                    data.KjSiyo = visitor.KjSiyo;
                    data.FgNew = visitor.FgNew;
                    data.DispName = this.GetDispName(visitor.KnOkyakuse, visitor.KnOkyakume, visitor.KjOkyaku, visitor.KnSiyosei, visitor.KnSiyomei, visitor.KjSiyo, visitor.FgNew, visitor.KbOnaji);
                    data.KjTanscmei = visitor.KjTanscmei;
                    data.MJSyamei = visitor.MjSyasyu;
                    data.MJColor = visitor.MjColor;
                    data.MJSyasyu = !string.IsNullOrEmpty(data.MJSyamei) && !string.IsNullOrEmpty(data.MJColor) ? data.MJSyamei + " " + "(" + data.MJColor + ")" : "" ;
                    data.KjRikusim = visitor.KjRikusim;
                    data.KbnNouSyasyu = visitor.KbnNouSyasyu;
                    data.CdNoGyotai = visitor.CdNoGyotai;
                    data.NoNoseiri = visitor.NoNoseiri;
                    data.MjNoToroku = visitor.KjRikusim + " " + visitor.KbnNouSyasyu + " " + visitor.CdNoGyotai + " " + visitor.NoNoseiri;
                    data.MjUmokuteki = visitor.MjUmokuteki;
                    data.DdTaiten = visitor.DdTaiten.ToString("H:mm");
                    tList.Add(data);
                }
                taitenCustomers = tList.ToArray();
            }
        }

        private string GetDispName(string KnMeigise, string KnMeigime, string KjMeigi, string KnSiyosei, string KnSiyomei, string KjSiyo, string FgNew, string KbOnaji)
        {
            string dispName = "";

            // 新規フラグが1：新規の場合
            if (FgNew == "1")
            {
                dispName = KjMeigi;
            }
            else if (!String.IsNullOrEmpty(KjSiyo))   // 使用者漢字名が入力有
            {
                dispName = KjSiyo;
            }
            else if (!String.IsNullOrEmpty(KnSiyosei) || !String.IsNullOrEmpty(KnSiyomei))   // 使用者名カナが入力有
            {
                dispName = KnSiyosei;
                dispName = !string.IsNullOrEmpty(KnSiyosei) ? dispName + " " + KnSiyomei : KnSiyomei;
            }
            else if (!String.IsNullOrEmpty(KjMeigi))  // お客様名漢字が入力有
            {
                dispName = KjMeigi;
            }
            else if (!String.IsNullOrEmpty(KnMeigise) || !String.IsNullOrEmpty(KnMeigime))   // お客様名カナが入力有
            {
                dispName = KnMeigise;
                dispName = !string.IsNullOrEmpty(KnMeigise) ? dispName + " " + KnMeigime : KnMeigime;
            }
            else // その他
            {
                dispName = "";
            }

            return dispName;
        }

        #endregion

    }

}
