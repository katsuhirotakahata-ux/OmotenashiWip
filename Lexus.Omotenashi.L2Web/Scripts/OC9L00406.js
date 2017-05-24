/**
 * @fileoverview 日付け時刻ドラムロールで利用するJavaScript
 */

/**
 * 日付け時刻ドラムロールを初期化します。
 * @param {string} id - 日付け時刻ドラムロールのID
 * @param {string} dateTime - 初期日時（yyyy/MM/dd HH:mm）
 * @param {number} interval - 分の表示間隔
 * @param {number} dateRange - 日付範囲（0:今日以降1年間、1:初期日時を中心に1年間）
 * @param {boolean} readOnly - 読取専用フラグ
 */
var initDatetimeDrumroll = function(id, dateTime, interval, dateRange, readOnly) {
  if (!dateTime) {
    dateTime = new Date();
  }
  if (!interval || interval < 0 || interval > 60) {
    interval = 15;
  }

  // 今日
  var todayDate = new Date();
  var todayYMD = todayDate.getFullYear()
    + ('0' + (todayDate.getMonth() + 1)).substr(-2)
    + ('0' + todayDate.getDate()).substr(-2);

  // 初期日時
  var initDate = new Date(dateTime);
  var initYMD = initDate.getFullYear()
    + ('0' + (initDate.getMonth() + 1)).substr(-2)
    + ('0' + initDate.getDate()).substr(-2);

  if (todayYMD > initYMD) {
    // 初期日時が過去の場合、日付範囲を強制的に初期日時を中心に1年間に変更
    dateRange = 1;
  }

  var dr_h = $('#' + id).height() + 2;
  var dr_ans_h = 65;
  var dr_cen = dr_h / 2 - dr_ans_h / 2;

  var dateObj = new Date();
  if (dateRange == 1) {
    dateObj = new Date(dateTime);
    dateObj.setMonth(dateObj.getMonth() - 6);
  }
  var weekDayList = ['日', '月', '火', '水', '木', '金', '土'];
  var year = dateObj.getFullYear();
  var month = dateObj.getMonth();
  var day = dateObj.getDate();

  //設定変数
  //日付 yyyymmdd
  var frs_day = initYMD;
  //時間 0-23
  var frs_hour = initDate.getHours();
  //分の刻み 1-60
  var srk_min = interval;
  //分の処置マス目 1-(60/srk_min)
  var frs_min = 1 + Math.floor(initDate.getMinutes() / interval);

  //ドラム内容設定
  var liDay = '';
  for (var x = 0; x < 365; x++) {
    f_Date = new Date(year, month, day + x);
    f_year = f_Date.getFullYear();
    f_month = ('0' + (f_Date.getMonth() + 1)).substr(-2);
    f_day = ('0' + f_Date.getDate()).substr(-2);
    f_date = f_year + f_month + f_day;
    if (frs_day == f_date) frs_day = x;
    if (todayYMD == f_date) {
      liDay += '<li day="' + f_date + '">今 日</li>';
    } else {
      liDay += '<li day="' + f_date + '">' + f_month + '月' + f_day + '日(' + weekDayList[f_Date.getDay()] + ')</li>';
    }
  }
  $('#' + id + ' ul.day').html(liDay);
  var liHour = '';
  for (var x = 0; x < (24*3); x++) {
    liHour += '<li>' + ('0' + x % 24).substr(-2) + '</li>';
  }
  $('#' + id + ' ul.hour').html(liHour);
  if (srk_min <= 0 || 60 < srk_min) srk_min = 10;
  var liMin = '';
  for (var x = 0; x * srk_min < 60; x++) {
    liMin += '<li>' + ('0' + (x * srk_min)).substr(-2) + '</li>';
  }
  $('#' + id + ' ul.min').html(liMin);

  //ドラム初期位置
  if (frs_day < 0 || 365 < frs_day) frs_day = 0;
  if (frs_hour < 0 || 23 < frs_hour) frs_hour = 0;
  frs_hour = frs_hour+24;
  if (frs_min <= 0 || 60 / srk_min < frs_min) frs_min = 1;
  $('#' + id + ' ul.day').css({ 'top': dr_cen - (dr_ans_h * frs_day) + 'px' });
  $('#' + id + ' ul.hour').css({ 'top': dr_cen - (dr_ans_h * frs_hour) + 'px' });
  $('#' + id + ' ul.min').css({ 'top': dr_cen - (dr_ans_h * (frs_min - 1)) + 'px' });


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

  var tD, Du, sY, sT, mY, Fs, Ft, At;

  if (!readOnly) {
    $('#' + id + ' ul').off(_start);
    $('#' + id + ' ul').on(_start, function(e) {
      tD = $(this).closest('.drumroll');
      Du = $(this);
      if (Du.is(':animated')) return false;
      if (!tD.hasClass('on')) {
        sY = (isTouch ? event.changedTouches[0].pageY : e.pageY);
        sT = Du.position().top;
        //時間のループ
        if(Du.hasClass('hour')){
          if(sT > dr_cen - (dr_ans_h * 24)){
            sT = sT - (dr_ans_h * 24);
            Du.css({ 'top': sT + 'px' });
          }
          if(dr_cen - (dr_ans_h * 48) > sT){
            sT = sT + (dr_ans_h * 24);
            Du.css({ 'top': sT + 'px' });
          }
        }
        tD.addClass('on');
        Ft = 1;
        Fs = setTimeout(function(){
          Ft = 0;
        }, 100);
      }

      Du.on(_move, function(e) {
        if (tD.hasClass('on')) {
          e.preventDefault();
          mY = (isTouch ? event.changedTouches[0].pageY : e.pageY);
          m_top = sT + (mY - sY);
          Du.css({ 'top': m_top + 'px' });
        }
      });

      $(document).on(_end, function() {
        if (tD.hasClass('on')) {
          mT = Du.position().top;
          pP = Math.round((sT - mT) / dr_ans_h);
          pT = (sT - mT) % dr_ans_h;
          At = 200;

          //スクロールスキップ
          if(Ft == 1){
            Fm = Math.abs(sT - mT);
            if(Fm > 50){
              if(pP < 0){
                mT = mT + dr_ans_h*Math.round(Fm/10);
              }
              if(0 < pP){
                mT = mT - dr_ans_h*Math.round(Fm/10);
              }
              At = 200 + 200*Math.round(Fm/100);
            }
          }

          //下
          if (pP < 1) {
            if (0 < pT && pT <= dr_ans_h / 2) {
              mT = mT + pT;
            }
            if (dr_ans_h / 2 < pT) {
              mT = mT - (dr_ans_h - pT);
            }
          } else {
            mT = mT - (dr_ans_h - pT);
          }
          //上
          if (pP > -1) {
            if (dr_ans_h / 2 * -1 < pT && pT <= 0) {
              mT = mT - pT * -1;
            }
            if (pT <= dr_ans_h / 2 * -1) {
              mT = mT + (dr_ans_h + pT);
            }
          } else {
            mT = mT + (dr_ans_h + pT);
          }
          if (mT > dr_cen) {
            mT = dr_cen;
          }
          if (mT <= dr_cen - (Du.find('li').length * dr_ans_h)) {
            mT = dr_cen - ((Du.find('li').length - 1) * dr_ans_h)
          }
          Du.animate({ 'top': mT + 'px' }, At, function() {
            resultCalc(tD);
          });
          tD.removeClass('on');

          Du.off(_move);
          $(document).off(_end);

        }
      });

    });
  }

  //結果計算
  var resultCalc = function(tD) {
    rDay = tD.find('ul.day').css('top').replace('px', '');
    rDayN = Math.round((rDay - dr_cen) / dr_ans_h) * -1;
    rDayR = tD.find('ul.day li').eq(rDayN).attr('day');
    rHour = tD.find('ul.hour').css('top').replace('px', '');
    rHourN = Math.round((rHour - dr_cen) / dr_ans_h) * -1;
    rHourR = tD.find('ul.hour li').eq(rHourN).html();
    rMin = tD.find('ul.min').css('top').replace('px', '');
    rMinN = Math.round((rMin - dr_cen) / dr_ans_h) * -1;
    rMinR = tD.find('ul.min li').eq(rMinN).html();

    // 本来ありえない位置にドラムがある場合への対応
    if (!rHourR) {
      rHourR = '00';
    }
    if (!rMinR) {
      rMinR = '00';
    }
    // 書式設定
    var sTemp = '' + rDayR;
    var sFormat = sTemp.substr(0, 4) + '/' + sTemp.substr(4, 2) + '/' + sTemp.substr(6, 2)
      + ' ' + rHourR + ':' + rMinR;
    tD.find('input[type="hidden"]').val(sFormat).change();
  }

  resultCalc($('#' + id));
};
