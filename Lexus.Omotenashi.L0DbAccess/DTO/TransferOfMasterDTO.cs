using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 申し送り入力マスタDTO
    /// </summary>
    public class TransferOfMasterDTO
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
        /// 申し送り事項コード
        /// </summary>
        [Column("CD_MOUSI")]
        public string CdMousi { get; set; }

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