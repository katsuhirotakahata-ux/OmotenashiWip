/**
 * @fileoverview 情報共通部品 - お客様情報関連で利用するJavaScript
 */

OC9L00206 = function() {
};

/**
 * お客様情報を管理するコントローラへのパスを設定します。
 * @param {string} path - コントローラのパス
 */
OC9L00206.setControllerPath = function(path) {
  OC9L00206.controllerPath = path;
};

/**
 * お客様情報を管理するコントローラへのパス
 */
OC9L00206.controllerPath = 'OC9L00206';

/**
 * 対象データの会社コード
 */
OC9L00206.kaisyaCd = '';

/**
 * 対象データの店舗コード
 */
OC9L00206.tenpoCd = '';

/**
 * 対象データの車両ID
 */
OC9L00206.vclCd = 0;

/**
 * 対象データの顧客ID
 */
OC9L00206.cstmrCd = 0;

/**
 * 対象データの利用者顧客ID
 */
OC9L00206.userCstmrCd = 0;

/**
 * 対象データの来店通知ID
 */
OC9L00206.rttCd = 0;

/**
 * データが更新されたか管理するフラグ
 */
OC9L00206.changed = false;

/**
 * お客様情報のご家族で選択されているご家族情報
 * @type {Object}
 */
OC9L00206.selectedFamily = null;

/**
 * お客様情報のご家族のリスト作成件数。
 * リストの行単位でユニークなIDを生成するために利用する
 * @type {number}
 */
OC9L00206.familyListCount = 0;

/**
 * お客様情報
 */
OC9L00206.person = null;

/**
 * 担当者リスト
 */
OC9L00206.staffList = new Array();

/**
 * 誕生日マークの表示基準となる予約日
 */
OC9L00206.yoyakuDate = new Date();

/**
 * お客様情報を読み込みます。
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @param {number} rttCd - 来店通知ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00206.load = function(kaisyaCd, tenpoCd, vclCd, cstmrCd, rttCd) {
  OC9L00206.kaisyaCd = kaisyaCd;
  OC9L00206.tenpoCd = tenpoCd;
  OC9L00206.vclCd = vclCd;
  OC9L00206.cstmrCd = cstmrCd;
  OC9L00206.rttCd = rttCd;
  var dfd = new jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00206.controllerPath + '/Load',
    data: {
      'kaisyaCd': kaisyaCd,
      'tenpoCd': tenpoCd,
      'vclCd': vclCd,
      'cstmrCd': cstmrCd,
      'rttCd': rttCd
    },
    success: function(data) {
      OC9L00206.setPerson(data);
      dfd.resolve();

      $.ajax({
        type: 'POST',
        url: OC9L00206.controllerPath + '/LoadOtherTab',
        data: {
          'kaisyaCd': kaisyaCd,
          'tenpoCd': tenpoCd,
          'vclCd': vclCd,
          'cstmrCd': cstmrCd
        },
        success: function(data) {
          OC9L00206.setOtherTab(data);
        },
        error: function(XMLHttpRequest, textStatus, errorThrown) {
          console.error(XMLHttpRequest);
          dfd.reject('お客様情報の読み込みに失敗: ' + OC9L00206.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
        }
      });
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('お客様情報の読み込みに失敗: ' + OC9L00206.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
};

/**
 * お客様情報を設定します。
 * @param {object} data - お客様情報
 * @param {string} kaisyaCd - 会社コード
 * @param {string} tenpoCd - 店舗コード
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 * @param {number} rttCd - 来店通知ID
 */
