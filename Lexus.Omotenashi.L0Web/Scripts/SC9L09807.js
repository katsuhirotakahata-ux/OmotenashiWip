SC9L09807 = function () {
};

/**
 * CONST定義
 */
SC9L09807.CONST = {

  // 処理結果コード
  RESULT_CODE: {
    SUCCESS: "0",
    INPUT_ERROR: "1001",
    SYSYEM_ERROR: "9999"
  },

  // ご用命情報チップの状態
  CHIP_KIND: {
    // 初期
    INIT: "0",

    // 新規追加
    ADD: "1",

    // 削除
    DELETE: "2",

    // 変更
    UPDATE: "3"
  },

  // 最大登録件数
  MAX_NUMBER: 99
};

/**
 * MESSAGE定義
 */
SC9L09807.MESSAGE = {
  MSG09807001: "留意事項名称が未入力です。値を入力して下さい。",
  MSG09807002: "留意事項名称の入力値が最大文字数を超えています。半角20文字又は全角10文字未満で入力して下さい。",
  MSG09807003: "既に登録されている為追加できません。",
  MSG09807004: "登録できるデータは99個までです。"
};

/**
 * URL定義
 */
SC9L09807.URL = {
  MASTER_MAINT_MENU: "/SC9L09801"
};

/**
 * ACTION定義
 */
SC9L09807.ACTIONS = {
  LOAD: "Load",
  INPUT_CHECK: "InputCheck",
  REGISTRATION: "Registration"
};

/**
 * 削除されたチップのリスト
 */
SC9L09807.deleteChipList = [];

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
})(SC9L09807);

/**
 * 初期表示時
 */
SC9L09807.init = function () {

  SC9L09807.showLoading();

  // リスト初期化
  SC9L09807.deleteChipList = [];

  var action = function () {
    SC9L09807.tryAjax({
      type: 'POST',
      url: SC9L09807.ACTIONS.LOAD,
      data: null,
      success: function (data) {

        if (data.ResultCode == SC9L09807.CONST.RESULT_CODE.SUCCESS) {
          SC9L09807.setRyuuiList(data);
        }
      }
    },
    SC9L09807.hideLoading);
  };

  var error = SC9L09807.hideLoading;

  SC9L09807.tryAction.call(this, action, error);
}

/**
 * 留意事項リスト設定
 */
SC9L09807.setRyuuiList = function (data) {
  // 留意事項情報リストを一括削除
  $('.SC9L09807-list-body').find('div').remove();

  // 留意事項情報リスト作成
  for (var i = 0; i < data.RyuuiInformationList.length; i++) {
    var item = data.RyuuiInformationList[i];
    SC9L09807.addRyuuiListChip(item);
  }

  // 行番号を採番する
  SC9L09807.setOrderNumber();
}

/**
 * 留意事項情報リストチップを作成
 */
SC9L09807.addRyuuiListChip = function (data) {

  var html = '';

  html += '<div class="SC9L09807-list-chip" data-type="' + data.KbDataType + '">';
  html += '  <div class="SC9L09807-list-chip-no"></div>';
  html += '  <div class="SC9L09807-list-chip-text" data-code="' + SC9L09807.escapeHTML(data.CdRyuui) + '">' + SC9L09807.escapeHTML(decodeURIComponent(data.MjValue)) + '</div>';
  html += '  <div class="SC9L09807-list-chip-order">';
  html += '    <input class="SC9L09807-list-chip-order-up-btn" type="button" value="↑">';
  html += '    <input class="SC9L09807-list-chip-order-down-btn" type="button" value="↓">';
  html += '  </div>';
  html += '  <div class="SC9L09807-list-chip-delete">';
  html += '    <input class="SC9L09807-list-chip-delete-btn" type="button" value="☓">';
  html += '  </div>';
  html += '</div>';

  $('.SC9L09807-list-body').append(html);
}

/**
 * 留意事項情報リストの行番号を採番
 */
