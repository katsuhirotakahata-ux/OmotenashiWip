/**
 * @fileoverview 来店予定詳細画面で利用するJavaScript
 */

SC9L10103 = function() {
};

/**
 * 来店予定詳細画面を管理するコントローラへのパス
 */
SC9L10103.controllerPath = 'SC9L10103';

/**
 * 予約ID
 */
SC9L10103.yoyakuId = 0;

/**
 * 車両ID
 */
SC9L10103.vclCd = 0;

/**
 * 顧客ID
 */
SC9L10103.cstmrCd = 0;

/**
 * データを読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @param {number} todoId - ToDoリストID
 * @param {number} yoyakuId - 予約ID
 * @param {string} yoyakuDate - 予約日
 */
SC9L10103.load = function(kaisyaCd, tenpoCd, vclCd, cstmrCd, todoId, yoyakuId, yoyakuDate) {
  SC9L10103.yoyakuId = yoyakuId;
  SC9L10103.vclCd = vclCd;
  SC9L10103.cstmrCd = cstmrCd;

  // 並列に読み込み
  $('#common-details').fadeIn('fast');
  SC9L10103.showLoading();
  $.when(
    OC9L00206.load(kaisyaCd, tenpoCd, vclCd, cstmrCd, 0),
    OC9L00207.load(kaisyaCd, vclCd, cstmrCd),
    OC9L00208.load(kaisyaCd, vclCd, cstmrCd),
    OC9L00209.load(kaisyaCd, tenpoCd, yoyakuId, 0),
    OC9L00210.load(kaisyaCd, tenpoCd, todoId, yoyakuId, 0),
    OC9L00211.load(kaisyaCd, tenpoCd, vclCd, cstmrCd, yoyakuDate))
  .done(function() {
    // 全データの読み込みが完了
    SC9L10103.hideLoading();
  })
  .fail(function(msg) {
    // エラーが発生
    alert(msg);
    SC9L10103.hideLoading();
  });
};

/**
 * データを一括で読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @param {number} todoId - ToDoリストID
 * @param {number} yoyakuId - 予約ID
 * @param {string} yoyakuDate - 予約日
 */
