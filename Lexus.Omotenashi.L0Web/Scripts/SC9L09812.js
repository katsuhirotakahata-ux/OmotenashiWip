/**
 * @fileoverview お客様情報編集画面で利用するJavaScript
 */

SC9L09812 = function() {
};

/**
 * お客様情報編集画面を管理するコントローラへのパス
 */
SC9L09812.controllerPath = 'SC9L09812';

/**
 * 対象データの会社コード
 */
SC9L09812.kaisyaCd = '';

/**
 * 対象データの店舗コード
 */
SC9L09812.tenpoCd = '';

/**
 * 対象データの顧客ID
 */
SC9L09812.cstmrCd = 0;

/**
 * 対象データの車両ID
 */
SC9L09812.vclCd = 0;

/**
 * 対象データの予約ID
 */
SC9L09812.yoyakuId = 0;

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
})(SC9L09812);

/**
 * データを一括で読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {number} yoyakuId - 予約ID
 * @param {number} rttCd - 来店通知ID
 * @param {number} chipNo - チップNO
 */
SC9L09812.loadAll = function (kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuId, rttCd, chipNo, fgCallResave) {

    var action = function () {
        SC9L09812.showLoading();

        SC9L09812.kaisyaCd = kaisyaCd;
        SC9L09812.tenpoCd = tenpoCd;
        SC9L09812.cstmrCd = cstmrCd;
        SC9L09812.vclCd = vclCd;
        SC9L09812.yoyakuId = yoyakuId;
        SC9L09812.rttCd = rttCd;
        SC9L09812.chipNo = chipNo;
        SC9L09812.fgCallResave = fgCallResave;

        // 一括で読み込み
        SC9L09812.tryAjax({
            type: 'POST',
            url: SC9L09812.controllerPath + '/LoadAll',
            data: {
                'kaisyaCd': kaisyaCd,
                'tenpoCd': tenpoCd,
                'cstmrCd': cstmrCd,
                'vclCd': vclCd,
                'yoyakuId': yoyakuId,
                'rttCd': rttCd,
            },
            success: function (data) {
                // 全データの読み込みが完了
                SC9L09812.setData(data);
                OC9L00230.setData(data);
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
                SC9L09812.confirmDialog('読込に失敗', 'データの読み込みに失敗しました。');
            }
        }, SC9L09812.hideLoading);
    };

  var error = SC9L09812.hideLoading;

  SC9L09812.tryAction.call(this, action, error);
};

/**
 * 重要メモを読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} cstmrCd - 顧客ID
 */
SC9L09812.loadZyuyoMemo = function (kaisyaCd, tenpoCd, cstmrCd) {

  var action = function () {
    SC9L09812.showLoading();

    SC9L09812.kaisyaCd = kaisyaCd;
    SC9L09812.tenpoCd = tenpoCd;
    SC9L09812.cstmrCd = cstmrCd;

    // 一括で読み込み
    SC9L09812.tryAjax({
      type: 'POST',
      url: SC9L09812.controllerPath + '/LoadZyuyoMemo',
      data: {
        'kaisyaCd': kaisyaCd,
        'tenpoCd': tenpoCd,
        'cstmrCd': cstmrCd,
      },
      success: function (data) {
        // 全データの読み込みが完了
        OC9L00230.setZyuyoMemoData(data);
      },
      error: function (XMLHttpRequest, textStatus, errorThrown) {
        // エラーが発生
        console.error(XMLHttpRequest);
        SC9L09812.confirmDialog('読込に失敗', 'データの読み込みに失敗しました。');
      }
    }, SC9L09812.hideLoading);
  };

  var error = SC9L09812.hideLoading;

  SC9L09812.tryAction.call(this, action, error);
};

/**
 * キャンセルで閉じる
 */
SC9L09812.closeCancel = function () {
    if (window.parent.SC9L09812 && (typeof window.parent.SC9L09812.cancel) == 'function') {
        window.parent.SC9L09812.cancel();
    }
};


/**
 * ローディングアイコン表示
 */
