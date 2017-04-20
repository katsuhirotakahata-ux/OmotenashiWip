using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;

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
        /// 改行コードを表示用に修正した予約内容を返す
        /// </summary>
        /// <returns>改行コードを表示用に修正した予約内容</returns>
        public string GetContent()
        {
            return Content.Replace("\n", "<BR>");
        }

    }
}