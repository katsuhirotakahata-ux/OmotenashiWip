/**
 * @fileoverview 全体で共通で利用するJavaScript
 */

Common = function() {
};


/**
* 右メニュー禁止処理
**/
$(function () {
    $(document).on('contextmenu', function (e) {
        return false;
    });
});

/**

/**
 * 時刻入力用のテキストボックスを設定します。
 *
 * 数字、コロンのみ入力可能。
 * 全角数字、全角コロンは即座に半角に変換。
 *
 * フォーカス喪失時に HH:MM の形式に変換。
 * ・:が入力されていたなら:の前後で HH:MM の形式に変換
 * ・1～2文字入力されていたなら HH:00 の形式に変換
 * ・3文字入力されていたなら 0H:MM の形式に変換
 * ・4文字以上入力されていたなら先頭4文字を使って HH:MM の形式に変換
 *
 * @param {object} element 対象のjQueryのオブジェクト。例 $("#id1")。
 * @param {number} interval 一覧に表示する分単位（既定は15分）
 * @param {string} position 一覧の表示位置（既定は右）。jQuery UI position形式で指定
 */
Common.setTimebox = function(element, interval, position) {
  if (!interval || interval < 1) {
    interval = 15;
  }
  if (!position) {
    position = { my: "left top", at: "right top", collision: "fit" };
  }

  // 候補リストの表示設定
  var sources = [];
  for (var h = 0; h < 24; h++) {
    for (var m = 0; m < 60; m += interval) {
      sources.push(('0' + h).slice(-2) + ':' + ('0' + m).slice(-2));
    }
  }
  element.autocomplete({
    position: position,
    source: function(request, response) {
      var t = jQuery.grep(sources, function(a) {
        var term = request.term;
        if (term.length == 1 && term != ":") {
          term = "0" + term;
        }
        if (term.length <= 2 || term.indexOf(':') >= 0) {
          var patt = new RegExp("^" + term + "|^0" + term, "i");
        } else {
          term = term.substr(0, 2) + ":" + term.substr(2, term.length - 2);
          var patt = new RegExp("^" + term, "i");
        }
        return (a.match(patt));
      });
      response(t);
    }
  });

  // 日本語入力中は制御しない
  element.on('compositionstart', function() {
    Common.convertTimeMode = false;
  });

  // 日本語入力確定で入力変換を行う
  element.on('compositionend', function() {
    Common.convertTimeMode = true;
    Common.convertTime(this);
  });

  // 日本語入力中でない文字入力で入力変換を行う
  element.on('keyup', function() {
    if (Common.convertTimeMode) {
      Common.convertTime(this);
    }
  });

  // フォーカス喪失時に時刻を確定する
  element.on('blur', function() {
    Common.convertTime(this);
    Common.commitTime(this);
  });
};

/**
 * 時刻への変換制御フラグ
 */
Common.convertTimeMode = true;

/**
 * 入力された文字列を時刻用文字列に変換します。
 * @param {Object} text - 対象のテキストボックス
 */
Common.convertTime = function(text) {
  var s = $(text).val();

  // 全角数字、コロンを半角数字に変換
  s = s.replace(/[０-９：]/g, function(s) {
    return String.fromCharCode(s.charCodeAt(0) - 0xFEE0);
  });

  // 数字、コロン以外を削除
  s = s.replace(/[^0-9\:]/g, '');

  if ($(text).val() != s) {
    var cp = text.selectionStart;
    $(text).val(s);
    text.setSelectionRange(cp, cp);
  }
};

/**
 * 入力された文字列を時刻(HH:MM)に変換します。
 * @param {Object} text - 対象のテキストボックス
 */
Common.commitTime = function(text) {
  var s = $(text).val();
  if (s) {
    var items = s.split(':');
    if (items.length > 1) {
      s = ('00' + Math.min(items[0], 23)).slice(-2) + ':' +
        ('00' + Math.min(items[1], 59)).slice(-2);
    } else {
      if (s.length < 3) {
        s = ('00' + Math.min(s, 23)).slice(-2) + ':00';
      } else if (s.length == 3) {
        s = ('00' + Math.min(s.substr(0, 1), 23)).slice(-2) + ':' +
          ('00' + Math.min(s.substr(1, 2), 59)).slice(-2);
      } else {
        s = ('00' + Math.min(s.substr(0, 2), 23)).slice(-2) + ':' +
          ('00' + Math.min(s.substr(2, 2), 59)).slice(-2);
      }
    }
  }

  if ($(text).val() != s) {
    var cp = text.selectionStart;
    $(text).val(s).change();
    text.setSelectionRange(cp, cp);
  }
};

/**
 * 名前のカナ入力用のテキストボックスを設定します。
 *
 * 半角カナ、記号、スペースのみ入力可能。
 * 全角かな、全角カナは即座に半角カナに変換。
 *
 * @param {object} element 対象のjQueryのオブジェクト。例 $("#id1")。
 * @param {number} maxLength - 最大文字数
 */