SC9L09812.showLoading = function() {
  $('#divLoadingIcon').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L09812.hideLoading = function() {
  $('#divLoadingIcon').hide();
};

/**
 * データを設定します。
 * @param {Object} data - データ
 */
SC9L09812.setData = function (data) {
  SC9L09812.yoyakuId = data.CdYoyaku;
  SC9L09812.clearData();

  // お好み表示
  $('#okonomiView').text(data.Okonomi);
  $('#okonomiEdit').val(data.Okonomi);
  SC9L09812.OkonomiShowAllDisplay(data.Okonomi);
};

/**
 * データをクリアします。
 */
SC9L09812.clearData = function() {
  $('.SC9L09812-purpose-box').empty();
  $('.SC9L09812-info-box').empty();
};

/**
 * 日時にパースします。
 * @param {string} DD - yyyyMMdd
 * @param {string} TM - HHmm
 * @return {object} 日時
 */
SC9L09812.parseDate = function(DD, TM) {
  if (DD && DD.length >= 8) {
    var s = DD.substr(0, 4) + '/' + DD.substr(4, 2) + '/' + DD.substr(6, 2);
    if (TM && TM.length >= 4) {
      s = s + ' ' + TM.substr(0, 2) + ':' + TM.substr(2, 2);
    }
    return new Date(s);
  }
  return null;
};

/**
 * 日時を yy'MM/dd HH:mm の形式に整形します。
 * @param {Object} dateTime - 日時
 * @return {string} 日付け文字列
 */
SC9L09812.formatDateTime = function(dateTime) {
  return SC9L09812.formatDate(dateTime) + ' ' + SC9L09812.formatTime(dateTime);
}

/**
 * 日付けを yy'MM/dd の形式に整形します。
 * @param {Object} dateTime - 日時
 * @return {string} 日付け文字列
 */
SC9L09812.formatDate = function(dateTime) {
  var year = dateTime.getFullYear();
  var month = dateTime.getMonth() + 1;
  var date = dateTime.getDate();
  var s = ('' + year).substr(-2) + "'" + ('0' + month).substr(-2) + '/' + ('0' + date).substr(-2);
  return s;
};

/**
 * 時刻を HH:mm の形式に整形します。
 * @param {Object} dateTime - 日時
 * @return {string} 時刻文字列
 */
SC9L09812.formatTime = function(dateTime) {
  var hour = dateTime.getHours();
  var minute = dateTime.getMinutes();
  var s = ('0' + hour).substr(-2) + ':' + ('0' + minute).substr(-2);
  return s;
};


$(function() {

  // キャンセル
  $('.SC9L09812-cancel').click(function() {
    SC9L09812.closeCancel();
  });

  // お好みボタン押下
  $('#btnFavorite').click(function () {
    if ($('#okonomiView').css('display') == 'none') {
      $('#okonomiView').text($('#okonomiEdit').val());
      $('#okonomiView').css('display', '');
      $('#okonomiEdit').css('display', 'none');
      SC9L09812.OkonomiShowAllDisplay($('#okonomiEdit').val());
    } else {
      $('#okonomiView').css('display', 'none');
      $('#okonomiEdit').css('display', '');
      $('#okonomiEdit').focus();
      document.getElementById("okonomiEdit").value += '';
    }
  });

  // 全表示ボタン押下
  $(document).on("click", "#btnOkonomiShowAll", function () {
    $('.okonomi-popup-overlay').show();
    $('.okonomi-popup').show();
    $('.okonomi-popup-text').text($('#okonomiEdit').val());
  });

  // お好み全表示ポップアップを閉じる
  $(document).ready(function () {
    const $closeButton = $('#okonomi-popup-close');
    const $overlay = $('.okonomi-popup-overlay');
    const $popup = $('.okonomi-popup');

    function closePopup() {
      $overlay.hide();
      $popup.hide();
    }

    $closeButton.on('click', closePopup);
    $overlay.on('click', closePopup);
  });

  // 修正完了
  $('.SC9L09812-commit').click(function () {
    SC9L09812.commitAll();
  });
});

/**
 * データを一括で登録します。
 */
SC9L09812.commitAll = function () {

    var action = function () {
        SC9L09812.showLoading();

        var data = SC9L09812.getData();
        var result = SC9L09812.tryAjax({
            type: 'POST',
            url: SC9L09812.controllerPath + '/CommitAll',
            contentType: 'application/json',
            data: JSON.stringify(data),
            success: function (msg) {
                if (msg.ResultCode == 'OK') {
                    // 登録が完了
                    SC9L09812.closeRegist();
                } else {
                    // エラーが発生
                    console.error(msg);
                    SC9L09812.confirmDialog('登録に失敗', msg.Message);
                }
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                // エラーが発生
                console.error(XMLHttpRequest);
                var msgKino = 'お客様情報編集';
                SC9L09812.confirmDialog('登録に失敗', Common.getDispErrorMsg(1, msgKino, ''));
            }
        }, SC9L09812.hideLoading);
    };

    var error = SC9L09812.hideLoading;

    SC9L09812.tryAction.call(this, action, error);
};

/**
 * 登録後の閉じる処理
 */
SC9L09812.closeRegist = function () {
    if (window.parent.SC9L09812 && (typeof window.parent.SC9L09812.regist) == 'function') {
        window.parent.SC9L09812.regist();
    }
};

/**
 * データを取得します。
 * @return {Object} データ
 */
SC9L09812.getData = function () {
    var data = new Object();
    data.CdKaisya = SC9L09812.kaisyaCd;
    data.CdTenpo = SC9L09812.tenpoCd;
    data.CdCstmr = SC9L09812.cstmrCd ? SC9L09812.cstmrCd : 0;
    data.CdVcl = SC9L09812.vclCd ? SC9L09812.vclCd : 0;
    data.CdYoyaku = SC9L09812.yoyakuId ? SC9L09812.yoyakuId : 0;
    data.CdRtt = SC9L09812.rttCd ? SC9L09812.rttCd : 0;
    data.ChipNo = SC9L09812.chipNo ? SC9L09812.chipNo : 0;
    data.FgCallResave = SC9L09812.fgCallResave ? SC9L09812.fgCallResave : "0";

    data.TransferOfList = OC9L00230.transferOfList;
    data.CautionList = OC9L00230.cautionList;

    data.Okonomi = $('#okonomiEdit').val();

    return data;
};

/**
 * 確認ダイアログを表示します。
 * @param {string} title - タイトル
 * @param {string} message - メッセージ
 * @param {Object} okResponse - OK時に実行される処理
 * @param {Object} cancelResponse - Cancel時に実行される処理
 */
SC9L09812.confirmDialog = function(title, message, okResponse, cancelResponse) {
  var dlg = $('<div>' + message + '</div>');
  var buttons;

  if (okResponse || cancelResponse) {
    buttons = [
      {
        text: 'キャンセル',
        class: 'confirm-cancel-button',
        click: function() {
          $(this).dialog('close');
          if (cancelResponse) {
            cancelResponse();
          }
        }
      },
      {
        text: 'O K',
        class: 'confirm-ok-button',
        click: function() {
          $(this).dialog('close');
          if (okResponse) {
            okResponse();
          }
        }
      }
    ];
  } else {
    buttons = [
      {
        text: 'O K',
        class: 'confirm-ok-button',
        click: function() {
          $(this).dialog('close');
        }
      }
    ];
  }

  dlg.dialog({
    modal: true,
    overlay: { backgroundColor: '#000', opacity: '0.7' },
    draggable: true,
    title: title,
    closeText: '',
    height: 330,
    width: 620,
    buttons: buttons,
    open: function(event, ui) { $('.ui-dialog-titlebar-close').hide(); }
  });
};

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
SC9L09812.getAjaxErrorMessage = function(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};

/**
 * 全表示ボタンの表示処理
 */
SC9L09812.OkonomiShowAllDisplay = function (okonomiText) {
  let len = 0;
  for (let i = 0; i < okonomiText.length; i++) {
    (okonomiText[i].match(/[ -~]/)) ? len += 1 : len += 2;
  }

  // 72バイト以上の場合は全表示ボタンを表示
  if (len > 71) {
    $("#okonomiView").css("background-size", "679px 45px");
    $("#okonomiView").css("width", "679px");
    $("#okonomiEdit").css("width", "679px");
    $('#btnOkonomiShowAll').css('display', '');
  } else {
    $("#okonomiView").css("background-size", "771px 45px");
    $("#okonomiView").css("width", "771px");
    $("#okonomiEdit").css("width", "771px");
    $('#btnOkonomiShowAll').css('display', 'none');
  }
}