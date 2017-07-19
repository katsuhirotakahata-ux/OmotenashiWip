using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// ご用命入力補助マスタDTO
    /// </summary>
    public class GoyomeiMasterDTO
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
        /// 連番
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
        public int CdSort { get; set; }

        /// <summary>
        /// 使用フラグ
        /// </summary>
        [Column("MJ_SIYO")]
        public string MjSiyo { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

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

    }
}