SC9L09816 = function () {
};

/**
 * CONST定義
 */
SC9L09816.CONST = {

    // 処理結果コード
    RESULT_CODE: {
        SUCCESS: "0",
        INPUT_ERROR: "1001",
        SYSYEM_ERROR: "9999"
    },

    LOW:
        {
            HEIGHT:100
        },
    COLUMN:
        {
            PADDING:20
        }

};


/**
 * URL定義
 */
SC9L09816.URL = {
  MASTER_MAINT_MENU: "/SC9L09801"
};

/**
 * ACTION定義
 */
SC9L09816.ACTIONS = {
  LOAD: "Load",
  INPUT_CHECK: "InputCheck",
  REGISTRATION: "Registration"
};

/**
 * 日本語の入力中を示すフラグ
 */
SC9L09816.inputting = false;

/**
 * エラートラップ用の関数を定義する
 * @param {object} ns - 名前空間(namespace)
 */
(function (ns) {
  /**
   * エラートラップを行いつつ引数で指定されたアクションを実行します
   * @param {function} action - 実行したいアクション
   * @param {function} error - 例外発生時に行う処理
   * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
   */
  ns.tryAction = ns.tryAction || function (action, error, complete) {

    try {

      if (action) {

        action.call(this);
      }

    } catch (e) {

      console.log("tryAction Error: " + e.message, e);

      if (error) {

        error.call(this, e);
      }

    } finally {

      if (complete) {

        complete.call(this);
      }
    }
  };

  /**
   * エラートラップを行いつつ引数で指定されたアクションを実行する関数を作成します
   * @param {function} action - 実行したいアクション
   * @param {function} error - 例外発生時に行う処理
   * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
   */
  ns.createTryAction = ns.createTryAction || function (action, error, complete) {

    return function () {

      var args = arguments;

      ns.tryAction.call(this, function () { action.apply(this, args) }, error, complete)
    };
  };

  /**
   * エラートラップを行いつつ引数で指定されたパラメータでAjaxアクセスを実行します
   * @param {object} params - Ajaxのパラメータ
   * @param {function} finallyAction - 例外の発生有無にかかわらず最後に行う処理
   */
  ns.tryAjax = ns.tryAjax || function (params, finallyAction) {

    var innerSuccess = params.success;
    var innerError = params.error;
    var innerComplete = params.complete;

    if (params.success) {

      params.success = function () {

        var args = arguments;

        ns.tryAction.call(this, function () { innerSuccess.apply(this, args); });
      };
    }

    if (params.error) {

      params.error = function () {

        var args = arguments;

        ns.tryAction.call(this, function () { innerError.apply(this, args); });
      };
    }

    params.complete = function () {

      var args = arguments;

      ns.tryAction.call(this, function () {

        if (innerComplete) {

          innerComplete.apply(this, args);
        }

      }, null, finallyAction);
    };

    return $.ajax(params);
  };

  /** 
   * エラートラップを行いつつ引数で指定されたパラメータでAjaxによるPOSTアクセスを実行します 
   * @param {string} url - POST先URL 
   * @param {object} data - 送信データ 
   * @param {function} resultAction - サーバーからの応答に対する処理関数 
   * @param {string} dataType - サーバー応答のデータ種別 
   * @param {function} finallyAction - POSTアクセス後の処理完了後に行う後処理用関数 
   */
  ns.tryPost = ns.tryPost || function (url, data, resultAction, dataType, finallyAction) {

    var innerAction = resultAction;

    if (resultAction) {

      resultAction = function () {

        var args = arguments;

        ns.tryAction.call(this, function () { innerAction.apply(this, args); }, null, finallyAction);
      };

    } else {

      resultAction = finallyAction;
    }

    return $.post(url, data, resultAction, dataType);
  };
})(SC9L09816);

/**
 * 初期表示時
 */
