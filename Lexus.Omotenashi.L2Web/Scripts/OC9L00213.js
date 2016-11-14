/**
 * @fileoverview 情報共通部品 - 来店者情報関連で利用するJavaScript
 */

OC9L00213 = function() {
}

/**
 * 来店者情報を管理するコントローラへのパスを設定します。
 */
OC9L00213.setControllerPath = function(path) {
  OC9L00213.controllerPath = path;
}

/**
 * 来店者情報を管理するコントローラへのパス
 */
OC9L00213.controllerPath = 'OC9L00213';

/**
 * 対象データの会社コード
 */
OC9L00213.KaisyaCode = '';

/**
 * 対象データの店舗コード
 */
OC9L00213.TenpoCode = 0;

/**
 * 対象データの来店通知ID
 */
OC9L00213.RaitenTutiId = 0;

/**
 * 来店者情報を読み込みます。
 * @param {string} KaisyaCode - 会社コード
 * @param {string} TenpoCode - 会社コード
 * @param {number} RaitenTutiId - 来店通知ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00213.load = function(KaisyaCode, TenpoCode, RaitenTutiId) {
  OC9L00213.KaisyaCode = KaisyaCode;
  OC9L00213.TenpoCode = TenpoCode;
  OC9L00213.RaitenTutiId = RaitenTutiId;
  var dfd = jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00213.controllerPath + '/Load',
    data: {
      'KaisyaCode': KaisyaCode,
      'TenpoCode': TenpoCode,
      'RaitenTutiId': RaitenTutiId,
    },
    success: function (data) {
      OC9L00213.setModel(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('来店者情報の読み込みに失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
 * 来店者情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00213.commit = function() {
  var dfd = jQuery.Deferred();
  var data = OC9L00213.getModel();
  var result = $.ajax({
    type: 'POST',
    url: OC9L00213.controllerPath + '/Commit',
    contentType: 'application/json',
    data: JSON.stringify(data),
    success: function(msg) {
      if (msg == 'OK') {
        dfd.resolve();
      } else {
        console.error(msg);
        dfd.reject('来店者情報の保存に失敗: ' + msg);
      }
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('来店者情報の保存に失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
 * 来店者情報の入力を制御します。
 * @param {boolean} readOnly - true の場合は読み込み専用。false なら編集可能
 */
OC9L00213.setReadOnly = function(readOnly) {
}

/**
 * 来店者情報を画面に設定します。
 * @param {Object} data - 来店者情報
 */
