/**
 * @fileoverview 情報共通部品 - 来店者情報関連で利用するJavaScript
 */

OC9L00213 = function () {
}

/**
 * 来店者情報を管理するコントローラへのパスを設定します。
 */
OC9L00213.setControllerPath = function (path) {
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
 * 対象データの顧客ID
 */
OC9L00213.CustomerId = 0;
/**
 * 対象データのチップNo
 */
OC9L00213.ChipNo = 0;
/**
 * 移動先店内エリアコード
 */
OC9L00213.TAreaCd = "";

/**
 * コールバック関数
 */
var fCallBackVisitorChage = null;
var fCallBackVisitorDelete = null;
var fCallBackCommit = null;

OC9L00213.SetCallBackVisitorChange = function (CallBackVisitorChange) {
    fCallBackVisitorChage = CallBackVisitorChange;
}

OC9L00213.SetCallBackVisitorDelete = function (CallBackVisitorDelete) {
    fCallBackVisitorDelete = CallBackVisitorDelete;
}

OC9L00213.SetCallBackCommit = function (CallBackCommit) {
    fCallBackCommit = CallBackCommit;
}


/**
 * 削除データ情報
 */
OC9L00213.DelFace = [];

/**
 * 来店者情報を読み込みます。
 * @param {string} KaisyaCode - 会社コード
 * @param {string} TenpoCode - 会社コード
 * @param {number} RaitenTutiId - 来店通知ID
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00213.load = function (KaisyaCode, TenpoCode, RaitenTutiId, CustomerId, ChipNo, TAreaCd) {
    OC9L00213.KaisyaCode = KaisyaCode;
    OC9L00213.TenpoCode = TenpoCode;
    OC9L00213.RaitenTutiId = RaitenTutiId;
    OC9L00213.CustomerId = CustomerId;
    OC9L00213.ChipNo = ChipNo;
    OC9L00213.TAreaCd = TAreaCd;
    var dfd = jQuery.Deferred();
    $.ajax({
        type: 'POST',
        url: OC9L00213.controllerPath + '/Load',
        data: {
            'KaisyaCode': KaisyaCode,
            'TenpoCode': TenpoCode,
            'RaitenTutiId': RaitenTutiId,
            'CustomerId': CustomerId,
            'ChipNo': ChipNo,
            'TAreaCd': TAreaCd
        },
        success: function (data) {
            OC9L00213.setModel(data);
            dfd.resolve();
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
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
OC9L00213.commit = function () {
    var dfd = jQuery.Deferred();
    var data = OC9L00213.getModel();
    var result = $.ajax({
        type: 'POST',
        url: OC9L00213.controllerPath + '/Commit',
        contentType: 'application/json',
        data: JSON.stringify(data),
        success: function (msg) {
            if (msg.ResultCode == 'OK' || msg.ResultCode == 'NOUPDATE') {
                dfd.resolve();
                //他部品との連携処理
                if (fCallBackCommit && (typeof fCallBackCommit === 'function')) {
                    var obA = [];
                    for (var i = 0; i < msg.FaceChipList.length; i++) {
                        var obit = {
                            cstmrId: msg.FaceChipList[i].CstmrId,
                            kaotutiId: msg.FaceChipList[i].KaoTutiId,
                        };
                        obA.push(obit);
                    }
                    var ob = JSON.stringify(obA);
                    fCallBackCommit(ob);
                }

            } else {
                console.error(msg);
                dfd.reject('来店者情報の保存に失敗: ' + msg);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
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
OC9L00213.setReadOnly = function (readOnly) {
}

/**
 * 来店者情報を画面に設定します。
 * @param {Object} data - 来店者情報
 */
OC9L00213.setModel = function (data) {
    $(".popupChipHeader").parent().html(data);
    //$(".popupChip.visitChip").html(data);

    //同伴者追加ボタン
    $('.faceAdd').on('click', function () {

        var data = {
            KaisyaCode: OC9L00213.KaisyaCode,
            TenpoCode: OC9L00213.TenpoCode
        };

        $.ajax({
            type: "POST",
            cache: false,
            url: OC9L00213.controllerPath + '/GetFaceAddList',
            data: data,
            traditional: true
        }).done(function (data) {
            $("#FaceAddList").html(data);
            $('#overlay').show();
            $('#FaceAddList').show();
        }).fail(function (data) {
        }).always(function (data) {
        });
    });

    //face
    $('.faceList span:not(.pac)').on('click', facechipClick);

    //閉じるボタン
    $('.closeButton').on('click', function () {
        //OC9L00213.load(OC9L00213.KaisyaCode, OC9L00213.TenpoCode, OC9L00213.RaitenTutiId);
        $('.popupAddCompanion').hide();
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
            // ﾄﾞﾗｯｸﾞ対象を半透明へ
            $(this).css({ opacity: 0.3 });
        },
        stop: function (event, ui) {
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
    $('.inputRowBoxArea').children('.inputRowBox1').on('click', relationClick);

    //delボタン
    $('.delFacebtn').on('click', delbtnClick);

    //初期表示
    if ($('.faceList:not(.pac) span:first').length == 0) {
        $('.visitorinitInfo').show();
    } else {
        if (OC9L00213.CustomerId == null || $('#' + OC9L00213.CustomerId).length == 0) {
            $('.faceList:not(.pac) span:first').click();
        } else {
            $('#' + OC9L00213.CustomerId).click();
        }
    }

    //INPUT修正
    $('input', '.popupChip.visitChip').change(function () {
        if (!$(this).closest('.visitorInfo').hasClass('modified')) {
            $(this).closest('.visitorInfo').addClass('modified');
        }
    });

    //同伴者分割
    $('.faceSplit').on('click', function () {
        var selectChip = $(".faceChip.FSelected");
        var visitorInfo = {
            rttCd: OC9L00213.RaitenTutiId,
            CstmrCd: OC9L00213.CustomerId,
            ChipNo: OC9L00213.ChipNo,
            TAreaCd: OC9L00213.TAreaCd,
        };
        var dfd = jQuery.Deferred();
        $.ajax({
            type: 'POST',
            url: OC9L00213.controllerPath + '/CopyFaceChip',
            data: visitorInfo,
            success: function (data) {
                alert("コピーチップを作成しました。");
                dfd.resolve();
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                console.error(XMLHttpRequest);
                dfd.reject('同伴者分割に失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
            }
        });
        return dfd.promise();
    });
}

delbtnClick = function (e) {

    var index = $('.faceList:not(.pac) span').index($(this).parent());
    $(this).parent().remove();
    if ($('.faceList:not(.pac) span:last').hasClass('hidden')) {
        $('.faceList:not(.pac) span:not(.hidden):last').next().removeClass('hidden');
    } else {
        $('.faceList:not(.pac) span:not(.hidden):first').prev().removeClass('hidden');
    }

    if (!$('.visitorInfo:eq(' + index + ')').hasClass('added')) {
        var visitorInfo = {
            kaiyaCd: OC9L00213.KaisyaCode,
            tenpoCd: OC9L00213.TenpoCode,
            rttCd: OC9L00213.RaitenTutiId,
            kaotutiCd: $('img', $(this).parent()).attr('id'),
            actionFlg: 2,    //del
            cstmrCd: $(this).parent().attr('id'),
        };
        OC9L00213.DelFace.push(visitorInfo);
    }

    $('.visitorInfo:eq(' + index + ')').remove();

    if ($(this).parent().hasClass('FSelected')) {
        var target = $('.faceList:not(.pac):not(.hidden) span:first');
        if ($(target).length == 0) {
            $('.visitorinitInfo').show();
        } else {
            $(target).click();
        }
    }

    if (fCallBackVisitorDelete && (typeof fCallBackVisitorDelete === 'function')) {
        var ob = {
            cstmrId: $(this).parent().attr('id'),
            kaotutiId: $('img', $(this).parent()).attr('id'),
        };
        fCallBackVisitorDelete(ob);
    }
}

facechipClick = function (e) {

    if (!$(this).hasClass('FSelected')) {
        $(this).addClass('FSelected');
        $(this).siblings().removeClass('FSelected');

        var index = $('.faceList span').index(this);
        $('.visitorInfo:not(.hidden)').addClass('hidden');
        $('.visitorInfo:eq(' + index + ')').removeClass('hidden');

        if (fCallBackVisitorChage && (typeof fCallBackVisitorChage === 'function')) {
            var ob = {
                cstmrId: $(this).attr('id'),
                kaotutiId: $('img', $(this)).attr('id'),
            };
            fCallBackVisitorChage(ob);
        }
    }
}

relationClick = function (e) {
    if (!$(this).hasClass('activebtn')) {
        //本人の場合
        if ($(this).index() == 0) {
            $('.inputRowBoxArea li:last', '.original').click();
            $('input', '.original').attr('readonly', false);
            $('.original').removeClass('original');
            $(this).closest('.visitorInfo').addClass('original');
            $('input', '.original').attr('readonly', true);
        } else {
            $(this).closest('.visitorInfo').removeClass('original');
            $(this).closest('.visitorInfo').find("input").attr('readonly', false);
        }
        $(this).addClass('activebtn');
        $(this).siblings('.inputRowBox1').removeClass('activebtn');
        if (!$(this).closest('.visitorInfo').hasClass('modified') && !$(this).closest('.visitorInfo').hasClass('added')) {
            $(this).closest('.visitorInfo').addClass('modified');
        }
    }
}

OC9L00213.FaceDragRelationChip = function (dragId, dropVal, addHtml) {
    var limgPath = $('#' + dragId).attr('data-limg');
    $('#' + dragId).parent().remove();
    if ($('.popupAddCompanion .faceList span:nth-last-child(2)').hasClass('hidden')) {
        $('.popupAddCompanion .faceList span:not(:last):not(.hidden)').next().removeClass('hidden');
    } else {
        $('.popupAddCompanion .faceList span:not(.hidden):first').prev().removeClass('hidden');
    }

    var visitorhtml = $('<div class="visitorInfo added hidden"></div>').html($('.visitorinitInfo').html())
    $('.faceImg', visitorhtml).attr('src', limgPath);
    if (dropVal == 0) {
        $('#kanasei', visitorhtml).val($('#common-details-meiginin-kana').html());
        $('#kanzime', visitorhtml).val($('#common-details-meiginin').html());
    }
    $('.visitorInfoList').append(visitorhtml);

    var html = "";
    var target = $('.faceList:not(.pac) span:last');

    if ($(target).length == 0) {
        html = '<span class="faceChip"><input type="button" class="delFacebtn" value="×">' + addHtml + '</span>';
        $('.faceList:not(.pac)').append(html);
        //face
        $('.faceList span:not(.pac)').on('click', facechipClick);
        $('.faceList:not(.pac) span').click();
    } else {
        var index = $('.faceList:not(.pac) span:not(.hidden)').index(target);
        if (index > 2 || index == -1) {
            html = '<span class="faceChip hidden"><input type="button" class="delFacebtn" value="×">' + addHtml + '</span>';
        } else {
            html = '<span class="faceChip"><input type="button" class="delFacebtn" value="×">' + addHtml + '</span>';
        }
        $(target).after(html);
        //face
        $('.faceList span:not(.pac)').off();
        $('.faceList span:not(.pac)').on('click', facechipClick);
    }

    //delボタン
    $('.delFacebtn').off();
    $('.delFacebtn').on('click', delbtnClick);

    //続柄ボタン
    $('.inputRowBoxArea').children('.inputRowBox1').off();
    $('.inputRowBoxArea').children('.inputRowBox1').on('click', relationClick);
    $('.inputRowBoxArea li:eq(' + dropVal + ')', '.visitorInfo:last').click();

    $('.visitorinitInfo').hide();
}


/**
 * 来店者情報を画面から取得します。
 * @return {Object} 来店者情報
 */
OC9L00213.getModel = function () {
    var actionFlg = 0;
    var data = { visitorList: new Array(0) };
    $('.visitorInfo').each(function (index, element) {
        var zokugaraKb = $('.inputRowBoxArea .activebtn', element).index();
        if (zokugaraKb > 4) { zokugaraKb = 9 };

        if ($(element).hasClass('added')) {
            visitorInfo = {
                kaiyaCd: OC9L00213.KaisyaCode,
                tenpoCd: OC9L00213.TenpoCode,
                rttCd: OC9L00213.RaitenTutiId,
                kaotutiCd: $('.faceList:not(.pac) span:eq(' + index + ') img').attr('id'),
                cstmrCd: $('.faceList:not(.pac) span:eq(' + index + ')').attr('id'),
                okyakuseKn: $('#kanasei', element).val(),
                okyakumeKn: $('#kanamei', element).val(),
                okyakumKj: $('#kanzime', element).val(),
                zokugaraKb: zokugaraKb,
                actionFlg: 0, //added
            };
            data['visitorList'].push(visitorInfo);
        }

        if ($(element).hasClass('modified')) {
            visitorInfo = {
                kaiyaCd: OC9L00213.KaisyaCode,
                tenpoCd: OC9L00213.TenpoCode,
                rttCd: OC9L00213.RaitenTutiId,
                kaotutiCd: $('.faceList:not(.pac) span:eq(' + index + ') img').attr('id'),
                cstmrCd: $('.faceList:not(.pac) span:eq(' + index + ')').attr('id'),
                okyakuseKn: $('#kanasei', element).val(),
                okyakumeKn: $('#kanamei', element).val(),
                okyakumKj: $('#kanzime', element).val(),
                zokugaraKb: zokugaraKb,
                actionFlg: 1,  //modified
            };
            data['visitorList'].push(visitorInfo);
        }
    });

    Array.prototype.push.apply(data['visitorList'], OC9L00213.DelFace);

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
