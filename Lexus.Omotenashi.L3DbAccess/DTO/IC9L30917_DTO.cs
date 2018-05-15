﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// IC9L30917_予約情報取得DTO
    /// </summary>
    public class IC9L30917ServiceWashReserveInfoDataDTO
    {
        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public string cdYoyaku { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string cdVcl { get; set; }
    }

    /// <summary>
    /// IC9L30917_洗車枠取得DTO
    /// </summary>
    public class IC9L30917WashFrameInfoDataDTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public string cdRtt { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string cdVcl { get; set; }

        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string ddWashPlan { get; set; }

        /// <summary>
        /// 洗車No.
        /// </summary>
        [Column("NO_WASH")]
        public string noWash { get; set; }
    }
}
