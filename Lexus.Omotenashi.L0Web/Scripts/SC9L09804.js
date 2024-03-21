SC9L09804 = function () {
};

/**
 * CONST定義
 */
SC9L09804.CONST = {

  // 処理結果コード
  RESULT_CODE: {
    SUCCESS: "0",
    INPUT_ERROR: "1001",
    SYSYEM_ERROR: "9999"
  },

  // 検索エリア入力項目表示タイプ
  SEARCH_AREA_DISP_MODE: {
    // 検索時
    SEARCH: "0",

    // 基幹/おもてなし共にデータ無
    DATA_NOT_EXISTS: "1",

    // 基幹のみデータ有
    DATA_AI21_ONLY: "2",

    // 基幹/おもてなし共にデータ有
    DATA_EXISTS: "3"      
  },

  // 社員情報チップの状態
  CHIP_KIND: {
    // 初期
    INIT: "0",

    // 新規追加
    ADD: "1",

    // 削除
    DELETE: "2",

    // 変更
    UPDATE: "3"
  }
};

/**
 * MESSAGE定義
 */
SC9L09804.MESSAGE = {
  MSG09804001: "社員番号が未入力です。値を入力して下さい。",
  MSG09804002: "社員名称が未入力です。値を入力して下さい。",
  MSG09804003: "社員名称の入力値が最大文字数を超えています。半角30文字又は全角15文字以下で入力して下さい。",
  MSG09804004: "役職が未選択です。値を選択して下さい。",
  MSG09804005: "グループが未入力です。値を入力して下さい。",
  MSG09804006: "既に登録されている為追加できません。",
  MSG09804007: "数字以外が入力されています。"
};

/**
 * URL定義
 */
SC9L09804.URL = {
  MASTER_MAINT_MENU: "/SC9L09801"
};

/**
 * ACTION定義
 */
SC9L09804.ACTIONS = {
  LOAD: "Load",
  SEARCH: "Search",
  REGISTRATION: "Registration",
  INPUT_CHECK: "InputCheck"
};

/**
 * 削除されたチップのリスト
 */
SC9L09804.deleteChipList = [];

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
})(SC9L09804);

/**
 * 初期表示時
 */
SC9L09804.init = function () {

  SC9L09804.showLoading();

  // リスト初期化
  SC9L09804.deleteChipList = [];

  var action = function () {
    SC9L09804.tryAjax({
      type: 'POST',
      url: SC9L09804.ACTIONS.LOAD,
      data: null,
      success: function (data) {

        if (data.ResultCode == SC9L09804.CONST.RESULT_CODE.SUCCESS) {
          // 役職リスト設定
          SC9L09804.setPostList(data);

          // スタッフリスト設定
          SC9L09804.setStaffList(data);

            //役職表示設定
          SC9L09804.setStaffPosionValue(data.StaffPosionValue)
          // 検索エリア初期化
          SC9L09804.initSearchArea();
        }
      }
    },
    SC9L09804.hideLoading);
  };

  var error = SC9L09804.hideLoading;

  SC9L09804.tryAction.call(this, action, error);
}

/**
 * 役職リスト設定
 */
SC9L09804.setPostList = function (data) {
  // リスト内容を一括で削除
  $('select.SC9L09804-list-search-position option').remove();

  if (data.PostInformationList != null) {
    $('select.SC9L09804-list-search-position').append($('<option>').val("XX").text(""));
    for (var i = 0; i < data.PostInformationList.length; i++) {
      $('select.SC9L09804-list-search-position').append($('<option>')
        .val(data.PostInformationList[i].CdYakusyoku).text(data.PostInformationList[i].MjYakusyoku));
    }
  }
}

/**
 * 社員リスト設定
 */
SC9L09804.setStaffList = function (data) {
  // 社員情報リストを一括削除
  $('.SC9L09804-list-body').find('div').remove();
  
  // 社員情報リスト作成
  for (var i = 0; i < data.StaffInformationList.length; i++) {
    var item = data.StaffInformationList[i];
    SC9L09804.addStaffListChip(item);
  }

  // 行番号を採番する
  SC9L09804.setOrderNumber();
}

