/**
 * @fileoverview 情報共通部品 - 予約情報関連で利用するJavaScript
 */

OC9L00209 = function() {
};

/**
 * 予約情報を管理するコントローラへのパスを設定します。
 * @param {string} path - コントローラのパス
 */
OC9L00209.setControllerPath = function(path) {
  OC9L00209.controllerPath = path;
};

/**
 * 予約情報を管理するコントローラへのパス
 */
OC9L00209.controllerPath = 'OC9L00209';

/**
 * 対象データの会社コード
 */
OC9L00209.kaisyaCd = '';

/**
 * 対象データの店舗コード
 */
OC9L00209.tenpoCd = '';

/**
 * 対象データの予約ID
 */
OC9L00209.yoyakuId = 0;

/**
 * 対象データの来店通知ID
 */
OC9L00209.rttCd = 0;

/**
 * 画面表示中の来店目的コード（受付画面から参照する）
 */
OC9L00209.cdMokuteki = '';

/**
 * 画面表示中の来店目的分類（受付画面から参照する）
 */
OC9L00209.kbMokuteki = '';

/**
 * 予約時間入力表示間隔
 */
OC9L00209.timeInterval = 15;

/**
 * データが更新されたか管理するフラグ
 */
OC9L00209.changed = false;

/**
 * 予約情報
 */
OC9L00209.reservation = null;

/**
 * 画面表示中の予約情報インデックス
 */
OC9L00209.selectedIndex = 0;

/**
 * 画面表示中の予約情報
 */
OC9L00209.selectedReserve = null;

/**
 * 洗車予約を行っているかどうかのフラグ
 */
OC9L00209.carWashReserveExists = false;

/**
 * 予約情報を読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} yoyakuId - 予約ID
 * @param {number} rttCd - 来店通知ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00209.load = function(kaisyaCd, tenpoCd, yoyakuId, rttCd) {
  OC9L00209.kaisyaCd = kaisyaCd;
  OC9L00209.tenpoCd = tenpoCd;
  OC9L00209.yoyakuId = yoyakuId;
  OC9L00209.rttCd = rttCd;
  var dfd = new jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00209.controllerPath + '/Load',
    data: {
      'kaisyaCd': kaisyaCd,
      'tenpoCd': tenpoCd,
      'yoyakuId': yoyakuId,
      'rttCd': rttCd
    },
    success: function(data) {
      OC9L00209.setReservation(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('予約情報の読み込みに失敗: ' + OC9L00209.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
};

/**
 * 予約情報を設定します。
 * @param {object} data - 予約情報
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} yoyakuId - 予約ID
 * @param {number} rttCd - 来店通知ID
 */
OC9L00209.setData = function(data, kaisyaCd, tenpoCd, yoyakuId, rttCd) {
  OC9L00209.kaisyaCd = kaisyaCd;
  OC9L00209.tenpoCd = tenpoCd;
  OC9L00209.yoyakuId = yoyakuId;
  OC9L00209.rttCd = rttCd;

  OC9L00209.setReservation(data);
};

/**
 * 予約情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00209.commit = function() {
  var dfd = new jQuery.Deferred();
  if (OC9L00209.changed || OC9L00209.rttCd > 0) {
    var data = OC9L00209.getReservation();
    if (!OC9L00209.isChecked(data)) {
      dfd.reject('関連付ける予約にチェックを入れてください。');
      return dfd.promise();
    } else if (!OC9L00209.isMokuteki(data)) {
      dfd.reject('来店目的を入力してください。');
      return dfd.promise();
    }
    var result = $.ajax({
      type: 'POST',
      url: OC9L00209.controllerPath + '/Commit',
      contentType: 'application/json',
      data: JSON.stringify(data),
      success: function(msg) {
        if (msg == 'OK') {
          dfd.resolve();
        } else if (msg.substr(0, 3) == 'OK:') {
          var reserve = OC9L00209.reservation.reserveList[0];
          reserve.yoyakuId = msg.slice(3);
          reserve.newRowFlag = '';
          reserve.originalMokutekiCd = reserve.mokutekiCd;
          reserve.originalYoyakuDate = reserve.yoyakuDate;
          reserve.originalYoyakuTime = reserve.yoyakuTime;
          dfd.resolve();
        } else {
          console.error(msg);
          dfd.reject('予約情報の保存に失敗: ' + msg);
        }
      },
      error: function(XMLHttpRequest, textStatus, errorThrown) {
        console.error(XMLHttpRequest);
        dfd.reject('予約情報の保存に失敗: ' + OC9L00209.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      }
    });
  } else {
    dfd.resolve();
  }
  return dfd.promise();
};

/**
 * 予約情報の変更をキャンセルします。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00209.cancel = function() {
  var dfd = new jQuery.Deferred();
  if (OC9L00209.rttCd || OC9L00209.reservation.reserveList.length != 1) {
    // 来店受付画面では洗車予約を制御しない
    dfd.resolve();
    return dfd.promise();
  }
  OC9L00209.getReservation();
  var reserve = OC9L00209.reservation.reserveList[0];
  if (reserve.status != OC9L00209.STATUS_YOTEI) {
    // 来店予定以外では洗車予約を制御しない
    dfd.resolve();
    return dfd.promise();
  }

  if (OC9L00209.isCarWarshReserve(reserve.originalMokutekiCd, reserve.originalYoyakuTime) &&
    (!OC9L00209.isCarWarshMokuteki(reserve.mokutekiCd) ||
    reserve.originalYoyakuDate != reserve.yoyakuDate ||
    reserve.originalYoyakuTime != reserve.yoyakuTime)) {
    // 洗車枠を予約
    $.ajax({
      type: 'POST',
      url: OC9L00209.controllerPath + '/ReserveCarWash',
      data: {
        'kaisyaCd': reserve.kaisyaCd,
        'tenpoCd': reserve.tenpoCd,
        'yoyakuId': reserve.yoyakuId,
        'vclCd': reserve.vclCd,
        'yoyakuDate': reserve.originalYoyakuDate,
        'yoyakuTime': reserve.originalYoyakuTime,
      },
      success: function(msg) {
        if (msg.substr(0, 3) == 'OK:') {
          OC9L00209.carWashReserveExists = true;
          dfd.resolve();
        } else {
          console.error(msg);
          dfd.reject('洗車の予約に失敗: ' + msg);
        }
      },
      error: function(XMLHttpRequest, textStatus, errorThrown) {
        console.error(XMLHttpRequest);
        dfd.reject('洗車の予約に失敗: ' + OC9L00209.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      }
    });
  } else if (OC9L00209.carWashReserveExists &&
    !OC9L00209.isCarWarshReserve(reserve.originalMokutekiCd, reserve.originalYoyakuTime)) {
    // 洗車予約をキャンセル
    $.ajax({
      type: 'POST',
      url: OC9L00209.controllerPath + '/CancelCarWash',
      data: {
        'kaisyaCd': reserve.kaisyaCd,
        'tenpoCd': reserve.tenpoCd,
        'yoyakuId': reserve.yoyakuId,
        'vclCd': reserve.vclCd,
      },
      success: function(msg) {
        if (msg == 'OK') {
          OC9L00209.carWashReserveExists = false;
          dfd.resolve();
        } else {
          console.error(msg);
          dfd.reject('洗車予約のキャンセルに失敗: ' + msg);
        }
      },
      error: function(XMLHttpRequest, textStatus, errorThrown) {
        console.error(XMLHttpRequest);
        dfd.reject('洗車予約のキャンセルに失敗: ' + OC9L00209.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      }
    });
  } else {
    dfd.resolve();
  }
  return dfd.promise();
};

/**
 * 予約情報の入力を制御します。
 * @param {boolean} readOnly - true の場合は読み込み専用。false なら編集可能
 */
