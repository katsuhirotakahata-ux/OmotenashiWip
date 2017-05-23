//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 北中
// 作成日：2017/03/29
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017/05/22       NTPS 北中        新規作成
//

/**
 * @fileOverview お客様検索リストダイアログ(L30342).
 */

// 画面処理
var L30342
// ビジネスロジック
var L30342Biz
// 画面データモデル
var L30342Model
// 定数
var L30342Const
(function () {

    L30342 = {

        /**
         * ダイアログ初期表示
         * @param {String}   aTitle         - タイトル
         * @param {Function} listClickCallBack  - リスト押下コールバック関数
         * @param {Function} closeClickCallBack - ×ボタン押下コールバック関数
         */
        openSearchDialog: function (aTitle, listClickCallBack, closeClickCallBack) {

            //引数確認
            var title = (aTitle) ? aTitle : "";                                         //タイトル
            var targetDt = (aDatetime && typeof aDatetime === "object")
            var leftCallBack = (aLeftCallBack || typeof aLeftCallBack != "function")    //左ボタンコールバック関数
                                ? aLeftCallBack : function () { return; };
            var rightCallBack = (aRightCallBack || typeof aRightCallBack != "function")
                                ? aRightCallBack : function () { return; };             //右ボタンコールバック関数

            //ダイアログに表示する要素を作成
            L30342.createDialogElm(id);

            //ダイアログ表示
            var dlg = L30342.DispDialog(title, leftBtnWord, rightBtnWord, leftCallBack, rightCallBack);

        },

        /**
         * ダイアログボタン押下時の処理
         * @param   {Function} aCallBack  - コールバック関数
         * @return  {Function} コールバック関数(ボタンフラグ, 選択時間)実行, ダイアログクローズ, ダイアログ内容削除
         */
        onClickListRow: function (aCallBack) {
            return function () {
                if(typeof aCallBack === "function") aCallBack(aFlg, SC9L30339.getDateTimeValue());
                $(this).dialog('close');
                $(".dlgContent").remove();
            };
        },

        /**
         * ダイアログ内の関数を有効化する
         * @param   {Function} listClickCallBack   - リスト押下コールバック関数
         * @param   {Function} closeClickCallBack  - ×ボタン押下コールバック関数
         */
        enableDialogFunction: function (listClickCallBack, closeClickCallBack) {

            //リスト押下時関数を設定
            $(L30342Const.LIST_ROW.SELECTER).on("click", function (self) {
                //DOM要素をキャッシュ
                var $elm = $(self).closest("tr");
                //各データをキャッシュ
                var rttid  = $elm.attr("rttid");
                var chipNo = $eml.attr("chipNo");
                var tabCd  = $elm.attr("tabCd");
                var tabKb  = $elm.attr("tabCd");
                listClickCallBack(rttid, chipNo, tabCd, tabKb);
                return;
            });

            //閉じるボタン押下時関数を設定
            $(L30342Const.CLOSE_BTN.SELECTER).on("click", function (self) {
                closeClickCallBack();
                return;
            });


        }

    };

    L30342Const = {
        /**
         * 設定値
         */
        DIALOG_CONFIG: {
            /**
             * ダイアログのクラス
             */
            DIALOG_CLASS: "searchDlg",
            /**
             * ダイアログの高さ
             */
            DIALOG_HEIGHT: "500",
            /**
             * ダイアログの横幅
             */
            DIALOG_WIDTH: "550"
        },

        /**
         * リスト行クラス
         */
        LIST_ROW: {
            //クラス名
            CLASS: "L30342-listRow",
            //セレクタ
            SELECTER: ".L30342-listRow"
        },

        /**
         * ×ボタンクラス
         */
        CLOSE_BTN: {
            //クラス名
            CLASS: "L30342-CloseBtn",
            //セレクタ
            SELECTER: ".L30342-CloseBtn"
        }
    };

    L30342Model = {

    };

    L30342Biz = {

        /**
         * ダイアログを表示する
         * @param {Function} listClickCallBack  - リスト押下コールバック関数
         * @param {Function} closeClickCallBack - ×ボタン押下コールバック関数
         * @return {Object}   ダイアログオブジェクト
         */
        DispDialog: function (aTitle) {
            //設定値キャッシュ
            var cfg = L30342Const.DIALOG_CONFIG;

            //ダイアログ表示
            var dlg = $(".L30342-dialog-content").dialog({
                title: aTitle,                              //タイトル
                height: cfg.DIALOG_HEIGHT,                  //高さ
                width: cfg.DIALOG_WIDTH,                    //横幅
                resizable: false,                           //サイズ変更
                closeOnEscape: false,                       //ESCキー押下で閉じない
                modal: true,                                //背面モーダル
                dialogClass: cfg.DIALOG_CLASS,              //ダイアログのclass
            });

            return dlg;
        },
    };

})();

// 初期化
$(function () {
        /**
         * 設定値
         */
        DIALOG_CONFIG: {
            /**
             * ダイアログのクラス
             */
            DIALOG_CLASS: "timeDlg",
            /**
             * ダイアログの高さ
             */
            DIALOG_HEIGHT: "500",
            /**
             * ダイアログの横幅
             */
            DIALOG_WIDTH: "550"

        },
});
