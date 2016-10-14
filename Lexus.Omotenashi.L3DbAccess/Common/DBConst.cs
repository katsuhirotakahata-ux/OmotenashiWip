using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3DbAccess.Common
{
    public class DBConst
    {
        #region L0_DB定数

        #region 設定値マスタ
        /// <summary>
        /// 設定値マスタ
        /// </summary>
        public static class L0_CD_SETTING
        {
            /// <summary>
            /// 洗車待ち時間取得 :一時間以内
            /// </summary>
            public const string L30503_WASH_BEFORE = "ST01";

            /// <summary>
            /// 洗車待ち時間取得 :一時間以上
            /// </summary>
            public const string L30503_WASH_AFTER = "ST02";

            /// <summary>
            /// 洗車待ち時間取得 :待ち時間
            /// </summary>
            public const string L30503_WASH_WAIT = "ST03";
        }
        #endregion

        #endregion

        #region L1_DB定数

        #endregion

        #region L2_DB定数

        #region 来店目的CD
        /// <summary>
        /// 来店目的CD
        /// </summary>
        public static class L2_CD_MOKUTEKI
        {
            /// <summary>
            /// 来店目的CD 1:サービス
            /// </summary>
            public const string SERVICE = "1";

            /// <summary>
            /// 来店目的CD 2:洗車
            /// </summary>
            public const string WASH = "2";

            /// <summary>
            /// 来店目的CD 3:商談
            /// </summary>
            public const string NEGOTIATION = "3";

            /// <summary>
            /// 来店目的CD 9:その他
            /// </summary>
            public const string OTHER = "9";
        }
        #endregion

        #endregion

        #region L3_DB定数

        #region 有効フラグ
        /// <summary>
        /// 有効フラグ
        /// </summary>
        public static class KB_ENABLE
        {
            /// <summary>
            /// 有効フラグ 0：使用不可
            /// </summary>
            public const string NG = "0";

            /// <summary>
            /// 有効フラグ 1：使用可能
            /// </summary>
            public const string OK = "1";
        }
        #endregion

        #region 削除フラグ
        /// <summary>
        /// 削除フラグ
        /// </summary>
        public static class KB_DELETE
        {
            /// <summary>
            /// 削除フラグ 0：未削除
            /// </summary>
            public const string NO_DELETE = "0";

            /// <summary>
            /// 削除フラグ 1：削除
            /// </summary>
            public const string DELETE = "1";
        }
        #endregion

        #region 表示区分
        /// <summary>
        /// 表示区分
        /// </summary>
        public static class KB_DISP
        {
            /// <summary>
            /// 表示区分 0：なし
            /// </summary>
            public const string NONE = "0";

            /// <summary>
            /// 表示区分 1：あり
            /// </summary>
            public const string DISP = "1";
        }
        #endregion

        #region 表示区分(キャパ)
        /// <summary>
        /// 表示区分(キャパ)
        /// </summary>
        public static class KB_DISPCAPA
        {
            /// <summary>
            /// 表示区分 0：なし
            /// </summary>
            public const string NONE = "0";

            /// <summary>
            /// 表示区分 1：あり
            /// </summary>
            public const string DISP = "1";
        }
        #endregion

        #region 店内エリア区分
        /// <summary>
        /// 店内エリア区分
        /// </summary>
        public static class KB_TAREA
        {
            /// <summary>
            /// 店内エリア区分 01：店内エリア
            /// </summary>
            public const string TENPO_AREA = "01";

            /// <summary>
            /// 店内エリア区分 02：受付済み
            /// </summary>
            public const string ACCEPT_COMP = "02";

            /// <summary>
            /// 店内エリア区分 03：外出中
            /// </summary>
            public const string TENPO_OUT = "03";
        }
        #endregion

        #region 駐車場区分
        /// <summary>
        /// 駐車場区分
        /// </summary>
        public static class KB_PAREA
        {
            /// <summary>
            /// 駐車場区分 01：駐車場
            /// </summary>
            public const string PARKING = "01";

            /// <summary>
            /// 駐車場区分 02：作業場
            /// </summary>
            public const string WORK = "02";
        }
        #endregion

        #region 来店者在店区分
        /// <summary>
        /// 来店者在店区分
        /// </summary>
        public static class KB_ZAITEN
        {
            /// <summary>
            /// 来店者在店区分 0：退店
            /// </summary>
            public const string OUT = "0";

            /// <summary>
            /// 来店者在店区分 1：在店
            /// </summary>
            public const string STAY = "1";
        }
        #endregion

        #region 呈茶指示フラグ
        /// <summary>
        /// 呈茶指示フラグ
        /// </summary>
        public static class KB_TSIJI
        {
            /// <summary>
            /// 呈茶指示フラグ 0：指示無し
            /// </summary>
            public const string NONE = "0";

            /// <summary>
            /// 呈茶指示フラグ 1：指示中
            /// </summary>
            public const string DOING = "1";
        }
        #endregion

        #region 呈茶指示区分
        /// <summary>
        /// 呈茶指示区分
        /// </summary>
        public static class KB_TSIJIOPR
        {
            /// <summary>
            /// 呈茶指示区分 0：取消
            /// </summary>
            public const string CANCEL = "0";

            /// <summary>
            /// 呈茶指示区分 1：登録
            /// </summary>
            public const string REGIST = "1";
        }
        #endregion

        #region 呈茶不要区分
        /// <summary>
        /// 呈茶不要区分
        /// </summary>
        public static class KB_THUYO
        {
            /// <summary>
            /// 呈茶不要区分 0：呈茶必要
            /// </summary>
            public const string NECESSARY = "0";

            /// <summary>
            /// 呈茶不要区分 1：呈茶不要
            /// </summary>
            public const string UN_NECESSARY = "1";
        }
        #endregion

        #region 印刷完了区分
        /// <summary>
        /// 印刷完了区分
        /// </summary>
        public static class KB_PRINT
        {
            /// <summary>
            /// 印刷完了区分 0：未印刷
            /// </summary>
            public const string NONE = "0";

            /// <summary>
            /// 印刷完了区分 1：印刷済み
            /// </summary>
            public const string COMPLETE = "1";
        }
        #endregion

        #region 作業ステータスCD
        /// <summary>
        /// 作業ステータスCD
        /// </summary>
        public static class CD_STTSWORK
        {
            /// <summary>
            /// 作業ステータスCD 01：待ち
            /// </summary>
            public const string WAIT = "01";

            /// <summary>
            /// 作業ステータスCD 02：洗車中
            /// </summary>
            public const string WASH = "02";

            /// <summary>
            /// 作業ステータスCD 03：拭上中
            /// </summary>
            public const string WIPE = "03";

            /// <summary>
            /// 作業ステータスCD 04：整備中
            /// </summary>
            public const string MAINTENANCE = "04";

            /// <summary>
            /// 作業ステータスCD 10：完了
            /// </summary>
            public const string COMPLETE = "10";
        }
        #endregion

        #region 回送ステータス区分
        /// <summary>
        /// 回送ステータス区分
        /// </summary>
        public static class KB_KAISOST
        {
            /// <summary>
            /// 回送ステータス区分 0：指示無し
            /// </summary>
            public const string NONE = "0";

            /// <summary>
            /// 回送ステータス区分 1：回送指示中
            /// </summary>
            public const string SIJI_DOING = "1";

            /// <summary>
            /// 回送ステータス区分 2：回送応対中
            /// </summary>
            public const string ANSWER_DOING = "2";
        }
        #endregion

        #region 車両在店区分
        /// <summary>
        /// 車両在店区分
        /// </summary>
        public static class KB_VCZAITEN
        {
            /// <summary>
            /// 回送ステータス区分 0：納車済み
            /// </summary>
            public const string DELIVERY = "0";

            /// <summary>
            /// 回送ステータス区分 1：在店
            /// </summary>
            public const string TENPO_IN = "1";
        }
        #endregion

        #region 回送指示区分
        /// <summary>
        /// 回送指示区分
        /// </summary>
        public static class KB_KSSIJI
        {
            /// <summary>
            /// 回送指示区分 1：回送指示登録
            /// </summary>
            public const string SIJI_REGIST = "1";

            /// <summary>
            /// 回送指示区分 2：回送指示取消
            /// </summary>
            public const string SIJI_CANCEL = "2";

            /// <summary>
            /// 回送指示区分 3：回送応対登録
            /// </summary>
            public const string ANSWER_REGIST = "3";

            /// <summary>
            /// 回送指示区分 4：回送応対取消
            /// </summary>
            public const string ANSWER_CANCEL = "4";

            /// <summary>
            /// 回送指示区分 5：回送完了
            /// </summary>
            public const string COMPLETE = "5";
        }
        #endregion

        #region 業務ブロックコード
        /// <summary>
        /// 業務ブロックコード
        /// </summary>
        public static class CD_GMBLOCK
        {
            /// <summary>
            /// 業務ブロックコード L00：共通
            /// </summary>
            public const string L00 = "L00";

            /// <summary>
            /// 業務ブロックコード L01：来店前準備
            /// </summary>
            public const string L01 = "L01";

            /// <summary>
            /// 業務ブロックコード L02：来店受付
            /// </summary>
            public const string L02 = "L02";

            /// <summary>
            /// 業務ブロックコード L03：人・車の管理
            /// </summary>
            public const string L03 = "L03";

            /// <summary>
            /// 業務ブロックコード L04：スタッフスケジュール
            /// </summary>
            public const string L04 = "L04";

            /// <summary>
            /// 業務ブロックコード L05：締め処理
            /// </summary>
            public const string L05 = "L05";

            /// <summary>
            /// 業務ブロックコード L06：店舗スケジュール管理
            /// </summary>
            public const string L06 = "L06";

            /// <summary>
            /// 業務ブロックコード L07：コネクティッド（eケア）活用
            /// </summary>
            public const string L07 = "L07";

            /// <summary>
            /// 業務ブロックコード L08：洗車予約
            /// </summary>
            public const string L08 = "L08";
        }
        #endregion
        
        #region 区分名称マスタ
        /// <summary>
        /// 区分名称マスタ_使用分類コード
        /// </summary>
        public static class CD_CLASS
        {
            /// <summary>
            /// 洗車待ち時間取得
            /// </summary>
            public const string AC9L3050301 = "AC9L3050301";
        }
        #endregion
        #endregion

        #region L4_DB定数

        #endregion

    }
}