OC9L00209.setReadOnly = function(readOnly) {
};

/**
 * 予約情報を画面に設定します。
 * @param {Object} data - 予約情報
 */
OC9L00209.setReservation = function(data) {
  OC9L00209.reservation = data;
  OC9L00209.timeInterval = data.timeInterval;
  OC9L00209.createSelectOptions(data.mokutekiList);
  OC9L00209.setReservationItem(0);
  OC9L00209.changed = false;

  if (OC9L00209.rttCd && OC9L00209.rttCd != 0) {
    for (var i = 0; i < data.reserveList.length; i++) {
      if (data.reserveList[i].status == '01') {
        OC9L00209.changed = true;
        break;
      }
    }
  }
};

/**
 * サービスの来店目的コード
 * @const {string}
 */
OC9L00209.MOKUTEKI_CD_SERVICE = '10';

/**
 * 洗車の来店目的コード
 * @const {string}
 */
OC9L00209.MOKUTEKI_CD_CARWASH = '20';

/**
 * 室内清掃の来店目的コード
 * @const {string}
 */
OC9L00209.MOKUTEKI_CD_CLEANING = '21';

/**
 * 商談の来店目的コード
 * @const {string}
 */
OC9L00209.MOKUTEKI_CD_BUSINESS = '30';

/**
 * 納車の来店目的コード
 * @const {string}
 */
OC9L00209.MOKUTEKI_CD_DELIVERY = '41';

/**
 * P利用の来店目的コード
 * @const {string}
 */
OC9L00209.MOKUTEKI_CD_PARKING = '42';

/**
 * ラウンジ利用の来店目的コード
 * @const {string}
 */
OC9L00209.MOKUTEKI_CD_LOUNGE = '43';

/**
 * その他の来店目的コード
 * @const {string}
 */
OC9L00209.MOKUTEKI_CD_OTHER = '99';

/**
 * 洗車の来店分類コード
 * @const {string}
 */
OC9L00209.MOKUTEKI_BUNRUI_CARWASH = '2';

/**
 * おもてなしで作成した予約情報
 * @const {string}
 */
OC9L00209.LYOYAKU_OMOTENASHI = '1';

/**
 * 来店予定のステータスコード
 * @const {string}
 */
OC9L00209.STATUS_YOTEI = '01';

/**
 * 予約の無い来店で来店目的を入力するために作成した予約情報（来店予約リストDBには登録しない）
 * @const {string}
 */
OC9L00209.LYOYAKU_MOKUTEKI_ONLY = 'M';

/**
 * 選択項目を生成します。
 * @param {Object} mokutekiList - 目的マスタリスト
 */
OC9L00209.createSelectOptions = function(mokutekiList) {
  var mokutekiSelect = $('#OC9L00209-mokuteki-select');
  mokutekiSelect.find('option').remove();
  for (var i = 0; i < mokutekiList.length; i++) {
    var option = '<option value="' + mokutekiList[i].mokutekiCd + '">' +
      mokutekiList[i].mokutekiName + '</option>';
    mokutekiSelect.append($(option));
  }

  var nyusyukkoSelect = $('#OC9L00209-nyusyukko-select');
  nyusyukkoSelect.find('option').remove();
  nyusyukkoSelect.append($('<option value="10">待ち</option>'));
  nyusyukkoSelect.append($('<option value="14">預り</option>'));
  nyusyukkoSelect.append($('<option value="24">外出</option>'));
};

/**
 * 予約情報1件を画面に設定します。
 * @param {number} index - 設定する予約情報のインデックス
 */
