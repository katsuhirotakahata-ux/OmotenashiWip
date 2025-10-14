using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// SC9L09815_その他目的入力補助画面モデル
    /// </summary>
    public class SC9L09815Model
    {
        /// <summary>
        /// 処理結果コード
        /// </summary>
        public string ResultCode { get; set; }

        /// <summary>
        /// 登録可能最大件数
        /// </summary>
        public string MaximumNumber { get; set; }

        /// <summary>
        /// その他目的情報リスト
        /// </summary>
        public List<SC9L09815SonotaMokuteki> SonotaMokutekiList { get; set; }
    }

    /// <summary>
    /// その他目的情報モデル
    /// </summary>
    public class SC9L09815SonotaMokuteki
    {
        /// <summary>
        /// その他目的コード
        /// </summary>
        [Column("CD_SMOKUTEKI")]
        public string CdSMokuteki { get; set; }

        /// <summary>
        /// ボタン名称
        /// </summary>
        [Column("MJ_TEXT")]
        public string MjText { get; set; }

        /// <summary>
        /// 登録文字列
        /// </summary>
        [Column("MJ_VALUE")]
        public string MjValue { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("CD_SORT")]
        public string CdSort { get; set; }
    }
}
