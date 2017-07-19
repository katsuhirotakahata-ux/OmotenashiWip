/**
 * @fileoverview 情報共通部品 - 車両情報関連で利用するJavaScript
 */

OC9L00207 = function() {
};

/**
 * 車両情報を管理するコントローラへのパスを設定します。
 * @param {string} path - コントローラのパス
 */
OC9L00207.setControllerPath = function(path) {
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
 * 対象データの来店通知ID
 */
OC9L00207.rttCd = 0;

/**
 * 対象データの利用者ID
 */
OC9L00207.riyousyaCd = 0;

/**
 * 登録ＮＯ陸支コード
 */
OC9L00207.rikusiCd = '';

/**
 * 登録ＮＯ業態コード
 */
OC9L00207.gyoutaiCd = '';

/**
 * 初度登録年月日
 */
OC9L00207.tourokuYMD = '';

/**
 * 販売会社
 */
OC9L00207.hanbaikaisyaCd = '';

/**
 * 販売店舗コード
 */
OC9L00207.hanbaitenpoCd = '';

/**
 * フレーム型式
 */
OC9L00207.frameKatasiki = '';

/**
 * フレームＮＯ
 */
OC9L00207.frameNo = '';

/**
 * データ取得先区分
 */
OC9L00207.syutokuKb = '';

/**
 * 基幹のデータ取得先区分
 * @const {string}
 */
OC9L00207.SYUTOKU_KB_KIKAN = '1';


/**
 * 予約日
 */
OC9L00207.yoyakuDate = new Date();

/**
 * データが更新されたか管理するフラグ
 */
OC9L00207.changed = false;

/**
 * 車両情報を読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @param {number} rttCd - 来店通知ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00207.load = function(kaisyaCd, vclCd, cstmrCd, rttCd) {
  OC9L00207.kaisyaCd = kaisyaCd;
  OC9L00207.vclCd = vclCd;
  OC9L00207.cstmrCd = cstmrCd;
  OC9L00207.rttCd = rttCd;
  var dfd = new jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00207.controllerPath + '/Load',
    data: {
      'vclCd': vclCd,
      'cstmrCd': cstmrCd
    },
    success: function(data) {
      OC9L00207.setCar(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('車両情報の読み込みに失敗: ' + OC9L00207.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
};

/**
 * 車両情報を設定します。
 * @param {object} data - 車両情報
 * @param {string} kaisyaCd - 会社コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @param {number} rttCd - 来店通知ID
 */
OC9L00207.setData = function(data, kaisyaCd, vclCd, cstmrCd, rttCd) {
  OC9L00207.kaisyaCd = kaisyaCd;
  OC9L00207.vclCd = vclCd;
  OC9L00207.cstmrCd = cstmrCd;
  OC9L00207.rttCd = rttCd;

  OC9L00207.setCar(data);
};

/**
 * 車両情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00207.commit = function() {
  var dfd = new jQuery.Deferred();
  if (OC9L00207.changed) {
    var data = OC9L00207.getCar();
    var result = $.ajax({
      type: 'POST',
      url: OC9L00207.controllerPath + '/Commit',
      contentType: 'application/json',
      data: JSON.stringify(data),
      success: function(msg) {
        if (msg.substr(0, 3) == 'OK:') {
          OC9L00207.vclCd = msg.substr(3);
          dfd.resolve();
        } else {
          console.error(msg);
          dfd.reject('車両情報の保存に失敗: ' + msg);
        }
      },
      error: function(XMLHttpRequest, textStatus, errorThrown) {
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
OC9L00207.setCar = function(data) {

  var readOnly = false;

  if (data != null) {
    // 車両情報を画面に設定する
    $('#OC9L00207-rikusi').text(data.rikusiMei);
    $('#OC9L00207-rikusi-input').val(data.rikusiMei);
    $('#OC9L00207-syasyu').text(data.syasyuKubun);
    $('#OC9L00207-syasyu-input').val($.trim(data.syasyuKubun));
    $('#OC9L00207-gyotai').text(data.gyoutaiDisplay);
    $('#OC9L00207-gyotai-input').val($.trim(data.gyoutaiDisplay));
    $('#OC9L00207-seiri').text(data.seiriNo);
    $('#OC9L00207-seiri-input').val(data.seiriNo);
    $('#OC9L00207-syamei').text(data.syamei);
    $('#OC9L00207-syamei-input').val(data.syamei);
    $('#OC9L00207-color').text(data.color);
    $('#OC9L00207-color-input').val(data.color);
    $('#OC9L00207-frt').text(OC9L00207.getWarekiDateString(data.tourokuYMD));

    OC9L00207.rikusiCd = data.rikusiCd;
    OC9L00207.gyoutaiCd = data.gyoutaiCd;
    OC9L00207.tourokuYMD = data.tourokuYMD;
    OC9L00207.hanbaikaisyaCd = data.hanbaikaisyaCd;
    OC9L00207.hanbaitenpoCd = data.hanbaitenpoCd;
    OC9L00207.frameKatasiki = data.frameKatasiki;
    OC9L00207.frameNo = data.frameNo;
    OC9L00207.syutokuKb = data.syutokuKb;
    OC9L00207.riyousyaCd = data.riyousyaCd;

    readOnly = OC9L00207.isOtherSystemData(data);
    OC9L00207.changed = false;
  } else {
    // 車両情報を初期化する
    $('#OC9L00207-rikusi').text('');
    $('#OC9L00207-rikusi-input').val('');
    $('#OC9L00207-syasyu').text('');
    $('#OC9L00207-syasyu-input').val('');
    $('#OC9L00207-gyotai').text('');
    $('#OC9L00207-gyotai-input').val('');
    $('#OC9L00207-seiri').text('');
    $('#OC9L00207-seiri-input').val('');
    $('#OC9L00207-syamei').text('');
    $('#OC9L00207-syamei-input').val('');
    $('#OC9L00207-color').text('');
    $('#OC9L00207-color-input').val('');
    $('#OC9L00207-frt').text('');

    OC9L00207.changed = true;
  }

  // 車両情報の入力を制御する
  OC9L00207.setReadOnly(readOnly);
};

/**
 * 他システムからの車両情報であるか判定します。
 * @param {object} data - 車両情報
 * @return {boolean} 他システムからの車両情報なら true
 */
OC9L00207.isOtherSystemData = function(data) {
  if (data.syutokuKb == OC9L00207.SYUTOKU_KB_KIKAN) {
    return true;
  } else {
    return false;
  }
};

/**
 * 車両情報の入力を制御します。
 * @param {boolean} readOnly - true の場合は読み込み専用。false なら編集可能
 */
OC9L00207.setReadOnly = function(readOnly) {

  if (readOnly) {
    // 他システムからの車両情報とみなす(変更不可)
    $('#OC9L00207-rikusi').show();
    $('#OC9L00207-rikusi-input').hide();
    $('#OC9L00207-syasyu').show();
    $('#OC9L00207-syasyu-input').hide();
    $('#OC9L00207-gyotai').show();
    $('#OC9L00207-gyotai-input').hide();
    $('#OC9L00207-seiri').show();
    $('#OC9L00207-seiri-input').hide();
    $('#OC9L00207-syamei').show();
    $('#OC9L00207-syamei-input').hide();
    $('#OC9L00207-color').show();
    $('#OC9L00207-color-input').hide();
    $('.evo-pointer').hide();
  } else {
    // 変更可とみなす
    $('#OC9L00207-rikusi').hide();
    $('#OC9L00207-rikusi-input').show();
    $('#OC9L00207-syasyu').hide();
    $('#OC9L00207-syasyu-input').show();
    $('#OC9L00207-gyotai').hide();
    $('#OC9L00207-gyotai-input').show();
    $('#OC9L00207-seiri').hide();
    $('#OC9L00207-seiri-input').show();
    $('#OC9L00207-syamei').hide();
    $('#OC9L00207-syamei-input').show();
    $('#OC9L00207-color').hide();
    $('#OC9L00207-color-input').show();
    $('.evo-pointer').show();
  }

  if ($('#OC9L00207-frt').text()) {
    $('#OC9L00207-frt-row').show();
  } else {
    $('#OC9L00207-frt-row').hide();
  }
};

/**
 * 予約日を設定します。
 * @param {string} yoyaku - 予約日
 */
OC9L00207.setYoyakuDate = function(yoyaku) {
  if (yoyaku) {
    OC9L00207.yoyakuDate = new Date(yoyaku);
  }
};

/**
 * 画面から車両情報を取得する
 * @return {Object} 車両情報オブジェクト
 */
OC9L00207.getCar = function() {

  var data = new Object();
  data.vclCd = OC9L00207.vclCd;
  data.cstmrCd = OC9L00207.cstmrCd;
  data.rttCd = OC9L00207.rttCd;
  data.yoyakuDate = OC9L00207.getDateText(OC9L00207.yoyakuDate);
  data.riyousyaCd = OC9L00207.riyousyaCd;
  data.kaisyaCd = OC9L00207.kaisyaCd;
  data.rikusiCd = OC9L00207.rikusiCd;
  data.rikusiMei = $('#OC9L00207-rikusi-input').val();
  data.syasyuKubun = $('#OC9L00207-syasyu-input').val();
  data.gyoutaiCd = OC9L00207.gyoutaiCd;
  data.gyoutaiDisplay = $('#OC9L00207-gyotai-input').val();
  data.seiriNo = $('#OC9L00207-seiri-input').val();
  data.syamei = $('#OC9L00207-syamei-input').val();
  data.color = $('#OC9L00207-color-input').val();
  data.tourokuYMD = OC9L00207.tourokuYMD;
  data.hanbaikaisyaCd = OC9L00207.hanbaikaisyaCd;
  data.hanbaitenpoCd = OC9L00207.hanbaitenpoCd;
  data.frameKatasiki = OC9L00207.frameKatasiki;
  data.frameNo = OC9L00207.frameNo;
  data.syutokuKb = OC9L00207.syutokuKb;

  return data;
};

/**
 * 車両情報の値を変更する
 */
OC9L00207.changeValue = function() {
  OC9L00207.changed = true;
};

/**
 * 日付の文字列を取得します。
 * @param {Date} date - 対象日付
 * @return {string} yyyy/mm/dd にフォーマットされた文字列
 */
OC9L00207.getDateText = function(date) {
  return date.getFullYear() + '/' + ('0' + (date.getMonth() + 1)).slice(-2) + '/' + ('0' + date.getDate()).slice(-2);
};

/**
 * 日付を 元号○年○月○日 のフォーマットで取得する
 * @param {Date} str - 対象日付
 * @return {string} 元号○年○月○日 にフォーマットされた文字列
 */
OC9L00207.getWarekiDateString = function(str) {
  var wareki = '';
  if (str) {
    str = str.replace(/-/g, '/');
    var date = new Date(str);
    wareki = date.toLocaleDateString('ja-JP-u-ca-japanese',
    { era: 'long', year: 'numeric', month: 'long', day: 'numeric' });
    // IE11では取得した和暦が'月‎月'の3文字(中央に不明な空白文字)となる場合がある
    // ※文字コード '月'8206 '‎'24180 '月'8206
    wareki = wareki.replace('月‎月', '月');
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
OC9L00207.getAjaxErrorMessage = function(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};

/**
 * 顧客ID、利用者IDを設定する。
 * @param {number} cstmrCd - 顧客ID
 * @param {number} riyousyaCd - 利用者ID
 */
OC9L00207.setCstmrCd = function(cstmrCd, riyousyaCd) {
  // 対象データの顧客ID
  OC9L00207.cstmrCd = cstmrCd;
  // 対象データの利用者ID
  OC9L00207.riyousyaCd = riyousyaCd;
};

/**
 * 半角変換の制御フラグ
 */
OC9L00207.hankakuMode = true;

/**
 * 入力を半角に制御します。
 * @param {string} id - 制御対象のID
 * @param {number} maxLength - 最大文字数
 */
OC9L00207.setHankakuBox = function(id, maxLength) {
  var text = $('#' + id);

  // 日本語入力中は制御しない
  text.on('compositionstart', function() {
    OC9L00207.hankakuMode = false;
  });

  // 日本語入力確定で変換を行う
  text.on('compositionend', function() {
    OC9L00207.hankakuMode = true;
    OC9L00207.convertHankaku(this, maxLength);
  });

  // 日本語入力中でない文字入力で変換を行う
  text.on('keyup', function() {
    if (OC9L00207.hankakuMode) {
      OC9L00207.convertHankaku(this, maxLength);
    }
  });

  // フォーカス喪失時は必ず変換を行う
  text.on('blur', function() {
    OC9L00207.convertHankaku(this, maxLength);
  });
};

/**
 * 入力された文字列を半角に変換します。
 * @param {Object} text - 対象のテキストボックス
 * @param {number} maxLength - 最大文字数
 */
OC9L00207.convertHankaku = function(text, maxLength) {
  var s = $(text).val();

  // 全角を半角に変換
  s = s.replace(/[！-～]/g, function(s) {
    return String.fromCharCode(s.charCodeAt(0) - 0xFEE0);
  });

  if (s.length > maxLength) {
    s = s.substr(0, maxLength);
  }

  if ($(text).val() != s) {
    var cp = text.selectionStart;
    $(text).val(s);
    text.setSelectionRange(cp, cp);
  }
};

/**
 * 全角カナを半角カナに変換する際に利用する全角カナ定義
 */
OC9L00207.zenKana = 'アイウエオカキクケコサシスセソタチツテトナニヌネノハヒフヘホマミムメモヤユヨラリルレロワヲン' +
    'ァィゥェォャュョッーガギグゲゴザジズゼゾダヂヅデドバビブベボパピプペポヴ';

/**
 * 全角カナを半角カナに変換する際に利用する半角カナ定義
 */
OC9L00207.hanKana = new Array('ｱ', 'ｲ', 'ｳ', 'ｴ', 'ｵ', 'ｶ', 'ｷ', 'ｸ', 'ｹ', 'ｺ', 'ｻ', 'ｼ', 'ｽ', 'ｾ', 'ｿ',
    'ﾀ', 'ﾁ', 'ﾂ', 'ﾃ', 'ﾄ', 'ﾅ', 'ﾆ', 'ﾇ', 'ﾈ', 'ﾉ', 'ﾊ', 'ﾋ', 'ﾌ', 'ﾍ', 'ﾎ',
    'ﾏ', 'ﾐ', 'ﾑ', 'ﾒ', 'ﾓ', 'ﾔ', 'ﾕ', 'ﾖ', 'ﾗ', 'ﾘ', 'ﾙ', 'ﾚ', 'ﾛ', 'ﾜ', 'ｦ', 'ﾝ',
    'ｧ', 'ｨ', 'ｩ', 'ｪ', 'ｫ', 'ｬ', 'ｭ', 'ｮ', 'ｯ', 'ｰ',
    'ｶﾞ', 'ｷﾞ', 'ｸﾞ', 'ｹﾞ', 'ｺﾞ', 'ｻﾞ', 'ｼﾞ', 'ｽﾞ', 'ｾﾞ', 'ｿﾞ', 'ﾀﾞ', 'ﾁﾞ', 'ﾂﾞ', 'ﾃﾞ', 'ﾄﾞ',
    'ﾊﾞ', 'ﾋﾞ', 'ﾌﾞ', 'ﾍﾞ', 'ﾎﾞ', 'ﾊﾟ', 'ﾋﾟ', 'ﾌﾟ', 'ﾍﾟ', 'ﾎﾟ', 'ｳﾞ');

/**
 * 変更された登録ＮＯ業態コード(表示)を元に登録ＮＯ業態コードを更新します。
 */
OC9L00207.updateGyoutaiCd = function() {
  var s = $('#OC9L00207-gyotai-input').val();

  // 全角を半角に変換
  s = s.replace(/[！-～]/g, function(s) {
    return String.fromCharCode(s.charCodeAt(0) - 0xFEE0);
  });

  // ひらがなを全角カナに変換
  s = s.replace(/[\u3041-\u3096]/g, function(match) {
    return String.fromCharCode(match.charCodeAt(0) + 0x60);
  });

  // 全角カナを半角カナに変換
  var han = '';
  for (var i = 0; i < s.length; i++) {
    var c = s.charAt(i);
    var pos = OC9L00207.zenKana.indexOf(c, 0);
    if (pos == -1) {
      han += c;
    } else {
      han += OC9L00207.hanKana[pos];
    }
  }

  OC9L00207.gyoutaiCd = han;
};

$(function() {
  //　入力制御
  OC9L00207.setHankakuBox('OC9L00207-syasyu-input', 3);
  OC9L00207.setHankakuBox('OC9L00207-seiri-input', 4);

  // 項目変更イベントを登録する
  $('#OC9L00207-rikusi-input').change(function() {
    OC9L00207.changeValue();
  });
  $('#OC9L00207-syasyu-input').change(function() {
    OC9L00207.changeValue();
  });
  $('#OC9L00207-gyotai-input').change(function() {
    OC9L00207.changeValue();
    OC9L00207.updateGyoutaiCd();
  });
  $('#OC9L00207-seiri-input').change(function() {
    OC9L00207.changeValue();
  });
  $('#OC9L00207-syamei-input').change(function() {
    OC9L00207.changeValue();
  });
  $('#OC9L00207-color-input').change(function() {
    OC9L00207.changeValue();
  });
});
