/**
 * @fileoverview 情報共通部品 - 車両情報関連で利用するJavaScript
 */

OC9L00207 = function () {
};

/**
 * 車両情報を管理するコントローラへのパスを設定します。
 * @param {string} path - コントローラのパス
 */
OC9L00207.setControllerPath = function (path) {
  OC9L00207.controllerPath = path;
};

/**
 * 車両情報を管理するコントローラへのパス
 */
OC9L00207.controllerPath = 'OC9L00207';

/**
 * 対象データの会社コード
 */
OC9L00207.kaisyaCd = '';

/**
 * 対象データの車両ID
 */
OC9L00207.vclCd = 0;

/**
 * 対象データの顧客ID
 */
OC9L00207.cstmrCd = 0;

/**
 * 対象データの利用者ID
 */
OC9L00207.riyousyaCd = 0;

/**
 * 対象データの画面表示しない項目
 */
OC9L00207.rikusiCd = "";        // 初度登録日
OC9L00207.gyoutaiCd = "";       // 登録ＮＯ業態コード
OC9L00207.tourokuYMD = "";      // 初度登録年月日
OC9L00207.hanbaikaisyaCd = "";  // 販売会社
OC9L00207.hanbaitenpoCd = "";   // 販売店舗コード
OC9L00207.frameKatasiki = "";   // フレーム型式
OC9L00207.frameNo = "";         // フレームＮＯ

/**
 * データが更新されたか管理するフラグ
 */
OC9L00207.changed = false;

/**
 * 車両情報を読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00207.load = function (kaisyaCd, vclCd, cstmrCd) {
  OC9L00207.kaisyaCd = kaisyaCd;
  OC9L00207.vclCd = vclCd;
  OC9L00207.cstmrCd = cstmrCd;
  var dfd = new jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00207.controllerPath + '/Load',
    data: {
      'vclCd': vclCd,
      'cstmrCd': cstmrCd
    },
    success: function (data) {
      OC9L00207.setCar(data);
      dfd.resolve();
    },
    error: function (XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('車両情報の読み込みに失敗: ' + OC9L00207.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
};

/**
 * 車両情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00207.commit = function () {
  var dfd = new jQuery.Deferred();
  if (OC9L00207.changed) {
    var data = OC9L00207.getCar();
    var result = $.ajax({
      type: 'POST',
      url: OC9L00207.controllerPath + '/Commit',
      contentType: 'application/json',
      data: JSON.stringify(data),
      success: function (msg) {
        if (msg.substr(0, 3) == 'OK:') {
          OC9L00207.vclCd = msg.substr(3);
          dfd.resolve();
        } else {
          console.error(msg);
          dfd.reject('車両情報の保存に失敗: ' + msg);
        }
      },
      error: function (XMLHttpRequest, textStatus, errorThrown) {
        console.error(XMLHttpRequest);
        dfd.reject('車両情報の保存に失敗: ' + OC9L00207.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      }
    });
  } else {
    dfd.resolve();
  }
  return dfd.promise();
};

/**
 * 車両情報を画面に設定します。
 * @param {Object} data - 車両情報
 */
OC9L00207.setCar = function (data) {

  var readOnly = false;

  if (data != null) {
    // 車両情報を画面に設定する
    $('#common-details-rikusi').val(data.rikusiMei);
    $('#common-details-syasyu').val(data.syasyuKubun);
    $('#common-details-gyotai').val(data.syasyuKubunDisplay);
    $('#common-details-seiri').val(data.seiriNo);
    $('#common-details-syamei').val(data.syamei);
    $('#common-details-color').val(data.color);
    $('#common-details-frt').val(OC9L00207.getWarekiDateString(data.tourokuYMD));

    OC9L00207.rikusiCd = data.rikusiCd;
    OC9L00207.gyoutaiCd = data.gyoutaiCd;
    OC9L00207.tourokuYMD = data.tourokuYMD;
    OC9L00207.hanbaikaisyaCd = data.hanbaikaisyaCd;
    OC9L00207.hanbaitenpoCd = data.hanbaitenpoCd;
    OC9L00207.frameKatasiki = data.frameKatasiki;
    OC9L00207.frameNo = data.frameNo;
    OC9L00207.riyousyaCd = data.riyousyaCd;

    if (data.frameKatasiki != null && data.frameNo != null) {
      readOnly = true;
    }
  } else {
    // 車両情報を初期化する
    $('#common-details-rikusi').val("");
    $('#common-details-syasyu').val("");
    $('#common-details-gyotai').val("");
    $('#common-details-seiri').val("");
    $('#common-details-syamei').val("");
    $('#common-details-color').val("");
    $('#common-details-frt').val("");
  }

  // 車両情報の入力を制御する
  OC9L00207.setReadOnly(readOnly);
};

/**
 * 車両情報の入力を制御します。
 * @param {boolean} readOnly - true の場合は読み込み専用。false なら編集可能
 */
