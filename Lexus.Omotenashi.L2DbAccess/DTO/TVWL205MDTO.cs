using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.DTO
{
    /// <summary> 
    /// 留意事項マスタDTO
    /// </summary> 
    public class TVWL205MDTO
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
        /// 留意事項コード
        /// </summary>
        [Column("CD_RYUUI")]
        public string CdRyuui { get; set; }

        /// <summary>
        /// 留意事項対象区分
        /// </summary>
        [Column("KB_RYUUI_TAISYO")]
        public string KbRyuuiTaisyo { get; set; }

        /// <summary>
        /// 留意事項区分
        /// </summary>
        [Column("KB_RYUUI")]
        public string KbRyuui { get; set; }

        /// <summary>
        /// 留意事項名称
        /// </summary>
        [Column("MJ_RYUUI")]
        public string MjRyuui { get; set; }

        /// <summary>
        /// 表示アイコンファイル名
        /// </summary>
        [Column("MJ_PICMEI")]
        public string MjPicmei { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("CD_SORT")]
        public decimal CdSort { get; set; }

        /// <summary>
        /// 使用フラグ
        /// </summary>
        [Column("MJ_SIYOU")]
        public string MjSiyou { get; set; }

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

