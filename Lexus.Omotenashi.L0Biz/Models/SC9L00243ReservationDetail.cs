using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店詳細_予約情報詳細モデル
    /// </summary>
    public class SC9L00243ReservationDetail : BaseModel
    {
        /// <summary>
        /// 受付時来店目的コード
        /// </summary>
        public string CdUmokuteki { get; set; }

        /// <summary>
        /// 受付時来店目的名称(予約内容)
        /// </summary>
        public string MjUmokuteki { get; set; }

        /// <summary>
        /// 項目名
        /// </summary>
        public string ColumnName { get; set; }

        /// <summary>
        /// 予約内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 引渡予定日時
        /// </summary>
        public string DtHkyotei { get; set; }

        /// <summary>
        /// 作業終了日時
        /// </summary>
        public string DtSgyoed { get; set; }

        /// <summary>
        /// 代車名
        /// </summary>
        public string MjDaisyame { get; set; }

        /// <summary>
        /// 洗車待ち時間
        /// </summary>
        public string WashWaitTime { get; set; }

        /// <summary>
        /// 予約時刻(hh:mm)
        /// </summary>
        public string TmYoyaku { get; set; }

        /// <summary>
        /// 車名リスト（商談）
        /// </summary>
        public List<SyameiModel> SyameiList { get; set; }

        /// <summary>
        /// 施設予約リスト
        /// </summary>
        public List<FacilityReservationModel> FacilityReservationList { get; set; }

        /// <summary>
        /// 改行コードを表示用に修正した予約内容を返す
        /// </summary>
        /// <returns>改行コードを表示用に修正した予約内容</returns>
        public string GetContent()
        {
            return Content.Replace("\n", "<BR>");
        }

        /// <summary>
        /// 改行コードを表示用に修正した予約内容を返す
        /// </summary>
        /// <returns>改行コードを表示用に修正した予約内容</returns>
        public string GetContent(string var)
        {
            return var.Replace("\n", "<BR>");
        }

        /// <summary>
        /// 改行コードを表示用に修正した予約内容を返す
        /// </summary>
        /// <returns>改行コードを表示用に修正した予約内容</returns>
        public string GetFacilityReservationContent(FacilityReservationModel model)
        {
            // 本日日付
            string today = DateTime.Now.Date.ToString("yyyyMMdd");

            // 開始日時
            String dtkaisi = string.Empty;
            if (!string.IsNullOrEmpty(model.DdKaisi) && !string.IsNullOrEmpty(model.TmKaisi))
            {
                if (today.Equals(model.DdKaisi))
                {
                    dtkaisi = model.TmKaisi.Substring(0, 2) + ":" + model.TmKaisi.Substring(2, 2);
                }
                else
                {
                    dtkaisi = DateTime.ParseExact(model.DdKaisi + model.TmKaisi, "yyyyMMddHHmm", null).ToString("MM/dd HH:mm");
                }
            }

            // 終了日時
            String dtSyuryo = string.Empty;
            if (!string.IsNullOrEmpty(model.DdSyuryo) && !string.IsNullOrEmpty(model.TmSyuryo))
            {
                if (model.DdSyuryo.Equals(model.DdKaisi))
                {
                    dtSyuryo = model.TmSyuryo.Substring(0, 2) + ":" + model.TmSyuryo.Substring(2, 2);
                }
                else
                {
                    dtSyuryo = DateTime.ParseExact(model.DdSyuryo + model.TmSyuryo, "yyyyMMddHHmm", null).ToString("MM/dd HH:mm");
                }
            }

            StringBuilder sb = new StringBuilder();

            sb.Append("<table>");
            sb.Append("    <tr>");
            sb.Append("        <td>").Append(dtkaisi).Append(" ～</td>");
            sb.Append("        <td></td>");
            sb.Append("    </tr>");
            if (!string.IsNullOrEmpty(dtSyuryo))
            {
                sb.Append("    <tr>");
                sb.Append("        <td></td>");
                sb.Append("        <td>").Append(dtSyuryo).Append("</td>");
                sb.Append("    </tr>");
            }
            sb.Append("</table>");

            return sb.ToString();
        }
    }
}