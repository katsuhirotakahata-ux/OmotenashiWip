using Lexus.Omotenashi.L0Biz.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店詳細_予約情報モデル
    /// </summary>
    public class SC9L00243Reservation : BaseModel
    {
        /// <summary>
        /// 予約ID
        /// </summary>
        public decimal CdYoyaku { get; set; }

        /// <summary>
        /// 予約時刻(hh:mm)
        /// </summary>
        public string TmYoyaku { get; set; }

        /// <summary>
        /// 来店時刻(hh:mm)
        /// </summary>
        public string TmComstore { get; set; }

        /// <summary>
        /// 担当TS
        /// </summary>
        public string TantoTs { get; set; }

        /// <summary>
        /// 目的動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeM { get; set; }

        /// <summary>
        /// 明細部
        /// </summary>
        public List<SC9L00243ReservationDetail> Detail { get; set; }

        /// <summary>
        /// 明細部から予約内容を取得する
        /// </summary>
        public string GetYoyakuNaiyou()
        {

            StringBuilder sb = new StringBuilder();

            if (Detail != null)
            {
                foreach (SC9L00243ReservationDetail detail in Detail)
                {
                    if (sb.Length > 0)
                    {
                        sb.Append("/");
                    }
                    sb.Append(detail.MjUmokuteki);
                }
            }

            return sb.ToString();
        }
    }
}