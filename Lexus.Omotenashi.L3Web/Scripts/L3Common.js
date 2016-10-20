//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 岡田
// 作成日：2016/09/26
// 更新履歴      更新日           担当者           内容
// 00.01.00      2016/09/26       NTPS 岡田        新規作成
//

/**
 * @fileOverview Omotenashi L3共通ロジック.
 */
var L3Common;

/**
 * 共通処理(L3).
 */
L3Common = {

    /// <summary>
    /// Ajax[post]通信をします。
    /// </summary>
    /// <param name="tag" type="string">WSUrl</param>
    /// <param name="arg" type="string">パラメータとなるjson</param>
    /// <param name="successCallback" type="Function">成功時に呼び出されるコールバック関数</param>
    /// <param name="errorCallback" type="Function">失敗時に呼び出されるコールバック関数</param>
    post: function (url, arg, successCallback, errorCallback) {

        var ajaxDo = $.ajax({
            type: "POST",
            url: url,
            data: JSON.stringify(arg),
            dataType: "json",
            contentType: "application/json; charset=utf-8",

            // 送信前
            beforeSend: function (aJqXHR, aSettings) {
            }
        })
        //成功時の処理
		.done(function (data, textStatus, xhr) {

		    if ($.isFunction(successCallback)) {
		        successCallback(data, textStatus, xhr);
		    }

		})
        //失敗時の処理
        .fail(function (XMLHttpRequest, textStatus, errorThrown) {
            
            if ($.isFunction(errorCallback)) {
                errorCallback(XMLHttpRequest, textStatus, errorThrown);
            }

        })
        //成功/失敗時の後処理
        .always(function (XMLHttpRequest, textStatus) {

        });
        return ajaxDo;
    },

    /// <summary>
    /// Ajax[GET]通信をします
    /// <summary>
    /// <param name="url" type="string">取得URL</param>
    /// <param name="successCallback" type="Function">成功時コールバック</param>
    /// <param name="errorcallback" type="Function">失敗時コールバック</param>
    get: function (url, successCallback, errorCallback) {
        return $.ajax({
            url: url,
            type: 'GET',
            async: true,
            success: function (data, textStatus, xhr) {
                if ($.isFunction(successCallback))
                    successCallback(data, textStatus, xhr)
            },
            fail: function (data, textStatus, xhr) {
                if ($.isFunction(errorCallback))
                    errorCallback(data, textStatus, xhr)
            }
        }).responseText
    },

    /// <summary>
    /// メッセージ表示
    /// </summary>
    /// <param name="type" type="String">メッセージタイプ</param>
    /// <param name="msg" type="String">メッセージ</param>
    doAlert: function (type, msg) {
        alert(msg);
    },

    /// <summary>
    /// エラーメッセージ表示
    /// </summary>
    /// <param name="type" type="String">メッセージタイプ</param>
    /// <param name="msg" type="String">メッセージ</param>
    /// <param name="msgCode" type="String">エラーコード</param>
    doErrAlert: function (type, msg, msgCode) {
        alert(msg);
    },

    /// <summary>
    /// サーバ時間差分取得
    /// </summary>
    serverTimedif: 0,
    /// <summary>
    /// サーバ時間差分取得
    /// </summary>
    /// <param name="msg" type="datetime">サーバ時間</param>
    doServerTimeDif: function (serverTime) {

        // 入力値が日付か確認する
        if (serverTime instanceof Date) {
            var localTime = new Date();
            L3Common.serverTimedif = (serverTime.getTime() - localTime.getTime()) / 1000;
        }
    },
    /// <summary>
    /// 表示時間取得
    /// </summary>
    getDispTime: function () {
        var localTime = new Date();
        localTime.setSeconds(localTime.getSeconds() + L3Common.serverTimedif);
        return localTime;
    },

    /// <summary>
    /// QueryStringを取得する
    /// </summary>
    getUrlVars: function () {
        var vars = [], max = 0, hash = "", array = "";
        var url = window.location.search;

        //?を取り除くため、1から始める。複数のクエリ文字列に対応するため、&で区切る
        hash = url.slice(1).split('&');
        max = hash.length;
        for (var i = 0; i < max; i++) {
            array = hash[i].split('=');   //keyと値に分割。
            //vars.push(array[0]);        //末尾にクエリ文字列のkeyを挿入。
            vars[array[0]] = array[1];    //先ほど確保したkeyに、値を代入。
        }
        return vars;
    },

    /// <summary>
    /// 数値をゼロ埋めした後に指定桁数に整形
    /// <summary>
    /// <param name="num" type="number">対象数値</param>
    /// <param name="i" type="number">桁数</param>
    formatNumber: function (num, i) {
        return (Array(i+1).join('0') + num.toString()).slice(-i)
    },

    /// <summary>
    /// 文字列
    /// <summary>
    /// <param name="num" type="number">対象数値</param>
    /// <param name="i" type="number">桁数</param>
    convertString: function (str) {
        var ret = "";
        if (L3Common.isNullOrEmpty(str) == false) {
            ret = str;
        }
        return ret;
    },

    /// <summary>
    /// NULL判定
    /// <summary>
    /// <param name="obj" type="object">判定対象</param>
    isNullOrEmpty: function (obj) {
        var ret = false;
        if (obj == null) {
            ret = true;
        }
        if (obj == "undefined") {
            ret = true;
        }
        return ret;
    },

    /// <summary>
    /// オブジェクトから指定の要素のデータを取得する
    /// <summary>
    /// <param name="num" type="number">対象object</param>
    /// <param name="i" type="number">対象要素</param>
    getObjectValue: function (aData, aTarget) {
        var ret = "";

        if (aData == null)
            return ret;

        for (var key in aData) {
            if ((aData.hasOwnProperty(key)) &&
                (key == aTarget))
                ret = L3Common.convertString(aData[key]);
        }
        return ret;
    },

};

