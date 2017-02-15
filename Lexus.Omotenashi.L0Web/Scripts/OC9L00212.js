/**
 * @fileoverview 情報共通部品 - 	受付情報関連で利用するJavaScript
 */

OC9L00212 = function () {
}

/**
 * 受付情報を管理するコントローラへのパスを設定します。
 */
OC9L00212.setControllerPath = function (path) {
    OC9L00212.controllerPath = path;
}

/**
 * 受付情報を管理するコントローラへのパス
 */
OC9L00212.controllerPath = 'OC9L00212';

/**
 * 対象データの会社コード
 */
OC9L00212.KaisyaCode = '';

/**
 * 対象データの店舗コード
 */
OC9L00212.TenpoCode = 0;

/**
 * 対象データの来店通知ID
 */
OC9L00212.RaitenTutiId = 0;

/**
 * 対象データの来店目的コード
 */
OC9L00212.RaitenMokutekiCode = 0;

/**
 * 対象データの来店目的名称
 */
OC9L00212.RaitenMokutekiName = "";

/**
 * 対象データの待ち/外出区分
 */
OC9L00212.MatiGaisyutuKbn = 0;

/**
 * 対象データの戻り予定日(dd/mm形式の文字列)
 */
OC9L00212.ModoriDate = "";

/**
 * 対象データの戻り予定時間(ｈｈ/mi形式の文字列)
 */
OC9L00212.ModoriTime = "";

/**
 * 受付情報を読み込みます。
 * @param {string} KaisyaCode - 会社コード
 * @param {string} TenpoCode - 会社コード
 * @param {number} RaitenTutiId - 来店通知ID
 * @param {number} RaitenMokutekiCode - 来店目的コード
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00212.load = function(KaisyaCode, TenpoCode, RaitenTutiId, RaitenMokutekiCode, RaitenMokutekiName, MatiGaisyutuKbn, ModoriDate, ModoriTime) {
  OC9L00212.KaisyaCode = KaisyaCode;
  OC9L00212.TenpoCode = TenpoCode;
  OC9L00212.RaitenTutiId = RaitenTutiId;
  OC9L00212.RaitenMokutekiCode = RaitenMokutekiCode;
  OC9L00212.RaitenMokutekiName = RaitenMokutekiName;
  OC9L00212.MatiGaisyutuKbn = MatiGaisyutuKbn;
  OC9L00212.ModoriDate = ModoriDate;
  OC9L00212.ModoriTime = ModoriTime;
  var dfd = jQuery.Deferred();
  $.ajax({
    type: 'POST',
    url: OC9L00212.controllerPath + '/Load',
    data: {
      'KaisyaCode': KaisyaCode,
      'TenpoCode': TenpoCode,
      'RaitenTutiId': RaitenTutiId,
      'RaitenMokutekiCode': RaitenMokutekiCode,
      'RaitenMokutekiName': RaitenMokutekiName,
      'MatiGaisyutuKbn': MatiGaisyutuKbn,
      'ModoriDate': ModoriDate,
      'ModoriTime': ModoriTime,
    },
    success: function(data) {
      OC9L00212.setModel(data);
      dfd.resolve();
    },
    error: function(XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      dfd.reject('受付情報の読み込みに失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
    }
  });
  return dfd.promise();
}

/**
 * 受付情報を設定します。
 * @param {object} data - 受付情報
 * @param {string} KaisyaCode - 会社コード
 * @param {string} TenpoCode - 会社コード
 * @param {number} RaitenTutiId - 来店通知ID
 * @param {number} RaitenMokutekiCode - 来店目的コード
 */
OC9L00212.setData = function (data, KaisyaCode, TenpoCode, RaitenTutiId, RaitenMokutekiCode, RaitenMokutekiName, MatiGaisyutuKbn, ModoriDate, ModoriTime) {
    OC9L00212.KaisyaCode = KaisyaCode;
    OC9L00212.TenpoCode = TenpoCode;
    OC9L00212.RaitenTutiId = RaitenTutiId;
    OC9L00212.RaitenMokutekiCode = RaitenMokutekiCode;
    OC9L00212.RaitenMokutekiName = RaitenMokutekiName;
    OC9L00212.MatiGaisyutuKbn = MatiGaisyutuKbn;
    OC9L00212.ModoriDate = ModoriDate;
    OC9L00212.ModoriTime = ModoriTime;

    OC9L00212.setModel(data);
};

