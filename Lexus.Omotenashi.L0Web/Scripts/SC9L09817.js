SC9L09817 = function () { };

/**
 * CONST定義
 */
SC9L09817.CONST = {
    RESULT_CODE: {
        SUCCESS: "0",
        INPUT_ERROR: "1001",
        SYSYEM_ERROR: "9999",
    },
    LOW: { HEIGHT: 100 },
    COLUMN: { PADDING: 20 },
    BUNRUI: [
        { KEY: "1", VALUE: "予約一覧" },
        { KEY: "2", VALUE: "来店グラフ_予定一覧" },
        { KEY: "3", VALUE: "来店グラフ_実績一覧" },
    ]
};

/**
 * URL定義
 */
SC9L09817.URL = {
    MASTER_MAINT_MENU: "/SC9L09801",
};

/**
 * ACTION定義
 */
SC9L09817.ACTIONS = {
    LOAD: "Load",
    SEARCH: "Search"
};

/**
 * 最大表示期間
 */
SC9L09817.csvMaxOutputDate = 0;

/**
 * 選択中の分類カテゴリ
 */
SC9L09817.checkedBunrui = [];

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
    ns.tryAction =
        ns.tryAction ||
        function (action, error, complete) {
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
    ns.createTryAction =
        ns.createTryAction ||
        function (action, error, complete) {
            return function () {
                var args = arguments;

                ns.tryAction.call(
                    this,
                    function () {
                        action.apply(this, args);
                    },
                    error,
                    complete
                );
            };
        };

    /**
     * エラートラップを行いつつ引数で指定されたパラメータでAjaxアクセスを実行します
     * @param {object} params - Ajaxのパラメータ
     * @param {function} finallyAction - 例外の発生有無にかかわらず最後に行う処理
     */
    ns.tryAjax =
        ns.tryAjax ||
        function (params, finallyAction) {
            var innerSuccess = params.success;
            var innerError = params.error;
            var innerComplete = params.complete;

            if (params.success) {
                params.success = function () {
                    var args = arguments;

                    ns.tryAction.call(this, function () {
                        innerSuccess.apply(this, args);
                    });
                };
            }

            if (params.error) {
                params.error = function () {
                    var args = arguments;

                    ns.tryAction.call(this, function () {
                        innerError.apply(this, args);
                    });
                };
            }

            params.complete = function () {
                var args = arguments;

                ns.tryAction.call(
                    this,
                    function () {
                        if (innerComplete) {
                            innerComplete.apply(this, args);
                        }
                    },
                    null,
                    finallyAction
                );
            };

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
    ns.tryPost =
        ns.tryPost ||
        function (url, data, resultAction, dataType, finallyAction) {
            var innerAction = resultAction;

            if (resultAction) {
                resultAction = function () {
                    var args = arguments;

                    ns.tryAction.call(
                        this,
                        function () {
                            innerAction.apply(this, args);
                        },
                        null,
                        finallyAction
                    );
                };
            } else {
                resultAction = finallyAction;
            }

            return $.post(url, data, resultAction, dataType);
        };
})(SC9L09817);

$(function () {
    SC9L09817.init();
});

/**
 * 初期表示処理
 */
