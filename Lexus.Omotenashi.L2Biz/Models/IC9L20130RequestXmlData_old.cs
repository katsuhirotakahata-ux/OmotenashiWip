using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Lexus.Omotenashi.L2Biz.Util;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// 顔認証受信IFの要求XMLをチェックし、有効な値を抽出して保持するデータクラス。
    /// </summary>
    public class IC9L20130RequestXmlData_old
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

        /// <summary>
        /// 顔認証情報のリスト
        /// </summary>
        public List<List<string>> KaoNinshoList { get; private set; }

        #endregion

        #region コンストラクタ

        public IC9L20130RequestXmlData_old(XDocument xmlDocument)
        {
            LoadData(xmlDocument);
            CheckData1();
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
            public static readonly string IdKaoTouroku = "004";

            /// <summary>
            /// 顔画像(S)パス
            /// </summary>
            public static readonly string MjKaoImageSPath = "005";

            /// <summary>
            /// 顔画像(L)パス
            /// </summary>
            public static readonly string MjKaoImageLPath = "006";
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {
            /// <summary>
            /// 送信日時
            /// </summary>
            public static readonly int TransmissionDate = 19;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 顔登録ID
            /// </summary>
            public static readonly int IdKaoTouroku = 10;

            /// <summary>
            /// 顔画像(S)パス
            /// </summary>
            public static readonly int MjKaoImageSPath = 256;

            /// <summary>
            /// 顔画像(L)パス
            /// </summary>
            public static readonly int MjKaoImageLPath = 256;
        }

        /// <summary>
        /// KaoNinshoInformationタグの必須項目チェック時の対象ID
        /// </summary>
        public static class CheckId
        {
            /// <summary>
            /// 会社コード
            /// </summary>
            public const int KaisyaCode = 0;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public const int TenpoCode = 1;

            /// <summary>
            /// 顔登録ID
            /// </summary>
            public const int IdKaoTouroku = 2;

            /// <summary>
            /// 顔画像(S)パス
            /// </summary>
            public const int MjKaoImageSPath = 3;

            /// <summary>
            /// 顔画像(L)パス
            /// </summary>
            public const int MjKaoImageLPath = 4;
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// XMLオブジェクトからプロパティに値を設定する
        /// </summary>
        /// <param name="dataXml">XMLオブジェクト</param>
        private void LoadData(XDocument dataXml)
        {
            // Headノードの値設定
            XElement headNode = WebServiceUtil.Track(dataXml, "Request", "Head");
            TransmissionDate = WebServiceUtil.Value(WebServiceUtil.Track(headNode, "TransmissionDate"));

            // Detailノードの値設定
            XElement detailNode = WebServiceUtil.Track(dataXml, "Request", "Detail");
            XElement kaoNinshoListNode = WebServiceUtil.Track(detailNode, "KaoNinshoList");
            XElement kaoNinshoInformationNode = WebServiceUtil.Track(kaoNinshoListNode, "KaoNinshoInformation");
            KaoNinshoList = new List<List<string>>();

            //KaoNinshoInformationノードの値設定
            while (true)
            {
                KaisyaCode = WebServiceUtil.Value(WebServiceUtil.Track(kaoNinshoInformationNode, "CdKaisya"));
                TenpoCode = WebServiceUtil.Value(WebServiceUtil.Track(kaoNinshoInformationNode, "CdTenpo"));
                IdKaoTouroku = WebServiceUtil.Value(WebServiceUtil.Track(kaoNinshoInformationNode, "IdKaoTouroku"));
                MjKaoImageSPath = WebServiceUtil.Value(WebServiceUtil.Track(kaoNinshoInformationNode, "MjKaoImageSPath"));
                MjKaoImageLPath = WebServiceUtil.Value(WebServiceUtil.Track(kaoNinshoInformationNode, "MjKaoImageLPath"));

                KaoNinshoList.Add(new List<string>()
                    {
                        KaisyaCode,
                        TenpoCode,
                        IdKaoTouroku,
                        MjKaoImageSPath,
                        MjKaoImageLPath
                    });
                //兄弟ノードが存在する場合は処理を繰り返す
                if (kaoNinshoInformationNode.NextNode != null)
                {
                    kaoNinshoInformationNode = (XElement)kaoNinshoInformationNode.NextNode;
                }
                else
                {
                    break;
                }
            }
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        /*public void CheckData()
        {
            // 送信日付
            WebServiceUtil.CheckItemValue(TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATE);

            // 会社コード
            WebServiceUtil.CheckItemValue(KaisyaCode, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(TenpoCode, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 顔登録ID
            WebServiceUtil.CheckItemValue(IdKaoTouroku, ItemID.IdKaoTouroku, WebServiceUtil.ItemType.MANDATORY, ItemSize.IdKaoTouroku, WebServiceUtil.ValueType.NUMERIC);

            // 顔画像(S)パス
            WebServiceUtil.CheckItemValue(MjKaoImageSPath, ItemID.MjKaoImageSPath, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageSPath, WebServiceUtil.ValueType.OTHER);

            // 顔画像(L)パス
            WebServiceUtil.CheckItemValue(MjKaoImageLPath, ItemID.MjKaoImageLPath, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageLPath, WebServiceUtil.ValueType.OTHER);
        }*/

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckData1()
        {
            // 送信日付
            WebServiceUtil.CheckItemValue(TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATE);

            foreach (List<string> list in KaoNinshoList)
            {
                foreach (string node in list)
                {

                    switch (list.IndexOf(node))
                    {
                        // 会社コード
                        case CheckId.KaisyaCode:
                            WebServiceUtil.CheckItemValue(node, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);
                            continue;
                        // 店舗コード
                        case CheckId.TenpoCode:
                            WebServiceUtil.CheckItemValue(node, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);
                            continue;
                        // 顔登録ID
                        case CheckId.IdKaoTouroku:
                            WebServiceUtil.CheckItemValue(node, ItemID.IdKaoTouroku, WebServiceUtil.ItemType.MANDATORY, ItemSize.IdKaoTouroku, WebServiceUtil.ValueType.NUMERIC);
                            continue;
                        // 顔画像(S)パス
                        case CheckId.MjKaoImageSPath:
                            WebServiceUtil.CheckItemValue(node, ItemID.MjKaoImageSPath, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageSPath, WebServiceUtil.ValueType.OTHER);
                            continue;
                        // 顔画像(L)パス
                        case CheckId.MjKaoImageLPath:
                            WebServiceUtil.CheckItemValue(node, ItemID.MjKaoImageLPath, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageLPath, WebServiceUtil.ValueType.OTHER);
                            continue;
                    }

                }
            }
        }

        #endregion
    }
}