SC9L09807.setOrderNumber = function () {
  $(".SC9L09807-list-chip").each(function (index, element) {
    $(element).children(".SC9L09807-list-chip-no").text(index + 1);
    $(element).find(".SC9L09807-list-chip-order-up-btn").show();
    $(element).find(".SC9L09807-list-chip-order-down-btn").show();
  });

  // 先頭行と最終行のソートボタンの表示を切り替える
  $(".SC9L09807-list-chip:first-child").find(".SC9L09807-list-chip-order-up-btn").hide();
  $(".SC9L09807-list-chip:last-child").find(".SC9L09807-list-chip-order-down-btn").hide();
}

/**
 * 留意事項チップを新規追加
 */
SC9L09807.addNewRyuuiChip = function (postParam) {

  SC9L09807.showLoading();

  var action = function () {
    SC9L09807.tryAjax({
      type: 'POST',
      url: SC9L09807.ACTIONS.INPUT_CHECK,
      data: postParam,
      success: function (data) {
        if (data.ResultCode == SC9L09807.CONST.RESULT_CODE.SUCCESS) {
          // 重複チェック
          var chips = $(".SC9L09807-list-chip");
          var isOverlap = false;
          chips.each(function (index, element) {
            var text = $(element).children(".SC9L09807-list-chip-text").text();
            if (text == decodeURIComponent(postParam.MjText)) {
              isOverlap = true;
            }
          });
          if (isOverlap) {
            alert(SC9L09807.MESSAGE.MSG09807003);
            SC9L09807.hideLoading();
            return;
          }

          // 最大数チェック
          if (chips != undefined && chips != null && chips.length >= SC9L09807.CONST.MAX_NUMBER) {
            alert(SC9L09807.MESSAGE.MSG09807004);
            SC9L09807.hideLoading();
            return;
          }

          // リストへ追加  
          SC9L09807.addRyuuiListChip(postParam);

          // 行番号を採番する
          SC9L09807.setOrderNumber();

          // 入力値を空にする
          $(".SC9L09807-list-header-add-text").val("")
        }
        else {
          alert(data.Message);
        }
      }
    },
    SC9L09807.hideLoading);
  };

  var error = SC9L09807.hideLoading;

  SC9L09807.tryAction.call(this, action, error);
}

/**
 * チップの削除
 */
SC9L09807.chipDelete = function (obj) {

  var chip = $(obj).parents(".SC9L09807-list-chip");
  chip.data("type", SC9L09807.CONST.CHIP_KIND.DELETE);
  SC9L09807.deleteChipList.push(SC9L09807.createChipJson(chip));

  chip.remove();
}

/**
 * キャンセルボタン押下時
 */
SC9L09807.cancel = function () {
  SC9L09807.showLoading();
  window.location.href = SC9L09807.URL.MASTER_MAINT_MENU;
}

/**
 * 登録処理
 */
SC9L09807.registration = function () {

  SC9L09807.showLoading();

  var postParam = {
    updateList: SC9L09807.createJson(),
    deleteList: SC9L09807.deleteChipList
  };

  var action = function () {
    SC9L09807.tryAjax({
      type: 'POST',
      url: SC9L09807.ACTIONS.REGISTRATION,
      data: JSON.stringify(postParam),
      contentType: 'application/json',
      success: function (data) {
        if (data.ResultCode == SC9L09807.CONST.RESULT_CODE.SUCCESS) {
          window.location.href = SC9L09807.URL.MASTER_MAINT_MENU;
        }
        else {
          alert(data.Message);
          SC9L09807.hideLoading();
        }
      }
    },
    null);
  };

  var error = SC9L09807.hideLoading;

  SC9L09807.tryAction.call(this, action, error);
}

/**
 * 登録処理用のJsonを作成
 */
SC9L09807.createJson = function () {

  var data = [];

  $(".SC9L09807-list-chip").each(function (index, element) {
    data.push(SC9L09807.createChipJson(element));
  });

  return data;
}