/**
 * 役職表示設定
 */
SC9L09804.setStaffPosionValue = function (data) {
    // 役職表示設定を削除
    $('.L0-chk L0-chk-light').remove();
    if (data != null && data == "1") {
        $('.SC9L09804-staffName-botton1').append('<input id="L09804-ckn" class="L0-chk L0-chk-light" type="checkbox" checked="checked" /> <label class= "L0-chk-btn" for= "L09804-ckn" ></label>');
    }
    else {
        $('.SC9L09804-staffName-botton1').append('<input id="L09804-ckn" class="L0-chk L0-chk-light" type="checkbox" /> <label class= "L0-chk-btn" for= "L09804-ckn" ></label>');
    }
}

/**
 * 社員リストチップを作成
 */
SC9L09804.addStaffListChip = function (data) {

  var html = '';
  html += '<div class="SC9L09804-list-chip" data-type="' + data.KbDataType + '">';
  html += '<div class="SC9L09804-list-no SC9L09804-list-line SC9L09804-list-chip-text Ellipsis"></div>';
  html += '<div class="SC9L09804-list-syainno SC9L09804-list-chip-text Ellipsis">' + SC9L09804.escapeHTML(decodeURIComponent(data.CdSyain)) + '</div>';
  html += '<div class="SC9L09804-list-syainname SC9L09804-list-chip-text-left Ellipsis">' + SC9L09804.escapeHTML(decodeURIComponent(data.KjSyainmei)) + '</div>';
  html += '<div class="SC9L09804-list-position SC9L09804-list-chip-text Ellipsis" data-code="' + SC9L09804.escapeHTML(data.CdYakusyoku) + '">' + SC9L09804.escapeHTML(data.MjYakusyoku) + '</div>';
  html += '<div class="SC9L09804-list-mail SC9L09804-list-chip-text-left Ellipsis">' + SC9L09804.escapeHTML(decodeURIComponent(data.MjMail)) + '</div>';
  html += '<div class="SC9L09804-list-group SC9L09804-list-chip-text Ellipsis">' + SC9L09804.escapeHTML(data.NoGroup) + '</div>';
  html += '<div class="SC9L09804-list-order SC9L09804-list-chip-text" data-befval="' + data.NoDispodr + '"><input class="SC9L09804-list-order-up-btn" type="button" value="↑"><input class="SC9L09804-list-order-down-btn" style="margin-left: 8px;" type="button" value="↓"></div>';
  html += '<div class="SC9L09804-list-delete SC9L09804-list-chip-text"><input class="SC9L09804-list-delete-btn" type="button" value="☓"></div>';
  html += '</div>';

  $('.SC9L09804-list-body').append(html);
}

/**
 * 社員リストの行番号を採番
 */
SC9L09804.setOrderNumber = function () {
  $(".SC9L09804-list-chip").each(function (index, element) {
    $(element).children(".SC9L09804-list-no").text(index);
    $(element).find(".SC9L09804-list-order-up-btn").show();
    $(element).find(".SC9L09804-list-order-down-btn").show();
  });

  // 先頭行と最終行のソートボタンの表示を切り替える
  $(".SC9L09804-list-chip:first-child").find(".SC9L09804-list-order-up-btn").hide();
  $(".SC9L09804-list-chip:last-child").find(".SC9L09804-list-order-down-btn").hide();
}

/**
 * 検索処理
 */
SC9L09804.search = function () {

  SC9L09804.showLoading();
  var syainno = encodeURIComponent($(".SC9L09804-list-search-syainno").val());

  var postParam = {
    cdSyain: syainno
  };

  var action = function () {
    SC9L09804.tryAjax({
      type: 'POST',
      url: SC9L09804.ACTIONS.SEARCH,
      data: postParam,
      success: function (data) {
        if (data.ResultCode == SC9L09804.CONST.RESULT_CODE.SUCCESS) {
          SC9L09804.setSearchResult(data);
        }
        else {
          alert(data.Message);
        }
      }
    },
    SC9L09804.hideLoading);
  };

  var error = SC9L09804.hideLoading;

  SC9L09804.tryAction.call(this, action, error);
}

