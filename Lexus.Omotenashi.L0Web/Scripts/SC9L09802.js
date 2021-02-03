SC9L09802 = function () {
};

/**
 * CONST定義
 */
SC9L09802.CONST = {

    // 処理結果コード
    RESULT_CODE: {
        SUCCESS: "0",
        INPUT_ERROR: "1001",
        SYSYEM_ERROR: "9999"
    },

    // 箇条書きマーク
    BULLET: "●"
};

/**
 * URL定義
 */
SC9L09802.URL = {
    MASTER_MAINT_MENU: "/SC9L09801"
};

/**
 * ACTION定義
 */
SC9L09802.ACTIONS = {
    LOAD: "Load",
    REGISTRATION: "Registration",
    INPUT_CHECK: "InputCheck"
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
})(SC9L09802);

/**
 * 初期表示時
 */
SC9L09802.init = function () {

    SC9L09802.showLoading();

    var action = function () {
        SC9L09802.tryAjax({
            type: 'POST',
            url: SC9L09802.ACTIONS.LOAD,
            data: null,
            success: function (data) {

                if (data.ResultCode == SC9L09802.CONST.RESULT_CODE.SUCCESS) {
                    // 設定値一覧を設定
                    SC9L09802.setSettingList(data);
                }
            }
        },
        SC9L09802.hideLoading);
    };

    var error = SC9L09802.hideLoading;

    SC9L09802.tryAction.call(this, action, error);
}

/**
 * 設定値一覧を設定
 */
SC9L09802.setSettingList = function (data) {
    // リスト内容を一括で削除
    $('div.SC9L09802-contents-area').empty();

    if (data.SettingListInfo != null) {
        for (var i = 0; i < data.SettingListInfo.length; i++) {
            SC9L09802.addSettingListItem(data.SettingListInfo[i])
        }
    }
}

/**
 * 設定値リストアイテムを作成
 */
SC9L09802.addSettingListItem = function (data) {

    var html = '';
    html += '<div class="SC9L09802-setting-item">';
    html += '<div class="SC9L09802-setting-item-bullet Ellipsis">' + SC9L09802.CONST.BULLET + '</div>';
    html += '<div class="SC9L09802-setting-item-name Ellipsis">' + SC9L09802.escapeHTML(data.KjTitle) + '</div>';
    html += '<div class="SC9L09802-setting-item-desc-1 Ellipsis">' + SC9L09802.escapeHTML(data.KjDescst) + '</div>';
    html += '<div class="SC9L09802-setting-item-value">';
    html += '  <input type="text" class="SC9L09802-setting-item-value-input" maxlength="10" pattern="^[0-9]+$" value="' + SC9L09802.escapeHTML(data.MjSetvalue) + '" />';
    html += '</div>';
    html += '<div class="SC9L09802-setting-item-desc-2 Ellipsis">' + SC9L09802.escapeHTML(data.kbUnitName) + SC9L09802.escapeHTML(data.KjDesced) + '</div>';
    html += '<input type="hidden" id="CdGmblock" value="' + data.CdGmblock + '" />';
    html += '<input type="hidden" id="CdSetting" value="' + data.CdSetting + '" />';
    html += '<input type="hidden" id="NuMin" value="' + data.NuMin + '" />';
    html += '<input type="hidden" id="NuMax" value="' + data.NuMax + '" />';
    html += '</div>';

    $('div.SC9L09802-contents-area').append(html);
}

/**
 * 設定値リスト入力チェック
 */
SC9L09802.checkSettingList = function () {

    SC9L09802.showLoading();

    var postParam = {
        settingMasterList: SC9L09802.createJson()
    };

    var action = function () {
        SC9L09802.tryAjax({
            type: 'POST',
            url: SC9L09802.ACTIONS.INPUT_CHECK,
            data: JSON.stringify(postParam),
            contentType: 'application/json',
            success: function (data) {
                if (data.ResultCode == SC9L09802.CONST.RESULT_CODE.SUCCESS) {
                    // 登録処理  
                    SC9L09802.registration();
                }
                else {
                    alert(data.Message);
                    SC9L09802.hideLoading();
                }
            }
        },
        null);
    };

    var error = SC9L09802.hideLoading;

    SC9L09802.tryAction.call(this, action, error);
}