/**
 * チップのJsonオブジェクトを作成処理
 */
SC9L09807.createChipJson = function (chip) {

  var chipJson = {
    CdRyuui: $(chip).children(".SC9L09807-list-chip-text").data("code"),
    MjText: $(chip).children(".SC9L09807-list-chip-text").text(),
    MjValue: $(chip).children(".SC9L09807-list-chip-text").text(),
    CdSort: $(chip).children(".SC9L09807-list-chip-no").text(),
    KbDataType: $(chip).data("type")
  };

  return chipJson;
}

/**
 * リスト並び順変更(UP)
 */
SC9L09807.sortUp = function (obj) {
  var tr = obj.parentNode.parentNode;
  if (tr.previousElementSibling != null) {
    var dataTypeTarget = $(tr.previousElementSibling).data('type');
    if (dataType != "1") {
      $(tr.previousElementSibling).attr('data-type', SC9L09807.CONST.CHIP_KIND.UPDATE);
    }
    var dataType = $(tr).data('type');
    if (dataType != "1") {
      $(tr).attr('data-type', SC9L09807.CONST.CHIP_KIND.UPDATE);
    }
    $(tr).insertBefore(tr.previousElementSibling);
  }
}

/**
 * リスト並び順変更(DOWN)
 */
SC9L09807.sortDown = function (obj) {
  var tr = obj.parentNode.parentNode;
  if (tr.nextElementSibling != null) {
    var dataTypeTarget = $(tr.nextElementSibling).data('type');
    if (dataType != "1") {
      $(tr.nextElementSibling).attr('data-type', SC9L09807.CONST.CHIP_KIND.UPDATE);
    }
    var dataType = $(tr).data('type');
    if (dataType != "1") {
      $(tr).attr('data-type', SC9L09807.CONST.CHIP_KIND.UPDATE);
    }
    $(tr).insertAfter(tr.nextElementSibling);
  }
}

/**
 * htmlエスケープ
 */
SC9L09807.escapeHTML = function (val) {

  if (val == null) {
    return "";
  }

  return $('<div>').text(val).html();
};

/**
 * Loading表示
 */
SC9L09807.showLoading = function () {
  $("#SC9L09807-Loading").show();
};

/**
 * Loading非表示
 */
SC9L09807.hideLoading = function () {
  $("#SC9L09807-Loading").hide();
};

$(function () {

  // 初期表示処理
  SC9L09807.init();

  // キャンセルボタン押下時
  $("#SC9L09807-cancel-button").on("click", function () {
    SC9L09807.cancel();
  });

  // 登録ボタン押下時
  $("#SC9L09807-regist-button").on("click", function () {
    SC9L09807.registration();
  });

  // 新規追加ボタン押下時
  $(".SC9L09807-list-header-add-btn").on("click", function () {
    var text = encodeURIComponent($(".SC9L09807-list-header-add-text").val());
    var addData = {
      CdRyuui: "",
      MjText: text,
      MjValue: text,
      KbDataType: SC9L09807.CONST.CHIP_KIND.ADD
    };

    SC9L09807.addNewRyuuiChip(addData);
  });

  // 並び順変更(UP)ボタン押下
  $(document).on("click", ".SC9L09807-list-chip-order-up-btn", function () {

    // 並び順を上へ
    SC9L09807.sortUp(this);

    // 行番号を採番する
    SC9L09807.setOrderNumber();
  });

  // 並び順変更(DOWN)ボタン押下
  $(document).on("click", ".SC9L09807-list-chip-order-down-btn", function () {

    // 並び順を下へ
    SC9L09807.sortDown(this);

    // 行番号を採番する
    SC9L09807.setOrderNumber();
  });

  // 削除ボタン押下
  $(document).on("click", ".SC9L09807-list-chip-delete-btn", function () {

    // 削除
    SC9L09807.chipDelete(this);

    // 行番号を採番する
    SC9L09807.setOrderNumber();
  });
});