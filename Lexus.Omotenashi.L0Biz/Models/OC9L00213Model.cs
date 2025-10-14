using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店者情報共通部品モデル
    /// </summary>
    public class OC9L00213Model
    {
        /// <summary>
        /// 来店者情報リスト
        /// </summary>
        public List<OC9L00213VisitorModel> visitorList { get; set; }

        /// <summary>
        /// 未紐づけ顔情報エリア情報
        /// </summary>
        public List<OC9L00213VisitorModel> nopeggingList { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public string ChipNo { get; set; }

        /// <summary>
        /// 移動先店内エリアコード
        /// </summary>
        public string TAreaCd { get; set; }

        /// <summary>
        /// 同伴者を新規追加した場合に顧客IDが必要な処理で表示するエラーメッセージ
        /// </summary>
        public string MSG00213001 { get; set; }

        /// <summary>
        /// 使用者のカナ氏名姓
        /// </summary>
        public string SihosyaKanaSei { get; set; }

        /// <summary>
        /// 使用者のカナ氏名名
        /// </summary>
        public string SihosyaKanaMei { get; set; }

        /// <summary>
        /// 使用者の漢字氏名
        /// </summary>
        public string SihosyaKanjiMei { get; set; }

        /// <summary>
        /// 変更前の来店客リストの顧客ID
        /// </summary>
        public string BefRaitenCastIdList { get; set; }

        /// <summary>
        /// 変更前の来店客リストの顧客ID
        /// </summary>
        public decimal RaitenTutiId { get; set; }

        /// <summary>
        /// 表示タイプ
        /// </summary>
        public string DisplayType { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal SyaryoId { get; set; }
    }
}
