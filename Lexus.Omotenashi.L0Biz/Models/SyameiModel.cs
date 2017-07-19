using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SyameiModel
    {
        /// <summary>
        /// 車名名称漢字
        /// </summary>
        public string carName { get; set; }

        /// <summary>
        /// グレード名
        /// </summary>
        public string carGrade { get; set; }

        /// <summary>
        /// 品名
        /// </summary>
        public string carColor { get; set; }

        /// <summary>
        /// 連番
        /// </summary>
        public string seqNo { get; set; }
    }
}