OC9L00206.setData = function(data, kaisyaCd, tenpoCd, vclCd, cstmrCd, rttCd) {
  OC9L00206.kaisyaCd = kaisyaCd;
  OC9L00206.tenpoCd = tenpoCd;
  OC9L00206.vclCd = vclCd;
  OC9L00206.cstmrCd = cstmrCd;
  OC9L00206.rttCd = rttCd;

  OC9L00206.setPerson(data);

  $.ajax({
    type: 'POST',
    url: OC9L00206.controllerPath + '/LoadOtherTab',
    data: {
      'kaisyaCd': kaisyaCd,
      'tenpoCd': tenpoCd,
      'vclCd': vclCd,
      'cstmrCd': cstmrCd
    },
    success: function(data) {
      OC9L00206.setOtherTab(data);
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('お客様情報の読み込みに失敗: ' + OC9L00206.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
};

/**
 * お客様情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00206.commit = function() {
  var dfd = new jQuery.Deferred();
  var data = OC9L00206.getPerson();
  if ((data.holder.meiKana || data.holder.name) && !data.holder.seiKana &&
    $('#OC9L00206-holder-sei-kana-input').is(':visible')) {
    dfd.reject('お客様名のカナ姓を入力してください。');
    return dfd.promise();
  }
  if ((data.user.meiKana || data.user.name) && !data.user.seiKana &&
    $('#OC9L00206-user-sei-kana-input').is(':visible')) {
    dfd.reject('使用者のカナ姓を入力してください。');
    return dfd.promise();
  }
  if (OC9L00206.changed) {
    var result = $.ajax({
      type: 'POST',
      url: OC9L00206.controllerPath + '/Commit',
      contentType: 'application/json',
      data: JSON.stringify(data),
      success: function(msg) {
        if (msg.substr(0, 3) == 'OK:') {
          // 採番された顧客IDを受け取り、車両情報部品へ伝える
          var cstmrCds = msg.slice(3).split(',');
          OC9L00206.cstmrCd = cstmrCds[0];
          OC9L00206.userCstmrCd = cstmrCds[1];
          OC9L00206.person.holder.cstmrCd = cstmrCds[0];
          OC9L00206.person.user.cstmrCd = cstmrCds[1];
          if (typeof OC9L00207 == 'function') {
            if (typeof OC9L00207.setCstmrCd == 'function') {
              OC9L00207.setCstmrCd(cstmrCds[0], cstmrCds[1]);
            }
          }
          dfd.resolve();
        } else {
          console.error(msg);
          dfd.reject('お客様情報の保存に失敗: ' + msg);
        }
      },
      error: function(XMLHttpRequest, textStatus, errorThrown) {
        console.error(XMLHttpRequest);
        dfd.reject('お客様情報の保存に失敗: ' + OC9L00206.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      }
    });
  } else {
    dfd.resolve();
  }
  return dfd.promise();
};

/**
 * お客様情報の入力を制御します。
 * @param {boolean} readOnly - true の場合は読み込み専用。false なら編集可能
 */
OC9L00206.setReadOnly = function(readOnly) {
  if (readOnly) {
    $('#OC9L00206-holder-kana').show();
    $('#OC9L00206-holder-sei-kana-input').hide();
    $('#OC9L00206-holder-mei-kana-input').hide();
    $('#OC9L00206-holder-name').show();
    $('#OC9L00206-holder-name-input').hide();

    $('#OC9L00206-user-kana').show();
    $('#OC9L00206-user-sei-kana-input').hide();
    $('#OC9L00206-user-mei-kana-input').hide();
    $('#OC9L00206-user-name').show();
    $('#OC9L00206-user-name-input').hide();
    $('.OC9L00206-user-edit').show();

    $('#OC9L00206-staff').show();
    $('#OC9L00206-staff-select').hide();

    $('#OC9L00206-tel-no').show();
    $('#OC9L00206-tel-no-input').hide();
    $('#OC9L00206-keitai-no').show();
    $('#OC9L00206-keitai-no-input').hide();
  } else {
    $('#OC9L00206-user-kana').hide();
    $('#OC9L00206-user-sei-kana-input').show();
    $('#OC9L00206-user-mei-kana-input').show();
    $('#OC9L00206-user-name').hide();
    $('#OC9L00206-user-name-input').show();
    $('.OC9L00206-user-edit').hide();

    if (OC9L00206.cstmrCd == OC9L00206.userCstmrCd && !OC9L00206.person.holder.dcstmrCd) {
      //基幹顧客でなく名義人・利用者が同一の場合は利用者は初期状態では編集不可
      $('#OC9L00206-user-kana').show();
      $('#OC9L00206-user-sei-kana-input').hide();
      $('#OC9L00206-user-mei-kana-input').hide();
      $('#OC9L00206-user-name').show();
      $('#OC9L00206-user-name-input').hide();
      $('.OC9L00206-user-edit').show();
    }

    if (OC9L00206.person && OC9L00206.person.staff && OC9L00206.person.staff.tenpoCd != OC9L00206.tenpoCd) {
      // 他店舗の担当者の場合は変更不可
      $('#OC9L00206-staff').show();
      $('#OC9L00206-staff-select').hide();
    } else {
      $('#OC9L00206-staff').hide();
      $('#OC9L00206-staff-select').show();
    }

    if (OC9L00206.person && !OC9L00206.person.holder.dcstmrCd) {
      // 基幹顧客でない場合にのみ名義人・電話番号を編集可能
      $('#OC9L00206-holder-kana').hide();
      $('#OC9L00206-holder-sei-kana-input').show();
      $('#OC9L00206-holder-mei-kana-input').show();
      $('#OC9L00206-holder-name').hide();
      $('#OC9L00206-holder-name-input').show();

      $('#OC9L00206-tel-no').hide();
      $('#OC9L00206-tel-no-input').show();
      $('#OC9L00206-keitai-no').hide();
      $('#OC9L00206-keitai-no-input').show();
    }
  }
};

/**
 * 誕生日マークの表示基準となる予約日を設定します。
 * @param {string} yoyaku - 予約日
 */
OC9L00206.setYoyakuDate = function(yoyaku) {
  if (yoyaku) {
    OC9L00206.yoyakuDate = new Date(yoyaku);
    OC9L00206.updateBirthdayMark();
  }
};

/**
 * お客様情報を画面に設定します。
 * @param {Object} data - お客様情報
 */
OC9L00206.setPerson = function(data) {
  OC9L00206.person = data;
  OC9L00206.staffList = data.staffList;
  OC9L00206.userCstmrCd = data.user.cstmrCd;

  // お客様情報を設定
  $('#OC9L00206-tb1').addClass(OC9L00206.DATA_EXSITS_TAB_CLASS);
  $('#OC9L00206-holder-kana').text(
    OC9L00206.getText(data.holder.seiKana) + ' ' +
    OC9L00206.getText(data.holder.meiKana));
  $('#OC9L00206-holder-sei-kana-input').val(OC9L00206.getText(data.holder.seiKana));
  $('#OC9L00206-holder-mei-kana-input').val(OC9L00206.getText(data.holder.meiKana));
  $('#OC9L00206-holder-name').text(OC9L00206.getText(data.holder.name));
  $('#OC9L00206-holder-name-input').val(OC9L00206.getText(data.holder.name));

  $('#OC9L00206-user-kana').text(
    OC9L00206.getText(data.user.seiKana) + ' ' +
    OC9L00206.getText(data.user.meiKana));
  $('#OC9L00206-user-sei-kana-input').val(OC9L00206.getText(data.user.seiKana));
  $('#OC9L00206-user-mei-kana-input').val(OC9L00206.getText(data.user.meiKana));
  $('#OC9L00206-user-name').text(OC9L00206.getText(data.user.name));
  $('#OC9L00206-user-name-input').val(OC9L00206.getText(data.user.name));

  if (OC9L00206.cstmrCd == OC9L00206.userCstmrCd && !data.holder.dcstmrCd) {
    $('#OC9L00206-user-kana').text('');
    $('#OC9L00206-user-sei-kana-input').val('');
    $('#OC9L00206-user-mei-kana-input').val('');
    $('#OC9L00206-user-name').text('');
    $('#OC9L00206-user-name-input').val('');
  }

  if (data.kaoImgPath) {
    $('#OC9L00206-kao-img').attr('src', data.kaoImgPath);
  } else {
    $('#OC9L00206-kao-img').attr('src', $('#OC9L00206-no-img').val());
  }

  $('#OC9L00206-staff').text('');
  var staffSelect = $('#OC9L00206-staff-select');
  staffSelect.find('option').remove();
  staffSelect.append($('<option value=""></option>'));
  for (var i = 0; i < data.staffList.length; i++) {
    var option = '<option value="' + data.staffList[i].staffCd + '"';
    if (data.staffList[i].staffCd == data.holder.staffCd) {
      option = option + ' selected';
      $('#OC9L00206-staff').text(OC9L00206.getDispStaffName(data.staffList[i].staffName, data.staffList[i].pairStaffName));
    }
    option = option + '>' + OC9L00206.getDispStaffName(data.staffList[i].staffName, data.staffList[i].pairStaffName) + '</option>';
    staffSelect.append($(option));
  }
  if (data.staff) {
    $('#OC9L00206-staff').text(OC9L00206.getDispStaffName(data.staff.staffName, data.staff.pairStaffName));
  }
  if (data.service) {
    $('#OC9L00206-service-head').text('サービス');
    $('#OC9L00206-service-name').text(data.service);
  } else {
    $('#OC9L00206-service-head').text('');
    $('#OC9L00206-service-name').text('');
  }

  $('#OC9L00206-tel-no').text(OC9L00206.getText(data.holder.telNo));
  $('#OC9L00206-tel-no-input').val(OC9L00206.getText(data.holder.telNo));
  $('#OC9L00206-keitai-no').text(OC9L00206.getText(data.holder.keitaiNo));
  $('#OC9L00206-keitai-no-input').val(OC9L00206.getText(data.holder.keitaiNo));

  if (data.holder.cstmrCd != 0 && (data.holder.dcstmrCd)) {
    // 基幹顧客情報を表示
    $('#OC9L00206-kounyu-tenpo-head').text('購入店舗');
    $('#OC9L00206-kounyu-tenpo').text(OC9L00206.getText(data.storeName));

    if (data.holder.yobiValue1 || data.holder.yobiValue2) {
      $('.OC9L00206-yobi').show();
      $('#OC9L00206-yobi-title1').text(OC9L00206.getText(data.holder.yobiTitle1));
      $('#OC9L00206-yobi-value1').text(OC9L00206.getText(data.holder.yobiValue1));
      $('#OC9L00206-yobi-title2').text(OC9L00206.getText(data.holder.yobiTitle2));
      $('#OC9L00206-yobi-value2').text(OC9L00206.getText(data.holder.yobiValue2));
    } else {
      $('.OC9L00206-yobi').hide();
    }
  } else {
    // 基幹顧客情報は非表示
    $('#OC9L00206-kounyu-tenpo-head').text('');
    $('#OC9L00206-kounyu-tenpo').text('');
    $('.OC9L00206-yobi').hide();
  }

  // 家族情報をクリア
  $('#OC9L00206-tb2').removeClass(OC9L00206.DATA_EXSITS_TAB_CLASS);
  $('#OC9L00206-family-list').find('tr:gt(0)').remove();
  OC9L00206.updateBirthdayMark();

  if (data.holder.cstmrCd != 0) {
    // 既存データの表示
    OC9L00206.setReadOnly(data.holder.dcstmrCd);
    OC9L00206.changed = false;
  } else {
    // 新規データ登録
    OC9L00206.setReadOnly(false);
    OC9L00206.changed = true;
  }
  OC9L00206.adjustTabSize();
};

/**
 * お客様情報の他タブ情報を画面に設定します。
 * @param {Object} data - お客様情報
 */
OC9L00206.setOtherTab = function(data) {
  // 家族情報を設定
  $('#OC9L00206-tb2').removeClass(OC9L00206.DATA_EXSITS_TAB_CLASS);
  $('#OC9L00206-family-list').find('tr:gt(0)').remove();
  if (data.anniversaries.length > 0) {
    $('#OC9L00206-tb2').addClass(OC9L00206.DATA_EXSITS_TAB_CLASS);
  }
  for (var i = 0; i < data.anniversaries.length; i++) {
    OC9L00206.addFamily(data.anniversaries[i]);
  }
  OC9L00206.updateBirthdayMark();
};

/**
 * お客様情報を画面から取得します。
 * @return {Object} お客様情報
 */
OC9L00206.getPerson = function() {
  var data = OC9L00206.person;
  if (data == null) {
    data = new Object();
  }

  data.kaisyaCd = OC9L00206.kaisyaCd;
  data.vclCd = OC9L00206.vclCd;
  data.rttCd = OC9L00206.rttCd;
  data.yoyakuDate = OC9L00206.getDateText(OC9L00206.yoyakuDate);
  data.holder.cstmrCd = OC9L00206.cstmrCd;

  data.holder.seiKana = $('#OC9L00206-holder-sei-kana-input').val();
  data.holder.meiKana = $('#OC9L00206-holder-mei-kana-input').val();
  data.holder.name = $('#OC9L00206-holder-name-input').val();

  data.user.seiKana = $('#OC9L00206-user-sei-kana-input').val();
  data.user.meiKana = $('#OC9L00206-user-mei-kana-input').val();
  data.user.name = $('#OC9L00206-user-name-input').val();

  if (OC9L00206.person && OC9L00206.person.staff && OC9L00206.person.staff.tenpoCd != OC9L00206.tenpoCd) {
    // 他店舗の担当者の場合は変更不可
  } else {
    data.holder.staffCd = $('#OC9L00206-staff-select').val();
    if (data.holder.staffCd) {
      data.holder.staffTenpoCd = OC9L00206.tenpoCd;
    }
  }

  data.holder.telNo = $('#OC9L00206-tel-no-input').val();
  data.holder.keitaiNo = $('#OC9L00206-keitai-no-input').val();

  return data;
};

/**
 * タブサイズを調整する
 */
OC9L00206.adjustTabSize = function() {
  // お客様情報のタブサイズ調整
  var h = $('#OC9L00206-tab').innerHeight() - $('#OC9L00206-tb1').outerHeight(true) - 11;
  $('#OC9L00206-tc1').height(h);
  $('#OC9L00206-tc2').height(h);
  $('#OC9L00206-tc3').height(h);
  $('#OC9L00206-tc4').height(h);
};

/**
 * データが存在することを示すクラス名
 * @const {string}
 */
OC9L00206.DATA_EXSITS_TAB_CLASS = 'data-exists-tab';

/**
 * 選択されたリストの行であることを示すクラス名
 * @const {string}
 */
OC9L00206.SELECTED_LIST_ROW = 'common-details-selected-list-row';

/**
 * 誕生日マークを非表示にするクラス名
 * @const {string}
 */
OC9L00206.HIDE_BIRTHDAY_MARK = 'common-details-hide-birthday-mark';

/**
 * 一週間を示すミリ秒
 * @const {number}
 */
OC9L00206.ONE_WEEK_MILLISECONDS = 1000 * 60 * 60 * 24 * 7;

/**
 * 文字列を取得します。
 * @param {string} str - 対象データ
 * @return {string} 文字列。nullの場合は''を戻す
 */
OC9L00206.getText = function(str) {
  if (str) {
    return str;
  } else {
    return '';
  }
};

/**
 * 日付の文字列を取得します。
 * @param {Date} date - 対象日付
 * @return {string} yyyy/mm/dd にフォーマットされた文字列
 */
OC9L00206.getDateText = function(date) {
  return date.getFullYear() + '/' + ('0' + (date.getMonth() + 1)).slice(-2) + '/' + ('0' + date.getDate()).slice(-2);
};

/**
 * お客様情報の値を変更する
 */
OC9L00206.changeValue = function() {
  OC9L00206.changed = true;
};

/**
 * 表示用の担当者名を取得します。
 */
OC9L00206.getDispStaffName = function(staffName, pairStaffName) {
  if (pairStaffName) {
    return staffName + ' (' + OC9L00206.getLastName(pairStaffName) + ')';
  } else {
    return staffName;
  }
};

/**
 * 苗字を取得します。
 */
OC9L00206.getLastName = function(name) {
  if (name) {
    var i = name.indexOf(' ');
    if (i > 0) {
      return name.substr(0, i);
    }
    i = name.indexOf('　');
    if (i > 0) {
      return name.substr(0, i);
    }
  }
  return name;
};

/**
 * お客様情報のご家族のリストに行を追加する
 * @param {Object} family - ご家族情報
 */
OC9L00206.addFamily = function(family) {
  OC9L00206.familyListCount++;
  var trId = 'OC9L00206FamilyRow' + OC9L00206.familyListCount;
  var tr = $('<tr></tr>');
  tr.attr('id', trId);
  tr.append(OC9L00206.createTextCol('OC9L00206-family-name', family.name));
  tr.append(OC9L00206.createTextCol('OC9L00206-family-relation', family.relation));
  tr.append(OC9L00206.createTextCol('OC9L00206-family-event', family.event));
  tr.append(OC9L00206.createTextCol('OC9L00206-family-date', family.date));
  tr.on('click', OC9L00206.clickFamilyRow);
  $('#OC9L00206-family-list').append(tr);
};

/**
 * お客様情報のご家族のリストの一行からご家族情報を取得する
 * @param {Element} tr - お客様情報のご家族のリストの一行
 * @return {Object} ご家族情報
 */
OC9L00206.getFamilyFromTr = function(tr) {
  var cells = tr.children();
  var family = new Object();
  family.id = tr.attr('id');
  family.name = cells.eq(0).text();
  family.relation = cells.eq(1).text();
  family.event = cells.eq(2).text();
  family.date = cells.eq(3).text();
  return family;
};

/**
 * お客様情報のご家族で行をクリック（選択）する
 * @this {tr}
 */
OC9L00206.clickFamilyRow = function() {
  $(this).addClass(OC9L00206.SELECTED_LIST_ROW);
  var family = OC9L00206.getFamilyFromTr($(this));
  if (OC9L00206.selectedFamily != null && OC9L00206.selectedFamily.id != family.id) {
    $('#' + OC9L00206.selectedFamily.id).removeClass(OC9L00206.SELECTED_LIST_ROW);
  }
  OC9L00206.selectedFamily = family;
};

/**
 * 誕生日マークの表示を更新する
 */
OC9L00206.updateBirthdayMark = function() {
  if (OC9L00206.isBirthdayWithinOneWeek()) {
    $('#OC9L00206-birthday').removeClass(OC9L00206.HIDE_BIRTHDAY_MARK);
  } else {
    $('#OC9L00206-birthday').addClass(OC9L00206.HIDE_BIRTHDAY_MARK);
  }
};

/**
 * 一週間以内に誕生日があるか判定する
 * @return {boolean} 一週間以内に誕生日がある場合は true
 */
OC9L00206.isBirthdayWithinOneWeek = function() {
  var re = false;
  $('#OC9L00206-family-list').find('tr:gt(0)').each(function(index, tr) {
    var family = OC9L00206.getFamilyFromTr($(tr));
    if (family.event == '誕生日') {
      if (OC9L00206.isWithinOneWeek(family.date)) {
        re = true;
      }
    }
  });
  return re;
};

/**
 * 一週間以内か判定する
 * @param {string} date - 判定する日付
 * @return {boolean} 一週間以内の場合は true
 */
OC9L00206.isWithinOneWeek = function(date) {
  var ndt = OC9L00206.yoyakuDate;
  var bdt = new Date(date);
  var nd = new Date(ndt.getFullYear(), ndt.getMonth(), ndt.getDate());
  var bd = new Date(ndt.getFullYear(), bdt.getMonth(), bdt.getDate());
  if (nd.getMonth() == 0 && bd.getMonth() == 11) {
    bd.setFullYear(bd.getFullYear() - 1);
  }
  if (bd - nd < -OC9L00206.ONE_WEEK_MILLISECONDS) {
    bd.setFullYear(bd.getFullYear() + 1);
  }
  if (bd - nd <= OC9L00206.ONE_WEEK_MILLISECONDS) {
    return true;
  }
  return false;
};

/**
 * 購入履歴のリストに行を追加する
 * @param {Object} purchase - 購入履歴情報
 */
OC9L00206.addPurchase = function(purchase) {
  var tr = $('<tr></tr>');
  tr.append(createTextCol(null, purchase.date));
  tr.append(createTextCol(null, purchase.content));
  $('#OC9L00206-purchase-list').append(tr);
};

/**
 * 来店履歴のリストに行を追加する
 * @param {Objet} visit - 来店履歴情報
 */
OC9L00206.addVisit = function(visit) {
  var tr = $('<tr></tr>');
  tr.append(createTextCol(null, visit.date));
  tr.append(createTextCol(null, visit.mokuteki));
  $('#OC9L00206-visit-list').append(tr);
};

/**
 * テキスト表示の列を生成する
 * @param {string} className - 設定するクラス名
 * @param {string} value - 設定する値
 * @return {Element} 生成した列要素
 */
OC9L00206.createTextCol = function(className, value) {
  var td = $('<td></td>');
  if (className) {
    td.addClass(className);
  }
  td.text(value);
  return td;
};

/**
 * テキスト入力の列を生成する
 * @param {string} className - 設定するクラス名
 * @param {string} value - 設定する値
 * @param {boolean} readonly - 読み取り専用
 * @param {Function} fn - 値変更時のコールバック関数
 * @return {Element} 生成した列要素
 */
OC9L00206.createInputTextCol = function(className, value, readonly, fn) {
  var text = $('<input type=text />');
  if (className) {
    text.addClass(className);
  }
  text.val(value);
  if (readonly) {
    text.attr('readonly', true);
  }
  if (fn) {
    text.change(fn);
  }
  var td = $('<td></td>');
  td.append(text);
  return td;
};

/**
 * 電話番号変換の制御フラグ
 */
OC9L00206.telephoneNumberMode = true;

/**
 * 入力を電話番号のみに制御します。
 * @param {string} id - 制御対象のID
 * @param {number} maxLength - 最大文字数
 */
OC9L00206.onlyTelephoneNumber = function(id, maxLength) {
  var text = $('#' + id);

  // 日本語入力中は制御しない
  text.on('compositionstart', function() {
    OC9L00206.telephoneNumberMode = false;
  });

  // 日本語入力確定で電話番号変換を行う
  text.on('compositionend', function() {
    OC9L00206.telephoneNumberMode = true;
    OC9L00206.convertTelephoneNumber(this, maxLength);
  });

  // 日本語入力中でない文字入力で電話番号変換を行う
  text.on('keyup', function() {
    if (OC9L00206.telephoneNumberMode) {
      OC9L00206.convertTelephoneNumber(this, maxLength);
    }
  });

  // フォーカス喪失時は必ず電話番号変換を行う
  text.on('blur', function() {
    OC9L00206.convertTelephoneNumber(this, maxLength);
  });
};

/**
 * 電話番号変換でハイフンに変換する対象文字
 */
OC9L00206.haihun = 'ー―－‐ｰ';

/**
 * 入力された文字列を電話番号変換します。
 * @param {Object} text - 対象のテキストボックス
 * @param {number} maxLength - 最大文字数
 */
OC9L00206.convertTelephoneNumber = function(text, maxLength) {
  var s = $(text).val();

  // 全角数字を半角数字に変換
  s = s.replace(/[０-９]/g, function(s) {
    return String.fromCharCode(s.charCodeAt(0) - 0xFEE0);
  });

  // ハイフンへの変換
  var tel = '';
  for (var i = 0; i < s.length; i++) {
    var c = s.charAt(i);
    var pos = OC9L00206.haihun.indexOf(c, 0);
    if (pos == -1) {
      tel += c;
    } else {
      tel += '-';
    }
  }

  // 数字ハイフン以外を削除
  tel = tel.replace(/[^0-9\-]/g, '');

  if (tel.length > maxLength) {
    tel = tel.substr(0, maxLength);
  }

  if ($(text).val() != tel) {
    var cp = text.selectionStart;
    $(text).val(tel);
    text.setSelectionRange(cp, cp);
  }
};

$(function() {
  // タブの生成
  $('#OC9L00206-tab').tabs();

  /**
   * ウィンドウサイズ変更時に各要素のサイズを調整
   */
  $(window).on('load resize', function() {
    OC9L00206.adjustTabSize();
  });

  /**
   * 画像読み込み失敗時にNoImage画像を表示
   */
  $('#OC9L00206-kao-img').error(function() {
    $(this).attr('src', $('#OC9L00206-no-img').val());
  });

  /**
   * 使用者を編集可能にします。
   */
  $('.OC9L00206-user-edit').click(function() {
    $('.OC9L00206-user-edit').hide();
    $('#OC9L00206-user-kana').hide();
    $('#OC9L00206-user-sei-kana-input').show();
    $('#OC9L00206-user-mei-kana-input').show();
    $('#OC9L00206-user-name').hide();
    $('#OC9L00206-user-name-input').show();
  });

  /**
   * 担当者を変更
   */
  $('#OC9L00206-staff-select').change(function() {
    OC9L00206.changeValue();
  });

  /**
   * 名義人姓カナを変更
   */
  $('#OC9L00206-holder-sei-kana-input').change(function() {
    OC9L00206.changeValue();
  });

  /**
   * 名義人名カナを変更
   */
  $('#OC9L00206-holder-mei-kana-input').change(function() {
    OC9L00206.changeValue();
  });

  /**
   * 名義人名漢字を変更
   */
  $('#OC9L00206-holder-name-input').change(function() {
    OC9L00206.changeValue();
  });

  /**
   * 使用者姓カナを変更
   */
  $('#OC9L00206-user-sei-kana-input').change(function() {
    OC9L00206.changeValue();
  });

  /**
   * 使用者名カナを変更
   */
  $('#OC9L00206-user-mei-kana-input').change(function() {
    OC9L00206.changeValue();
  });

  /**
   * 使用者名漢字を変更
   */
  $('#OC9L00206-user-name-input').change(function() {
    OC9L00206.changeValue();
  });

  // 半角カナの入力制御
  Common.setKanabox($('#OC9L00206-holder-sei-kana-input'), 30);
  Common.setKanabox($('#OC9L00206-holder-mei-kana-input'), 30);
  Common.setKanabox($('#OC9L00206-user-sei-kana-input'), 30);
  Common.setKanabox($('#OC9L00206-user-mei-kana-input'), 30);

  // 電話番号の入力制御
  OC9L00206.onlyTelephoneNumber('OC9L00206-tel-no-input', 20);
  OC9L00206.onlyTelephoneNumber('OC9L00206-keitai-no-input', 13);
});

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
OC9L00206.getAjaxErrorMessage = function(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};