SC9L10103.loadAll = function(kaisyaCd, tenpoCd, vclCd, cstmrCd, todoId, yoyakuId, yoyakuDate) {
  SC9L10103.yoyakuId = yoyakuId;
  SC9L10103.vclCd = vclCd;
  SC9L10103.cstmrCd = cstmrCd;

  $('#common-details').fadeIn('fast');
  SC9L10103.showLoading();

  // 一括で読み込み
  $.ajax({
    type: 'POST',
    url: SC9L10103.controllerPath + '/LoadAll',
    data: {
      'kaisyaCd': kaisyaCd,
      'tenpoCd': tenpoCd,
      'vclCd': vclCd,
      'cstmrCd': cstmrCd,
      'todoId': todoId,
      'rttCd': 0,
      'yoyakuId': yoyakuId,
      'yoyakuDate': yoyakuDate
    },
    success: function(data) {
      // 全データの読み込みが完了
      OC9L00206.setData(data.OC9L00206, kaisyaCd, tenpoCd, vclCd, cstmrCd, 0);
      OC9L00207.setData(data.OC9L00207, kaisyaCd, vclCd, cstmrCd);
      OC9L00208.setData(data.OC9L00208, kaisyaCd, vclCd, cstmrCd);
      OC9L00209.setData(data.OC9L00209, kaisyaCd, tenpoCd, yoyakuId, 0);
      OC9L00210.setData(data.OC9L00210, kaisyaCd, tenpoCd, todoId, yoyakuId, 0);
      OC9L00211.setData(data.OC9L00211, kaisyaCd, tenpoCd, vclCd, cstmrCd, yoyakuDate);
      SC9L10103.hideLoading();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      // エラーが発生
      console.error(XMLHttpRequest);
      alertt('読み込みに失敗: ' + OC9L00206.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      SC9L10103.hideLoading();
    }
  });
};

/**
 * データを保存します。
 */
SC9L10103.commit = function() {
  // 順番に保存
  SC9L10103.showLoading();
  OC9L00206.commit()
  .then(OC9L00207.commit)
  .then(OC9L00209.commit)
  .then(OC9L00210.commit)
  .then(OC9L00211.commit)
  .done(function() {
    // 全データの保存が完了
    SC9L10103.close(SC9L10103.CLOSE_MODE_REGIST);
    SC9L10103.hideLoading();
  })
  .fail(function(msg) {
    // エラーが発生
    alert(msg);
    SC9L10103.hideLoading();
  });
};

/**
 * 登録して閉じる
 */
SC9L10103.CLOSE_MODE_REGIST = 1;

/**
 * キャンセルして閉じる
 */
SC9L10103.CLOSE_MODE_CANCEL = 2;

/**
 * 来店予定詳細画面を閉じます。
 * @param {string} mode - 登録とキャンセルのどちらで閉じたかを示すフラグ
 */
SC9L10103.close = function(mode) {
  if (mode == SC9L10103.CLOSE_MODE_CANCEL) {
    SC9L10103.cancel();
  }

  $('#common-details').fadeOut('fast');
  if ((typeof window.parent.SC9L10101) == 'function') {
    if (mode == SC9L10103.CLOSE_MODE_REGIST &&
      (typeof window.parent.SC9L10101.registDetailsDialog) == 'function') {
      window.parent.SC9L10101.registDetailsDialog();
    }
    else if (mode == SC9L10103.CLOSE_MODE_CANCEL &&
      (typeof window.parent.SC9L10101.cancelDetailsDialog) == 'function') {
      window.parent.SC9L10101.cancelDetailsDialog(SC9L10103.vclCd, SC9L10103.cstmrCd);
    }
  }
};

/**
 * キャンセル処理
 */
SC9L10103.cancel = function() {
  // 順にキャンセル
  SC9L10103.showLoading();
  OC9L00209.cancel()
  .done(function() {
    // 全データのキャンセルが完了
    SC9L10103.hideLoading();
  })
  .fail(function(msg) {
    // エラーが発生
    alert(msg);
    SC9L10103.hideLoading();
  });
};

/**
 * ローディングアイコン表示
 */
SC9L10103.showLoading = function() {
  $('#divLoadingIcon').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L10103.hideLoading = function() {
  $('#divLoadingIcon').hide();
};

$(function() {
  /**
   * 登録ボタン
   */
  $('.common-details-regist').click(function() {
    if (SC9L10103.checkDate()) {
      alert(SC9L10103.checkDate());
    } else {
      SC9L10103.commit();
    }
  });

  /**
   * 削除ボタン
   */
  $('.common-details-delete').click(function() {
    if ((typeof window.parent.SC9L10101) == 'function' &&
      (typeof window.parent.SC9L10101.dispDeleteReservation) == 'function') {
      window.parent.SC9L10101.dispDeleteReservation(SC9L10103.yoyakuId, true);
    }
  });

  /**
   * 閉じるボタン
   */
  $('.common-details-close').click(function() {
    SC9L10103.close(SC9L10103.CLOSE_MODE_CANCEL);
  });
});


/**
 * 変更した来店予定日時が過去の日時か判定します。
 * @return {string} エラーメッセージを返します
 */
SC9L10103.checkDate = function() {
  if (!OC9L00209.changed ||
    !$('#OC9L00209-yoyaku-time-input').is(':visible')) {
    return;
  }
  var today = new Date();
  var date = today.getFullYear() + ('0' + (today.getMonth() + 1)).slice(-2) + ('0' + today.getDate()).slice(-2);
  var time = ('0' + today.getHours()).slice(-2) + ('0' + today.getMinutes()).slice(-2);
  var yoyakuDate = OC9L00209.toYYYYMMDD($('#OC9L00209-yoyaku-date-input').val());
  var yoyakuTime = OC9L00209.toHHMM($('#OC9L00209-yoyaku-time-input').val());
  if (yoyakuDate < date ||
    yoyakuTime && yoyakuTime != '0000' &&
    yoyakuDate + yoyakuTime < date + time) {
    return '過去の日時は登録できません。';
  }
};
