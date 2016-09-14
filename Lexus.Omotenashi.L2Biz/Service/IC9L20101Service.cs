using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.Entity;
using System;
using System.Globalization;
using System.Text;
using System.Xml;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// C9L20101_ナンバー通知API
    /// </summary>
    class IC9L20101Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20101Service
    {
        #region 定数
        /// <summary>
        /// 終了コード(正常終了)
        /// </summary>
        private const string NO_ERROR_CODE = "0";
        /// <summary>
        /// 終了コード(XML不正)
        /// </summary>
        private const string XML_ERROR = "-1";
        /// <summary>
        /// 終了コード(項目必須エラー)
        /// </summary>
        private const string FIELDREQUIRED_ERROR = "1";
        /// <summary>
        /// 終了コード(項目サイズエラー)
        /// </summary>
        private const string ITEMSIZE_ERROR = "3";
        /// <summary>
        /// 終了コード(値チェックエラー)
        /// </summary>
        private const string VALUE_EROR = "4";
        /// <summary>
        /// 終了コード(送信日時)
        /// </summary>
        private const string TRANSMISSION_DATE = "001";
        /// <summary>
        /// 終了コード(検知日時)
        /// </summary>
        private const string DD_KENCHI = "002";
        /// <summary>
        /// 終了コード(会社コード)
        /// </summary>
        private const string CD_KAISYA = "003";
        /// <summary>
        /// 終了コード(店舗コード)
        /// </summary>
        private const string CD_TENPO = "004";
        /// <summary>
        /// 終了コード(販売店コード)
        /// </summary>
        private const string CD_HANBAITN = "005";
        /// <summary>
        /// 終了コード(カメラコード)
        /// </summary>
        private const string CD_KAMERA = "006";
        /// <summary>
        /// 終了コード(車番エンジン認識陸支名称)
        /// </summary>
        private const string NO_RIKUSH = "007";
        /// <summary>
        /// 終了コード(車番エンジン認識車種区分)
        /// </summary>
        private const string NO_SYASYU = "008";
        /// <summary>
        /// 終了コード(車番エンジン認識業態コード)
        /// </summary>
        private const string NO_GYOTAI = "009";
        /// <summary>
        /// 終了コード(車番エンジン認識整理番号)
        /// </summary>
        private const string NO_SEIRI = "010";
        /// <summary>
        /// 終了コード(車種区分)
        /// </summary>
        private const string KB_SYASYU = "011";
        /// <summary>
        /// 終了コード(入出区分)
        /// </summary>
        private const string KB_INOUT = "012";
        #endregion

        #region プロパティ
        /// <summary>
        /// 日付のフォーマット
        /// </summary>
        private string FMT_DT
        {
            get { return "yyyy/MM/dd HH:mm:ss"; }
        }
        /// <summary>
        /// 項目種類
        /// </summary>
        enum DataMandatory
        {
            /// <summary>
            /// 必須項目
            /// </summary>
            MANDATORY,
            /// <summary>
            /// オプション項目
            /// </summary>
            OPTIONAL
        }
        /// <summary>
        /// データサイズ型
        /// </summary>
        enum DataSizeType
        {
            /// <summary>
            /// char
            /// </summary>
            CHAR,
            /// <summary>
            /// varchar2
            /// </summary>
            VARCHAR2
        }
        /// <summary>
        /// 値チェックタイプ
        /// </summary>
        enum ValueType
        {
            /// <summary>
            /// 日付
            /// </summary>
            DATE,
            /// <summary>
            /// 全角
            /// </summary>
            FULLWIDTH,
            /// <summary>
            /// 半角英数字(ゼロ埋めなし)
            /// </summary>
            HALFWIDTHALPHANUMERIC,
            /// <summary>
            /// 半角数字(ゼロ埋め無)
            /// </summary>
            HALFWIDTHNUMBERS,
            /// <summary>
            /// 車種区分
            /// </summary>
            KBSYASYU,
            /// <summary>
            /// 入出区分
            /// </summary>
            KBINOUT
        }
        /// <summary>
        /// 車種区分
        /// </summary>
        private string[] LIST_KB_SYASYU = { "0", "1", "2" };
        /// <summary>
        /// 入出区分
        /// </summary>
        private string[] LIST_KB_INOUT = { "1", "2", "3" };
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public IC9L20101Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion
        #region 公開関数
        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <returns>終了コード</returns>
        public string CheckInputData(XmlDocument xml)
        {
            try
            {
                // 送信日時がない場合
                if (!CheckFieldRequired(xml, "TransmissionDate", DataMandatory.MANDATORY))
                {
                    return FIELDREQUIRED_ERROR + TRANSMISSION_DATE;
                }
                // 送信日時が19桁でない場合
                if (!CheckItemSize(xml, "TransmissionDate", DataSizeType.CHAR, 19))
                {
                    return ITEMSIZE_ERROR + TRANSMISSION_DATE;
                }
                // 送信日時のフォーマットが"yyyy/mm/dd hh24:mi:ss"でない場合
                if (!CheckValue(xml, "TransmissionDate", ValueType.DATE))
                {
                    return VALUE_EROR + TRANSMISSION_DATE;
                }

                // 検知日時がない場合
                if (!CheckFieldRequired(xml, "DdKenchi", DataMandatory.MANDATORY))
                {
                    return FIELDREQUIRED_ERROR + DD_KENCHI;
                }
                // 検知日時が19桁でない場合
                if (!CheckItemSize(xml, "DdKenchi", DataSizeType.CHAR, 19))
                {
                    return ITEMSIZE_ERROR + DD_KENCHI;
                }
                // 検知日時のフォーマットが"yyyy/mm/dd hh24:mi:ss"でない場合
                if (!CheckValue(xml, "DdKenchi", ValueType.DATE))
                {
                    return VALUE_EROR + DD_KENCHI;
                }

                // 会社コードがない場合
                if (!CheckFieldRequired(xml, "CdKaisya", DataMandatory.MANDATORY))
                {
                    return FIELDREQUIRED_ERROR + CD_KAISYA;
                }
                // 会社コードが2桁でない場合
                if (!CheckItemSize(xml, "CdKaisya", DataSizeType.CHAR, 2))
                {
                    return ITEMSIZE_ERROR + CD_KAISYA;
                }

                // 店舗コードがない場合
                if (!CheckFieldRequired(xml, "CdTenpo", DataMandatory.MANDATORY))
                {
                    return FIELDREQUIRED_ERROR + CD_TENPO;
                }
                // 店舗コードが3桁でない場合
                if (!CheckItemSize(xml, "CdTenpo", DataSizeType.CHAR, 3))
                {
                    return ITEMSIZE_ERROR + CD_TENPO;
                }

                // 販売店コードがない場合
                if (!CheckFieldRequired(xml, "CdHanbaitn", DataMandatory.MANDATORY))
                {
                    return FIELDREQUIRED_ERROR + CD_HANBAITN;
                }
                // 販売店コードが5桁でない場合
                if (!CheckItemSize(xml, "CdHanbaitn", DataSizeType.CHAR, 5))
                {
                    return ITEMSIZE_ERROR + CD_HANBAITN;
                }

                // カメラコードがない場合
                if (!CheckFieldRequired(xml, "CdKamera", DataMandatory.MANDATORY))
                {
                    return FIELDREQUIRED_ERROR + CD_KAMERA;
                }
                // カメラコードが128桁より大きい場合
                if (!CheckItemSize(xml, "CdKamera", DataSizeType.VARCHAR2, 128))
                {
                    return ITEMSIZE_ERROR + CD_KAMERA;
                }

                // 車番エンジン認識陸支名称がない場合
                if (!CheckFieldRequired(xml, "NoRikush", DataMandatory.MANDATORY))
                {
                    return FIELDREQUIRED_ERROR + NO_RIKUSH;
                }
                // 車番エンジン認識陸支名称が5桁より大きい場合
                if (!CheckItemSize(xml, "NoRikush", DataSizeType.VARCHAR2, 5))
                {
                    return ITEMSIZE_ERROR + NO_RIKUSH;
                }
                // 車番エンジン認識陸支名称が全角でない場合
                if (!CheckValue(xml, "NoRikush", ValueType.FULLWIDTH))
                {
                    return VALUE_EROR + NO_RIKUSH;
                }

                // 車番エンジン認識車種区分がない場合
                if (!CheckFieldRequired(xml, "NoSyasyu", DataMandatory.MANDATORY))
                {
                    return FIELDREQUIRED_ERROR + NO_SYASYU;
                }
                // 車番エンジン認識車種区分が3桁より大きい場合
                if (!CheckItemSize(xml, "NoSyasyu", DataSizeType.VARCHAR2, 3))
                {
                    return ITEMSIZE_ERROR + NO_SYASYU;
                }
                // 車番エンジン認識車種区分が半角英数字(ゼロ埋め無)でない場合
                if (!CheckValue(xml, "NoSyasyu", ValueType.HALFWIDTHALPHANUMERIC))
                {
                    return VALUE_EROR + NO_SYASYU;
                }

                // 車番エンジン認識業態コードがない場合
                if (!CheckFieldRequired(xml, "NoGyotai", DataMandatory.MANDATORY))
                {
                    return FIELDREQUIRED_ERROR + NO_GYOTAI;
                }
                // 車番エンジン認識業態コードが3桁より大きい場合
                if (!CheckItemSize(xml, "NoGyotai", DataSizeType.VARCHAR2, 3))
                {
                    return ITEMSIZE_ERROR + NO_GYOTAI;
                }
                // 車番エンジン認識業態コードが全角でない場合
                if (!CheckValue(xml, "NoGyotai", ValueType.FULLWIDTH))
                {
                    return VALUE_EROR + NO_GYOTAI;
                }

                // 車番エンジン認識整理番号がない場合
                if (!CheckFieldRequired(xml, "NoSeiri", DataMandatory.MANDATORY))
                {
                    return FIELDREQUIRED_ERROR + NO_SEIRI;
                }
                // 車番エンジン認識整理番号が4桁より大きい場合
                if (!CheckItemSize(xml, "NoSeiri", DataSizeType.VARCHAR2, 4))
                {
                    return ITEMSIZE_ERROR + NO_SEIRI;
                }
                // 車番エンジン認識整理番号が半角数字(ゼロ埋め無)でない場合
                if (!CheckValue(xml, "NoSyasyu", ValueType.HALFWIDTHNUMBERS))
                {
                    return VALUE_EROR + KB_SYASYU;
                }

                // 車種区分の存在エラー
                if (!CheckFieldRequired(xml, "KbSyasyu", DataMandatory.OPTIONAL))
                {
                    return FIELDREQUIRED_ERROR + KB_SYASYU;
                }
                // 値が存在する場合のみ
                if (xml.GetElementsByTagName("KbSyasyu").Count > 0 &&
                    !string.IsNullOrEmpty(xml.GetElementsByTagName("KbSyasyu")[0].InnerText))
                {
                    // 車種区分が1桁でない場合
                    if (!CheckItemSize(xml, "KbSyasyu", DataSizeType.CHAR, 1))
                    {
                        return ITEMSIZE_ERROR + KB_SYASYU;
                    }
                    // 車種区分が正しくない場合
                    if (!CheckValue(xml, "KbSyasyu", ValueType.KBSYASYU))
                    {
                        return VALUE_EROR + KB_SYASYU;
                    }
                }

                // 入出区分の存在エラー
                if (!CheckFieldRequired(xml, "KbInOut", DataMandatory.OPTIONAL))
                {
                    return FIELDREQUIRED_ERROR + KB_INOUT;
                }
                // 値が存在する場合のみ
                if (xml.GetElementsByTagName("KbInOut").Count > 0 &&
                    !string.IsNullOrEmpty(xml.GetElementsByTagName("KbInOut")[0].InnerText))
                {
                    // 入出区分が1桁でない場合
                    if (!CheckItemSize(xml, "KbInOut", DataSizeType.CHAR, 1))
                    {
                        return ITEMSIZE_ERROR + KB_INOUT;
                    }
                    // 入出区分が正しくない場合
                    if (!CheckValue(xml, "KbInOut", ValueType.KBINOUT))
                    {
                        return VALUE_EROR + KB_INOUT;
                    }
                }
            }
            catch
            {
                // XML不正
                return XML_ERROR;
            }

            // 正常終了
            return NO_ERROR_CODE;
        }

        /// <summary>
        /// 受信ナンバーを来店通知_非通知車両と照合する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>来店通知_非通知車両情報の有無</returns>
        /// <remarks>true:該当有, false:該当無</remarks>
        public bool CheckNonNotificationVehicleInfo(string kaisyaCd, string tenpoCd, string rikusimKj, 
            string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            // データモデル作成
            TVWL208TEntity entity = new TVWL208TEntity();
            entity.CdKaisya = kaisyaCd;
            entity.CdTenpo = tenpoCd;
            entity.KjRikusim = rikusimKj;
            entity.KbNosyasyu = noSyasyuKb;
            entity.CdNogyotai = noGyotaiCd;
            entity.NoNoseiri = noSeiriNo;

            // 来店通知_非通知車両情報を取得
            int dt = this.DbContext.C9L20101Repository.GetNonNotificationVehicle(entity);

            if (dt < 1)
            {
                // 該当無
                return false;
            }

            // 該当有
            return true;
        }

        /// <summary>
        /// 受信ナンバーから「車両位置情報取得」APIを用いて情報取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>車両位置情報の有無</returns>
        /// <remarks>true:該当有, false:該当無</remarks>
        public bool CheckVisitVehicleInfo(string kaisyaCd, string tenpoCd, string rttCd)
        {
            // 車両位置情報取得APIを実行
            //TODO L3に車両位置情報取得APIが実装されたら呼び出す(現在0になっている箇所)
            int dt = 0;

            if (dt < 1)
            {
                // 該当無
            }

            // 該当有
            return true;
        }

        /// <summary>
        /// 来店通知情報の登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tohoFg">徒歩来店フラグ</param>
        /// <param name="kentiDt">検知日時</param>
        /// <param name="uketsikeDt">受付日時</param>
        /// <param name="rikusimKj">登録ＮＯ陸支名称</param>
        /// <param name="noSyasyuKb">登録ＮＯ車種区分</param>
        /// <param name="noGyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="noSeiriNo">登録ＮＯ整理番号</param>
        /// <param name="gKameraCd">ゲートカメラコード</param>
        /// <param name="syasyuKb">車種区分</param>
        /// <param name="rttKb">通知区分</param>
        /// <param name="ukestCd">受付ステータス</param>
        /// <param name="ukesyaCd">受付ユーザーID</param>
        /// <param name="sksisyaCd">データ作成ユーザーID</param>
        /// <param name="ksnsyaCd">データ更新ユーザーID</param>
        /// <param name="sksikinoCd">データ作成アプリID</param>
        /// <param name="ksnkinoCd">データ更新アプリID</param>
        /// <returns>処理結果</returns>
        public int CreateNonNotificationVehicleInfo(string kaisyaCd, string tenpoCd, string tohoFg, 
            DateTime kentiDt, DateTime uketsikeDt, string rikusimKj, string noSyasyuKb, string noGyotaiCd, 
            string noSeiriNo, string gKameraCd, string syasyuKb, string rttKb, string ukestCd, string ukesyaCd, 
            string sksisyaCd, string ksnsyaCd, string sksikinoCd, string ksnkinoCd)
        {
            // データモデル作成
            TVWL201TEntity entity = new TVWL201TEntity();
            entity.CdKaisya = kaisyaCd;
            entity.CdTenpo = tenpoCd;
            entity.FgToho = tohoFg;
            entity.DtKenti = kentiDt;
            entity.DtUketsike = uketsikeDt;
            entity.KjRikusim = rikusimKj;
            entity.KbNosyasyu = noSyasyuKb;
            entity.CdNogyotai = noGyotaiCd;
            entity.NoNoseiri = noSeiriNo;
            entity.CdGkamera = gKameraCd;
            entity.KbSyasyu = syasyuKb;
            entity.KbRtt = rttKb;
            entity.CdUkest = ukestCd;
            entity.CdUkesya = ukesyaCd;
            entity.CdSksisya = sksisyaCd;
            entity.CdKsnsya = ksnsyaCd;
            entity.CdKsnkino = sksikinoCd;
            entity.CdKsnkino = ksnkinoCd;

            // 非通知車両IDを取得
            entity.CdRtt = this.DbContext.C9L20101Repository.GetRttCd();

            // 非通知車両情報の登録
            int result = this.DbContext.C9L20101Repository.GetNonNotificationVehicle(entity);
            
            return result;
        }
        #endregion

        #region 非公開関数
        /// <summary>
        /// 項目必須チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="data">チェック項目</param>
        /// <param name="dataType">項目種類</param>
        /// <returns>チェック結果(true:項目あり, false:項目なし)</returns>
        private bool CheckFieldRequired(XmlDocument xml, string data, DataMandatory dataType)
        {
            switch (dataType)
            {
                case DataMandatory.MANDATORY:
                    // 必須項目の場合
                    if (xml.GetElementsByTagName(data).Count == 0 ||
                        (xml.GetElementsByTagName(data).Count > 0 &&
                        string.IsNullOrEmpty(xml.GetElementsByTagName(data)[0].InnerText)))
                    {
                        // 項目なしの場合
                        return false;
                    }
                    break;
                case DataMandatory.OPTIONAL:
                    // オプション項目の場合
                    if (xml.GetElementsByTagName(data).Count == 0)
                    {
                        // 項目タグなしの場合
                        return false;
                    }
                    break;
                default:
                    // その他の場合
                    return false;
            }
            // 項目ありの場合
            return true;
        }

        /// <summary>
        /// 項目サイズチェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="dataItem">チェック項目</param>
        /// <param name="dataType">チェック対象型</param>
        /// <param name="size">チェック対象サイズ</param>
        /// <returns>チェック結果(true:サイズ異常なし, false:サイズ異常あり)</returns>
        private bool CheckItemSize(XmlDocument xml, string dataItem, DataSizeType dataType, int size)
        {
            switch (dataType)
            {
                case DataSizeType.CHAR:
                    // charの場合
                    if (xml.GetElementsByTagName(dataItem)[0].InnerText.Length != size)
                    {
                        return false;
                    }
                    break;
                case DataSizeType.VARCHAR2:
                    // varchar2の場合
                    if (xml.GetElementsByTagName(dataItem)[0].InnerText.Length > size)
                    {
                        return false;
                    }
                    break;
                default:
                    // その他の場合
                    return false;
            }

            // サイズ異常なし
            return true;
        }

        /// <summary>
        /// 値チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="dataItem">チェック項目</param>
        /// <param name="dataType">値チェックタイプ</param>
        /// <returns>チェック結果(true:値に異常なし, false:値に異常あり)</returns>
        private bool CheckValue(XmlDocument xml, string dataItem, ValueType dataType)
        {
            switch (dataType)
            {
                case ValueType.DATE:
                    // 日付のフォーマット
                    bool result;
                    DateTime date;
                    result = DateTime.TryParseExact(
                        xml.GetElementsByTagName(dataItem)[0].InnerText, FMT_DT,
                        DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None, out date);
                    // 日付の有効性
                    if (result)
                    {
                        if ((DateTime.MinValue.Year > date.Year) || (date.Year > DateTime.MaxValue.Year))
                        {
                            return false;
                        }

                        if ((DateTime.MinValue.Month > date.Month) || (date.Month > DateTime.MaxValue.Month))
                        {
                            return false;
                        }

                        int iLastDay = DateTime.DaysInMonth(date.Year, date.Month);

                        if ((DateTime.MinValue.Day > date.Day) || (date.Day > iLastDay))
                        {
                            return false;
                        }
                    }
                    return result;
                case ValueType.FULLWIDTH:
                    // 全角
                    if ((xml.GetElementsByTagName(dataItem)[0].InnerText.Length * 2)
                        != Encoding.GetEncoding("Shift-JIS")
                        .GetByteCount(xml.GetElementsByTagName(dataItem)[0].InnerText))
                    {
                        return false;
                    }
                    break;
                case ValueType.HALFWIDTHALPHANUMERIC:
                    // 半角英数字
                    if (System.Text.RegularExpressions.Regex.IsMatch(
                        xml.GetElementsByTagName(dataItem)[0].InnerText, @"^[0-9a-zA-Z]+$"))
                    {
                        break;
                    }
                    return false;
                case ValueType.HALFWIDTHNUMBERS:
                    // 半角数字(ゼロ埋め無)
                    if (System.Text.RegularExpressions.Regex.IsMatch(
                        xml.GetElementsByTagName(dataItem)[0].InnerText, @"^[0-9]+$"))
                    {
                        break;
                    }
                    return false;
                case ValueType.KBSYASYU:
                    // 車種区分
                    if (Array.IndexOf(LIST_KB_SYASYU, xml.GetElementsByTagName(dataItem)[0].InnerText) < 0)
                    {
                        return false;
                    }
                    break;
                case ValueType.KBINOUT:
                    // 入出区分
                    if (Array.IndexOf(LIST_KB_INOUT, xml.GetElementsByTagName(dataItem)[0].InnerText) < 0)
                    {
                        return false;
                    }
                    break;
                default:
                    // その他の場合
                    return false;
            }
            // 値に異常なし
            return true;
        }
        #endregion
    }
}
