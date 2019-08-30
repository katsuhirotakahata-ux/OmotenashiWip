SC9L09815 = function () {
};

/**
 * CONST定義
 */
SC9L09815.CONST = {

  // 処理結果コード
  RESULT_CODE: {
    SUCCESS: "0",
    INPUT_ERROR: "1001",
    SYSYEM_ERROR: "9999"
  },

  // その他目的情報チップの状態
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
  MAX_NUMBER: 12
};

/**
 * MESSAGE定義
 */
SC9L09815.MESSAGE = {
  MSG09815001: "ボタン表示名が未入力です。値を入力して下さい。",
  MSG09815002: "ボタン表示名の入力値が最大文字数を超えています。半角20文字又は全角10文字未満で入力して下さい。",
  MSG09815003: "既に登録されているボタン表示名の為追加できません。",
  MSG09815004: "その他目的登録内容が未入力です。値を入力して下さい。",
  MSG09815005: "その他目的登録内容の入力値が最大文字数を超えています。半角40文字又は全角20文字未満で入力して下さい。",
  MSG09815006: "既に登録されているその他目的登録内容の為追加できません。",
  MSG09815007: "登録できるデータは16個までです。"
};

/**
 * URL定義
 */
SC9L09815.URL = {
  MASTER_MAINT_MENU: "/SC9L09801"
};

/**
 * ACTION定義
 */
SC9L09815.ACTIONS = {
  LOAD: "Load",
  INPUT_CHECK: "InputCheck",
  REGISTRATION: "Registration"
};

/**
 * 削除されたチップのリスト
 */
SC9L09815.deleteChipList = [];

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
})(SC9L09815);

/**
 * 初期表示時
 */
SC9L09815.init = function () {

  SC9L09815.showLoading();

  // リスト初期化
  SC9L09815.deleteChipList = [];

  var action = function () {
    SC9L09815.tryAjax({
      type: 'POST',
      url: SC9L09815.ACTIONS.LOAD,
      data: null,
      success: function (data) {

        if (data.ResultCode == SC9L09815.CONST.RESULT_CODE.SUCCESS) {
          // その他目的リスト設定
          SC9L09815.setSonotaMokutekiList(data);
        }
      }
    },
    SC9L09815.hideLoading);
  };

  var error = SC9L09815.hideLoading;

  SC9L09815.tryAction.call(this, action, error);
}

/**
 * その他目的リスト設定
 */
SC9L09815.setSonotaMokutekiList = function (data) {
  // その他目的情報リストを一括削除
  $('.SC9L09815-list-body').find('div').remove();

  // その他目的情報リスト作成
  for (var i = 0; i < data.SonotaMokutekiList.length; i++) {
    var item = data.SonotaMokutekiList[i];
    SC9L09815.addSonotaMokutekiListChip(item);
  }

  // 行番号を採番する
  SC9L09815.setOrderNumber();
}

/**
 * その他目的情報リストチップを作成
 */
SC9L09815.addSonotaMokutekiListChip = function (data) {

  var html = '';

  html += '<div class="SC9L09815-list-chip">';
  html += '  <div class="SC9L09815-list-chip-no"></div>';
  html += '  <div class="SC9L09815-list-chip-text" data-code="' + SC9L09815.escapeHTML(data.CdSMokuteki) + '">' + SC9L09815.escapeHTML(decodeURIComponent(data.MjText)) + '</div>';
  html += '  <div class="SC9L09815-list-chip-value">' + SC9L09815.escapeHTML(decodeURIComponent(data.MjValue)) + '</div>';
  html += '  <div class="SC9L09815-list-chip-order">';
  html += '    <input class="SC9L09815-list-chip-order-up-btn" type="button" value="↑">';
  html += '    <input class="SC9L09815-list-chip-order-down-btn" type="button" value="↓">';
  html += '  </div>';
  html += '  <div class="SC9L09815-list-chip-delete">';
  html += '    <input class="SC9L09815-list-chip-delete-btn" type="button" value="☓">';
  html += '  </div>';
  html += '</div>';

  $('.SC9L09815-list-body').append(html);
}

/**
 * その他目的情報リストの行番号を採番
 */
