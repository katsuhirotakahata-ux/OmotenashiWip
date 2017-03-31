using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 予約登録・お客様を保持するデータクラス
    /// </summary>
    public class SC9L00225Detail
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード表示用
        /// </summary>
        public string CdNogyotaid
        {
            get
            {
                return Microsoft.VisualBasic.Strings.StrConv(this.CdNogyotai != null ? CdNogyotai.Trim() : string.Empty,
                    Microsoft.VisualBasic.VbStrConv.Hiragana |
                    Microsoft.VisualBasic.VbStrConv.Wide,
                    0x411);
            }
        }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        [Column("MJ_SYAMEI")]
        public string MjSyamei { get; set; }

        /// <summary>
        /// カラー名称
        /// </summary>
        [Column("MJ_COLOR")]
        public string MjColor { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// お客様漢字名
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>
        [Column("NO_TEL")]
        public string NoTel { get; set; }

        /// <summary>
        /// 店舗名
        /// </summary>
        [Column("KJ_TENPOMEI")]
        public string KjTenpomei { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        [Column("KJ_TNTSC")]
        public string KjTntsc { get; set; }

        /// <summary>
        /// 来店予定有フラグ
        /// </summary>
        public string FgYotei
        {
            get
            {
                string str = "-";
                L0ServiceContext l0ServiceContext = new L0ServiceContext("SC9L00225");
                List<ReservationModel> resInfoList = new List<ReservationModel>();
                if (!string.IsNullOrEmpty(KjRikusim) && !string.IsNullOrEmpty(KbNosyasyu) && !string.IsNullOrEmpty(CdNogyotai) && !string.IsNullOrEmpty(NoNoseiri))
                {
                    // 登録番号が全て存在する場合は、登録番号で検索
                    resInfoList = 
                        l0ServiceContext.Reservation.GetReservationList(
                            CdKaisya,
                            CdTenpo,
                            DateTime.Now.Date.ToString("yyyyMMdd"),
                            KjRikusim.Trim(),
                            KbNosyasyu.Trim(),
                            CdNogyotai.Trim(),
                            NoNoseiri.Trim(),
                            0                       // PC用で取得
                            );
                }
                else if ((CdVcl != null && CdVcl != 0) && (CdCstmr != null && CdCstmr != 0))
                {
                    // 車両ID、顧客IDが存在する場合は、車両ID、顧客IDで検索
                    resInfoList = 
                        l0ServiceContext.Reservation.GetReservationList(
                            CdKaisya,
                            CdTenpo,
                            DateTime.Now.Date.ToString("yyyyMMdd"),
                            (decimal)CdVcl,
                            (decimal)CdCstmr,
                            0                       // PC用で取得   
                            );

                }

                // 予約来店済みの場合も取得できるので、未来店のものに絞る
                if (resInfoList.Count(model => (model.CdStatus == "01" || model.CdStatus == null)) != 0)
                {
                    //AF対応：当日1件目の予約内容を表示する
                    //str = "有";
                    var item = resInfoList.Where(model => (model.CdStatus == "01" || model.CdStatus == null)).OrderBy(a => a.TmYotei).ThenBy(a => a.CdMokuteki).First();

                    //str = string.Format("{0} {1}\r\n{2}",
                    //       item.DtYoyaku.Substring(4).Insert(2,"/")
                    //       ,string.IsNullOrWhiteSpace(item.TmYotei) ? "" : item.TmYotei.Insert(2,":") + "～" + (string.IsNullOrWhiteSpace(item.TmHkyotei) ? "" : item.TmHkyotei.Insert(2,":"))
                    //    ,item.MjMokup
                    //    );
                    str = string.Format("{0}\r\n{1}"
                           , string.IsNullOrWhiteSpace(item.TmYotei) ? "" : item.TmYotei.Insert(2, ":") 
                        , item.MjMokup
                        );

                }

                return str;
            }
        }

        /// <summary>
        /// 基幹顧客ID
        /// </summary>
        [Column("CD_DCSTMR")]
        public string CdDcstmr { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal? CdCstmr { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal? CdVcl { get; set; }

        /// <summary>
        /// 表示用のお客様名名称を取得
        /// </summary>
        /// <returns></returns>
        public string GetCustNameForDisplay()
        {
            // お客様漢字名が存在する場合
            if (!string.IsNullOrWhiteSpace(KjOkyakum))
            {
                return KjOkyakum;
            }

            // お客様カナ姓名ともに存在する場合
            if (!string.IsNullOrWhiteSpace(KnOkyakuse) && !string.IsNullOrWhiteSpace(KnOkyakume))
            {
                return KnOkyakuse + " " + KnOkyakume;
            }

            // お客様カナ姓のみ存在する場合
            if (!string.IsNullOrWhiteSpace(KnOkyakuse) && string.IsNullOrWhiteSpace(KnOkyakume))
            {
                return KnOkyakuse;
            }

            return KnOkyakume;
        }
    }
}