OC9L00209.setReservationItem = function(index) {
  OC9L00209.selectedIndex = index;
  if (index >= 0 && index < OC9L00209.reservation.reserveList.length) {
    var reserve = OC9L00209.reservation.reserveList[index];
    OC9L00209.selectedReserve = reserve;
    OC9L00209.cdMokuteki = reserve.mokutekiCd;
    OC9L00209.kbMokuteki = OC9L00209.getMokutekiBunrui(reserve.mokutekiCd);
    OC9L00209.carWashReserveExists = OC9L00209.isCarWarshMokuteki(reserve.mokutekiCd);
    if (reserve.lYoyakuFlag == OC9L00209.LYOYAKU_MOKUTEKI_ONLY) {
      OC9L00209.setMokutekiOnly(reserve);
    } else if (reserve.yoyakuId == 0 || reserve.newRowFlag == '1' || reserve.lYoyakuFlag == OC9L00209.LYOYAKU_OMOTENASHI) {
      switch (reserve.mokutekiCd) {
        case OC9L00209.MOKUTEKI_CD_CARWASH:
        case OC9L00209.MOKUTEKI_CD_CLEANING:
          OC9L00209.setReservationLCarWash(reserve);
          break;
        case OC9L00209.MOKUTEKI_CD_BUSINESS:
          OC9L00209.setReservationLBusiness(reserve);
          break;
        default:
          OC9L00209.setReservationLOther(reserve);
          break;
      }
    } else {
      switch (reserve.mokutekiCd) {
        case OC9L00209.MOKUTEKI_CD_SERVICE:
          OC9L00209.setReservationSMB(reserve);
          break;
        case OC9L00209.MOKUTEKI_CD_CARWASH:
        case OC9L00209.MOKUTEKI_CD_CLEANING:
          OC9L00209.setReservationSMB(reserve);
          break;
        case OC9L00209.MOKUTEKI_CD_BUSINESS:
          OC9L00209.setReservationBusiness(reserve);
          break;
        default:
          OC9L00209.setReservationOther(reserve);
          break;
      }
    }
    OC9L00209.setCustmerYoyakuDate(OC9L00209.toYYYYsMMsDD(reserve.yoyakuDate));
    OC9L00209.setYoyakuTimebox(OC9L00209.toYYYYsMMsDD(reserve.yoyakuDate));

    if (OC9L00209.reservation.reserveList.length > 1) {
      $('.OC9L00209-buttons').show();
    } else {
      $('.OC9L00209-buttons').hide();
    }
    $('#OC9L00209-check').prop('checked', reserve.checked);
    $('#OC9L00209-prev').prop('disabled', (index < 1));
    $('#OC9L00209-next').prop('disabled', (index >= OC9L00209.reservation.reserveList.length - 1));
  } else {
    OC9L00209.selectedReserve = null;
    OC9L00209.clearReservation();
  }
};

/**
 * 予約情報を非表示にします。
 */
OC9L00209.clearReservation = function() {
  $('#OC9L00209-yoyaku-date').hide();
  $('.OC9L00209-yoyaku-date-input').hide();
  $('#OC9L00209-yoyaku-time').hide();
  $('#OC9L00209-yoyaku-time-input').hide();

  $('#OC9L00209-mokuteki').hide();
  $('#OC9L00209-mokuteki-select').hide();
  $('#OC9L00209-nyusyukko').hide();
  $('#OC9L00209-nyusyukko-select').hide();
  $('#OC9L00209-nyusyukko-input').hide();

  $('#OC9L00209-yoyaku-row').hide();
  $('#OC9L00209-mokuteki-row').hide();
  $('#OC9L00209-workend-row').hide();
  $('#OC9L00209-delivery-row').hide();
  $('#OC9L00209-daisya-row').hide();
  $('#OC9L00209-memo-row').hide();
};

/**
 * 目的のみを表示する
 * @param {Object} reserve - 予約情報
 */
OC9L00209.setMokutekiOnly = function(reserve) {
  $('#OC9L00209-mokuteki').hide();
  $('#OC9L00209-mokuteki-select').show();
  $('#OC9L00209-mokuteki-select').val(reserve.mokutekiCd);
  $('#OC9L00209-nyusyukko').hide();
  $('#OC9L00209-nyusyukko-select').hide();
  if (reserve.mokutekiCd == OC9L00209.MOKUTEKI_CD_OTHER) {
    $('#OC9L00209-nyusyukko-input').val(reserve.mokutekiNamePc || '');
    $('#OC9L00209-nyusyukko-input').show();
  } else {
    $('#OC9L00209-nyusyukko-input').hide();
  }

  $('#OC9L00209-yoyaku-row').hide();
  $('#OC9L00209-workend-row').hide();
  $('#OC9L00209-delivery-row').hide();
  $('#OC9L00209-daisya-row').hide();

  if (reserve.mokutekiCd == OC9L00209.MOKUTEKI_CD_CARWASH ||
    reserve.mokutekiCd == OC9L00209.MOKUTEKI_CD_CLEANING) {
    $('#OC9L00209-memo-row').hide();
  } else {
    $('#OC9L00209-memo-row').show();
    $('#OC9L00209-memo').val(reserve.memo || '');
  }
};

/**
 * SMBで登録された予約を表示する
 * @param {Object} reserve - 予約情報
 */
OC9L00209.setReservationSMB = function(reserve) {
  $('#OC9L00209-yoyaku-date').text(OC9L00209.toMMsDD(reserve.yoyakuDate));
  $('#OC9L00209-yoyaku-date').show();
  $('.OC9L00209-yoyaku-date-input').hide();
  $('#OC9L00209-yoyaku-time').text(OC9L00209.toHHcMM(reserve.yoyakuTime));
  $('#OC9L00209-yoyaku-time').show();
  $('#OC9L00209-yoyaku-time-input').hide();

  $('#OC9L00209-mokuteki').text(reserve.mokutekiNamePc || '');
  $('#OC9L00209-mokuteki').show();
  $('#OC9L00209-mokuteki-select').hide();
  $('#OC9L00209-nyusyukko').text(reserve.nyusyukkoName || '');
  $('#OC9L00209-nyusyukko').show();
  $('#OC9L00209-nyusyukko-select').hide();
  $('#OC9L00209-nyusyukko-input').hide();

  if (reserve.workEndDate || reserve.workEndTime) {
    $('#OC9L00209-workend-row').show();
    $('#OC9L00209-workend-date').text(OC9L00209.toMMsDD(reserve.workEndDate));
    $('#OC9L00209-workend-time').text(OC9L00209.toHHcMM(reserve.workEndTime));
  } else {
    $('#OC9L00209-workend-row').hide();
  }

  $('#OC9L00209-delivery-row').show();
  $('#OC9L00209-delivery-date').text(OC9L00209.toMMsDD(reserve.deliveryDate));
  $('#OC9L00209-delivery-time').text(OC9L00209.toHHcMM(reserve.deliveryTime));

  if (reserve.daisyaName) {
    $('#OC9L00209-daisya-row').show();
    $('#OC9L00209-daisya').text(reserve.daisyaName);
  } else {
    $('#OC9L00209-daisya-row').hide();
  }

  $('#OC9L00209-memo-row').hide();
};

/**
 * 商談予約(ai21/NOA)を表示する
 * @param {Object} reserve - 予約情報
 */
