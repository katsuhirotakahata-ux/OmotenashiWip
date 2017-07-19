/**
 * @fileoverview 予約確認画面で利用するJavaScript
 */

SC9L00227 = function() {
};

/**
 * 予約確認画面を管理するコントローラへのパス
 */
SC9L00227.controllerPath = 'SC9L00227';

/**
 * 閉じる時のコールバック関数
 */
SC9L00227.callBackClose = null;

/**
 * iFrame
 */
SC9L00227.frame = null;

/**
 * 予約登録画面を開きます。
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {string} yoyakuDt - 予約年月日
 * @param {string} yoteiTm - 予定時間
 * @param {Object} callBackLoadComplete - 画面表示完了時のコールバック関数
 * @param {Object} callBackClose - 閉じる時のコールバック関数
 */
SC9L00227.show = function (cstmrCd, vclCd, yoyakuDt, yoteiTm, callBackLoadComplete, callBackClose) {
    // callback関数を保持
  SC9L00227.callBackClose = callBackClose;

  // iFrame生成
  SC9L00227.frame = $('<iframe id="POPUP_SC9L00227" src="' + SC9L00227.controllerPath
    + '?CdCstmr=' + cstmrCd
    + '&CdVcl=' + vclCd
    + '&DtYoyaku=' + yoyakuDt
    + '&TmYotei=' + yoteiTm
    + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

  // スタイル指定
  SC9L00227.frame.css('position', 'absolute');
  SC9L00227.frame.css('z-index', '501');
  SC9L00227.frame.css('width', '1920px');
  SC9L00227.frame.css('height', '1080px');
  SC9L00227.frame.css('top', '0');
  SC9L00227.frame.css('left', '0');
  SC9L00227.frame.css('display', 'none');

  $("body").append(SC9L00227.frame);
  SC9L00227.frame.load(function() {
    $(this).show();
    if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
      callBackLoadComplete();
    }
  });
};

/**
 * 閉じる時の処理
 */
SC9L00227.close = function() {
  if (SC9L00227.callBackClose && (typeof SC9L00227.callBackClose === 'function')) {
    SC9L00227.callBackClose();
  }
  SC9L00227.hide();
}

/**
 * 予約確認画面を閉じます。
 */
SC9L00227.hide = function() {
  SC9L00227.frame.hide();

  // 削除する前にフォーカスをセットする
  var dummyText = $('<input type="text" style="position:absolute; left:0px; top:0px;"/>');
  $('body').append(dummyText);
  dummyText.focus();
  dummyText.remove();

  setTimeout(function() {
    SC9L00227.frame.remove();
  }, 500);
};
