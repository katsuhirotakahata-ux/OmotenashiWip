/**
 * @fileoverview 詳細共通ヘッダーで利用するJavaScript
 */
OC9L00229 = function () {
}

$.ajaxSetup({
    cache: false, // こいつを追加
});

/**
 * 来店詳細画面を管理するコントローラへのパス
 */
OC9L00229.controllerPath = 'OC9L00229';

OC9L00229.cstmrCd = 0;
OC9L00229.rttCd = 0;
OC9L00229.vclCd = 0;

OC9L00229.birthdayList = {};

OC9L00229.nameChangeFlg = '0';

OC9L00229.editNow = '0';

/**
 * 一週間を示すミリ秒
 * @const {number}
 */
OC9L00229.ONE_WEEK_MILLISECONDS = 1000 * 60 * 60 * 24 * 7;

/**
 * 誕生日マークの表示を更新する
 * @param {string} date - 判定する日付(YYYYMMDD)
 */
OC9L00229.updateBirthdayMark = function (date) {

    if (OC9L00229.isBirthdayWithinOneWeek(date)) {
        $('#birthdayIcon').css('display', '');
    } else {
        $('#birthdayIcon').css('display', 'none');
    }

    if (OC9L00229.isBirthdayWithinOneWeekHonin(date)) {
        $('.reservation-information-Birthdays').css('display', '');
    } else {
        $('.reservation-information-Birthdays').css('display', 'none');
    }
};

/**
 * 一週間以内に誕生日があるか判定する
 * @param {string} date - 判定する日付(YYYYMMDD)
 * @return {boolean} 一週間以内に誕生日がある場合は true
 */
OC9L00229.isBirthdayWithinOneWeek = function (date) {
    var re = false;
    for (var i = 0; i < OC9L00229.birthdayList.length; i++) {
        if (OC9L00229.isWithinOneWeek(date, OC9L00229.birthdayList[i])) {
            re = true;
            break;
        }
    }
    return re;
};

/**
 * 一週間以内に誕生日があるか判定する(本人のみ)
 * @param {string} date - 判定する日付(YYYYMMDD)
 * @return {boolean} 一週間以内に誕生日がある場合は true
 */
OC9L00229.isBirthdayWithinOneWeekHonin = function (date) {
    var re = false;
    if (OC9L00229.birthdayList !=null && OC9L00229.isWithinOneWeek(date, OC9L00229.birthdayList[0])) {
        re = true;
    }
    return re;
};

/**
 * 一週間以内か判定する
 * @param {string} date - 判定する日付(YYYYMMDD)
 * @param {string} birthday - 誕生日(YYYYMMDD)
 * @return {boolean} 一週間以内の場合は true
 */
OC9L00229.isWithinOneWeek = function (date, birthday) {
    // 判定する日付
    var nd = new Date(date.substr(0, 4), parseInt(date.substr(4, 2), 10) - 1, date.substr(6, 2));
    // 誕生日（年は判定する日付の年）
    var bd = new Date(date.substr(0, 4), parseInt(birthday.substr(4, 2), 10) - 1, 1);
    bd.setDate(bd.getDate() + (parseInt(birthday.substr(6, 2), 10) - 1));
    //var bd = new Date(date.substr(0, 4), parseInt(birthday.substr(4, 2), 10) - 1, birthday.substr(6, 2));

    if (nd.getMonth() == 0 && bd.getMonth() == 11) {
        bd.setFullYear(bd.getFullYear() - 1);
    }
    if (bd - nd < -OC9L00229.ONE_WEEK_MILLISECONDS) {
        bd.setFullYear(bd.getFullYear() + 1);
    }
    if (bd - nd <= OC9L00229.ONE_WEEK_MILLISECONDS) {
        return true;
    }
    return false;
};
/**
 * 値をセットする（Razorの構文エラー回避用）
 * @param {Object} value - 値
 * @return {Object} 値
 */
OC9L00229.setValue = function (value) {
    return value;
}

/**
 * 詳細ヘッダー情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00229.commit = function () {

    var dfd = jQuery.Deferred();
    var data = {
        CdCstmr: OC9L00229.cstmrCd,
        CdVcl: OC9L00229.vclCd,
        CdRtt: OC9L00229.rttCd,
        KjOkyakuMeigi: $('#kyakuKjEdit').val(),
        KnOkyakuMeigi: $('#kyakuKnEdit').val()
    };

    var result = $.ajax({
        type: 'POST',
        url: OC9L00229.controllerPath + '/Commit',
        contentType: 'application/json',
        data: JSON.stringify(data),
        success: function (msg) {
            if (msg.ResultCode == 'OK') {
                dfd.resolve();
            } else {
                console.error(msg);
                dfd.reject(msg.Message);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            dfd.reject(Common.getDispErrorMsg(2, "お客様氏名", ''));
        }
    });
    return dfd.promise();
}

/**
  * Ajax の通信で発生したエラーメッセージを取得します。
  * @param {Object} XMLHttpRequest - Httpリクエスト
  * @param {string} textStatus - エラーステータス
  * @param {Object} errorThrown - 例外情報
  * @return {string} エラーメッセージ
  */
OC9L00229.getAjaxErrorMessage = function (XMLHttpRequest, textStatus, errorThrown) {
    if (errorThrown && errorThrown.message) {
        return errorThrown.message;
    }
    if (XMLHttpRequest.statusText) {
        return XMLHttpRequest.statusText;
    }
};

