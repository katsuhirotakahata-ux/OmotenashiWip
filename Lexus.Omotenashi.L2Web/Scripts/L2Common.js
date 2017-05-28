
/** 
* @class L2で提供する共通関数を定義したクラスです。
*/
var L2Common = {};

/*
** 時刻入力補助を指定します。
** @param {object} element 対象のjQueryのオブジェクト。例 $("#id1")。
** @param {number} interval 一覧に表示する分単位（既定は15分）
** @param {string} position 一覧の表示位置（既定は下）。jQuery UI position形式で指定
*/
L2Common.setTimebox = function (element, interval, position) {
    var sources = [];
    if (interval === undefined) interval = 15;
    for (var h = 0; h < 24; h++) {
        for (var m = 0; m < 60; m += interval) {
            sources.push(("0" + h.toString()).slice(-2) + ":" + ("0" + m.toString()).slice(-2));
        }
    }
    element.autocomplete({
        position: position,
        source: function (request, response) {
            var t = jQuery.grep(sources, function (a) {
                var term = request.term;
                if (term.length == 1 && term != ":") {
                    term = "0" + term;
                }
                if (term.length <= 2 || term.indexOf(':') >= 0) {
                    var patt = new RegExp("^" + term + "|^0" + term, "i");
                } else {
                    term = term.substr(0, 2) + ":" + term.substr(2, term.length - 2);
                    var patt = new RegExp("^" + term, "i");
                }
                return (a.match(patt));
            });
            response(t);
        }
    });
    element.change(function () {
        var text = $(this).val();
        if (text.indexOf(':') >= 0) return;
        if (text.length == 4) text = text.substr(0, 2) + ":" + text.substr(2, 2)
        if (text.length == 3) text = "0" + text.substr(0, 1) + ":" + text.substr(1, 2)
        $(this).val(text);
    });
};

/** 
* Ajax Post処理
* @param {string} url アクション(コントローラのメソッド)のURL
* @param {object} data アクション(コントローラのメソッド)に渡すパラメータ
* @return {void}
*/
L2Common.executePost = function (url, data) {

    var jqXHR = $.ajax({
        type: "POST",
        cache: false,
        url: url,
        data: data,
        traditional: true
    });

    return jqXHR;
};

/**
 * エラートラップ用の関数を定義する
 * @param {object} ns - 名前空間(namespace)
 */
(function (ns) {
    /**
     * エラートラップを行いつつ引数で指定されたアクションを実行します
     * @param {function} action - 実行したいアクション
     * @param {function} error - 例外発生時に行う処理
     * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
     */
    ns.tryAction = ns.tryAction || function (action, error, complete) {

        try {

            if (action) {

                action.call(this);
            }

        } catch (e) {

            console.log("tryAction Error: " + e.message, e);

            if (error) {

                error.call(this, e);
            }

        } finally {

            if (complete) {

                complete.call(this);
            }
        }
    };

    /**
     * エラートラップを行いつつ引数で指定されたアクションを実行する関数を作成します
     * @param {function} action - 実行したいアクション
     * @param {function} error - 例外発生時に行う処理
     * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
     */
    ns.createTryAction = ns.createTryAction || function (action, error, complete) {

        return function () {

            var args = arguments;

            ns.tryAction.call(this, function () { action.apply(this, args) }, error, complete)
        };
    };

    /**
     * エラートラップを行いつつ引数で指定されたパラメータでAjaxアクセスを実行します
     * @param {object} params - Ajaxのパラメータ
     * @param {function} finallyAction - 例外の発生有無にかかわらず最後に行う処理
     */
    ns.tryAjax = ns.tryAjax || function (params, finallyAction) {

        var innerSuccess = params.success;
        var innerError = params.error;
        var innerComplete = params.complete;

        if (params.success) {

            params.success = function () {

                var args = arguments;

                ns.tryAction.call(this, function () { innerSuccess.apply(this, args); });
            };
        }

        if (params.error) {

            params.error = function () {

                var args = arguments;

                ns.tryAction.call(this, function () { innerError.apply(this, args); });
            };
        }

        params.complete = function () {

            var args = arguments;

            ns.tryAction.call(this, function () {

                if (innerComplete) {

                    innerComplete.apply(this, args);
                }

            }, null, finallyAction);
        }

        return $.ajax(params);
    };

/**
* エラートラップを行いつつ引数で指定されたパラメータでAjaxによるPOSTアクセスを実行します 
* @param {string} url - POST先URL 
* @param {object} data - 送信データ 
* @param {function} resultAction - サーバーからの応答に対する処理関数 
* @param {string} dataType - サーバー応答のデータ種別 
* @param {function} finallyAction - POSTアクセス後の処理完了後に行う後処理用関数 
*/
    ns.tryPost = ns.tryPost || function (url, data, resultAction, dataType, finallyAction) {

        var innerAction = resultAction;

        if (resultAction) {

            resultAction = function () {

                var args = arguments;

                ns.tryAction.call(this, function () { innerAction.apply(this, args); }, null, finallyAction);
            };

        } else {

            resultAction = finallyAction;
        }

        return $.post(url, data, resultAction, dataType);
    };
})(L2Common);