SC9L09816.init = function () {

    SC9L09816.showLoading();

    var action = function () {
    SC9L09816.tryAjax({
        type: 'POST',
        url: SC9L09816.ACTIONS.LOAD,
        data: null,
        success: function (data) {

        if (data.ResultCode == SC9L09816.CONST.RESULT_CODE.SUCCESS) {
            // 来店目的(SMB)リスト設定
            SC9L09816.setRaitenMokutekiList(data);


            SC9L09816.omit();
        }
        }
    },
    SC9L09816.hideLoading);
    };

    var error = SC9L09816.hideLoading;

    SC9L09816.tryAction.call(this, action, error);

}

/**
 * 来店目的(SMB)情報リスト設定
 */
SC9L09816.setRaitenMokutekiList = function (data) {
    // 来店目的(SMB)情報リストを一括削除
    $('.SC9L09816-list-body').find('div').remove();

    // 来店目的(SMB)情報リスト作成
    for (var i = 0; i < data.SmbRaitenMokutekiList.length; i++) {
        var item = data.SmbRaitenMokutekiList[i];
        SC9L09816.addRaitenMokutekiListChip(item);
    }
}

/**
 * 来店目的(SMB)情報リスト行を作成
 */
SC9L09816.addRaitenMokutekiListChip = function (data) {

  var html = '';

    html += '<div class="SC9L09816-list-low">';
    html += '<div class="SC9L09816-list-column svcategory-cd omit">' + SC9L09816.escapeHTML(data.CdSvkategr) + '</div>';
    html += '<div class="SC9L09816-list-column svcategory-nm omit">' + SC9L09816.escapeHTML(data.MjKategrme) + '</div>';
    html += '<div class="SC9L09816-list-column smb-item-no omit">' + SC9L09816.escapeHTML(data.NoSyohin) + '</div>';
    html += '<div class="SC9L09816-list-column smb-item-name omit">' + SC9L09816.escapeHTML(data.KjSyohinm) + '</div>';
    html += '<div class="SC9L09816-list-column maintenance-cd omit">' + SC9L09816.escapeHTML(data.CdTeitensb) + '</div>';
    html += '<div class="SC9L09816-list-column duo-type omit">' + SC9L09816.escapeHTML(data.KbDuo) + '</div>';
    html += '<div class="SC9L09816-list-column maintenance-name omit">' + SC9L09816.escapeHTML(data.KjSeibimei) + '</div>';
    html += '<div class="SC9L09816-list-column pc-name"><input type="text" maxlength="16" class="inputTextMokuP limit-hirakanaalphabetnumber" name="mjmokup" value="' + SC9L09816.TruncateStringByte(SC9L09816.escapeHTML(data.MjMokuP),16) + '"></div>';
    html += '<div class="SC9L09816-list-column applewatch-name"><input type="text" maxlength="10"  class="inputTextMokuA limit-hirakanaalphabetnumber" name="mjmokua" value="' + SC9L09816.TruncateStringByte(SC9L09816.escapeHTML(data.MJMokuA), 10) + '"></div>';
    html += '</div>';

  $('.SC9L09816-list-body').append(html);
}


/**
 * キャンセルボタン押下時
 */
SC9L09816.cancel = function () {
  SC9L09816.showLoading();

  window.location.href = SC9L09816.URL.MASTER_MAINT_MENU;
}

/**
 * 登録処理
 */
SC9L09816.registration = function () {

    SC9L09816.showLoading();

    var postParam = {
        updateList: SC9L09816.createJson()
    };

    var action = function () {
        SC9L09816.tryAjax({
            type: 'POST',
            url: SC9L09816.ACTIONS.REGISTRATION,
            data: JSON.stringify(postParam),
            contentType: 'application/json',
            success: function (data) {
                if (data.ResultCode == SC9L09816.CONST.RESULT_CODE.SUCCESS)
                {
                    window.location.href = SC9L09816.URL.MASTER_MAINT_MENU;
                }
                else
                {
                alert(data.Message);
                SC9L09816.hideLoading();
                }
            }
        },
        null);
    };

    var error = SC9L09816.hideLoading;

    SC9L09816.tryAction.call(this, action, error);

}

/**
 * 登録処理用のJsonを作成
 */