/**
  * 文字数によりフォントサイズを自動調整します。
  * @param {Object} elementId - 取得した漢字名orカナ名
  * @param {Object} minFont - 最小のフォントサイズ
  * @param {Object} maxFont - 最大のフォントサイズ
  * @param {Object} maxLength - 最大文字数
  */
OC9L00229.changeFontSize = function (elementId, minFont, maxFont, maxLength) {

    var params = {};

    //最大文字数が指定されている かつ 最大文字数より文字数が多い場合
    if (maxLength && $(elementId).text().length >= maxLength) {
        params.fontRatio = maxLength;
    } else {
        params.fontRatio = $(elementId).text().length;
    };

    //パラメータに値を指定
    params.minimum = minFont * maxLength;
    params.maximum = params.minimum;
    params.minFont = minFont;
    params.maxFont = maxFont;

    //文字サイズを自動調節
    $(elementId).flowtype(params);
};

/**
  * 名義人のみの場合に文字数を自動調整します。
  * @param {Object} kjid - 取得した漢字名
  * @param {Object} knid - 取得したカナ名
  */
OC9L00229.changeSizeSingle = function (kjid, knid) {

    var maxLength = 21;
    OC9L00229.changeFontSize(kjid, 27, 46, maxLength);
    OC9L00229.changeFontSize(knid, 17, 30);

    var kjLen = $(kjid).text().length;
    var addRow = 0;
    if (kjLen % maxLength != 0) {
        addRow = 1;
    }

    $(kjid).css('line-height', 70 / (Math.floor(kjLen / maxLength) + addRow) + 'px');
};

/**
  * 名義人と使用者の二人が存在する場合に文字数を自動調整します。
  * @param {Object} kjid - 取得した漢字名
  * @param {Object} knid - 取得したカナ名
  */
OC9L00229.changeSizeDouble = function (kjid, knid) {

    var maxStrLength = 30; // 表示最大文字数
    var maxRowLength = 10; // 1行表示最大文字数

    // 最大文字数以上は切り捨てる
    var kjLen = $(kjid).text().length;
    if (kjLen > maxStrLength) {
        $(kjid).text($(kjid).text().substr(0, maxStrLength));
        kjLen = maxStrLength;
    }

    OC9L00229.changeFontSize(kjid, 22, 46, maxRowLength);

    // 漢字のみ縦位置を調整
    var addRow = 0;
    if (kjLen % maxRowLength != 0) {
        addRow = 1;
    }
    $(kjid).css('line-height', 70 / (Math.floor(kjLen / maxRowLength) + addRow) + 'px');

    if (knid != '') {
        OC9L00229.changeFontSize(knid, 23, 30);
    }
};

$(function () {

    // 客名漢字クリック
    $(document).on("click", "#kyakuKjView", function () {
        if (OC9L00229.nameChangeFlg === '1' && OC9L00229.editNow === '0') {
            OC9L00229.editNow = '1';
            $('#kyakuKjView').css('display', 'none');
            $('#kyakuKjEdit').css('display', '');
            $('#kyakuKjEdit').focus();
            document.getElementById("kyakuKjEdit").value += '';
        }
    });

    // 客名カナクリック
    $(document).on("click", "#kyakuKnView", function () {
        if (OC9L00229.nameChangeFlg === '1' && OC9L00229.editNow === '0') {
            OC9L00229.editNow = '1';
            $('#kyakuKnView').css('display', 'none');
            $('#kyakuKnEdit').css('display', '');
            $('#kyakuKnEdit').focus();
            document.getElementById("kyakuKnEdit").value += '';
        }
    });

    // 客名漢字入力ロストフォーカス
    $(document).on("blur", "#kyakuKjEdit", function () {
        OC9L00229.commit()
        .done(function () {
            // 全データの保存が完了
            if ($('#kyakuKjEdit').val() !== '') {
                $('#kyakuKjView').text($('#kyakuKjEdit').val());
                $('.reservation-information-shimei').children('span').css('display', '');
            } else {
                if ($('#kyakuKnEdit').val() !== '') {
                    $('#kyakuKjView').text($('#kyakuKjEdit').val());
                } else {
                    $('#kyakuKjView').text(OC9L00229.defaultName);
                }
                $('.reservation-information-shimei').children('span').css('display', 'none');
            }
            OC9L00229.changeSizeSingle('#kyakuKjView', '#kyakuKnView');
            $('#kyakuKjEdit').css('display', 'none');
            $('#kyakuKjView').css('display', '');
            OC9L00229.editNow = '0';
        })
        .fail(function (msg) {
            // エラーが発生
            alert(msg);
            $('#kyakuKjEdit').focus();
        });
    });

    // 客名カナ入力ロストフォーカス
    $(document).on("blur", "#kyakuKnEdit", function () {
        OC9L00229.commit()
        .done(function () {
            // 全データの保存が完了
            $('#kyakuKnView').text($('#kyakuKnEdit').val());
            if ($('#kyakuKjEdit').val() === '') {
                if ($('#kyakuKnEdit').val() !== '') {
                    $('#kyakuKjView').text('');
                } else {
                    $('#kyakuKjView').text(OC9L00229.defaultName);
                }
                $('.reservation-information-shimei').children('span').css('display', 'none');
            }
            OC9L00229.changeSizeSingle('#kyakuKjView', '#kyakuKnView');
            $('#kyakuKnEdit').css('display', 'none');
            $('#kyakuKnView').css('display', '');
            OC9L00229.editNow = '0';
        })
        .fail(function (msg) {
            // エラーが発生
            alert(msg);
            $('#kyakuKnEdit').focus();
        });
    });
});