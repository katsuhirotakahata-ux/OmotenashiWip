using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;


namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class TVWL046TDTO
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
        /// ログID
        /// </summary>
        [Column("CD_LOG")]
        public decimal CdLog { get; set; }

        /// <summary>
        /// 出力日時
        /// </summary>
        [Column("DT_SYUTURYOKU")]
        public DateTime DtSyuturyoku { get; set; }

        /// <summary>
        /// 出力ユーザー
        /// </summary>
        [Column("CD_SYUTURYOKU")]
        public string CdSyuturyoku { get; set; }

        /// <summary>
        /// 分類
        /// </summary>
        [Column("KB_BUNRUI")]
        public string KbBunrui { get; set; }

        /// <summary>
        /// 出力期間開始
        /// </summary>
        [Column("DD_SYUTURYOKUST")]
        public DateTime DdSyuturyokuSt { get; set; }

        /// <summary>
        /// 出力期間終了
        /// </summary>
        [Column("DD_SYUTURYOKUED")]
        public DateTime DdSyuturyokuEd { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

        /// <summary>
        /// データ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }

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
