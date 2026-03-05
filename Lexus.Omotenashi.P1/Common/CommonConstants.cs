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
        /// メッセージ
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