SC9L09817.init = function () {
    SC9L09817.showLoading();
    var action = function () {
        SC9L09817.tryAjax(
            {
                type: "POST",
                url: SC9L09817.ACTIONS.LOAD,
                data: {
                    "kbBunrui": SC9L09817.CONST.BUNRUI,
                },
                success: function (data) {
                    if (data.ResultCode == SC9L09817.CONST.RESULT_CODE.SUCCESS) {
                        // ログ一覧設定
                        SC9L09817.csvMaxOutputDate = data.CsvMaxOutputDate;
                        SC9L09817.setCsvOutPutLogList(data);
                        SC9L09817.setBunruiCheckBoxArea(SC9L09817.CONST.BUNRUI)
                        SC9L09817.omit();

                        // デフォルトの日付を31日前に変更
                        const dateFrom = new Date();
                        dateFrom.setDate(dateFrom.getDate() - 30);
                        const formattedDateFrom = dateFrom.getFullYear() + '/' + ('0' + (dateFrom.getMonth() + 1)).slice(-2) + '/' + ('0' + dateFrom.getDate()).slice(-2);
                        const formattedDateFromJp = ('0' + (dateFrom.getMonth() + 1)).slice(-2) + '月' + ('0' + dateFrom.getDate()).slice(-2) + "日";
                        $(".SC9L09817-datepicker-from").val(formattedDateFromJp);
                        $("#SC9L09817-datepicker-from").val(formattedDateFrom);

                        // 検索処理を実行
                        SC9L09817.search($("#SC9L09817-datepicker-from").val(), $("#SC9L09817-datepicker-to").val(), $("#input-user").val(), SC9L09817.checkedBunrui);
                    }
                },
            },
            SC9L09817.hideLoading
        );
    };
    var error = SC9L09817.hideLoading;
    SC9L09817.tryAction.call(this, action, error);
};

/**
 * 検索処理
 */
SC9L09817.search = function (ddSyuturyokuSt, ddSyuturyokuEd, cdSyuturyoku, kbBunrui) {
    SC9L09817.showLoading();
    var action = function () {
        SC9L09817.tryAjax(
            {
                type: "POST",
                url: SC9L09817.ACTIONS.SEARCH,
                data: {
                    "ddSyuturyokuSt": ddSyuturyokuSt,
                    "ddSyuturyokuEd": ddSyuturyokuEd,
                    "cdSyuturyoku": cdSyuturyoku,
                    "kbBunrui": kbBunrui.join(",")
                },
                success: function (data) {
                    if (data.ResultCode == SC9L09817.CONST.RESULT_CODE.SUCCESS) {
                        // ログ一覧設定
                        SC9L09817.setCsvOutPutLogList(data);
                    }
                },
            },
            SC9L09817.hideLoading
        );
    };
    var error = SC9L09817.hideLoading;
    SC9L09817.tryAction.call(this, action, error);
};

/**
 * CSVダウンロード履歴一覧の設定
 */
SC9L09817.setCsvOutPutLogList = function (data) {
    // 一覧を削除後に作成
    $(".SC9L09817-list-body").find("div").remove();
    for (var i = 0; i < data.CsvOutputLogList.length; i++) {
        SC9L09817.generateCsvList(data.CsvOutputLogList[i]);
    }
};

SC9L09817.formatDateTime = function (dateStr) {
    var date = new Date(dateStr);
    var year = date.getFullYear();
    var month = ('0' + (date.getMonth() + 1)).slice(-2);
    var day = ('0' + date.getDate()).slice(-2);
    var hours = ('0' + date.getHours()).slice(-2);
    var minutes = ('0' + date.getMinutes()).slice(-2);
    var formattedDate = year + '/' + month + '/' + day + ' ' + hours + ':' + minutes;
    return formattedDate;
}

SC9L09817.formatDate = function (dateStr) {
    var date = new Date(dateStr);
    var year = date.getFullYear();
    var month = ('0' + (date.getMonth() + 1)).slice(-2);
    var day = ('0' + date.getDate()).slice(-2);
    var formattedDate = year + '/' + month + '/' + day;
    return formattedDate;
}

/**
 * CSVダウンロードの履歴一覧の HTML を生成、表示
 */
SC9L09817.generateCsvList = function (data) {
    var html = "";

    html += '<div class="SC9L09817-list-low">';
    html +=
        '<div class="SC9L09817-list-column omit output-date">' +
        SC9L09817.escapeHTML(SC9L09817.formatDateTime(data.DtSyuturyoku)) +
        "</div>";
    html +=
        '<div class="SC9L09817-list-column omit output-user">' +
        SC9L09817.escapeHTML(data.CdSyuturyoku) +
        "</div>";
    html +=
        '<div class="SC9L09817-list-column omit classification">' +
        SC9L09817.escapeHTML(data.KbBunrui) +
        "</div>";
    html +=
        '<div class="SC9L09817-list-column omit output-period">' +
        SC9L09817.escapeHTML(SC9L09817.formatDate(data.DdSyuturyokuSt) + "～" + SC9L09817.formatDate(data.DdSyuturyokuEd)) +
        "</div>";
    html += "</div>";

    $(".SC9L09817-list-body").append(html);
};

