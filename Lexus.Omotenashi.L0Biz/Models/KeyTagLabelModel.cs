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
        /// 待ち外出
        /// </summary>
        public string MjMatiGaisyutu { get; set; }


        /// <summary>
        /// 来店時間
        /// </summary>
        public string MjRaiten { get; set; }

        /// <summary>
        /// 戻り時間
        /// </summary>
        public string MjModori { get; set; }


        /// <summary>
        /// 留意事項
        /// </summary>
        public string MjRyuui1 { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        public string MjRyuui2 { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        public string MjRyuui3 { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        public string MjRyuui4 { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        public string MjRyuui5 { get; set; }


        /// <summary>
        /// ご用命
        /// </summary>
        public string MjGoyomei1 { get; set; }

        /// <summary>
        /// ご用命
        /// </summary>
        public string MjGoyomei2 { get; set; }

        /// <summary>
        /// ご用命
        /// </summary>
        public string MjGoyomei3 { get; set; }

        /// <summary>
        /// ご用命
        /// </summary>
        public string MjGoyomei4 { get; set; }

        /// <summary>
        /// ご用命
        /// </summary>
        public string MjGoyomei5 { get; set; }
    }
}
