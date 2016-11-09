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
        /// 未紐づけ顔情報リストを保持するクラス
        /// </summary>
        public class FaceChipData
        {
            /// <summary>
            /// 顔通知ID
            /// </summary>
            [Column("CD_KAOTUTI")]
            public decimal CdKaotuti { get; set; }

            /// <summary>
            /// 顔画像(S)パス
            /// </summary>
            [Column("MJ_SKAOIMG")]
            public string MjSkaoimg { get; set; }
        }

        /// <summary>
        /// 来店者情報リスト
        /// </summary>
        public List<OC9L00213VisitorModel> visitorList { get; set; }

        /// <summary>
        /// 未紐づけ顔情報エリア情報
        /// </summary>
        public List<FaceChipData> FaceAreaData { get; set; }
    }


}
