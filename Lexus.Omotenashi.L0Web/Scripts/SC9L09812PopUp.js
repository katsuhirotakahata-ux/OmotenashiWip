/**
 * @fileoverview お客様情報編集画面で利用するJavaScript
 */

SC9L09812 = function () {
};

/**
 * お客様情報編集画面を管理するコントローラへのパス
 */
SC9L09812.controllerPath = '../SC9L09812';

/**
 * 登録時のコールバック関数
 */
SC9L09812.callBackRegist = null;

/**
 * キャンセル時のコールバック関数
 */
SC9L09812.callBackCancel = null;

/**
 * iFrame
 */
SC9L09812.frame = null;

/**
 * お客様情報編集画面を開きます。
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {number} yoyakuCd - 予約ID
 * @param {number} rttCd - 来店通知ID
 * @param {number} chipNo - チップNO
 * @param {Object} callBackLoadComplete - 画面表示完了時のコールバック関数
 * @param {Object} callBackRegist - 登録時のコールバック関数
 * @param {Object} callBackCancel - キャンセル時のコールバック関数
 */
SC9L09812.show = function (cstmrCd, vclCd, yoyakuCd, rttCd, chipNo, callBackLoadComplete, callBackRegist, callBackCancel) {
  // callback関数を保持
    SC9L09812.callBackRegist = callBackRegist;
    SC9L09812.callBackCancel = callBackCancel;

  // iFrame生成
    SC9L09812.frame = $('<iframe id="POPUP_SC9L09812" src="' + SC9L09812.controllerPath
    + '?CdCstmr=' + cstmrCd
    + '&CdVcl=' + vclCd
    + '&CdYoyaku=' + yoyakuCd
    + '&CdRtt=' + rttCd
    + '&ChipNo=' + chipNo
    + '&FgCallResave=0'
    + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

  // スタイル指定
  SC9L09812.frame.css('position', 'absolute');
  SC9L09812.frame.css('z-index', '501');
  SC9L09812.frame.css('width', '1920px');
  SC9L09812.frame.css('height', '1080px');
  SC9L09812.frame.css('top', '0');
  SC9L09812.frame.css('left', '0');
  SC9L09812.frame.css('display', 'none');

  $("body").append(SC9L09812.frame);
  SC9L09812.frame.load(function() {
    $(this).show();
    if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
      callBackLoadComplete();
    }
  });
};

/**
 * お客様情報編集画面を開きます。
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {number} yoyakuCd - 予約ID
 * @param {number} rttCd - 来店通知ID
 * @param {number} chipNo - チップNO
 * @param {Object} callBackLoadComplete - 画面表示完了時のコールバック関数
 * @param {Object} callBackRegist - 登録時のコールバック関数
 * @param {Object} callBackCancel - キャンセル時のコールバック関数
 */
SC9L09812.showResave = function (cstmrCd, vclCd, yoyakuCd, rttCd, chipNo, callBackLoadComplete, callBackRegist, callBackCancel) {
    // callback関数を保持
    SC9L09812.callBackRegist = callBackRegist;
    SC9L09812.callBackCancel = callBackCancel;

    // iFrame生成
    SC9L09812.frame = $('<iframe id="POPUP_SC9L09812" src="' + SC9L09812.controllerPath
      + '?CdCstmr=' + cstmrCd
      + '&CdVcl=' + vclCd
      + '&CdYoyaku=' + yoyakuCd
      + '&CdRtt=' + rttCd
      + '&ChipNo=' + chipNo
      + '&FgCallResave=1'
      + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

    // スタイル指定
    SC9L09812.frame.css('position', 'absolute');
    SC9L09812.frame.css('z-index', '501');
    SC9L09812.frame.css('width', '1920px');
    SC9L09812.frame.css('height', '1080px');
    SC9L09812.frame.css('top', '0');
    SC9L09812.frame.css('left', '0');
    SC9L09812.frame.css('display', 'none');

    $("body").append(SC9L09812.frame);
    SC9L09812.frame.load(function () {
        $(this).show();
        if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
            callBackLoadComplete();
        }
    });
};

/**
 * 登録時の処理
 */
SC9L09812.regist = function() {
  if (SC9L09812.callBackRegist && (typeof SC9L09812.callBackRegist === 'function')) {
    SC9L09812.callBackRegist();
  }
  SC9L09812.hide();
}

/**
 * キャンセル時の処理
 */
SC9L09812.cancel = function() {
  if (SC9L09812.callBackCancel && (typeof SC9L09812.callBackCancel === 'function')) {
    SC9L09812.callBackCancel();
  }
  SC9L09812.hide();
}

/**
 * お客様情報編集画面を閉じます。
 */
SC9L09812.hide = function() {
  SC9L09812.frame.hide();
  $(SC9L09812.frame).addClass("remove");

  // 削除する前にフォーカスをセットする
  var dummyText = $('<input type="text" style="position:absolute; left:0px; top:0px;"/>');
  $('body').append(dummyText);
  dummyText.focus();
  dummyText.remove();

  setTimeout(function() {
      //SC9L09812.frame.remove();
      $("#POPUP_SC9L09812.remove").remove();
  }, 500);
};