/**
 * htmlエスケープ
 */
SC9L09817.escapeHTML = function (val) {
    if (val == null) return "";
    return $('<div>').text(val).html();
};


/**
 * 検索ボタン押下時の処理
 */
function logSearch(gyakutenMessage, maxDateOverMessage) {
    const dateFrom = $("#SC9L09817-datepicker-from").val().replaceAll("/", "-");
    const dateTo = $("#SC9L09817-datepicker-to").val().replaceAll("/", "-");

    if (dateFrom > dateTo) {
        $('.csv-error-overlay').show();
        $('.csv-error-popup').show();
        $('#csv-error-popup-message').text(gyakutenMessage);
        return;
    }

    let from = new Date(dateFrom);
    let to = new Date(dateTo);
    from.setDate(from.getDate() + SC9L09817.csvMaxOutputDate);

    if (from <= to) {
        $('.csv-error-overlay').show();
        $('.csv-error-popup').show();
        $('#csv-error-popup-message').text(maxDateOverMessage);
        return;
    }

    SC9L09817.search($("#SC9L09817-datepicker-from").val(), $("#SC9L09817-datepicker-to").val(), $("#input-user").val(), SC9L09817.checkedBunrui);
}

/**
 * エラーポップアップの非表示イベント受け取る
 */
$(document).ready(function () {
    const $closeButton = $('.csv-error-popup-btn');
    const $overlay = $('.csv-error-overlay');
    const $popup = $('.csv-error-popup');

    function closePopup() {
        $overlay.hide();
        $popup.hide();
    }

    $closeButton.on('click', closePopup);
    $overlay.on('click', closePopup);
});

/**
 * 分類のフィルターポップアップの非表示イベント受け取る
 */
$(document).ready(function () {
    const $closeButton = $('.input-bunrui-popup-btn');
    const $overlay = $('.input-bunrui-overlay');
    const $popup = $('.input-bunrui-popup');

    function closePopup() {
        $overlay.hide();
        $popup.hide();
    }

    $closeButton.on('click', closePopup);
    $overlay.on('click', closePopup);
});

/**
 * 分類のフィルターポップアップを表示する
 */
$("#input-bunrui").click(function () {
    $('.input-bunrui-overlay').show();
    $('.input-bunrui-popup').show();
});

/**
 * 分類のフィルター選択エリアを生成する
 * @param data {string[]}
 */
SC9L09817.setBunruiCheckBoxArea = function (data) {
    let bunruiArray = []
    data.forEach((item) => {
        let chkArea = "";
        chkArea += '<div>';
        chkArea += '    <input type="checkbox" class="bunrui-chk" id="' + item.KEY + '" name="' + item.VALUE + '" checked />';
        chkArea += '    <label for="' + item.KEY + '">' + item.VALUE + '</label>'
        chkArea += '</div>'
        $(".input-bunrui-chk-area").append(chkArea);

        SC9L09817.checkedBunrui.push(item.KEY);

    });

    $(".bunrui-chk").on("change", function () {
        SC9L09817.checkedBunrui = [];
        bunruiArray = []
        $(".bunrui-chk:checked").each(function () {
            SC9L09817.checkedBunrui.push($(this).attr("id"));
            bunruiArray.push($(this).attr("name"));
        });
        $(".input-bunrui-selected-text").text(bunruiArray.join(","));
    });

    // 分類にラベルを表示
    data.forEach((item) => {
        bunruiArray.push(item.VALUE);
    });
    $(".input-bunrui-selected-text").text(bunruiArray.join(","));
};

