using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 店内エリア情報を保持するデータクラス
    /// </summary>
    public class IC9L30919WashInfoData
    {
        /// <summary>
        /// 洗車チップの名称
        /// </summary>
        public string mjWashChip { get; set; }

        /// <summary>
        /// 洗車チップの区分
        /// </summary>
        public string kbWashChip { get; set; }

        /// <summary>
        /// 待ち時間を表す数字
        /// </summary>
        public int noWaitTime { get; set; }

        /// <summary>
        /// RFタグに書き込まれた番号
        /// </summary>
        public string RFTagNo { get; set; }

        /// <summary>
        /// 引渡日時(SMBのときのみ出力、形式：yyyy/mm/dd hh24:mi:ss)
        /// </summary>
        public string Sgyoed { get; set; }

        /// <summary>
        /// SMBの実績ステータス( 0:未完了　1：完了)
        /// </summary>
        public string SMBStatus { get; set; }
    }
}
