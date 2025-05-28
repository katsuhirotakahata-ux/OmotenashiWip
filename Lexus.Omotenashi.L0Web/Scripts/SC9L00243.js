/**
 * @fileoverview 来店詳細画面で利用するJavaScript
 */
SC9L00243 = function () {
}

$.ajaxSetup({
  cache: false, // こいつを追加
});

/////////////////////////////////////////////////////////////////////////
// 変数
/////////////////////////////////////////////////////////////////////////

/**
 * 来店詳細画面呼び出しパラメータ
 */
SC9L00243.rttId = 0;
SC9L00243.chipNo = 0;
SC9L00243.backUrl = '';
SC9L00243.modeM = '';
SC9L00243.modeD = '';
SC9L00243.modeG = '';
SC9L00243.modeT = '';
SC9L00243.modeR = '';
SC9L00243.modeC = '';

/**
 * その他退避変数
 */
// 予約ID
SC9L00243.yoyakuCd = 0;
// 顧客ID
SC9L00243.cstmrCd = 0;
// 車両ID
SC9L00243.vclCd = 0;
// 会社ID
SC9L00243.kaisyaCd = '';
// 店舗ID
SC9L00243.tenpoCd = '';

/**
 * 来店者紐付用呈茶実績
 */
SC9L00243.teicyaJsonObj = {};

/**
 * 来店詳細画面と他画面とのやり取りに使用するJSON
 */
SC9L00243.jsonObj = {};

/**
 * 来店詳細画面と他画面とのやり取りに使用するJSON(コピー)
 */
SC9L00243.copyJsonObj = {};

/**
 * 呈茶実績削除
 */
SC9L00243.teicyaDelFlg = '';

/**
 * 来店詳細画面を管理するコントローラへのパス
 */
SC9L00243.controllerPath = 'SC9L00243';
SC9L00243.teicyaControllerPath = 'OC9L00216';
SC9L00243.noPhotoPath = '/Image/Common/FaceNoImage.jpg';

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

        return action.call(this);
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
})(SC9L00243);


/**
 * ローディングアイコン表示
 */
