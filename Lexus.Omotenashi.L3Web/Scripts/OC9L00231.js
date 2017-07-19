/**
 * @fileoverview 施設予約で利用するJavaScript
 */

/**
 * 施設予約を初期化します。
 * @param {string} id - 施設予約コントロールのID
 * @param {object} reservationDate - 予約日時
 * @param {object} facilityList - 施設リスト
 * @param {object} reservationList - 編集中の施設予約リスト
 * @param {object} otherReservationList - 編集中予約以外の施設予約リスト
 */
var initFacilityReservationBox = function(id, reservationDate, facilityList, reservationList, otherReservationList, loadFacilityReservationList, checkFacilityReservation) {
  var targetEle = $('#' + id);

  if (!reservationDate) {
    reservationDate = new Date();
  }

  var todayDate = new Date();
  var todayShow = false;
  var todayPasswdWidth = 0;

  if (reservationDate.getFullYear() == todayDate.getFullYear() &&
    reservationDate.getMonth() == todayDate.getMonth() &&
    reservationDate.getDate() == todayDate.getDate()) {
    todayShow = true;
    todayPasswdWidth = todayDate.getHours() * 62 + ((todayDate.getMinutes() >= 30) ? 31 : 0);
  } else {
    todayPasswdWidth = reservationDate.getHours() * 62 + ((reservationDate.getMinutes() >= 30) ? 31 : 0);
  }

  // リスト作成
  var listHtml = '';

  var rowCount = 0;
  if (facilityList) {
    rowCount = facilityList.length;
  }

  var reservationCount = 0;
  if (reservationList) {
    reservationCount = reservationList.length;
  }

  var otherReservationCount = 0;
  if (otherReservationList) {
    otherReservationCount = otherReservationList.length;
  }

  for (var i = 0; i < rowCount; i++) {
    var facility = facilityList[i];
    var rowHtml = '<dt>' + facility.NameHtml + '<dd><ul>';
    for (var x = 0; x < 24; x++) {
      rowHtml += '<li></li><li></li>';
    }

    // 他の予約情報
    for (var j = 0; j < otherReservationCount; j++) {
      var reservation = otherReservationList[j];
      if (facility.Id == reservation.FacilityId) {
        rowHtml += '<li class="reserved" style="' + OC9L00231.getChipStyle(reservation, reservationDate) + '"></li>';
      }
    }

    // 編集中の予約情報
    for (var j = 0; j < reservationCount; j++) {
      var reservation = reservationList[j];
      if (facility.Id == reservation.FacilityId) {
        rowHtml += '<li class="select" style="' + OC9L00231.getChipStyle(reservation, reservationDate) + '"></li>';
      }
    }

    if (todayShow) {
      rowHtml += '<li class="todays-passd-time" style="width: ' + todayPasswdWidth + 'px"></li>';
    }

    rowHtml += '</ul></dd><hr>';
    listHtml += rowHtml;
  }
  targetEle.find('.resDr_list').html(listHtml);


  //初期設定
  var
    rDg = targetEle.find('.resDr_grab'),
    rDt = targetEle.find('.resDr_time'),
    rDl = targetEle.find('.resDr_list'),
    rDth = targetEle.find('.resDr_time hr'),
    rDtu = targetEle.find('.resDr_time ul'),
    rDldu = targetEle.find('.resDr_list dd ul'),
    rDl_w = (1488 - 659) * -1;

  for (var x = 0; x < 24; x++) {
    rDtu.append('<li class="t' + x + '"></li>');
  }

  // 初期スクロール位置の調整
  rDth.css({ 'left': todayPasswdWidth - 8 + 'px' });
  if (todayShow) {
    rDth.show();
  } else {
    rDth.hide();
  }

  eL = (todayPasswdWidth - 62 * 3) * -1;
  if (0 < eL) eL = 0;
  if (eL < rDl_w) eL = rDl_w;
  rDth.css({ 'margin-left': eL + 'px' });
  rDtu.css({ 'margin-left': eL + 'px' });
  rDldu.css({ 'margin-left': eL + 'px' });

  // 日付け関連
  OC9L00231.setDate(targetEle.find('.current-date'), reservationDate);
  // 日付けボタン(前)
  targetEle.find('.prev-date').unbind('click');
  targetEle.find('.prev-date').click(function() {
    var prevDate = new Date(reservationDate);
    prevDate.setDate(reservationDate.getDate() - 1);
    // 前の日の情報取得
    loadFacilityReservationList(prevDate);
  });
  // 日付けボタン(次)
  targetEle.find('.next-date').unbind('click');
  targetEle.find('.next-date').click(function() {
    var nextDate = new Date(reservationDate);
    nextDate.setDate(reservationDate.getDate() + 1);
    // 次の日の情報取得
    loadFacilityReservationList(nextDate);
  });

  //タッチ関係初期設定
  var isTouch = ('ontouchstart' in window);
  var _ua = (function() {
    return {
      Touch: typeof document.ontouchstart != "undefined",
      Pointer: window.navigator.pointerEnabled,
      MSPoniter: window.navigator.msPointerEnabled
    }
  })();
  var _start = _ua.Pointer ? 'pointerdown' : _ua.MSPointer ? 'MSPointerDown' : _ua.Touch ? 'touchstart' : 'mousedown';
  var _move = _ua.Pointer ? 'pointermove' : _ua.MSPointer ? 'MSPointerMove' : _ua.Touch ? 'touchmove' : 'mousemove';
  var _end = _ua.Pointer ? 'pointerup' : _ua.MSPointer ? 'MSPointerUp' : _ua.Touch ? 'touchend' : 'mouseup';

  var
    sX, sY, sT, sL, Ft, mX, mY, eT, eL;


  //タッチアクション
  rDg.off(_start);
  rDg.on(_start, function(e) {
    var
      rDg_t = rDg.offset().top + 122,
      rDl_h = (targetEle.find('.resDr_list dt').length * 100 - 522) * -1;

    if (!rDg.hasClass('on')) {
      sX = (isTouch ? event.changedTouches[0].pageX : e.pageX);
      sY = (isTouch ? event.changedTouches[0].pageY : e.pageY);
      sT = parseInt(rDl.css('margin-top').replace('px', ''));
      sL = parseInt(rDtu.css('margin-left').replace('px', ''));
      rDg.addClass('on');
      Ft = 1;
      Fs = setTimeout(function() {
        Ft = 0;
      }, 200);
    }

    rDg.on(_move, function(e) {
      if (rDg.hasClass('on')) {
        e.preventDefault();
        mX = (isTouch ? event.changedTouches[0].pageX : e.pageX);
        mY = (isTouch ? event.changedTouches[0].pageY : e.pageY);

        if (rowCount > 5) {
          eT = sT + (mY - sY);
          if (0 < eT) eT = 0;
          if (eT < rDl_h) eT = rDl_h;
          rDl.css({ 'margin-top': eT + 'px' });
        }

        eL = sL + (mX - sX);
        if (0 < eL) eL = 0;
        if (eL < rDl_w) eL = rDl_w;
        rDth.css({ 'margin-left': eL + 'px' });
        rDtu.css({ 'margin-left': eL + 'px' });
        rDldu.css({ 'margin-left': eL + 'px' });

      }
    });

    $(document).on(_end, function() {
      if (rDg.hasClass('on')) {

        mT = parseInt(rDl.css('margin-top').replace('px', ''));
        mL = parseInt(rDtu.css('margin-left').replace('px', ''));
        FmT = sT - mT;
        FmL = sL - mL;

        //フリック
        if (Ft == 1) {
          if (50 < Math.abs(FmT)) {
            eT = mT - (FmT * 4);
            if (0 < eT) eT = 0;
            if (eT < rDl_h) eT = rDl_h;
            rDl.animate({ 'margin-top': eT + 'px' }, 100);
          }
          if (50 < Math.abs(FmL)) {
            eL = mL - (FmL * 4);
            if (0 < eL) eL = 0;
            if (eL < rDl_w) eL = rDl_w;
            rDth.animate({ 'margin-left': eL + 'px' }, 100);
            rDtu.animate({ 'margin-left': eL + 'px' }, 100);
            rDldu.animate({ 'margin-left': eL + 'px' }, 100);
          }
        }

        //タップ
        if (Math.abs(FmT) < 10 && Math.abs(FmL) < 10) {
          TapA = sY - rDg_t - sT;
          TapN = Math.floor(TapA / 100);
          TapL = rDl.find('dt').eq(TapN);

          var TapRN = null;

          // タップしたの位置取得
          var tapPoint = sX - rDt.offset().left - sL;

          // タップした位置に編集中のデータがあれば取得
          if (TapN >= 0 && TapN < facilityList.length) {
            var targetId = facilityList[TapN].Id;
            // 予約の確認
            $(reservationList).each(function(index, element) {
              // IDが一致
              if (element.FacilityId == targetId) {
                // 開始位置
                var startPoint = OC9L00231.getChipLeft(element, reservationDate);
                // 終了位置
                var endPoint = OC9L00231.getChipRight(element, reservationDate);

                // 予約の開始位置と終了位置の間にタップした位置があるか
                if (startPoint <= tapPoint && tapPoint < endPoint) {
                  TapRN = index;
                  return false;
                }
              }
            });
          }

          // ポップアップ初期化
          OC9L00231.initFacilityPop(TapL.html(), TapN, TapRN, tapPoint, id, reservationDate, facilityList, reservationList, otherReservationList, loadFacilityReservationList, checkFacilityReservation);
        }

        //終了
        rDg.removeClass('on');
        rDg.off(_move);
        $(document).off(_end);
      }
    });

  });
};

