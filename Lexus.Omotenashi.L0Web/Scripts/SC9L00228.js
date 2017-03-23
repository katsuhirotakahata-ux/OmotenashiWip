/**
 * @fileoverview 予約登録画面で利用するJavaScript
 */

SC9L00228 = function() {
};

/**
 * 予約登録画面を管理するコントローラへのパス
 */
SC9L00228.controllerPath = 'SC9L00228';

/**
 * データを一括で読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {number} yoyakuId - 予約ID
 */
SC9L00228.loadAll = function(kaisyaCd, tenpoCd, cstmrCd, vclCd, yoyakuId) {
  SC9L00228.showLoading();

  // 一括で読み込み
  $.ajax({
    type: 'POST',
    url: SC9L00228.controllerPath + '/LoadAll',
    data: {
      'kaisyaCd': kaisyaCd,
      'tenpoCd': tenpoCd,
      'cstmrCd': cstmrCd,
      'vclCd': vclCd,
      'yoyakuId': yoyakuId,
    },
    success: function(data) {
      // 全データの読み込みが完了
      //SC9L00227.setData(data);
      SC9L00228.hideLoading();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      // エラーが発生
      console.error(XMLHttpRequest);
      alert('読み込みに失敗: ' + SC9L00228.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      SC9L00228.hideLoading();
    }
  });
};

/**
 * ローディングアイコン表示
 */
SC9L00228.showLoading = function() {
  $('#divLoadingIcon').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L00228.hideLoading = function() {
  $('#divLoadingIcon').hide();
};