OC9L00209.setReservationBusiness = function(reserve) {
  $('#OC9L00209-yoyaku-date').text(OC9L00209.toMMsDD(reserve.yoyakuDate));
  $('#OC9L00209-yoyaku-date').show();
  $('.OC9L00209-yoyaku-date-input').hide();
  $('#OC9L00209-yoyaku-time').text(OC9L00209.toHHcMM(reserve.yoyakuTime));
  $('#OC9L00209-yoyaku-time').show();
  $('#OC9L00209-yoyaku-time-input').hide();

  $('#OC9L00209-mokuteki').text(reserve.mokutekiNamePc || '');
  $('#OC9L00209-mokuteki').show();
  $('#OC9L00209-mokuteki-select').hide();
  $('#OC9L00209-nyusyukko').hide();
  $('#OC9L00209-nyusyukko-select').hide();
  $('#OC9L00209-nyusyukko-input').hide();

  $('#OC9L00209-workend-row').hide();
  $('#OC9L00209-delivery-row').hide();
  $('#OC9L00209-daisya-row').hide();
  $('#OC9L00209-memo-row').hide();

  // TODO: 将来バージョンで試乗車表示
};

/**
 * その他の予約(他システムで登録)を表示する
 * @param {Object} reserve - 予約情報
 */
OC9L00209.setReservationOther = function(reserve) {
  $('#OC9L00209-yoyaku-date').text(OC9L00209.toMMsDD(reserve.yoyakuDate));
  $('#OC9L00209-yoyaku-date').show();
  $('.OC9L00209-yoyaku-date-input').hide();
  $('#OC9L00209-yoyaku-time').text(OC9L00209.toHHcMM(reserve.yoyakuTime));
  $('#OC9L00209-yoyaku-time').show();
  $('#OC9L00209-yoyaku-time-input').hide();

  $('#OC9L00209-mokuteki').text(reserve.mokutekiNamePc || '');
  $('#OC9L00209-mokuteki').show();
  $('#OC9L00209-mokuteki-select').hide();
  $('#OC9L00209-nyusyukko').text(reserve.nyusyukkoName || '');
  $('#OC9L00209-nyusyukko').show();
  $('#OC9L00209-nyusyukko-select').hide();
  $('#OC9L00209-nyusyukko-input').hide();

  if (reserve.workEndDate || reserve.workEndTime) {
    $('#OC9L00209-workend-row').show();
    $('#OC9L00209-workend-date').text(OC9L00209.toMMsDD(reserve.workEndDate));
    $('#OC9L00209-workend-time').text(OC9L00209.toHHcMM(reserve.workEndTime));
  } else {
    $('#OC9L00209-workend-row').hide();
  }

  if (reserve.deliveryDate || reserve.deliveryTime) {
    $('#OC9L00209-delivery-row').show();
    $('#OC9L00209-delivery-date').text(OC9L00209.toMMsDD(reserve.deliveryDate));
    $('#OC9L00209-delivery-time').text(OC9L00209.toHHcMM(reserve.deliveryTime));
  } else {
    $('#OC9L00209-delivery-row').hide();
  }

  if (reserve.daisyaName) {
    $('#OC9L00209-daisya-row').show();
    $('#OC9L00209-daisya').text(reserve.daisyaName);
  } else {
    $('#OC9L00209-daisya-row').hide();
  }

  $('#OC9L00209-memo-row').hide();
};

/**
 * 洗車予約(当システム)を表示する
 * @param {Object} reserve - 予約情報
 */
OC9L00209.setReservationLCarWash = function(reserve) {
  // 予約日時
  $('#OC9L00209-yoyaku-date').text(OC9L00209.toMMsDD(reserve.yoyakuDate));
  $('#OC9L00209-yoyaku-date-input').val(OC9L00209.toYYYYsMMsDD(reserve.yoyakuDate));
  $('.OC9L00209-yoyaku-date-input').val(OC9L00209.toMMsDD(reserve.yoyakuDate));
  $('#OC9L00209-yoyaku-time').text(OC9L00209.toHHcMM(reserve.yoyakuTime));
  $('#OC9L00209-yoyaku-time-input').val(OC9L00209.toHHcMM(reserve.yoyakuTime));
  if (reserve.status == OC9L00209.STATUS_YOTEI && !OC9L00209.rttCd) {
    $('#OC9L00209-yoyaku-date').hide();
    $('.OC9L00209-yoyaku-date-input').show();
    $('#OC9L00209-yoyaku-time').hide();
    $('#OC9L00209-yoyaku-time-input').show();
  } else {
    $('#OC9L00209-yoyaku-date').show();
    $('.OC9L00209-yoyaku-date-input').hide();
    $('#OC9L00209-yoyaku-time').show();
    $('#OC9L00209-yoyaku-time-input').hide();
  }

  // 来店目的
  $('#OC9L00209-mokuteki').text(reserve.mokutekiNamePc || '');
  $('#OC9L00209-mokuteki-select').val(reserve.mokutekiCd);
  $('#OC9L00209-nyusyukko').text(reserve.nyusyukkoName || '');
  $('#OC9L00209-nyusyukko-select').val(reserve.nyusyukkoCd);
  if (reserve.status == OC9L00209.STATUS_YOTEI && OC9L00209.reservation.reserveList.length == 1) {
    $('#OC9L00209-mokuteki').hide();
    $('#OC9L00209-mokuteki-select').show();
    $('#OC9L00209-nyusyukko').hide();
    $('#OC9L00209-nyusyukko-input').hide();
    $('#OC9L00209-nyusyukko-select').show();
  } else {
    $('#OC9L00209-mokuteki').show();
    $('#OC9L00209-mokuteki-select').hide();
    $('#OC9L00209-nyusyukko').show();
    $('#OC9L00209-nyusyukko-select').hide();
    $('#OC9L00209-nyusyukko-input').hide();
  }

  if (reserve.workEndDate || reserve.workEndTime) {
    $('#OC9L00209-workend-row').show();
    $('#OC9L00209-workend-date').text(OC9L00209.toMMsDD(reserve.workEndDate));
    $('#OC9L00209-workend-time').text(OC9L00209.toHHcMM(reserve.workEndTime));
  } else {
    $('#OC9L00209-workend-row').hide();
  }

  if (reserve.deliveryDate || reserve.deliveryTime) {
    $('#OC9L00209-delivery-row').show();
    $('#OC9L00209-delivery-date').text(OC9L00209.toMMsDD(reserve.deliveryDate));
    $('#OC9L00209-delivery-time').text(OC9L00209.toHHcMM(reserve.deliveryTime));
  } else {
    $('#OC9L00209-delivery-row').hide();
  }

  $('#OC9L00209-daisya-row').hide();
  $('#OC9L00209-memo-row').hide();
};

