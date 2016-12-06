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
 * WebServiceTest処理(WebServiceTest).
 */
WebServiceTest = {

    /// <summary>
    /// Ajax[post]通信をします。
    /// </summary>
    /// <param name="tag" type="string">WSUrl</param>
    /// <param name="arg" type="string">パラメータとなるjson</param>
    /// <param name="successCallback" type="Function">成功時に呼び出されるコールバック関数</param>
    /// <param name="errorCallback" type="Function">失敗時に呼び出されるコールバック関数</param>
    post: function (url, arg, successCallback) {

        var ajaxDo = $.ajax({
            type: "POST",
            url: url,
            data: JSON.stringify(arg),
            dataType: "xml",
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
        if (typeof (obj) == "undefined") {
            ret = true;
        }
        if (obj == null) {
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
     * 日付
     */
    DATE:{
        MINUTE: "0",
        HOUR: "1",
        DAY: "2",
        MONTH: "3"
    },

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

/**
 * @classdesc ログ出力処理クラス
 * @constructor
 * @param {string} funcId - 機能ID
 * @param {string} userId - ユーザーID
 */
var L3Log = function (funcId, userId) {
    this.funcId = funcId;
    this.userId = userId;

    /**
     * エラーログ出力
     * @param {string} code
     * @param {string} msg
     */
    this.error = function (code, msg) {
        var key = this.funcId + '-ERROR';
        this._output(key, code, msg);
    };

    /**
     * 警告ログ出力
     * @param {string} code
     * @param {string} msg
     */
    this.warning = function (code, msg) {
        var key = this.funcId + '-WARNING';
        this._output(key, code, msg);
    };

    /**
     * 情報ログ出力
     * @param {string} code
     * @param {string} msg
     */
    this.info = function (code, msg) {
        var key = this.funcId + '-INFO';
        this._output(key, code, msg);
    };

    /**
     * 出力
     * @param {string} key
     * @param {string} code
     * @param {string} msg
     */
    this._output = function (key, code, msg) {
        var old = '';
        if (window.sessionStorage.getItem(key)) {
            old = window.sessionStorage.getItem(key);
            if (old.split('\n').length > 3000) {
                var idx = old.indexOf('\n');
                if (idx >= 0) {
                    old = old.substring(idx + 1);
                }
            }
            old += '\n';
        }
        var str = (new Date()).toISOString() + ' -- ' + code + ':' + msg;
        window.sessionStorage.setItem(key, old + str);
    };
}

// IEではArray.find()関数が使用できないため以下で実装
if (!Array.prototype.find) {
    Array.prototype.find = function (predicate) {
        if (this === null) {
            throw new TypeError('Array.prototype.find called on null or undefined');
        }
        if (typeof predicate !== 'function') {
            throw new TypeError('predicate must be a function');
        }
        var list = Object(this);
        var length = list.length >>> 0;
        var thisArg = arguments[1];
        var value;

        for (var i = 0; i < length; i++) {
            value = list[i];
            if (predicate.call(thisArg, value, i, list)) {
                return value;
            }
        }
        return undefined;
    };
}

if (!Array.prototype.findIndex) {
    Array.prototype.findIndex = function (predicate) {
        if (this === null) {
            throw new TypeError('Array.prototype.findIndex called on null or undefined');
        }
        if (typeof predicate !== 'function') {
            throw new TypeError('predicate must be a function');
        }
        var list = Object(this);
        var length = list.length >>> 0;
        var thisArg = arguments[1];
        var value;

        for (var i = 0; i < length; i++) {
            value = list[i];
            if (predicate.call(thisArg, value, i, list)) {
                return i;
            }
        }
        return -1;
    };
}