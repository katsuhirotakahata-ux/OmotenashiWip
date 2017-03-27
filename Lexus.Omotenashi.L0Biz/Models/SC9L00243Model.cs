using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System.Collections.Generic;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店詳細モデル
    /// </summary>
    public class SC9L00243Model : BaseModel
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// チップNO
        /// </summary>
        public decimal ChipNo { get; set; }

        /// <summary>
        /// 戻りURL（クエリ付き）
        /// </summary>
        public string BackUrl { get; set; }

        /// <summary>
        /// 目的動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeM { get; set; }

        /// <summary>
        /// 同伴者動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeD { get; set; }

        /// <summary>
        /// ご用命動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeG { get; set; }

        /// <summary>
        /// 申し送り作モード（1:参照、2:編集）
        /// </summary>
        public string ModeT { get; set; }

        /// <summary>
        /// 留意事項動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeR { get; set; }

        /// <summary>
        /// 詳細画面共通ヘッダモデル
        /// </summary>
        public OC9L00229Model DetailCommonHeader { get; set; }

        /// <summary>
        /// 予約情報
        /// </summary>
        public SC9L00243Reservation Reservation { get; set; }

        /// <summary>
        /// 顔情報リスト
        /// </summary>
        public List<FaceChipData> FaceList{ get; set; }

        /// <summary>
        /// 呈茶情報
        /// </summary>
        public SC9L00243Teicya Teicya { get; set; }
    }
}