/**
 * Loading表示
 */
SC9L09817.showLoading = function () {
    $("#SC9L09817-Loading").show();
};

/**
 * Loading非表示
 */
SC9L09817.hideLoading = function () {
    $("#SC9L09817-Loading").hide();
};

SC9L09817.omit = function () {
    $(document).ready(function () {
        $(".omit").each(function () {
            var $target = $(this);
            if ($target.height() > SC9L09817.CONST.LOW.HEIGHT) {
                var rest = "";
                // オリジナルの文章を取得
                var html = $target.html();
                // 対象の要素を、高さにautoを指定し非表示で複製する
                var $clone = $target.clone();
                $clone
                    .css({ display: "none" })
                    .width($target.width() + SC9L09817.CONST.COLUMN.PADDING)
                    .height("auto");

                // 目印クラスをつけて
                // DOMを追加
                $clone.addClass("omit-rest");
                $target.after($clone);
                var width = $target.width();
                // 指定した高さになるまで、1文字ずつ消去していく
                while (
                    html.length > 0 &&
                    $clone.height() > SC9L09817.CONST.LOW.HEIGHT
                ) {
                    rest = html.substr(html.length - 1, 1) + rest;
                    html = html.substr(0, html.length - 1);
                    $clone.html(html + "..."); // 高さ更新
                }

                // 文章差し替え
                if (rest == "") {
                    $target.html(html);
                } else {
                    $target.html(html + "...");
                }

                // リサイズ用に次の要素に残りの文章を入れておく
                $clone.html(rest);
            }
        });
    });

    var timer = false;

    $(window).resize(function () {
        // タイマーによって、リサイズ単位毎に関数が実行され、重くなるのを防ぐ
        if (timer !== false) {
            clearTimeout(timer);
        }

        timer = setTimeout(function () {
            $(".omit").each(function () {
                var $target = $(this);
                var rest;

                // 以前にリサイズしたか(document.readyで必ず<p class="video-title-rest">
                // は存在するのでこの条件文はtrueを返すが、念のため)
                if ($target.next().hasClass("omit-rest")) {
                    // 省略していた文章を取得
                    rest = $target.next().html();
                    // 省略していた文章が空ではなかったとき、本文には３点リーダーが表示されて
                    // いるので、その３文字を削除
                    if (rest != "") {
                        $target.html($target.html().slice(0, -3)); // 末尾の...を削除
                    }
                    // これがないと永遠に<p class="video-title-rest">が増えていく
                    $target.next().remove();
                } else {
                    rest = "";
                }

                // オリジナルの文章を復元
                var html = $target.html() + rest;

                // 対象の要素を、高さにautoを指定し非表示で複製する
                // 方針としては、このクローン(オリジナルの文章を保持)を非表示でブラウザに配置させ、
                // クローンの文字消去と元のボックスとの高さ比較を行うことによって、
                // クローンが元のボックスと同様の高さになったときの文章で差し替える
                var $clone = $target.clone();
                $clone.html(html);
                $clone.css({ display: "none" }).width($target.width()).height("auto");

                // 目印クラスをつけて
                // DOMを追加 (これにより高さを獲得)
                $clone.addClass("omit-rest");
                $target.after($clone);

                rest = "";
                // 指定した高さになるまで、1文字ずつ消去していくと同時に、
                // 文章が完全消去されないように rest に退避させておく
                while (html.length > 0 && $clone.height() > $target.height()) {
                    rest = html.substr(html.length - 1, 1) + rest;
                    html = html.substr(0, html.length - 1);
                    $clone.html(html + "..."); // 高さ更新
                }

                // 文章差し替え
                // rest が空っぽということは、三点リーダーを表示する必要がないということ
                if (rest == "") {
                    $target.html(html);
                } else {
                    $target.html(html + "...");
                }
                // 次のリサイズ用に次の要素に残りの文章を入れておく
                $clone.html(rest);
            });
        }, 200);
    });
};
