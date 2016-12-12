/**
 * @fileoverview 全体で共通で利用するJavaScript
 */

Common = function() {
};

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
    $(text).val(s);
    text.setSelectionRange(cp, cp);
  }
};
