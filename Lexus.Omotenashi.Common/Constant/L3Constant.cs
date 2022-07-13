using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.Common.Constant
{
    /// <summary>
    /// L3定数クラス
    /// </summary>
    public class L3Constant
    {

        #region 共通
        /// <summary>
        /// システム共通
        /// </summary>
        public const string L00 = "L00";

        /// <summary>
        /// 予約
        /// </summary>
        public const string L01 = "L01";

        /// <summary>
        /// 人・車管理システム
        /// </summary>
        public const string L03 = "L03";

        #endregion

        public static class TENPO_CONST
        {
            /// <summary>
            /// 高岳：会社コード
            /// </summary>
            public const string TAKAOKA_CD_KAISYA = "02";
            /// <summary>
            /// 高岳：店舗コード
            /// </summary>
            public const string TAKAOKA_CD_TENPO = "108";
        }

        #region API定数
        public static class API_CONST
        {
            /// <summary>
            /// 駐車エリアコード有無区分
            /// </summary>
            public static class KB_ISPAREA
            {
                /// <summary>
                /// 0:レコード無し
                /// </summary>
                public const int NO_RECORD = 0;

                /// <summary>
                /// 1:レコード有り、駐車エリアコード無し
                /// </summary>
                public const int RECORD_ONLY = 1;

                /// <summary>
                /// 2:レコード有り、駐車エリアコード有り
                /// </summary>
                public const int RECORD = 2;

            }

            /// <summary>
            /// 作業通知フラグ更新区分
            /// </summary>
            public static class KB_NOTICE_FLG
            {
                /// <summary>
                /// 1:作業完了通知
                /// </summary>
                public const string WORK_COMP = "1";

                /// <summary>
                /// 2:作業遅延通知
                /// </summary>
                public const string WORK_DELAY = "2";

                /// <summary>
                /// 3:作業完了前通知
                /// </summary>
                public const string WORK_COMPBFR = "3";
            }

            /// <summary>
            /// 作業応対区分
            /// </summary>
            public static class KB_WORK_OTAI_DETAIL
            {
                /// <summary>
                /// 11:作業報告応対
                /// </summary>
                public const string WORKCOMP_ANS = "11";

                /// <summary>
                /// 12:完了報告完了
                /// </summary>
                public const string WORKCOMP_COMP = "12";

                /// <summary>
                /// 13:完了報告応対キャンセル
                /// </summary>
                public const string WORKCOMP_CANCEL = "13";

                /// <summary>
                /// 21:遅延報告応対
                /// </summary>
                public const string WORKTIEN_ANS = "21";

                /// <summary>
                /// 22:遅延報告完了
                /// </summary>
                public const string WORKTIEN_COMP = "22";

                /// <summary>
                /// 23:遅延報告応対キャンセル
                /// </summary>
                public const string WORKTIEN_CANCEL = "23";

                /// <summary>
                /// 31:再呈茶応対
                /// </summary>
                public const string TEITYA_ANS = "31";

                /// <summary>
                /// 32:再呈茶完了
                /// </summary>
                public const string TEITYA_COMP = "32";

                /// <summary>
                /// 33:再呈茶応対完了
                /// </summary>
                public const string TEITYA_CANCEL = "33";
            }

            /// <summary>
            /// 作業応対
            /// </summary>
            public static class KB_WORK_OTAI
            {
                /// <summary>
                /// 0：作業完了（画面応対）
                /// </summary>
                public const string WORKCOMP = "0";

                /// <summary>
                /// 1：作業遅延
                /// </summary>
                public const string WORKTIEN = "1";

                /// <summary>
                /// 2：再呈茶
                /// </summary>
                public const string TEITYA = "2";

                /// <summary>
                /// 3：作業完了（Watch応対）
                /// </summary>
                public const string WORKCOMP_WATCH = "3";
            }

            /// <summary>
            /// 洗車一覧ステータスコード
            /// </summary>
            public static class CD_WASHLIST
            {
                /// <summary>
                /// 01:着工待ち
                /// </summary>
                public const string WAIT_WASH = "01";

                /// <summary>
                /// 02:洗車中
                /// </summary>
                public const string WASH_IN = "02";

                /// <summary>
                /// 03:洗車完了
                /// </summary>
                public const string WASH_COMP = "03";

                /// <summary>
                /// 04:拭上中
                /// </summary>
                public const string WIPE_IN = "04";

                /// <summary>
                /// 05:完了
                /// </summary>
                public const string WIPE_COMP = "05";

            }

            /// <summary>
            /// 作業進捗ステータスコード
            /// </summary>
            public static class CD_WORKSTATUS
            {
                /// <summary>
                /// 01：実施予定
                /// </summary>
                public const string WAIT = "01";

                /// <summary>
                /// 10：実施中
                /// </summary>
                public const string IN = "10";

                /// <summary>
                /// 30：完了
                /// </summary>
                public const string COMP = "30";
            }

            /// <summary>
            /// 仮想店舗エリアコード
            /// </summary>
            public static class CD_VTENPOAREA
            {
                /// <summary>
                /// TA：退店エリア
                /// </summary>
                public const string TAITEN = "TA";
            }

            /// <summary>
            /// 仮想店舗エリア名
            /// </summary>
            public static class MJ_VTENPOAREA
            {
                /// <summary>
                /// 退店：退店エリア名
                /// </summary>
                public const string TAITEN = "退店";
            }

            /// <summary>
            /// 洗車作業区分
            /// </summary>
            public static class KB_WASH
            {
                /// <summary>
                /// 1:サービス洗車
                /// </summary>
                public const string SERVICE_WASH = "1";

                /// <summary>
                /// 2:セルフ洗車
                /// </summary>
                public const string SELF_WASH = "2";
            }

            /// <summary>
            /// 洗車実績区分
            /// </summary>
            public static class KB_WASH_WORK
            {
                /// <summary>
                /// 10:洗車開始
                /// </summary>
                public const string WASH_START = "10";

                /// <summary>
                /// 20:洗車終了
                /// </summary>
                public const string WASH_END = "20";

                /// <summary>
                /// 30:洗車無し
                /// </summary>
                public const string WASH_NONE = "30";
            }
        }
        #endregion

        #region 設定値マスタ
        /// <summary>
        /// 設定値マスタ
        /// </summary>
        public static class CD_SETTING
        {

            /// <summary>
            /// 0001:次回呈茶予定の間隔
            /// </summary>
            public const string NEXT_TEICYA_TIME = "0001";
            
            /// <summary>
            /// 0001:サービス表示区分（L01）
            /// </summary>
            public const string KB_SERVICE_DISP = "0001";

            /// <summary>
            /// 0002:時間経過による呈茶必要/不要区分
            /// </summary>
            public const string IS_TEICYA_TIME = "0002";

            /// <summary>
            /// 0003:作業直前通知基準
            /// </summary>
            //public const string DELAY_ALERT_TIME = "0003";

            /// <summary>
            /// 0004:カメラ使用区分
            /// </summary>
            //public const string ENABLE_CAMERA = "0004";

            /// <summary>
            /// 0005:画面自動リフレッシュ間隔
            /// </summary>
            public const string AUTO_REFRESH_INTERVAL = "0005";

            /// <summary>
            /// 0006:商談時の初期店内エリアコード
            /// </summary>
            //public const string INIT_POS_NEGO = "0006";

            /// <summary>
            /// 0007:SCスタッフの役職区分コード
            /// </summary>
            //public const string SC_STAFF_KB = "0007";

            /// <summary>
            /// 0013:SCスタッフ在店設定画面戻り時間間隔
            /// </summary>
            public const string SC_STAFF_RETURN_SET_INTERVAL = "0013";
            
            /// <summary>
            /// 0014:洗車開始時間
            /// </summary>
            //public const string WASH_START = "0014";

            /// <summary>
            /// 0015:洗車終了時間
            /// </summary>
            //public const string WASH_END = "0015";

            /// <summary>
            /// 0015:受付表示アンドン対象人掛数
            /// </summary>
            public const string SEAT_NUMBERS = "0015";

            /// <summary>
            /// 0016:再呈茶指示経過時間
            /// </summary>
            public const string TEA_WARNING = "0016";

            /// <summary>
            /// 0017:作業遅延経過時間
            /// </summary>
            public const string DELAY_WARNING = "0017";

            /// <summary>
            /// 0018:作業完了経過時間
            /// </summary>
            public const string COMPLETE_WARNING = "0018";

            /// <summary>
            /// 0019:退店キャンセル時行先店内エリアコード
            /// </summary>
            public const string LEAVE_CANCEL_AREA = "0019";

            /// <summary>
            /// 0020:チップ作成店内エリアコード
            /// </summary>
            public const string CHIP_CREATE_AREA = "0020";

            /// <summary>
            /// 0021:SC戻り時間日付開始時間
            /// </summary>
            public const string SC_STAFF_RETURN_TIME_END = "0021";

            /// <summary>
            /// 0022:SC戻り時間日付期間
            /// </summary>
            public const string SC_STAFF_RETURN_DATE = "0022";

            /// <summary>
            /// 0023:SMB洗車引渡時のN分前着工時間
            /// </summary>
            public const string BEFORE_SAGYO_START_TIME_SMB = "0023";

            /// <summary>
            /// 0024:外出時のN分前着工時間
            /// </summary>
            public const string BEFORE_SAGYO_START_TIME_OUT = "0024";

            /// <summary>
            /// 0025:洗車業務開始時刻
            /// </summary>
            public const string WASH_START_TIME = "0025";

            /// <summary>
            /// 0026:外出戻り客移動先店内エリアコード
            /// </summary>
            public const string RETURN_VISITOR_AREA = "0026";

            /// <summary>
            /// 0027:洗車工程区分
            /// </summary>
            public const string WORK_PROCESS = "0027";

            /// <summary>
            /// 0028:初回呈茶経過時間(経過後に呈茶アラート表示)
            /// </summary>
            public const string FIRST_TEA_WARNING = "0028";

            /// <summary>
            /// 0029:作業完了通知有無区分
            /// </summary>
            public const string WORK_COMP_NOICE = "0029";

            /// <summary>
            /// 0030:作業遅延通知有無区分
            /// </summary>
            public const string WORK_DELAY_NOTICE = "0030";

            /// <summary>
            /// 0031:SCスタッフ表示区分
            /// </summary>
            public const string SC_STAFF_SHOW = "0031";

            /// <summary>
            /// 0032:カルテレスロケ情報取得区分
            /// </summary>
            public const string KARTELESS_LOCATION = "0032";

            /// <summary>
            /// 0033:作業完了前通知有無区分
            /// </summary>
            public const string WORK_COMPBFR_NOTICE = "0033";

            /// <summary>
            /// 0034:作業完了前通知するN分前時間
            /// </summary>
            public const string WORK_COMPBFR_NOTICE_TIME = "0034";
        }


        /// <summary>
        /// 設定値マスタ
        /// </summary>
        public static class MJ_SETVALUE
        {
            /// <summary>
            /// 時間経過による呈茶必要/不要区分
            /// </summary>
            public static class ID_0002
            {
                /// <summary>
                /// 不要
                /// </summary>
                public const string NONE = "0";

                /// <summary>
                /// 必要
                /// </summary>
                public const string ACT = "1";
            }
        }

        #endregion

        #region DB定数
        public static class DB_L1
        {
            /// <summary>
            /// 入出庫区分
            /// </summary>
            public static class CD_NYUSYUKKO
            {
                /// <summary>
                /// 入庫 待ち
                /// </summary>
                public const string NYUKO_MACHI = "10";

                /// <summary>
                /// 引取 納車
                /// </summary>
                public const string HIKITORI_NOSYA = "11";

                /// <summary>
                /// 入庫
                /// </summary>
                public const string NYUKO = "12";

                /// <summary>
                /// 引取
                /// </summary>
                public const string HIKITORI = "13";

                /// <summary>
                /// 入庫 預り
                /// </summary>
                public const string NYUKO_AZUKARI = "14";

                /// <summary>
                /// 商品車整備
                /// </summary>
                public const string SYOHINSEIBI = "15";

                /// <summary>
                /// 引取納車
                /// </summary>
                public const string HIKITORINOSYA = "21";

                /// <summary>
                /// 納車
                /// </summary>
                public const string NOSYA = "22";

                /// <summary>
                /// 引渡(引取)
                /// </summary>
                public const string HIKIWATASHI_HIKITORI = "23";

                /// <summary>
                /// 引渡(預り)
                /// </summary>
                public const string HIKIWATASHI_AZUKARI = "24";
            }

            // おもてなし-1300 add start
            /// <summary>
            /// 洗車区分
            /// </summary>
            public static class KB_SENSHA
            {
                /// <summary>
                /// 洗車なし
                /// </summary>
                public const string SENSHA_NONE = "0";

                /// <summary>
                /// 洗車あり
                /// </summary>
                public const string SENSHA_NECESSARY = "1";

                /// <summary>
                /// エンジニア洗車
                /// </summary>
                public const string SENSHA_ENGINEER = "2";
            }
            // おもてなし-1300 mod start
        }

        public static class DB_L2
        {

            /// <summary>
            /// 来店目的CD
            /// </summary>
            public static class CD_MOKUTEKI
            {
                /// <summary>
                /// 来店目的CD 10:サービス
                /// </summary>
                public const string SERVICE = "10";

                /// <summary>
                /// 来店目的CD 20:洗車
                /// </summary>
                public const string WASH = "20";

                /// <summary>
                /// 来店目的CD 21:洗車(内装清掃)
                /// </summary>
                public const string CLEANING = "21";

                /// <summary>
                /// 来店目的CD 22:洗車(洗車枠取得無し)
                /// </summary>
                public const string WASH_UNFIX = "22";

                /// <summary>
                /// 来店目的CD 30:商談
                /// </summary>
                public const string NEGOTIATION = "30";

                /// <summary>
                /// 来店目的CD 40:サービス飛込
                /// </summary>
                public const string SERVICE_INTERRUPT = "40";

                /// <summary>
                /// 来店目的CD 98:設定無し
                /// </summary>
                public const string NOTHING = "98";

                /// <summary>
                /// 来店目的CD 99:その他
                /// </summary>
                public const string OTHER = "99";
            }

            /// <summary>
            /// 受付ステータス
            /// </summary>
            public static class CD_UKEST
            {
                /// <summary>
                /// 受付完了
                /// </summary>
                public static readonly string RECEPTION_COMPLETE = "30";


                /// <summary>
                /// 受付完了
                /// </summary>
                public static readonly string CD_TAITEN = "60";

            }

            /// <summary>
            /// 受付時待ち外出区分
            /// </summary>
            public static class KB_UMATIGAISYUTU
            {
                /// <summary>
                /// 待ち
                /// </summary>
                public static readonly string WAIT = "1";

                /// <summary>
                /// 外出
                /// </summary>
                public static readonly string OUT = "2";
            }

            // おもてなし-1278 add start
            /// <summary>
            /// 休憩外出フラグ
            /// </summary>
            public static class FG_KYUKEIGAISYUTU
            {
                /// <summary>
                /// 休憩外出する
                /// </summary>
                public static readonly string ON = "1";

                /// <summary>
                /// 休憩外出しない
                /// </summary>
                public static readonly string OFF = "0";
            }
            // おもてなし-1278 add end

            /// <summary>
            /// 洗車予約取得元区分
            /// </summary>
            public static class KB_WASHMOTO
            {
                /// <summary>
                /// 顧客行先管理画面
                /// </summary>
                public static readonly string CUSTOMER_INFO_BOARD = "3";
            }

            /// <summary>
            /// 通知禁止フラグ
            /// </summary>
            public static class FG_TUTIKINSI
            {
                /// <summary>
                /// 通知許可
                /// </summary>
                public static readonly int OK = 0;

                /// <summary>
                /// 通知禁止
                /// </summary>
                public static readonly int NG = 1;
            }
        }

        public static class DB {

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
                /// 店内エリア区分 02：入店
                /// </summary>
                public const string RAITEN = "02";

                /// <summary>
                /// 店内エリア区分 03：外出中
                /// </summary>
                public const string TENPO_OUT = "03";

                /// <summary>
                /// 店内エリア区分 04：商談
                /// </summary>
                public const string NEGOTIATION = "04";

                /// <summary>
                /// 店内エリア区分 05：来店
                /// </summary>
                public const string ENTRANCE = "05";

                /// <summary>
                /// 店内エリア区分 06:受付カウンタ
                /// </summary>
                public const string RECEPTION_COUNTER = "06";
            }
            #endregion

            #region 表示区分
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
                /// 表示区分 1：空テーブル数表示
                /// </summary>
                public const string EMPTY_TABLE = "1";

                /// <summary>
                /// 表示区分 2：空テーブル数表示と人数表示
                /// </summary>
                public const string EMPTY_TABLE_PEOPLE = "2";
            }
            #endregion

            #region 満席フラグ
            public static class KB_MANSEKI
            {
                /// <summary>
                /// 使用可能
                /// </summary>
                public const string AVAILABLE = "0";
                /// <summary>
                /// 満席
                /// </summary>
                public const string FULL = "1";
            }
            #endregion

            #region カメラ区分
            /// <summary>
            /// カメラ区分
            /// </summary>
            public static class KB_CAMERA
            {
                /// <summary>
                /// 表示区分 0：駐車場
                /// </summary>
                public const string PARKING = "0";

                /// <summary>
                /// 表示区分 1：店内
                /// </summary>
                public const string TENPO = "1";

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
                /// 駐車場区分 02：洗車場
                /// </summary>
                public const string WORK = "02";

                /// <summary>
                /// 駐車場区分 03：拭上場
                /// </summary>
                public const string WIPING = "03";

                /// <summary>
                /// 駐車場区分 04：ストール
                /// </summary>
                public const string STOLE = "04";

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

                /// <summary>
                /// 削除フラグ 2：削除(結合時)
                /// </summary>
                public const string DELETE_MERGE = "2";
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

                /// <summary>
                /// 呈茶指示フラグ 2：応対済
                /// </summary>
                public const string CHECKED = "2";
            }
            #endregion

            #region 呈茶/再呈茶アラート指示フラグ
            /// <summary>
            /// 呈茶/再呈茶アラート指示フラグ
            /// </summary>
            public static class FL_NTEICHA
            {
                /// <summary>
                /// 呈茶/再呈茶アラート指示フラグ 0：非表示
                /// </summary>
                public const string NONE = "0";

                /// <summary>
                /// 呈茶/再呈茶アラート指示フラグ 1：表示
                /// </summary>
                public const string DISP = "1";
            }
            #endregion

            #region 初回呈茶指示フラグ
            /// <summary>
            /// 初回呈茶指示フラグ
            /// </summary>
            public static class FL_FTEICHA
            {
                /// <summary>
                /// 初回呈茶指示フラグ 0：初回呈茶未指示
                /// </summary>
                public const string NONE = "0";

                /// <summary>
                /// 初回呈茶指示フラグ 1：初回呈茶指示済
                /// </summary>
                public const string COMP = "1";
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

                /// <summary>
                /// 呈茶指示区分 2：応対済
                /// </summary>
                public const string ANSWERED = "2";
            }
            #endregion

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

            #region 行動区分
            /// <summary>
            /// スケジュール区分
            /// </summary>
            public static class KB_ACTION
            {
                /// <summary>
                /// スケジュール区分 1：出勤中
                /// </summary>
                public const string OFFICE_IN = "01";

                /// <summary>
                /// スケジュール区分 2：外出
                /// </summary>
                public const string GOING_OUT = "02";

                /// <summary>
                /// スケジュール区分 3：退勤
                /// </summary>
                public const string OFFICE_OUT = "03";

                /// <summary>
                /// スケジュール区分 4：休暇
                /// </summary>
                public const string HOLIDAY = "04";

                /// <summary>
                /// スケジュール区分 5：応対中
                /// </summary>
                public const string SERVING = "05";

                /// <summary>
                /// スケジュール区分 6：店頭当番
                /// </summary>
                public const string STOREDUTY = "06";
            }
            #endregion

            #region スケジュール区分
            /// <summary>
            /// スケジュール区分
            /// </summary>
            public static class KB_SCHEDULE
            {
                /// <summary>
                /// スケジュール区分 1：出勤中
                /// </summary>
                public const string OFFICE_IN = "1";

                /// <summary>
                /// スケジュール区分 2：外出
                /// </summary>
                public const string GOING_OUT = "2";

                /// <summary>
                /// スケジュール区分 3：退勤
                /// </summary>
                public const string OFFICE_OUT = "3";

                /// <summary>
                /// スケジュール区分 4：休暇
                /// </summary>
                public const string HOLIDAY = "4";

                /// <summary>
                /// スケジュール区分 5：応対中
                /// </summary>
                public const string SERVING = "5";

                /// <summary>
                /// スケジュール区分 6：店頭当番
                /// </summary>
                public const string STOREDUTY = "6";
            }
            #endregion

            #region スタッフ戻り区分
            /// <summary>
            /// 戻り区分(0:当日,1:日跨ぎ)
            /// </summary>
            public static class KB_SCMODORI
            {
                /// <summary>
                /// 戻り区分(0:当日)
                /// </summary>
                public const string TODAY = "0";

                /// <summary>
                /// 戻り区分(1:日跨ぎ)
                /// </summary>
                public const string OVER = "1";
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
                #region 整備
                /// <summary>
                /// 作業ステータスCD 10：整備待ち
                /// </summary>
                public const string MAINTENANCE_WAIT = "10";

                /// <summary>
                /// 作業ステータスCD 11：整備中
                /// </summary>
                public const string MAINTENANCE_IN = "11";

                /// <summary>
                /// 作業ステータスCD 12：整備完了
                /// </summary>
                public const string MAINTENANCE_COMPLETE = "12";
                #endregion

                #region 洗車
                /// <summary>
                /// 作業ステータスCD 20：洗車待ち
                /// </summary>
                public const string WASH_WAIT = "20";

                /// <summary>
                /// 作業ステータスCD 21 : 洗車中
                /// </summary>
                public const string WASH_IN = "21";

                /// <summary>
                /// 作業ステータスCD 22 : 洗車完了
                /// </summary>
                public const string WASH_COMPLETE = "22";
                #endregion

                #region 拭上
                /// <summary>
                /// 作業ステータスCD 30 : 拭き上げ待ち
                /// </summary>
                public const string WIPE_WAIT = "30";

                /// <summary>
                /// 作業ステータスCD 31 : 拭き上げ中
                /// </summary>
                public const string WIPE_IN = "31";

                /// <summary>
                /// 作業ステータスCD 32 : 拭き上げ完了
                /// </summary>
                public const string WIPE_COMPLETE = "32";
                #endregion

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
                public const string AC9L3050301 = "01";
            }
            #endregion

            #region チップ区分
            /// <summary>
            /// チップ区分
            /// </summary>
            public static class KB_RCHIP
            {
                /// <summary>
                /// チップ区分 1:来店者
                /// </summary>
                public const string PARENT = "1";
                /// <summary>
                /// チップ区分 2:別行動
                /// </summary>
                public const string CHILD = "2";
            }
            #endregion

            #region 使用区分
            public static class KB_USED
            {
                /// <summary>
                /// 使用しない
                /// </summary>
                public const string NOT_USE = "0";
                /// <summary>
                /// 使用する
                /// </summary>
                public const string USED = "1";
            }
            #endregion

            #region SMB連携区分
            /// <summary>
            /// SMB連携区分
            /// </summary>
            public static class KB_SMBLINK
            {
                /// <summary>
                /// SMBとの連携状態　0：連携無し
                /// </summary>
                public const string NONE = "0";

                /// <summary>
                /// SMBとの連携状態　1：連携有り
                /// </summary>
                public const string EXIST = "1";
            }
            #endregion

            #region 連携区分
            /// <summary>
            /// SMB連携区分
            /// </summary>
            public static class KB_LINK
            {
                /// <summary>
                /// SMBとの連携状態　01:SMB
                /// </summary>
                public const string SMB = "01";

                /// <summary>
                /// SMBとの連携状態　02:おもてなし
                /// </summary>
                public const string OMOTENASHI = "02";
            }
            #endregion

            #region SC応援区分
            /// <summary>
            /// SC応援区分
            /// </summary>
            public static class KB_SCSUPPORT
            {
                /// <summary>
                /// SC応援区分　0:なし
                /// </summary>
                public const string NONE = "0 ";

                /// <summary>
                /// SC応援区分　1:あり
                /// </summary>
                public const string NECESSARY = "1 ";
            }
            #endregion

            #region 予約区分
            public static class KB_RESERV
            {
                /// <summary>
                /// 01:無料洗車
                /// </summary>
                public const string FREE = "01";

                /// <summary>
                /// 02:予約区分
                /// </summary>
                public const string RESERV = "02";
            }
            #endregion

            #region 整備ステータス
            public static class CD_MNTSTAT
            {
                /// <summary>
                /// 01:待ち
                /// </summary>
                public const string WAIT = "01";

                /// <summary>
                /// 10:作業中
                /// </summary>
                public const string WORKING = "10";

                /// <summary>
                /// 30:完了
                /// </summary>
                public const string COMPLETE = "30";
            }
            #endregion

            #region 整備ステータス
            public static class CD_MAINTSTAT
            {
                /// <summary>
                /// 01:待ち
                /// </summary>
                public const string WAIT = "01";

                /// <summary>
                /// 10:作業中
                /// </summary>
                public const string WORKING = "10";

                /// <summary>
                /// 30:完了
                /// </summary>
                public const string COMPLETE = "30";
            }
            #endregion

            #region 洗車ステータス
            public static class CD_WASHSTAT
            {
                /// <summary>
                /// 01:待ち
                /// </summary>
                public const string WAIT = "01";

                /// <summary>
                /// 10:作業中
                /// </summary>
                public const string WORKING = "10";

                /// <summary>
                /// 30:完了
                /// </summary>
                public const string COMPLETE = "30";
            }
            #endregion

            #region 拭き上げステータス
            public static class CD_WIPESTAT
            {
                /// <summary>
                /// 01:待ち
                /// </summary>
                public const string WAIT = "01";

                /// <summary>
                /// 10:作業中
                /// </summary>
                public const string WORKING = "10";

                /// <summary>
                /// 30:完了
                /// </summary>
                public const string COMPLETE = "30";
            }
            #endregion

            #region 予約作成工程
            public static class CD_YOYAKU_MAKE
            {
                /// <summary>
                /// 0:SMB
                /// </summary>
                public const string SMB = "0";

                /// <summary>
                /// 1:予約
                /// </summary>
                public const string RESERV = "1";

                /// <summary>
                /// 2:受付
                /// </summary>
                public const string RECEPTION = "2";
            }
            #endregion

            #region フロア区分
            public static class KB_FLOOR
            {
                /// <summary>
                /// 通常
                /// </summary>
                public const string NORMAL = "01";

                /// <summary>
                /// 外出
                /// </summary>
                public const string OUTSIDE = "02";

                /// <summary>
                /// 受付カウンター
                /// </summary>
                public const string RECEPTION = "03";
            }
            #endregion

            #region ボタン区分
            public static class KB_MVBTN
            {
                /// <summary>
                /// エリア移動
                /// </summary>
                public const string MOVE = "0 ";

                /// <summary>
                /// 外出
                /// </summary>
                public const string OUT = "1 ";
            }
            #endregion

            #region 作業遅延/完了報告
            public static class KB_HOKOKU
            {
                /// <summary>
                /// 報告未応対
                /// </summary>
                public const string NOT_HOKOKU = "0";

                /// <summary>
                /// 報告応対済
                /// </summary>
                public const string COMP_HOUKOKU = "1";

                /// <summary>
                /// 報告応対済（Watch）
                /// </summary>
                public const string COMP_HOUKOKU_WATCH = "2";
            }
            #endregion

            #region 作業遅延/完了・再呈茶通知フラグ
            public static class FLG_HOKOKU_NOTICE
            {
                /// <summary>
                /// 報告未応対
                /// </summary>
                public const string NOT_NOTICE = "0";

                /// <summary>
                /// 報告応対済
                /// </summary>
                public const string COMP_NOTICE = "1";
            }
            #endregion

            #region 受付行先表示フラグ
            public static class FL_RECPDEST
            {
                /// <summary>
                /// 表示
                /// </summary>
                public const string SHOW = "1";

                /// <summary>
                /// 非表示
                /// </summary>
                public const string NONE = "0";
            }
            #endregion

            #region 受付アンドン表示区分
            public static class FL_RANDON
            {
                /// <summary>
                /// 表示
                /// </summary>
                public const string SHOW = "1";

                /// <summary>
                /// 非表示
                /// </summary>
                public const string NONE = "0";
            }
            #endregion

            #region お客様タブ表示バッジ情報区分
            public static class KB_BADGE
            {
                /// <summary>
                /// 無し
                /// </summary>
                public const string NONE = "00";
                
                /// <summary>
                /// 外出中人数(コピー以外)
                /// </summary>
                public const string OUT = "01";
            }
            #endregion

            #region カギ区分
            public static class KB_VEKEY
            {
                /// <summary>
                /// 無し
                /// </summary>
                public const string NONE = "00";

                /// <summary>
                /// 預り
                /// </summary>
                public const string KEEP = "01";
            }
            #endregion

            #region 外出表示ﾌﾗｸﾞ
            public static class FL_OUTAREA
            {
                /// <summary>
                /// 非表示
                /// </summary>
                public const string NONE = "0";

                /// <summary>
                /// 表示
                /// </summary>
                public const string DISP = "1";
            }
            #endregion

            #region タブ区分
            public static class KB_VTAB 
            {
                /// <summary>
                /// フロア画面
                /// </summary>
                public const string FLOOR_DISP = "00";
                
                /// <summary>
                /// 統合画面
                /// </summary>
                public const string TOUGOU_DISP = "01";
                
                /// <summary>
                /// 外出画面
                /// </summary>
                public const string OUT_DISP = "03";
                
                /// <summary>
                /// 退店画面
                /// </summary>
                public const string TAITEN_DISP = "02";

            }
            #endregion

            #region 基本設定フラグ
            public static class FL_WDEFAULT
            {
                /// <summary>
                /// 追加設定
                /// </summary>
                public const string ADD_SETTING = "0";

                /// <summary>
                /// 基本設定
                /// </summary>
                public const string DEFAULT_SETTING = "1";
            }
            #endregion

            #region 復元フラグ
            public static class FL_RESTORE
            {
                /// <summary>
                /// 通常
                /// </summary>
                public const string NONE = "0";
                
                /// <summary>
                /// 復元
                /// </summary>
                public const string RESTORE = "1";
            }
            #endregion

            #region 洗車区分
            public static class KB_WPROCESS
            {

                /// <summary>
                /// 規定値（2工程管理）
                /// </summary>
                public const string DEFAULT = "0";

                /// <summary>
                /// 1工程管理
                /// </summary>
                public const string SINGLE = "1";
            }
            #endregion

            #region 作業完了通知区分
            public static class KB_WORK_COMP_NOTICE
            {
                /// <summary>
                /// 通知有
                /// </summary>
                public const string ON = "1";

                /// <summary>
                /// 通知無し
                /// </summary>
                public const string OFF = "0";
            }
            #endregion

            #region 作業遅延通知区分
            public static class KB_WORK_DELAY_NOTICE
            {
                /// <summary>
                /// 通知有
                /// </summary>
                public const string ON = "1";

                /// <summary>
                /// 通知無し
                /// </summary>
                public const string OFF = "0";
            }
            #endregion

            #region 作業完了前通知区分
            public static class KB_WORK_COMPBFR_NOTICE
            {
                /// <summary>
                /// 通知有
                /// </summary>
                public const string ON = "1";

                /// <summary>
                /// 通知無し
                /// </summary>
                public const string OFF = "0";
            }
            #endregion

            #region SCスタッフ表示有無区分
            public static class KB_SC_STAFF_SHOW
            {
                /// <summary>
                /// 表示有
                /// </summary>
                public const string ON = "1";

                /// <summary>
                /// 表示無し
                /// </summary>
                public const string OFF = "0";
            }
            #endregion

            #region カルテレスロケ情報取得区分
            public static class KB_KARTELESS_LOCATION
            {
                /// <summary>
                /// 取得有
                /// </summary>
                public const string ON = "1";

                /// <summary>
                /// 取得無し
                /// </summary>
                public const string OFF = "0";
            }
            #endregion

            #region "RFID有効フラグ"
            public static class KB_RFID_ENABLE
            {
                /// <summary>
                /// 有効
                /// </summary>
                public static string ENABLE = "1";

                /// <summary>
                /// 無効
                /// </summary>
                public static string DISABLE = "0";

            }
            #endregion

            #region RFID利用時（洗車モード　1：サービス洗車、2：セルフ洗車）の洗車チップの区分
            public static class KB_RFID_CHIP_WASH_MODE
            {
                /// <summary>
                /// サービス洗車
                /// </summary>
                public static string SERVICE_WASH = "1";

                /// <summary>
                /// セルフ洗車
                /// </summary>
                public static string SELF_WASH = "2";

            }
            #endregion
        }

        public static class DB_SMB
        {
            /// <summary>
            /// ＳＭＢ削除フラグ（論理削除フラグ）
            /// </summary>
            public static class DELETE_FLG
            {
                /// <summary>
                /// ＳＭＢ削除フラグ 0:削除無
                /// </summary>
                public const string NOT_DELETE = "0";

                /// <summary>
                /// ＳＭＢ削除フラグ 1:削除有
                /// </summary>
                public const string DELETE = "1";
            }

            /// <summary>
            /// 工程区分
            /// </summary>
            public static class KBN_KOTEI
            {
                /// <summary>
                /// 通常作業
                /// </summary>
                public const string NORMAL_SAGYO = "0";

                /// <summary>
                /// 最終作業
                /// </summary>
                public const string LAST_SAGYO = "1";

                /// <summary>
                /// 引取
                /// </summary>
                public const string HIKITORI = "2";

                /// <summary>
                /// 納車
                /// </summary>
                public const string NOUSYA = "3";
            }

            /// <summary>
            /// 実績ステータス
            /// </summary>
            public static class CD_JISEKIST
            {
                /// <summary>
                /// 新規
                /// </summary>
                public const string SHINKI = "XX";

                /// <summary>
                /// 未入庫
                /// </summary>
                public const string MINYUUKO = "00";

                /// <summary>
                /// 未入庫（未来店）
                /// </summary>
                public const string MIRAITEN = "01";

                /// <summary>
                /// 仮置き
                /// </summary>
                public const string KARIOKI = "02";

                /// <summary>
                /// 移管
                /// </summary>
                public const string IKAN = "03";

                /// <summary>
                /// 外注
                /// </summary>
                public const string GAICHU = "04";

                /// <summary>
                /// 引取中
                /// </summary>
                public const string HIKITORICHU = "05";

                /// <summary>
                /// 作業待ち
                /// </summary>
                public const string SAGYOMACHI = "06";

                /// <summary>
                /// 作業中
                /// </summary>
                public const string SAGYOCHU = "07";

                /// <summary>
                /// 中断
                /// </summary>
                public const string CHUDAN = "08";

                /// <summary>
                /// 洗車待ち
                /// </summary>
                public const string SENSYAMACHI = "09";

                /// <summary>
                /// 洗車中
                /// </summary>
                public const string SENSYACHU = "10";

                /// <summary>
                /// 精算待ち
                /// </summary>
                public const string SEISANMACHI = "11";

                /// <summary>
                /// 納車待ち
                /// </summary>
                public const string NOUSYAMACHI = "12";

                /// <summary>
                /// 納車中
                /// </summary>
                public const string NOUSYACHU = "13";

                /// <summary>
                /// 完了
                /// </summary>
                public const string KANRYO = "14";
            }

            /// <summary>
            /// 納車区分
            /// </summary>
            public static class KBN_NOUSYA
            {
                /// <summary>
                /// 待ち
                /// </summary>
                public const string WAIT = "0";
            }

            /// <summary>
            /// 実績区分
            /// </summary>
            public static class KBN_JISEKI
            {
                /// <summary>
                /// 1:作業
                /// </summary>
                public const string SAGYO = "1";
            }

        }

        #endregion

        #region "フォーマット"

        public static class Format
        {
            /// <summary>
            /// 来店日の日付フォーマット(コード)
            /// </summary>
            public const string DD_RAITEN = "yyyy-MM-dd";
            /// <summary>
            /// 来店日の日付フォーマット(SQL)
            /// </summary>
            public const string DD_RAITEN_SQL = "YYYY-MM-DD";

            /// <summary>
            /// 更新日時の日付フォーマット(コード)
            /// </summary>
            public const string DD_KOSIN = "yyyy-mm-dd hh24:mi:ss";
        }


        #endregion

    }
}
