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
            var listCallBack = (aLeftCallBack || typeof aLeftCallBack != "function")    //左ボタンコールバック関数
                                ? aLeftCallBack : function () { return; };
            var closeCallBack = (aRightCallBack || typeof aRightCallBack != "function")
                                ? aRightCallBack : function () { return; };             //右ボタンコールバック関数

            //ダイアログに表示する要素を作成
            L30342.createDialogElm(id);

            //ダイアログ表示
            var dlg = L30342Biz.DispDialog(title, listCallBack, closeCallBack);

            //ダイアログ内DOM要素に属性追加
            L30342.addDialogDomOptional();

            //ダイアログ内関数を有効化
            L30342.enableDialogFunction(listCallBack, closeCallBack);

        },

        /**
         * ダイアログ内の関数を有効化する
         * @param   {Function} listClickCallBack   - リスト押下コールバック関数
         * @param   {Function} closeClickCallBack  - ×ボタン押下コールバック関数
         */
        enableDialogFunction: function (listClickCallBack, closeClickCallBack) {

            //リスト押下時関数を設定
            $("." + L30342Const.LIST_ROW_CLASS).on("click", function (self) {
                L30342Biz.processListClickCallBack(self, listClickCallBack);
                return;
            });

            //閉じるボタン押下時関数を設定
            $("." + L30342Const.DIALOG_CONFIG.CLASS + " .ui-dialog-titlebar-close").on("click", function () {
                L30342Biz.processCloseClickCallBack(closeClickCallBack);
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
            CLASS: "searchDlg",
            /**
             * ダイアログの高さ
             */
            HEIGHT: "500",
            /**
             * ダイアログの横幅
             */
            WIDTH: "550"
        },

        /**
         * リストクラス
         */
        LIST_CLASS: "L30342-content",

        /**
         * リスト行クラス
         */
        LIST_ROW_CLASS: "L30342-listRow",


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

        /**
         * リスト押下時コールバック関数を実行・ダイアログクローズ
         *
         * @param {object}   self        - クリック要素
         * @param {function} callBackFnc - コールバック関数
         */
        processListClickCallBack: function (self, callBackFnc) {
            ////DOM要素をキャッシュ
            //var $elm = $(self).closest("tr");
            ////各データをキャッシュ
            //var rttid  = $elm.attr("rttid");
            //var chipNo = $eml.attr("chipNo");
            //var tabCd  = $elm.attr("tabCd");
            //var tabKb  = $elm.attr("tabCd");
            //callBackFnc(rttid, chipNo, tabCd, tabKb);
        },

        /**
         * ×ボタン押下時コールバック関数実行・ダイアログクローズ
         *
         * @param {function} callBackFnc - コールバック関数
         */
        processCloseClickCallBack: function (callBackFnc) {
            ////×ボタン押下時関数
            //callBackFnc();
        }

    };

})();

// 初期化
$(function () {
});