/**
 * 検索結果を設定
 */
SC9L09804.setSearchResult = function (data) {

  // 該当データ無し
  if (data.Data == null || data.Data == undefined) {
    SC9L09804.setActive(SC9L09804.CONST.SEARCH_AREA_DISP_MODE.DATA_NOT_EXISTS);
    return;
  }

  $(".SC9L09804-list-search-syainname").val(data.Data.KjSyainmei);

  // AIのみデータ有り
  if ((data.Data.CdYakusyoku == null || data.Data.CdYakusyoku == "") &&
      (data.Data.MjMail == null || data.Data.MjMail == "") &&
      (data.Data.NoGroup == null || data.Data.NoGroup == "")) {

    SC9L09804.setActive(SC9L09804.CONST.SEARCH_AREA_DISP_MODE.DATA_AI21_ONLY);
    return;
  }

  $(".SC9L09804-list-search-position").val(data.Data.CdYakusyoku);
  $(".SC9L09804-list-search-mail").val(data.Data.MjMail);
  if (data.Data.NoGroup == null) {
    $(".SC9L09804-list-search-group").val("1");
  }
  else {
    $(".SC9L09804-list-search-group").val(data.Data.NoGroup);
  }

  SC9L09804.setActive(SC9L09804.CONST.SEARCH_AREA_DISP_MODE.DATA_EXISTS);
}

/**
 * スタッフチップを新規追加
 */
SC9L09804.addNewStaffChip = function (postParam) {

  SC9L09804.showLoading();
  
  // グループ番号：数字のみかチェック
  if (!postParam.NoGroup.match(/^[0-9]+$/))
  {
    alert(SC9L09804.MESSAGE.MSG09804007);
    SC9L09804.hideLoading();
    return;
  }

  // 重複チェック
  var isOverlap = false;
  $(".SC9L09804-list-chip").each(function (index, element) {
    var syainno = $(element).children(".SC9L09804-list-syainno").text();
    if (syainno == decodeURIComponent(postParam.CdSyain)) {
      isOverlap = true;
    }
  });
  if (isOverlap) {
    alert(SC9L09804.MESSAGE.MSG09804006);
    SC9L09804.hideLoading();
    return;
  }

  var action = function () {
    SC9L09804.tryAjax({
      type: 'POST',
      url: SC9L09804.ACTIONS.INPUT_CHECK,
      data: postParam,
      success: function (data) {
        if (data.ResultCode == SC9L09804.CONST.RESULT_CODE.SUCCESS) {
          if (data.Message != "")
          {
              alert(data.Message);
          }
          // リストへ追加  
          SC9L09804.addStaffListChip(postParam);

          // 行番号を採番する
          SC9L09804.setOrderNumber();

          // 検索エリアを初期化する
          SC9L09804.initSearchArea();
        }
        else {
          alert(data.Message);
        }
      }
    },
    SC9L09804.hideLoading);
  };

  var error = SC9L09804.hideLoading;

  SC9L09804.tryAction.call(this, action, error);
}

/**
 * 登録処理
 */
SC9L09804.registration = function () {

  SC9L09804.showLoading();

  var postParam = {
    staffInfoList: SC9L09804.createJson(),
    staffInfoDelList: SC9L09804.deleteChipList
  };

  var action = function () {
    SC9L09804.tryAjax({
      type: 'POST',
      url: SC9L09804.ACTIONS.REGISTRATION,
      data: JSON.stringify(postParam),
      contentType: 'application/json',
      success: function (data) {
        if (data.ResultCode == SC9L09804.CONST.RESULT_CODE.SUCCESS) {
          window.location.href = SC9L09804.URL.MASTER_MAINT_MENU;
        }
        else {
          alert(data.Message);
          SC9L09804.hideLoading();
        }
      }
    },
    null);
  };

  var error = SC9L09804.hideLoading;

  SC9L09804.tryAction.call(this, action, error);
}

