namespace Lexus.Omotenashi.BC9L09906Biz.Models
{
    /// <summary>
    /// IC9L09911_ai21運用情報連携登録IFのXMLのIFクラス
    /// </summary>
    /// <remarks>リクエスト用のXML情報を格納するクラス</remarks>
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L09911RequestXml
    {
        /// <summary>
        /// Headタグの定義
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        private RootHead outHead;

        /// <summary>
        /// Detailタグの定義
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        private RootDetail outDetail;

        /// <summary>
        /// Headタグ用プロパティ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        public RootHead Head
        {
            get { return outHead; }
            set { outHead = value; }
        }

        /// <summary>
        /// Detailタグ用プロパティ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        public RootDetail Detail
        {
            get { return outDetail; }
            set { outDetail = value; }
        }

        /// <summary>
        /// Headタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class RootHead
        {
            /// <summary>
            /// TransmissionDateタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            private string outTransmissionDate;

            /// <summary>
            /// TransmissionDateタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            public string TransmissionDate
            {
                get { return outTransmissionDate; }
                set { outTransmissionDate = value; }
            }
        }

        /// <summary>
        /// Detailタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class RootDetail
        {
            #region 非公開変数

            /// <summary>
            /// ConnectionStatusタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ConnectionStatus", IsNullable = false)]
            private string outConnectionStatus;

            /// <summary>
            /// UpdateDateタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "UpdateDate", IsNullable = false)]
            private string outUpdateDate;

            /// <summary>
            /// CdHanbaitenタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdHanbaiten", IsNullable = false)]
            private string outCdHanbaiten;

            #endregion

            #region 公開プロパティ

            /// <summary>
            /// ConnectionStatusタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "ConnectionStatus", IsNullable = false)]
            public string ConnectionStatus
            {
                get { return outConnectionStatus; }
                set { outConnectionStatus = value; }
            }

            /// <summary>
            /// UpdateDateタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "UpdateDate", IsNullable = false)]
            public string UpdateDate
            {
                get { return outUpdateDate; }
                set { outUpdateDate = value; }
            }

            /// <summary>
            /// CdHanbaitenタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdHanbaiten", IsNullable = false)]
            public string CdHanbaiten
            {
                get { return outCdHanbaiten; }
                set { outCdHanbaiten = value; }
            }

            #endregion
        }

    }
}
