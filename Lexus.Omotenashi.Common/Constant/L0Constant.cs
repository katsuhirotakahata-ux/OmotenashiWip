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
        #region おもてなし_顧客基本(TVWL010T) 定数値

        /// <summary>
        /// おもてなし_車両基本クラス
        /// </summary>
        public static class TVWL011TConst
        {
            /// <summary>
            /// データ取得先区分
            /// </summary>
            public static class KB_SYUTOKU
            {
                /// <summary>
                /// 基幹
                /// </summary>
                public static readonly string Kikan = "1";

                /// <summary>
                /// おもてなし
                /// </summary>
                public static readonly string Omtns = "0";
            }

        }

        #endregion

        #region おもてなし_留意事項(TVWL012T) 定数値

        /// <summary>
        /// おもてなし_留意事項クラス
        /// </summary>
        public static class TVWL012TConst
        {
            /// <summary>
            /// 工程コード
            /// </summary>
            public static class CD_KOTEI
            {
                /// <summary>
                /// 出迎え
                /// </summary>
                public static readonly string DEMUKAE = "1";

                /// <summary>
                /// 店内
                /// </summary>
                public static readonly string TENNAI = "2";

                /// <summary>
                /// 回送
                /// </summary>
                public static readonly string KAISO = "3";

                /// <summary>
                /// 引渡し
                /// </summary>
                public static readonly string HIKIWATASHI = "4";

                /// <summary>
                /// 共通
                /// </summary>
                public static readonly string KYOTSU = "5";
            }

            /// <summary>
            /// 複製フラグ
            /// </summary>
            public static class KB_COPY
            {
                /// <summary>
                /// 複製元
                /// </summary>
                public static readonly string ORIG = "0";

                /// <summary>
                /// 複製データ
                /// </summary>
                public static readonly string COPY = "1";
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

        #region ご用命リスト(TVWL021T) 定数値

        /// <summary>
        /// ご用命リストクラス
        /// </summary>
        public static class TVWL021TConst
        {
            /// <summary>
            /// ステータス
            /// </summary>
            public static class CD_STATUS
            {
                /// <summary>
                /// 有効
                /// </summary>
                public static readonly string Effectiveness = "00";

                /// <summary>
                /// 完了
                /// </summary>
                public static readonly string Complete = "90";
            }

            /// <summary>
            /// ステータス
            /// </summary>
            public static class KB_GOYOMEI
            {
                /// <summary>
                /// SMBメモ
                /// </summary>
                public static readonly string SmbMemo = "1";

                /// <summary>
                /// SMBその他ご用命
                /// </summary>
                public static readonly string SmbEtcGoyomei = "2";

                /// <summary>
                /// 予約
                /// </summary>
                public static readonly string Reservation = "3";

                /// <summary>
                /// 来店
                /// </summary>
                public static readonly string Comstore = "4";
            }

            /// <summary>
            /// 予約削除区分
            /// </summary>
            public static class KB_DELRESERVE
            {
                /// <summary>
                /// 未削除:0
                /// </summary>
                public static readonly string Alive = "0";

                /// <summary>
                /// 削除済:1
                /// </summary>
                public static readonly string Delete = "1";
            }

            /// <summary>
            /// ご用命コード
            /// </summary>
            public static class CD_GOYOMEI
            {
                public static readonly string Flee = "0  ";
            }

        }

        #endregion

        #region 申し送りリスト(TVWL022T) 定数値

        /// <summary>
        /// 申し送りリストクラス
        /// </summary>
        public static class TVWL022TConst
        {
            /// <summary>
            /// 通知区分
            /// </summary>
            public static class KB_TUTI
            {
                /// <summary>
                /// 今回のみ
                /// </summary>
                public static readonly string OnlyThisTime = "10";

                /// <summary>
                /// 期間指定
                /// </summary>
                public static readonly string PeriodDesignation = "20";

                /// <summary>
                /// 毎回
                /// </summary>
                public static readonly string EveryTime = "30";
            }

            /// <summary>
            /// ステータス
            /// </summary>
            public static class CD_STATUS
            {
                /// <summary>
                /// 有効
                /// </summary>
                public static readonly string Effectiveness = "00";

                /// <summary>
                /// 用済み
                /// </summary>
                public static readonly string Done = "10";

                /// <summary>
                /// 完了
                /// </summary>
                public static readonly string Complete = "90";

                /// <summary>
                /// 完了(用済み)
                /// </summary>
                public static readonly string DoneComplete = "91";
            }

            /// <summary>
            /// ご用命コード
            /// </summary>
            public static class CD_MOUSI
            {
                public static readonly string Flee = "0  ";
            }
        }

        #endregion

        #region システムURLマスタ取得API(TVWL037M) 定数値
        /// <summary>
        /// システムURLマスタ取得APIクラス
        /// </summary>
        public static class TVWL037MConst
        {
            /// <summary>
            /// 店舗共通
            /// </summary>
            public static readonly string CommonTenpoCode = "   ";

            /// <summary>
            /// URL区分
            /// </summary>
            public static class KB_URL
            {
                /// <summary>
                /// 入庫連携
                /// </summary>
                public static readonly string NyuukoRenkei = "01";

                /// <summary>
                /// 車番認識端末URL
                /// </summary>
                public static readonly string ShabanNinshikiTanmatuUrl = "04";

                /// <summary>
                /// ポータルサイトURL
                /// </summary>
                public static readonly string PortalUrl = "90";
            }
        }


        #endregion


        #region 設定値マスタ(TVWL003M) 定数値

        /// <summary>
        /// 設定値マスタクラス
        /// </summary>
        public static class TVWL003MConst
        {
            /// <summary>
            /// L0関連設定値
            /// </summary>
            public static class L0
            {
                /// <summary>
                /// 業務ブロックコード
                /// </summary>
                public static readonly string CdGmBlock = "L00";

                /// <summary>
                /// ウォッチお出迎え機能有効フラグ
                /// </summary>
                public static class EnableWatchWelcomeFlg
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0010";

                    /// <summary>
                    /// 有効
                    /// </summary>
                    public static readonly string On = "1";

                    /// <summary>
                    /// 無効
                    /// </summary>
                    public static readonly string Off = "0";

                    /// <summary>
                    /// ウォッチお出迎え機能有効フラグの取りうる値の範囲
                    /// </summary>
                    public static string[] Range
                    {
                        get
                        {
                            return new string[] { On, Off };
                        }
                    }
                }

                /// <summary>
                /// 目的未設定機能有効フラグ
                /// </summary>
                public static class EnableVisitPurposeNotSetFlg
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0011";

                    /// <summary>
                    /// 有効
                    /// </summary>
                    public static readonly string On = "1";

                    /// <summary>
                    /// 無効
                    /// </summary>
                    public static readonly string Off = "0";

                    /// <summary>
                    /// 目的未設定機能有効フラグの取りうる値の範囲
                    /// </summary>
                    public static string[] Range
                    {
                        get
                        {
                            return new string[] { On, Off };
                        }
                    }
                }

                /// <summary>
                /// SC役職コード
                /// </summary>
                public static class ScYakusyokuCode
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0007";
                }

                /// <summary>
                /// ご用命固定選択項目最大件数
                /// </summary>
                public static class MaximumNumberOfGoyoumei
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0021";
                }

                /// <summary>
                /// メモ固定選択項目最大件数
                /// </summary>
                public static class MaximumNumberOfMemo
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0022";
                }

                /// <summary>
                /// 留意事項固定選択項目最大件数
                /// </summary>
                public static class MaximumNumberOfRyui
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0023";
                }

                /// <summary>
                /// 洗車管理有無区分
                /// </summary>
                public static class WashManageKbn
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0024";
                    /// <summary>
                    /// 洗車管理有
                    /// </summary>
                    public static readonly string ON = "1";
                    /// <summary>
                    /// 洗車管理無
                    /// </summary>
                    public static readonly string OFF = "0";
                    /// <summary>
                    /// セルフ洗車
                    /// </summary>
                    public static readonly string SELF = "2";
                }

                /// <summary>
                /// 作業進捗管理有無区分
                /// </summary>
                public static class WorkProgressManageKbn
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0025";
                    /// <summary>
                    /// 作業進捗管理有
                    /// </summary>
                    public static readonly string On = "1";
                    /// <summary>
                    /// 作業進捗管理無
                    /// </summary>
                    public static readonly string Off = "0";

                    /// <summary>
                    /// 作業進捗管理有無区分の取りうる値の範囲
                    /// </summary>
                    public static string[] Range
                    {
                        get
                        {
                            return new string[] { On, Off };
                        }
                    }
                }

                /// <summary>
                /// 来店通知リコール情報送信区分
                /// </summary>
                public static class EnableRecallInfoVisitNoticeKbn
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0026";

                    /// <summary>
                    /// 送信する
                    /// </summary>
                    public static readonly string On = "1";

                    /// <summary>
                    /// 送信しない
                    /// </summary>
                    public static readonly string Off = "0";

                    /// <summary>
                    /// 来店通知リコール情報送信区分の取りうる値の範囲
                    /// </summary>
                    public static string[] Range
                    {
                        get
                        {
                            return new string[] { On, Off };
                        }
                    }
                }

                /// <summary>
                /// eケアWNG通知送信有無フラグ
                /// </summary>
                public static class ECareWarningNotificationFlg
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0027";

                    /// <summary>
                    /// 送信する
                    /// </summary>
                    public static readonly string On = "1";

                    /// <summary>
                    /// 送信しない
                    /// </summary>
                    public static readonly string Off = "0";

                    /// <summary>
                    /// ケアWNG通知送信有無フラグの取りうる値の範囲
                    /// </summary>
                    public static string[] Range
                    {
                        get
                        {
                            return new string[] { On, Off };
                        }
                    }
                }

                /// <summary>
                /// eケアWNG通知再通知時間
                /// </summary>
                public static class ECareWarningNotificationReTryTime
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0028";
                }

                /// <summary>
                /// その他目的項目最大件数
                /// </summary>
                public static class MaximumNumberOfSonotaMokuteki
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0029";
                }

                /// <summary>
                /// ai21稼働判定-閾値(分)
                /// </summary>
                public static class Ai21OperatingDecisionThreshold
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0047";
                }

                /// <summary>
                /// 役職表示区分フラグ
                /// </summary>
                public static class StaffPositionFlg
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0049";

                    /// <summary>
                    /// 役職名表示
                    /// </summary>
                    public static readonly string On = "1";

                    /// <summary>
                    /// フルネーム表示
                    /// </summary>
                    public static readonly string Off = "0";

                    /// <summary>
                    /// 役職表示フラグの取りうる値の範囲
                    /// </summary>
                    public static string[] Range
                    {
                        get
                        {
                            return new string[] { On, Off };
                        }
                    }
                }

                /// <summary>
                /// 次期J連携区分フラグ
                /// </summary>
                public static class JikiJRenkeiKbn
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0051";

                    /// <summary>
                    /// オン
                    /// </summary>
                    public static readonly string On = "1";

                    /// <summary>
                    /// オフ
                    /// </summary>
                    public static readonly string Off = "0";
                }

                /// <summary>
                /// カレンダー過去日付選択不可期間
                /// </summary>
                public static class CalendarNotSelectDate
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0053";
                }

                /// <summary>
                /// インカム通知設定区分
                /// </summary>
                public static class IncomeSetKbn
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0054";
                }

                    /// <summary>
                    /// Appleデバイス用_蓋フラグ
                    /// </summary>
                    public static class KbFuta
                    {
                        /// <summary>
                        /// 設定値コード
                        /// </summary>
                        public static readonly string CdSetting = "0055";

                        /// <summary>
                        /// オフ
                        /// </summary>
                        public static readonly string Close = "0";
                 
                    }
            }

            /// <summary>
            /// L1関連設定値
            /// </summary>
            public static class L1
            {
                /// <summary>
                /// 業務ブロックコード
                /// </summary>
                public static readonly string CdGmBlock = "L01";

                /// <summary>
                /// サービス表示区分
                /// </summary>
                public static class KbDispService
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0001";

                    /// <summary>
                    /// 有効
                    /// </summary>
                    public static readonly string On = "1";

                    /// <summary>
                    /// 無効
                    /// </summary>
                    public static readonly string Off = "0";

                    /// <summary>
                    /// 取りうる値の範囲
                    /// </summary>
                    public static string[] Range
                    {
                        get
                        {
                            return new string[] { On, Off };
                        }
                    }
                }

                /// <summary>
                /// グラフ開始時間
                /// </summary>
                public static class GraphStartTime
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0005";
                }

                /// <summary>
                /// グラフ終了時間
                /// </summary>
                public static class GraphEndTime
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0006";
                }

                /// <summary>
                /// グラフ表示間隔
                /// </summary>
                public static class GraphIntervalTime
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0007";
                }

                /// <summary>
                /// 表示対象時間-開始時間
                /// </summary>
                public static class TmDisplayStartTime
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0008";
                }

                /// <summary>
                /// 表示対象時間-終了時間
                /// </summary>
                public static class TmDisplayEndTime
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0009";
                }

                /// <summary>
                /// 表示対象時間-表示間隔
                /// </summary>
                public static class TmDisplayIntervalTime
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0010";
                }

                /// <summary>
                /// CSV最大出力期間
                /// </summary>
                public static class CsvMaxOutputDate
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0012";
                }
            }

            /// <summary>
            /// L2関連設定値
            /// </summary>
            public static class L2
            {
                /// <summary>
                /// 業務ブロックコード
                /// </summary>
                public static readonly string CdGmBlock = "L02";

                /// <summary>
                /// ゲートカメラ設定表示フラグ
                /// </summary>
                public static class EnableGateCameraSettingFlg
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0002";

                    /// <summary>
                    /// 有効
                    /// </summary>
                    public static readonly string On = "1";

                    /// <summary>
                    /// 無効
                    /// </summary>
                    public static readonly string Off = "0";

                    /// <summary>
                    /// 取りうる値の範囲
                    /// </summary>
                    public static string[] Range
                    {
                        get
                        {
                            return new string[] { On, Off };
                        }
                    }
                }

                /// <summary>
                /// 顔カメラ設定表示フラグ
                /// </summary>
                public static class EnableFaceCameraSettingFlg
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0004";

                    /// <summary>
                    /// 有効
                    /// </summary>
                    public static readonly string On = "1";

                    /// <summary>
                    /// 無効
                    /// </summary>
                    public static readonly string Off = "0";

                    /// <summary>
                    /// 取りうる値の範囲
                    /// </summary>
                    public static string[] Range
                    {
                        get
                        {
                            return new string[] { On, Off };
                        }
                    }
                }

                /// <summary>
                /// 洗車待ち時間取得間隔
                /// </summary>
                public static class CarWashWaitTimeReloadTime
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0005";
                }

                /// <summary>
                /// ラウンジ残席管理実施有無区分
                /// </summary>
                public static class EnableLoungeResidualManagement
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0013";

                    /// <summary>
                    /// 有効
                    /// </summary>
                    public static readonly string On = "1";

                    /// <summary>
                    /// 無効
                    /// </summary>
                    public static readonly string Off = "0";

                    /// <summary>
                    /// 取りうる値の範囲
                    /// </summary>
                    public static string[] Range
                    {
                        get
                        {
                            return new string[] { On, Off };
                        }
                    }
                }

                /// <summary>
                /// HurryUp!表示までの時間(単位:秒)
                /// </summary>
                public static class HurryUpDisplayTime
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0014";
                }

                /// <summary>
                /// ウェルカムボード利用フラグ
                /// </summary>
                public static class EnableWelcomeBoardFlg
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0015";

                    /// <summary>
                    /// 有効
                    /// </summary>
                    public static readonly string On = "1";

                    /// <summary>
                    /// 無効
                    /// </summary>
                    public static readonly string Off = "0";

                    /// <summary>
                    /// 取りうる値の範囲
                    /// </summary>
                    public static string[] Range
                    {
                        get
                        {
                            return new string[] { On, Off };
                        }
                    }
                }
            }

            /// <summary>
            /// L3関連設定値
            /// </summary>
            public static class L3
            {
                /// <summary>
                /// 業務ブロックコード
                /// </summary>
                public static readonly string CdGmBlock = "L03";

                /// <summary>
                /// 受付表示アンドン対象人掛数
                /// </summary>
                public static class AndonSheetNumbers
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0015";
                }

                /// <summary>
                /// カレンダー過去日付選択不可期間
                /// </summary>
                public static class CalendarNotSelectDate
                {
                    /// <summary>
                    /// 設定値コード
                    /// </summary>
                    public static readonly string CdSetting = "0041";
                }
            }
        }

        #endregion

        #region ご用命入力補助マスタ(TVWL220M) 定数値

        /// <summary>
        /// ご用命入力補助マスタクラス
        /// </summary>
        public static class TVWL220MConst
        {
            /// <summary>
            /// 使用フラグ
            /// </summary>
            public static class MJ_SIYOU
            {
                /// <summary>
                /// 使用しない
                /// </summary>
                public static readonly string NotUse = "0";

                /// <summary>
                /// 使用する
                /// </summary>
                public static readonly string Use = "1";
            }
        }

        #endregion

        #region 留意事項入力マスタ(TVWL024M) 定数値

        /// <summary>
        /// 留意事項入力マスタクラス
        /// </summary>
        public static class TVWL024MConst
        {
            /// <summary>
            /// 使用フラグ
            /// </summary>
            public static class MJ_SIYO
            {
                /// <summary>
                /// 使用しない
                /// </summary>
                public static readonly string NotUse = "0";

                /// <summary>
                /// 使用する
                /// </summary>
                public static readonly string Use = "1";
            }
        }

        #endregion

        #region 申し送り入力マスタ(TVWL025M) 定数値

        /// <summary>
        /// 申し送り入力マスタクラス
        /// </summary>
        public static class TVWL025MConst
        {
            /// <summary>
            /// 使用フラグ
            /// </summary>
            public static class MJ_SIYO
            {
                /// <summary>
                /// 使用しない
                /// </summary>
                public static readonly string NotUse = "0";

                /// <summary>
                /// 使用する
                /// </summary>
                public static readonly string Use = "1";
            }

            /// <summary>
            /// 申し送り事項コード
            /// </summary>
            public static class CD_MOUSI
            {
                /// <summary>
                /// 通知禁止
                /// </summary>
                public static readonly string NoticeProhibited = "90";

                /// <summary>
                /// 申し送り事項コードの内機能制御項目の取りうる値の範囲
                /// </summary>
                public static string[] FuncControlItmeRange
                {
                    get
                    {
                        return new string[] { NoticeProhibited };
                    }
                }
            }
        }

        #endregion

        #region SMB実績ステータスマスタ(TVWL026M) 定数値

        /// <summary>
        /// 申し送り入力マスタクラス
        /// </summary>
        public static class TVWL026MConst
        {
            /// <summary>
            /// 洗車フラグ
            /// </summary>
            public static class FL_VEWASH
            {
                /// <summary>
                /// 洗車有り
                /// </summary>
                public static readonly string ON = "0";

                /// <summary>
                /// 洗車無し
                /// </summary>
                public static readonly string OFF = "1";
            }
        }

        #endregion

        #region バッチ処理対象店舗マスタ(TVWL034M) 定数値

        /// <summary>
        /// バッチ処理対象店舗マスタクラス
        /// </summary>
        public static class TVWL034MConst
        {
            /// <summary>
            /// 有効フラグ
            /// </summary>
            public static class FL_ENABLE
            {
                /// <summary>
                /// 無効
                /// </summary>
                public static readonly string DISABLE = "0";

                /// <summary>
                /// 有効
                /// </summary>
                public static readonly string ENABLE = "1";
            }
        }

        #endregion

        #region 画面表示エラーメッセージ 定数値

        /// <summary>
        /// 画面表示エラーメッセージ
        /// </summary>
        public static class DisplayErrorMessageConst
        {
            /// <summary>
            /// メッセージ区分
            /// </summary>
            public static class MG_CLS
            {
                /// <summary>
                /// 登録エラー
                /// </summary>
                public static readonly string INSERT = "の登録が失敗しました。システム管理会社にお問い合せ下さい。";

                /// <summary>
                /// 更新エラー
                /// </summary>
                public static readonly string UPDATE = "の更新が失敗しました。システム管理会社にお問い合せ下さい。";
                /// <summary>
                /// 削除エラー
                /// </summary>
                public static readonly string DELETE = "の削除が失敗しました。システム管理会社にお問い合せ下さい。";
            }
        }

        #endregion

        #region メニューマスタ(TVWL035M) 定数値

        /// <summary>
        /// メニューマスタクラス
        /// </summary>
        public static class TVWL035MConst
        {
            /// <summary>
            /// 使用フラグ
            /// </summary>
            public static class MJ_SIYO
            {
                /// <summary>
                /// 使用しない
                /// </summary>
                public static readonly string NotUse = "0";

                /// <summary>
                /// 使用する
                /// </summary>
                public static readonly string Use = "1";
            }
        }

        #endregion

        #region ai21運用情報(TVWL041T) 定数値

        /// <summary>
        /// ai21運用情報クラス
        /// </summary>
        public static class TVWL041TConst
        {
            /// <summary>
            /// オンライン稼働異常フラグ
            /// </summary>
            public static class FL_ONLN_FAIL
            {
                /// <summary>
                /// オンライン稼働異常なし(0)
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// オンライン稼働異常あり(1)
                /// </summary>
                public static readonly string On = "1";
            }

            /// <summary>
            /// オンライン終日停止フラグ
            /// </summary>
            public static class FL_ONLN_STOP
            {
                /// <summary>
                /// オンライン終日停止なし(0)
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// オンライン終日停止あり(1)
                /// </summary>
                public static readonly string On = "1";
            }

            /// <summary>
            /// システム区分
            /// </summary>
            public static class KB_SYSTEM
            {
                /// <summary>
                /// ai21
                /// </summary>
                public static readonly string Ai21 = "01";
            }
        }

        #endregion

        #region CSV出力ログ(TVWL046T) 定数値
        public static class TVWL046TConst
        {
            /// <summary>
            /// 分類
            /// </summary>
            public static class KbBunrui
            {
                /// <summary>
                /// 予約一覧
                /// </summary>
                public static readonly string YoyakuIchiran = "1";
                /// <summary>
                /// 来店グラフ_予定一覧
                /// </summary>
                public static readonly string raitenGraphYoteiItiran = "2";
                /// <summary>
                /// 来店グラフ_実績一覧
                /// </summary>
                public static readonly string raitenGraphJissekiItiran = "3";
            }
        }

        #endregion

        #region 画面表示エラーメッセージ 定数値

        /// <summary>
        /// 画面表示モード
        /// </summary>
        public static class DisplayMode
        {
            /// <summary>
            /// お客様検索画面
            /// </summary>
            public static class SC9L00225
            {
                /// <summary>
                /// お客様情報編集
                /// </summary>
                public static readonly string MODE_11 = "11";
            }
        }

        #endregion

        #region その他目的入力補助マスタ(TVWL232M) 定数値

        /// <summary>
        /// その他目的入力補助マスタクラス
        /// </summary>
        public static class TVWL232MConst
        {
            /// <summary>
            /// 使用フラグ
            /// </summary>
            public static class MJ_SIYOU
            {
                /// <summary>
                /// 使用しない
                /// </summary>
                public static readonly string NotUse = "0";

                /// <summary>
                /// 使用する
                /// </summary>
                public static readonly string Use = "1";
            }
        }

        #endregion

        #region サービスカテゴリマスタDB(TBSA006M) 定数値

        /// <summary>
        /// 店舗整備マスタDBクラス
        /// </summary>
        public static class TBSA006MConst
        {
            /// <summary>
            /// 削除フラグ
            /// </summary>
            public static class MJ_YOYKRNKE
            {
                /// <summary>
                /// 連携しない
                /// </summary>
                public static readonly string NotLink = "0";
                /// <summary>
                /// 連携する
                /// </summary>
                public static readonly string Link = "1";
            }

            /// <summary>
            /// 削除フラグ
            /// </summary>
            public static class MJ_SAKUJYO
            {
                /// <summary>
                /// 未削除
                /// </summary>
                public static readonly string NotDelete = "0";
                /// <summary>
                /// 削除済み
                /// </summary>
                public static readonly string Delete = "1";
            }
        }

        #endregion

        #region 共通整備マスタDB(TBSA014M) 定数値

        /// <summary>
        /// 共通整備マスタDBクラス
        /// </summary>
        public static class TBSA014MConst
        {
            /// <summary>
            /// 削除フラグ
            /// </summary>
            public static class MJ_SAKUJYO
            {
                /// <summary>
                /// 未削除
                /// </summary>
                public static readonly string NotDelete = "0";
                /// <summary>
                /// 削除済み
                /// </summary>
                public static readonly string Delete = "1";
            }
        }

        #endregion

        #region 店舗整備マスタDB(TBSA015M) 定数値

        /// <summary>
        /// 店舗整備マスタDBクラス
        /// </summary>
        public static class TBSA015MConst
        {
            /// <summary>
            /// 削除フラグ
            /// </summary>
            public static class MJ_SAKUJYO
            {
                /// <summary>
                /// 未削除
                /// </summary>
                public static readonly string NotDelete = "0";
                /// <summary>
                /// 削除済み
                /// </summary>
                public static readonly string Delete = "1";
            }
        }

        #endregion

        #region ai21運用情報連携取得IF 定数値

        /// <summary>
        /// ai21運用情報連携取得IFクラス
        /// </summary>
        public static class IC9L09913Const
        {
            /// <summary>
            /// ai21接続可否-ai21利用可
            /// </summary>
            public const string AI21_AVAILABLE = "0";

            /// <summary>
            /// ai21接続可否-ai21利用不可
            /// </summary>
            public const string AI21_UNAVAILABLE = "1";
        }

        #endregion

        /// <summary>
        /// バッチ処理対象店舗マスタクラス
        /// </summary>
        public static class TVWL120MConst
        {
            /// <summary>
            /// 有効フラグ
            /// </summary>
            public static class FL_ENABLE
            {
                /// <summary>
                /// 無効
                /// </summary>
                public static readonly string DISABLE = "0";

                /// <summary>
                /// 有効
                /// </summary>
                public static readonly string ENABLE = "1";
            }
        }

        /// <summary>
        /// 来店予定リストDBクラス
        /// </summary>
        public static class TVWL101TConst
        {
            /// <summary>
            /// 複製フラグ
            /// </summary>
            public static class KB_COPY
            {
                /// <summary>
                /// 複製元
                /// </summary>
                public static readonly string ORIG = "0";

                /// <summary>
                /// 複製データ
                /// </summary>
                public static readonly string COPY = "1";
            }

            /// <summary>
            /// 仮フラグ
            /// </summary>
            public static class KB_TEMP
            {
                /// <summary>
                /// 通常
                /// </summary>
                public static readonly string DEFAULT = "0";

                /// <summary>
                /// 仮データ
                /// </summary>
                public static readonly string TEMP = "1";
            }

        }

        /// <summary>
        /// 商談_検討車種クラス
        /// </summary>
        public static class TVWL108TConst
        {
            /// <summary>
            /// 複製フラグ
            /// </summary>
            public static class KB_COPY
            {
                /// <summary>
                /// 複製元
                /// </summary>
                public static readonly string ORIG = "0";

                /// <summary>
                /// 複製データ
                /// </summary>
                public static readonly string COPY = "1";
            }
        }
    }
}