OC9L00213.setModel = function(data) {
    $(".popupChip.visitChip").html(data);

    //face
    $('.faceList span:not(.pac)').on('click', function (e) {
        if ($(this).hasClass('faceAdd')) {
            $('#overlay').show();
            $('.popupAddCompanion').show();
        } else {
            if (!$(this).hasClass('FSelected')) {
                $(this).addClass('FSelected');
                $(this).siblings().removeClass('FSelected');

                var index = $('.faceList span').index(this);
                $('.visitorInfo:not(.hidden)').addClass('hidden');
                $('.visitorInfo:eq(' + index + ')').removeClass('hidden');
            }
        }
    });

    //閉じるボタン
    $('.closeButton').on('click', function () {
        OC9L00213.load(OC9L00213.KaisyaCode, OC9L00213.TenpoCode, OC9L00213.RaitenTutiId);
        $('#overlay').hide();
    });

    //リスト左矢印押下
    $('.faceListLeftArrow').on('click', function () {
        if ($('.faceList span:first', this.parentNode).hasClass('hidden')) {
            $('.faceList span:not(.hidden):last', this.parentNode).addClass('hidden');
            $('.faceList span:not(.hidden):first', this.parentNode).prev().removeClass('hidden');
        }
    });

    //リスト右矢印押下
    $('.faceListRightArrow').on('click', function () {
        if ($('.faceList span:last', this.parentNode).hasClass('hidden')) {
            $('.faceList span:not(.hidden):first', this.parentNode).addClass('hidden');
            $('.faceList span:not(.hidden):last', this.parentNode).next().removeClass('hidden');
        }
    });

    //drag&drop
    $('.popupAddCompanion .faceList span').draggable({
        helper: "clone",
        containment: "document",
        start: function (event, ui) {
            isOperation = true;
            // ﾄﾞﾗｯｸﾞ対象を半透明へ
            $(this).css({ opacity: 0.3 });
        },
        stop: function (event, ui) {
            isOperation = false;
            // ﾄﾞﾗｯｸﾞ対象を半透明から解除
            $(this).css({ opacity: 1 });
        }
    }
    );

    $('.btn-kankei').droppable({
        accept: ".faceChip",
        tolerance: 'intersect',
        hoverClass: 'dropTargetVisitChip',
        drop: function (event, ui) {
            OC9L00213.FaceDragRelationChip($("img", ui.draggable).attr('id'), $(this).attr('value'), $(ui.draggable).html());
        }
    }
    );

    //続柄ボタン
    $('.inputRowBoxArea').children('.inputRowBox1').on('click', function (e) {
        if (!$(this).hasClass('activebtn')) {
            $(this).addClass('activebtn');
            $(this).siblings('.inputRowBox1').removeClass('activebtn');
            if(!$(this).closest('.visitorInfo').hasClass('modified')){
                $(this).closest('.visitorInfo').addClass('modified');
            }
        }
    });

    //delボタン
    $('.delFacebtn').on('click', function (e) {
        $.ajax({
            type: 'POST',
            url: OC9L00213.controllerPath + '/DelFaceChip',
            data: {
                'FaceNotifyId': $(this).next('img').attr('id'),
                'RaitenTutiId': OC9L00213.RaitenTutiId,
            },
            success: function (data) {
                if (data == 1) {
                    OC9L00213.load(OC9L00213.KaisyaCode, OC9L00213.TenpoCode, OC9L00213.RaitenTutiId);
                }
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                console.error(XMLHttpRequest);
            }
        });
    });

    //初期表示
    $('.faceList:not(.pac) span:not(.faceAdd):first').click();

    //INPUT修正
    $('input', '.popupChip.visitChip').change(function () {
        if (!$(this).closest('.visitorInfo').hasClass('modified')) {
            $(this).closest('.visitorInfo').addClass('modified');
        }
    });
}

