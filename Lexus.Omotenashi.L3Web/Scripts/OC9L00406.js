/**
 * @fileoverview 日付け時刻ドラムロールで利用するJavaScript
 */

var isNextDrumrollDblClick = false;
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


  var isTouch = ('ontouchstart' in document || window.TouchEvent);
  var isPointer = (window.navigator.pointerEnabled || window.PointerEvent != "undefined");


  var touchStBindTargetEvent = 'mousedown';
  var touchMvBindTargetEvent = 'mousemove';
  var touchEdBindTargetEvent = 'mouseup';

  if (isTouch) {
      touchStBindTargetEvent = 'touchstart mousedown';
      touchMvBindTargetEvent = 'touchmove mousemove';
      touchEdBindTargetEvent = 'touchend mouseup';
  } else if (isPointer) {
      touchStBindTargetEvent = 'pointerdown';
      touchMvBindTargetEvent = 'pointermove';
      touchEdBindTargetEvent = 'pointerup';
  }

  var tD, Du, sY, sT, mY, Fs, Ft, At;
  
  if (!readOnly) {
    $('#' + id + ' ul').off(touchStBindTargetEvent);
    $('#' + id + ' ul').on(touchStBindTargetEvent, function (e) {
      // touchstart後にmousedownが走らないようにする
      if (e.type == 'touchstart') {
        e.preventDefault();
      }

        // ダブルクリック判定フラグが立っている場合はダブルタップ処理
      if (isNextDrumrollDblClick) {
          // ダブルクリック処理を実行
          $(e.target).trigger("dblclick");

          // 次回のダブルクリック判定フラグを折る
          isNextDrumrollDblClick = false;
      } else {
          // 次回のダブルクリック判定フラグを立てる
          isNextDrumrollDblClick = true;

          // 250ミリ秒後に
          // 次回のダブルクリック判定フラグを折り、
          // ダブルクリックイベントの定義を削除する
          setTimeout(function () {
              isNextDrumrollDblClick = false;
          }, 350);
      }

      tD = $(this).closest('.drumroll');
      Du = $(this);
      if (Du.is(':animated')) return false;
      if (!tD.hasClass('on')) {
        sY = (e.type == "touchstart" ? event.changedTouches[0].pageY : e.pageY);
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


      Du.on(touchMvBindTargetEvent, function (e) {
        if (tD.hasClass('on')) {
          e.preventDefault();
          mY = (e.type == "touchmove" ? event.changedTouches[0].pageY : e.pageY);
          m_top = sT + (mY - sY);
          Du.css({ 'top': m_top + 'px' });
        }
      });

      $(document).on(touchEdBindTargetEvent, function (e) {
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
              if (0 < pT && pT <= dr_ans_h / 2) {
                  mT = mT + pT;
              }
              if (dr_ans_h / 2 < pT) {
                  mT = mT - (dr_ans_h - pT);
              }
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
              if (dr_ans_h / 2 * -1 < pT && pT <= 0) {
                  mT = mT - pT * -1;
              }
              if (pT <= dr_ans_h / 2 * -1) {
                  mT = mT + (dr_ans_h + pT);
              }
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

          Du.off(touchMvBindTargetEvent);
          $(document).off(touchEdBindTargetEvent);

        }
      });

    });

    $('#' + id + ' ul li').on("dblclick", function (e) {
        Du = $(this).parent();
        mT = $(this).position().top;
        mT = 0 - mT + 103;
        At = 200;
        // ドラムロールの操作完了後に、ロール位置調整
        Du.animate({ 'top': mT + 'px' }, At, function () {
            resultCalc(tD);
        });
    });

    /**
     * スクロール対応
     */
      $('#' + id + ' ul.hour').on("wheel", function (e) {
          let hour = $('#' + id + ' ul.hour');
          e.preventDefault(); // デフォルトのスクロール動作を防止
          sT = hour.position().top;

          //時間のループ
          if (hour.hasClass('hour')) {
              if (sT > dr_cen - (dr_ans_h * 24)) {
                  sT = sT - (dr_ans_h * 24);
                  hour.css({ 'top': sT + 'px' });
              }
              if (dr_cen - (dr_ans_h * 48) > sT) {
                  sT = sT + (dr_ans_h * 24);
                  hour.css({ 'top': sT + 'px' });
              }
          }

          const delta = e.originalEvent.deltaY; // ホイールの垂直スクロール量
          const speedFactor = 0.5; // スクロールの速度を調整する係数 (調整可能)
          const moveAmount = delta * speedFactor; // 移動量を計算
          const currentTop = parseInt(hour.css("top"), 10) || 0; // 現在の位置

          // 項目の高さ65pxの倍数に調整
          const itemHeight = 65;
          const adjustedMoveAmount = Math.round(moveAmount / itemHeight) * itemHeight;
          const newTop = currentTop - adjustedMoveAmount; // 新しい位置を計算
          hour.css({ top: newTop + "px" }); // 新しい位置を適用

          resultCalc($('#' + id + ' ul').closest('.drumroll'))
      });

      $('#' + id + ' ul.day').on("wheel", function (e) {
          let day = $('#' + id + ' ul.day');
          e.preventDefault(); // デフォルトのスクロール動作を防止

          const delta = e.originalEvent.deltaY; // ホイールの垂直スクロール量
          const speedFactor = 0.5; // スクロールの速度を調整する係数 (調整可能)
          const moveAmount = delta * speedFactor; // 移動量を計算
          const currentTop = Math.ceil(parseFloat(day.css("top"))); // 現在の位置

          // 項目の高さ65pxの倍数に調整
          const itemHeight = 65;
          const adjustedMoveAmount = Math.round(moveAmount / itemHeight) * itemHeight;
          const newTop = currentTop - adjustedMoveAmount; // 新しい位置を計算

          // 一番上と一番下の場合は移動しないようにする
          const maxTop = Math.ceil(dr_cen);
          const minTop = Math.ceil(dr_cen - (day.find('li').length - 1) * itemHeight);

          if (newTop <= maxTop && newTop >= minTop) {
              day.css({ top: newTop + "px" }); // 新しい位置を適用
              resultCalc($('#' + id + ' ul').closest('.drumroll'));
          }
      });

      $('#' + id + ' ul.min').on("wheel", function (e) {
          let min = $('#' + id + ' ul.min');
          e.preventDefault(); // デフォルトのスクロール動作を防止

          const delta = e.originalEvent.deltaY; // ホイールの垂直スクロール量
          const speedFactor = 0.5; // スクロールの速度を調整する係数 (調整可能)
          const moveAmount = delta * speedFactor; // 移動量を計算
          const currentTop = Math.ceil(parseFloat(min.css("top"))); // 現在の位置

          // 項目の高さ65pxの倍数に調整
          const itemHeight = 65;
          const adjustedMoveAmount = Math.round(moveAmount / itemHeight) * itemHeight;
          const newTop = currentTop - adjustedMoveAmount; // 新しい位置を計算

          // 一番上と一番下の場合は移動しないようにする
          const maxTop = Math.ceil(dr_cen);
          const minTop = Math.ceil(dr_cen - (min.find('li').length - 1) * itemHeight);

          if (newTop <= maxTop && newTop >= minTop) {
              min.css({ top: newTop + "px" }); // 新しい位置を適用
              resultCalc($('#' + id + ' ul').closest('.drumroll'));
          }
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

/**
 * 時刻指定なし(--:--)を含む日付け時刻ドラムロールを初期化します。
 * @param {string} id - 日付け時刻ドラムロールのID
 * @param {string} dateTime - 初期日時（yyyy/MM/dd HH:mm）時刻指定なしの場合は(yyyy/MM/dd --:--)
 * @param {number} interval - 分の表示間隔
 * @param {number} dateRange - 日付範囲（0:今日以降1年間、1:初期日時を中心に1年間）
 * @param {boolean} readOnly - 読取専用フラグ
 */
var initDatetimeDrumrollWithUnspecified = function (id, dateTime, interval, dateRange, readOnly) {

    // 定数オブジェクト
    var Constants = {
        // 指定なし
        UNSPECIFIED: '--',
        // 指定なし(時)の要素インデックス
        UNSPECIFIED_INDEX: 24,
        // 時の項目数(24時間 + 指定なし)
        HOUR_COUNT: 25,
        // 1項目の高さ
        ITEM_HEIGHT: 65,
        // アニメート時間
        ANIMATE_DURATION: 200,
        // 日時フォーマットの正規表現
        DATETIME_REG_EXP: /(\d+)\/(\d+)\/(\d+) ([0-9\-]+):([0-9\-]+)/,
        // 年のインデックス
        YEAR: 1,
        // 月のインデックス
        MONTH: 2,
        // 日のインデックス
        DATE: 3,
        // 時のインデックス
        HOUR: 4,
        // 分のインデックス
        MINUTE: 5,
        // Date型の型文字列
        DATE_TYPE_STRING: '[object Date]'
    };

    // 左0埋め用関数
    var padLeft = function (str, length, insertChar) {

        while (str.length < length) {

            str = insertChar + str;
        }

        return str;
    };

    var toDateString = function(dateTime, isTimeUnspecified) {
    
        var year = dateTime.getFullYear();
        var month = padLeft(dateTime.getMonth() + 1, 2, '0');
        var date = padLeft(dateTime.getDate(), 2, '0');
        var hour = isTimeUnspecified ? Constants.UNSPECIFIED : padLeft(dateTime.getHours(), 2, '0');
        var minute = isTimeUnspecified ? Constants.UNSPECIFIED : padLeft(dateTime.getMinutes(), 2, '0');

        var result = [year,
                    '/',
                    month,
                    '/',
                    date,
                    ' ',
                    hour,
                    ':',
                    minute
        ].join('');

        return result;
    };

    // 初期日時自体が指定されてない場合は現在日付(時刻指定なし)
    if (!dateTime) {
        dateTime = toDateString(new Date(), true);
    }

    // 分の刻み間隔が、0分～60の間にない場合は、15分刻みとする
    if (!interval || interval < 0 || interval > 60) {
        interval = 15;
    }

    // 利用しやすさと、初期日時の指定なしを加味してDate型を変換するが
    // 本来stringで処理しないと「指定なし」が指定できないので
    // インタフェースとしてはstring型を受け取るものとする。
    if (Object.prototype.toString.call(dateTime) === Constants.DATE_TYPE_STRING) {

        // yyyy/MM/dd HH:mm 形式に変換
        dateTime = toDateString(dateTime, false);
    }

    // 今日 (Date to String)
    var todayDate = new Date();
    var todayYMD = todayDate.getFullYear()
      + ('0' + (todayDate.getMonth() + 1)).substr(-2)
      + ('0' + todayDate.getDate()).substr(-2);

    // 初期日時 (String to Date(時刻なし) to String)
    var initDateMatch = dateTime.match(Constants.DATETIME_REG_EXP);
    var initDate = new Date(
                        parseInt(initDateMatch[Constants.YEAR]),
                        parseInt(initDateMatch[Constants.MONTH]) - 1,
                        parseInt(initDateMatch[Constants.DATE])
                      );
    var initYMD = initDate.getFullYear()
      + ('0' + (initDate.getMonth() + 1)).substr(-2)
      + ('0' + initDate.getDate()).substr(-2);

    if (todayYMD > initYMD) {
        // 初期日時が過去の場合、日付範囲を強制的に初期日時を中心に1年間に変更
        dateRange = 1;
    }

    // ドラムロール(画面に表示される領域)の高さ
    var dr_h = $('#' + id).height() + 2;
    // ドラムロール内の1項目の高さ
    var dr_ans_h = Constants.ITEM_HEIGHT;
    // ドラムロール(画面に表示される領域)の中心位置
    var dr_cen = dr_h / 2 - dr_ans_h / 2;

    var dateObj = new Date();

    // 初期日時を中心に1年のフラグが立っている場合
    if (dateRange == 1) {
        // 初期日時を取得
        dateObj = new Date(initDate);
        // 初期日時を"中心"として、前後6か月
        dateObj.setMonth(dateObj.getMonth() - 6);
    }

    // 曜日配列
    var weekDayList = ['日', '月', '火', '水', '木', '金', '土'];
    // 日付範囲の先頭の年
    var year = dateObj.getFullYear();
    // 日付範囲の先頭の月
    var month = dateObj.getMonth();
    // 日付範囲の先頭の日
    var day = dateObj.getDate();

    //設定変数
    //日付 yyyymmdd
    var frs_day = initYMD;
    //時間 0-23
    var frs_hour = initDateMatch[Constants.HOUR] == Constants.UNSPECIFIED ? Constants.UNSPECIFIED_INDEX : parseInt(initDateMatch[Constants.HOUR]);
    //分の刻み 1-60
    var srk_min = interval;
    //分の処置マス目 1-(60/srk_min)
    var frs_min = 1 + Math.floor((initDateMatch[Constants.MINUTE] == Constants.UNSPECIFIED ? 60 : parseInt(initDateMatch[Constants.MINUTE])) / interval);

    //ドラム内容設定
    var liDay = '';

    // 年月日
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

    // 時
    var liHour = '';
    // 「0～23 + --」を(ループできるように前後24項目追加して) 25*3ループ
    for (var x = 0; x < (Constants.HOUR_COUNT * 3) ; x++) {
        // 0～24のインデックスに振り分ける
        var hourIndex = x % Constants.HOUR_COUNT;
        // 24の場合は指定なし(--)とする
        var value = (hourIndex == Constants.UNSPECIFIED_INDEX) ? Constants.UNSPECIFIED : ('0' + hourIndex).substr(-2);
        liHour += '<li>' + value + '</li>';
    }
    $('#' + id + ' ul.hour').html(liHour);

    // 分
    if (srk_min <= 0 || 60 < srk_min) srk_min = 10;
    var liMin = '';
    for (var x = 0; x * srk_min < 60; x++) {
        liMin += '<li>' + ('0' + (x * srk_min)).substr(-2) + '</li>';
    }
    // 最後に指定なし(--)を追加
    liMin += '<li>' + Constants.UNSPECIFIED + '</li>';
    $('#' + id + ' ul.min').html(liMin);

    //ドラム初期位置
    if (frs_day < 0 || 365 < frs_day) frs_day = 0;

    if (initDateMatch[Constants.HOUR] === Constants.UNSPECIFIED) {

        frs_hour = Constants.UNSPECIFIED_INDEX;

    } else if (frs_hour < 0 || Constants.HOUR_COUNT <= frs_hour) {

        frs_hour = 0;
    }
    frs_hour = frs_hour + Constants.HOUR_COUNT;

    if (initDateMatch[Constants.MINUTE] === Constants.UNSPECIFIED) {

        frs_min = 60 / srk_min + 1;

    } else if (frs_min <= 0 || 60 / srk_min < frs_min) {

        frs_min = 1;
    }

    // 日付のロール位置を調整
    $('#' + id + ' ul.day').css({ 'top': dr_cen - (dr_ans_h * frs_day) + 'px' });
    // 時のロール位置を調整
    $('#' + id + ' ul.hour').css({ 'top': dr_cen - (dr_ans_h * frs_hour) + 'px' });
    // 分のロール位置を調整
    $('#' + id + ' ul.min').css({ 'top': dr_cen - (dr_ans_h * (frs_min - 1)) + 'px' });

    var isTouch = ('ontouchstart' in document || window.TouchEvent);
    var isPointer = (window.navigator.pointerEnabled || window.PointerEvent != "undefined");


    var touchStBindTargetEvent = 'mousedown';
    var touchMvBindTargetEvent = 'mousemove';
    var touchEdBindTargetEvent = 'mouseup';

    if (isTouch) {
        touchStBindTargetEvent = 'touchstart mousedown';
        touchMvBindTargetEvent = 'touchmove mousemove';
        touchEdBindTargetEvent = 'touchend mouseup';
    } else if (isPointer) {
        touchStBindTargetEvent = 'pointerdown';
        touchMvBindTargetEvent = 'pointermove';
        touchEdBindTargetEvent = 'pointerup';
    }

    var tD, Du, sY, sT, mY, Fs, Ft, At;

    // 変更可能な場合
    if (!readOnly) {
        $('#' + id + ' ul').off(touchStBindTargetEvent);
        $('#' + id + ' ul').on(touchStBindTargetEvent, function (e) {
            // touchstart後にmousedownが走らないようにする
            if (e.type == 'touchstart') {
                e.preventDefault();
            }

            // ダブルクリック判定フラグが立っている場合はダブルタップ処理
            if (isNextDrumrollDblClick) {
                // ダブルクリック処理を実行
                $(e.target).trigger("dblclick");

                // 次回のダブルクリック判定フラグを折る
                isNextDrumrollDblClick = false;
            } else {
                // 次回のダブルクリック判定フラグを立てる
                isNextDrumrollDblClick = true;

                // 250ミリ秒後に
                // 次回のダブルクリック判定フラグを折り、
                // ダブルクリックイベントの定義を削除する
                setTimeout(function () {
                    isNextDrumrollDblClick = false;
                }, 350);
            }

            tD = $(this).closest('.drumroll');
            Du = $(this);
            if (Du.is(':animated')) return false;
            if (!tD.hasClass('on')) {
                sY = (e.type == "touchstart" ? event.changedTouches[0].pageY : e.pageY);
                sT = Du.position().top;
                //時間のループ
                if (Du.hasClass('hour')) {
                    if (sT > dr_cen - (dr_ans_h * Constants.HOUR_COUNT)) {
                        sT = sT - (dr_ans_h * Constants.HOUR_COUNT);
                        Du.css({ 'top': sT + 'px' });
                    }
                    if (dr_cen - (dr_ans_h * Constants.HOUR_COUNT * 2) > sT) {
                        sT = sT + (dr_ans_h * Constants.HOUR_COUNT);
                        Du.css({ 'top': sT + 'px' });
                    }
                }
                tD.addClass('on');
                Ft = 1;
                Fs = setTimeout(function () {
                    Ft = 0;
                }, 100);
            }

            Du.on(touchMvBindTargetEvent, function (e) {
                if (tD.hasClass('on')) {
                    e.preventDefault();
                    mY = (e.type == "touchmove" ? event.changedTouches[0].pageY : e.pageY);
                    m_top = sT + (mY - sY);
                    Du.css({ 'top': m_top + 'px' });
                }
            });

            $(document).on(touchEdBindTargetEvent, function (e) {
                if (tD.hasClass('on')) {
                    mT = Du.position().top;
                    pP = Math.round((sT - mT) / dr_ans_h);
                    pT = (sT - mT) % dr_ans_h;
                    At = Constants.ANIMATE_DURATION;

                    //スクロールスキップ
                    if (Ft == 1) {
                        Fm = Math.abs(sT - mT);
                        if (Fm > Constants.HOUR_COUNT * 2) {
                            if (pP < 0) {
                                mT = mT + dr_ans_h * Math.round(Fm / 10);
                            }
                            if (0 < pP) {
                                mT = mT - dr_ans_h * Math.round(Fm / 10);
                            }
                            At = 200 + 200 * Math.round(Fm / 100);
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
                        if (0 < pT && pT <= dr_ans_h / 2) {
                            mT = mT + pT;
                        }
                        if (dr_ans_h / 2 < pT) {
                            mT = mT - (dr_ans_h - pT);
                        }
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
                        if (dr_ans_h / 2 * -1 < pT && pT <= 0) {
                            mT = mT - pT * -1;
                        }
                        if (pT <= dr_ans_h / 2 * -1) {
                            mT = mT + (dr_ans_h + pT);
                        }
                    }
                    if (mT > dr_cen) {
                        mT = dr_cen;
                    }
                    if (mT <= dr_cen - (Du.find('li').length * dr_ans_h)) {
                        mT = dr_cen - ((Du.find('li').length - 1) * dr_ans_h)
                    }

                    // ドラムロールの操作完了後に、ロール位置調整
                    Du.animate({ 'top': mT + 'px' }, At, function () {

                        // イベントの発生元が時の場合true
                        var isHour = Du.hasClass('hour');
                        // イベントの発生元が分の場合true
                        var isMinute = Du.hasClass('min');
                        // イベントの発生元が時刻(時または分)の場合true
                        var isTime = isHour || isMinute;

                        // イベントの発生元に対して、指定なしか判定
                        if (isUnspecified(tD, isHour, isMinute)) {

                            // 指定なしになった要素の反対(時の場合は分、分の場合は時)を指定なしに設定
                            setTimeValue(tD, Constants.UNSPECIFIED, !isHour, !isMinute, resultCalc);

                            // イベントの発生元が時刻指定 かつ
                            // 反対の要素(時の場合は分、分の場合は時)が指定なしの場合
                        } else if (isTime && isUnspecified(tD, !isHour, !isMinute)) {

                            // 指定なしを、00にする
                            setTimeValue(tD, 0, !isHour, !isMinute, resultCalc);

                        } else {

                            resultCalc(tD);
                        }
                    });
                    tD.removeClass('on');

                    Du.off(touchMvBindTargetEvent);
                    $(document).off(touchEdBindTargetEvent);

                }
            });
        });

        $('#' + id + ' ul li').on("dblclick", function (e) {
            Du = $(this).parent();
            mT = $(this).position().top;
            mT = 0 - mT + 103;
            At = Constants.ANIMATE_DURATION;
            // ドラムロールの操作完了後に、ロール位置調整
            Du.animate({ 'top': mT + 'px' }, At, function () {

                // イベントの発生元が時の場合true
                var isHour = Du.hasClass('hour');
                // イベントの発生元が分の場合true
                var isMinute = Du.hasClass('min');
                // イベントの発生元が時刻(時または分)の場合true
                var isTime = isHour || isMinute;

                // イベントの発生元に対して、指定なしか判定
                if (isUnspecified(tD, isHour, isMinute)) {

                    // 指定なしになった要素の反対(時の場合は分、分の場合は時)を指定なしに設定
                    setTimeValue(tD, Constants.UNSPECIFIED, !isHour, !isMinute, resultCalc);

                    // イベントの発生元が時刻指定 かつ
                    // 反対の要素(時の場合は分、分の場合は時)が指定なしの場合
                } else if (isTime && isUnspecified(tD, !isHour, !isMinute)) {

                    // 指定なしを、00にする
                    setTimeValue(tD, 0, !isHour, !isMinute, resultCalc);

                } else {

                    resultCalc(tD);
                }
            });
        });

        /**
         * スクロール対応
         */
        $('#' + id + ' ul.hour').on("wheel", function (e) {
            let hour = $('#' + id + ' ul.hour');
            e.preventDefault(); // デフォルトのスクロール動作を防止
            sT = hour.position().top;

            //時間のループ
            if (hour.hasClass('hour')) {
                if (sT > dr_cen - (dr_ans_h * 25)) {
                    sT = sT - (dr_ans_h * 25);
                    hour.css({ 'top': sT + 'px' });
                }
                if (dr_cen - (dr_ans_h * 49) > sT) {
                    sT = sT + (dr_ans_h * 25);
                    hour.css({ 'top': sT + 'px' });
                }
            }

            const delta = e.originalEvent.deltaY; // ホイールの垂直スクロール量
            const speedFactor = 0.5; // スクロールの速度を調整する係数 (調整可能)
            const moveAmount = delta * speedFactor; // 移動量を計算
            const currentTop = parseInt(hour.css("top"), 10) || 0; // 現在の位置

            // 項目の高さ65pxの倍数に調整
            const itemHeight = 65;
            const adjustedMoveAmount = Math.round(moveAmount / itemHeight) * itemHeight;
            const newTop = currentTop - adjustedMoveAmount; // 新しい位置を計算
            hour.css({ top: newTop + "px" }); // 新しい位置を適用

            tD = $('#' + id + ' ul').closest('.drumroll');

            var isHour = true;
            var isMinute = false;
            var isTime = isHour || isMinute;

            // イベントの発生元に対して、指定なしか判定
            if (isUnspecified(tD, isHour, isMinute)) {
                // 指定なしになった要素の反対(時の場合は分、分の場合は時)を指定なしに設定
                setTimeValue(tD, Constants.UNSPECIFIED, !isHour, !isMinute, resultCalcWheel);
                // イベントの発生元が時刻指定 かつ
                // 反対の要素(時の場合は分、分の場合は時)が指定なしの場合
            } else if (isTime && isUnspecified(tD, !isHour, !isMinute)) {
                // 指定なしを、00にする
                setTimeValue(tD, 0, !isHour, !isMinute, resultCalcWheel);
            } else {
                resultCalcWheel(tD);
            }
        });

        $('#' + id + ' ul.day').on("wheel", function (e) {
            let day = $('#' + id + ' ul.day');
            e.preventDefault(); // デフォルトのスクロール動作を防止

            const delta = e.originalEvent.deltaY; // ホイールの垂直スクロール量
            const speedFactor = 0.5; // スクロールの速度を調整する係数 (調整可能)
            const moveAmount = delta * speedFactor; // 移動量を計算
            const currentTop = Math.ceil(parseFloat(day.css("top"))); // 現在の位置

            // 項目の高さ65pxの倍数に調整
            const itemHeight = 65;
            const adjustedMoveAmount = Math.round(moveAmount / itemHeight) * itemHeight;
            const newTop = currentTop - adjustedMoveAmount; // 新しい位置を計算

            // 一番上と一番下の場合は移動しないようにする
            const maxTop = dr_cen + 1;
            const minTop = Number.parseFloat(dr_cen - (day.find('li').length - 1) * itemHeight).toFixed(0);

            if (newTop <= maxTop && newTop >= minTop) {
                day.css({ top: newTop + "px" }); // 新しい位置を適用
                resultCalcWheel($('#' + id + ' ul').closest('.drumroll'));
            }
        });

        $('#' + id + ' ul.min').on("wheel", function (e) {
            let min = $('#' + id + ' ul.min');
            e.preventDefault(); // デフォルトのスクロール動作を防止

            const delta = e.originalEvent.deltaY; // ホイールの垂直スクロール量
            const speedFactor = 0.5; // スクロールの速度を調整する係数 (調整可能)
            const moveAmount = delta * speedFactor; // 移動量を計算
            const currentTop = Math.ceil(parseFloat(min.css("top"))); // 現在の位置

            // 項目の高さ65pxの倍数に調整
            const itemHeight = 65;
            const adjustedMoveAmount = Math.round(moveAmount / itemHeight) * itemHeight;
            const newTop = currentTop - adjustedMoveAmount; // 新しい位置を計算

            // 一番上と一番下の場合は移動しないようにする
            const maxTop = dr_cen + 1;
            const minTop = Number.parseFloat(dr_cen - (min.find('li').length - 1) * itemHeight).toFixed(0);

            if (newTop <= maxTop && newTop >= minTop) {
                min.css({ top: newTop + "px" }); // 新しい位置を適用

                tD = $('#' + id + ' ul').closest('.drumroll');

                var isHour = false;
                var isMinute = true;
                var isTime = isHour || isMinute;

                // イベントの発生元に対して、指定なしか判定
                if (isUnspecified(tD, isHour, isMinute)) {
                    // 指定なしになった要素の反対(時の場合は分、分の場合は時)を指定なしに設定
                    setTimeValue(tD, Constants.UNSPECIFIED, !isHour, !isMinute, resultCalcWheel);
                    // イベントの発生元が時刻指定 かつ
                    // 反対の要素(時の場合は分、分の場合は時)が指定なしの場合
                } else if (isTime && isUnspecified(tD, !isHour, !isMinute)) {
                    // 指定なしを、00にする
                    setTimeValue(tD, 0, !isHour, !isMinute, resultCalcWheel);
                } else {
                    resultCalcWheel(tD);
                }
            }
        });
    } else {
        $('#' + id + ' ul').off(touchStBindTargetEvent);
    }

    // ドラムロールの表示位置から、時刻の時を取得(指定なしの場合は --)
    var getHour = function (drumroll) {

        // 時の表示位置
        var hourTopPosition = drumroll.find('ul.hour').css('top').replace('px', '');
        // 表示位置から項目インデックスに変換
        var hourIndex = Math.round((hourTopPosition - dr_cen) / dr_ans_h) * -1;
        // インデックスから内容(時の値)を取得
        var hour = drumroll.find('ul.hour li').eq(hourIndex).html();

        // 本来ありえない位置にドラムがある場合への対応
        if (!hour) {
            hour = '00';
        }

        return hour;
    };

    // ドラムロールの表示位置から、時刻の分を取得(指定なしの場合は --)
    var getMinute = function (drumroll) {

        // 分の表示位置
        var minuteTopPosition = drumroll.find('ul.min').css('top').replace('px', '');
        // 表示位置から項目インデックスに変換
        var minuteIndex = Math.round((minuteTopPosition - dr_cen) / dr_ans_h) * -1;
        // インデックスから内容(分の値)を取得
        var minute = drumroll.find('ul.min li').eq(minuteIndex).html();

        // 本来ありえない位置にドラムがある場合への対応
        if (!minute) {
            minute = '00';
        }

        return minute;
    };

    // 時刻が指定なしか判定
    // isHour: 時をチェック対象とする場合はtrue
    // isMinute: 分をチェック対象とする場合はtrue
    var isUnspecified = function (drumroll, isHour, isMinute) {

        // 時の値
        var hour = getHour(drumroll);
        // 分の値
        var minute = getMinute(drumroll);

        // チェック対象の値が -- の場合はtrue
        if ((isHour && hour === Constants.UNSPECIFIED) ||
            (isMinute && minute === Constants.UNSPECIFIED)) {

            return true;

        } else {

            return false;
        }
    };

    // ドラムロール(画面に表示される領域)の中心位置を取得
    var getDrumrollCenter = function (drumroll) {

        // ドラムロールの高さ
        var drumrollHeight = drumroll.height() + 2;
        // ドラムロールの中心から、表示項目の上側の位置を計算
        var drumrollCenter = drumrollHeight / 2 - Constants.ITEM_HEIGHT / 2;

        return drumrollCenter;
    };

    // 指定された時を示す要素を表示する位置を取得
    var getHourTopPx = function (index) {

        var drumrollCenter = getDrumrollCenter(drumroll);
        var hourTop = drumrollCenter - Constants.ITEM_HEIGHT * (Constants.HOUR_COUNT + index);
        var hourTopPx = hourTop + 'px';

        return hourTopPx;
    };

    // 指定された分を示す要素を表示する位置を取得
    var getMinuteTopPx = function (index) {

        var drumrollCenter = getDrumrollCenter(drumroll);
        var minuteTop = drumrollCenter - Constants.ITEM_HEIGHT * (60 / srk_min);
        var minuteTopPx = minuteTop + 'px';

        return minuteTopPx;
    };

    // 指定された時を示すインデックスを取得 (指定なしの場合は --)
    var getHourIndex = function (hour) {

        if (hour === Constants.UNSPECIFIED) {

            hour = Constants.UNSPECIFIED_INDEX;
        }

        return parseInt(hour);
    }

    // 指定された分を示すインデックスを取得 (指定なしの場合は --)
    var getMinuteIndex = function (minute) {

        if (minute === Constants.UNSPECIFIED) {

            minute = 60;
        }

        return minute / srk_min;
    };


    // 時刻(時 または 分)の値を設定
    var setTimeValue = function (drumroll, value, isHourSet, isMinuteSet, afterAction) {

        var drumrollCenter = getDrumrollCenter(drumroll);

        var animateAction = null;

        if (isHourSet) {

            var valueIndex = getHourIndex(value);

            var ulHour = drumroll.find('ul.hour');
            var hourTop = drumrollCenter - Constants.ITEM_HEIGHT * (Constants.HOUR_COUNT + valueIndex);
            var hourTopPx = hourTop + 'px';

            animateAction = function () {

                ulHour.animate({ 'top': hourTopPx }, Constants.ANIMATE_DURATION, function () {

                    afterAction(drumroll);
                });
            };

        } else if (isMinuteSet) {

            var valueIndex = getMinuteIndex(value);

            var ulMinute = drumroll.find('ul.min');
            var minuteTop = drumrollCenter - Constants.ITEM_HEIGHT * valueIndex;
            var minuteTopPx = minuteTop + 'px';

            animateAction = function () {

                ulMinute.animate({ 'top': minuteTopPx }, Constants.ANIMATE_DURATION, function () {

                    afterAction(drumroll);
                });
            };
        }

        if (animateAction) {

            animateAction();
        }
    };
    //結果計算
    var resultCalc = function (tD) {
        var rDay = tD.find('ul.day').css('top').replace('px', '');
        var rDayN = Math.round((rDay - dr_cen) / dr_ans_h) * -1;
        var rDayR = tD.find('ul.day li').eq(rDayN).attr('day');
        var rHour = tD.find('ul.hour').css('top').replace('px', '');
        var rHourN = Math.round((rHour - dr_cen) / dr_ans_h) * -1;
        var rHourR = tD.find('ul.hour li').eq(rHourN).html();
        var rMin = tD.find('ul.min').css('top').replace('px', '');
        var rMinN = Math.round((rMin - dr_cen) / dr_ans_h) * -1;
        var rMinR = tD.find('ul.min li').eq(rMinN).html();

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
    var resultCalcWheel = function (tD) {
        var rDay = tD.find('ul.day').css('top').replace('px', '');
        var rDayN = Math.round((rDay - dr_cen) / dr_ans_h) * -1;
        var rDayR = tD.find('ul.day li').eq(rDayN).attr('day');
        var rHour = tD.find('ul.hour').css('top').replace('px', '');
        var rHourN = Math.round((rHour - dr_cen) / dr_ans_h) * -1;
        var rHourR = tD.find('ul.hour li').eq(rHourN).html();
        var rMin = tD.find('ul.min').css('top').replace('px', '');
        var rMinN = Math.round((rMin - dr_cen) / dr_ans_h) * -1;
        var rMinR = tD.find('ul.min li').eq(rMinN).html();

        // 本来ありえない位置にドラムがある場合への対応
        if (!rHourR) {
            rHourR = '00';
        }
        if (!rMinR) {
            rMinR = '00';
        }
        // 書式設定
        var sTemp = '' + rDayR;
        if (rHourR === '--' || rMinR === '--') {
            var sFormat = sTemp.substr(0, 4) + '/' + sTemp.substr(4, 2) + '/' + sTemp.substr(6, 2)
                + ' ' + '--:--';
            tD.find('input[type="hidden"]').val(sFormat).change();
        } else {
            var sFormat = sTemp.substr(0, 4) + '/' + sTemp.substr(4, 2) + '/' + sTemp.substr(6, 2)
                + ' ' + rHourR + ':' + rMinR;
            tD.find('input[type="hidden"]').val(sFormat).change();
        }
    }

    resultCalc($('#' + id));
};
