using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class UserInfo
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        public string CdSyain { get; set; }

        /// <summary>
        /// 社員名
        /// </summary>
        public string KjSyainMei { get; set; }

        /// <summary>
        /// 所属店舗
        /// </summary>
        public string CdSyozoTen { get; set; }

        /// <summary>
        /// ディーラーコード
        /// </summary>
        public string CdDealer { get; set; }

        /// <summary>
        /// パスワード
        /// </summary>
        public string MjPassword { get; set; }

        // おもてなし-1004 y.abe 2019/06/04 START
        /// <summary>
        /// レクサス店
        /// </summary>
        public bool IsLexus { get; set; }
        // おもてなし-1004 y.abe 2019/06/04 END

        /// <summary>
        /// 最新更新日
        /// </summary>
        public DateTime DdSaisinUp { get; set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        public string CdHanbaiten { get; set; }
    }
}
