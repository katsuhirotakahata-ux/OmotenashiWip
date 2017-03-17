
//
SC9L10101 = function() {
};
/**
 * 来店予定リストのパス
 */
SC9L10101.controllerPath = '/SC9L10101';
SC9L10101.cautionImg = '/Image/infoicon.png';
SC9L10101.tokuImg = '/Image/infoIconToku.png';
SC9L10101.eCareImg = '/Image/infoIconEcare.png';
SC9L10101.todoImg = '/Image/infoIconTodo.png';
SC9L10101.cakeImg = '/Image/infoIconBirthday.png';

SC9L10101.kaisyaCd = '';
SC9L10101.tenpoCd = '';
SC9L10101.kosinDt = '';
SC9L10101.LatestUpdateDate = '';
SC9L10101.time = '';
SC9L10101.reservationList = new Array();
SC9L10101.statusFilter = new Array();
SC9L10101.mokutekiFilter = new Array();
SC9L10101.katudoFilter = new Array();
SC9L10101.tantoFilter = new Array();
SC9L10101.serviceFilter = new Array();

SC9L10101.kensakuFlag = 0;
SC9L10101.Flag = 0;

SC9L10101.load = function(date) {
  $('#divLoadingIcon').show();
  $.ajax({
    type: 'POST',
    url: SC9L10101.controllerPath + '/Load',
    data: {
      'date': date,
    },
    success: function(data) {
      SC9L10101.kaisyaCd = data.CdKaisya;
      SC9L10101.tenpoCd = data.CdTenpo;
      SC9L10101.kosinDt = data.DtKosin;
      SC9L10101.LatestUpdateDate = data.DtKosin;
      SC9L10101.setReservationList(data);
      SC9L10101.reservationList = data.reservationList;
      SC9L10101.setFilter(data);
      SC9L10101.statusFilter = data.statusFilter;
      SC9L10101.mokutekiFilter = data.mokutekiFilter;
      SC9L10101.katudoFilter = data.katudoFilter;
      SC9L10101.tantoFilter = data.tantoFilter;
      SC9L10101.serviceFilter = data.serviceFilter;
      if (data.KbService == '0') {
        $('[id=main] option[value=5]').remove();
      }
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      console.error('来店予定リストの読み込みに失敗: ' + SC9L10101.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
      $('#divLoadingIcon').hide();
    }
  });
};

/**
 * 来店予定チップの内容を更新します
 */
SC9L10101.setReservationList = function(data) {
  $('#chip-list').find('div').remove();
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
  var rearArray = new Array();
  for (var i = 0; i < data.reservationList.length; i++) {
    var item = data.reservationList[i];
    var chip = $('<div id="' + item.CdYoyaku + '" class="reservation-chip"></div>');
    if (item.CdStatus == '01') {
      chip.addClass('schedule-chip');
      $('#chip-list').append(chip);
    } else {
      chip.addClass('already-chip');
      rearArray.push(chip);
    }
    var yoteiTime = '';
    if (item.TmYotei == '0000') {
      yoteiTime = '--:--';
    } else {
      yoteiTime = item.TmYotei.substr(0, 2) + ':' + item.TmYotei.substr(-2);
    }
    chip.append('<div class="chip-date"><div class="chip-time">' + yoteiTime + '</div></div>');

    var meigiName = '';
    if (item.MeigiKnOkyakuse) {
      meigiName += item.MeigiKnOkyakuse + ' ';
    }
    if (item.MeigiKnOkyakume) {
      meigiName += item.MeigiKnOkyakume;
    }
    if (item.MeigiKjOkyakum  != item.SiyosyaKjOkyakum  ||
        item.MeigiKnOkyakuse != item.SiyosyaKnOkyakuse ||
        item.MeigiKnOkyakume != item.SiyosyaKnOkyakume) {
      var siyosyaName = '';
      if (item.SiyosyaKnOkyakuse) {
        siyosyaName += item.SiyosyaKnOkyakuse + ' ';
      }
      if (item.SiyosyaKnOkyakume) {
        siyosyaName += item.SiyosyaKnOkyakume;
      }
      if (siyosyaName) {
        meigiName += '</div><div class="chip-siyosya-name">(使用者：' + siyosyaName + ')';
      }
    }
    if (meigiName) {
        meigiName += '<span>様</span>';
    }
    var scName = '';
    if (item.KjTanto) {
        scName += 'SC：' + item.KjTanto;
        if (item.KjSyainmei) {
            scName += '(' + item.KjSyainmei + ')';
        }
    }
    var serviceName = '';
    if (data.KbService == '1' && item.KjMeka) {
        serviceName = 'ｻｰﾋﾞｽ：' + item.KjMeka;
    }
    var tanto = '';
    if (scName || serviceName) {
        tanto = '担当';
    }
    chip.append('<div class="chip-okyakusama"><div class="chip-okyakusama-name"><div class="chip-meiginin-name"><div class="chip-kana">' + meigiName + '</div><div class="chip-shimei">' + meigiName + '</div></div><div class="chip-meiginin-name-side"><div class="chip-kana">' + meigiName + '</div><div class="chip-shimei">' + meigiName + '</div></div></div><div class="chip-okyakusama-numberPlate"><div class="chip-car-position">社長のご友人</div><div class="chip-car-number">'+ scName +'</div></div></div>');
    //chip.append('<div class="chip-okyakusama"><div class="chip-okyakusama-name"><div class="chip-meiginin-name">' + meigiName + '</div></div><div class="chip-okyakusama-numberPlate"><div class="chip-car-syamei">' + (item.MjSyamei || '') + '　' + (item.KjColor || '') + '</div><div class="chip-car-number">' + (item.KjRikusim || '') + ' ' + (item.KbNosyasyu || '') + ' ' + (item.CdNogyotaid || '') + '</div><div style="float:left;" class="car-number">' + (item.NoNoseiri || '') + '</div></div></div>');
    //var daisyaName = '';
    //if (item.MjDaisyame) {
    //  daisyaName = '代車　<samp class="car-number">' + item.MjDaisyame + '</samp>';
    //}
    chip.append('<div class="chip-carinfo"><div class="chip-carinfo-model-box"><div class="chip-carinfo-model">' + item.MjSyamei + '</div><div class="chip-carinfo-color">' + item.KjColor + '</div></div><div class="chip-carinfo-number-box"><div class="chip-carinfo-number01">' + (item.KjRikusim || '') + ' ' + (item.KbNosyasyu || '') + ' ' + (item.CdNogyotaid || '') + '</div><div class="chip-carinfo-number02">' + item.NoNoseiri + '</div></div></div>');
      //chip.append('<div class="chip-content"><div class="chip-work"><div style="width:242px;">' + (item.MjMokup || '') + '</div><div>' + (item.MjNyusyukko || '') + '</div></div><div class="chip-loaner">' + daisyaName + '</div></div>');
    chip.append('<div class="chip-content"><div class="chip-work"><div class="chip-work-state">' + item.MjMokup + '</div><div class="chip-work-state-side">' + item.MjNyusyukko + '</div></div><div class="chip-loaner">引渡予定：<span>3/3 11：30</span></div></div>');
    //var tenpoTitle = '';
    //var tenpoName = '';
    //if (item.KjHantenpo) {
    //  tenpoTitle = '購入店舗';
    //  tenpoName = item.KjHantenpo;
    //}
    //chip.append('<div class="chip-responsible-title"><div class="chip-tenpo-name">' + tenpoTitle + '</div><div class="chip-sc">' + tanto + '</div></div>');
    //chip.append('<div class="chip-responsible"><div class="chip-tenpo-name">' + (item.KjHantenpo || '') + '</div><div class="chip-sc">' + scName + '</div><div class="chip-service">' + serviceName + '</div></div>');
    //chip.append('<div class="chip-button"><input type="button" class="tying-button" value="来　店"/></div>');
    //chip.append('<div class="chip-button"><div class="tying-button">来　店</div></div>');
    var caution = '';
    if (item.KbRyui != '0') {
        caution = '<li><img src="' + SC9L10101.cautionImg + '"/></li>';
    }
    var toku = '';
    if (item.KbExvip != null && item.KbExvip == 1) {
        toku = '<li><img src="' + SC9L10101.tokuImg + '"/></li>';
    }
    var eCare = '';
    if (item.KbExtecare != null && item.KbExtecare == 1) {
        eCare = '<li><img src="' + SC9L10101.eCareImg + '"/></li>';
    }
    var todo = '';
    if (item.KbTodo != '0') {
        todo = '<li><img src="' + SC9L10101.todoImg + '"/></li>';
    }
    var cake = '';
    if (item.KbExtbirth != null && item.KbExtbirth == 1) {
        cake = '<li><img src="' + SC9L10101.cakeImg + '"/></li>';
    }
    var daisya = '';
    if (item.MjDaisyame) {
        daisya = '<li><img src="' + SC9L10101.daisyaImg + '"/></li>';
    }
    chip.append('<div class="chip-icons"><ul class="chip-icons-list">' + caution + toku + eCare + todo + cake + daisya +'</ul></div>');

    // 削除ボタンを表示するかの判定
    var KbDelete = 0;
    if (item.KbLyoyaku == '1' && item.CdStatus == '01') {
      KbDelete = 1;
    //  chip.append('<div class="del-button"></div>');
    }
      
    // 詳細画面を開く処理
    var parameter =
      'CdVcl=' + (item.CdVcl || 0) +
      '&CdCstmr=' + (item.CdCstmr || 0) +
      '&CdTodoId=' + (item.CdTodoid || 0) +
      '&CdYoyaku=' + (item.CdYoyaku || 0) +
      '&DtYoyaku=' + (data.DtYoyaku || '') +
      '&KbDelete=' + KbDelete;
    chip.append('<div class="chip-parameter">' + parameter + '</div>');
    chip.click(function() {
      var para = $(this).find('.chip-parameter').text();
      SC9L10101.openDetailsDialog(para, SC9L10101.DETAILS_DIALOG_SELECT);
    });
  }
  $('#chip-list').append(rearArray);
  $('#divLoadingIcon').hide();
  //
  $('.tying-button').click(function () {

    return false;
  });

  // 削除ボタンを押した時の処理
  $('.del-button').click(function () {
    SC9L10101.dispDeleteReservation($(this).parent().attr('id'), false);
    return false;
  });

  // 削除画面のキャンセルボタンを押した時の処理
  $('.del-close').on('click', function () {
    // 削除画面
    if ($('#del-pop').is(':visible')) {
      $('#overlay').hide();
      // 表示中の場合は閉じる
      $('#del-pop').hide();
    }
  });
}

/**
 * フィルターの内容を更新します
 */
SC9L10101.setFilter = function(data) {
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
  if (SC9L10101.kensakuFlag == 1) {
    $('#kensaku').click();
  } else {
    // 現在の状態でチップにフィルターをかけます
    $('.sabFilter').each(function() {
      if ($(this).css('display') != 'none') {
        $(this).change();
      }
    });
  }
}

SC9L10101.smbWindow;
SC9L10101.interval;
// SMB画面を開く処理
SC9L10101.openSmbWindow = function(smbUrl) {
  if (smbUrl) {
    if (!SC9L10101.smbWindow || SC9L10101.smbWindow.closed) {
      SC9L10101.smbWindow = window.open(smbUrl, 'popupSmb', 'width=400, height=300, menubar=no, toolbar=no, scrollbars=yes');
      SC9L10101.interval = setInterval(SC9L10101.smbCheck, 1000);
    } else {
      SC9L10101.smbWindow.focus();
    }
  }
}

// 更新処理
SC9L10101.smbCheck = function () {
  // SMB画面が閉じたら来店予定リストを読み込む
  if (SC9L10101.smbWindow.closed) {
    SC9L10101.load($('#SC9L10101-datepicker').val());
    clearInterval(SC9L10101.interval);
  }
}

//
function dateSubmit() {
    SC9L10101.kensakuFlag = 0;
    SC9L10101.kosinDt = '';
    SC9L10101.LatestUpdateDate = '';
    $('#yotei-num').text('0');
    $('#sensya-num').text('0');
    $('#sabis-num').text('0');
    $('#syodan-num').text('0');
    $('#sonota-num').text('0');
    $('#chip-list').find('div').remove();
    SC9L10101.load($('#SC9L10101-datepicker').val());
}
//
function csv() {
  window.open(SC9L10101.controllerPath + '/Csv?date=' + $('#SC9L10101-datepicker').val());
}
//
$(function() {
    // フィルター切り替え機能
    $('#main').change(function() {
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
            SC9L10101.kensakuFlag = 0;
            $('#okyaku').hide();
            $('#kensaku').hide();
            $('#status').show();
            $('#mokuteki').hide();
            $('#katudo').hide();
            $('#tanto').hide();
            $('#service').hide();
            $('#status').val('01').change();
        } else if (optionText == '2') {
            SC9L10101.kensakuFlag = 0;
            $('#okyaku').hide();
            $('#kensaku').hide();
            $('#status').hide();
            $('#mokuteki').show();
            $('#katudo').hide();
            $('#tanto').hide();
            $('#service').hide();
            $('#mokuteki').val('すべて').change();
        } else if (optionText == '3') {
            SC9L10101.kensakuFlag = 0;
            $('#okyaku').hide();
            $('#kensaku').hide();
            $('#status').hide();
            $('#mokuteki').hide();
            $('#katudo').show();
            $('#tanto').hide();
            $('#service').hide();
            $('#katudo').val('すべて').change();
        } else if (optionText == '4') {
            SC9L10101.kensakuFlag = 0;
            $('#okyaku').hide();
            $('#kensaku').hide();
            $('#status').hide();
            $('#mokuteki').hide();
            $('#katudo').hide();
            $('#tanto').show();
            $('#service').hide();
            $('#tanto').val('すべて').change();
        } else if (optionText == '5') {
            SC9L10101.kensakuFlag = 0;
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
    $('.sabFilter').change(function() {
        $(this).blur();
        var optionText = $('#' + this.id + ' option:selected').val();
        if (optionText == 'すべて') {
            $('.reservation-chip').show();
        } else if ($('#main').val() == '1') {
          $('.reservation-chip').hide();
          for (var i = 0; i < SC9L10101.reservationList.length; i++) {
            var item = SC9L10101.reservationList[i];
            if (item.CdStatus == optionText) {
              $('#' + item.CdYoyaku).show();
            }
          }
            $('.' + optionText).show();
        } else if ($('#main').val() == '2') {
          $('.reservation-chip').hide();
          for (var i = 0; i < SC9L10101.reservationList.length; i++) {
            var item = SC9L10101.reservationList[i];
            if (item.CdMokuteki == optionText) {
              $('#' + item.CdYoyaku).show();
            }
          }
        } else if ($('#main').val() == '3') {
          $('.reservation-chip').hide();
          for (var i = 0; i < SC9L10101.reservationList.length; i++) {
            var item = SC9L10101.reservationList[i];
            if (item.MjNyusyukko == optionText) {
              $('#' + item.CdYoyaku).show();
            }
          }
        } else if ($('#main').val() == '4') {
          $('.reservation-chip').hide();
          for (var i = 0; i < SC9L10101.reservationList.length; i++) {
            var item = SC9L10101.reservationList[i];
            if (item.CdTntsc == optionText) {
              $('#' + item.CdYoyaku).show();
            }
          }
        } else if ($('#main').val() == '5') {
          $('.reservation-chip').hide();
          for (var i = 0; i < SC9L10101.reservationList.length; i++) {
            var item = SC9L10101.reservationList[i];
            if (item.KjMeka == optionText) {
              $('#' + item.CdYoyaku).show();
            }
          }
        }
    });
    // 名前検索機能
    $('#kensaku').click(function() {
        SC9L10101.kensakuFlag = 1;
        var name = $('#okyaku').val().replace(/\s+/g, '');
        name = changeKatakana(name);
        name = changeHankaku(name);
        $('.reservation-chip').hide();
        for (var i = 0; i < SC9L10101.reservationList.length; i++) {
          var item = SC9L10101.reservationList[i];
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
    // グラフ表示
    $('#graph-open').click(function() {
      SC9L10101.openGraphDialog();
    });
    // 画面読み込み時に実行
    $(document).ready(function() {
      SC9L10101.load($('#SC9L10101-datepicker').val());
      setInterval(SC9L10101.checkLatestUpdateDate, 1000);
    });
    // 顧客車両検索画面を開きます。
    $(document).on('click', '#newButton', function() {

      $('#divLoadingIcon').show();

      SC9L00402.Show('',
          function() {
            $('#divLoadingIcon').hide();
            $('#overlay').show();
          },
          function(cstId, vclId) {
            $('#overlay').hide();
            // 予約詳細画面を呼び出します
            var parameter =
               'CdVcl=' + (vclId || 0) +
               '&CdCstmr=' + (cstId || 0) +
               '&CdTodoId=0' +
               '&CdYoyaku=0' +
               '&DtYoyaku=' + ($('#SC9L10101-datepicker').val() || '') +
               '&KbDelete=' + 0;
            SC9L10101.openDetailsDialog(parameter, SC9L10101.DETAILS_DIALOG_NEW);
          },
          function() {
            $('#overlay').hide();
          });
    });
    // オーバーレイ押下
    $('#overlay').on('click', function() {

      // 顧客車両検索画面
      if ($('#POPUP_SC9L00402').is(':visible')) {
        $('#overlay').hide();
        // 表示中の場合は閉じる
        SC9L00402.Hide();
      }

      // 削除画面
      if ($('#del-pop').is(':visible')) {
        $('#overlay').hide();
        // 表示中の場合は閉じる
        $('#del-pop').hide();
      }
    });
});
// ひらがなをカタカナに変換
function changeKatakana(str) {
    return str.replace(/[\u3041-\u3096]/g, function(match) {
        var charCode = match.charCodeAt(0) + 0x60;
        return String.fromCharCode(charCode);
    });
}
// 全角カタカナを半角ｶﾀｶﾅに変換
function changeHankaku(str){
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
        'ヴ': 'ｳﾞ', '（' : '(', '）' : ')', 'ー' : 'ｰ',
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
SC9L10101.getAjaxErrorMessage = function(XMLHttpRequest, textStatus, errorThrown) {
  if (errorThrown && errorThrown.message) {
    return errorThrown.message;
  }
  if (XMLHttpRequest.statusText) {
    return XMLHttpRequest.statusText;
  }
};


/**
 * グラフ画面のID
 */
SC9L10101.graphDialogId = 'POPUP_GRAPH';

/**
 * グラフ画面を開きます。
 */
SC9L10101.openGraphDialog = function() {
  if ($('#divLoadingIcon').is(':visible')) {
    return;
  }
  $('#divLoadingIcon').show();
  var frame = $('<iframe ' +
    'id="' + SC9L10101.graphDialogId + '" ' +
    'class="graph-dialog-popup" ' +
    'src="' + SC9L10101.controllerPath + '/Graph?date=' + $('#SC9L10101-datepicker').val() + '" ' +
    'scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');
  $('body').append(frame);
  frame.load(function() {
    $('#divLoadingIcon').hide();
    $(this).show();
  });
};

/**
 * グラフ画面を閉じます。
 */
SC9L10101.closeGraphDialog = function() {
  // iFrame削除前にbodyのテキストボックスにフォーカスを移す
  var dummyText = $('<input type="text" />');
  $('body').append(dummyText);
  dummyText.focus();
  dummyText.remove();

  $('#' + SC9L10101.graphDialogId).hide();

  setTimeout(function() {
    $('#' + SC9L10101.graphDialogId).remove();
  }, 1000);
};

/**
 * 予約詳細画面のID
 */
SC9L10101.detailsDialogId = 'POPUP_SC9L10103';

/**
 * 予約詳細画面のパス
 */
SC9L10101.detailsDialogPath = '/SC9L10103';

/**
 * 予約詳細画面の表示モード
 */
SC9L10101.detailsDialogMode = null;

/**
 * 新規作成で予約詳細画面を開く
 */
SC9L10101.DETAILS_DIALOG_NEW = 0;

/**
 * 予約リストを選択して予約詳細画面を開く
 */
SC9L10101.DETAILS_DIALOG_SELECT = 1;

/**
 * 予約詳細画面を開きます。
 * @param {string} parameter - 詳細画面のパラメータ
 * @param {string} mode - 詳細画面の表示モード
 */
SC9L10101.openDetailsDialog = function(parameter, mode) {
  if ($('#divLoadingIcon').is(':visible')) {
    return;
  }
  $('#divLoadingIcon').show();
  SC9L10101.detailsDialogMode = mode;
  var frame = $('<iframe ' +
    'id="' + SC9L10101.detailsDialogId + '" ' +
    'class="details-dialog-popup" ' +
    'src="' + SC9L10101.detailsDialogPath + '?' + parameter + '" ' +
    'scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');
  $('body').append(frame);
  frame.load(function() {
    $('#divLoadingIcon').hide();
    $(this).show();
  });
};

/**
 * 予約詳細画面を登録して閉じます。
 */
SC9L10101.registDetailsDialog = function() {
  // iFrame削除前にbodyのテキストボックスにフォーカスを移す
  var dummyText = $('<input type="text" />');
  $('body').append(dummyText);
  dummyText.focus();
  dummyText.remove();

  $('#' + SC9L10101.detailsDialogId).hide();

  setTimeout(function() {
    $('#' + SC9L10101.detailsDialogId).remove();
  }, 1000);

  // 画面のデータを更新します
  SC9L10101.load($('#SC9L10101-datepicker').val());
};

/**
 * 予約詳細画面をキャンセルして閉じます。
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 */
SC9L10101.cancelDetailsDialog = function(vclCd, cstmrCd) {
  // iFrame削除前にbodyのテキストボックスにフォーカスを移す
  var dummyText = $('<input type="text" />');
  $('body').append(dummyText);
  dummyText.focus();
  dummyText.remove();

  $('#' + SC9L10101.detailsDialogId).hide();

  setTimeout(function() {
    $('#' + SC9L10101.detailsDialogId).remove();
  }, 1000);

  if (SC9L10101.detailsDialogMode == SC9L10101.DETAILS_DIALOG_NEW) {
    // 不要な車両基本、顧客基本の削除
    SC9L10101.deleteVclAndCstmr(vclCd, cstmrCd);
  }
};

/**
 * 新規作成された車両情報と顧客情報を削除します
 * @param {number} vclCd - 車両ID
 * @param {number} cstmrCd - 顧客ID
 */
SC9L10101.deleteVclAndCstmr = function(vclCd, cstmrCd) {
  $.ajax({
    type: 'POST',
    url: SC9L10101.controllerPath + '/DeleteVclAndCstmr',
    data: {
      'vclCd': vclCd,
      'cstmrCd': cstmrCd,
    },
    success: function(data) {
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      alert('車両情報と顧客情報の削除に失敗: ' + SC9L10101.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
}

/**
 * 削除画面を表示します
 * @param {string} yoyakuCd - 予約ID
 * @param {Boolean} close - 詳細画面を閉じる処理
 */
SC9L10101.dispDeleteReservation = function(yoyakuCd, close) {
  $('#overlay').show();
  $('#del-pop').show();
  $('#del-cancel').focus();
  $('#del-ok').unbind('click');
  $('#del-ok').on('click', function() {
    SC9L10101.deleteReservation(yoyakuCd, close);
    $('#overlay').hide();
    $('#del-pop').hide();
  });
}
/**
 * 来店予定リストを削除します
 * @param {string} yoyakuCd - 予約ID
 * @param {Boolean} close - 詳細画面を閉じる処理
 */
SC9L10101.deleteReservation = function (yoyakuCd, close) {
  $.ajax({
    type: 'POST',
    url: SC9L10101.controllerPath + '/DeleteReservation',
    data: {
      'yoyakuCd': yoyakuCd,
    },
    success: function (data) {
      if (data) {
        console.error(data);
        alert('予約の削除に失敗しました');
      } else if (close) {
        // 詳細画面のキャンセル処理を行う
        document.getElementById(SC9L10101.detailsDialogId).contentWindow.SC9L10103.cancel();
        // 詳細画面を閉じる
        SC9L10101.registDetailsDialog();
      } else {
        // 画面の再読み込みを行う
        SC9L10101.load($('#SC9L10101-datepicker').val());
      }
    },
    error: function (XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      alert('来店予定リストの削除に失敗: ' + SC9L10101.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
}

/**
 * 最新更新日時を取得します
 * @param {number} yoyakuDt - 予約年月日
 */
SC9L10101.getLatestUpdateDate = function (yoyakuDt) {
  $.ajax({
    type: 'POST',
    url: SC9L10101.controllerPath + '/GetLatestUpdateDate',
    data: {
      'yoyakuDt': yoyakuDt,
    },
    success: function (data) {
      SC9L10101.LatestUpdateDate = data;
    },
    error: function (XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      console.error('最新更新日時の取得に失敗: ' + SC9L10101.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
}

/**
 * 来店予定リストDBが更新された時に画面を更新します
 */
SC9L10101.checkLatestUpdateDate = function() {
  // ローディングアイコンが表示されていたら更新処理を行わない
  if ($('#divLoadingIcon').is(':visible')) {
    return;
  }
  // カレンダーが表示されていたら更新処理を行わない
  if ($('#ui-datepicker-div').is(':visible')) {
    return;
  }
  // フィルターを選択中の時は更新処理を行わない
  if ($('#main').is(':focus')) {
    return;
  } else if ($('.sabFilter').is(':focus')) {
    return;
  }
  // お客様名検索を入力中の時は更新処理を行わない
  if ($('#okyaku').is(':focus')) {
    return;
  }
  // 顧客車両検索画面が表示されていたら更新処理を行わない
  if ($('#POPUP_SC9L00402').is(':visible')) {
    return;
  }
  // グラフが表示されていたら更新処理を行わない
  if ($('#' + SC9L10101.graphDialogId).is(':visible')) {
    return;
  }
  // 予約詳細画面が表示されていたら更新処理を行わない
  if ($('#' + SC9L10101.detailsDialogId).is(':visible')) {
    return;
  }
  SC9L10101.getLatestUpdateDate($('#SC9L10101-datepicker').val());
  if (SC9L10101.LatestUpdateDate > SC9L10101.kosinDt) {
    SC9L10101.load($('#SC9L10101-datepicker').val());
  }
}