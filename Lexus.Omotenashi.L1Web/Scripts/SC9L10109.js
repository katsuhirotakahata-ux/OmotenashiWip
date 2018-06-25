SC9L10109 = function () {
};


SC9L10109.controllerPath = '/SC9L10109';
SC9L10109.daisyaImg = '/Image/infoIconDaisya_m.png';

SC9L10109.kaisyaCd = '';
SC9L10109.tenpoCd = '';
SC9L10109.reservationList = new Array();
SC9L10109.statusFilter = new Array();
SC9L10109.mokutekiFilter = new Array();
SC9L10109.katudoFilter = new Array();
SC9L10109.tantoFilter = new Array();
SC9L10109.serviceFilter = new Array();
SC9L10109.KbWashManage = '';

SC9L10109.kensakuFlag = 0;
SC9L10109.Flag = 0;
SC9L10109.noShowInterval = 0;
SC9L10109.noShowIntervalUnit = 60000;
SC9L10109.storageKeyShownReservationId = 'SC9L10109.storageKeyShownReservationId';
SC9L10109.prefixReservationId = 'RID_';

/**
 * 画面更新を実施する通知IDのリスト
 */
SC9L10109.UpdateTutiId = ['1000', '1100', '1200', '1300'];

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
})(SC9L10109);

