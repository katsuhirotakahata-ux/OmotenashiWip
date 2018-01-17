SC9L09801 = function () {
};

/**
 * CONST定義
 */
SC9L09801.CONST = {

    // 処理結果コード
    RESULT_CODE: {
        SUCCESS: "0",
        INPUT_ERROR: "1001",
        SYSYEM_ERROR: "9999"
    }
};

/**
 * URL定義
 */
SC9L09801.URL = {
    MASTER_MAINT_MENU: "/SC9L09801"
};

/**
 * ACTION定義
 */
SC9L09801.ACTIONS = {
    LOAD: "Load"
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
})(SC9L09801);

/**
 * 初期表示時
 */
SC9L09801.init = function () {

    SC9L09801.showLoading();

    var action = function () {
        SC9L09801.tryAjax({
            type: 'POST',
            url: SC9L09801.ACTIONS.LOAD,
            data: null,
            success: function (data) {

                if (data.ResultCode == SC9L09801.CONST.RESULT_CODE.SUCCESS) {
                    // 役職リスト設定
                    SC9L09801.setMasterList(data);
                    // スクロールバー表示判定
                    SC9L09801.getScrollbar(data);
                }
            }
        },
        SC9L09801.hideLoading);
    };

    var error = SC9L09801.hideLoading;

    SC9L09801.tryAction.call(this, action, error);
}

/**
 * マスタメンテメニューリスト設定
 */
SC9L09801.setMasterList = function (data) {
    // リスト内容を一括で削除
    $('div.SC9L09801-menu-list').empty();

    if (data.MasterMaintMenu != null) {
        for (var i = 0; i < data.MasterMaintMenu.length; i++) {
            $('div.SC9L09801-menu-list').append($('<div class="SC9L09801-menu-item">')
              .html($('<a>')
              .html(SC9L09801.escapeHTML(data.MasterMaintMenu[i].KjMnitem))
              .attr('href', data.MasterMaintMenu[i].MjUrl)));
        }
    }
}

/**
 * htmlエスケープ
 */
SC9L09801.escapeHTML = function (val) {

    if (val == null) {
        return "";
    }

    return $('<div>').text(val).html();
};

/**
 * Loading表示
 */
SC9L09801.showLoading = function () {
    $("#SC9L09801-Loading").show();
};

/**
 * Loading非表示
 */
SC9L09801.hideLoading = function () {
    $("#SC9L09801-Loading").hide();
};

$(function () {

    SC9L09801.init();

    $(".SC9L09801-menu-list").on("click", ".SC9L09801-menu-item", function () {
       var url = $(this).data("url");
       if(url == ""){ 
           return; 
       }
       window.location.href = url;
    });
});