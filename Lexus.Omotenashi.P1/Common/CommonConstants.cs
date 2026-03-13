using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OmotenashiPortalSite.Common
{
    public static class CommonConstants
    {
        /// <summary>
        /// ダウンロードファイル区分
        /// </summary>
        public static class KbDonwloadFile
        {
            /// <summary>帳票</summary>
            public static readonly string TYOUHYOU = "1";

            /// <summary>マニュアル</summary>
            public static readonly string MANUAL = "2";

            /// <summary>通知</summary>
            public static readonly string TUTI = "3";

            /// <summary>その他</summary>
            public static readonly string OTHER = "5";
        }

        /// <summary>
        /// フラグ
        /// </summary>
        public static class FLG
        {
            /// <summary>OFF</summary>
            public static readonly string OFF = "0";

            /// <summary>ON</summary>
            public static readonly string ON = "1";
        }

        /// <summary>
        /// 対象端末フラグ
        /// </summary>
        public static class Taisyo_FLG
        {
            /// <summary>OFF</summary>
            public static readonly string OFF = "‐";

            /// <summary>ON</summary>
            public static readonly string ON = "〇";
        }

        /// <summary>
        /// 画面情報
        /// </summary>
        public static class GamenInfo
        {
            /// <summary>ポータルホーム</summary>
            public static readonly string HOME = "Home";

            /// <summary>申請書類ダウンロード</summary>
            public static readonly string DOWNLOADFILELIST = "DownloadFileList";

            /// <summary>マニュアルダウンロード</summary>
            public static readonly string DOWNLOADMANUAL = "DownloadManual";
        }

        /// <summary>
        /// 通知分類
        /// </summary>
        public static class TUTIBUN_KBNMEI
        {
            /// <summary>障害</summary>
            public static readonly string SYOGAI = "障害";

            /// <summary>緊急</summary>
            public static readonly string KINKU = "緊急";

            /// <summary>システム関係</summary>
            public static readonly string SYSTEM = "システム関係";

            /// <summary>FAQ</summary>
            public static readonly string FAQ = "FAQ";

            /// <summary>その他お知らせ</summary>
            public static readonly string OTHER = "その他お知らせ";
        }

        /// <summary>
        /// ファイル区分名
        /// </summary>
        public static class FILE_KBNMEI
        {
            /// <summary>申請書類</summary>
            public static readonly string REPORT = "申請書類";

            /// <summary>マニュアル</summary>
            public static readonly string MANUAL = "マニュアル";

        }

        /// <summary>
        /// 添付ファイル格納先変換文字列
        /// </summary>
        public static class ConvTempFile
        {
            /// <summary>フロント画面</summary>
            public static readonly string FRONT = "website";

            /// <summary>マスメン</summary>
            public static readonly string MASMEN = "masterMaintenance";
        }

        /// <summary>
        /// 画面ヘッダー情報
        /// </summary>
        public static class GamenHeaderInfo
        {
            /// <summary>ポータルホーム新規</summary>
            public static readonly string HOME_SHINKI = "お知らせ登録";

            /// <summary>ポータルホーム編集</summary>
            public static readonly string HOME_HENSYU = "お知らせ編集";

            /// <summary>申請書類ダウンロード新規</summary>
            public static readonly string DOWNLOADFILELIST_SHINKI = "申請書類ダウンロード登録";

            /// <summary>申請書類ダウンロード編集</summary>
            public static readonly string DOWNLOADFILELIST_HENSYU = "申請書類ダウンロード編集";

            /// <summary>マニュアルダウンロード新規</summary>
            public static readonly string DOWNLOADMANUAL_SHINKI = "マニュアルダウンロード登録";

            /// <summary>マニュアルダウンロード編集</summary>
            public static readonly string DOWNLOADMANUAL_HENSYU = "マニュアルダウンロード編集";
        }

        /// <summary>
        /// 添付ファイルパス
        /// </summary>
        public static class FilePath
        {
            /// <summary>申請書類</summary>
            public static readonly string REPORT = "./Documents/Report/";

            /// <summary>マニュアル</summary>
            public static readonly string MANUAL = "./Documents/Manual/";
        }

        /// <summary>
        /// DML文用固定値
        /// </summary>
        public static class DMLConst
        {
            /// <summary>ユーザID</summary>
            public static readonly string USERID = "helpdesk";

            /// <summary>APPID(ファイルアップロード)</summary>
            public static readonly string FUPAPPID = "FUpload";

        }

        /// <summary>
        /// 登録時入力内容確認メッセージ
        /// </summary>
        public static class InputCheckMessage
        {
            /// <summary>分類空白</summary>
            public static readonly string MSG001 = "分類が未選択の為、リストから対象となる分類を選択してください。";
            /// <summary>件名空白</summary>
            public static readonly string MSG002 = "件名が空白の為、件名に入力をしてください。";
            /// <summary>件名桁数超過</summary>
            public static readonly string MSG003 = "件名に登録出来る桁数を超えています。入力内容の見直しを実施してください。";
            /// <summary>内容空白</summary>
            public static readonly string MSG004 = "内容が空白の為、内容に入力をしてください。";
            /// <summary>内容桁数超過</summary>
            public static readonly string MSG005 = "内容に登録出来る桁数を超えています。入力内容の見直しを実施してください。";
            /// <summary>開始日空白</summary>
            public static readonly string MSG006 = "通知期間の開始日付が未入力です。入力を実施してください。";
            /// <summary>開始日不正</summary>
            public static readonly string MSG007 = "通知期間の開始日付が正しくありません。日付の修正をしてください。";
            /// <summary>終了日空白</summary>
            public static readonly string MSG008 = "通知期間の終了日付が未入力です。入力を実施してください。";
            /// <summary>終了日不正</summary>
            public static readonly string MSG009 = "通知期間の終了日付が正しくありません。日付の修正をしてください。";
            /// <summary>期間逆転</summary>
            public static readonly string MSG010 = "通知期間開始日時が通知期間終了日時より未来になっています。";
            /// <summary>添付ファイル重複</summary>
            public static readonly string MSG011 = "同じファイルは指定できません。添付ファイルを確認してください。";
            /// <summary>販売店空白</summary>
            public static readonly string MSG012 = "販売店を選択してください。";
            /// <summary>上書き保存確認</summary>
            public static readonly string MSG013 = "添付ファイルの上書きを行いますが、よろしいでしょうか。";
            /// <summary>添付ファイル不正</summary>
            public static readonly string MSG014 = "指定した添付ファイルが存在しません。添付ファイルの確認をしてください。";
            /// <summary>削除確認</summary>
            public static readonly string MSG015 = "削除のチェックがされているため、今後は登録画面での更新が出来なくなりますが、よろしいでしょうか。";
            /// <summary>htmlタグ不正</summary>
            public static readonly string MSG016 = "htmlタグは使用できません。入力内容の見直しを実施してください。";
        }

        /// <summary>
        /// 登録時メッセージ
        /// </summary>
        public static class Message
        {
            /// <summary>上書き保存</summary>
            public static readonly string MSG_001 = "ファイルが既に存在したため、上書き保存しました。";
            /// <summary>アップロード完了</summary>
            public static readonly string MSG_002 = "ファイルのアップロードが完了しました。";
            /// <summary>登録処理完了</summary>
            public static readonly string MSG_003 = "登録処理が完了しました。";
            /// <summary>更新処理完了</summary>
            public static readonly string MSG_004 = "更新処理が完了しました。";
            /// <summary>通知情報テーブル反映失敗</summary>
            public static readonly string MSG_005 = "登録に失敗しました。";
            /// <summary>ホーム画面で出力対象レコード0件の時</summary>
            public static readonly string MSG_006 = "現在、お知らせはありません。";
            /// <summary>申請書類ダウンロード画面で出力対象レコード0件の時</summary>
            public static readonly string MSG_007 = "現在、申請書類はありません。";
            /// <summary>マニュアルダウンロード画面で出力対象レコード0件の時</summary>
            public static readonly string MSG_008 = "現在、マニュアルはありません。";
            /// <summary>ファイル管理情報テーブル反映失敗</summary>
            public static readonly string MSG_009 = "登録に失敗しました。";
            /// <summary>添付ファイルアップロード失敗</summary>
            public static readonly string MSG_010 = "添付ファイルアップロードに失敗しました。";
            /// <summary>添付ファイルのTempフォルダへの格納失敗</summary>
            public static readonly string MSG_011 = "添付ファイルのTempフォルダへの格納に失敗しました。";
            /// <summary>ポータルホーム画面に表示するお知らせ情報が存在しない時</summary>
            public static readonly string MSG_012 = "現在、お知らせはありません。";


        }
    }
}