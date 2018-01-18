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
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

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
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public string NoDispodr { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public string DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public string DtKosin { get; set; }

        /// <summary>
        /// データ作成ユーザーID
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CdSksisya { get; set; }

        /// <summary>
        /// データ更新ユーザーID
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// データ作成アプリＩＤ
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// データ更新アプリＩＤ
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }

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
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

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
        /// 設定値名称
        /// </summary>
        [Column("MJ_SETTING")]
        public string MjSetting { get; set; }

        /// <summary>
        /// 設定値
        /// </summary>
        [Column("MJ_SETVALUE")]
        public string MjSetvalue { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public string DtSakusei { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public string DtKosin { get; set; }

        /// <summary>
        /// 作成ユーザＩＤ
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CdSksisya { get; set; }

        /// <summary>
        /// 更新ユーザＩＤ
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// 作成アプリＩＤ
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// 更新アプリＩＤ
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }
    }
}