/**
 * 商談予約(当システム)を表示する
 * @param {Object} reserve - 予約情報
 */
OC9L00209.setReservationLBusiness = function(reserve) {
  // 予約日時
  $('#OC9L00209-yoyaku-date').text(OC9L00209.toMMsDD(reserve.yoyakuDate));
  $('#OC9L00209-yoyaku-date-input').val(OC9L00209.toYYYYsMMsDD(reserve.yoyakuDate));
  $('.OC9L00209-yoyaku-date-input').val(OC9L00209.toMMsDD(reserve.yoyakuDate));
  $('#OC9L00209-yoyaku-time').text(OC9L00209.toHHcMM(reserve.yoyakuTime));
  $('#OC9L00209-yoyaku-time-input').val(OC9L00209.toHHcMM(reserve.yoyakuTime));
  if (reserve.status == OC9L00209.STATUS_YOTEI && !OC9L00209.rttCd) {
    $('#OC9L00209-yoyaku-date').hide();
    $('.OC9L00209-yoyaku-date-input').show();
    $('#OC9L00209-yoyaku-time').hide();
    $('#OC9L00209-yoyaku-time-input').show();
  } else {
    $('#OC9L00209-yoyaku-date').show();
    $('.OC9L00209-yoyaku-date-input').hide();
    $('#OC9L00209-yoyaku-time').show();
    $('#OC9L00209-yoyaku-time-input').hide();
  }

  $('#OC9L00209-mokuteki').text(reserve.mokutekiNamePc || '');
  $('#OC9L00209-mokuteki-select').val(reserve.mokutekiCd);
  $('#OC9L00209-nyusyukko').hide();
  $('#OC9L00209-nyusyukko-input').hide();
  $('#OC9L00209-nyusyukko-select').hide();
  if (reserve.status == OC9L00209.STATUS_YOTEI && OC9L00209.reservation.reserveList.length == 1) {
    $('#OC9L00209-mokuteki').hide();
    $('#OC9L00209-mokuteki-select').show();
  } else {
    $('#OC9L00209-mokuteki').show();
    $('#OC9L00209-mokuteki-select').hide();
  }

  if (reserve.workEndDate || reserve.workEndTime) {
    $('#OC9L00209-workend-row').show();
    $('#OC9L00209-workend-date').text(OC9L00209.toMMsDD(reserve.workEndDate));
    $('#OC9L00209-workend-time').text(OC9L00209.toHHcMM(reserve.workEndTime));
  } else {
    $('#OC9L00209-workend-row').hide();
  }

  $('#OC9L00209-delivery-row').hide();
  $('#OC9L00209-daisya-row').hide();

  $('#OC9L00209-memo-row').show();
  $('#OC9L00209-memo').val(reserve.memo || '');

  // TODO: 将来バージョンで試乗車表示
};

/**
 * その他の予約(当システム)を表示する
 * @param {Object} reserve - 予約情報
 */
OC9L00209.setReservationLOther = function(reserve) {
  // 予約日時
  $('#OC9L00209-yoyaku-date').text(OC9L00209.toMMsDD(reserve.yoyakuDate));
  $('#OC9L00209-yoyaku-date-input').val(OC9L00209.toYYYYsMMsDD(reserve.yoyakuDate));
  $('.OC9L00209-yoyaku-date-input').val(OC9L00209.toMMsDD(reserve.yoyakuDate));
  $('#OC9L00209-yoyaku-time').text(OC9L00209.toHHcMM(reserve.yoyakuTime));
  $('#OC9L00209-yoyaku-time-input').val(OC9L00209.toHHcMM(reserve.yoyakuTime));
  if (reserve.status == OC9L00209.STATUS_YOTEI && !OC9L00209.rttCd) {
    $('#OC9L00209-yoyaku-date').hide();
    $('.OC9L00209-yoyaku-date-input').show();
    $('#OC9L00209-yoyaku-time').hide();
    $('#OC9L00209-yoyaku-time-input').show();
  } else {
    $('#OC9L00209-yoyaku-date').show();
    $('.OC9L00209-yoyaku-date-input').hide();
    $('#OC9L00209-yoyaku-time').show();
    $('#OC9L00209-yoyaku-time-input').hide();
  }

  $('#OC9L00209-mokuteki').text(reserve.mokutekiNamePc || '');
  $('#OC9L00209-mokuteki-select').val(reserve.mokutekiCd);
  $('#OC9L00209-nyusyukko').hide();
  $('#OC9L00209-nyusyukko-input').hide();
  $('#OC9L00209-nyusyukko-select').hide();
  if (reserve.mokutekiCd == OC9L00209.MOKUTEKI_CD_OTHER) {
    $('#OC9L00209-nyusyukko-input').val(reserve.mokutekiNamePc || '');
  }
  if (reserve.status == OC9L00209.STATUS_YOTEI && OC9L00209.reservation.reserveList.length == 1) {
    $('#OC9L00209-mokuteki').hide();
    $('#OC9L00209-mokuteki-select').show();
    if (reserve.mokutekiCd == OC9L00209.MOKUTEKI_CD_OTHER) {
      $('#OC9L00209-nyusyukko-input').show();
    }
  } else {
    $('#OC9L00209-mokuteki').show();
    $('#OC9L00209-mokuteki-select').hide();
  }

  if (reserve.workEndDate || reserve.workEndTime) {
    $('#OC9L00209-workend-row').show();
    $('#OC9L00209-workend-date').text(OC9L00209.toMMsDD(reserve.workEndDate));
    $('#OC9L00209-workend-time').text(OC9L00209.toHHcMM(reserve.workEndTime));
  } else {
    $('#OC9L00209-workend-row').hide();
  }

  $('#OC9L00209-delivery-row').hide();
  $('#OC9L00209-daisya-row').hide();

  $('#OC9L00209-memo-row').show();
  $('#OC9L00209-memo').val(reserve.memo || '');
};

