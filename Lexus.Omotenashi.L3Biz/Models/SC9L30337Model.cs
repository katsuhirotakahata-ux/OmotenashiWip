using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Common.Enums;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// チップデータ
    /// </summary>
    public class SC9L30337Model
    {
        #region 主キー
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal Id { get; set; }
        /// <summary>
        /// チップNo
        /// </summary>
        public decimal ChipNo { get; set; }
        #endregion 主キー

        /// <summary>
        /// チップ種別
        /// </summary>
        public ChipType ChipType { get; set; }

        /// <summary>
        /// 顔画像パス
        /// </summary>
        public string ImagePath { get; set; }

        /// <summary>
        /// 姓
        /// </summary>
        public string Sei { get; set; }

        /// <summary>
        /// 名
        /// </summary>
        public string Mei { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        public string Vehicle { get; set; }

        /// <summary>
        /// 整理番号
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// 特記事項
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        public string Purpose { get; set; }

        /// <summary>
        /// 受付日時
        /// </summary>
        public DateTime InTime { get; set; }

        /// <summary>
        /// 引渡予定・戻り時間
        /// </summary>
        public DateTime? OutTime { get; set; }

        /// <summary>
        /// 同伴者画像リスト
        /// </summary>
        public IEnumerable<string> CompanionImages { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30337Model()
        {
            CompanionImages = new List<string>();
        }
    }
}