OC9L00231 = function() {
};

/**
 * 予約チップの位置情報のスタイル指定を取得します。
 * @param {object} reservation - 予約情報
 * @param {object} date - 表示中の日付
 * @return {string} 位置情報のスタイル指定
 */
OC9L00231.getChipStyle = function(reservation, date) {
  var left = OC9L00231.getChipLeft(reservation, date);
  var right = OC9L00231.getChipRight(reservation, date);
  return 'left:' + left + 'px; width:' + (right - left) + 'px;';
};

/**
 * 予約チップの左端を取得します。
 * @param {object} reservation - 予約情報
 * @param {object} date - 表示中の日付
 * @return {number} スケジュール内での相対座標
 */
OC9L00231.getChipLeft = function(reservation, date) {
  var rd = parseInt(reservation.DdKaisi);
  var dd = date.getFullYear() * 10000 + (date.getMonth() + 1) * 100 + date.getDate();
  if (rd < dd) {
    return 0;
  } else if (rd > dd) {
    return 24 * 62;
  } else {
    return OC9L00231.getTimePosition(reservation.TmKaisi);
  }
};

/**
 * 予約チップの右端を取得します。
 * @param {object} reservation - 予約情報
 * @param {object} date - 表示中の日付
 * @return {number} スケジュール内での相対座標
 */
