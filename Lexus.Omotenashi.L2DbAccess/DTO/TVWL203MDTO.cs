using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.DTO
{
    /// <summary> 
    /// 特徴マスタDTO
    /// </summary> 
    public class TVWL203MDTO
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
        /// 特徴部位コード
        /// </summary>
        [Column("CD_TKBUI")]
        public string CdTkbui { get; set; }

        /// <summary>
        /// 特徴種別コード
        /// </summary>
        [Column("CD_TKSBETU")]
        public string CdTksbetu { get; set; }

        /// <summary>
        /// 特徴連番
        /// </summary>
        [Column("CD_TKRNBAN")]
        public decimal CdTkrnban { get; set; }

        /// <summary>
        /// 特徴名称
        /// </summary>
        [Column("MJ_TKMEI")]
        public string MjTkmei { get; set; }

        /// <summary>
        /// 特徴画像ファイル名
        /// </summary>
        [Column("MJ_TKPICMEI")]
        public string MjTkpicmei { get; set; }

        /// <summary>
        /// 特徴色コード
        /// </summary>
        [Column("CD_TKCOL")]
        public string CdTkcol { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("CD_SORT")]
        public decimal CdSort { get; set; }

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