/**
 * 登録処理
 */
SC9L09802.registration = function () {

    var postParam = {
        settingMasterList: SC9L09802.createJson()
    };

    var action = function () {
        SC9L09802.tryAjax({
            type: 'POST',
            url: SC9L09802.ACTIONS.REGISTRATION,
            data: JSON.stringify(postParam),
            contentType: 'application/json',
            success: function (data) {
                if (data.ResultCode == SC9L09802.CONST.RESULT_CODE.SUCCESS) {
                    window.location.href = SC9L09802.URL.MASTER_MAINT_MENU;
                }
                else {
                    alert(data.Message);
                    SC9L09802.hideLoading();
                }
            }
        },
        null);
    };

    var error = SC9L09802.hideLoading;

    SC9L09802.tryAction.call(this, action, error);
}

/**
 * 登録処理用のJsonを作成
 */
SC9L09802.createJson = function () {

    var data = [];

    $(".SC9L09802-setting-item").each(function (index, element) {
        data.push(SC9L09802.createItemJson(element));
    });

    return data;
}

/**
 * 設定値リストアイテムのJsonオブジェクトを作成処理
 */
SC9L09802.createItemJson = function (item) {

    var itemJson = {
        KjTitle: $(item).children(".SC9L09802-setting-item-name").text(),
        CdGmblock: $(item).children("#CdGmblock").val(),
        CdSetting: $(item).children("#CdSetting").val(),
        NuMin: $(item).children("#NuMin").val(),
        NuMax: $(item).children("#NuMax").val(),
        MjSetvalue: $(item).find(".SC9L09802-setting-item-value-input").val()
    };

    return itemJson;
}

/**
 * キャンセルボタン押下時
 */
SC9L09802.cancel = function () {

    SC9L09802.showLoading();

    window.location.href = SC9L09802.URL.MASTER_MAINT_MENU;
}

/**
 * htmlエスケープ
 */
SC9L09802.escapeHTML = function (val) {

    if (val == null) {
        return "";
    }

    return $('<div>').text(val).html();
};

/**
 * Loading表示
 */
SC9L09802.showLoading = function () {
    $("#SC9L09802-Loading").show();
};

/**
 * Loading非表示
 */
SC9L09802.hideLoading = function () {
    $("#SC9L09802-Loading").hide();
};

$(function () {

    SC9L09802.init();

    // キャンセルボタン押下時
    $("#SC9L09802-cancel-button").on("click", function () {
        SC9L09802.cancel();
    });

    // 登録ボタン押下時
    $("#SC9L09802-regist-button").on("click", function () {
        SC9L09802.checkSettingList();
    });

    // テキストボックス 入力チェック
    $(document).on("keyup", ".SC9L09802-setting-item-value-input", function (e) {
        //左キー、右キーの場合は入力チェックしない
        if (e.keyCode == 37 || e.keyCode == 39) {
            return;
        }

        // 設定値
        var setVal = $(this).val();

        // 数字以外の不要な文字を削除
        setVal = setVal.replace(/[^0-9]/g, '');

        // 数値に変換
        setVal = parseInt(setVal, 10);

        // 数値変換に失敗した場合
        if (isNaN(setVal)) {
            setVal = "";
        }

        // カーソル位置修正
        var index = 0;
        if ($(this).val() != setVal) {
            index = 1;
        }
        var cp = $(this).get(0).selectionStart - index;
        $(this).val(setVal).change();
        $(this).get(0).setSelectionRange(cp, cp);
    });

    // テキストボックス 入力チェック
    $(document).on("blur", ".SC9L09802-setting-item-value-input", function () {
        if ($(this).val() == "")
        {
            $(this).val("0");
        }
    });
});