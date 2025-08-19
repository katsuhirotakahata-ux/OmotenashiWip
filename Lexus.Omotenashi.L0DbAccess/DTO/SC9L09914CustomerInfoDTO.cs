using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class SC9L09914CustomerInfoDTO
    {
        /// <summary>
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string mjSyasyu { get; set; }

        /// <summary>
        /// 色
        /// </summary>
        [Column("MJ_COLOR")]
        public string mjColor { get; set; }

        /// <summary>
        /// 整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string noNoseiri { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        [Column("MJ_MOKUP")]
        public string mjMokUp { get; set; }

        /// <summary>
        /// 担当SC
        /// </summary>
        [Column("MJ_WTANTO")]
        public string MjWtanto { get; set; }
    }
}
