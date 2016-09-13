using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.Entity
{
    /// <summary> 
    /// ゲートカメラマスタEntity
    /// </summary> 
    public class TVWL201MEntity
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
        /// ゲートカメラコード
        /// </summary>
        [Column("CD_GKAMERA")]
        public string CdGkamera { get; set; }

        /// <summary>
        /// ゲートカメラ名称
        /// </summary>
        [Column("MJ_GKAMERANM")]
        public string MjGkameranm { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public decimal NoDispodr { get; set; }

        /// <summary>
        /// 駐車場エリアコード
        /// </summary>
        [Column("CD_CHUSHAJO")]
        public string CdChushajo { get; set; }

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