SC9L09815.setOrderNumber = function () {
  $(".SC9L09815-list-chip").each(function (index, element) {
    $(element).children(".SC9L09815-list-chip-no").text(index + 1);
    $(element).find(".SC9L09815-list-chip-order-up-btn").show();
    $(element).find(".SC9L09815-list-chip-order-down-btn").show();
  });

  // 先頭行と最終行のソートボタンの表示を切り替える
  $(".SC9L09815-list-chip:first-child").find(".SC9L09815-list-chip-order-up-btn").hide();
  $(".SC9L09815-list-chip:last-child").find(".SC9L09815-list-chip-order-down-btn").hide();
}

/**
 * その他目的チップを新規追加
 */
SC9L09815.addNewGoyoumeiChip = function (postParam) {

  SC9L09815.showLoading();

  var action = function () {
    SC9L09815.tryAjax({
      type: 'POST',
      url: SC9L09815.ACTIONS.INPUT_CHECK,
      data: postParam,
      success: function (data) {
        if (data.ResultCode == SC9L09815.CONST.RESULT_CODE.SUCCESS) {
          // 重複チェック
          var chips = $(".SC9L09815-list-chip");
          var isOverlap1 = false;
          var isOverlap2 = false;
          chips.each(function (index, element) {
            var text = $(element).children(".SC9L09815-list-chip-text").text();
            if (text == decodeURIComponent(postParam.MjText)) {
              isOverlap1 = true;
            }
            var value = $(element).children(".SC9L09815-list-chip-value").text();
            if (value == decodeURIComponent(postParam.MjValue)) {
                isOverlap2 = true;
            }
          });

          if (isOverlap1) {
            alert(SC9L09815.MESSAGE.MSG09815003);
            SC9L09815.hideLoading();
            return;
          }

          if (isOverlap2) {
              alert(SC9L09815.MESSAGE.MSG09815006);
              SC9L09815.hideLoading();
              return;
          }

          // 最大数チェック
          if (chips != undefined && chips != null && chips.length >= SC9L09815.CONST.MAX_NUMBER) {
            alert(SC9L09815.MESSAGE.MSG09815007);
            SC9L09815.hideLoading();
            return;
          }

          // リストへ追加  
          SC9L09815.addSonotaMokutekiListChip(postParam);

          // 行番号を採番する
          SC9L09815.setOrderNumber();

          // 入力値を空にする
          $(".SC9L09815-list-edit-add-text").val("")
          $(".SC9L09815-list-edit-add-value").val("")
        }
        else {
          alert(data.Message);
        }
      }
    },
    SC9L09815.hideLoading);
  };

  var error = SC9L09815.hideLoading;

  SC9L09815.tryAction.call(this, action, error);
}

/**
 * チップの削除
 */
SC9L09815.chipDelete = function (obj) {

  var chip = $(obj).parents(".SC9L09815-list-chip");
  chip.data("type", SC9L09815.CONST.CHIP_KIND.DELETE);
  SC9L09815.deleteChipList.push(SC9L09815.createChipJson(chip));

  chip.remove();
}

/**
 * キャンセルボタン押下時
 */
SC9L09815.cancel = function () {
  SC9L09815.showLoading();

  window.location.href = SC9L09815.URL.MASTER_MAINT_MENU;
}

/**
 * 登録処理
 */
SC9L09815.registration = function () {

  SC9L09815.showLoading();

  var postParam = {
    updateList: SC9L09815.createJson(),
    deleteList: SC9L09815.deleteChipList
  };

  var action = function () {
    SC9L09815.tryAjax({
      type: 'POST',
      url: SC9L09815.ACTIONS.REGISTRATION,
      data: JSON.stringify(postParam),
      contentType: 'application/json',
      success: function (data) {
        if (data.ResultCode == SC9L09815.CONST.RESULT_CODE.SUCCESS) {
          window.location.href = SC9L09815.URL.MASTER_MAINT_MENU;
        }
        else {
          alert(data.Message);
          SC9L09815.hideLoading();
        }
      }
    },
    null);
  };

  var error = SC9L09815.hideLoading;

  SC9L09815.tryAction.call(this, action, error);
}