OC9L00207.setReadOnly = function (readOnly) {

  if (readOnly) {
    // 他システムからの車両情報とみなす(変更不可)
    $('#common-details-rikusi').addClass("details-disabled");
    $('#common-details-syasyu').addClass("details-disabled");
    $('#common-details-gyotai').addClass("details-disabled");
    $('#common-details-seiri').addClass("details-disabled");
    $('#common-details-syamei').addClass("details-disabled");
    $('#common-details-color').addClass("details-disabled");
    //$('#common-details-frt').addClass("details-disabled");    // 初度登録日は変更不可

    $('#common-details-rikusi').prop("disabled", true);
    $('#common-details-syasyu').prop("disabled", true);
    $('#common-details-gyotai').prop("disabled", true);
    $('#common-details-seiri').prop("disabled", true);
    $('#common-details-syamei').prop("disabled", true);
    $('#common-details-color').prop("disabled", true);

    $(".evo-pointer").prop("disabled", true);
  } else {
    // 変更可とみなす
    $('#common-details-rikusi').removeClass("details-disabled");
    $('#common-details-syasyu').removeClass("details-disabled");
    $('#common-details-gyotai').removeClass("details-disabled");
    $('#common-details-seiri').removeClass("details-disabled");
    $('#common-details-syamei').removeClass("details-disabled");
    $('#common-details-color').removeClass("details-disabled");
    //$('#common-details-frt').removeClass("details-disabled"); // 初度登録日は変更不可

    $('#common-details-rikusi').prop("disabled", false);
    $('#common-details-syasyu').prop("disabled", false);
    $('#common-details-gyotai').prop("disabled", false);
    $('#common-details-seiri').prop("disabled", false);
    $('#common-details-syamei').prop("disabled", false);
    $('#common-details-color').prop("disabled", false);

    $(".evo-pointer").prop("disabled", false);
  }
};

/**
 * 画面から車両情報を取得する
 * @return {Object} 車両情報オブジェクト
 */
OC9L00207.getCar = function () {

  var data = new Object();
  data.vclCd = OC9L00207.vclCd;
  data.cstmrCd = OC9L00207.cstmrCd;
  data.riyousyaCd = OC9L00207.riyousyaCd;
  data.kaisyaCd = OC9L00207.kaisyaCd;
  data.rikusiCd = OC9L00207.rikusiCd;
  data.rikusiMei = $('#common-details-rikusi').val();
  data.syasyuKubun = $('#common-details-syasyu').val();
  data.gyoutaiCd = OC9L00207.gyoutaiCd;
  data.syasyuKubunDisplay = $('#common-details-gyotai').val();
  data.seiriNo = $('#common-details-seiri').val();
  data.syamei = $('#common-details-syamei').val();
  data.color = $('#common-details-color').val();
  data.tourokuYMD = OC9L00207.tourokuYMD;
  data.hanbaikaisyaCd = OC9L00207.hanbaikaisyaCd;
  data.hanbaitenpoCd = OC9L00207.hanbaitenpoCd;
  data.frameKatasiki = OC9L00207.frameKatasiki;
  data.frameNo = OC9L00207.frameNo;

  return data;
};

/**
 * 車両情報の値を変更する
 */
OC9L00207.changeValue = function () {
  OC9L00207.changed = true;
};

/**
 * 日付を 元号○年○月○日 のフォーマットで取得する
 * @param {Date} date - 対象日付
 * @return {string} 元号○年○月○日 にフォーマットされた文字列
 */
OC9L00207.getWarekiDateString = function (str) {
  var wareki = "";
  if (str) {
    str = str.replace(/-/g, "/");
    var date = new Date(str);
      wareki = date.toLocaleDateString("ja-JP-u-ca-japanese",
      { era: "long", year: "numeric", month: "long", day: "numeric" });
    // IE11では取得した和暦が'月‎月'の3文字(中央に不明な空白文字)となる場合がある
    // ※文字コード '月'8206 '‎'24180 '月'8206
    wareki = wareki.replace("月‎月", "月");
  }
  return wareki;
};

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
OC9L00207.getAjaxErrorMessage = function (XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};

/**
  * OC9L00207から顧客ID、利用者IDを取得する。
  * @param {number} XMLHttpRequest - Httpリクエスト
  * @param {number} textStatus - エラーステータス
  * @return {string} エラーメッセージ
  */
OC9L00207.setCstmrCd = function (cstmrCds, riyousyaCds) {

  // 対象データの顧客ID
  OC9L00207.cstmrCd = cstmrCds;

  // 対象データの利用者ID
  OC9L00207.riyousyaCd = riyousyaCds;

};

$(function () {

  // 項目変更イベントを登録する
  $('#common-details-rikusi').change(function () {
    OC9L00207.changeValue();
  });
  $('#common-details-syasyu').change(function () {
    OC9L00207.changeValue();
  });
  $('#common-details-gyotai').change(function () {
    OC9L00207.changeValue();
  });
  $('#common-details-seiri').change(function () {
    OC9L00207.changeValue();
  });
  $('#common-details-syamei').change(function () {
    OC9L00207.changeValue();
  });
  $('#common-details-color').change(function () {
    OC9L00207.changeValue();
  });
});
