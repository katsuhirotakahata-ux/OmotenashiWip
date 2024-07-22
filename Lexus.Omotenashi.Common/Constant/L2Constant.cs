using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.Common.Constant
{
    /// <summary>
    /// L2定数クラス
    /// </summary>
    public class L2Constant
    {
        #region 来店目的(TVWL221M) 定数値

        /// <summary>
        /// 来店目的マスタクラス
        /// </summary>
        public static class TVWL221MConst
        {
            /// <summary>
            /// 来店目的分類
            /// </summary>
            public static class KB_MOKUTEKI
            {
                /// <summary>
                /// サービス
                /// </summary>
                public static readonly string Service = "1";

                /// <summary>
                /// 洗車
                /// </summary>
                public static readonly string CarWash = "2";

                /// <summary>
                /// 商談
                /// </summary>
                public static readonly string Negotiation = "3";

                /// <summary>
                /// その他
                /// </summary>
                public static readonly string Other = "4";
            }

            /// <summary>
            /// 来店目的分類
            /// </summary>
            public static class CD_MOKUTEKI
            {
                /// <summary>
                /// サービス
                /// </summary>
                public static readonly string Service = "10";

                /// <summary>
                /// 洗車
                /// </summary>
                public static readonly string CarWash = "20";

                /// <summary>
                /// 内装清掃
                /// </summary>
                public static readonly string InteriorCleaning = "21";

                /// <summary>
                /// 洗車来店
                /// </summary>
                public static readonly string CarWashVisit = "22";

                /// <summary>
                /// 商談
                /// </summary>
                public static readonly string Opportunity = "30";
                /// <summary>
                /// 試乗車
                /// </summary>
                public static readonly string TestDrive = "31";

                /// <summary>
                /// ｻｰﾋﾞｽ飛込
                /// </summary>
                public static readonly string WalkInService = "40";

                /// <summary>
                /// 納車
                /// </summary>
                public static readonly string Delivery = "41";

                /// <summary>
                /// P利用
                /// </summary>
                public static readonly string UseParking = "42";

                /// <summary>
                /// ﾗｳﾝｼﾞ利用
                /// </summary>
                public static readonly string UseLounge = "43";

                /// <summary>
                /// Miraieｶﾌｪ利用
                /// </summary>
                public static readonly string MiraieCafe = "51";

                /// <summary>
                /// Miraieｲﾍﾞ利用
                /// </summary>
                public static readonly string MiraieEvent = "52";

                /// <summary>
                /// Keeper利用
                /// </summary>
                public static readonly string UseKeeper = "53";

                /// <summary>
                /// 目的未設定
                /// </summary>
                public static readonly string VisitPurposeNotSet = "98";

                /// <summary>
                /// その他
                /// </summary>
                public static readonly string Other = "99";

                /// <summary>
                /// 退店
                /// </summary>
                public static readonly string Leaving = "XX";

                /// <summary>
                /// 洗車を実施する来店目的の範囲
                /// </summary>
                public static string[] CarWashRange
                {
                    get
                    {
                        return new string[] { Service, WalkInService, CarWash, CarWashVisit };
                    }
                }
            }

            /// <summary>
            /// リスト使用フラグ
            /// </summary>
            public static class MJ_RSIYO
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

        #region 来店通知(TVWL225T) 定数値

        /// <summary>
        /// 来店通知定数クラス
        /// </summary>
        public static class TVWL225TConst
        {
            /// <summary>
            /// 車種区分
            /// </summary>
            public static class KB_SYASYU
            {
                /// <summary>
                /// 自家用
                /// </summary>
                public static readonly string Private = "1";

                /// <summary>
                /// 事業用
                /// </summary>
                public static readonly string Business = "2";
            }

            /// <summary>
            /// 入出区分
            /// </summary>
            public static class KB_INOUT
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
                public static readonly string Nnknown = "3";
            }

            /// <summary>
            /// 通知区分
            /// </summary>
            public static class KB_RTT
            {
                /// <summary>
                /// 通知対象
                /// </summary>
                public static readonly string NotificationTarget = "0";

                /// <summary>
                /// 非通知対象
                /// </summary>
                public static readonly string NotNotificationTarget = "1";
            }

            /// <summary>
            /// お客様名同一フラグ
            /// </summary>
            public static class KB_ONAJI
            {
                /// <summary>
                /// 違う
                /// </summary>
                public static readonly string NotSame = "0";

                /// <summary>
                /// 同じ
                /// </summary>
                public static readonly string Same = "1";
            }

            /// <summary>
            /// 新規フラグ
            /// </summary>
            public static class FG_NEW
            {
                /// <summary>
                /// 既存
                /// </summary>
                public static readonly string Existing = "0";

                /// <summary>
                /// 新規
                /// </summary>
                public static readonly string New = "1";
            }

            /// <summary>
            /// 来店予定有フラグ
            /// </summary>
            public static class FG_YOTEI
            {
                /// <summary>
                /// 無
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// 有
                /// </summary>
                public static readonly string On = "1";
            }

            /// <summary>
            /// 複数予約フラグ
            /// </summary>
            public static class FG_YOYAKU
            {
                /// <summary>
                /// 1件のみ
                /// </summary>
                public static readonly string OneItem = "0";

                /// <summary>
                /// 複数あり
                /// </summary>
                public static readonly string MultipleItems = "1";
            }

            /// <summary>
            /// 徒歩来店フラグ
            /// </summary>
            public static class FG_TOHO
            {
                /// <summary>
                /// 車
                /// </summary>
                public static readonly string CarIn = "0";

                /// <summary>
                /// 徒歩
                /// </summary>
                public static readonly string WalkIn = "1";
            }

            /// <summary>
            /// 留意事項有無フラグ
            /// </summary>
            public static class FG_RYUUI
            {
                /// <summary>
                /// 無
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// 有
                /// </summary>
                public static readonly string On = "1";
            }

            /// <summary>
            /// 特別関係有無フラグ
            /// </summary>
            public static class FG_TOKUBETU
            {
                /// <summary>
                /// 無
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// 有
                /// </summary>
                public static readonly string On = "1";
            }

            /// <summary>
            /// 誕生日フラグ
            /// </summary>
            public static class FG_TANJYOBI
            {
                /// <summary>
                /// 無
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// 有
                /// </summary>
                public static readonly string On = "1";
            }

            /// <summary>
            /// eケア有無フラグ
            /// </summary>
            public static class FG_EKEA
            {
                /// <summary>
                /// 無
                /// </summary>
                public static readonly string Off = "0";

                /// <summary>
                /// 有
                /// </summary>
                public static readonly string On = "1";
            }

            /// <summary>
            /// 受付ステータス
            /// </summary>
            public static class CD_UKEST
            {
                /// <summary>
                /// 未処理
                /// </summary>
                public static readonly string Untreated = "00";

                /// <summary>
                /// お出迎え中
                /// </summary>
                public static readonly string Welcome = "10";

                /// <summary>
                /// ウォッチ受付済
                /// </summary>
                public static readonly string WatchReceptioComplete = "20";

                /// <summary>
                /// 受付完了
                /// </summary>
                public static readonly string ReceptionComplete = "30";

                /// <summary>
                /// 削除登録
                /// </summary>
                public static readonly string Delete = "40";

                /// <summary>
                /// 非通知登録
                /// </summary>
                public static readonly string NonNotification = "50";

                /// <summary>
                /// 退店
                /// </summary>
                public static readonly string Leaving = "60";

                /// <summary>
                /// 対象外(来店中)
                /// </summary>
                public static readonly string ExcludedOfVisit = "90";

                /// <summary>
                /// 対象外(非通知)
                /// </summary>
                public static readonly string ExcludedOfNonNotify = "91";

                /// <summary>
                /// 受付完了(別チップ)
                /// </summary>
                public static readonly string ReceptionCompleteOtherChip = "92";

                /// <summary>
                /// 代車来店
                /// </summary>
                public static readonly string VisitByLoanerCar = "93";
                    
                /// <summary>
                /// 対象外(外出中)
                /// </summary>
                public static readonly string ExcludedOfGoOut = "94";

                /// <summary>
                /// 受付完了前を表す値の範囲
                /// </summary>
                public static string[] BeforeCompReceptionRange
                {
                    get
                    {
                        return new string[] { Untreated, Welcome, WatchReceptioComplete };
                    }
                }

                /// <summary>
                /// 受付完了後を表す値の範囲
                /// </summary>
                public static string[] AfterCompReceptionRange
                {
                    get
                    {
                        return new string[] { ReceptionComplete, Leaving };
                    }
                }
            }

            /// <summary>
            /// 受付時待ち外出区分
            /// </summary>
            public static class KB_UMATIGAISYUTU
            {
                /// <summary>
                /// 待ち
                /// </summary>
                public static readonly string Wait = "1";

                /// <summary>
                /// 外出
                /// </summary>
                public static readonly string GoOut = "2";
            }

            /// <summary>
            /// 休憩外出フラグ
            /// </summary>
            public static class FG_KYUKEIGAISYUTU
            {
                /// <summary>
                /// 休憩外出でない
                /// </summary>
                public static readonly string Rest = "0";

                /// <summary>
                /// 休憩外出である
                /// </summary>
                public static readonly string RestGoOut = "1";
            }

            /// <summary>
            /// 再来店フラグ
            /// </summary>
            public static class FG_SRAITEN
            {
                /// <summary>
                /// 再来店
                /// </summary>
                public static readonly string VisitAgain = "1";

                /// <summary>
                /// 初回来店
                /// </summary>
                public static readonly string FirstVisit = "0";
            }

            /// <summary>
            /// 洗車予約取得元区分
            /// </summary>
            public static class KB_WASHMOTO
            {
                /// <summary>
                /// 管理モニター
                /// </summary>
                public static readonly string ReceptionBoard = "1";

                /// <summary>
                /// ウォッチ
                /// </summary>
                public static readonly string AppleWatch = "2";
            }

            /// <summary>
            /// 類似予約有無フラグ
            /// </summary>
            public static class FG_RUIJIYOYAKU
            {
                /// <summary>
                /// 類似予約無
                /// </summary>
                public static readonly string Nothing = "0";

                /// <summary>
                /// 類似予約有
                /// </summary>
                public static readonly string Have = "1";
            }
  
            public static class KB_YOYAKUKOHO
            {
                public static readonly string Nothing = "0";

                public static readonly string Have = "1";

                public static readonly string Multi = "2";
            }
        }

        #endregion

        #region 来店_客リスト(TVWL227T) 定数値

        /// <summary>
        /// 来店_客リスト定数クラス
        /// </summary>
        public static class TVWL227TConst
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

        #region 顔通知履歴(TVWL226T) 定数値

        /// <summary>
        /// 顔通知履歴定数クラス
        /// </summary>
        public static class TVWL226TConst
        {
            /// <summary>
            /// 状態区分
            /// </summary>
            public static class KB_ZYOUTAI
            {
                /// <summary>
                /// 新規
                /// </summary>
                public static readonly string New = "0";

                /// <summary>
                /// 連携前
                /// </summary>
                public static readonly string LinkBefore = "1";

                /// <summary>
                /// 送信済
                /// </summary>
                public static readonly string Sent = "2";

                /// <summary>
                /// 登録完了
                /// </summary>
                public static readonly string RegistComplete = "3";

                /// <summary>
                /// 登録済
                /// </summary>
                public static readonly string Registered = "4";

                /// <summary>
                /// 処理済(同一グループID)
                /// </summary>
                public static readonly string SameGroupProcessed = "5";

                /// <summary>
                /// 非通知
                /// </summary>
                public static readonly string NonNotify = "8";

                /// <summary>
                /// 削除
                /// </summary>
                public static readonly string Delete = "9";
            }

            /// <summary>
            /// ファイル削除フラグ
            /// </summary>
            public static class KB_SAKUJYO
            {
                /// <summary>
                /// 未削除
                /// </summary>
                public static readonly string UnDelete = "0";

                /// <summary>
                /// 削除済み
                /// </summary>
                public static readonly string Delete = "1";
            }

            /// <summary>
            /// 優先表示フラグ
            /// </summary>
            public static class FG_YUUSEN
            {
                /// <summary>
                /// 優先しない
                /// </summary>
                public static readonly string NotPrioritize = "0";

                /// <summary>
                /// 優先する
                /// </summary>
                public static readonly string Prioritize = "1";
            }
        }

        #endregion

        #region 顔アイコンマスタ(TVWL233M) 定数値

        /// <summary>
        /// 顔アイコンマスタクラス
        /// </summary>
        public static class TVWL233MConst
        {
            /// <summary>
            /// アバターアイコンフラグ
            /// </summary>
            public static class FG_AVAICON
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
            /// 使用フラグ
            /// </summary>
            public static class FG_SIYOU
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

        #region 来店者View(TVWL240V) 定数値

        /// <summary>
        /// 来店者View定数クラス
        /// </summary>
        public static class TVWL240VConst
        {
            /// <summary>
            /// 代車区分
            /// </summary>
            public static class KB_DAISYA
            {
                /// <summary>
                /// 代車有り
                /// </summary>
                public static readonly string HaveSubstituteCar = "1";

                /// <summary>
                /// 代車来店
                /// </summary>
                public static readonly string ComingSubstituteCar = "2";

                /// <summary>
                /// 代車無し
                /// </summary>
                public static readonly string NoSubstituteCar = "9";
            }

        }

        /// <summary>
        /// 顧客関連顔情報クラス
        /// </summary>
        public static class TVWL246TConst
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