/**
 * 登録処理用のJsonを作成
 */
SC9L09815.createJson = function () {

  var data = [];

  $(".SC9L09815-list-chip").each(function (index, element) {
    data.push(SC9L09815.createChipJson(element));
  });

  return data;
}

/**
 * チップのJsonオブジェクトを作成処理
 */
SC9L09815.createChipJson = function (chip) {

  var chipJson = {
    CdSMokuteki: $(chip).children(".SC9L09815-list-chip-text").data("code"),
    MjText: $(chip).children(".SC9L09815-list-chip-text").text(),
    MjValue: $(chip).children(".SC9L09815-list-chip-value").text(),
    CdSort: $(chip).children(".SC9L09815-list-chip-no").text(),
  };

  return chipJson;
}

/**
 * リスト並び順変更(UP)
 */
SC9L09815.sortUp = function (obj) {
  var tr = obj.parentNode.parentNode;
  if (tr.previousElementSibling != null) {
    var dataTypeTarget = $(tr.previousElementSibling).data('type');
    if (dataType != "1") {
      $(tr.previousElementSibling).attr('data-type', SC9L09815.CONST.CHIP_KIND.UPDATE);
    }
    var dataType = $(tr).data('type');
    if (dataType != "1") {
      $(tr).attr('data-type', SC9L09815.CONST.CHIP_KIND.UPDATE);
    }
    $(tr).insertBefore(tr.previousElementSibling);
  }
}

/**
 * リスト並び順変更(DOWN)
 */
SC9L09815.sortDown = function (obj) {
  var tr = obj.parentNode.parentNode;
  if (tr.nextElementSibling != null) {
    var dataTypeTarget = $(tr.nextElementSibling).data('type');
    if (dataType != "1") {
      $(tr.nextElementSibling).attr('data-type', SC9L09815.CONST.CHIP_KIND.UPDATE);
    }
    var dataType = $(tr).data('type');
    if (dataType != "1") {
      $(tr).attr('data-type', SC9L09815.CONST.CHIP_KIND.UPDATE);
    }
    $(tr).insertAfter(tr.nextElementSibling);
  }
}

/**
 * htmlエスケープ
 */
SC9L09815.escapeHTML = function (val) {

  if (val == null) {
    return "";
  }

  return $('<div>').text(val).html();
};

/**
 * Loading表示
 */
SC9L09815.showLoading = function () {
  $("#SC9L09815-Loading").show();
};

/**
 * Loading非表示
 */
SC9L09815.hideLoading = function () {
  $("#SC9L09815-Loading").hide();
};

$(function () {

  // 初期表示処理
  SC9L09815.init();

  // キャンセルボタン押下時
  $("#SC9L09815-cancel-button").on("click", function () {
    SC9L09815.cancel();
  });

  // 登録ボタン押下時
  $("#SC9L09815-regist-button").on("click", function () {
    SC9L09815.registration();
  });

  // 新規追加ボタン押下時
  $(".SC9L09815-list-edit-add-btn").on("click", function () {
    var text = encodeURIComponent($(".SC9L09815-list-edit-add-text").val());
    var value = encodeURIComponent($(".SC9L09815-list-edit-add-value").val());
    var addData = {
      CdSMokuteki: "",
      MjText: text,
      MjValue: value
    };

    SC9L09815.addNewGoyoumeiChip(addData);
  });

  // 並び順変更(UP)ボタン押下
  $(document).on("click", ".SC9L09815-list-chip-order-up-btn", function () {

    // 並び順を上へ
    SC9L09815.sortUp(this);

    // 行番号を採番する
    SC9L09815.setOrderNumber();
  });

  // 並び順変更(DOWN)ボタン押下
  $(document).on("click", ".SC9L09815-list-chip-order-down-btn", function () {

    // 並び順を下へ
    SC9L09815.sortDown(this);

    // 行番号を採番する
    SC9L09815.setOrderNumber();
  });

  // 削除ボタン押下
  $(document).on("click", ".SC9L09815-list-chip-delete-btn", function () {

    // 削除
    SC9L09815.chipDelete(this);

    // 行番号を採番する
    SC9L09815.setOrderNumber();
  });
});