using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class TVWL117TDTO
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
        /// 予約年月日
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        [Column("CD_SMBYOYAKU")]
        public string CdSmbyoyaku { get; set; }

        /// <summary>
        /// 作成日
        /// </summary>
        [Column("DT_SAKUSEI")]
        public string Dtsakusei { get; set; }

        /// <summary>
        /// 更新日
        /// </summary>
        [Column("DT_KOSIN")]
        public string Dtkosin { get; set; }

        /// <summary>
        /// 作成者
        /// </summary>
        [Column("CD_SKSISYA")]
        public string CDSKSISYA { get; set; }

        /// <summary>
        /// 更新者
        /// </summary>
        [Column("CD_KSNSYA")]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// 作成アプリ
        /// </summary>
        [Column("CD_SKSIKINO")]
        public string CdSksikino { get; set; }

        /// <summary>
        /// 更新アプリ
        /// </summary>
        [Column("CD_KSNKINO")]
        public string CdKsnkino { get; set; }

    }
}
