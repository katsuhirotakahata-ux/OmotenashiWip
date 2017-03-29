//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 北中
// 作成日：2017/03/29
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017/03/29       NTPS 北中        新規作成
//

/**
 * @fileOverview 外出戻り時間登録(L30339).
 */

/**
 * グローバル変数.
 */
var SC9L30339;

(function () {

    SC9L30339 = {
        /**
         * 設定値
         */
        CONST_CONFIG: {
            /**
             * ダイアログのクラス
             */
            DIALOG_CLASS: "retTimeDlg",
            /**
             * ダイアログ表示内容のクラス
             */
            DIALOG_CONTENT_CLASS: "dlgContent",
            /**
             * 時間ドラム表示部のID
             */
            DIALOG_DRUM_ID: "drumroll",
            /**
             * 時間ドラム表示部のCLASS
             */
            DIALOG_DRUM_CLASS: "drumroll",
            /**
             * 時間選択バーのクラス
             */
            DIALOG_SELECT_CLASS: "ans",
            /**
             * ダイアログの高さ
             */
            DIALOG_HEIGHT: "500",
            /**
             * ダイアログの横幅
             */
            DIALOG_WIDTH: "550",
            /**
             * 設定できる時間間隔
             */
            ADJUST_MINITS: 15

        },

        
        /**
         * ダイアログ初期表示
         * @param {Function} aCallBack - コールバック関数
         */
        openReturnTime: function (aCallBack) {

            //引数が関数でない場合
            if (typeof aCallBack != "function") return;

            //グローバルからキャッシュ
            var cfg = SC9L30339.CONST_CONFIG;               //設定値

            //ダイアログに表示する要素を作成
            SC9L30339.createDialogElm();

            //ダイアログ表示
            var dlg = SC9L30339.dispDialog(aCallBack);

            //ドラムロール内容生成
            initDatetimeDrumroll(cfg.DIALOG_DRUM_ID, SC9L30339.increaseNearMin(), cfg.ADJUST_MINITS, 0, false);

        },

        /**
         * 
         */
        createDialogElm: function () {
            //グローバルから設定値キャッシュ
            var cfg = SC9L30339.CONST_CONFIG;

            //ダイアログに表示する要素を作成
            var addHtml = [];
            addHtml.push(  "<div class='" + cfg.DIALOG_CONTENT_CLASS + "'>");           //表示部
            addHtml.push("      <div id='" + cfg.DIALOG_DRUM_ID +
                                        "' class='" + cfg.DIALOG_DRUM_CLASS + "'>");    //ドラムロール
            addHtml.push(  "        <div class='" + cfg.DIALOG_SELECT_CLASS + "'>");    //選択バー
            addHtml.push(  "            <input type='hidden' value=''>");               //値格納部
            addHtml.push(  "        </div>");
            addHtml.push(  "        <ul class='day'></ul>");                            //日付選択部
            addHtml.push(  "        <ul class='hour'></ul>");                           //時間選択部
            addHtml.push(  "        <ul class='min'></ul>");                            //分選択部
            addHtml.push(  "    </div>");
            addHtml.push(  "</div>");

            //ダイアログ表示内容生成
            $("html body").append(addHtml.join(" "));
        },

        /**
         * 
         * @param  {Function} aCallBack
         * @return {Object}
         */
        dispDialog: function (aCallBack) {

            //グローバルからキャッシュ
            var cfg = SC9L30339.CONST_CONFIG;               //設定値
            var onClickDlgBtn = SC9L30339.onClickDlgBtn;    //ボタン押下時関数

            //ダイアログ表示
            var dlg = $("." + cfg.DIALOG_CONTENT_CLASS).dialog({
                title: "外出戻り時間",                                   //タイトル
                height: cfg.DIALOG_HEIGHT,                              //高さ
                width: cfg.DIALOG_WIDTH,                                //横幅
                resizable: false,                                       //サイズ変更
                closeOnEscape: false,                                   //ESCキー押下で閉じる
                modal: true,                                            //背面モーダル
                dialogClass: cfg.DIALOG_CLASS,                          //ダイアログのclass
                buttons: {                                              //表示するボタン
                    "キャンセル": onClickDlgBtn(this, aCallBack, 0),
                    "登録": onClickDlgBtn(this, aCallBack, 1)
                }
            });

            return dlg;
        },

        /**
         * 現在時刻に設定時間間隔を加算
         * @return {Datetime} 現在時刻 + 設定時間間隔
         */
         increaseNearMin: function () {
            //グローバルから設定時間間隔をキャッシュ
            var ajtMin = SC9L30339.CONST_CONFIG.ADJUST_MINITS;
            //現在日時
            var nDate = new Date();

            //設定時間間隔で割り切れるときは現在時刻を返す
            return (nDate.getMinutes() % ajtMin === 0)
                        ? nDate
                        : nDate.setMinutes(nDate.getMinutes() + ajtMin);
         },

        /**
         * ダイアログボタン押下時の処理
         * @param   {Object}   aSelf      - ダイアログオブジェクト
         * @param   {Function} aCallBack  - コールバック関数
         * @param   {Number}   aFlg       - 結果　　0: キャンセル, 1: 登録
         * @return  コールバック関数実行, ダイアログクローズ, ダイアログ内容削除
         */
        onClickDlgBtn: function (aSelf, aCallBack, aFlg) {
            return function () {
                aCallBack(aFlg, SC9L30339.getDateTimeValue(SC9L30339.CONST_CONFIG.DIALOG_SELECT_CLASS));
                $(this).dialog('close');
                $("." + SC9L30339.CONST_CONFIG.DIALOG_CONTENT_CLASS).remove();
            };
        },

        /**
         * ドラムで設定した値を取得する
         * @param  {String}     aClass - ダイアログのクラス名
         * @return {DateTime}   選択日時
         */
        getDateTimeValue: function (aClass) {
            return new Date($("." + aClass + " input[type='hidden']").val());
        }

    }
    
})();


/***********************************************
 * 開発用 Start
 ***********************************************/
/**
 * 親要素で用意するもの
 */
var parent = {
        /**
         * ドラッグ要素のセレクタ
         */
        DRAG_ELM: ".chip",
        /**
         * ドロップ要素のセレクタ
         */
        DROP_ELM: "#goingOut",
        /**
         * 開発用コールバック関数
         */
        success: function (aFlg, aDateTime) {
            console.log("結果: " + aFlg + "  指定された日時: " + aDateTime);
        }

    }
/**************************************************
 * 開発用 End
 ***************************************************/