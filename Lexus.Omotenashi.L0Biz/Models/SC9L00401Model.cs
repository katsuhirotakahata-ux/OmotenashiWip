using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// SC9L00401_画面遷移メニューモデル
    /// </summary>
    public class SC9L00401Model
    {
        /// <summary>
        /// 処理結果コード
        /// </summary>
        public string ResultCode { get; set; }

        /// <summary>
        /// メニュー情報リスト
        /// </summary>
        public List<SC9L00401MenuInformation> MenuInformationList { get; set; }

        /// <summary>
        /// 外部サイト追加メニュー情報リスト
        /// </summary>
        public List<SC9L00401ExternalMenuInformation> ExternalMenuInformationList { get; set; }

        // おもてなし-1004 y.abe 2019/06/04 START
        /// <summary>
        /// レクサス店
        /// </summary>
        public bool IsLexus { get; set; }
        // おもてなし-1004 y.abe 2019/06/04 END

        /// <summary>
        /// 未読のお知らせ件数を取得
        /// </summary>
        public int NoticeCount { get; set; }
    }

    /// <summary>
    /// メニュー情報モデル
    /// </summary>
    public class SC9L00401MenuInformation
    {
        /// <summary>
        /// メニュー項目コード
        /// </summary>
        [Column("CD_MNITEM")]
        public string CdMnitem { get; set; }

        /// <summary>
        /// メニュー項目名称
        /// </summary>
        [Column("KJ_MNITEM")]
        public string KjMnitem { get; set; }

        /// <summary>
        /// 遷移先URL
        /// </summary>
        [Column("MJ_URL")]
        public string MjUtl { get; set; }
    }

    /// <summary>
    /// 外部メニュー情報モデル
    /// </summary>
    public class SC9L00401ExternalMenuInformation
    {
        /// <summary>
        /// メニュー項目コード
        /// </summary>
        [Column("CD_MNITEM")]
        public string CdMnitem { get; set; }

        /// <summary>
        /// メニュー項目名称
        /// </summary>
        [Column("KJ_MNITEM")]
        public string KjMnitem { get; set; }

        /// <summary>
        /// 遷移先URL
        /// </summary>
        [Column("MJ_URL")]
        public string MjUtl { get; set; }

        /// <summary>
        /// 遷移先URL(外部サイト)
        /// </summary>
        [Column("POTAL_URL")]
        public string PortalUrl { get; set; }
    }
}