Common.setKanabox = function(element, maxLength) {
  // 日本語入力中は制御しない
  element.on('compositionstart', function() {
    Common.convertKanaMode = false;
  });

  // 日本語入力確定で半角カナ変換を行う
  element.on('compositionend', function() {
    Common.convertKanaMode = true;
    Common.convertHankakuKana(this, maxLength);
  });

  // 日本語入力中でない文字入力で半角カナ変換を行う
  element.on('keyup', function() {
    if (Common.convertKanaMode) {
      Common.convertHankakuKana(this, maxLength);
    }
  });

  // フォーカス喪失時は必ず半角カナ変換を行う
  element.on('blur', function() {
    Common.convertHankakuKana(this, maxLength);
  });
};

/**
 * 半角カナ変換の制御フラグ
 */
Common.convertKanaMode = true;

/**
 * 全角カナを半角カナに変換する際に利用する全角カナ定義
 */
Common.zenKana = 'アイウエオカキクケコサシスセソタチツテトナニヌネノハヒフヘホマミムメモヤユヨラリルレロワヲン' +
    'ァィゥェォャュョッー―－‐ガギグゲゴザジズゼゾダヂヅデドバビブベボパピプペポヴ';

/**
 * 全角カナを半角カナに変換する際に利用する半角カナ定義
 */
Common.hanKana = new Array('ｱ', 'ｲ', 'ｳ', 'ｴ', 'ｵ', 'ｶ', 'ｷ', 'ｸ', 'ｹ', 'ｺ', 'ｻ', 'ｼ', 'ｽ', 'ｾ', 'ｿ',
    'ﾀ', 'ﾁ', 'ﾂ', 'ﾃ', 'ﾄ', 'ﾅ', 'ﾆ', 'ﾇ', 'ﾈ', 'ﾉ', 'ﾊ', 'ﾋ', 'ﾌ', 'ﾍ', 'ﾎ',
    'ﾏ', 'ﾐ', 'ﾑ', 'ﾒ', 'ﾓ', 'ﾔ', 'ﾕ', 'ﾖ', 'ﾗ', 'ﾘ', 'ﾙ', 'ﾚ', 'ﾛ', 'ﾜ', 'ｦ', 'ﾝ',
    'ｧ', 'ｨ', 'ｩ', 'ｪ', 'ｫ', 'ｬ', 'ｭ', 'ｮ', 'ｯ', 'ｰ', 'ｰ', 'ｰ', 'ｰ',
    'ｶﾞ', 'ｷﾞ', 'ｸﾞ', 'ｹﾞ', 'ｺﾞ', 'ｻﾞ', 'ｼﾞ', 'ｽﾞ', 'ｾﾞ', 'ｿﾞ', 'ﾀﾞ', 'ﾁﾞ', 'ﾂﾞ', 'ﾃﾞ', 'ﾄﾞ',
    'ﾊﾞ', 'ﾋﾞ', 'ﾌﾞ', 'ﾍﾞ', 'ﾎﾞ', 'ﾊﾟ', 'ﾋﾟ', 'ﾌﾟ', 'ﾍﾟ', 'ﾎﾟ', 'ｳﾞ');

/**
 * CSV出力時のパスワード許容文字(使用画面：来店予定リスト、来店目的グラフ)
 */
Common.allowableCharacter = "23456789abcdefghijkmnprstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ";

/**
 * CSV出力時のパスワードの桁数
 */
Common.passwordLength = 8;

/**
 * 入力された文字列を半角カナに変換します。
 * @param {Object} text - 対象のテキストボックス
 * @param {number} maxLength - 最大文字数
 */
Common.convertHankakuKana = function(text, maxLength) {
  var s = $(text).val();

  // 全角記号を半角記号に変換
  s = s.replace(/[！-～]/g, function(match) {
    return String.fromCharCode(match.charCodeAt(0) - 0xFEE0);
  });
  s = s.replace(/”/g, "\"")
    .replace(/’/g, "'")
    .replace(/‘/g, "`")
    .replace(/￥/g, "\\")
    .replace(/　/g, " ")
    .replace(/〜/g, "~");

  // ひらがなを全角カナに変換
  s = s.replace(/[\u3041-\u3096]/g, function(match) {
    return String.fromCharCode(match.charCodeAt(0) + 0x60);
  });

  // 全角カナを半角カナに変換
  var han = '';
  var plus = 0;
  for (var i = 0; i < s.length; i++) {
    var c = s.charAt(i);
    var pos = Common.zenKana.indexOf(c, 0);
    if (pos == -1) {
      han += c;
    } else {
      han += Common.hanKana[pos];
      plus += Common.hanKana[pos].length - 1;
    }
  }

  // 半角カナ・記号以外を削除
  han = han.replace(/[^ｱ-ﾝﾞﾟｦｧ-ｫｬ-ｮｯｰ\u0020-\u002f\u003a-\u0040\u005b-\u0060\u007b-\u007f]/g, '');

  if (han.length > maxLength) {
    han = han.substr(0, maxLength);
  }

  if ($(text).val() != han) {
    var cp = text.selectionStart + plus;
    $(text).val(han).change();
    text.setSelectionRange(cp, cp);
  }
};