/**
 * 受付情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00212.commit = function () {
    var dfd = jQuery.Deferred();
    var data = OC9L00212.getModel();
    var result = $.ajax({
        type: 'POST',
        url: OC9L00212.controllerPath + '/Commit',
        contentType: 'application/json',
        data: JSON.stringify(data),
        success: function (msg) {
            if (msg == 'OK') {
                dfd.resolve();
            } else {
                console.error(msg);
                dfd.reject('受付情報の保存に失敗: ' + msg);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            dfd.reject('受付情報の保存に失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
        }
    });
    return dfd.promise();
}

/**
 * 受付情報の入力を制御します。
 * @param {boolean} readOnly - true の場合は読み込み専用。false なら編集可能
 */
OC9L00212.setReadOnly = function (readOnly) {
}

/**
 * 受付情報を画面に設定します。
 * @param {Object} data - 受付情報
 */
OC9L00212.setModel = function (data) {
    $(".popupChip.bookChip2").html(data);

    var date = new Date();
    var nowDate = ('00' + (date.getMonth() + 1)).slice(-2) + "/" + ('00' + (date.getDate())).slice(-2);
    var inputData = $("#modoriDate").val();
    if (inputData == nowDate) {
        // 選択されて日付が本日の場合、戻り時間の表示を現在時刻以降にする
        OC9L00221.setTimebox($("#modoriTime"), $("#ModoriTimeInterval").val(), true);
    }
    else {
        // 選択されて日付が本日以外の場合、戻り時間の表示を全部にする
        OC9L00221.setTimebox($("#modoriTime"), $("#ModoriTimeInterval").val(), false);
    }

    //Common.setTimebox($("#modoriTime"), 15, { my: "left top", at: "right top", collision: "fit" });

    // OC9L00209から来店目的分類を取得
    var kbMokuteki = OC9L00209.kbMokuteki;
    // 待ち外出区分
    var kbMatiGaisyutu = $('.popupChip.bookChip2').find(".activebtn").data("kbn");

    var fgYotei = $('.popupChip.bookChip2').find('#YoyokuFlg').val();

    // 戻り予定時間の入力無効化／無効化解除
    SetDiabledModoriTime(kbMokuteki, kbMatiGaisyutu, fgYotei);

    $('#modoriDate').datepicker({
        showWeek: false,
        showMonth: false,
        dateFormat: 'mm/dd'
    });

    $(".matiazukariKb").click(function () {
        $(".matiazukariKb").removeClass("activebtn");
        $(this).addClass("activebtn");
        // OC9L00209から来店目的分類を取得
        var kbMokuteki = OC9L00209.kbMokuteki;
        // 戻り時間の更新
        GetModoriTime(kbMokuteki);
    });

    $("#InputAssistance li").click(function () {
        $("#sntagymeMj").val($("#sntagymeMj").val() + $(this).data("value") + "\n");

        // 追加した場合は、スクロールを最下部へ
        var psconsole = $("#sntagymeMj");
        psconsole.scrollTop(
            psconsole[0].scrollHeight - psconsole.height()
        );
    });

    $("#sntagymeMj").bind('input propertychange', function (e) {
        OC9L00212.maxLengthCheck(this, 1024);
    });

    // 既にその他ご用命が存在する場合は、あらかじめ改行しておく。
    if ($("#sntagymeMj").val() != "") {
        $("#sntagymeMj").val($("#sntagymeMj").val() + "\n");
    }

    // 戻り日付変更
    $(document).on("change", "#modoriDate", function () {
        var inputData = $(this).val();
        var date = new Date();
        var nowDate = ('00' + (date.getMonth() + 1)).slice(-2) + "/" + ('00' + (date.getDate())).slice(-2);
        if (inputData == nowDate) {
            // 選択されて日付が本日の場合、戻り時間の表示を現在時刻以降にする
            OC9L00221.setTimebox($("#modoriTime"), $("#ModoriTimeInterval").val(), true);
        }
        else {
            // 選択されて日付が本日以外の場合、戻り時間の表示を全部にする
            OC9L00221.setTimebox($("#modoriTime"), $("#ModoriTimeInterval").val(), false);
        }
    });
}

/**
 * 受付情報を画面から取得します。
 * @return {Object} 受付情報
 */
