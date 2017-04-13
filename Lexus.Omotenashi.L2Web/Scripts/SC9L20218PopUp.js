/**
 * @fileoverview 洗車一覧ボードで利用するJavaScript
 */

SC9L20218 = function() {
};

/**
 * 洗車一覧ボードを管理するコントローラへのパス
 */
SC9L20218.controllerPath = 'SC9L20218';

/**
 * 閉じる時のコールバック関数
 */
SC9L20218.callBackClose = null;

/**
 * iFrame
 */
SC9L20218.frame = null;

/**
 * 洗車一覧ボードを開きます。
 * @param {string} kaisyaCd - 顧客ID
 * @param {string} tenpoCd - 車両ID
 * @param {string} knOkyakuseum - 車両ID
 * @param {string} noSeiriNo - 予約ID
 * @param {Object} callBackLoadComplete - 画面表示完了時のコールバック関数
 * @param {Object} callBackClose - 閉じる時のコールバック関数
 */
SC9L20218.show = function(kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo, callBackLoadComplete, callBackClose) {
  // callback関数を保持
  SC9L20218.callBackClose = callBackClose;

  // iFrame生成
  SC9L20218.frame = $('<iframe id="POPUP_SC9L20218" src="' + SC9L20218.controllerPath
    + '?kaisyaCd=' + kaisyaCd
    + '&tenpoCd=' + tenpoCd
    + '&knOkyakuseum=' + knOkyakuseum
    + '&noSeiriNo=' + noSeiriNo
    + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

  // スタイル指定
  SC9L20218.frame.css('position', 'absolute');
  SC9L20218.frame.css('z-index', '501');
  SC9L20218.frame.css('width', '1920px');
  SC9L20218.frame.css('height', '1080px');
  SC9L20218.frame.css('top', '0');
  SC9L20218.frame.css('left', '0');
  SC9L20218.frame.css('display', 'none');

  $("body").append(SC9L20218.frame);
  SC9L20218.frame.load(function() {
    $(this).show();
    if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
      callBackLoadComplete();
    }
  });
};

/**
 * 閉じる時の処理
 */
SC9L20218.close = function() {
  if (SC9L20218.callBackClose && (typeof SC9L20218.callBackClose === 'function')) {
    SC9L20218.callBackClose();
  }
  SC9L20218.hide();
}

/**
 * 予約確認画面を閉じます。
 */
SC9L20218.hide = function() {
  SC9L20218.frame.hide();

  // 削除する前にフォーカスをセットする
  var dummyText = $('<input type="text" style="position:absolute; left:0px; top:0px;"/>');
  $('body').append(dummyText);
  dummyText.focus();
  dummyText.remove();

  setTimeout(function() {
    SC9L20218.frame.remove();
  }, 500);
};
