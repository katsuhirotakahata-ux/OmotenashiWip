using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class KeyTagLabelModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public KeyTagLabelModel()
        {
        }

        /// <summary>
        /// お客様名
        /// </summary>
        public string KjOkyakum { get; set; }

        /// <summary>
        /// 車名
        /// </summary>
        public string MjSyasyu { get; set; }

        /// <summary>
        /// 登録NO整理番号
        /// </summary>
        public string NoSeiri { get; set; }

        /// <summary>
        /// 来店目的
        /// </summary>
        public string MjRtmokuteki { get; set; }

        /// <summary>
        /// 来店日
        /// </summary>
        public string MjRaitenDate { get; set; }

        /// <summary>
        /// 来店時間
        /// </summary>
        public string MjRaitenTime { get; set; }

        /// <summary>
        /// QRCode
        /// </summary>
        public byte[] QRCode { get; set; }
    }
}
