using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Lexus.Omotenashi.L2Biz.Util;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 顔認証受信IFの要求XMLをチェックし、有効な値を抽出して保持するデータクラス。
    /// </summary>
    public class IC9L20130RequestXmlData
    {
        #region 公開プロパティ

        /// <summary>
        /// 送信日付
        /// </summary>
        public string TransmissionDate { get; private set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string KaisyaCode { get; private set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string TenpoCode { get; private set; }

        /// <summary>
        /// 顔登録ID
        /// </summary>
        public string IdKaoTouroku { get; private set; }

        /// <summary>
        /// 顔画像(S)パス
        /// </summary>
        public string MjKaoImageSPath { get; private set; }

        /// <summary>
        /// 顔画像(L)パス
        /// </summary>
        public string MjKaoImageLPath { get; private set; }

        #endregion

        #region コンストラクタ


        public IC9L20130RequestXmlData(XDocument xmlDocument)
        {
            //LoadData(xmlDocument);
            //CheckData();
        }

        #endregion

        #region 公開定数

        /// <summary>
        /// 入力XML共通の属性項目ごとのエラーコード
        /// </summary>
        public static class ItemID
        {
            /// <summary>
            /// 送信日時
            /// </summary>
            public static readonly string TransmissionDate = "001";

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly string KaisyaCode = "002";

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly string TenpoCode = "003";

            /// <summary>
            /// 顔登録ID
            /// </summary>
            public static readonly string KaotourokuId = "004";
        }



        #endregion

    }
}