/**
 * 登録処理用のJsonを作成
 */
SC9L09804.createJson = function () {

  var data = [];

  $(".SC9L09804-list-chip").each(function (index, element) {
    data.push(SC9L09804.createChipJson(element));
  });

  return data;
}

/**
 * 登録処理
 */
SC9L09804.changeName = function () {

    SC9L09804.showLoading();
    var status = document.getElementById("L09804-ckn").checked;
    var value = status == true ? "1" : "0";
    console.log(value);
    var postParam = {
        settingValue: value
    };

    var action = function () {
        SC9L09804.tryAjax({
            type: 'POST',
            url: SC9L09804.ACTIONS.CHANGE_NAME,
            data: JSON.stringify(postParam),
            contentType: 'application/json',
            success: function (data) {
                if (data.ResultCode == SC9L09804.CONST.RESULT_CODE.SUCCESS) {
                    window.location.href = SC9L09804.URL.MASTER_MAINT_MENU;
                }
                else {
                    alert(data.Message);
                    SC9L09804.hideLoading();
                }
            }
        },
            null);
    };

    var error = SC9L09804.hideLoading;

    SC9L09804.tryAction.call(this, action, error);
}

/**
 * チップのJsonオブジェクトを作成処理
 */
SC9L09804.createChipJson = function (chip) {

  var chipJson = {
    CdSyain: $(chip).children(".SC9L09804-list-syainno").text(),
    KjSyainmei: $(chip).children(".SC9L09804-list-syainname").text(),
    CdYakusyoku: $(chip).children(".SC9L09804-list-position").data("code"),
    MjYakusyoku: $(chip).children(".SC9L09804-list-position").text(),
    MjMail: $(chip).children(".SC9L09804-list-mail").text(),
    NoGroup: $(chip).children(".SC9L09804-list-group").text(),
    NoDispodrBef: $(chip).children(".SC9L09804-list-order").data("befval"),
    NoDispodr: $(chip).children(".SC9L09804-list-no").text(),
    KbDataType: $(chip).data("type")
  };

  return chipJson;
}

/**
 * キャンセルボタン押下時
 */
SC9L09804.cancel = function () {

  SC9L09804.showLoading();

  window.location.href = SC9L09804.URL.MASTER_MAINT_MENU;
}

/**
 * 検索エリアの初期化処理
 */
SC9L09804.initSearchArea = function () {

  // 入力値の初期化
  $(".SC9L09804-list-search-syainno").val("");
  $(".SC9L09804-list-search-syainname").val("");
  $(".SC9L09804-list-search-position").val("XX");
  $(".SC9L09804-list-search-mail").val("");
  $(".SC9L09804-list-search-group").val("1");

  // 各項目活性非活性制御
  SC9L09804.setActive(SC9L09804.CONST.SEARCH_AREA_DISP_MODE.SEARCH);
}

/**
 * リスト並び順変更(UP)
 */
SC9L09804.sortUp = function (obj) {
  var tr = obj.parentNode.parentNode;
  if (tr.previousElementSibling != null) {
    $(tr.previousElementSibling).attr('data-type', SC9L09804.CONST.CHIP_KIND.UPDATE);
    $(tr).attr('data-type', SC9L09804.CONST.CHIP_KIND.UPDATE);
    $(tr).insertBefore(tr.previousElementSibling);
  }
}

/**
 * リスト並び順変更(DOWN)
 */
SC9L09804.sortDown = function (obj) {
  var tr = obj.parentNode.parentNode;
  if (tr.nextElementSibling != null) {
    $(tr.nextElementSibling).attr('data-type', SC9L09804.CONST.CHIP_KIND.UPDATE);
    $(tr).attr('data-type', SC9L09804.CONST.CHIP_KIND.UPDATE);
    $(tr).insertAfter(tr.nextElementSibling);
  }
}

/**
 * チップの削除
 */