// サーバのログファイルにトレースログを出力する。
Common.traceLog = function (message) {
    _writeLog(0, message);
};

// サーバのログファイルに情報ログを出力する。
Common.infoLog = function (message) {
    _writeLog(1, message);
};

// サーバのログファイルにエラーログを出力する。
Common.errorLog = function (message) {
    _writeLog(2, message);
};

// サーバのログファイルに警告ログを出力する。
Common.warnLog = function (message) {
    _writeLog(3, message);
};

// ログ出力用のプライベート関数。
// traceLog(), infoLog(), errorLog() 以外から呼んではいけない。
function _writeLog(level, message) {
    var urlPath = location.pathname;
    var regex = new RegExp("^(/L\\d/)");
    var matched = regex.exec(urlPath);
    var prefix = "/";
    if (matched != null) {
        prefix = matched[1];
    }
    var postPath = prefix + "Common/WriteClientLog";

    $.ajax({
        type: "POST",
        url: postPath,
        data: {
            "level": level,
            "message": message
        }
    });
}

//登録失敗用エラーメッセージ
Common.InsertErrorMsg = "の登録が失敗しました。システム管理会社にお問い合せ下さい。";
//更新失敗用エラーメッセージ
Common.UpdateErrorMsg = "の更新が失敗しました。システム管理会社にお問い合せ下さい。";
//削除失敗用エラーメッセージ
Common.DeleteErrorMsg = "の削除が失敗しました。システム管理会社にお問い合せ下さい。";

//画面に表示するエラーメッセージを取得する
//メッセージ区分 division　1:登録、2:更新、3:削除
//パラメータ１：機能名等
//パラメータ2：機能ID等原因調査に必要な情報
Common.getDispErrorMsg = function (division, para1, para2) {

    var retMsg = para1;

    //登録
    if (division == 1) {
        retMsg += Common.InsertErrorMsg;
    }
        //更新
    else if (division == 2) {
        retMsg += Common.UpdateErrorMsg;
    }
        //削除
    else {
        retMsg += Common.DeleteErrorMsg;
    }

    retMsg += " " + para2;

    return retMsg;
};

/**
 * 文字のバイト数を取得する
 * @see http://javascript.dohow.jp/tips/form/countbyte.shtml
 * @param {string} strSrc パラメータをプロパティとして定義したオブジェクト
 */
Common.getBytes = function (strSrc) {

    //for (var i = 0; i < str.length; i++) {
    //    var chr = str.charCodeAt(i);
    //    if ((chr >= 0x00 && chr < 0x81) ||
    //       (chr === 0xf8f0) ||
    //       (chr >= 0xff61 && chr < 0xffa0) ||
    //       (chr >= 0xf8f1 && chr < 0xf8f4)) {
    //        //半角文字の場合は1を加算
    //        len += 1;
    //    } else {
    //        //それ以外の文字の場合は2を加算
    //        len += 2;
    //    }
    //}
    var len = strSrc.length;
    var i, cd, blen = 0;

    for (i = 0; i < len; i++) {
        blen += 2;
        cd = strSrc.charCodeAt(i);
        if (0x20 <= cd && cd <= 0x7e) {
            blen--;
        }
        if (0xff61 <= cd && cd <= 0xff9f) {
            blen--;
        }
    }
    return blen;
};


/**
* 文字列の最大文字数入力チェック
* @param {string} str    チェック対象の文字列
* @param {string} maxLen 最大文字数
* @return 置き換えた文字列
*/
Common.maxLengthCheck = function (str, maxLen) {
    var w = 0;
    var tempCount = 0;
    for (var i = 0; i < str.value.length; i++) {
        var c = str.value.charCodeAt(i);
        if ((c >= 0x0001 && c <= 0x007e) || (0xff60 <= c && c <= 0xff9f)) {
            w++;
        }
        else {
            w += 2;
        }
        if (w > maxLen) {
            str.value = str.value.substr(0, i);
            break;
        }
    }
}

/**
 * CSV出力時のパスワード生成
 * @returns 8桁パスワード
 */
Common.createPassword = function () {
    let password = '';
    for (let i = 0; i < Common.passwordLength; i++) {
        password += Common.allowableCharacter.charAt(Math.floor(Math.random() * Common.allowableCharacter.length));
    }
    return password;
}