OC9L00231.getChipRight = function(reservation, date) {
  var rd = parseInt(reservation.DdSyuryo);
  var dd = date.getFullYear() * 10000 + (date.getMonth() + 1) * 100 + date.getDate();
  if (rd < dd) {
    return 0;
  } else if (rd > dd) {
    return 24 * 62;
  } else {
    return OC9L00231.getTimePosition(reservation.TmSyuryo);
  }
};

/**
 * 指定した時刻の位置を取得します。
 * @param {string} hhmm - 時刻
 * @return {number} スケジュール内での相対座標
 */
OC9L00231.getTimePosition = function(hhmm) {
  if (hhmm && hhmm.length == 4) {
    return Math.floor(parseInt(hhmm.substr(0, 2)) * 62 + parseInt(hhmm.substr(2, 2)) * 62 / 60);
  }
  return 0;
};

/**
 * 指定した位置の日時を取得します。
 * @param {number} position - スケジュール内での相対座標
 * @param {object} date - 表示中の日付
 * @param {number} interval - 分の間隔
 * @return {object} 日時
 */
OC9L00231.getPositionTime = function(position, date, interval) {
  // 時間計算
  if (position < 0) {
    position = 0;
  }
  var time = position / 62;
  var hours = Math.floor(time);
  var minutes = Math.floor((time - hours) * (60 / interval)) * interval;

  // 日時を作成
  var tapDate = new Date(date);
  tapDate.setHours(hours);
  tapDate.setMinutes(minutes);

  return tapDate;
};

/**
 * ポップアップを初期化します。
 */
OC9L00231.initFacilityPop = function(select, TapN, TapRN, tapPoint, id, reservationDate, facilityList, reservationList, otherReservationList, loadFacilityReservationList, checkFacilityReservation) {
  // データのない位置なら表示させない
  if (TapN < 0 || TapN >= facilityList.length) {
    return;
  }

  var startTime = null;
  var endTime = null;
  var facilityId = facilityList[TapN].Id;

  // 予約のない部分を選択
  if (TapRN == null) {
    // 時間セット
    startTime = OC9L00231.getPositionTime(tapPoint, reservationDate, SC9L00228.timeInterval);
    endTime = startTime;
    // 削除ボタン非表示
    $('.pop-facility-delete').hide();
  } else {
    // 時間セット
    startTime = OC9L00231.parseDate(reservationList[TapRN].DdKaisi, reservationList[TapRN].TmKaisi);
    endTime = OC9L00231.parseDate(reservationList[TapRN].DdSyuryo, reservationList[TapRN].TmSyuryo);
    // 削除ボタン初期化
    OC9L00231.initFacilityDeleteButton(TapRN, id, reservationDate, facilityList, reservationList, otherReservationList, loadFacilityReservationList, checkFacilityReservation);
    $('.pop-facility-delete').show();
  }
  // 登録ボタン初期化
  OC9L00231.initFacilityCommitButton(TapRN, facilityId, id, reservationDate, facilityList, reservationList, otherReservationList, loadFacilityReservationList, checkFacilityReservation);

  // 表示
  $('.pop-facility-select').html(select);
  $('#overlay').show();
  $('#pop-facility').show();
  initDatetimeDrumroll('pop-facility-start-ctl', startTime, SC9L00228.timeInterval, 0, false);
  initDatetimeDrumroll('pop-facility-end-ctl', endTime, SC9L00228.timeInterval, 0, false);
};