/**
 * 共通定数(L3).
 */
L3Const = {

    /**
     * 汎用定数.
     */
    ON: "1",
    OFF: "0",

    /**
     * アラート区分.
     */
    MESSAGE: {
        INFO: 0,                    // インフォ
        WARNING: 1,                 // 警告
        ERR: 2,                     // エラー
    },

    /**
     * エラーコード.
     */
    ERR_CODE: {

        SUCCESS: 0,                 // Errなし
        XML: -1,                    // XMLエラー
        ARG: 1000,                  // 必須エラー
        SETTING: 1001,              // 設定エラー
        TYPE: 2000,                 // 型エラー
        SIZE: 3000,                 // サイズエラー
        VALUE: 4000,                // 値エラー
        MODULE: 5000,           　  // モジュール固定エラー
        NOT_EXISTS: 1100,           // マスターなし

        DB_UPDATE: 9000,            // 更新エラー(共通)
        DB_UPDATE_L301M: 9061,      //   店内エリアマスタ
        DB_UPDATE_L303M: 9062,      //   呈茶ドリンクマスタ
        DB_UPDATE_L306M: 9063,      //   駐車場マスタ
        DB_UPDATE_L310T: 9001,      //   来店者ステータス
        DB_UPDATE_L301T: 9002,      //   呈茶ステータス
        DB_UPDATE_L311T: 9003,      //   おもてなし予定表
        DB_UPDATE_L302T: 9004,      //   呈茶指示履歴テーブル
        DB_UPDATE_L303T: 9005,      //   呈茶実績履歴テーブル
        DB_UPDATE_L306T: 9008,      //   車両ステータステーブル
        DB_UPDATE_L307T: 9009,      //   車両移動履歴テーブル
        DB_UPDATE_L308T: 9010,      //   回送指示履歴テーブル
        DB_UPDATE_L309T: 9011,      //   プリンタキューテーブル

        DB_DUPLICATE: 9100,         // 重複エラー(共通)
        DB_DUPLICATE_L301M: 9161,   //   店内エリアマスタ
        DB_DUPLICATE_L303M: 9162,   //   呈茶ドリンクマスタ
        DB_DUPLICATE_L306M: 9163,   //   駐車場マスタ
        DB_DUPLICATE_L310T: 9101,   //   来店者ステータス
        DB_DUPLICATE_L301T: 9102,   //   呈茶ステータス
        DB_DUPLICATE_L311T: 9103,   //   おもてなし予定表
        DB_DUPLICATE_L302T: 9104,   //   呈茶指示履歴テーブル
        DB_DUPLICATE_L303T: 9105,   //   呈茶実績履歴テーブル
        DB_DUPLICATE_L306T: 9108,   //   車両ステータステーブル
        DB_DUPLICATE_L307T: 9109,   //   車両移動履歴テーブル
        DB_DUPLICATE_L308T: 9110,   //   回送指示履歴テーブル
        DB_DUPLICATE_L309T: 9111,   //   プリンタキューテーブル

        SEQUENCE: 9300,             // シーケンスエラー
    },
};