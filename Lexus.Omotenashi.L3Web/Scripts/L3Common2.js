/**
 * @fileOverview Omotenashi L3共通ロジック.
 */
var L3Common;

// ログ出力ラッパー
var logger = function logger() {
}
logger.enable = true
if (logger.enable) logger.debug = console.debug.bind(console);
else logger.debug = function () { };

/**
 * 共通処理(L3).
 */
L3Common = {
    /**
     * Ajax[post]通信をします。
     * @param {string} tag - WSUrl
     * @param {string} arg - パラメータとなるjson
     * @param {Function} successCallback - 成功時に呼び出されるコールバック関数
     * @param {Function} errorCallback - 失敗時に呼び出されるコールバック関数
     */
    post: function (url, arg, successCallback, errorCallback) {
        console.debug(L3Common.formatString('post({0}, {1}) start', url, arg))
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
		    console.debug('post().done() start')

		    if ($.isFunction(successCallback)) {
		        successCallback(data, textStatus, xhr);
		    }

		    console.debug('post().done() end')
		})
        //失敗時の処理
        .fail(function (XMLHttpRequest, textStatus, errorThrown) {
            console.debug('post().fail() start')

            if ($.isFunction(errorCallback)) {
                errorCallback(XMLHttpRequest, textStatus, errorThrown);
            }

            console.debug('post().fail() end')
        })
        //成功/失敗時の後処理
        .always(function (XMLHttpRequest, textStatus) {

        });
        console.debug(L3Common.formatString('post({0}, {1}) start', url, arg))
        return ajaxDo;
    },

    /**
     * 部分ビュー取得
     */
    getPartialView: function (url, arg, successCallback, errorCallback) {
        console.debug(L3Common.formatString('getPartialView({0}, {1}) start', url, arg))
        var ajaxDo = $.ajax({
            type: 'POST',
            url: url,
            data: arg,

            // 送信前
            beforeSend: function (aJqXHR, aSettings) {
            }
        })
        //成功時の処理
		.done(function (data, textStatus, xhr) {
		    console.debug('getPartialView().done() start')

		    if ($.isFunction(successCallback)) {
		        successCallback(data, textStatus, xhr);
		    }

		    console.debug('getPartialView().done() end')
		})
        //失敗時の処理
        .fail(function (XMLHttpRequest, textStatus, errorThrown) {
            console.debug('getPartialView().fail() start')

            if ($.isFunction(errorCallback)) {
                errorCallback(XMLHttpRequest, textStatus, errorThrown);
            }

            console.debug('getPartialView().fail() end')
        })
        //成功/失敗時の後処理
        .always(function (XMLHttpRequest, textStatus) {

        });
        console.debug('getPartialView() end')
        return ajaxDo;
    },

    /**
     * Ajax[GET]通信をします
     * @param {string} url -取得URL
     * @param {Function} successCallback - 成功時コールバック
     * @param {Function} errorcallback - 失敗時コールバック
     */
    get: function (url, successCallback, errorCallback) {
        console.debug('get() start')

        var ajaxDo = $.ajax({
            url: url,
            type: 'GET',
            async: true,
            success: function (data, textStatus, xhr) {
                console.debug('get().success start')
                if ($.isFunction(successCallback))
                    successCallback(data, textStatus, xhr)
            },
            fail: function (data, textStatus, xhr) {
                if ($.isFunction(errorCallback))
                    errorCallback(data, textStatus, xhr)
            }
        });
        console.debug('get() end')
        return ajaxDo;
    },

    /// <summary>
    /// メッセージ表示 （破棄予定）
    /// </summary>
    /// <param name="type" type="String">メッセージタイプ</param>
    /// <param name="msg" type="String">メッセージ</param>
    doAlert: function (type, msg) {
        alert(msg);
    },

    /// <summary>
    /// エラーメッセージ表示　（破棄予定）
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
            L3Common2.serverTimedif = (serverTime.getTime() - localTime.getTime()) / 1000;
        }
    },
    /// <summary>
    /// 表示時間取得
    /// </summary>
    getDispTime: function () {
        var localTime = new Date();
        localTime.setSeconds(localTime.getSeconds() + L3Common2.serverTimedif);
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
        return (Array(i + 1).join('0') + num.toString()).slice(-i)
    },

    /// <summary>
    /// 文字列
    /// <summary>
    /// <param name="num" type="number">対象数値</param>
    /// <param name="i" type="number">桁数</param>
    convertString: function (str) {
        var ret = "";
        if (L3Common2.isNullOrEmpty(str) == false) {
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
    /// 文字列のNULL判定
    /// <summary>
    /// <param name="str" type="string">判定対象</param>
    isNullOrEmptyString: function (str) {
        return !(str != null && str != "");
    },

    /**
     * 日付フォーマット処理
     * @param {Date} date - 対象
     * @param {string} format - フォーマット
     */
    formatDate: function (date, format) {
        if (date &&
            date instanceof Date &&
            format.length > 0)
        {
            format = format.replace(/yyyy/g, date.getFullYear());
            format = format.replace(/yy/g, date.getYear());

            var heisei = new Date("1989-01-08 00:00");
            var shouwa = new Date("1926-01-01 00:00");
            var taisho = new Date("1912-01-01 00:00");
            var nen = 0;
            if (date.getTime() < taisho.getTime()) {
                nen = date.getFullYear() - 1867;
            }
            else if (date.getTime() < shouwa.getTime()) {
                nen = date.getFullYear() - 1911;
            }
            else if (date.getTime() < heisei.getTime()) {
                nen = date.getFullYear() - 1925;
            }
            else {
                nen = date.getFullYear() - 1988;
            }
            format = format.replace(/YY/g, ('0' + nen).slice(-2));
            format = format.replace(/Y/g, nen);

            format = format.replace(/MM/g, ('0' + (date.getMonth() + 1)).slice(-2));
            format = format.replace(/M/g, date.getMonth() + 1);

            format = format.replace(/dddd/g, '日月火水木金土'.charAt(date.getDay()));
            format = format.replace(/dd/g, ('0' + date.getDate()).slice(-2));
            format = format.replace(/d/g, date.getDate());

            format = format.replace(/hh/g, ('0' + date.getHours()).slice(-2));
            format = format.replace(/h/g, date.getHours());

            format = format.replace(/mm/g, ('0' + date.getMinutes()).slice(-2));
            format = format.replace(/m/g, date.getMinutes());

            format = format.replace(/ss/g, ('0' + date.getSeconds()).slice(-2));
            format = format.replace(/s/g, date.getSeconds());

            format = format.replace(/fff/g, ('0' + date.getMilliseconds()).slice(-3));
            format = format.replace(/ff/g, ('0' + date.getMilliseconds()).slice(-2));
            format = format.replace(/f/g, date.getMilliseconds());

        }
        return format;
    },

    /**
     * ポップアップ表示
     * @param {string} id       - ポップアップID
     * @param {int[]}  size     - iframeのサイズ
     * @param {int[]}  position - 表示位置
     * @param {string} src      - URL
     * @param {int}    zidx     - z-Index
     */
    openPopup: function (data) {

        var html = [];
        html.push('<div id = "' + data.id + '_popup" ');
        html.push('  style = "position: absolute;');
        html.push('           top:' + data.posi[0] + '%; left:' + data.posi[1] + '%;');
        html.push('           z-index:' + data.zidx + ';');
        html.push('           display:none;"');
        html.push('  >');
        html.push('  <iframe id = "' + data.id + '_popupFrame"  ');
        html.push('         src = "' + data.src + '" ');
        html.push('       style = "height:' + data.size[0] + 'px;');
        html.push('                width: ' + data.size[1] + 'px;');
        html.push('                top: 0; left: 0;');
        html.push('                border: 0; margin: 0; padding: 0; border-radius: 5px;');
        html.push('                overflow: hidden;"');
        html.push('  />');
        html.push('</div>');
        html.push('<div id="' + data.id + '_panel" class="L3-WaitPanel" style="z-index:' + (data.zidx - 1) + '"></div>');
        $('body').append(html.join(''));

        setTimeout(function () {
            $('#' + data.id + '_popup').fadeIn('fast');
        }, 400);
    },

    /// <summary>
    /// 確認メッセージ表示
    /// </summary>
    InfoDailog: function (msg) {
        alert(msg);
    },

    /// <summary>
    /// エラーメッセージ表示
    /// </summary>
    ErrDailog: function (msg) {
        alert(msg);
    },

    /**
     * ポップアップ非表示
     * @param {string} id       - ポップアップID
     */
    closePopup: function (id) {
        $('#' + id + '_popup').fadeOut('fast');
        setTimeout(function () {
            //$('body').append('<div id="work-text-parent" style="position:absolute;top:9000px;"><input id="work-text" style="height:1px;width:1px;font-size:1pt;" type="text" /></div>');
            $('#work-text').focus();
            $('#work-text-parent').remove("");
            $('#' + id + '_panel').remove("");
            $('#' + id + '_popup').remove("");
        }, 200);
    },

    /**
     * 処理中パネル表示
     */
    Loading: function () {
        $("#L3-divLoadingIcon").show();
    },

    /**
     * 処理中パネル非表示
     */
    LoadComplete: function () {
        $("#L3-divLoadingIcon").hide();
    },

    /**
     * Ajax の通信で発生したエラーメッセージを取得します。
     * @param {Object} XMLHttpRequest - 
     */
    getAjaxErrorMessage: function (XMLHttpRequest, textStatus, errorThrown) {
        if (errorThrown && errorThrown.message) {
            return errorThrown.message;
        }
        if (XMLHttpRequest.statusText) {
            return XMLHttpRequest.statusText;
        }
    },

    /**
     * Ajax の通信で発生したエラーメッセージを取得します。
     * @param {Object} XMLHttpRequest - 
     * @param {string} textStatus - 
     * @param {string} errorThrown - 
     * @param {string} url - 通信時URL
     * @param {string} param - key=valのカンマ区切り文字列
     */
    getAjaxErrorMessageDetail: function (XMLHttpRequest, textStatus, errorThrown, url, param) {
        var detailLog = "";
        detailLog += ",XMLHttpRequest.status=" + XMLHttpRequest.status;
        detailLog += ",XMLHttpRequest.statusText=" + XMLHttpRequest.statusText;
        detailLog += ",XMLHttpRequest.readyState=" + XMLHttpRequest.readyState;
        detailLog += ",textStatus=" + textStatus;
        detailLog += ",errorThrown=" + errorThrown;
        detailLog += ",url=" + url;
        detailLog += ",param=[" + param + "]";

        return detailLog;
    },

    /**
     * C#のDateTimeをシリアライズした文字列からJavaScriptのDateオブジェクトを生成する
     * @param {string} str - シリアライズ文字列
     * @return {Date} 引数と対応する日時オブジェクト
     */
    toDateFromCSStr: function (str) {
        return new Date(parseInt(str.replace('/Date(', '').replace(')/', ''), 10));
    },

    /**
     * ダイアログ表示
     * @param {string} title - タイトル
     * @param {string} msg - メッセージ
     * @param {function} yes - 「はい」ボタンの処理
     * @param {function} no - 「いいえ」ボタンの処理
     */
    openDialog: function (title, msg, yesCallback, noCallback, closeDisp) {
        var dlgId = 'L3-confirm-dialog'
        $('html body').append("<div id='" + dlgId + "'><p>" + msg + "</p></div>");
        var wrap = function (f) {
            return function () {
                if ($.isFunction(f)) {
                    f();
                }
                $(this).dialog('close');
                $('#' + dlgId).remove();
            };
        };
        var dlg = $('#' + dlgId).dialog({
            dialogClass: 'L3-dialog-frame',
            title: title,
            resizable: false,
            height: 'auto',
            width: 480,
            modal: true,
            buttons: {
                'いいえ': wrap(noCallback),
                'はい': wrap(yesCallback)
            },
            open: function (event, ui) {

                if (closeDisp != undefined && closeDisp == false) {
                    $(".ui-dialog-titlebar-close").hide();
                }
            }
        });
    },

    /**
     * 文字整形
     * @param {string} text - ベースとなる文字列
     */
    formatString: function (text) {
        // 可変長引数を順番に取り出す
        for (var i = 0; i < arguments.length; i++) {
            var arg = arguments[i];

            // 配列は内部を展開して表示
            if (Array.isArray(arg)) {
                var tmp = "[";
                for (var j = 0; j < arg.length; j++) {
                    tmp += arg[j];
                    if (j != arg.length - 1) {
                        tmp += ", ";
                    }
                }
                tmp += "]";
                arg = tmp;
            }

            // "{*}"部分(*: 数字)をi番目の引数で置換
            var pattern = new RegExp('\\{' + (i - 1) + '\\}', 'g');
            text = text.replace(pattern, arg);
        }
        return text;
    },


    /**
     * 対象要素内に文字列が収まるように圧縮
     */
    clampString: function (sel) {
        console.debug('clampString() start')
        var elm = $(sel)
        if (elm.length > 0) {
            var str = elm.text()
            while (str.length > 0 && elm[0].scrollHeight != elm.height()) {
                str = str.substr(0, str.length - 1)
                elm.text(str + '…')
            }
        }
        console.debug('clampString() end')
    },

    /**
     * ログ出力用のレスポンスログオブジェクトを作成します。
     * @Param {string}
     * @Param {object}
     * @Param {*}
     */
    createResponseLogObject: function (id, paramObj, response) {
        var resultObj = {t : "", p : "", s : "", m : ""};

        // タイトルのセット
        resultObj.t = "おもてなし-" + id;

        // パラメータ情報のセット
        if (typeof paramObj == "object") {
            resultObj.p = JSON.stringify(paramObj);
        }

        // レスポンス・ステータス情報のセット
        if (typeof response == "object") {
            var message = "";
            if (response.hasOwnProperty("responseText")) {
                var msg = response.responseText;
                // レスポンスを HTML とみなして配列に置換
                var html = $.parseHTML(msg);
                if (html != null && html.length == 1) {
                    // HTML 以外の場合はそのまま出力
                    message = html[0].data;
                } else {
                    // ノード分繰り返し
                    $.each(html, function (idx, h) {
                        // ノードの中身を取得
                        var itext = h.innerText;
                        if (typeof itext == "string") {
                            var nname = h.nodeName;
                            // 不要情報ノードの場合は出力しない
                            if (typeof nname == "string" && nname == "STYLE") {
                                return true;
                            }
                            // 改行コード等の情報を削除
                            itext = itext.replace(/\r\n|\r|\n|'|"|<|>|\//g, "");
                            message += itext + ' ';
                        }
                    });
                }
                // サイズを抑えるため空白の連続を空白1文字に置換
                message = message.replace(/ +/g, " ");
            }
            // 出力メッセージは最大1万文字までとする
            resultObj.m = message.substring(0, 10000);

            var status = "";
            if (response.hasOwnProperty("status")) {
                status = response.status;
            }
            resultObj.s = status;
        } else if (typeof response == "string" || typeof response == "number") {
            resultObj.m = response;
        } else {
            resultObj.m = "";
        }
        return resultObj;
    },
    /**
     * SessionStorageの指定キー名に値が格納されているか確認
     * @param {string} key - 指定するキー名
     */
    existsSessionStorage: function (key) {
        //確認対象値
        var target;
        switch (key) {
            case L3Const2.SESSION_STRAGE.SEARCH_TYPE:
                target = SessionStorage.getSearchType();
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_VALUE:
                target = SessionStorage.getSearchValue();
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_RTT:
                target = SessionStorage.getSearchRtt();
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_CHIPNO:
                target = SessionStorage.getSearchChipNo();
                break;
            default:
                target = null;
                break;
        }

        //共通部品呼び出し
        return (target != null || target != undefined) ? true : false;
    },

    /**
     * SessionStorageの指定キーから値を取得
     * @param {string} key - 指定するキー名
     */
    getSessionStorage: function (key) {
        //戻り値
        var ret;
        switch (key) {
            case L3Const2.SESSION_STRAGE.SEARCH_TYPE:
                ret = SessionStorage.getSearchType();
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_VALUE:
                ret = SessionStorage.getSearchValue();
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_RTT:
                ret = SessionStorage.getSearchRtt();
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_CHIPNO:
                ret = SessionStorage.getSearchChipNo();
                break;
            default:
                ret = null;
                break;
        }

        return (ret) ? ret : undefined;
    },

    /**
     * SessionStorageの指定キーに値を格納する
     * @param {string} key   - 指定するキー名
     * @param {string} value - 格納する値
     */
    setSessionStorage: function (key, value) {
        switch (key) {
            case L3Const2.SESSION_STRAGE.SEARCH_TYPE:
                SessionStorage.setSearchType(value);
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_VALUE:
                SessionStorage.setSearchValue(value);
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_RTT:
                SessionStorage.setSearchRtt(value);
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_CHIPNO:
                SessionStorage.setSearchChipNo(value);
                break;
            default:
                break;
        }
    },

    /**
     * SessionStorageの指定キーから値を削除する
     * @param {string} key - 指定するキー名
     */
    delSessionStorage: function (key) {
        switch (key) {
            case L3Const2.SESSION_STRAGE.SEARCH_TYPE:
                SessionStorage.removeSearchType();
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_VALUE:
                SessionStorage.removeSearchValue();
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_RTT:
                SessionStorage.removeSearchRtt();
                break;
            case L3Const2.SESSION_STRAGE.SEARCH_CHIPNO:
                SessionStorage.removeSearchChipNo();
                break;
            default:
                break;
        }
    },

    /**
     * SessionStorageを初期化する
     */
    clearSessionStorage: function () {
        SessionStorage.clearSession();
    },

    /**
     * SessionStorage用定数オブジェクト取得処理
     */
    getSessionConst: function () {
        L3Const2.SESSION_STRAGE = {
            SEARCH_TYPE: SessionStorage.CONST.SEARCH_TYPE,
            SEARCH_VALUE: SessionStorage.CONST.SEARCH_VALUE,
            SEARCH_RTT: SessionStorage.CONST.SEARCH_RTT,
            SEARCH_CHIPNO: SessionStorage.CONST.SEARCH_CHIPNO
        };
    },

    /**
     * htmlエスケープ
     */
    escapeHTML: function (val) {
        return $('<div>').text(val).html();
    }
};

/**
 * 共通定数(L3).
 */
L3Const2 = {

    /**
     * 汎用定数.
     */
    ON: "1",
    OFF: "0",

    /**
     * 日付
     */
    DATE: {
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
        CONFIRM: 3                  // 確認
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

    /**
     * SessionStorage用共通定数
     */
    SESSION_STRAGE: {
        SEARCH_TYPE: "",
        SEARCH_VALUE: "",
        SEARCH_RTT: "",
        SEARCH_CHIPNO: ""
    }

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
    this.logMaxCount = 300;
    this.logOutPutLevel = 0;
    this.logLevel = ['INFO', 'WARNING', 'ERROR'];

    /**
     * エラーログ出力
     * @param {string} code
     * @param {string} msg
     */
    this.error = function (code, msg, params) {
        this._output(2, code, msg, params);
    };

    /**
     * 警告ログ出力
     * @param {string} code
     * @param {string} msg
     */
    this.warning = function (code, msg, params) {
        this._output(1, code, msg, params);
    };

    /**
     * 情報ログ出力
     * @param {string} code
     * @param {string} msg
     */
    this.info = function (code, msg, params) {
        this._output(0, code, msg, params);
    };

    /**
     * 出力
     * @param {string} key
     * @param {string} code
     * @param {string} msg
     */
    this._output = function (lev, code, msg, params) {

        // LogのIndex
        var idx = 1;
        var stridx = window.localStorage.getItem("omotenashiIndex");
        if (stridx != null) {
            idx = parseInt(stridx);  /* ｷｬｽﾄ */
            if (idx <= this.logMaxCount) {
                idx = idx + 1;
            }
            else {
                // サイクル
                idx = 1;
            }
        }

        var now = new Date();
        var logStr = L3Common.formatDate(now, 'yyyy/MM/dd hh:mm:ss.fff');

        var logStr = logStr + ',' + this.logLevel[lev] + ',' + code + ',' + this.funcId + ',' + msg;
        if (!L3Common.isNullOrEmpty(params)) {
            var paramString = ' param:{';
            for (var k in params) {
                paramString += k + ':' + params[k] + ',';
            }
            logStr += paramString + "}";
        }

        // log出力
        window.localStorage.setItem('omotenashiIndex', idx);
        window.localStorage.setItem('omotenashi' + L3Common.formatNumber(idx, 3), logStr);
    };


    /**
     * ログをクリアする
     * @param {string} key
     * @param {string} code
     * @param {string} msg
     */
    this._clear = function () {
        // log出力
        window.localStorage.setItem('omotenashiIndex', 0);
        for (var i = 0; i < this.logMaxCount; i++) {
            window.localStorage.removeItem('omotenashi' + L3Common.formatNumber(i, 3));
        }
    };
}

/**
 * ログを時系列順にコンソール出力する
 */
var dumpLog = function () {
    var offset = parseInt(window.localStorage.getItem('omotenashiIndex'));
    var max = 300;
    for (var i = 1; i < max; i++) {
        var index = i + offset;
        if (index > max) {
            index = index - max;
        }
        var str = localStorage.getItem('omotenashi' + L3Common.formatNumber(index, 3));
        console.log(str);
    }
};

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

// AJAX通信設定
$.ajaxSetup({
    // AJAXキャッシュ無効化
    cache: false,
    // 通信タイムアウト時間設定
    timeout: 30000,
})