OC9L00212.getModel = function () {
    var currentDate = $("#modoriDate").datepicker("getDate") || new Date();
    var modoriYear = currentDate.getFullYear()
    var data = {
        kaisyaCd: OC9L00212.KaisyaCode,
        tenpoCd: OC9L00212.TenpoCode,
        rttCd: OC9L00212.RaitenTutiId,
        mokutekiCd: OC9L00212.RaitenMokutekiCode,
        mokutekiMj: OC9L00212.RaitenMokutekiName,
        matiazukariKb: $(".matiazukariKb.activebtn").data("kbn"),
        modoriDd: modoriYear + $("#modoriDate").val().replace("/", ""),
        modoriTm: $("#modoriTime").val().replace(":", ""),
        sntagymeMj: $("#sntagymeMj").val()
    };
    return data;
}

/**
 * 文字列最大桁数入力制限
 * @return {String} 
 */
OC9L00212.maxLengthCheck = function (str, maxLen) {
    var w = 0;
    var tempCount = 0;
    for (var i = 0; i < str.value.length; i++) {
        var c = str.value.charCodeAt(i);
        if ((c >= 0x0001 && c <= 0x007e) || (0xff60 <= c && c <= 0xff9f)) {
            w++;
        }
        else {
            w += 2;
        }
        if (w > maxLen) {
            str.value = str.value.substr(0, i);
            break;
        }
    }
}

/**
 * 来店目的変更イベント
 * @param {string} kbMokuteki - 来店目的分類
 */
OC9L00212.changeMokuteki = function (kbMokuteki) {
    // 戻り時間の設定
    GetModoriTime(kbMokuteki);
}

/**
 * 戻り予定時間の取得
 * @param {string} kbMokuteki - 来店目的分類
 */
function GetModoriTime(kbMokuteki) {
    if ($('.popupChip.bookChip2').find('#YoyokuFlg').val() == "1") {
        return;
    }

    // 待ち外出区分
    var kbMatiGaisyutu = $('.popupChip.bookChip2').find(".activebtn").data("kbn");
    var fgYotei = $('.popupChip.bookChip2').find('#YoyokuFlg').val();
    // 戻り予定時間の入力無効化／無効化解除
    SetDiabledModoriTime(kbMokuteki, kbMatiGaisyutu, fgYotei);

    // 「1:サービス」「2:洗車」
    if (kbMokuteki == "1" || kbMokuteki == "2") {
        var postParam = {
            RaitenTutiId: $('.popupChip.bookChip2').find("#RaitenTutiId").val(),
            KokyakuId: $('.popupChip.bookChip2').find("#KokyakuId").val(),
            SyaryoId: $('.popupChip.bookChip2').find("#SyaryoId").val()
        };

        // 通知
        $.post(
            OC9L00212.controllerPath + '/GetModoriTimeAtCarWash',
            postParam
        ).done(function (data) {
            if (data.ResultCode == "0") {
                $('.popupChip.bookChip2').find("#NoWash").val(data.WashNo);
                $('.popupChip.bookChip2').find("#modoriDate").val(data.ModoriDate);
                $('.popupChip.bookChip2').find("#modoriTime").val(data.ModoriTime);
            }
        });
    }
}

/**
 * 戻り予定時間の入力無効化／無効化解除
 * @param {string} kbMokuteki - 来店目的分類
 * @param {string} kbMatiGaisyutu - 待ち外出区分
 */
function SetDiabledModoriTime(kbMokuteki, kbMatiGaisyutu, yoyakuFlg) {

    if (yoyakuFlg == "1") {
        $('.popupChip.bookChip2').find("#modoriDate").prop('disabled', false);
        $('.popupChip.bookChip2').find("#modoriTime").prop('disabled', false);
        return;
    }

    // 「1:サービス」「2:洗車」＆「1:待ち」
    if ((kbMokuteki == "1" || kbMokuteki == "2") && kbMatiGaisyutu == "1") {
        // 読み取り専用
        $('.popupChip.bookChip2').find("#modoriDate").prop('disabled', true);
        $('.popupChip.bookChip2').find("#modoriTime").prop('disabled', true);
    }
    else {
        // 読み取り専用解除
        $('.popupChip.bookChip2').find("#modoriDate").prop('disabled', false);
        $('.popupChip.bookChip2').find("#modoriTime").prop('disabled', false);
    }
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
