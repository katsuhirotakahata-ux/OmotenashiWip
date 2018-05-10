//
// SRC_VERSION=00.01.00
// 作成者：NTPS 北中
// 作成日：2018/05/07
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017/05/07       NTPS 北中        新規作成
//

//"use strict"

/**
 *グローバル変数
 */
// 画面処理
var L30918
// ビジネスロジック
var L30918Biz
// 画面データモデル
var L30918Model
// 定数
var L30918Const

/**
 * 内部処理
 */
(function () {
    //"use strict";

    /**
     * 画面内定数
     */
    L30918Const = {

        FUNC_ID: 'SC9L30918',                   // 機能ID,
        /**
         * 設定値
         */
        DIALOG_CONFIG: {
            /**
             * ダイアログのクラス
             */
            CLASS: "RFIDDlg",
            /**
             * ダイアログの高さ
             */
            HEIGHT: "250",
            /**
             * ダイアログの横幅
             */
            WIDTH: "600"
        },

        /**
         * リストクラス
         */
        LIST_ID: "L30918-dialog-content",

        /**
         * リスト行クラス
         */
        //LIST_ROW_CLASS: "L30918-listRow",

    },


    /**
     * 画面内Model
     */
    L30918Model = {
        Setting: {
            CdKaisya: '',
            CdTenpo: '',
            CdRtt: '',
            // アクションパス保持用
            Action: {
                UPDATE_RFID: '',
            }
        }
    },


    /**
     * 画面処理
     */
    L30918 = {
        /**
         * ダイアログ初期表示
         * @param {String}   aTitle         - タイトル
         * @param {Function} listClickCallBack  - リスト押下コールバック関数
         * @param {Function} closeClickCallBack - ×ボタン押下コールバック関数
         */
        openRFIDDialog: function (aTitle, listClickCallBack, closeClickCallBack) {

            //引数確認
            var title = (aTitle) ? aTitle : "";                                                 //タイトル
            var listCallBack = (listClickCallBack && typeof listClickCallBack == "function")    //左ボタンコールバック関数
                                ? listClickCallBack : function () { return; };
            var closeCallBack = (closeClickCallBack && typeof closeClickCallBack == "function")
                                ? closeClickCallBack : function () { return; };                 //右ボタンコールバック関数

            //ダイアログ表示
            var dlg = L30918Biz.DispDialog(title, listCallBack, closeCallBack);

            //×ボタンからフォーカスを外す
            $("." + L30918Const.DIALOG_CONFIG.CLASS + " .ui-dialog-titlebar-close").blur();

            //ダイアログ内関数を有効化
            L30918.enableDialogFunction(listCallBack, closeCallBack);

        },

        /**
         * ダイアログ内の関数を有効化する
         * @param   {Function} listClickCallBack   - リスト押下コールバック関数
         * @param   {Function} closeClickCallBack  - ×ボタン押下コールバック関数
         */
        enableDialogFunction: function (listClickCallBack, closeClickCallBack) {

            //登録ボタン押下時処理
            $(".L30918-regist").on("click", function (event) {
                L30918Biz.processRegistClickCallBack(event, listClickCallBack);
                return;
            });

            //キャンセルボタン押下時関数を設定
            $(".L30918-cancel").on("click", function (event) {
                L30918Biz.processCloseClickCallBack(this, event, closeClickCallBack);
                return;
            });

            //閉じるボタン押下時関数を設定
            $("." + L30918Const.DIALOG_CONFIG.CLASS + " .ui-dialog-titlebar-close").on("click", function (event) {
                L30918Biz.processCloseClickCallBack(this, event, closeClickCallBack);
                return;
            });

        },
    },

    L30918Biz = {
        /**
         * ダイアログを表示する
         * @param {Function} listClickCallBack  - リスト押下コールバック関数
         * @param {Function} closeClickCallBack - ×ボタン押下コールバック関数
         * @return {Object}   ダイアログオブジェクト
         */
        DispDialog: function (aTitle) {
            //設定値キャッシュ
            var cfg = L30918Const.DIALOG_CONFIG;

            //ダイアログ表示
            var dlg = $("#" + L30918Const.LIST_ID).dialog({
                title: aTitle,                              //タイトル
                height: cfg.HEIGHT,                         //高さ
                width: cfg.WIDTH,                           //横幅
                resizable: false,                           //サイズ変更
                closeOnEscape: false,                       //ESCキー押下で閉じない
                modal: true,                                //背面モーダル
                dialogClass: cfg.CLASS,                     //ダイアログのclass
            });

            return dlg;
        },

        /**
         * リスト押下時コールバック関数を実行・ダイアログクローズ
         *
         * @param {object}   self        - クリック要素
         * @param {function} callBackFnc - コールバック関数
         */
        processRegistClickCallBack: function (event, callBackFnc) {
            //リストボックスの値を取得
            var RFID =$(".L30918-select").val();

            callBackFnc(RFID);
            L30918Biz.closeRFIDDlg();
        },

        /**
         * ×ボタン押下時コールバック関数実行・ダイアログクローズ
         *
         * @param {function} callBackFnc - コールバック関数
         */
        processCloseClickCallBack: function (self, event, callBackFnc) {
            //×ボタン押下時関数
            callBackFnc();
            L30918Biz.closeRFIDDlg();

        },

        /**
         * 要素から各値を取得
         * @param  {string} elm - DOM要素文字列
         * @return {object} elmに入ってる顧客情報カスタムデータオブジェクト
         */
        readCustomerInfo: function (elm) {
            //DOM要素をキャッシュ
            var $elm = $(elm).closest("tr");

            //要素をオブジェクトとして返す
            return {
                rttid: $elm.data("rttid"),
                chipNo: $elm.data("chipno"),
                floorCd: $elm.data("floorcd"),
                url: $elm.data("url"),
                layout: $elm.data('layout')
            }
        },

        /**
         * ダイアログを閉じる
         */
        closeRFIDDlg: function () {
            $("#" + L30918Const.LIST_ID).dialog('close');
            $("#" + L30918Const.LIST_ID).remove();
        },

    }
})();


