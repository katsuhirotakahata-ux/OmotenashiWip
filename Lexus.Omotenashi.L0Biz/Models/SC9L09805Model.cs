using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// SC9L09805_ご用命設定画面モデル
    /// </summary>
    public class SC9L09805Model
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
        /// ご用命情報リスト
        /// </summary>
        public List<SC9L09805GoyomeiInformation> GoyomeiInformationList { get; set; }
    }

    /// <summary>
    /// ご用命情報モデル
    /// </summary>
    public class SC9L09805GoyomeiInformation
    {
        /// <summary>
        /// ご用命コード
        /// </summary>
        [Column("CD_GOYOMEI")]
        public string CdGoyomei { get; set; }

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

        /// <summary>
        /// データタイプ
        /// </summary>
        public string KbDataType { get; set; }
    }
}
