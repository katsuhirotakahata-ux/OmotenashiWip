using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class LoginDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CdSyain { get; set; }

        /// <summary>
        /// 社員名
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string KjSyainMei { get; set; }

        /// <summary>
        /// 所属店舗
        /// </summary>
        [Column("CD_SYOZOTEN")]
        public string CdSyozoTen { get; set; }

        /// <summary>
        /// ディーラーコード
        /// </summary>
        [Column("CD_DEALER")]
        public string CdDealer { get; set; }

        /// <summary>
        /// パスワード
        /// </summary>
        [Column("MJ_PASSWORD")]
        public string MjPassword { get; set; }

        /// <summary>
        /// 最新更新日
        /// </summary>
        [Column("DD_SAISINUP")]
        public DateTime DdSaisinUp { get; set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        [Column("CD_HANBAITEN")]
        public string CdHanbaiten { get; set; }
    }
}