SC9L00243.showLoading = function () {
  $('#divLoadingIcon').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L00243.hideLoading = function () {
  $('#divLoadingIcon').hide();
};

/**
 * ローディングアイコン表示
 */
SC9L00243.showLoadingRightInfo = function () {
  $('#rightInfoLoading').show();
};

/**
 * ローディングアイコン非表示
 */
SC9L00243.hideLoadingRightInfo = function () {
  $('#rightInfoLoading').hide();
};

/**
 * バイト数を取得
 */
SC9L00243.getByteCount = function (str) {
  let len = 0;
  for (let i = 0; i < str.length; i++) {
    (str[i].match(/[ -~]/)) ? len += 1 : len += 2;
  }
  return len;
}

/////////////////////////////////////////////////////////////////////////
// 初期表示
/////////////////////////////////////////////////////////////////////////
/**
 * データを一括で読み込みます。
 * @param {number} cstmrCd - 顧客ID
 * @param {number} vclCd - 車両ID
 * @param {number} yoyakuId - 予約ID
 * @param {number} rttCd - 来店通知ID
 * @param {string} modeG - ご用命動作モード（1: 参照、2: 編集）
 * @param {string} modeT - 申し送り作モード（1: 参照、2: 編集）
 * @param {string} modeR - 留意事項動作モード（1: 参照、2: 編集）
 */
SC9L00243.loadAll = function (cstmrCd, vclCd, yoyakuId, rttCd, modeG, modeT, modeR) {

  var action = function () {
    SC9L00243.showLoading();

    // 一括で読み込み
    SC9L00243.tryAjax({
      type: 'POST',
      url: SC9L00243.controllerPath + '/LoadAll',
      data: {
        'cstmrCd': cstmrCd,
        'vclCd': vclCd,
        'yoyakuId': yoyakuId,
        'rttCd': rttCd,
        'modeG': modeG,
        'modeT': modeT,
        'modeR': modeR
      },
      success: function (data) {
        // 全データの読み込みが完了
        OC9L00230.setData(data);

        // 呈茶も再描写(横幅)
        SC9L00243.reloadTeicya();

        /////////////////////////////////////////////////////////////////////////
        // オーバーレイイベント
        /////////////////////////////////////////////////////////////////////////
        // オーバーレイ押下
        $("#overlay").on("click", function () {

          // 特徴・行先登録
          if ($('#POPUP_SC9L00242').is(':visible')) {
            // 表示中の場合は閉じる
            SC9L00242.Hide();
          }

          // 呈茶実績登録
          if ($('#SC9L00243_Teicya_popup').is(':visible')) {
            // 表示中の場合は閉じる
            closePopup();
          }

          // オーバーレイ表示中の場合は非表示へ
          if ($('#overlay').is(':visible')) {
            $('#overlay').hide();
          }
        });
      },
      error: function (XMLHttpRequest, textStatus, errorThrown) {
        // エラーが発生
        console.error(XMLHttpRequest);
        alert('読込に失敗しました。');
      }
    }, SC9L00243.hideLoading);
  };

  var error = SC9L00243.hideLoading;

  SC9L00243.tryAction.call(this, action, error);
};

/**
 * 重要メモを読み込みます。
 * @param {number} cstmrCd - 顧客ID
 */
SC9L00243.loadZyuyoMemo = function (cstmrCd) {

  var action = function () {
    SC9L00243.showLoading();

    // 一括で読み込み
    SC9L00243.tryAjax({
      type: 'POST',
      url: SC9L00243.controllerPath + '/LoadZyuyoMemo',
      data: {
        'cstmrCd': cstmrCd
      },
      success: function (data) {
        // 全データの読み込みが完了
        OC9L00230.setZyuyoMemoData(data);

        /////////////////////////////////////////////////////////////////////////
        // オーバーレイイベント
        /////////////////////////////////////////////////////////////////////////
        // オーバーレイ押下
        $("#overlay").on("click", function () {

          // 特徴・行先登録
          if ($('#POPUP_SC9L00242').is(':visible')) {
            // 表示中の場合は閉じる
            SC9L00242.Hide();
          }

          // 呈茶実績登録
          if ($('#SC9L00243_Teicya_popup').is(':visible')) {
            // 表示中の場合は閉じる
            closePopup();
          }

          // オーバーレイ表示中の場合は非表示へ
          if ($('#overlay').is(':visible')) {
            $('#overlay').hide();
          }
        });
      },
      error: function (XMLHttpRequest, textStatus, errorThrown) {
        // エラーが発生
        console.error(XMLHttpRequest);
        alert('読込に失敗しました。');
      }
    }, SC9L00243.hideLoading);
  };

  var error = SC9L00243.hideLoading;

  SC9L00243.tryAction.call(this, action, error);
};

/////////////////////////////////////////////////////////////////////////
// 画面操作関連
/////////////////////////////////////////////////////////////////////////
/**
 * 目的編集呼び出し
 */
SC9L00243.callSC9L00228 = function () {

  var action = function () {
    // ロードアイコン表示
    SC9L00243.showLoading();

    // 予約登録ポップアップ表示
    SC9L00228.show(SC9L00243.cstmrCd, SC9L00243.vclCd, SC9L00243.yoyakuCd, SC9L00243.rttId, SC9L00243.chipNo,
      function () {
        SC9L00243.hideLoading();
        $('#overlay').show();
      },
      function () {
        SC9L00243.showLoadingRightInfo();
        $('#overlay').hide();
        // ヘッダー情報リロード
          SC9L00243.reloadHeader(SC9L00243.rttId, SC9L00243.cstmrCd);
        // 予約情報リロード
        SC9L00243.reloadReservation(SC9L00243.rttId);
        // ご用命、申送り、留意事項リロード
        SC9L00243.reloadRightInfo();
        // お好み情報リロード
        SC9L00243.reloadOkonomi(SC9L00243.cstmrCd);
      },
      function () {
        $('#overlay').hide();
        // ヘッダー情報リロード
          SC9L00243.reloadHeader(SC9L00243.rttId, SC9L00243.cstmrCd);
      });
  };

  var error = SC9L00243.hideLoading;

  SC9L00243.tryAction.call(this, action, error);
}

/**
 * 来店者編集呼び出し
 */
SC9L00243.callSC9L00242 = function () {

  // ロードアイコン表示
  SC9L00243.showLoading();

  // Jsonをセット
  SC9L00243.SetCustomerList(SC9L00243.jsonObj);

  // 現在のJSON情報をコピー
  SC9L00243.copyJsonObj = $.extend(true, {}, SC9L00243.jsonObj);

  // 特徴・行先登録ポップアップ表示
  SC9L00242.Show("2", SC9L00243.rttId,
    function () {
      SC9L00243.hideLoading();
      $('#overlay').show();
    },
    function () {
      $('#overlay').hide();
      // 更新後Json取得
      SC9L00243.jsonObj = SC9L00243.GetCustomerList();
      // 来店者情報リロード
      SC9L00243.reloadComsotore();
      // 呈茶情報マージ
      SC9L00243.mergeTeicya();
      // 呈茶情報リロード
      SC9L00243.reloadTeicya();
    },
    function () {
      $('#overlay').hide();
      // キャンセル時処理なし
    });
}

/**
 * 呈茶実績呼び出し
 */
SC9L00243.callOC9L00216 = function () {

  // ロードアイコン表示
  $('#overlay').show();

  var html = [];
  html.push('<div id = "SC9L00243_Teicya_popup" ');
  html.push('  style = "position: absolute;');
  html.push('           top:15%; left:24%;');
  html.push('           z-index:2000;"');
  html.push('  >');
  html.push('  <iframe id = "SC9L00243_Teicya_popupFrame"  ');
  html.push('         src = "' + SC9L00243.teicyaControllerPath + '?cdkaisya=' + SC9L00243.kaisyaCd + '&cdtenpo=' + SC9L00243.tenpoCd + '" ');
  html.push('       style = "height:780px;');
  html.push('                width: 1000px;');
  html.push('                top: 0; left: 0;');
  html.push('                border: 0; margin: 0; padding: 0; border-radius: 5px;');
  html.push('                overflow: hidden;"');
  html.push('  />');
  html.push('</div>');
  html.push('<div id="SC9L00243_Teicya_panel" class="L3-WaitPanel" style="z-index:1999"></div>');
  $('body').append(html.join(''));
}

/**
 * 呈茶実績マージ
 */
SC9L00243.mergeTeicya = function () {

  // 呈茶入力の反映
  for (var j in SC9L00243.jsonObj.KyakuList) {
    SC9L00243.jsonObj.KyakuList[j].DrinkNameList = [];
    for (var k in SC9L00243.copyJsonObj.KyakuList) {
      var drinkNameList = new Array(0);
      // ドリンクコードの組み合わせが同じ飲み物名称リストを設定する
      if (SC9L00243.jsonObj.KyakuList[j].DrinkCdList.join(',') == SC9L00243.copyJsonObj.KyakuList[k].DrinkCdList.join(',')) {
        drinkNameList.push(SC9L00243.copyJsonObj.KyakuList[k].DrinkNameList[0]);
        drinkNameList.push(SC9L00243.copyJsonObj.KyakuList[k].DrinkNameList[1]);
        SC9L00243.jsonObj.KyakuList[j].DrinkNameList = drinkNameList;
        break;
      }
    }
  }
}

/**
 * 呈茶実績終了処理
 */
closePopup = function () {
  $('#SC9L00243_Teicya_popup').fadeOut('fast');
  setTimeout(function () {
    $('#SC9L00243_Teicya_panel').remove("");
    $('#SC9L00243_Teicya_popup').remove("");
  }, 10);

  Common.traceLog("CommitTeicyaActual: " + SC9L00243.FormatCustomerInfo(SC9L00243.jsonObj));

  $('#overlay').hide();

  // 呈茶情報リロード
  SC9L00243.reloadTeicya();
}

/**
 * 来店者情報リロード（Json情報反映）
 */
SC9L00243.reloadComsotore = function () {

  // 消去
  $("#kaoListTr").empty();

  // タグ新規作成
  for (var i in SC9L00243.jsonObj.KyakuList) {

    var tag = "<td><div><img class='faceImg' id='" + SC9L00243.jsonObj.KyakuList[i].KaoTutiId
      + "' src='" + SC9L00243.jsonObj.KyakuList[i].KaoPath + "' onerror=\'this.src = \"" + SC9L00243.noPhotoPath + "\"' /></div>"
      + "<div>" + SC9L00243.jsonObj.KyakuList[i].ZokugaraMj + "</div></td>";

    $('#kaoListTr').append(tag);
  }
}

/**
 * ご用命、申し送り留意事項リロード
 */
SC9L00243.reloadRightInfo = function () {

  // 一括で読み込み
  $.ajax({
    type: 'POST',
    url: SC9L00243.controllerPath + '/LoadAll',
    data: {
      'cstmrCd': SC9L00243.cstmrCd,
      'vclCd': SC9L00243.vclCd,
      'yoyakuId': SC9L00243.yoyakuCd,
      'rttCd': SC9L00243.rttId,
      'modeG': SC9L00243.modeG,
      'modeT': SC9L00243.modeT,
      'modeR': SC9L00243.modeR
    },
    success: function (data) {
      // 全データの読み込みが完了
      OC9L00230.setData(data);
      SC9L00243.hideLoadingRightInfo();
    },
    error: function (XMLHttpRequest, textStatus, errorThrown) {
      // エラーが発生
      console.error(XMLHttpRequest);
      alert('読込に失敗しました。');
      SC9L00243.hideLoadingRightInfo();
      SC9L00243.hideLoading();
    }
  });
}

/**
 * 呈茶情報リロード（Json情報反映）
 */
SC9L00243.reloadTeicya = function () {

  // 消去
  $("#teicyaContent").empty();

  // タグ新規作成

  // ヘッダー
  var tag = "<tr><th class='teicha'>呈茶時刻</th>";
  var width = 196;
  var viewDeleteButton = false;
  for (var i in SC9L00243.jsonObj.KyakuList) {

    if (SC9L00243.jsonObj.KyakuList[i].ZokugaraKb == "0") {
      tag += "<th class='honnin'>" + SC9L00243.jsonObj.KyakuList[i].ZokugaraMj + "</th>";
      width += 130;
    } else {
      tag += "<th class='douhan01'>" + SC9L00243.jsonObj.KyakuList[i].ZokugaraMj + "</th>";
      width += 170;
    }
  }
  for (var i in SC9L00243.teicyaJsonObj) {
    // 削除可能フラグが立っており、まだ削除がされていない場合、削除ボタンの列を追加
    if (SC9L00243.teicyaJsonObj[i].fgDelete == "1" && SC9L00243.teicyaDelFlg == "") {
      tag += "<th class='delBtn'></th>";
      width += 50;
      viewDeleteButton = true;
      break;
    }
  }

  tag += "</tr>";
  $("#teicyaBox").width(width);

  // 今回呈茶
  var konkaiTag = "<tr><td>--:--</td>";
  var konkaiViewFlg = "0";
  for (var j in SC9L00243.jsonObj.KyakuList) {
    var className = '';
    if (SC9L00243.jsonObj.KyakuList[j].ZokugaraKb == "0") {
      className = 'honnin Ellipsis';
    } else {
      className = 'douhan01 Ellipsis';
    }
    if (SC9L00243.jsonObj.KyakuList[j].DrinkNameList == null) {
      konkaiTag += "<td>-</td>";
    } else {
      var drink = "";
      var cnt = 2;
      for (var i = 0; i < cnt; i++) {
        if (typeof (SC9L00243.jsonObj.KyakuList[j].DrinkNameList[i]) != "undefined"
          && SC9L00243.jsonObj.KyakuList[j].DrinkNameList[i] != "") {
          if (drink != "") {
            drink += "/";
          }
          drink += escapeHTML(SC9L00243.jsonObj.KyakuList[j].DrinkNameList[i]);
        }
      }
      if (drink == "") {
        drink = "-";
      } else {
        konkaiViewFlg = "1";
      }
      konkaiTag += "<td class='" + className + "'>" + drink + "</td>";
    }
  }
  if (viewDeleteButton) {
    konkaiTag += "<td class='delcol'></td>";
  }

  konkaiTag += "</tr>";

  if (konkaiViewFlg == "1") {
    tag += konkaiTag
  } else {
    if (SC9L00243.teicyaJsonObj.length == 1) {
      if (SC9L00243.teicyaJsonObj[0].dtTeicyaActual == ""
        || (viewDeleteButton == false && SC9L00243.teicyaJsonObj[0].fgDelete == "1")) {
        tag += konkaiTag
      }
    }
  }

  // 呈茶実績
  var output = false;
  for (var i in SC9L00243.teicyaJsonObj) {
    if (SC9L00243.teicyaJsonObj[i].dtTeicyaActual == "") {
      continue; // ここでやっていたことは今回呈茶で賄う
    }
    if (SC9L00243.teicyaJsonObj[i].fgDelete == "1" && SC9L00243.teicyaDelFlg == "1") {
      continue; // 削除されていた場合には、再表示しない
    }
    tag += "<tr><td>" + SC9L00243.teicyaJsonObj[i].dtTeicyaActual + "</td>";
    for (var j in SC9L00243.jsonObj.KyakuList) {
      for (var k in SC9L00243.teicyaJsonObj[i].teicyaInfo) {
        // 顧客IDが同じ人の飲み物を出力
        if (SC9L00243.jsonObj.KyakuList[j].KokyakuId == SC9L00243.teicyaJsonObj[i].teicyaInfo[k].cstmrId) {
          var className = '';
          if (SC9L00243.jsonObj.KyakuList[j].ZokugaraKb == "0") {
            className = 'honnin Ellipsis';
          } else {
            className = 'douhan01 Ellipsis';
          }
          if (SC9L00243.teicyaJsonObj[i].teicyaInfo[k].mjDrink2 != "") {
            tag += "<td class='" + className + "'>" + escapeHTML(SC9L00243.teicyaJsonObj[i].teicyaInfo[k].mjDrink) + "/" + escapeHTML(SC9L00243.teicyaJsonObj[i].teicyaInfo[k].mjDrink2) + "</td>";
          } else {
            tag += "<td class='" + className + "'>" + escapeHTML(SC9L00243.teicyaJsonObj[i].teicyaInfo[k].mjDrink) + "</td>";
          }
          output = true;
        }
      }
      if (output == false) {
        tag += "<td>-</td>";
      }
      output = false;
    }
    if (viewDeleteButton) {
      if (SC9L00243.teicyaJsonObj[i].fgDelete == "1") {
        tag += "<td class='delcol'><div class='closebtn'></div></td>";
      } else {
        tag += "<td class='delcol'></td>";
      }
    }
    tag += "</tr>";
  }
  $('#teicyaContent').append(tag);
}

/**
 * 呈茶情報削除
 */
SC9L00243.deleteTeicya = function (btnObj) {
  SC9L00243.teicyaDelFlg = '1';
  SC9L00243.reloadTeicya();
}

/**
 * 予約情報リロード
 */
SC9L00243.reloadReservation = function (cdRtt) {

  var hideLoading = function () {

    $("#LinkedListLoading").hide();
  };

  var action = function () {
    // ローディングアイコン
    $("#LinkedListLoading").show();

    var postParam = {
      cdRtt: cdRtt
    };

    SC9L00243.tryAjax({
      type: "POST",
      cache: false,
      url: SC9L00243.controllerPath + '/ReloadReservation',
      data: postParam,
      success: function (data) {
        $(".detailsbox-reservation").html(data);
      }
    }, hideLoading);
  };

  var error = hideLoading;

  SC9L00243.tryAction.call(this, action, error);
}

/**
 * ヘッダー情報リロード
 */
SC9L00243.reloadHeader = function (cdRtt, cstmrCd) {
  // ローディングアイコン
  // $("#LinkedListLoading").show();

  var postParam = {
      cdRtt: cdRtt,
      cstmrCd: cstmrCd
  };

  $.ajax({
    type: "POST",
    cache: false,
    url: SC9L00243.controllerPath + '/ReloadHeader',
    data: postParam,
    success: function (data) {
      $("#reservation-information").html(data);
      // $("#LinkedListLoading").hide();
    }
  });
}

/**
 * お好み情報リロード
 */
SC9L00243.reloadOkonomi = function (cstmrCd) {

  var postParam = {
    cstmrCd: cstmrCd
  };

  $.ajax({
    type: "POST",
    cache: false,
    url: SC9L00243.controllerPath + '/ReloadOkonomi',
    data: postParam,
    success: function (data) {
      // お好み表示
      $('#okonomiView').text(data.Okonomi);
      $('#okonomiEdit').val(data.Okonomi);
    }
  });
}

/**
 * 来店詳細情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
SC9L00243.commit = function () {

  var action = function () {
    SC9L00243.showLoading();

    var dfd = jQuery.Deferred();
    var data = {
      CdRtt: SC9L00243.rttId,
      ChipNo: SC9L00243.chipNo,
      ModeC: SC9L00243.modeC,
      CstmrCd: SC9L00243.cstmrCd,
      VclCd: SC9L00243.vclCd,
      Teicya: {
        Okonomi: $('#okonomiEdit').val(),
        TeicyaDelFlg: SC9L00243.teicyaDelFlg
      },
      Json: SC9L00243.jsonObj,
      GoyomeiList: OC9L00230.goyomeiList,
      TransferOfList: OC9L00230.transferOfList,
      CautionList: OC9L00230.cautionList
    };

    var result = SC9L00243.tryAjax({
      type: 'POST',
      url: SC9L00243.controllerPath + '/Commit',
      contentType: 'application/json',
      data: JSON.stringify(data),
      success: function (msg) {
        if (msg.ResultCode == 'OK' || msg.ResultCode == 'NOUPDATE') {
          dfd.resolve();
        } else {
          console.error(msg);
          dfd.reject(msg.Message, msg.ResultCode);
        }
      },
      error: function (XMLHttpRequest, textStatus, errorThrown) {
        console.error(XMLHttpRequest);
        dfd.reject(Common.getDispErrorMsg(2, '来店情報', ''), '');
      }
    }, SC9L00243.hideLoading);

    return dfd.promise();
  };

  var error = SC9L00243.hideLoading;

  return SC9L00243.tryAction.call(this, action, error);
}

$(function () {

  // 目的編集ボタン押下
  $(document).on("click", "#btnEditPurpose", function () {
    if (SC9L00243.modeM == "2") {
      SC9L00243.callSC9L00228();
    }
  });

  // 来店者編集ボタン押下
  $(document).on("click", "#btnEditComstore", function () {
    if (SC9L00243.modeD == "2") {
      SC9L00243.callSC9L00242();
    }
  });

  // 呈茶登録ボタン押下
  $(document).on("click", "#btnRegistTeicya", function () {
    if (SC9L00243.modeC == "2") {
      SC9L00243.callOC9L00216();
    }
  });

  // お好みボタン押下
  $(document).on("click", "#btnFavorite", function () {
    if ($('#okonomiView').css('display') == 'none') {
      $('#okonomiView').text($('#okonomiEdit').val());
      $('#okonomiView').css('display', '');
      $('#okonomiEdit').css('display', 'none');

      // 66バイト以上の場合は全表示ボタンを表示
      if (SC9L00243.getByteCount($('#okonomiView').text()) > 65) {
        $("#okonomiView").css("background-size", "614px 45px");
        $("#okonomiView").css("width", "614px");
        $("#okonomiEdit").css("width", "614px");
        $('#btnOkonomiShowAll').css('display', '');
      } else {
        $("#okonomiView").css("background-size", "707px 45px");
        $("#okonomiView").css("width", "707px");
        $("#okonomiEdit").css("width", "707px");
        $('#btnOkonomiShowAll').css('display', 'none');
      }
    } else {
      $('#okonomiView').css('display', 'none');
      $('#okonomiEdit').css('display', '');
      $('#okonomiEdit').focus();
      document.getElementById("okonomiEdit").value += '';
    }
  });

  // 全表示ボタン押下
  $(document).on("click", "#btnOkonomiShowAll", function () {
    $('.okonomi-popup-overlay').show();
    $('.okonomi-popup').show();
    $('.okonomi-popup-text').text($('#okonomiEdit').val());
  });

  // お好み全表示ポップアップを閉じる
  $(document).ready(function () {
    const $closeButton = $('#okonomi-popup-close');
    const $overlay = $('.okonomi-popup-overlay');
    const $popup = $('.okonomi-popup');

    function closePopup() {
      $overlay.hide();
      $popup.hide();
    }

    $closeButton.on('click', closePopup);
    $overlay.on('click', closePopup);
  });

  // キャンセルボタン押下
  $(document).on("click", "#btnCancel", function () {
    window.parent.SC9L00243.Cancel();
  });

  // 登録ボタン押下
  $(document).on("click", "#btnRegist", function () {

    var action = function () {

      SC9L00243.commit()
        .done(function () {
          // 全データの保存が完了
          window.parent.SC9L00243.Regist();
        })
        .fail(function (msg, code) {
          // エラーが発生
          alert(msg);
          SC9L00243.hideLoading();
          if (code == 'HAITA') {
            window.parent.SC9L00243.Cancel();
          }
        });
    };

    var error = SC9L00243.hideLoading;

    SC9L00243.tryAction.call(this, action, error);
  });

  // 呈茶実績削除ボタン押下
  $(document).on("click", ".closebtn", function () {
    SC9L00243.deleteTeicya($(this));
  });
});

// 来店通知に紐づく顧客リスト取得関数
SC9L00243.GetCustomerList = function () {
  return SC9L00243.jsonObj;
}

GetCustomerList = function () {
  return SC9L00243.jsonObj;
}

// 来店通知に紐づく顧客リスト設定関数
SC9L00243.SetCustomerList = function (obj) {
  SC9L00243.jsonObj = obj;
}

SetCustomerList = function (obj) {
  SC9L00243.jsonObj = obj;
}

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
SC9L00243.getAjaxErrorMessage = function (XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};

/*
 * 顧客情報のログ出力用整形
 */
SC9L00243.FormatCustomerInfo = function (customerInfo) {
  if (customerInfo == null) {
    return "CustomerInfo is Null";
  }

  var formatText = SC9L00243.formatString("{RttId:{0}, {", customerInfo.RttId);
  for (var i = 0; i < customerInfo.KyakuList.length; i++) {
    var ci = customerInfo.KyakuList[i];
    formatText += SC9L00243.formatString("[KokyakuId:{0}, KokyakuId:{1}, ZokugaraKb:{2}, DrinkCdList:{3}, TFuyoFlag:{4}] "
      , ci.KaoTutiId, ci.KokyakuId, ci.ZokugaraKb, ci.DrinkCdList, ci.TFuyoFlag);
  }
  formatText += "}";
  return formatText;
};

/**
 * 文字整形
 * @param {string} text - ベースとなる文字列
 */
SC9L00243.formatString = function (text) {
  // 可変長引数を順番に取り出す
  for (var i = 0; i < arguments.length; i++) {
    var arg = arguments[i];

    // 配列は内部を展開して表示
    if (Array.isArray(arg)) {
      var tmp = "['";
      for (var j = 0; j < arg.length; j++) {
        tmp += arg[j];
        if (j != arg.length - 1) {
          tmp += "', '";
        }
      }
      tmp += "']";
      arg = tmp;
    }

    // "{*}"部分(*: 数字)をi番目の引数で置換
    var pattern = new RegExp('\\{' + (i - 1) + '\\}', 'g');
    text = text.replace(pattern, arg);
  }
  return text;
};

// htmlエスケープ
function escapeHTML(val) {
  return $('<div>').text(val).html();
};