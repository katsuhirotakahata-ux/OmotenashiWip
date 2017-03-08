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
 * 車両ID
 */
OC9L00213.SyaryoId = 0;
/**
 * 表示タイプ
 */
OC9L00213.DisplayType = "";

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
 * @param {string} TenpoCode - 店舗コード
 * @param {number} RaitenTutiId - 来店通知ID
 * @param {number} CustomerId - 顧客ID
 * @param {string} ChipNo - チップ番号
 * @param {string} TAreaCd - 店内エリアコード
 * @param {number} SyaryoId - 車両ID
 * @param {string} DisplayType - 表示タイプ
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00213.load = function (KaisyaCode, TenpoCode, RaitenTutiId, CustomerId, ChipNo, TAreaCd, SyaryoId, DisplayType) {
    OC9L00213.KaisyaCode = KaisyaCode;
    OC9L00213.TenpoCode = TenpoCode;
    OC9L00213.RaitenTutiId = RaitenTutiId;
    OC9L00213.CustomerId = CustomerId;
    OC9L00213.ChipNo = ChipNo;
    OC9L00213.TAreaCd = TAreaCd;
    OC9L00213.SyaryoId = SyaryoId;
    OC9L00213.DisplayType = DisplayType;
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
            'TAreaCd': TAreaCd,
            'SyaryoId': SyaryoId,
            'DisplayType': DisplayType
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
 * 来店者情報を設定します。
 * @param {object} data - 来店者情報
 * @param {string} KaisyaCode - 会社コード
 * @param {string} TenpoCode - 店舗コード
 * @param {number} RaitenTutiId - 来店通知ID
 * @param {number} CustomerId - 顧客ID
 * @param {string} ChipNo - チップ番号
 * @param {string} TAreaCd - 店内エリアコード
 */
OC9L00213.setData = function (data, KaisyaCode, TenpoCode, RaitenTutiId, CustomerId, ChipNo, TAreaCd) {
    OC9L00213.KaisyaCode = KaisyaCode;
    OC9L00213.TenpoCode = TenpoCode;
    OC9L00213.RaitenTutiId = RaitenTutiId;
    OC9L00213.CustomerId = CustomerId;
    OC9L00213.ChipNo = ChipNo;
    OC9L00213.TAreaCd = TAreaCd;

    OC9L00213.setModel(data);
};

/**
 * 来店者情報を保存します。
 * @return {Object} jQuery.Deferred の promise オブジェクト
 */
OC9L00213.commit = function () {
    if ($("#vmodel_DisplayType").val() == "1" || $("#vmodel_DisplayType").val() == "2") {
        return false;
    }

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

        var faceList = $('.faceChip:not(.pac)');
        var kaoTutiIdList = [];

        for (var i = 0; i < faceList.length; i++) {
            kaoTutiIdList.push($(faceList[i]).find('img').attr('id'));
        }

        var data = {
            KaisyaCode: OC9L00213.KaisyaCode,
            TenpoCode: OC9L00213.TenpoCode,
            JogaiKaoTutiId: kaoTutiIdList,
            cameraCdList: GetDispFaceCameraInfo()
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
    $('.faceList .faceChip:not(.pac)').on('click', facechipClick);


    //リスト左矢印押下
    $('.faceListLeftArrow').on('click', function () {
        if ($('.faceList .faceChip:first', this.parentNode).hasClass('hidden')) {
            $('.faceList .faceChip:not(.hidden):last', this.parentNode).addClass('hidden');
            $('.faceList .faceChip:not(.hidden):first', this.parentNode).prev().removeClass('hidden');
        }
    });

    //リスト右矢印押下
    $('.faceListRightArrow').on('click', function () {
        if ($('.faceList .faceChip:last', this.parentNode).hasClass('hidden')) {
            $('.faceList .faceChip:not(.hidden):first', this.parentNode).addClass('hidden');
            $('.faceList .faceChip:not(.hidden):last', this.parentNode).next().removeClass('hidden');
        }
    });

    //続柄ボタン
    $('.inputRowBoxArea').children('.inputRowBox1').on('click', relationClick);

    //delボタン
    $('.delFacebtn').on('click', delbtnClick);

    //初期表示
    if ($('.faceList:not(.pac) .faceChip:first').length == 0) {
        $('.visitorinitInfo').show();
        $('.inputRowBoxArea').children('.inputRowBox1').off();
    } else {
        if (OC9L00213.CustomerId == null || $('#' + OC9L00213.CustomerId).length == 0) {
            $('.faceList:not(.pac) .faceChip:first').click();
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
        var cstId = 0;
        if (selectChip.length == 0) {
            cstId = OC9L00213.CustomerId;
        }
        else {
            cstId = $(selectChip).attr('id');
            if (cstId == "0") {
                alert($("#vmodel_MSG00213001").val());
                return;
            }
        }

        var visitorInfo = {
            rttCd: OC9L00213.RaitenTutiId,
            CstmrCd: cstId,
            ChipNo: OC9L00213.ChipNo,
            TAreaCd: OC9L00213.TAreaCd,
        };
        var dfd = jQuery.Deferred();
        $.ajax({
            type: 'POST',
            url: OC9L00213.controllerPath + '/CopyFaceChip',
            data: visitorInfo,
            success: function (data) {
                $("#OCPL00213-Info-Message").dialog("open");
                dfd.resolve();
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                console.error(XMLHttpRequest);
                dfd.reject('同伴者分割に失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
            }
        });

        return dfd.promise();
    });

    // チップ分割時のInformationMessageダイアログ
    $("#OCPL00213-Info-Message").dialog({
        modal: true,
        title: "Information",
        autoOpen: false,
        resizable: false,
        draggable: false,
        closeText:"",
        width: 600,
        height: 300,
        buttons: {
        　"OK": function () {
          　$(this).dialog("close");
          }
        }
    });
}

delbtnClick = function (e) {

    var index = $('.faceList:not(.pac) .faceChip').index($(this).parent());
    $(this).parent().remove();
    if ($('.faceList:not(.pac) .faceChip:last').hasClass('hidden')) {
        $('.faceList:not(.pac) .faceChip:not(.hidden):last').next().removeClass('hidden');
    } else {
        $('.faceList:not(.pac) .faceChip:not(.hidden):first').prev().removeClass('hidden');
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
        var target = $('.faceList:not(.pac):not(.hidden) .faceChip:first');
        if ($(target).length == 0) {
            $('.visitorinitInfo').show();
            $('.inputRowBoxArea').children('.inputRowBox1').off();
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

        var index = $('.faceList .faceChip').index(this);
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
    if ($("#vmodel_DisplayType").val() == "1") {
        return false;
    }
    if (!$(this).hasClass('activebtn')) {
        //本人の場合
        if ($(this).index() == 0) {
            $('.inputRowBoxArea li:last', '.original').click();
            $('input', '.original').attr('readonly', false);
            $('input', '.original').attr('disabled', false);
            $('#kanasei', '.original').val("");
            $('#kanamei', '.original').val("");
            $('#kanzime', '.original').val("");

            $('.original').removeClass('original');
            $(this).closest('.visitorInfo').addClass('original');
            $('input', '.original').attr('readonly', true);
            $('input', '.original').attr('disabled', true);

            $('#kanasei', '.original').val($("#vmodel_SihosyaKanaSei").val());
            $('#kanamei', '.original').val($("#vmodel_SihosyaKanaMei").val());
            $('#kanzime', '.original').val($("#vmodel_SihosyaKanjiMei").val());
        } else {
            if($(this).closest('.visitorInfo').hasClass('original'))
            {
                $('#kanasei', $(this).closest('.visitorInfo')).val("");
                $('#kanamei', $(this).closest('.visitorInfo')).val("");
                $('#kanzime', $(this).closest('.visitorInfo')).val("");
            }

            $(this).closest('.visitorInfo').removeClass('original');
            $(this).closest('.visitorInfo').find("input").attr('readonly', false);
            $(this).closest('.visitorInfo').find("input").attr('disabled', false);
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
    var groupCd = $(addHtml).data("groupcd");
    if (groupCd == undefined) {
        $('#' + dragId).parent().remove();
    } else {
        $(".FacePopup").remove();
        $('input[value="' + groupCd + '"]').parent().remove();
    }

    if ($('.popupAddCompanion .faceList .faceChip:nth-last-child(2)').hasClass('hidden')) {
        $('.popupAddCompanion .faceList .faceChip:not(:last):not(.hidden)').next().removeClass('hidden');
    } else {
        $('.popupAddCompanion .faceList .faceChip:not(.hidden):first').prev().removeClass('hidden');
    }

    var visitorhtml = $('<div class="visitorInfo added hidden"></div>').html($('.visitorinitInfo').html())
    $('input', visitorhtml).prop("disabled", false);
    $('.faceImg', visitorhtml).attr('src', limgPath);
    if (dropVal == 0) {
        $('#kanasei', visitorhtml).val($('#common-details-meiginin-kana').html());
        $('#kanzime', visitorhtml).val($('#common-details-meiginin').html());
    }
    $('.visitorInfoList').append(visitorhtml);

    var html = "";
    var target = $('.faceList:not(.pac) .faceChip:last');

    if ($(target).length == 0) {
        html = '<span id="0" class="faceChip"><input type="button" class="delFacebtn" value="×">' + addHtml + '</span>';
        $('.faceList:not(.pac)').append(html);
        //face
        $('.faceList .faceChip:not(.pac)').on('click', facechipClick);
        $('.faceList:not(.pac) span').click();
    } else {
        var index = $('.faceList:not(.pac) .faceChip:not(.hidden)').index(target);
        if (index > 2 || index == -1) {
            html = '<span id="0" class="faceChip hidden"><input type="button" class="delFacebtn" value="×">' + addHtml + '</span>';
        } else {
            html = '<span id="0" class="faceChip"><input type="button" class="delFacebtn" value="×">' + addHtml + '</span>';
        }
        $(target).after(html);
        //face
        $('.faceList .faceChip:not(.pac)').off();
        $('.faceList .faceChip:not(.pac)').on('click', facechipClick);
    }

    //delボタン
    $('.delFacebtn').off();
    $('.delFacebtn').on('click', delbtnClick);

    //続柄ボタン
    $('.inputRowBoxArea').children('.inputRowBox1').off();
    $('.inputRowBoxArea').children('.inputRowBox1').on('click', relationClick);
    $('.inputRowBoxArea li:eq(' + dropVal + ')', '.visitorInfo:last').click();

    $('.visitorinitInfo').hide();

    // 半角カナの入力制御
    Common.setKanabox($('.inputRowText1'), 30);
}


/**
 * 来店者情報を画面から取得します。
 * @return {Object} 来店者情報
 */
OC9L00213.getModel = function () {
    var actionFlg = 0;
    var data = { visitorList: new Array(0), BefRaitenCastIdList: $("#vmodel_BefRaitenCastIdList").val(), RaitenTutiId: $("#vmodel_RaitenTutiId").val() };
    $('.visitorInfo').each(function (index, element) {
        var zokugaraKb = $('.inputRowBoxArea .activebtn', element).index();
        if (zokugaraKb > 4) { zokugaraKb = 9 };

        if ($(element).hasClass('added')) {
            visitorInfo = {
                kaiyaCd: OC9L00213.KaisyaCode,
                tenpoCd: OC9L00213.TenpoCode,
                rttCd: OC9L00213.RaitenTutiId,
                kaotutiCd: $('.faceList:not(.pac) .faceChip:eq(' + index + ') img').attr('id'),
                cstmrCd: $('.faceList:not(.pac) .faceChip:eq(' + index + ')').attr('id'),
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
                kaotutiCd: $('.faceList:not(.pac) .faceChip:eq(' + index + ') img').attr('id'),
                cstmrCd: $('.faceList:not(.pac) .faceChip:eq(' + index + ')').attr('id'),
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

// cookieに保持している表示対象の顔カメラ情報を取得する
function GetDispFaceCameraInfo() {

    var camera = getCookie("EXCLUDED_FACE_CAMERA_LIST");

    if (camera == null || camera == "") {
        return [];
    }

    return camera.split(",");
}
function getCookie(name) {
    var value = "; " + window.parent.document.cookie;
    var parts = value.split("; " + name + "=");
    if (parts.length == 2) return parts.pop().split(";").shift();
}