SC9L09804.chipDelete = function (obj) {

  var chip = $(obj).parents(".SC9L09804-list-chip");

  chip.data("type", SC9L09804.CONST.CHIP_KIND.DELETE);

  SC9L09804.deleteChipList.push(SC9L09804.createChipJson(chip));

  chip.remove();
}

/**
 * htmlエスケープ
 */
SC9L09804.escapeHTML = function (val) {

  if (val == null) {
    return "";
  }

  return $('<div>').text(val).html();
};

/**
 * Loading表示
 */
SC9L09804.showLoading = function () {
  $("#SC9L09804-Loading").show();
};

/**
 * Loading非表示
 */
SC9L09804.hideLoading = function () {
  $("#SC9L09804-Loading").hide();
};

/**
 * Overlay表示
 */
SC9L09804.showOverlay = function () {
  $("#SC9L09804-Overlay").show();
};

/**
 * Overlay非表示
 */
SC9L09804.hideOverlay = function () {
  $("#SC9L09804-Overlay").hide();
};

/**
 * 検索項目の活性/非活性制御
 */
SC9L09804.setActive = function (mode) {

  // 検索モード
  if (mode == SC9L09804.CONST.SEARCH_AREA_DISP_MODE.SEARCH) {
    $(".SC9L09804-list-search-syainname").hide();
    $(".SC9L09804-list-search-position").hide();
    $(".SC9L09804-list-search-mail").hide();
    $(".SC9L09804-list-add-btn").hide();
    $(".SC9L09804-list-clear-btn").hide();
    $(".SC9L09804-list-search-group").hide();
    $(".SC9L09804-list-search-btn").show();

    $(".SC9L09804-list-search-syainno").prop('disabled', false);
    $(".SC9L09804-list-search-syainname").prop('disabled', false);
    $(".SC9L09804-list-search-position").prop('disabled', false);
    $(".SC9L09804-list-search-mail").prop('disabled', false);
    $(".SC9L09804-list-search-group").prop('disabled', false);
    return;
  }

  $(".SC9L09804-list-search-syainname").show();
  $(".SC9L09804-list-search-position").show();
  $(".SC9L09804-list-search-mail").show();
  $(".SC9L09804-list-add-btn").show();
  $(".SC9L09804-list-clear-btn").show();
  $(".SC9L09804-list-search-group").show();
  $(".SC9L09804-list-search-btn").hide();

  switch (mode) {
    case SC9L09804.CONST.SEARCH_AREA_DISP_MODE.DATA_NOT_EXISTS:
      // 基幹/おもてなし共にデータ無
      $(".SC9L09804-list-search-syainno").prop('disabled', true);
      $(".SC9L09804-list-search-syainname").prop('disabled', false);
      $(".SC9L09804-list-search-position").prop('disabled', false);
      $(".SC9L09804-list-search-mail").prop('disabled', false);
      $(".SC9L09804-list-search-group").prop('disabled', false);
      break;
    case SC9L09804.CONST.SEARCH_AREA_DISP_MODE.DATA_AI21_ONLY:
      // 基幹のみデータ有
      $(".SC9L09804-list-search-syainno").prop('disabled', true);
      $(".SC9L09804-list-search-syainname").prop('disabled', true);
      $(".SC9L09804-list-search-position").prop('disabled', false);
      $(".SC9L09804-list-search-mail").prop('disabled', false);
      $(".SC9L09804-list-search-group").prop('disabled', false);
      break;
    case SC9L09804.CONST.SEARCH_AREA_DISP_MODE.DATA_EXISTS:
      // 基幹/おもてなし共にデータ有
      $(".SC9L09804-list-search-syainno").prop('disabled', true);
      $(".SC9L09804-list-search-syainname").prop('disabled', true);
      $(".SC9L09804-list-search-position").prop('disabled', false);
      $(".SC9L09804-list-search-mail").prop('disabled', false);
      $(".SC9L09804-list-search-group").prop('disabled', false);
      break;
    default:
      break;
  }
};

