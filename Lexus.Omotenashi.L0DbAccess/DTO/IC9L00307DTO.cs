using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class IC9L00307DTO
    {
        /// <summary>
        /// 工程コード
        /// </summary>
        [Column("CD_PROCESS")]
        public string CdProcess { get; set; }

        /// <summary>
        /// 工程名称
        /// </summary>
        [Column("MJ_PROCESS")]
        public string MjProcess { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public string NoDispodr { get; set; }

        /// <summary>
        /// 通知フラグ
        /// </summary>
        [Column("KB_NOTICE")]
        public string KbNotice { get; set; }

        /// <summary>
        /// 選択フラグ
        /// </summary>
        [Column("FL_SELECT")]
        public string FlSelection { get; set; }

        /// <summary>
        /// 通知選択フラグ
        /// </summary>
        [Column("FL_NOTI")]
        public string FlNotification { get; set; }

        /// <summary>
        /// 担当顧客のみ通知選択フラグ
        /// </summary>
        [Column("FL_OWNASGONLY")]
        public string FlOwnAssignedOnly { get; set; }
    }
}
