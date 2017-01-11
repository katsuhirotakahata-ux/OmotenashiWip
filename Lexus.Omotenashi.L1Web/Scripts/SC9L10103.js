/**
 * @fileoverview 来店予定詳細画面で利用するJavaScript
 */

SC9L10103 = function() {
};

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
SC9L10103.load = function loadCustomerDetailsSample(kaisyaCd, tenpoCd, vclCd, cstmrCd, todoId, yoyakuId, yoyakuDate) {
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
    OC9L00211.load(kaisyaCd, null, vclCd, cstmrCd, yoyakuDate))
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
 */
SC9L10103.close = function(mode) {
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
    SC9L10103.commit();
  });

  /**
   * 閉じるボタン
   */
  $('.common-details-close').click(function() {
    SC9L10103.close(SC9L10103.CLOSE_MODE_CANCEL);
  });
});