$(function () {

  SC9L09804.init();

  // キャンセルボタン押下時
  $("#SC9L09804-cancel-button").on("click", function () {
    SC9L09804.cancel();
  });

  // 登録ボタン押下時
  $("#SC9L09804-regist-button").on("click", function () {
    SC9L09804.registration();
  });

    // 登録ボタン押下時
    $("#SC9L09804-ChangeName-button").on("click", function () {
        SC9L09804.changeName();
    });

  // 検索ボタン押下時
  $(".SC9L09804-list-search-btn").on("click", function () {
    SC9L09804.search();
  });

  // 追加ボタン押下時
  $(".SC9L09804-list-add-btn").on("click", function () {
    var syainno = encodeURIComponent($(".SC9L09804-list-search-syainno").val());
    var syainmei = encodeURIComponent($(".SC9L09804-list-search-syainname").val());
    var mail = encodeURIComponent($(".SC9L09804-list-search-mail").val());

    var addData = {
      CdSyain: syainno,
      KjSyainmei: syainmei,
      CdYakusyoku: $(".SC9L09804-list-search-position option:selected").val(),
      MjYakusyoku: $(".SC9L09804-list-search-position option:selected").text(),
      MjMail: mail,
      NoGroup: $(".SC9L09804-list-search-group").val(),
      NoDispodr: "999",
      KbDataType: SC9L09804.CONST.CHIP_KIND.ADD
    };

    SC9L09804.addNewStaffChip(addData);
  });

  // クリアボタン押下時
  $(".SC9L09804-list-clear-btn").on("click", function () {

    // 検索エリアを初期化する
    SC9L09804.initSearchArea();
  });

  // 並び順変更(UP)ボタン押下
  $(document).on("click", ".SC9L09804-list-order-up-btn", function () {

    // 並び順を上へ
    SC9L09804.sortUp(this);

    // 行番号を採番する
    SC9L09804.setOrderNumber();
  });

  // 並び順変更(DOWN)ボタン押下
  $(document).on("click", ".SC9L09804-list-order-down-btn", function () {

    // 並び順を下へ
    SC9L09804.sortDown(this);

    // 行番号を採番する
    SC9L09804.setOrderNumber();
  });

  // 削除ボタン押下
  $(document).on("click", ".SC9L09804-list-delete-btn", function () {

    // 削除
    SC9L09804.chipDelete(this);

    // 行番号を採番する
    SC9L09804.setOrderNumber();
  });

  // 社員番号 入力チェック
  $(document).on("paste", ".SC9L09804-list-search-syainno", function (e) {

    setTimeout(function (e) {
      var syain = $(".SC9L09804-list-search-syainno");
      // 設定値
      var setVal = syain.val();

      // 数字以外の不要な文字を削除
      setVal = setVal.replace(/[^A-Za-z0-9!-/:-@[-`{-~]/g, '');

      // カーソル位置修正
      var index = 0;
      if (syain.val() != setVal) {
        index = 1;
      }
      var cp = syain.get(0).selectionStart - index;
      syain.val(setVal).change();
      syain.get(0).setSelectionRange(cp, cp);
    }, 10);
  });

  // メールアドレス 入力チェック
  $(document).on("paste", ".SC9L09804-list-search-mail", function (e) {

    setTimeout(function (e) {
      var syain = $(".SC9L09804-list-search-mail");
      // 設定値
      var setVal = syain.val();

      // 数字以外の不要な文字を削除
      setVal = setVal.replace(/[^A-Za-z0-9!-/:-@[-`{-~]/g, '');

      // カーソル位置修正
      var index = 0;
      if (syain.val() != setVal) {
        index = 1;
      }
      var cp = syain.get(0).selectionStart - index;
      syain.val(setVal).change();
      syain.get(0).setSelectionRange(cp, cp);
    }, 10);
  });

  // グループID 入力チェック
  $(document).on("keyup", ".SC9L09804-list-search-group", function (e) {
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

  // グループID  入力チェック
  $(document).on("blur", ".SC9L09804-list-search-group", function () {
    if ($(this).val() == "") {
      $(this).val("0");
    }
  });
});