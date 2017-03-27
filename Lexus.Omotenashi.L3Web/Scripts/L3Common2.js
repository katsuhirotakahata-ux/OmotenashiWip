/**
 * @fileOverview Omotenashi L3共通ロジック.
 */
var L3Common;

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

    /**
     * Ajax[GET]通信をします
     * @param {string} url -取得URL
     * @param {Function} successCallback - 成功時コールバック
     * @param {Function} errorcallback - 失敗時コールバック
     */
    get: function (url, successCallback, errorCallback) {
        var ajaxDo = $.ajax({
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
        });
        return ajaxDo;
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
                f();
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
    }
};