SC9L09816.createJson = function () {

    var data = [];

        $(".SC9L09816-list-low").each(function (index, element) {
        data.push(SC9L09816.createLowInfoJson(element));
    });

    return data;
}

/**
 * チップのJsonオブジェクトを作成処理
 */
SC9L09816.createLowInfoJson = function (low) {

    var lowInfoJson = {
        MjKategrme: $(low).children(".svcategory-nm").text(),
        NoSyohin: $(low).children(".smb-item-no").text(),
        MjMokuP: $(low).find(".inputTextMokuP").val(),
        MJMokuA: $(low).find(".inputTextMokuA").val(),
        CdTeitensb: $(low).children(".maintenance-cd").text(),
        KbDuo: $(low).children(".duo-type").text()
    };

    return lowInfoJson;
}


/**
 * htmlエスケープ
 */
SC9L09816.escapeHTML = function (val) {

  if (val == null) {
    return "";
  }

  return $('<div>').text(val).html();
};

SC9L09816.inputLimit = function () {

      
    // ------------------------------------------------------------------------
    // 入力制限（漢字かなカナ英数字） limit-alphabetnumber
    // ------------------------------------------------------------------------

    /**
     * 入力制限（数値）の日本語入力開始
     */
    $(document).off('compositionstart', '.limit-hirakanaalphabetnumber');
    $(document).on('compositionstart', '.limit-hirakanaalphabetnumber', function () {
        SC9L09816.inputting = true;

    });

    /**
     * 入力制限（数値）の日本語入力確定
     */
    $(document).off('compositionend', '.limit-hirakanaalphabetnumber');
    $(document).on('compositionend', '.limit-hirakanaalphabetnumber', function () {
        SC9L09816.inputting = false;
        SC9L09816.convertHiraKataAlphabetNumber(this);
    });

    /**
     * 入力制限（数値）のキー入力
     */
    $(document).off('keyup', '.limit-hirakanaalphabetnumber');
    $(document).on('keyup', '.limit-hirakanaalphabetnumber', function () {
        if (!SC9L09816.inputting) {
            SC9L09816.convertHiraKataAlphabetNumber(this);
        }
    });

    /**
     * 入力制限（数値）のフォーカス喪失
     */
    $(document).off('blur', '.limit-hirakanaalphabetnumber');
    $(document).on('blur', '.limit-hirakanaalphabetnumber', function () {
        SC9L09816.convertHiraKataAlphabetNumber(this);
    });
    
}

/**
 * 入力された文字列を英数字に変換します。
 * @param {Object} text - 対象のテキストボックス
 */
SC9L09816.convertHiraKataAlphabetNumber = function (text) {
    var s = $(text).val();

    // 漢字かなカナ英数字以外・/_()を削除
    s = s.replace(/[^ぁ-んァ-ヶ｡-ﾟa-zA-Z0-9ａ-ｚＡ-Ｚ０-９)・/／_＿()（）\u4E00-\u9FFF]/g, '');

    if ($(text).val() != s) {
        var cp = text.selectionStart;
        $(text).val(s);
        text.setSelectionRange(cp, cp);
    }

    s = SC9L09816.TruncateStringByte(s, $(text).attr("maxlength"))
    $(text).val(s);
};

/**
 * 文字列を指定バイト数に変換します。
 */
SC9L09816.TruncateStringByte = function (value, maxByte) {

    var byte = Common.getBytes(value);

    if (maxByte === undefined || maxByte === null)
    {
        return value;
    }
    if(maxByte >= byte)
    {
        return value;
    }
    do {
        value = value.slice(0, -1);
        byte = Common.getBytes(value);
    } while (byte > maxByte)

    return value;
};





/**
 * Loading表示
 */
SC9L09816.showLoading = function () {
  $("#SC9L09816-Loading").show();
};

/**
 * Loading非表示
 */
SC9L09816.hideLoading = function () {
  $("#SC9L09816-Loading").hide();
};