/**
 * 目的の変更に応じて画面表示を更新します。
 */
OC9L00209.changedMokuteki = function() {
  var mokuteki = $('#OC9L00209-mokuteki-select').val();
  switch (mokuteki) {
    case OC9L00209.MOKUTEKI_CD_CARWASH:
    case OC9L00209.MOKUTEKI_CD_CLEANING:
      $('#OC9L00209-nyusyukko-select').show();
      $('#OC9L00209-nyusyukko-input').hide();
      $('#OC9L00209-memo-row').hide();
      break;
    case OC9L00209.MOKUTEKI_CD_BUSINESS:
      $('#OC9L00209-nyusyukko-select').hide();
      $('#OC9L00209-nyusyukko-input').hide();
      $('#OC9L00209-memo-row').show();
      break;
    case OC9L00209.MOKUTEKI_CD_OTHER:
      $('#OC9L00209-nyusyukko-select').hide();
      $('#OC9L00209-nyusyukko-input').show();
      $('#OC9L00209-memo-row').show();
      break;
    default:
      $('#OC9L00209-nyusyukko-select').hide();
      $('#OC9L00209-nyusyukko-input').hide();
      $('#OC9L00209-memo-row').show();
      break;
  }

  if (OC9L00209.selectedReserve &&
    OC9L00209.selectedReserve.lYoyakuFlag == OC9L00209.LYOYAKU_MOKUTEKI_ONLY) {
    $('#OC9L00209-nyusyukko-select').hide();
  }

  OC9L00209.cdMokuteki = mokuteki;
  OC9L00209.kbMokuteki = OC9L00209.getMokutekiBunrui(mokuteki);

  // 来店受付詳細画面での来店目的変更
  if (typeof OC9L00212 == 'function' &&
    typeof OC9L00212.changeMokuteki == 'function') {
    OC9L00212.changeMokuteki(OC9L00209.getMokutekiBunrui(mokuteki));
  }
};

/**
 * 予約日の変更に応じて顧客情報部品に予約日を設定します。
 */
OC9L00209.changeYoyakuDate = function() {
  OC9L00209.setCustmerYoyakuDate($('#OC9L00209-yoyaku-date-input').val());
  OC9L00209.setYoyakuTimebox($('#OC9L00209-yoyaku-date-input').val());
};

/**
 * 顧客情報部品に予約日を設定します。
 * @param {string} yoyaku - 予約日
 */
OC9L00209.setCustmerYoyakuDate = function(yoyaku) {
  if (typeof OC9L00206 == 'function' &&
    typeof OC9L00206.setYoyakuDate == 'function') {
    OC9L00206.setYoyakuDate(yoyaku);
  }
  if (typeof OC9L00207 == 'function' &&
    typeof OC9L00207.setYoyakuDate == 'function') {
    OC9L00207.setYoyakuDate(yoyaku);
  }
};

/**
 * 予約時刻入力のテキストボックスを設定します。
 * @param {string} yoyaku - 予約日
 */
OC9L00209.setYoyakuTimebox = function(yoyaku) {
  var yd = new Date(yoyaku);
  var cd = new Date();
  var after = (yd.getFullYear() == cd.getFullYear() && yd.getMonth() == cd.getMonth() && yd.getDate() == cd.getDate());
  OC9L00221.setTimebox($('#OC9L00209-yoyaku-time-input'), OC9L00209.timeInterval, after);
};

/**
 * 予約情報の値を変更する
 */
OC9L00209.changeValue = function() {
  OC9L00209.changed = true;
};

/**
 * 予約情報を画面から取得します。
 * @return {Object} 予約情報
 */
OC9L00209.getReservation = function() {
  OC9L00209.updateReservationItem();

  if (typeof OC9L00206 == 'function') {
    if (OC9L00206.cstmrCd && OC9L00206.cstmrCd != 0) {
      for (var i = 0; i < OC9L00209.reservation.reserveList.length; i++) {
        OC9L00209.reservation.reserveList[i].cstmrCd = OC9L00206.cstmrCd;
        OC9L00209.reservation.reserveList[i].userCstmrCd = OC9L00206.userCstmrCd;
      }
    }
  }

  if (typeof OC9L00207 == 'function') {
    if (OC9L00207.vclCd && OC9L00207.vclCd != 0) {
      for (var i = 0; i < OC9L00209.reservation.reserveList.length; i++) {
        OC9L00209.reservation.reserveList[i].vclCd = OC9L00207.vclCd;
      }
    }
  }

  return OC9L00209.reservation;
};

/**
 * 予約情報1件を画面から取得します。
 */
OC9L00209.updateReservationItem = function() {
  var index = OC9L00209.selectedIndex;
  if (index >= 0 && index < OC9L00209.reservation.reserveList.length) {
    var reserve = OC9L00209.reservation.reserveList[index];
    reserve.checked = $('#OC9L00209-check').prop('checked');

    if (reserve.lYoyakuFlag == OC9L00209.LYOYAKU_OMOTENASHI ||
      reserve.lYoyakuFlag == OC9L00209.LYOYAKU_MOKUTEKI_ONLY) {
      reserve.mokutekiCd = $('#OC9L00209-mokuteki-select').val();
      if (reserve.mokutekiCd == OC9L00209.MOKUTEKI_CD_OTHER &&
        $('#OC9L00209-nyusyukko-input').val()) {
        reserve.mokutekiNamePc = $('#OC9L00209-nyusyukko-input').val();
      } else {
        reserve.mokutekiNamePc = OC9L00209.getMokutekiName(reserve.mokutekiCd);
      }
      reserve.memo = $('#OC9L00209-memo').val();
    }

    if (reserve.lYoyakuFlag == OC9L00209.LYOYAKU_OMOTENASHI) {
      reserve.yoyakuDate = OC9L00209.toYYYYMMDD($('#OC9L00209-yoyaku-date-input').val());
      reserve.yoyakuTime = OC9L00209.toHHMM($('#OC9L00209-yoyaku-time-input').val());
      if (reserve.mokutekiCd == OC9L00209.MOKUTEKI_CD_CARWASH ||
        reserve.mokutekiCd == OC9L00209.MOKUTEKI_CD_CLEANING) {
        reserve.nyusyukkoCd = $('#OC9L00209-nyusyukko-select').val();
      } else {
        reserve.nyusyukkoCd = '';
      }
    }
  }
};

