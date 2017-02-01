using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;

namespace Lexus.Omotenashi.L3DbAccess.DTO.Matser
{
    public class StaffActionM_DTO : BaseDTO
    {
        /// <summary>
        /// 行動区分
        /// </summary>
        public const string KB_ACTION = "KB_ACTION";
        /// <summary>
        /// 行動名称
        /// </summary>
        public const string MJ_ACTION = "MJ_ACTION";
        /// <summary>
        /// 色区分
        /// </summary>
        public const string KB_COLOR = "KB_COLOR";
        /// <summary>
        /// 表示順
        /// </summary>
        public const string NO_ORDER = "NO_ORDER";
        /// <summary>
        /// 詳細項目1
        /// </summary>
        public const string KB_DETAIL1 = "KB_DETAIL1";
        /// <summary>
        /// 詳細項目2
        /// </summary>
        public const string KB_DETAIL2 = "KB_DETAIL2";

        /// <summary>
        /// 行動区分
        /// </summary>
        [Column(KB_ACTION)]
        public string KbAction { get; set; }

        /// <summary>
        /// 行動名称
        /// </summary>
        [Column(MJ_ACTION)]
        public string MjAction { get; set; }

        /// <summary>
        /// 色区分
        /// </summary>
        [Column(KB_COLOR)]
        public string KbColor { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column(NO_ORDER)]
        public int NoOrder { get; set; }

        /// <summary>
        /// 詳細項目1
        /// </summary>
        [Column(KB_DETAIL1)]
        public string KbDetail1 { get; set; }

        /// <summary>
        /// 詳細項目2
        /// </summary>
        [Column(KB_DETAIL2)]
        public string KbDetail2 { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public StaffActionM_DTO(string funcId, string user)
            : base("TVWL313M", funcId, user)
        {
        }

        public StaffActionM_DTO()
            : base("TVWL313M", string.Empty, string.Empty)
        {
        }
    }
}