$(function () {

    // 初期表示処理
    SC9L09816.init();

    // キャンセルボタン押下時
    $("#SC9L09816-cancel-button").on("click", function () {
    SC9L09816.cancel();
    });

    // 登録ボタン押下時
    $("#SC9L09816-regist-button").on("click", function () {
    SC9L09816.registration();
    });

    SC9L09816.inputLimit();

});



SC9L09816.omit = function () {

    $(document).ready(function () {
        $('.omit').each(function () {

            var $target = $(this);
            if ($target.height() > SC9L09816.CONST.LOW.HEIGHT) {
                var rest = "";

                // オリジナルの文章を取得
                var html = $target.html();

                // 対象の要素を、高さにautoを指定し非表示で複製する
                var $clone = $target.clone();
                $clone
                    .css({
                        display: 'none',
                    })
                    .width($target.width() + SC9L09816.CONST.COLUMN.PADDING)
                    .height('auto');

                // 目印クラスをつけて
                // DOMを追加
                $clone.addClass("omit-rest");
                $target.after($clone);
                var width = $target.width();
                // 指定した高さになるまで、1文字ずつ消去していく
                while ((html.length > 0) && ($clone.height() > SC9L09816.CONST.LOW.HEIGHT)) {
                    rest = html.substr(html.length - 1, 1) + rest;
                    html = html.substr(0, html.length - 1);
                    $clone.html(html + "..."); // 高さ更新
                }

                // 文章差し替え
                if (rest == "") {
                    $target.html(html);
                } else {
                    $target.html(html + '...');
                }
                // リサイズ用に次の要素に残りの文章を入れておく
                $clone.html(rest);
            }
        });
    });

    var timer = false;
    $(window).resize(function () {
        // タイマーによって、リサイズ単位毎に関数が実行され、重くなるのを防ぐ
        if (timer !== false) {
            clearTimeout(timer);
        }
        timer = setTimeout(function () {
            $('.omit').each(function () {

                var $target = $(this);
                var rest;
                // 以前にリサイズしたか(document.readyで必ず<p class="video-title-rest">
                // は存在するのでこの条件文はtrueを返すが、念のため)
                if ($target.next().hasClass("omit-rest")) {
                    // 省略していた文章を取得
                    rest = $target.next().html();
                    // 省略していた文章が空ではなかったとき、本文には３点リーダーが表示されて
                    // いるので、その３文字を削除
                    if (rest != "") {
                        $target.html($target.html().slice(0, -3)); // 末尾の...を削除
                    }
                    // これがないと永遠に<p class="video-title-rest">が増えていく
                    $target.next().remove();
                } else {
                    rest = "";
                }

                // オリジナルの文章を復元
                var html = $target.html() + rest;

                // 対象の要素を、高さにautoを指定し非表示で複製する
                // 方針としては、このクローン(オリジナルの文章を保持)を非表示でブラウザに配置させ、
                // クローンの文字消去と元のボックスとの高さ比較を行うことによって、
                // クローンが元のボックスと同様の高さになったときの文章で差し替える
                var $clone = $target.clone();
                $clone.html(html);
                $clone
                    .css({
                        display: 'none',
                    })
                    .width($target.width())
                    .height('auto');

                // 目印クラスをつけて
                // DOMを追加 (これにより高さを獲得)
                $clone.addClass("omit-rest");
                $target.after($clone);

                rest = "";
                // 指定した高さになるまで、1文字ずつ消去していくと同時に、
                // 文章が完全消去されないように rest に退避させておく
                while ((html.length > 0) && ($clone.height() > $target.height())) {
                    rest = html.substr(html.length - 1, 1) + rest;
                    html = html.substr(0, html.length - 1);
                    $clone.html(html + "..."); // 高さ更新
                }

                // 文章差し替え
                // rest が空っぽということは、三点リーダーを表示する必要がないということ
                if (rest == "") {
                    $target.html(html);
                } else {
                    $target.html(html + '...');
                }
                // 次のリサイズ用に次の要素に残りの文章を入れておく
                $clone.html(rest);
            });
        }, 200);
    });
}