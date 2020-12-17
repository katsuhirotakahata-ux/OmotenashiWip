using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// カメラ設置場所一覧取得IFの要求XMLをチェックし、有効な値を抽出して保持するデータクラス。
    /// </summary>
    public class IC9L20101RequestXmlData
    {
        #region 公開プロパティ

        /// <summary>
        /// 送信日付
        /// </summary>
        public string TransmissionDate { get; private set; }

        /// <summary>
        /// 検知日時
        /// </summary>
        public string DdKenchi { get; private set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; private set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; private set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        public string CdHanbaitn { get; private set; }

        /// <summary>
        /// カメラコード
        /// </summary>
        public string CdKamera { get; private set; }

        /// <summary>
        /// 車番エンジン認識陸支名称
        /// </summary>
        public string NoRikush { get; private set; }

        /// <summary>
        /// 車番エンジン認識車種区分
        /// </summary>
        public string NoSyasyu { get; private set; }

        /// <summary>
        /// 車番エンジン認識業態コード
        /// </summary>
        public string NoGyotai { get; private set; }

        /// <summary>
        /// 車番エンジン認識整理番号
        /// </summary>
        public string NoSeiri { get; private set; }

        /// <summary>
        /// 車種区分
        /// </summary>
        public string KbSyasyu { get; private set; }

        /// <summary>
        /// 入出区分
        /// </summary>
        public string KbInOut { get; private set; }
        
        /// <summary>
        /// 車両画像ファイル名
        /// </summary>
        public string VclPicNm { get; private set; }

        #endregion
        
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// XMLオブジェクトを受け取り、値のチェック・抽出を行い、プロパティに保持する。
        /// </summary>
        public IC9L20101RequestXmlData(XDocument xmlDocument)
        {
            LoadData(xmlDocument);
            CheckData();
            CheckContainQuestionMark();
        }

        #endregion

        #region 公開定数
        /// <summary>
        /// 入力XML共通の属性項目ごとのエラーコード
        /// </summary>
        public static class ItemID
        {
            /// <summary>
            /// 送信日付
            /// </summary>
            public static readonly string TransmissionDate = "001";

            /// <summary>
            /// 検知日時
            /// </summary>
            public static readonly string DdKenchi = "002";

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly string CdKaisya = "003";

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly string CdTenpo = "004";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string CdHanbaitn = "005";

            /// <summary>
            /// カメラコード
            /// </summary>
            public static readonly string CdKamera = "006";

            /// <summary>
            /// 車番エンジン認識陸支名称
            /// </summary>
            public static readonly string NoRikush = "007";

            /// <summary>
            /// 車番エンジン認識車種区分
            /// </summary>
            public static readonly string NoSyasyu = "008";

            /// <summary>
            /// 車番エンジン認識業態コード
            /// </summary>
            public static readonly string NoGyotai = "009";

            /// <summary>
            /// 車番エンジン認識整理番号
            /// </summary>
            public static readonly string NoSeiri = "010";

            /// <summary>
            /// 車種区分
            /// </summary>
            public static readonly string KbSyasyu = "011";

            /// <summary>
            /// 入出区分
            /// </summary>
            public static readonly string KbInOut = "012";

            /// <summary>
            /// 車両画像ファイル名
            /// </summary>
            public static readonly string VclPicNm = "013";
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {

            /// <summary>
            /// 送信日付
            /// </summary>
            public static readonly int TransmissionDate = 19;

            /// <summary>
            /// 検知日時
            /// </summary>
            public static readonly int DdKenchi = 19;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int CdKaisya = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int CdTenpo = 3;

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly int CdHanbaitn = 5;

            /// <summary>
            /// カメラコード
            /// </summary>
            public static readonly int CdKamera = 128;

            /// <summary>
            /// 車番エンジン認識陸支名称
            /// </summary>
            public static readonly int NoRikush = 8;

            /// <summary>
            /// 車番エンジン認識車種区分
            /// </summary>
            public static readonly int NoSyasyu = 3;

            /// <summary>
            /// 車番エンジン認識業態コード
            /// </summary>
            public static readonly int NoGyotai = 1;

            /// <summary>
            /// 車番エンジン認識整理番号
            /// </summary>
            public static readonly int NoSeiri = 4;

            /// <summary>
            /// 車種区分
            /// </summary>
            public static readonly int KbSyasyu = 1;

            /// <summary>
            /// 入出区分
            /// </summary>
            public static readonly int KbInOut = 1;

            /// <summary>
            /// 車両画像ファイル名
            /// </summary>
            public static readonly int VclPicNm = 256;
        }
        
        /// <summary>
        /// 車種区分
        /// </summary>
        public static class SyasyuKbn
        {
            /// <summary>
            /// 自家用車
            /// </summary>
            public static readonly string PrivateCar = "1";

            /// <summary>
            /// 事業用車
            /// </summary>
            public static readonly string CommercialCar = "2";

            /// <summary>
            /// 不明
            /// </summary>
            public static readonly string Unknown = "0";

            /// <summary>
            /// 車種区分の取りうる値の範囲
            /// </summary>
            public static string[] Range
            {
                get
                {
                    return new string[] { PrivateCar, CommercialCar, Unknown };
                }
            }
        }

        /// <summary>
        /// 入出区分
        /// </summary>
        public static class InOutKbn
        {
            /// <summary>
            /// IN
            /// </summary>
            public static readonly string In = "1";

            /// <summary>
            /// OUT
            /// </summary>
            public static readonly string Out = "2";

            /// <summary>
            /// 不明
            /// </summary>
            public static readonly string Unknown = "3";

            /// <summary>
            /// 入出区分の取りうる値の範囲
            /// </summary>
            public static string[] Range
            {
                get
                {
                    return new string[] { In, Out, Unknown };
                }
            }
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// XMLオブジェクトからプロパティに値を設定する。
        /// </summary>
        /// <param name="dataXml">XMLオブジェクト</param>
        private void LoadData(XDocument dataXml)
        {
            // Headノードの値設定
            XElement headNode = WebServiceUtil.Track(dataXml, "Request", "Head");
            TransmissionDate = WebServiceUtil.Value(WebServiceUtil.Track(headNode, "TransmissionDate"));

            // Detailノードの値設定
            XElement detailNode = WebServiceUtil.Track(dataXml, "Request", "Detail");
            DdKenchi = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "DdKenchi"));
            CdKaisya = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdKaisya"));
            CdTenpo = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdTenpo")).PadRight(3,' ');
            CdHanbaitn = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdHanbaitn"));
            CdKamera = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "CdKamera"));
            NoRikush = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "NoRikush"));
            NoSyasyu = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "NoSyasyu"));
            NoGyotai = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "NoGyotai"));
            NoSeiri = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "NoSeiri"));
            KbSyasyu = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "KbSyasyu"));
            KbInOut = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "KbInOut"));
            VclPicNm = WebServiceUtil.Value(WebServiceUtil.Track(detailNode, "VclPicNm"));
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする。
        /// </summary>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        private void CheckData()
        {
            // 送信日付
            WebServiceUtil.CheckItemValue(TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            // 検知日時
            WebServiceUtil.CheckItemValue(DdKenchi, ItemID.DdKenchi, WebServiceUtil.ItemType.MANDATORY, ItemSize.DdKenchi, WebServiceUtil.ValueType.DATETIME);

            // 会社コード
            WebServiceUtil.CheckItemValue(CdKaisya, ItemID.CdKaisya, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdKaisya, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(CdTenpo, ItemID.CdTenpo, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdTenpo, WebServiceUtil.ValueType.OTHER);

            // 販売店コード
            WebServiceUtil.CheckItemValue(CdHanbaitn, ItemID.CdHanbaitn, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdHanbaitn, WebServiceUtil.ValueType.OTHER);

            // カメラコード
            WebServiceUtil.CheckItemValue(CdKamera, ItemID.CdKamera, WebServiceUtil.ItemType.MANDATORY, ItemSize.CdKamera, WebServiceUtil.ValueType.OTHER);

            // 車番エンジン認識陸支名称
            WebServiceUtil.CheckItemValue(NoRikush, ItemID.NoRikush, WebServiceUtil.ItemType.MANDATORY, ItemSize.NoRikush, WebServiceUtil.ValueType.FULLWIDTH);

            // 車番エンジン認識車種区分
            WebServiceUtil.CheckItemValue(NoSyasyu, ItemID.NoSyasyu, WebServiceUtil.ItemType.MANDATORY, ItemSize.NoSyasyu, WebServiceUtil.ValueType.HALFWIDTHALPHANUMERIC);

            // 車番エンジン認識業態コード
            WebServiceUtil.CheckItemValue(NoGyotai, ItemID.NoGyotai, WebServiceUtil.ItemType.MANDATORY, ItemSize.NoGyotai, WebServiceUtil.ValueType.OTHER);

            // 車番エンジン認識整理番号
            WebServiceUtil.CheckItemValue(NoSeiri, ItemID.NoSeiri, WebServiceUtil.ItemType.MANDATORY, ItemSize.NoSeiri, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

            // 車種区分
            WebServiceUtil.CheckItemValue(KbSyasyu, ItemID.KbSyasyu, WebServiceUtil.ItemType.OPTIONAL, ItemSize.KbSyasyu, WebServiceUtil.ValueType.RANGE, SyasyuKbn.Range);

            // 入出区分
            WebServiceUtil.CheckItemValue(KbInOut, ItemID.KbInOut, WebServiceUtil.ItemType.OPTIONAL, ItemSize.KbInOut, WebServiceUtil.ValueType.RANGE, InOutKbn.Range);

            // 車両画像ファイル名
            WebServiceUtil.CheckItemValue(VclPicNm, ItemID.VclPicNm, WebServiceUtil.ItemType.OPTIONAL, ItemSize.VclPicNm, WebServiceUtil.ValueType.OTHER);
        }

        private void CheckContainQuestionMark()
        {
            if (NoGyotai.Contains("？") || NoGyotai.Contains("?"))
            {
                Log.Info(string.Format(WebServiceUtil.ErrorTypeMessage.Check + WebServiceUtil.ErrorType.Check + ItemID.NoGyotai + "<Target:{0}, ItemCode:{1}, ValueType:{2}>", NoGyotai, ItemID.NoGyotai, WebServiceUtil.ValueType.OTHER));
                throw new WebServiceException(WebServiceUtil.ErrorType.Check + ItemID.NoGyotai, WebServiceUtil.ErrorTypeMessage.Check);
            }
        }

        #endregion
    }
}