OC9L00213.FaceDragRelationChip = function(dragId, dropVal,addHtml) {
    $('#' + dragId).parent().remove();
    if ($('.popupAddCompanion .faceList span:nth-last-child(2)').hasClass('hidden')) {
        $('.popupAddCompanion .faceList span:not(:last):not(.hidden)').next().removeClass('hidden');
    }

    $.ajax({
        type: 'POST',
        url: OC9L00213.controllerPath + '/InsertFaceDragRelationChip',
        data: {
            'FaceNotifyId': dragId,
            'RelationVal': dropVal,
            'RaitenTutiId': OC9L00213.RaitenTutiId,
        },
        success: function (data) {
            if (data == 1) {
                var html = '<span class="faceChip">' + addHtml + '</span>';
                var target = $('.faceList:not(.pac) span:not(.faceAdd):last');

                var index = $('.faceList:not(.pac) span:not(.hidden)').index(target);
                if (index == 2) {
                    $('.faceList:not(.pac) span:not(.hidden):first').addClass('hidden');
                }
                $('.faceList:not(.pac) .faceAdd').before(html);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
        }
    });
}

    
/**
 * 来店者情報を画面から取得します。
 * @return {Object} 来店者情報
 */
OC9L00213.getModel = function() {
    var data = { visitorList: [] };
    $('.visitorInfo').each(function (index, element) {
        if ($(element).hasClass('modified')) {
            visitorInfo = {
                rttCd: OC9L00213.RaitenTutiId,
                kaotutiCd: $('.faceList:not(.pac) span:eq(' + index + ') img').attr('id'),
                okyakuseKn: $('#kanasei', element).val(),
                okyakumeKn: $('#kanamei', element).val(),
                okyakumKj: $('#kanzime', element).val(),
                zokugaraKb: $('.inputRowBoxArea .activebtn', element).index(),
            };
            data['visitorList'].push(visitorInfo);
        }
    });
  return data;
}

/**
 * 一週間を示すミリ秒
 * @const {number}
 */
var ONE_WEEK_MILLISECONDS = 1000 * 60 * 60 * 24 * 7;



/**
 * 現在時刻を設定する
 */
function setHeaderDateTime() {
  $('#header-time').text(formatDateTime(new Date()));
}

/**
 * 現在の日付を取得する
 * @return {string} yyyy/MM/dd にフォーマットされた文字列
 */
function getCurrentDateString() {
  return getDateString(new Date());
}

/**
 * 日付を yyyy/MM/dd のフォーマットで取得する
 * @param {Date} date - 対象日付
 * @return {string} yyyy/MM/dd にフォーマットされた文字列
 */
function getDateString(date) {
  var text = '';
  if (date) {
    text += date.getFullYear() + '/';
    text += ('0' + (date.getMonth() + 1)).slice(-2) + '/';
    text += ('0' + date.getDate()).slice(-2);
  }
  return text;
}

/**
 * 日付を MM/dd のフォーマットで取得する
 * @param {Date} date - 対象日付
 * @return {string} MM/dd にフォーマットされた文字列
 */
function getMonthDayString(date) {
  var text = '';
  if (date) {
    text += ('0' + (date.getMonth() + 1)).slice(-2) + '/';
    text += ('0' + date.getDate()).slice(-2);
  }
  return text;
}

/**
 * 時刻を hh:mm のフォーマットで取得する
 * @param {Date} time - 対象時刻
 * @return {string} hh:mm にフォーマットされた文字列
 */
function getTimeString(time) {
  var text = '';
  if (time) {
    text += ('0' + time.getHours()).slice(-2) + ':';
    text += ('0' + time.getMinutes()).slice(-2);
  }
  return text;
}

/**
 * 日付を 元号○年○月○日 のフォーマットで取得する
 * @param {Date} date - 対象日付
 * @return {string} 元号○年○月○日 にフォーマットされた文字列
 */
function getWarekiDateString(date) {
  var wareki = '';
  if (date) {
    wareki = date.toLocaleDateString('ja-JP-u-ca-japanese',
      { era: 'long', year: 'numeric', month: 'long', day: 'numeric' });
    // IE11では取得した和暦が'月‎月'の3文字(中央に不明な空白文字)となる場合がある
    // ※文字コード '月'8206 '‎'24180 '月'8206
    wareki = wareki.replace('月‎月', '月');
  }
  return wareki;
}

/**
 * yyyyMMdd形式の日付文字列をMM/dd形式の日付文字列に変換する
 * @param {string} yyyymmdd - yyyyMMdd形式の日付文字列
 * @return {string} MM/dd形式の日付文字列
 */
function convertYYMMDDtoMMsDD(yyyymmdd) {
  if (yyyymmdd) {
    return yyyymmdd.substr(4, 2) + '/' + yyyymmdd.substr(6, 2);
  }
  return '';
}

/**
 * hhmm形式の時刻文字列をhh:mm形式の時刻文字列に変換する
 * @param {string} hhmm - hhmm形式の時刻文字列
 * @return {string} hh:mm形式の時刻文字列
 */
function convertHHMMtoHHcMM(hhmm) {
  if (hhmm) {
    return hhmm.substr(0, 2) + ':' + hhmm.substr(2, 2);
  }
  return '';
}

/**
 * Ajax の通信で発生したエラーメッセージを取得します。
 * @param {Object} XMLHttpRequest - 
 */
function getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
}
