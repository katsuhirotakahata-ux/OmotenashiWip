using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// SC9L09802_表示時間設定画面モデル
    /// </summary>
    public class SC9L09802Model
    {
        /// <summary>
        /// 処理結果コード
        /// </summary>
        public string ResultCode { get; set; }

        /// <summary>
        /// 設定値一覧情報
        /// </summary>
        public List<SC9L09802SettingListInfo> SettingListInfo { get; set; }
    }

    /// <summary>
    /// 設定値一覧情報モデル
    /// </summary>
    public class SC9L09802SettingListInfo
    {
        /// <summary>
        /// 業務ブロックコード
        /// </summary>
        [Column("CD_GMBLOCK")]
        public string CdGmblock { get; set; }

        /// <summary>
        /// 設定値コード
        /// </summary>
        [Column("CD_SETTING")]
        public string CdSetting { get; set; }

        /// <summary>
        /// 設定値タイトル
        /// </summary>
        [Column("KJ_TITLE")]
        public string KjTitle { get; set; }

        /// <summary>
        /// 設定単位区分
        /// </summary>
        [Column("KB_UNIT")]
        public string KbUnit { get; set; }

        /// <summary>
        /// 設定単位区分名称
        /// </summary>
        [Column("KB_UNIT_NAME")]
        public string kbUnitName { get; set; }

        /// <summary>
        /// 設定値説明前
        /// </summary>
        [Column("KJ_DESCST")]
        public string KjDescst { get; set; }

        /// <summary>
        /// 設定値説明後
        /// </summary>
        [Column("KJ_DESCED")]
        public string KjDesced { get; set; }

        /// <summary>
        /// 最少値
        /// </summary>
        [Column("NU_MIN")]
        public string NuMin { get; set; }

        /// <summary>
        /// 最大値
        /// </summary>
        [Column("NU_MAX")]
        public string NuMax { get; set; }

        /// <summary>
        /// 設定値名称
        /// </summary>
        [Column("MJ_SETTING")]
        public string MjSetting { get; set; }

        /// <summary>
        /// 設定値
        /// </summary>
        [Column("MJ_SETVALUE")]
        public string MjSetvalue { get; set; }
    }

    /// <summary>
    /// 設定値マスタモデル
    /// </summary>
    public class SC9L09802SettingMaster
    {
        /// <summary>
        /// 設定値タイトル
        /// </summary>
        [Column("KJ_TITLE")]
        public string KjTitle { get; set; }

        /// <summary>
        /// 業務ブロックコード
        /// </summary>
        [Column("CD_GMBLOCK")]
        public string CdGmblock { get; set; }

        /// <summary>
        /// 設定値コード
        /// </summary>
        [Column("CD_SETTING")]
        public string CdSetting { get; set; }

        /// <summary>
        /// 最少値
        /// </summary>
        [Column("NU_MIN")]
        public string NuMin { get; set; }

        /// <summary>
        /// 最大値
        /// </summary>
        [Column("NU_MAX")]
        public string NuMax { get; set; }

        /// <summary>
        /// 設定値
        /// </summary>
        [Column("MJ_SETVALUE")]
        public string MjSetvalue { get; set; }
    }
}
