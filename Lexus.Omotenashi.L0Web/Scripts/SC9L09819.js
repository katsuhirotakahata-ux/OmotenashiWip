SC9L09819 = function () {
};

/**
 * お客様情報を管理するコントローラへのパス
 */

SC9L09819.controllerPath = '/SC9L09819';

/**
 * メニューURL
 */
SC9L09819.backUrl = "";

/**
 * 文字数超過時のエラーメッセージ
 */
SC9L09819.ErrExChar = "";

/**
 * 非対応の通知可能項目が入力時のエラーメッセージ
 */
SC9L09819.ErrNoRef = "";

/**
 * 更新時に失敗した時のエラーメッセージ
 */
SC9L09819.ErrUpdate = "";

/**
 * デフォルト通知可能項目リスト
 */
SC9L09819.noticeDefalutList = ["0","1"]

/**
 * 遷移時処理
 */
$(function () {
    // ロード開始
    SC9L09819.showLoading();
    // イベント追加
    const listCount = $(".SC9L09819-list-body").children().length + 1; 
    for (var i = 1; i < listCount; i++) {
        SC9L09819.setListEvent(i);
    }
    // キャンセルボタン押下時のイベント追加
    $("#SC9L09819-cancel-button").on("click", function () {
        SC9L09819.cancel();
    });
    // 登録ボタン押下時のイベント追加
    $("#SC9L09819-update-button").on("click", function () {
        SC9L09819.commit();
    });
    // チャイム音追加
    SC9L09819.setUpChimeSound();
    // ロード終了
    SC9L09819.hideLoading();
});

/**
 * イベントを作成する
 */
SC9L09819.setListEvent = function (order) {
    // 登録
    $("#order-" + order + " .SC9L09819-mj-siyo-area input").off("change");
    $("#order-" + order + " .SC9L09819-mj-siyo-area input").on("change", function () {
        if (this.checked == true) {
            var result = false;
        } else {
            var result = true;
        }
        $("#order-" + order + " .SC9L09819-chime-area select").attr("disabled", result);
        $("#order-" + order + " .SC9L09819-notice-area .SC9L09819-list-notice-text").attr("disabled", result);
    });
    // エンターキー無効
    $("#order-" + order + " .SC9L09819-notice-area .SC9L09819-list-notice-text").off("keydown");
    $("#order-" + order + " .SC9L09819-notice-area .SC9L09819-list-notice-text").on("keydown", function(event) {
        // エンターキーが押された場合に無効にする
        if (event.key === "Enter") {
            event.preventDefault(); // デフォルトのエンターキーの挙動をキャンセル
        }
    });
}
/**
 * チャイム音変更時に音を鳴らす
 */
SC9L09819.setUpChimeSound = function () {
    const soundSelects = document.querySelectorAll('select[name="chimeSe"]');
    const audio = new Audio();
    audio.volume = 1.0;

    // select 要素の change イベントにリスナーを設定
    $(soundSelects).each(function () {
        $(this).on("click", function (e) {
            if (!this.id) {
                // 最初にクリックしたときは準備状態に変更する
                $(this).css("pointer-events", "none");
                $(this).attr('id', "readySound");
            } else {
                // 選択後は準備状態を解除し音を鳴らす
                if (!audio.paused) {
                    //再生中の場合は停止
                    audio.pause();
                }
                // select 要素の value が空でなければその値を src に設定して再生
                if (e.currentTarget.value !== '') {
                    audio.src = "Sound/Income/chime" + e.currentTarget.value + ".wav";
                    audio.play();
                }
                // 準備状態を解除する
                $(this).css("pointer-events", "auto");
                $(this).attr('id', "");
            }
        });

        $(this).on("blur", function () {
            if (this.id) {
                // フォーカスを離した≒何も選択しなかった時は音を鳴らさずに準備状態を解除する
                $(this).css("pointer-events", "auto");
                $(this).attr('id', "");
            }
        });

        // ページを離れる時に音を停止する
        window.addEventListener('beforeunload', (e) => {
            if (!audio.paused) {
                audio.pause();
            }
        });
    });
}

/**
 * キャンセルボタン押下時
 */
SC9L09819.cancel = function () {
    SC9L09819.showLoading();
    window.location.href = SC9L09819.backUrl;
};

/**
 * 登録ボタン押下時
 */
SC9L09819.commit = function () {
    SC9L09819.showLoading();

    var para = [];

    var tr = $(".SC9L09819-list-area");
    var setCnt = 0;
    var errorText = "";
    $(tr).each(function () {
        var id = this.id.replace("order-", "");

        if ($("#order-" + id + " .SC9L09819-mj-siyo-area input").prop("checked") == true) {
            var check = "1";
        } else {
            var check = "0";
        }

        var Obj = {
            cdIncome: $("#order-" + id + " .SC9L09819-number-area .SC9L09819-list-number").text(),
            mjText: $("#order-" + id + " .SC9L09819-mj-text-area .SC9L09819-list-mj-text").text(),
            mjSiyo: check,
            chime: $("#order-" + id + " .SC9L09819-chime-area .SC9L09819-list-chime1").val(),
            chimeLtc: $("#order-" + id + " .SC9L09819-chime-area .SC9L09819-list-chime2").val(),
            noticeText: $("#order-" + id + " .SC9L09819-notice-area .SC9L09819-list-notice-text").val()
        }

        // 置換文字を取得
        const noticeType = $("#order-" + id + " .SC9L09819-notice-area .SC9L09819-list-notice-type").text()
        const noticeTypeRegex = /\{(.*?)\}/g;

        // デフォルト通知可能項目リストをコピー
        let noticeTypeResult = JSON.parse(JSON.stringify(SC9L09819.noticeDefalutList)); 
        while ((match = noticeTypeRegex.exec(noticeType)) !== null) {
            noticeTypeResult.push(match[1]);
        }

        let textResult = [];
        while ((match = noticeTypeRegex.exec(Obj.noticeText)) !== null) {
            textResult.push(match[1]);
        }

        if (Obj.noticeText.length > 86) {
            // テキストが文字数制限を超過している場合
            errorText += SC9L09819.ErrExChar.replace("{0}", Obj.mjText) + "\n";
        }

        if (textResult.every((element) => noticeTypeResult.includes(element)) == false) {
            // 非対応の通知可能項目が入力されている時
            errorText += SC9L09819.ErrNoRef.replace("{0}", Obj.mjText) + "\n";
        }

        // パラメータとして追加する
        para.push(Obj)
        setCnt++;
    })

    if (errorText !== "") {
        alert(errorText);
        SC9L09819.hideLoading();
        return;
    }

    SC9L09819.tryAjax({
        type: 'POST',
        url: SC9L09819.controllerPath + '/Commit',
        dataType: 'json',
        contentType: 'application/json',
        data: JSON.stringify(para),
        success: function (data) {
            if (data.ResultCode !== "0") {
                alert(SC9L09819.ErrUpdate);
                SC9L09819.hideLoading();
                return;
            } else {
                window.location.href = SC9L09819.backUrl;
            }
        },
        error: function (XMLHttpRequest) {
            // エラーが発生
            console.error(XMLHttpRequest);
            SC9L09819.hideLoading();
            return;
        }
    });

};

/**
 * Loading表示
 */
SC9L09819.showLoading = function () {
    $("#SC9L09819-Loading").show();
};

/**
 * Loading非表示
 */
SC9L09819.hideLoading = function () {
    $("#SC9L09819-Loading").hide();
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
})(SC9L09819);