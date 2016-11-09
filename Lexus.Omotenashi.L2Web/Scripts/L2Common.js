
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