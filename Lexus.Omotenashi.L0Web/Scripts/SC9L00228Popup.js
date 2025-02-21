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
 * 登録時のコールバック関数
 */
SC9L00228.callBackRegist = null;

/**
 * キャンセル時のコールバック関数
 */
SC9L00228.callBackCancel = null;

/**
 * iFrame
 */
SC9L00228.frame = null;

/**
 * 予約登録画面を開きます。
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {number} yoyakuCd - 予約ID
 * @param {number} rttCd - 来店通知ID
 * @param {number} chipNo - チップNO
 * @param {Object} callBackLoadComplete - 画面表示完了時のコールバック関数
 * @param {Object} callBackRegist - 登録時のコールバック関数
 * @param {Object} callBackCancel - キャンセル時のコールバック関数
 */
SC9L00228.show = function (cstmrCd, vclCd, yoyakuCd, rttCd, chipNo, callBackLoadComplete, callBackRegist, callBackCancel) {
  // callback関数を保持
  SC9L00228.callBackRegist = callBackRegist;
  SC9L00228.callBackCancel = callBackCancel;

  // iFrame生成
  SC9L00228.frame = $('<iframe id="POPUP_SC9L00228" src="' + SC9L00228.controllerPath
    + '?CdCstmr=' + cstmrCd
    + '&CdVcl=' + vclCd
    + '&CdYoyaku=' + yoyakuCd
    + '&CdRtt=' + rttCd
    + '&ChipNo=' + chipNo
    + '&FgCallResave=0'
    + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

  // スタイル指定
  SC9L00228.frame.css('position', 'absolute');
  SC9L00228.frame.css('z-index', '501');
  SC9L00228.frame.css('width', '1920px');
  SC9L00228.frame.css('height', '1080px');
  SC9L00228.frame.css('top', '0');
  SC9L00228.frame.css('left', '0');
  SC9L00228.frame.css('display', 'none');

  $("body").append(SC9L00228.frame);
  SC9L00228.frame.load(function() {
    $(this).show();
    if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
      callBackLoadComplete();
    }
  });
};

/**
 * 予約登録画面を開きます。
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {number} yoyakuCd - 予約ID
 * @param {number} rttCd - 来店通知ID
 * @param {number} chipNo - チップNO
 * @param {string} raitenDateTime - 来店日時の初期値
 * @param {Object} callBackLoadComplete - 画面表示完了時のコールバック関数
 * @param {Object} callBackRegist - 登録時のコールバック関数
 * @param {Object} callBackCancel - キャンセル時のコールバック関数
 */
SC9L00228.showResave = function (cstmrCd, vclCd, yoyakuCd, rttCd, chipNo, raitenDateTime, callBackLoadComplete, callBackRegist, callBackCancel) {
    // callback関数を保持
    SC9L00228.callBackRegist = callBackRegist;
    SC9L00228.callBackCancel = callBackCancel;

    // iFrame生成
    SC9L00228.frame = $('<iframe id="POPUP_SC9L00228" src="' + SC9L00228.controllerPath
      + '?CdCstmr=' + cstmrCd
      + '&CdVcl=' + vclCd
      + '&CdYoyaku=' + yoyakuCd
      + '&CdRtt=' + rttCd
      + '&ChipNo=' + chipNo
      + '&FgCallResave=1'
      + '&raitenDateTime=' + raitenDateTime
      + '" scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');

    // スタイル指定
    SC9L00228.frame.css('position', 'absolute');
    SC9L00228.frame.css('z-index', '501');
    SC9L00228.frame.css('width', '1920px');
    SC9L00228.frame.css('height', '1080px');
    SC9L00228.frame.css('top', '0');
    SC9L00228.frame.css('left', '0');
    SC9L00228.frame.css('display', 'none');

    $("body").append(SC9L00228.frame);
    SC9L00228.frame.load(function () {
        $(this).show();
        if (callBackLoadComplete && (typeof callBackLoadComplete === 'function')) {
            callBackLoadComplete();
        }
    });
};

/**
 * 登録時の処理
 */
SC9L00228.regist = function() {
  if (SC9L00228.callBackRegist && (typeof SC9L00228.callBackRegist === 'function')) {
    SC9L00228.callBackRegist();
  }
  SC9L00228.hide();
}

/**
 * キャンセル時の処理
 */
SC9L00228.cancel = function() {
  if (SC9L00228.callBackCancel && (typeof SC9L00228.callBackCancel === 'function')) {
    SC9L00228.callBackCancel();
  }
  SC9L00228.hide();
}

/**
 * 予約登録画面を閉じます。
 */
SC9L00228.hide = function() {
  SC9L00228.frame.hide();
  $(SC9L00228.frame).addClass("remove");

  // 削除する前にフォーカスをセットする
  var dummyText = $('<input type="text" style="position:absolute; left:0px; top:0px;"/>');
  $('body').append(dummyText);
  dummyText.focus();
  dummyText.remove();

  setTimeout(function() {
      //SC9L00228.frame.remove();
      $("#POPUP_SC9L00228.remove").remove();
  }, 500);
};