/**
 * 洗車予約を変更します。
 */
OC9L00209.changeCarWashReserve = function() {
  if (OC9L00209.rttCd || OC9L00209.reservation.reserveList.length != 1) {
    // 来店受付画面では洗車予約を制御しない
    return;
  }
  OC9L00209.getReservation();
  var reserve = OC9L00209.reservation.reserveList[0];
  if (reserve.status != OC9L00209.STATUS_YOTEI) {
    // 来店予定以外では洗車予約を制御しない
    return;
  }

  if (OC9L00209.isCarWarshMokuteki(reserve.mokutekiCd) &&
    OC9L00209.isTimeValue(reserve.yoyakuTime)) {
    // 洗車枠を予約
    OC9L00209.showLoading();
    $.ajax({
      type: 'POST',
      url: OC9L00209.controllerPath + '/ReserveCarWash',
      data: {
        'kaisyaCd': reserve.kaisyaCd,
        'tenpoCd': reserve.tenpoCd,
        'yoyakuId': reserve.yoyakuId,
        'vclCd': reserve.vclCd,
        'yoyakuDate': reserve.yoyakuDate,
        'yoyakuTime': reserve.yoyakuTime,
      },
      success: function(msg) {
        if (msg.substr(0, 3) == 'OK:') {
          var endDate = msg.substr(3, 8);
          var endTime = msg.substr(11, 4);
          var res = OC9L00209.reservation.reserveList[0];
          res.deliveryDate = endDate;
          res.deliveryTime = endTime;
          res.workEndDate = endDate;
          res.workEndTime = endTime;
          OC9L00209.carWashReserveExists = true;
          OC9L00209.setReservationItem(0);
          OC9L00209.hideLoading();
        } else {
          console.error(msg);
          alert('洗車の予約に失敗: ' + msg);
          OC9L00209.hideLoading();
        }
      },
      error: function(XMLHttpRequest, textStatus, errorThrown) {
        console.error(XMLHttpRequest);
        alert('洗車の予約に失敗: ' + OC9L00209.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
        OC9L00209.hideLoading();
      }
    });
  } else if (OC9L00209.carWashReserveExists) {
    // 洗車予約をキャンセル
    OC9L00209.showLoading();
    $.ajax({
      type: 'POST',
      url: OC9L00209.controllerPath + '/CancelCarWash',
      data: {
        'kaisyaCd': reserve.kaisyaCd,
        'tenpoCd': reserve.tenpoCd,
        'yoyakuId': reserve.yoyakuId,
        'vclCd': reserve.vclCd,
      },
      success: function(msg) {
        if (msg == 'OK') {
          var res = OC9L00209.reservation.reserveList[0];
          res.deliveryDate = '';
          res.deliveryTime = '';
          res.workEndDate = '';
          res.workEndTime = '';
          OC9L00209.carWashReserveExists = false;
          OC9L00209.setReservationItem(0);
          OC9L00209.hideLoading();
        } else {
          console.error(msg);
          alert('洗車予約のキャンセルに失敗: ' + msg);
          OC9L00209.hideLoading();
        }
      },
      error: function(XMLHttpRequest, textStatus, errorThrown) {
        console.error(XMLHttpRequest);
        alert('洗車予約のキャンセルに失敗: ' + OC9L00209.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
        OC9L00209.hideLoading();
      }
    });
  }
};

/**
 * 予約情報がチェックされているか判定します。
 * @param {object} data - 予約情報
 * @return {boolean} 1件でもチェックされていればture。
 */
OC9L00209.isChecked = function(data) {
  for (var i = 0; i < data.reserveList.length; i++) {
    if (data.reserveList[i].checked ||
      data.reserveList[i].lYoyakuFlag == OC9L00209.LYOYAKU_MOKUTEKI_ONLY) {
      return true;
    }
  }
  return false;
};

/**
 * 来店目的が入力されているか判定します。
 * @param {object} data - 予約情報
 * @return {boolean} 1件でも未入力があればfalse。
 */
OC9L00209.isMokuteki = function(data) {
  for (var i = 0; i < data.reserveList.length; i++) {
    if (!data.reserveList[i].mokutekiNamePc) {
      return false;
    }
  }
  return true;
};

/**
 * 目的コードに対応した目的分類を取得します。
 * @param {string} mokutekiCd - 目的コード
 * @return {string} 目的分類
 */
OC9L00209.getMokutekiBunrui = function(mokutekiCd) {
  for (var i = 0; i < OC9L00209.reservation.mokutekiList.length; i++) {
    if (OC9L00209.reservation.mokutekiList[i].mokutekiCd == mokutekiCd) {
      return OC9L00209.reservation.mokutekiList[i].mokutekiBunrui;
    }
  }
  return '';
};

/**
 * 目的コードに対応した目的名を取得します。
 * @param {string} mokutekiCd - 目的コード
 * @return {string} 目的名
 */
OC9L00209.getMokutekiName = function(mokutekiCd) {
  for (var i = 0; i < OC9L00209.reservation.mokutekiList.length; i++) {
    if (OC9L00209.reservation.mokutekiList[i].mokutekiCd == mokutekiCd) {
      return OC9L00209.reservation.mokutekiList[i].mokutekiName;
    }
  }
  return '';
};

/**
 * 洗車予約を行うか判定します。
 * @param {string} mokutekiCd - 目的コード
 * @param {string} yoyakuTime - 予約時刻
 * @return {boolean} 洗車予約を行う場合は true。それ以外の場合は false。
 */
OC9L00209.isCarWarshReserve = function(mokutekiCd, yoyakuTime) {
  if (OC9L00209.isCarWarshMokuteki(mokutekiCd) &&
    OC9L00209.isTimeValue(yoyakuTime)) {
    return true;
  } else {
    return false;
  }
};

/**
 * 洗車の目的コードか判定します。
 * @param {string} mokutekiCd - 目的コード
 * @return {boolean} 洗車の場合は true。それ以外の場合は false。
 */
OC9L00209.isCarWarshMokuteki = function(mokutekiCd) {
  if (OC9L00209.getMokutekiBunrui(mokutekiCd) == OC9L00209.MOKUTEKI_BUNRUI_CARWASH) {
    return true;
  } else {
    return false;
  }
};

/**
 * 時刻が入力されているか判定します。
 * @param {string} time - 時刻
 * @return {boolean} 時刻に 0000 以外が入力されている場合は true。
 */
OC9L00209.isTimeValue = function(time) {
  if (time && time != '0000') {
    return true;
  } else {
    return false;
  }
};

/**
 * MM/DD形式の文字列に変換します。
 * @param {string} yyyymmdd - YYYYMMDD形式の文字列
 * @return {string} MM/DD形式の文字列
 */
OC9L00209.toMMsDD = function(yyyymmdd) {
  if (yyyymmdd && yyyymmdd.length >= 8) {
    return yyyymmdd.substr(4, 2) + '/' + yyyymmdd.substr(6, 2);
  }
  return '';
};

/**
 * YYYY/MM/DD形式の文字列に変換します。
 * @param {string} yyyymmdd - YYYYMMDD形式の文字列
 * @return {string} YYYY/MM/DD形式の文字列
 */
OC9L00209.toYYYYsMMsDD = function(yyyymmdd) {
  if (yyyymmdd && yyyymmdd.length >= 8) {
    return yyyymmdd.substr(0, 4) + '/' + yyyymmdd.substr(4, 2) + '/' + yyyymmdd.substr(6, 2);
  }
  return '';
};

/**
 * YYYYMMDD形式の文字列に変換します。
 * @param {string} yyyysmmsdd - YYYY/MM/DD形式の文字列
 * @return {string} YYYYMMDD形式の文字列
 */
OC9L00209.toYYYYMMDD = function(yyyysmmsdd) {
  if (yyyysmmsdd) {
    var items = yyyysmmsdd.split('/');
    if (items.length == 3) {
      return ('0000' + items[0]).slice(-4) +
        ('00' + items[1]).slice(-2) +
        ('00' + items[2]).slice(-2);
    }
    if (items.length == 2) {
      return (new Date()).getFullYear() +
        ('00' + items[0]).slice(-2) +
        ('00' + items[1]).slice(-2);
    }
  }
  return '';
};

/**
 * HH:MM形式の文字列に変換します。
 * @param {string} hhmm - HHMM形式の文字列
 * @return {string} HH:MM形式の文字列
 */
OC9L00209.toHHcMM = function(hhmm) {
  if (hhmm && hhmm.length >= 4) {
    return hhmm.substr(0, 2) + ':' + hhmm.substr(2, 2);
  }
  return '';
};

/**
 * HHMM形式の文字列に変換します。
 * @param {string} hhcmm - HH:MM形式の文字列
 * @return {string} HHMM形式の文字列
 */
OC9L00209.toHHMM = function(hhcmm) {
  if (hhcmm) {
    var items = hhcmm.split(':');
    if (items.length == 2) {
      return ('00' + items[0]).slice(-2) +
        ('00' + items[1]).slice(-2);
    }
    if (items.length == 1) {
      return ('00' + items[0]).slice(-2) + '00';
    }
  }
};

/**
 * ローディングアイコン表示
 */
OC9L00209.showLoading = function() {
  if (typeof SC9L10103 == 'function' &&
    typeof SC9L10103.showLoading == 'function') {
    SC9L10103.showLoading();
  }
};

/**
 * ローディングアイコン非表示
 */
OC9L00209.hideLoading = function() {
  if (typeof SC9L10103 == 'function' &&
    typeof SC9L10103.hideLoading == 'function') {
    SC9L10103.hideLoading();
  }
};

$(function() {
  /**
   * 目的の変更に応じて画面を更新
   */
  $('#OC9L00209-mokuteki-select').change(function() {
    OC9L00209.changedMokuteki();
    OC9L00209.changeCarWashReserve();
    OC9L00209.changeValue();
  });

  /**
   * 予約日を変更
   */
  $('#OC9L00209-yoyaku-date-input').change(function() {
    OC9L00209.changeYoyakuDate();
    OC9L00209.changeCarWashReserve();
    OC9L00209.changeValue();
  });

  /**
   * 予約日の初期化
   */
  $('#OC9L00209-yoyaku-date-input').datepicker(
    'option', 'altFormat', 'mm/dd');
  $('.OC9L00209-yoyaku-date-input').hide();

  /**
   * 予約時刻を変更
   */
  $('#OC9L00209-yoyaku-time-input').change(function() {
    OC9L00209.changeCarWashReserve();
    OC9L00209.changeValue();
  });

  /**
   * 入出庫を変更
   */
  $('#OC9L00209-nyusyukko-select').change(function() {
    OC9L00209.changeValue();
  });

  /**
   * その他の活動目的を変更
   */
  $('#OC9L00209-nyusyukko-input').change(function() {
    OC9L00209.changeValue();
  });

  /**
   * メモを変更
   */
  $('#OC9L00209-memo').change(function() {
    OC9L00209.changeValue();
  });

  /**
   * 前の予約情報を表示
   */
  $('#OC9L00209-prev').click(function() {
    OC9L00209.updateReservationItem();
    OC9L00209.setReservationItem(OC9L00209.selectedIndex - 1);
  });

  /**
   * 次の予約情報を表示
   */
  $('#OC9L00209-next').click(function() {
    OC9L00209.updateReservationItem();
    OC9L00209.setReservationItem(OC9L00209.selectedIndex + 1);
  });

  /**
   * 時刻入力の制御
   */
  OC9L00221.setTimebox($('#OC9L00209-yoyaku-time-input'), 15, false);
});

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
OC9L00209.getAjaxErrorMessage = function(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};

/**
 * SMBのメイン画面を開きます。
 * @param {string} smbUrl - SMBのメイン画面URL
 */
OC9L00209.openSmbWindow = function(smbUrl) {
  if (smbUrl) {
    window.open(smbUrl, 'popupSmb', 'width=400, height=300, menubar=no, toolbar=no, scrollbars=yes');
  }
};
