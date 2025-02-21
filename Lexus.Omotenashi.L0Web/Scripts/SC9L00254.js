/**
 * @fileoverview 座席使用リストで利用するJavaScript
 */
SC9L00254 = function () {
}

/**
 * 座席使用リストのコントローラへのパスを設定します。
 */
SC9L00254.setControllerPath = function (path) {
    SC9L00254.controllerPath = path;
}

/**
 * 座席使用リストを管理するコントローラへのパス
 */
SC9L00254.controllerPath = '/SC9L00254';

/**
 * 来店通知ID
 */
SC9L00254.rttId = 0;

/**
 * 移動時間
 */
SC9L00254.dtMove = "";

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
})(SC9L00254);

/**
 * 座席使用情報取得
 */
SC9L00254.serarchSeatList = function (rttCd, dtMove) {

    // URL設定
    var url = SC9L00254.controllerPath + '/GetSearchCustomerSeatList';

    // yyyy/MM/dd形式に変換
    var formattedDate = dtMove.toString().substring(0, 4) + "/" + dtMove.toString().substring(4, 6) + "/" + dtMove.toString().substring(6, 8);

    // 受け渡しデータ設定
    var param = {
        cdRtt: rttCd,
        dtMove: formattedDate
    }

    var action = function () {
        SC9L00254.showLoading();
        SC9L00254.tryAjax({
            type: 'POST',
            url: url,
            data: param,
            success: function (data) {
                if (data == "-1") {
                    alert("座席使用リスト取得に失敗しました");
                    SC9L00254.closePopup();
                    console.error(msg);
                }
                else {
                    // 一覧を削除後に作成
                    $(".seat-list-table").children("tbody").remove();

                    if (data.length != 0) {
                        // 画面にデータを表示
                        $.each(data, function (index, value) {
                            var html = "";

                            html += '<tr>';
                            html +=
                                `<td class="sit-time">${value.DtMove}</td>`
                            html +=
                                `<td class="floor-name ellipsis">${value.MjTfloorp}</td>`
                            html +=
                                `<td class="area-name ellipsis">${value.MjTaname}</td>`
                            html +=
                                `<td class="table-name ellipsis">${value.MjTableNo}</td>`
                            html +=
                                `<td class="okyaku-name ellipsis">${value.KjOkyakum}</td>`
                            html += "</tr>";

                            $(".seat-list-table").append(html);
                        })
                    }
                    else {
                        var html = "";

                        html += '<tr>';
                        html +=
                            '<td class=no-list>該当する情報が存在しません</td>'
                        html += "</tr>";

                        $(".seat-list-table").append(html);
                    }
                }
            },
            error: function (XMLHttpRequest) {
                // エラーが発生
                console.error(XMLHttpRequest);
                alert('読込に失敗しました。');
            }
        }, SC9L00254.hideLoading);
    };

    var error = SC9L00254.hideLoading;

    SC9L00254.tryAction.call(this, action, error);
},

    /**
    * ポップアップを非表示
    */
    SC9L00254.closePopup = function () {
        $('.ui-dialog-titlebar-close').click();
    }

/**
* Loading表示
*/
SC9L00254.showLoading = function () {
    $("#SC9L00254-Loading").show();
};

/**
 * Loading非表示
 */
SC9L00254.hideLoading = function () {
    $("#SC9L00254-Loading").hide();
};