using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.Common.Constant
{
    /// <summary>
    /// L0定数クラス
    /// </summary>
    public class L0Constant
    {
        #region おもてなし_顧客基本(TVWL010T) 定数値
        
        /// <summary>
        /// おもてなし_顧客基本クラス
        /// </summary>
        public static class TVWL010TConst
        {
            /// <summary>
            /// 性別
            /// </summary>
            public static class KB_SEX
            {
                /// <summary>
                /// 男
                /// </summary>
                public static readonly string Male = "1";

                /// <summary>
                /// 女
                /// </summary>
                public static readonly string Female = "2";
                
                /// <summary>
                /// その他法人
                /// </summary>
                public static readonly string OtherCorporation = "3";

                /// <summary>
                /// 未設定
                /// </summary>
                public static readonly string NotSet = "9";
            }

        }

        #endregion

        #region 顧客関連性(TVWL013T) 定数値

        /// <summary>
        /// 顧客関連性クラス
        /// </summary>
        public static class TVWL013TConst
        {
            /// <summary>
            /// 続柄区分
            /// </summary>
            public static class KB_ZOKUGARA
            {
                /// <summary>
                /// ご本人
                /// </summary>
                public static readonly string Principal = "0";

                /// <summary>
                /// 配偶者
                /// </summary>
                public static readonly string Spouse = "1";

                /// <summary>
                /// お子様
                /// </summary>
                public static readonly string Child = "2";

                /// <summary>
                /// ご両親
                /// </summary>
                public static readonly string Parents = "3";

                /// <summary>
                /// ご友人
                /// </summary>
                public static readonly string Friend = "4";

                /// <summary>
                /// その他
                /// </summary>
                public static readonly string Other = "9";
            }
        }

        #endregion
    }
}