SC9L10109.load = function (date, isPushReload) {

  var hideLoading = function () {
    SC9L10109.isPushReload = false;
    SC9L10109.isOperation = false;

    $('#divLoadingIcon').hide();
  };

  var action = function () {

    if (!isPushReload) {
      $('#divLoadingIcon').show();
    }

    SC9L10109.tryAjax({
      type: 'POST',
      url: SC9L10109.controllerPath + '/Load',
      data: {
        'date': date,
        'displayMode': "1",
        'searchFlag': "2",
        'searchText': "",
      },
      success: function (data) {
        SC9L10109.kaisyaCd = data.CdKaisya;
        SC9L10109.tenpoCd = data.CdTenpo;
        SC9L10109.KbWashManage = data.KbWashManage;
        SC9L10109.setReservationList(data);
        SC9L10109.reservationList = data.reservationList;
        SC9L10109.setFilter(data);
        SC9L10109.statusFilter = data.statusFilter;
        SC9L10109.mokutekiFilter = data.mokutekiFilter;
        SC9L10109.katudoFilter = data.katudoFilter;
        SC9L10109.tantoFilter = data.tantoFilter;
        SC9L10109.serviceFilter = data.serviceFilter;
        if (data.KbService == '0') {
          $('[id=main] option[value=5]').remove();
        }
        SC9L10109.noShowInterval = data.noShowInterval;
        SC9L10109.checkReservationTimeover(SC9L10109.noShowInterval);
      },
      error: function (XMLHttpRequest, textStatus, errorThrown) {
        console.error(XMLHttpRequest);
        console.error('来店予定リストの読み込みに失敗: ' + SC9L10109.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      }
    },
    hideLoading);
  };

  var error = hideLoading;

  SC9L10109.tryAction.call(this, action, error);
};

/**
 * 来店予定チップの内容を更新します
 */
SC9L10109.setReservationList = function (data) {
  $('#chip-list').find('div').remove();

  ///////////////////////////////////////////////////////////////////
  // アンドン情報表示
  ///////////////////////////////////////////////////////////////////
  $('#yotei-num').text(data.totalReservation);
  $('#sensya-num').text(data.totalSensya);
  if (data.totalSensya >= 100) {
    $('#sensya-num').addClass('schedule-threeDigit-numbar');
  } else {
    $('#sensya-num').removeClass('schedule-threeDigit-numbar');
  }
  $('#sabis-num').text(data.totalService);
  if (data.totalService >= 100) {
    $('#sabis-num').addClass('schedule-threeDigit-numbar');
  } else {
    $('#sabis-num').removeClass('schedule-threeDigit-numbar');
  }
  $('#syodan-num').text(data.totalSyoudan);
  if (data.totalSyoudan >= 100) {
    $('#syodan-num').addClass('schedule-threeDigit-numbar');
  } else {
    $('#syodan-num').removeClass('schedule-threeDigit-numbar');
  }
  $('#sonota-num').text(data.totalSonota);
  if (data.totalSonota >= 100) {
    $('#sonota-num').addClass('schedule-threeDigit-numbar');
  } else {
    $('#sonota-num').removeClass('schedule-threeDigit-numbar');
  }

  // 洗車機能有効/無効
  if (SC9L10109.KbWashManage == "1") {
    // 洗車機能が有効の場合、アンドン「洗車」を表示
    $('#sensya-num-name').css('display', 'block');
    $('#sensya-num').css('display', 'block');
  }
  else {
    // 洗車機能が無効の場合、アンドン「洗車」を非表示
    $('#sensya-num-name').css('display', 'none');
    $('#sensya-num').css('display', 'none');
  }

  ///////////////////////////////////////////////////////////////////
  // チップリスト表示
  ///////////////////////////////////////////////////////////////////
  var today = new Date();
  var todayStr = today.getFullYear() + '/' + ('0' + (today.getMonth() + 1)).substr(-2) + '/' + ('0' + today.getDate()).substr(-2);
  var todayFlag = $('#SC9L10109-datepicker').val() == todayStr;
  var rearArray = new Array();
  for (var i = 0; i < data.reservationList.length; i++) {
    var item = data.reservationList[i];
    var chip = $('<div id="' + item.CdYoyaku + '" class="reservation-chip" data-cdyoyakus="' + item.CdYoyakus + '"></div>');
    if (item.CdStatus == '01') {
      chip.addClass('schedule-chip');
      $('#chip-list').append(chip);
    } else {
      chip.addClass('already-chip');
      rearArray.push(chip);
    }

    // 削除の場合
    if (item.CdStatus == '04') {
      chip.addClass('delete-chip');
    }

    var chipMain = new $('<div></div>');

    // 時刻情報
    var yoteiTime = '';
    if (item.TmYotei == '0000') {
      yoteiTime = '--:--';
    } else {
      yoteiTime = item.TmYotei.substr(0, 2) + ':' + item.TmYotei.substr(-2);
    }

    chipMain.append('<div class="chip-date"><div class="chip-time">' + yoteiTime + '</div></div>');

    // 顧客情報
    var okyaku = '<div class="chip-okyakusama"><div class="chip-okyakusama-name">';
    if (item.CdNyusyukko && item.NoDnoseiri && (item.CdNyusyukko.substr(0, 1) == "1" || item.CdNyusyukko.substr(0, 1) == "2")) {
      if (item.MeigiKjOkyakum != item.SiyosyaKjOkyakum ||
        item.MeigiKnOkyakuse != item.SiyosyaKnOkyakuse ||
        item.MeigiKnOkyakume != item.SiyosyaKnOkyakume) {

        okyaku += SC9L10109.getCstNameElement('chip-meiginin-name', item.MeigiKjOkyakum, item.SiyosyaKjOkyakum, "", "", false);
      }
      else {
        okyaku += SC9L10109.getCstNameElement('chip-meiginin-name', item.MeigiKjOkyakum, "", item.MeigiKnOkyakuse, item.MeigiKnOkyakume, true);
      }

      var daisyaType = "";
      if (item.CdNyusyukko.substr(0, 1) == "1") {
        daisyaType = "代車あり";
      } else {
        daisyaType = "代車来店";
      }
      okyaku += '<div class="chip-meiginin-name-side">';
      okyaku += '<div class="chip-daisya"><img src="' + SC9L10109.daisyaImg + '" alt="代車" style="width: 35px;"><div class="chip-daisya-type">' + daisyaType + '</div></div>';
      okyaku += '<div class="chip-daisya-info">';
      okyaku += '<div class="chip-daisya-model">' + (item.MjDaisyame || '') + '</div>';
      okyaku += '<div class="chip-daisya-number01">' + (item.KjDrikusim || '') + ' ' + (item.KbDnosyasyu || '') + ' ' + ($.trim(item.CdDnogyotaid) || '') + '</div>';
      okyaku += '<div class="chip-daisya-number02">' + (item.NoDnoseiri || '') + '</div>';
      okyaku += '</div></div>';
    } else if (item.MeigiKjOkyakum != item.SiyosyaKjOkyakum ||
        item.MeigiKnOkyakuse != item.SiyosyaKnOkyakuse ||
        item.MeigiKnOkyakume != item.SiyosyaKnOkyakume) {
      okyaku += SC9L10109.getCstNameElement('chip-meiginin-name-full', item.MeigiKjOkyakum, item.SiyosyaKjOkyakum);
    } else {
      if (item.MeigiKjOkyakum != item.SiyosyaKjOkyakum ||
        item.MeigiKnOkyakuse != item.SiyosyaKnOkyakuse ||
        item.MeigiKnOkyakume != item.SiyosyaKnOkyakume) {

        okyaku += SC9L10109.getCstNameElement('chip-meiginin-name-full', item.MeigiKjOkyakum, item.SiyosyaKjOkyakum, "", "", false);
      }
      else {
        okyaku += SC9L10109.getCstNameElement('chip-meiginin-name-full', item.MeigiKjOkyakum, "", item.MeigiKnOkyakuse, item.MeigiKnOkyakume, true);
      }
    }


    okyaku += '</div><div class="chip-okyakusama-numberPlate">';
    // 顧客情報予備区分
    okyaku += '<div class="chip-car-position">' + (item.KjKyayobi1 || '') + ' ' + (item.KjKyayobi2 || '') + '</div>';
    // 担当SC, TS
    if (data.KbService == '1' && item.KjMeka) {
      okyaku += '<div class="chip-car-number" style="width:95px;">';
      if (item.KjTantoOrTenpo) {
        okyaku += item.KjTantoOrTenpo;
      }
      okyaku += '</div><div class="chip-car-number1">';
      okyaku += item.KjMeka + 'TS';
    } else {
      okyaku += '<div class="chip-car-number" style="width:190px;">';
      if (item.KjTantoOrTenpo) {
        okyaku += item.KjTantoOrTenpo;
      }
    }

    okyaku += '</div></div></div>';
    chipMain.append(okyaku);

    // ご用命情報
    if (item.MjGyme) {
      var gymeRep = item.MjGyme.replace(/,/g, "\/");
      var gyme = '<div class="chip-gyme">' + escapeHTML(gymeRep.replace(/&#44;/g, "\,") || '') + '</div>';
      chipMain.append(gyme);
    }

    // 車両情報
    var car = '<div class="chip-carinfo"><div class="chip-carinfo-model-box">';
    car += '<div class="chip-carinfo-model">' + (item.MjSyamei || '') + '</div>';
    if (item.KjColor) {
      car += '<div class="chip-carinfo-color">（' + item.KjColor + '）</div>';
    } else {
      car += '<div class="chip-carinfo-color"></div>';
    }
    car += '</div><div class="chip-carinfo-number-box">';
    car += '<div class="chip-carinfo-number01">' + (item.KjRikusim || '') + ' ' + (item.KbNosyasyu || '') + ' ' + ($.trim(item.CdNogyotaid) || '') + '</div>';
    car += '<div class="chip-carinfo-number02">' + (item.NoNoseiri || '') + '</div>';
    car += '</div></div>';
    chipMain.append(car);

    // 来店目的情報
    var mokuteki = '<div class="chip-content"><div class="chip-work">';
    mokuteki += '<div class="chip-work-state">' + (item.MjMokup || '') + '</div>';
    mokuteki += '<div class="chip-work-state-side">' + SC9L10109.getNyusyukko(item.MjNyusyukko) + '</div>';
    mokuteki += '</div><div class="chip-loaner">';
    if (item.DdHkyotei) {
      mokuteki += '引渡予定：<span>' + SC9L10109.getHikiwatashiDateTime(item.DdHkyotei, item.TmHkyotei) + '</span>';
    }
    mokuteki += '</div></div>';
    chipMain.append(mokuteki);

    chip.append(chipMain);
  }
  $('#chip-list').append(rearArray);

  // お客様名のフォント調整
  $(".chip-meiginin-name-full").find(".chip-shimei-name").each(function () {
    var params = {};
    var maxlength = 24;

    if ($(this).parents(".chip-shimei").find(".chip-shimei-title").length == 0) {
      params.minimum = 370;
      params.maximum = 370;
      $(this).css("max-width", "370px");
    }
    else {
      params.minimum = 330;
      params.maximum = 330;
    }
    params.minFont = 16;
    params.maxFont = 35;

    if ($(this).text().length <= maxlength) {
      params.fontRatio = $(this).text().length + 1;
      $(this).css('line-height', '35px');
    }
    else {
      params.fontRatio = maxlength;
      $(this).css('line-height', '17px');
    };

    $(this).flowtype(params);
  });

  $(".chip-meiginin-name").find(".chip-shimei-name").each(function () {
    var params = {};
    var maxlength = 6;

    if ($(this).parents(".chip-shimei").find(".chip-shimei-title").length == 0) {
      $(this).css("max-width", "165px");
      params.minimum = 165;
      params.maximum = 165;
    }
    else {
      params.minimum = 135;
      params.maximum = 135;
    }


    if ($(this).text().length <= maxlength) {
      params.fontRatio = $(this).text().length + 1;
      params.minFont = 14;
      params.maxFont = 27;
      $(this).css('line-height', '35px');
    }
    else {
      params.fontRatio = maxlength;
      params.minFont = 14;
      params.maxFont = 14;
      $(this).css('line-height', '17px');
    };

    $(this).flowtype(params);
  });

  $(".chip-meiginin-name-full").find(".chip-kana").each(function () {
    var params = {};
    var maxlength = 35;

    params.minimum = 330;
    params.maximum = 330;

    if ($(this).text().length <= maxlength) {
      params.minFont = 19;
      params.maxFont = 25;
    }
    else {
      params.minFont = 19;
      params.maxFont = 19;
    }

    if ($(this).text().length <= maxlength) {
      params.fontRatio = $(this).text().length;
      $(this).css('line-height', '35px');
    }
    else {
      params.fontRatio = maxlength;
      $(this).css('line-height', '17px');
    };

    $(this).flowtype(params);
  });

  $(".chip-meiginin-name").find(".chip-kana").each(function () {
    var params = {};
    var maxlength = 20;

    params.minimum = 200;
    params.maximum = 200;

    if ($(this).text().length <= maxlength) {
      params.minFont = 19;
      params.maxFont = 25;
    }
    else {
      params.minFont = 19;
      params.maxFont = 19;
    }

    if ($(this).text().length <= maxlength) {
      params.fontRatio = $(this).text().length + 1;
      $(this).css('line-height', '35px');
    }
    else {
      params.fontRatio = maxlength;
      $(this).css('line-height', '17px');
    };

    $(this).flowtype(params);
  });

  //
  $('.tying-button').click(function () {

    return false;
  });
}

/**
 * カナのチップ要素を取得します。
 * @param {string} className - 名義人・利用者を区別するクラス名
 * @param {string} kanaSei - カナ姓
 * @param {string} kanaMei - カナ名
 * @param {string} kanjiName - 漢字氏名
 * @param {bool} isMeiginin - 名義人名か否か
 * @return {string} 名前のチップ要素
 */
SC9L10109.getNameElement = function (className, kanaSei, kanaMei, kanjiName, isMeiginin) {
  var nameElement = '<div class="' + className + '">';

  var titleText = "";

  if (isMeiginin) {
    titleText = "(名)";
  }
  else {
    titleText = "(使)";
  }

  // 漢字
  if (kanjiName) {
    nameElement += '<div class="chip-shimei"><span class="chip-shimei-title">' + titleText + '</span><div class="chip-shimei-name">' + kanjiName + '</div><span class="chip-shimei-sama">様</span></div>'
  } else {
    nameElement += '<div class="chip-shimei"></div>'
  }

  nameElement += '</div>'
  return nameElement;
};

/**
 * お客様名カナのチップ要素を取得します。
 * @param {string} className - 名義人・利用者を区別するクラス名
 * @param {string} maigiName - 名義人名
 * @param {string} shiyoName - 使用者名
 * @return {string} 名前のチップ要素
 */
SC9L10109.getCstNameElement = function (className, maigiName, shiyoName, kanaSei, kanaMei, kbOnaji) {
  var nameElement = '<div class="' + className + '">';

  var titleText = "";

  if (kbOnaji) {
    // 名義人名と使用者名が同じ場合は、名義人のｶﾅと漢字をだす
    var kana = (kanaSei || '');
    if (kanaMei) {
      if (kana) {
        kana = kana + ' ' + kanaMei;
      } else {
        kana = kanaMei;
      }
    }

    if (kana) {
      nameElement += '<div class="chip-shimei"><div class="chip-kana">' + kana + '</div></div>'
    } else {
      nameElement += '<div class="chip-shimei"></div>'
    }

    if (maigiName) {
      nameElement += '<div class="chip-shimei"><div class="chip-shimei-name">' + maigiName + '</div><span class="chip-shimei-sama">様</span></div>'
    } else {
      nameElement += '<div class="chip-shimei"></div>'
    }
  }
  else {
    // 名義人名と使用者名が違う場合は両方出す
    // 名義人名
    if (maigiName) {
      nameElement += '<div class="chip-shimei"><span class="chip-shimei-title">(名)</span><div class="chip-shimei-name">' + maigiName + '</div><span class="chip-shimei-sama">様</span></div>'
    } else {
      nameElement += '<div class="chip-shimei"></div>'
    }

    // 使用者名
    if (shiyoName) {
      nameElement += '<div class="chip-shimei"><span class="chip-shimei-title">(使)</span><div class="chip-shimei-name">' + shiyoName + '</div><span class="chip-shimei-sama">様</span></div>'
    } else {
      nameElement += '<div class="chip-shimei"></div>'
    }
  }

  nameElement += '</div>'
  return nameElement;
};

/**
 * 引渡予定を MM/DD HH:MM の形式で取得します
 * @param {string} DD - 引渡し日付 yyyyMMdd
 * @param {string} TM - 引渡し時刻 HHmm
 */
SC9L10109.getHikiwatashiDateTime = function (DD, TM) {
  var dateTime = '';
  var dt = new Date();
  var month = dt.getMonth() + 1;
  if (month < 10) {
    month = '0' + month;
  }
  var now = dt.getFullYear() + "" + month + "" + dt.getDate();

  if (DD && DD.length >= 8) {
    if (DD != now) {
      dateTime = DD.substr(4, 2) + '/' + DD.substr(6, 2);
    }
    if (TM && TM.length >= 4) {
      dateTime += ' ' + TM.substr(0, 2) + ':' + TM.substr(2, 2);
    }
  }
  return dateTime;
};

/**
 * 入出庫の文字列を整形します。
 * @param {string} nyusyukko - 入出庫の文字列
 * @return {string} 整形された入出庫
 */
SC9L10109.getNyusyukko = function (nyusyukko) {
  if (!nyusyukko) {
    return '';
  }
  if (nyusyukko.indexOf('待ち') != -1) {
    return '待ち';
  }
  if (nyusyukko.indexOf('預り') != -1) {
    return '預り';
  }
  return nyusyukko;
};

/**
 * フィルターの内容を更新します
 */
SC9L10109.setFilter = function (data) {
  // ステータスフィルターの内容を更新する
  var filterVal = $('#status').val();
  $('[id=status] option').remove();
  $('#status').append($('<option>').val('すべて').text('すべて'));
  if (data.statusFilter != null) {
    for (var i = 0; i < data.statusFilter.length; i++) {
      $('#status').append($('<option>').val(data.statusFilter[i].CdStatus).text(data.statusFilter[i].MjStatus));
    }
    // 更新する前の位置に合わせる
    $('#status').val(filterVal);
    // 一致する情報がなければ初期位置にする
    if (!$('#status').val()) {
      $('#status').val('01');
    }
  }
  // 来店目的フィルターの内容を更新する
  filterVal = $('#mokuteki').val();
  $('[id=mokuteki] option').remove();
  $('#mokuteki').append($('<option>').val('すべて').text('すべて'));
  if (data.mokutekiFilter != null) {
    for (var i = 0; i < data.mokutekiFilter.length; i++) {
      $('#mokuteki').append($('<option>').val(data.mokutekiFilter[i].CdMokuteki).text(data.mokutekiFilter[i].MjMokuteki));
    }
    // 更新する前の位置に合わせる
    $('#mokuteki').val(filterVal);
    // 一致する情報がなければ初期位置にする
    if (!$('#mokuteki').val()) {
      $('#mokuteki').val('すべて');
    }
  }
  // 入出庫区分フィルターの内容を更新する
  filterVal = $('#katudo').val();
  $('[id=katudo] option').remove();
  $('#katudo').append($('<option>').val('すべて').text('すべて'));
  if (data.katudoFilter != null) {
    for (var i = 0; i < data.katudoFilter.length; i++) {
      $('#katudo').append($('<option>').val(data.katudoFilter[i].MjNyusyukko).text(data.katudoFilter[i].MjNyusyukko));
    }
    // 更新する前の位置に合わせる
    $('#katudo').val(filterVal);
    // 一致する情報がなければ初期位置にする
    if (!$('#katudo').val()) {
      $('#katudo').val('すべて');
    }
  }
  // 担当SCフィルターの内容を更新する
  filterVal = $('#tanto').val();
  $('[id=tanto] option').remove();
  $('#tanto').append($('<option>').val('すべて').text('すべて'));
  if (data.tantoFilter != null) {
    for (var i = 0; i < data.tantoFilter.length; i++) {
      $('#tanto').append($('<option>').val(data.tantoFilter[i].CdTntsc).text(data.tantoFilter[i].KjTanto));
    }
    // 更新する前の位置に合わせる
    $('#tanto').val(filterVal);
    // 一致する情報がなければ初期位置にする
    if (!$('#tanto').val()) {
      $('#tanto').val('すべて');
    }
  }
  // サービスフィルターの内容を更新する
  filterVal = $('#service').val();
  $('[id=service] option').remove();
  $('#service').append($('<option>').val('すべて').text('すべて'));
  if (data.serviceFilter != null) {
    for (var i = 0; i < data.serviceFilter.length; i++) {
      $('#service').append($('<option>').val(data.serviceFilter[i].KjMeka).text(data.serviceFilter[i].KjMeka));
    }
    // 更新する前の位置に合わせる
    $('#service').val(filterVal);
    // 一致する情報がなければ初期位置にする
    if (!$('#service').val()) {
      $('#service').val('すべて');
    }
  }
  // 検索ボタンを押していた場合、検索を実行します
  if (SC9L10109.kensakuFlag == 1) {
    $('#kensaku').click();
  } else {
    // 現在の状態でチップにフィルターをかけます
    $('.sabFilter').each(function () {
      if ($(this).css('display') != 'none') {
        $(this).change();
      }
    });
  }
}

/**
 * 日付変更時
 */
function dateSubmit() {
  SC9L10109.kensakuFlag = 0;
  $('#yotei-num').text('0');
  $('#sensya-num').text('0');
  $('#sabis-num').text('0');
  $('#syodan-num').text('0');
  $('#sonota-num').text('0');
  $('#chip-list').find('div').remove();
  SC9L10109.load($('#SC9L10109-datepicker').val(), false);
}

$(function () {
  // フィルター切り替え機能
  $('#main').change(function () {
    $(this).blur();
    var optionText = $('#main option:selected').val();
    if (optionText == '0') {
      $('#okyaku').val('');
      $('#okyaku').show();
      $('#kensaku').show();
      $('#status').hide();
      $('#mokuteki').hide();
      $('#katudo').hide();
      $('#tanto').hide();
      $('#service').hide();
      $('.reservation-chip').show();
    } else if (optionText == '1') {
      SC9L10109.kensakuFlag = 0;
      $('#okyaku').hide();
      $('#kensaku').hide();
      $('#status').show();
      $('#mokuteki').hide();
      $('#katudo').hide();
      $('#tanto').hide();
      $('#service').hide();
      $('#status').val('01').change();
    } else if (optionText == '2') {
      SC9L10109.kensakuFlag = 0;
      $('#okyaku').hide();
      $('#kensaku').hide();
      $('#status').hide();
      $('#mokuteki').show();
      $('#katudo').hide();
      $('#tanto').hide();
      $('#service').hide();
      $('#mokuteki').val('すべて').change();
    } else if (optionText == '3') {
      SC9L10109.kensakuFlag = 0;
      $('#okyaku').hide();
      $('#kensaku').hide();
      $('#status').hide();
      $('#mokuteki').hide();
      $('#katudo').show();
      $('#tanto').hide();
      $('#service').hide();
      $('#katudo').val('すべて').change();
    } else if (optionText == '4') {
      SC9L10109.kensakuFlag = 0;
      $('#okyaku').hide();
      $('#kensaku').hide();
      $('#status').hide();
      $('#mokuteki').hide();
      $('#katudo').hide();
      $('#tanto').show();
      $('#service').hide();
      $('#tanto').val('すべて').change();
    } else if (optionText == '5') {
      SC9L10109.kensakuFlag = 0;
      $('#okyaku').hide();
      $('#kensaku').hide();
      $('#status').hide();
      $('#mokuteki').hide();
      $('#katudo').hide();
      $('#tanto').hide();
      $('#service').show();
      $('#service').val('すべて').change();
    }
  });

  // 表示切り替え機能
  $('.sabFilter').change(function () {
    $(this).blur();
    var optionText = $('#' + this.id + ' option:selected').val();
    if (optionText == 'すべて') {
      $('.reservation-chip').show();
    } else if ($('#main').val() == '1') {
      $('.reservation-chip').hide();
      for (var i = 0; i < SC9L10109.reservationList.length; i++) {
        var item = SC9L10109.reservationList[i];
        if (item.CdStatus == optionText) {
          $('#' + item.CdYoyaku).show();
        }
      }
      $('.' + optionText).show();
    } else if ($('#main').val() == '2') {
      $('.reservation-chip').hide();
      for (var i = 0; i < SC9L10109.reservationList.length; i++) {
        var item = SC9L10109.reservationList[i];
        if (item.CdMokutekis.indexOf(optionText) != -1) {
          $('#' + item.CdYoyaku).show();
        }
      }
    } else if ($('#main').val() == '3') {
      $('.reservation-chip').hide();
      for (var i = 0; i < SC9L10109.reservationList.length; i++) {
        var item = SC9L10109.reservationList[i];
        if (item.MjNyusyukko == optionText) {
          $('#' + item.CdYoyaku).show();
        }
      }
    } else if ($('#main').val() == '4') {
      $('.reservation-chip').hide();
      for (var i = 0; i < SC9L10109.reservationList.length; i++) {
        var item = SC9L10109.reservationList[i];
        if (item.CdTntsc == optionText) {
          $('#' + item.CdYoyaku).show();
        }
      }
    } else if ($('#main').val() == '5') {
      $('.reservation-chip').hide();
      for (var i = 0; i < SC9L10109.reservationList.length; i++) {
        var item = SC9L10109.reservationList[i];
        if (item.KjMeka == optionText) {
          $('#' + item.CdYoyaku).show();
        }
      }
    }
  });

  // 名前検索機能
  $('#kensaku').click(function () {
    SC9L10109.kensakuFlag = 1;
    var name = $('#okyaku').val().replace(/\s+/g, '');
    name = changeKatakana(name);
    name = changeHankaku(name);
    $('.reservation-chip').hide();
    for (var i = 0; i < SC9L10109.reservationList.length; i++) {
      var item = SC9L10109.reservationList[i];
      var meigiName = (item.MeigiKnOkyakuse || '') + (item.MeigiKnOkyakume || '');
      meigiName = changeKatakana(meigiName);
      meigiName = changeHankaku(meigiName);
      // 名義人名に検索文字が含まれていたら表示
      if (meigiName.indexOf(name) != -1) {
        $('#' + item.CdYoyaku).show();
        continue;
      }
      var siyosyaName = (item.SiyosyaKnOkyakuse || '') + (item.SiyosyaKnOkyakume || '');
      siyosyaName = changeKatakana(siyosyaName);
      siyosyaName = changeHankaku(siyosyaName);
      // 使用者名に検索文字が含まれていたら表示
      if (siyosyaName.indexOf(name) != -1) {
        $('#' + item.CdYoyaku).show();
      }
    }
  });
  // 画面読み込み時に実行
  $(document).ready(function () {
    // セッションストレージより値を取得
    // 検索種別の取得
    var type = SessionStorage.getSearchType();
    if (type == 0) {
      SC9L10109.searchFlag = 1;
    } else {
      SC9L10109.searchFlag = 2;
    }

    // 入力値の取得
    var value = SessionStorage.getSearchValue();
    SC9L10109.load($('#SC9L10109-datepicker').val(), false);
  });

});

// ひらがなをカタカナに変換
function changeKatakana(str) {
  return str.replace(/[\u3041-\u3096]/g, function (match) {
    var charCode = match.charCodeAt(0) + 0x60;
    return String.fromCharCode(charCode);
  });
}
// 全角カタカナを半角ｶﾀｶﾅに変換
function changeHankaku(str) {
  // 
  var map = {
    'ァ': 'ｧ', 'ア': 'ｱ', 'ィ': 'ｨ', 'イ': 'ｲ', 'ゥ': 'ｩ', 'ウ': 'ｳ', 'ェ': 'ｪ', 'エ': 'ｴ', 'ォ': 'ｫ', 'オ': 'ｵ',
    'カ': 'ｶ', 'ガ': 'ｶﾞ', 'キ': 'ｷ', 'ギ': 'ｷﾞ', 'ク': 'ｸ', 'グ': 'ｸﾞ', 'ケ': 'ｹ', 'ゲ': 'ｹﾞ', 'コ': 'ｺ', 'ゴ': 'ｺﾞ',
    'サ': 'ｻ', 'ザ': 'ｻﾞ', 'シ': 'ｼ', 'ジ': 'ｼﾞ', 'ス': 'ｽ', 'ズ': 'ｽﾞ', 'セ': 'ｾ', 'ゼ': 'ｾﾞ', 'ソ': 'ｿ', 'ゾ': 'ｿﾞ',
    'タ': 'ﾀ', 'ダ': 'ﾀﾞ', 'チ': 'ﾁ', 'ヂ': 'ﾁﾞ', 'ッ': 'ｯ', 'ツ': 'ﾂ', 'ヅ': 'ﾂﾞ', 'テ': 'ﾃ', 'デ': 'ﾃﾞ', 'ト': 'ﾄ', 'ド': 'ﾄﾞ',
    'ナ': 'ﾅ', 'ニ': 'ﾆ', 'ヌ': 'ﾇ', 'ネ': 'ﾈ', 'ノ': 'ﾉ',
    'ハ': 'ﾊ', 'バ': 'ﾊﾞ', 'パ': 'ﾊﾟ', 'ヒ': 'ﾋ', 'ビ': 'ﾋﾞ', 'ピ': 'ﾋﾟ', 'フ': 'ﾌ', 'ブ': 'ﾌﾞ', 'プ': 'ﾌﾟ', 'ヘ': 'ﾍ', 'ベ': 'ﾍﾞ', 'ペ': 'ﾍﾟ', 'ホ': 'ﾎ', 'ボ': 'ﾎﾞ', 'ポ': 'ﾎﾟ',
    'マ': 'ﾏ', 'ミ': 'ﾐ', 'ム': 'ﾑ', 'メ': 'ﾒ', 'モ': 'ﾓ',
    'ャ': 'ｬ', 'ヤ': 'ﾔ', 'ュ': 'ｭ', 'ユ': 'ﾕ', 'ョ': 'ｮ', 'ヨ': 'ﾖ',
    'ラ': 'ﾗ', 'リ': 'ﾘ', 'ル': 'ﾙ', 'レ': 'ﾚ', 'ロ': 'ﾛ',
    'ヮ': 'ヮ', 'ワ': 'ﾜ', 'ヰ': 'ヰ', 'ヱ': 'ｴ', 'ヲ': 'ｦ', 'ン': 'ﾝ',
    'ヴ': 'ｳﾞ', '（': '(', '）': ')', 'ー': 'ｰ',
  };
  var changeStr = '';
  for (var i = 0; i < str.length; i++) {
    var char = str.charAt(i);
    var changeChar = map[char];
    if (changeChar) {
      changeStr += changeChar;
    } else {
      changeStr += char;
    }
  }
  return changeStr;
}

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
SC9L10109.getAjaxErrorMessage = function (XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};

// htmlエスケープ
function escapeHTML(val) {
  return $('<div>').text(val).html();
};

/**
 * 予約日時を超えているチップをチェックし、表示を更新します
 * @param {number} interval - NoShowとして表示を更新するまでの時間間隔(分)
 */
SC9L10109.checkReservationTimeover = function (interval) {

  // 表示中の予約日付
  var displayedDate = new Date(Date.parse($('#SC9L10109-datepicker').val()));
  // 現在日付
  var currentDate = new Date();

  // ミリ秒に変換する
  interval = interval * SC9L10109.noShowIntervalUnit

  // 各予約チップをループ
  $.each($('.reservation-chip'), function (index, chip) {

    // 一度でも表示したチップの場合は以降の処理を行わない
    if (SC9L10109.ExistsShownReservationIdByChip(chip)) {

      return;
    }

    // チップの時刻を取得
    var chipTime = $(chip).find('.chip-time').text();
    chipTime = chipTime.split(':');

    // 年
    var year = displayedDate.getYear();
    // 月
    var month = displayedDate.getMonth();
    // 日
    var date = displayedDate.getDate();
    // 時
    var hour = parseInt(chipTime[0]);
    // 分
    var minute = parseInt(chipTime[1]);

    // 日付と時刻を結合
    var reservationDate = new Date(1900 + year
                                   , month
                                   , date
                                   , hour
                                   , minute);

    // 現在時刻との差分を取得(ミリ秒)
    var diff = currentDate.getTime() - reservationDate.getTime();

    // 時間が超えている場合
    if (interval <= diff) {

      // 表示を変更する
      $(chip).addClass('active');
    }
  });
};

/**
 * セッションストレージから、表示済み予約IDを取得します。
 * @return {Object} 表示済み予約ID
 */
SC9L10109.GetShownReservationId = function () {

  var shownReservationId = sessionStorage.getItem(SC9L10109.storageKeyShownReservationId);

  if (!shownReservationId) {

    return { data: {} };
  }

  return JSON.parse(shownReservationId);
};

/**
 * 予約IDが表示済みとしてストレージに格納されているか判定します。
 * @param {string} reservationId - 予約ID
 * @return {bool} 格納されている場合はtrue、そうでない場合はfalse
 */
SC9L10109.ExistsShownReservationId = function (reservationId) {

  reservationId = SC9L10109.prefixReservationId + reservationId;

  var reservations = SC9L10109.GetShownReservationId();

  if (reservations.data[reservationId]) {

    return true;

  } else {

    return false;
  }
};

/**
 * チップに関連する予約IDが、表示済みとして格納されているか判定します。
 * @param {Object} chip - 対象のチップ
 * @return {bool} 1つでも表示済みの予約IDが存在する場合はtrue、そうでない場合はfalse
 */
SC9L10109.ExistsShownReservationIdByChip = function (chip) {

  // 関連する予約IDを取得
  var yoyakus = $(chip).attr('data-cdyoyakus').split(',');

  // 表示済みフラグ
  var exists = false;

  for (var index = 0; index < yoyakus.length; index++) {

    exists |= SC9L10109.ExistsShownReservationId(yoyakus[index]);
  }

  return exists;
};

/**
 * 表示済み予約IDをセッションストレージに追加します。
 * @param {string} reservationId - 予約ID
 * @return {bool} 追加した場合はtrue、既に存在した場合はfalse
 */
SC9L10109.AddShownReservationId = function (reservationId) {

  reservationId = SC9L10109.prefixReservationId + reservationId;

  var reservations = SC9L10109.GetShownReservationId();

  if (reservations.data[reservationId]) {

    return false;
  }

  reservations.data[reservationId] = true;

  sessionStorage.setItem(SC9L10109.storageKeyShownReservationId,
                         JSON.stringify(reservations));

  return true;
};

/**
 * 予約チップに関連する予約IDを、表示済み予約IDとして追加します。
 * @param {Object} chip - 対象のチップ
 * @return {bool} 全ての予約IDを追加した場合はtrue、そうでない場合はfalse
 */
SC9L10109.AddShownReservationIdByChip = function (chip) {

  // 関連する予約IDを取得
  var yoyakus = $(chip).attr('data-cdyoyakus').split(',');

  // 表示済みフラグ
  var isAdd = true;

  for (var index = 0; index < yoyakus.length; index++) {

    // セッションストレージに追加
    isAdd &= SC9L10109.AddShownReservationId(yoyakus[index]);
  }

  return isAdd;
};


/////////////////////////////////////////////////////////////////////////
// 通知関連
/////////////////////////////////////////////////////////////////////////
// Push受信
function ReceiveXML(aXmlDocument) {
  var xml = null;
  try {
    // jQueryオブジェクトに変換
    xml = $.parseXML(aXmlDocument);

    var tutiId = "";
    if ($(xml) != null && $(xml).length > 0) {
      tutiId = $(xml).find("TutiID").text();
    }

    Common.infoLog("SC9L10109 ClientLog Method[ReceiveXML] Param[TUTIID:" + tutiId + "]");

    // 画面更新対象の通知か判断
    if (SC9L10109.UpdateTutiId.indexOf(tutiId) >= 0) {
      // 画面操作中でない場合
      if (SC9L10109.isInOperation() == false) {

        Common.infoLog("SC9L10109 ClientLog Method[ReceiveXML] PushReload");

        SC9L10109.isPushReload = true;

        // 画面をリロードする
        SC9L10109.load($('#SC9L10109-datepicker').val(), true);
      }
    }
  }
  catch (e) {
    // パースできない場合は終了
    return;
  }
}

// Push通知による画面リロード中か保持
SC9L10109.isPushReload = false;

// 画面操作中か否かを保持
SC9L10109.isOperation = false;

// 画面操作中か判断
SC9L10109.isInOperation = function () {

  // Push通知によるリロード処理中
  if (SC9L10109.isPushReload == true) {
    return true;
  }

  // Push通知によるリロード処理中
  if (SC9L10109.isOperation == true) {
    return true;
  }

  return false;
}