// 登録
OC9L00231.initFacilityCommitButton = function(TapRN, FacilityId, id, reservationDate, facilityList, reservationList, otherReservationList, loadFacilityReservationList, checkFacilityReservation) {
  $('.pop-facility-ok').unbind('click');
  $('.pop-facility-ok').click(function() {
    var sDate = new Date($('#pop-facility-start-value').val());
    var eDate = new Date($('#pop-facility-end-value').val());
    if (sDate >= eDate) {
      alert('終了時間は開始時間より後の時間を入力してください');
      return false;
    }

    // データ作成
    var ddKaisi = sDate.getFullYear() + ('0' + (sDate.getMonth() + 1)).substr(-2) + ('0' + sDate.getDate()).substr(-2);
    var ddSyuryo = eDate.getFullYear() + ('0' + (eDate.getMonth() + 1)).substr(-2) + ('0' + eDate.getDate()).substr(-2);
    var tmKaisi = ('0' + sDate.getHours()).substr(-2) + ('0' + sDate.getMinutes()).substr(-2);
    var tmSyuryo = ('0' + eDate.getHours()).substr(-2) + ('0' + eDate.getMinutes()).substr(-2);

    var inputCheck = false;
    // 編集中の施設予約リスト
    $(reservationList).each(function(index, element) {
      // 現在編集中の情報は確認しない
      if (index == TapRN) {
        return true;
      }
      // IDが一致
      if (element.FacilityId == FacilityId) {
        // 既に入力している予約と被っていないかをチェック
        if (sDate < OC9L00231.parseDate(element.DdSyuryo, element.TmSyuryo) &&
          eDate > OC9L00231.parseDate(element.DdKaisi, element.TmKaisi)) {
          alert('他の予約と予約時間が重複しています');
          inputCheck = true;
          return false;
        }
      }
    });
    if (inputCheck) {
      return false;
    }

    // 予約が重複しているか確認を行う
    checkFacilityReservation(reservationDate, TapRN, FacilityId, ddKaisi, tmKaisi, ddSyuryo, tmSyuryo);
  });
};

// 削除
OC9L00231.initFacilityDeleteButton = function(TapRN, id, reservationDate, facilityList, reservationList, otherReservationList, loadFacilityReservationList, checkFacilityReservation) {
  $('.pop-facility-delete').unbind('click');
  $('.pop-facility-delete').click(function() {
    reservationList.splice(TapRN, 1);
    initFacilityReservationBox(id, reservationDate, facilityList, reservationList, otherReservationList, loadFacilityReservationList, checkFacilityReservation);
    $('#pop-facility').hide();
    $('#overlay').hide();
  });
};

/**
 * 日時にパースします。
 * @param {string} DD - yyyyMMdd
 * @param {string} TM - HHmm
 * @return {object} 日時
 */
OC9L00231.parseDate = function(DD, TM) {
  if (DD && DD.length >= 8) {
    var s = DD.substr(0, 4) + '/' + DD.substr(4, 2) + '/' + DD.substr(6, 2);
    if (TM && TM.length >= 4) {
      s = s + ' ' + TM.substr(0, 2) + ':' + TM.substr(2, 2);
    }
    return new Date(s);
  }
  return null;
};

/**
 * 日付けを yyyyMMdd の形式に整形します。
 * @param {Object} dateTime - 日時
 * @return {string} 日付け文字列
 */
OC9L00231.formatDate = function(dateTime) {
  var year = dateTime.getFullYear();
  var month = dateTime.getMonth() + 1;
  var date = dateTime.getDate();
  var s = year + ('0' + month).substr(-2) + ('0' + date).substr(-2);
  return s;
};

/**
 * 日付を表示する
 * @param {Object} target - 変更する要素
 * @param {int} addDate - 変更する日数
 */
OC9L00231.setDate = function(target, date) {
  target.text(('0' + (date.getMonth() + 1)).substr(-2) + '/' +
  ('0' + date.getDate()).substr(-2));
};

/**
 * jQuery
 */
$(function() {
  // キャンセルボタン
  $('.pop-facility-cancel').click(function() {
    $('#pop-facility').hide();
    $('#overlay').hide();
  });
  // オーバーレイ
  $('#overlay').click(function() {
    $('#pop-facility').hide();
    $('#overlay').hide();
  });
});
