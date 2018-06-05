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

        
        /**
         * ダイアログ初期表示
         * @param {String}   aTitle         - タイトル
         * @param {Datetime} aDateTime      - 指定日付
         * @param {String}   aLeftBtnWord   - 左ボタン文言
         * @param {String}   aRightBtnWord  - 右ボタン文言
         * @param {Function} aLeftCallBack  - 左ボタンコールバック関数
         * @param {Function} aRightCallBack - 右ボタンコールバック関数
         * @param {String}   aId            - ドラムロールID
         * @param {Number}   aInterval      - 分の表示間隔
         * @param {Number}   aDateRange     - 日付範囲（0:今日以降1年間、1:初期日時を中心に1年間）
         * @param {Number}   aReadOnly      - 読取専用フラグ
         */
        openTimeDialog: function (aTitle, aDatetime, aLeftBtnWord, aRightBtnWord,
                                  aLeftCallBack, aRightCallBack, aId, aInterval, aDataRange, aReadOnly) {

            //引数確認
            var title = (aTitle) ? aTitle : "";                                         //タイトル
            var targetDt = (aDatetime && typeof aDatetime === "object")
                                ? aDatetime : new Date();                               //指定日付(なければ今の日時を格納)
            var leftBtnWord = (aLeftBtnWord) ? aLeftBtnWord : "";                       //左ボタン文言
            var rightBtnWord = (aRightBtnWord) ? aRightBtnWord : "";                    //右ボタン文言
            var leftCallBack = (aLeftCallBack || typeof aLeftCallBack != "function")    //左ボタンコールバック関数
                                ? aLeftCallBack : function () { return; };
            var rightCallBack = (aRightCallBack || typeof aRightCallBack != "function")
                                ? aRightCallBack : function () { return; };             //右ボタンコールバック関数
            var id = (aId) ? aId : "drumroll";                                          //ドラムロールID
            var interval = (aInterval) ? aInterval : 15                                 //分の表示間隔
            var dataRange = (aDataRange) ? aDataRange : 0                               //日付範囲
            var readOnly = (aReadOnly) ? aReadOnly : 0                                  //読み取り専用フラグ

            //ダイアログに表示する要素を作成
            SC9L30339.createDialogElm(id);

            //ダイアログ表示
            var dlg = SC9L30339.dispDialog(title, leftBtnWord, rightBtnWord, leftCallBack, rightCallBack);

            //ドラムロール内容生成
            initDatetimeDrumroll(id, SC9L30339.increaseNearTime(targetDt, interval), interval, dataRange, readOnly);

        },

        /**
         * ダイアログ初期表示（指定無し許容）
         * @param {String}   aTitle         - タイトル
         * @param {string}   aDate          - 指定日付
         * @param {string}   aTime          - 指定時間
         * @param {String}   aLeftBtnWord   - 左ボタン文言
         * @param {String}   aRightBtnWord  - 右ボタン文言
         * @param {Function} aLeftCallBack  - 左ボタンコールバック関数
         * @param {Function} aRightCallBack - 右ボタンコールバック関数
         * @param {String}   aId            - ドラムロールID
         * @param {Number}   aInterval      - 分の表示間隔
         * @param {Number}   aDateRange     - 日付範囲（0:今日以降1年間、1:初期日時を中心に1年間）
         * @param {Number}   aReadOnly      - 読取専用フラグ
         */
        openUnSelectTimeDialog: function (aTitle, aDate, aTime, aLeftBtnWord, aRightBtnWord,
                                          aLeftCallBack, aRightCallBack, aId, aInterval, aDataRange, aReadOnly) {

            //引数確認
            var title = (aTitle) ? aTitle : "";                                         //タイトル


            var leftBtnWord = (aLeftBtnWord) ? aLeftBtnWord : "";                       //左ボタン文言
            var rightBtnWord = (aRightBtnWord) ? aRightBtnWord : "";                    //右ボタン文言
            var leftCallBack = (aLeftCallBack || typeof aLeftCallBack != "function")    //左ボタンコールバック関数
                                ? aLeftCallBack : function () { return; };
            var rightCallBack = (aRightCallBack || typeof aRightCallBack != "function")
                                ? aRightCallBack : function () { return; };             //右ボタンコールバック関数
            var id = (aId) ? aId : "drumroll";                                          //ドラムロールID
            var interval = (aInterval) ? aInterval : 15                                 //分の表示間隔
            var dataRange = (aDataRange) ? aDataRange : 0                               //日付範囲
            var readOnly = (aReadOnly) ? aReadOnly : 0                                  //読み取り専用フラグ

            var targetDt = SC9L30339.convertDispDate(aDate, aTime, interval);           // 表示時間

            //ダイアログに表示する要素を作成
            SC9L30339.createDialogElm(id);

            //ダイアログ表示
            var dlg = SC9L30339.dispDialog(title, leftBtnWord, rightBtnWord, leftCallBack, rightCallBack);

            // ドラムロール内容生成
            initDatetimeDrumrollWithUnspecified(id, targetDt, interval, dataRange, readOnly);
        },

        /**
         * ダイアログに表示する要素を作成.
         * @param {String} aId - ドラムロールのタグID
         */
        createDialogElm: function (aId) {
            //グローバルから設定値キャッシュ
            var cfg = SC9L30339.DIALOG_CONFIG;

            //ダイアログに表示する要素を作成
            var addHtml = [];
            addHtml.push(  "<div class='dlgContent'>");                                 //表示部
            addHtml.push("      <div id='" + aId +
                                        "' class='drumroll'>");                         //ドラムロール
            addHtml.push(  "        <div class='ans'>");                                //選択バー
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
         * ダイアログを表示する
         * @param  {String}   aTitle         - ダイアログタイトル
         * @param  {String}   aLeftBtnWord   - 左ボタン文言
         * @param  {String}   aRightBtnWord  - 右ボタン文言
         * @param  {Function} aLeftCallBack  - 左ボタンコールバック関数
         * @param  {Function} aRightCallBack - 右ボタンコールバック関数
         * @return {Object}   ダイアログオブジェクト
         */
        dispDialog: function (aTitle, aLeftBtnWord, aRightBtnWord, aLeftCallBack, aRightCallBack) {

            //グローバルからキャッシュ
            var cfg = SC9L30339.DIALOG_CONFIG;                       //設定値
            var onClickDlgBtn = SC9L30339.onClickDlgBtn;            //ボタン押下時関数

            //ボタン設定オブジェクト
            var btnConfig = {}
            //ボタンオブジェクトに文言とコールバック関数を追加
            if (aLeftBtnWord) btnConfig[aLeftBtnWord] = onClickDlgBtn(aLeftCallBack, 0);        //左ボタン
            if (aRightBtnWord) btnConfig[aRightBtnWord] = onClickDlgBtn(aRightCallBack, 1);     //右ボタン

            //左ボタン・右ボタン共に存在しないとき"閉じる"ボタンを追加
            if (!aLeftBtnWord && !aRightBtnWord) btnConfig["閉じる"]
                                            = onClickDlgBtn(function () { return;}, 0);



            //ダイアログ表示
            var dlg = $(".dlgContent").dialog({
                title           : aTitle,                           //タイトル
                height          : cfg.DIALOG_HEIGHT,                //高さ
                width           : cfg.DIALOG_WIDTH,                 //横幅
                resizable       : false,                            //サイズ変更
                closeOnEscape   : false,                            //ESCキー押下で閉じない
                modal           : true,                             //背面モーダル
                dialogClass     : cfg.DIALOG_CLASS,                 //ダイアログのclass
                buttons         : btnConfig                         //表示するボタン
            });

            return dlg;
        },


        /**
         * 現在時刻に分の表示間隔を加算
         * @param  {Datetime} aDatetime - 指定日付
         * @param  {Number}   aInterval - 分の表示間隔
         * @return {Datetime} 現在時刻 + 分の表示間隔
         */
         increaseNearTime: function (aDateTime, aInterval) {
            //分の表示間隔で割り切れるときは現在時刻を返す
            return (aDateTime.getMinutes() % aInterval === 0)
                        ? aDateTime
                        : new Date(aDateTime.setMinutes(aDateTime.getMinutes() + aInterval));
         },


        /**
         * ダイアログボタン押下時の処理
         * @param   {Function} aCallBack  - コールバック関数
         * @param   {Number}   aFlg       - 結果　　0: 左ボタン, 1: 右ボタン
         * @return  {Function} コールバック関数(ボタンフラグ, 選択時間)実行, ダイアログクローズ, ダイアログ内容削除
         */
        onClickDlgBtn: function (aCallBack, aFlg) {
            return function () {
                var dtUModori = $(".ans input[type='hidden']").val();
                if (SC9L30339.checkDateTimeFormat(dtUModori) || aFlg == 0) {
                    if(typeof aCallBack === "function") aCallBack(aFlg, SC9L30339.getDateTimeValue());
                    $(this).dialog('close');
                    $(".dlgContent").remove();
                }
                else {
                    L3Common.ErrDailog("戻り時間の取得に失敗しました\nもう一度戻り時間を選択しなおして決定を押下してください");
                }
            };
        },

        /**
         * ドラムで設定した値を取得する
         * @return {DateTime}   選択日時
         */
        getDateTimeValue: function () {
            return new Date($(".ans input[type='hidden']").val());
        },

        /**
         * ドラムで設定した値を取得する(指定無し許容)
         * @return {object}   選択日時
         */
        getUnSelectDateTimeValue: function () {

            var dtUModori = $(".ans input[type='hidden']").val();

            var formattedDate = dtUModori.split(' ')[0]
            var formattedTime = dtUModori.split(' ')[1]

            var obj = {
                /**
                 * 来店通知ID
                 */
                dt: formattedDate,
                /**
                  * 来店通知ID
                  */
                tm: formattedTime,
            }

            return obj;
        },

        /**
         * 日付フォーマット処理
         * @param {Date} date - 対象
         * @param {string} format - フォーマット
         */
        convertDate: function (date, time) {
            var year
            var month
            var day

            if (!L3Common.isNullOrEmpty(date) && (date != '')) {
                year = date.toString().substr(0, 4)
                month = date.toString().substr(4, 2)
                day = date.toString().substr(6, 2)
            }
            else {
                var d = new Date()
                year = d.getFullYear()
                month = d.getMonth() + 1
                day = d.getDate()
            }

            var hour;
            var minutes;

            if (!L3Common.isNullOrEmpty(time) && (time != "")) {
                hour = time.toString().substr(0, 2);
                minutes = time.toString().substr(2, 2);
            }
            else {
                hour = "--";
                minutes = "--";
            }

            //return new Date(year + "/" + month + "/" + day + " " + hour + ":" + minutes);
            return (year + "/" + month + "/" + day + " " + hour + ":" + minutes);
        },

        /**
         * 日付フォーマット処理
         * @param {Date} date - 対象
         * @param {string} format - フォーマット
         */
        convertDispDate: function (aDate, time, interval) {

            var result
            var date
            if (!L3Common.isNullOrEmpty(time) && (time != "")) {

                date = new Date(SC9L30339.convertDate(aDate, time));
            }
            else
            {
                date = new Date()
            }
            date = SC9L30339.increaseNearTime(date, interval);

            return date;
        },

        /* 
            入力データがYYYY/MM/DD HH:MM形式またはYYYY/MM/DD --:--であるかをチェックする
            @param [string]   日付時刻データ
            @return [boolean] true:チェックOK false:チェックNG 
        */
        checkDateTimeFormat: function (inDateTime) {
            if (inDateTime.match(/^\d{4}\/\d{2}\/\d{2} \d{2}:\d{2}$/)) {
                return true;
            }
            else if (inDateTime.match(/^\d{4}\/\d{2}\/\d{2} --:--$/)) {
                return true;
            }
            else {
                return false;
            }
        },

    }
    
})();
