
//
SC9L10101 = function() {
};
/**
 * 来店予定リストのパス
 */
SC9L10101.controllerPath = '/SC9L10101';
SC9L10101.cautionImg = '/Image/infoicon_m.png';
SC9L10101.goyomeiImg = '/Image/infoIconMaintenance_m.png';
SC9L10101.transferImg = '/Image/infoIconShin_m.png';
SC9L10101.eCareImg = '/Image/infoIconEcare_m.png';
SC9L10101.cakeImg = '/Image/infoIconBirthday_m.png';
SC9L10101.daisyaImg = '/Image/infoIconDaisya_m.png';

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
SC9L10101.KbWashManage = '';

SC9L10101.kensakuFlag = 0;
SC9L10101.Flag = 0;
SC9L10101.noShowInterval = 0;
SC9L10101.noShowIntervalUnit = 60000;
SC9L10101.storageKeyShownReservationId = 'SC9L10101.storageKeyShownReservationId';
SC9L10101.prefixReservationId = 'RID_';
SC9L10101.ZyuyoFlg = '0';
SC9L10101.csvMaxOutputDate = 0;

/**
 * 検索内容
 */
SC9L10101.searchText = '';

/**
 * 検索用のフラグ 1：名前, 2：車番
 */
SC9L10101.searchFlag = 2;

/**
 * 画面表示モード 2：名前車番検索の場合, 1：以外の場合
 */
SC9L10101.displayMode = 1;

/**
 * 画面更新を実施する通知IDのリスト
 */
SC9L10101.UpdateTutiId = ['1000', '1100', '1200', '1300'];

/**
 * エラートラップ用の関数を定義する
 * @param {object} ns - 名前空間(namespace)
 */
(function (ns) {
    /**
     * エラートラップを行いつつ引数で指定されたアクションを実行します
     * @param {function} action - 実行したいアクション
     * @param {function} error - 例外発生時に行う処理
     * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
     */
    ns.tryAction = ns.tryAction || function (action, error, complete) {

        try {

            if (action) {

                action.call(this);
            }

        } catch (e) {

            console.log("tryAction Error: " + e.message, e);

            if (error) {

                error.call(this, e);
            }

        } finally {

            if (complete) {

                complete.call(this);
            }
        }
    };

    /**
     * エラートラップを行いつつ引数で指定されたアクションを実行する関数を作成します
     * @param {function} action - 実行したいアクション
     * @param {function} error - 例外発生時に行う処理
     * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
     */
    ns.createTryAction = ns.createTryAction || function (action, error, complete) {

        return function () {

            var args = arguments;

            ns.tryAction.call(this, function () { action.apply(this, args) }, error, complete)
        };
    };

    /**
     * エラートラップを行いつつ引数で指定されたパラメータでAjaxアクセスを実行します
     * @param {object} params - Ajaxのパラメータ
     * @param {function} finallyAction - 例外の発生有無にかかわらず最後に行う処理
     */
    ns.tryAjax = ns.tryAjax || function (params, finallyAction) {

        var innerSuccess = params.success;
        var innerError = params.error;
        var innerComplete = params.complete;

        if (params.success) {

            params.success = function () {

                var args = arguments;

                ns.tryAction.call(this, function () { innerSuccess.apply(this, args); });
            };
        }

        if (params.error) {

            params.error = function () {

                var args = arguments;

                ns.tryAction.call(this, function () { innerError.apply(this, args); });
            };
        }

        params.complete = function () {

            var args = arguments;

            ns.tryAction.call(this, function () {

                if (innerComplete) {

                    innerComplete.apply(this, args);
                }

            }, null, finallyAction);
        };

        return $.ajax(params);
    };

    /** 
     * エラートラップを行いつつ引数で指定されたパラメータでAjaxによるPOSTアクセスを実行します 
     * @param {string} url - POST先URL 
     * @param {object} data - 送信データ 
     * @param {function} resultAction - サーバーからの応答に対する処理関数 
     * @param {string} dataType - サーバー応答のデータ種別 
     * @param {function} finallyAction - POSTアクセス後の処理完了後に行う後処理用関数 
     */
    ns.tryPost = ns.tryPost || function (url, data, resultAction, dataType, finallyAction) {

        var innerAction = resultAction;

        if (resultAction) {

            resultAction = function () {

                var args = arguments;

                ns.tryAction.call(this, function () { innerAction.apply(this, args); }, null, finallyAction);
            };

        } else {

            resultAction = finallyAction;
        }

        return $.post(url, data, resultAction, dataType);
    };
})(SC9L10101);


SC9L10101.load = function (date, isPushReload) {

    var hideLoading = function () {
        SC9L10101.isPushReload = false;
        SC9L10101.isOperation = false;

        $('#divLoadingIcon').hide();
    };

    var action = function () {

        if (!isPushReload) {
            $('#divLoadingIcon').show();
        }

        SC9L10101.tryAjax({
            type: 'POST',
            url: SC9L10101.controllerPath + '/Load',
            data: {
                'date': date,
                'displayMode': SC9L10101.displayMode,
                'searchFlag': SC9L10101.searchFlag,
                'searchText': SC9L10101.searchText,
            },
            success: function (data) {
                SC9L10101.kaisyaCd = data.CdKaisya;
                SC9L10101.tenpoCd = data.CdTenpo;
                SC9L10101.kosinDt = data.DtKosin;
                SC9L10101.LatestUpdateDate = data.DtKosin;
                SC9L10101.KbWashManage = data.KbWashManage;
                SC9L10101.ZyuyoFlg = data.ZyuyoFlg
                SC9L10101.setReservationList(data);
                SC9L10101.reservationList = data.reservationList;
                SC9L10101.setFilter(data);
                SC9L10101.statusFilter = data.statusFilter;
                SC9L10101.mokutekiFilter = data.mokutekiFilter;
                SC9L10101.katudoFilter = data.katudoFilter;
                SC9L10101.tantoFilter = data.tantoFilter;
                SC9L10101.serviceFilter = data.serviceFilter;
                SC9L10101.csvMaxOutputDate = data.CsvMaxOutputDate;
                if (data.KbService == '0') {
                    $('[id=main] option[value=5]').remove();
                }
                SC9L10101.noShowInterval = data.noShowInterval;
                SC9L10101.checkReservationTimeover(SC9L10101.noShowInterval);
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                console.error(XMLHttpRequest);
                console.error('来店予定リストの読み込みに失敗: ' + SC9L10101.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
            }
        },
            hideLoading);
    };

    var error = hideLoading;

    SC9L10101.tryAction.call(this, action, error);
};

/**
 * 来店予定チップの内容を更新します
 */
SC9L10101.setReservationList = function(data) {
    $('#chip-list').find('div').remove();

    ///////////////////////////////////////////////////////////////////
    // アンドン情報表示
    ///////////////////////////////////////////////////////////////////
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

    ///////////////////////////////////////////////////////////////////
    // チップリスト表示
    ///////////////////////////////////////////////////////////////////
    var today = new Date();
    var todayStr = today.getFullYear() + '/' + ('0' + (today.getMonth() + 1)).substr(-2) + '/' + ('0' + today.getDate()).substr(-2);
    var todayFlag = $('#SC9L10101-datepicker').val() == todayStr;
    var rearArray = new Array();
    for (var i = 0; i < data.reservationList.length; i++) {
        var item = data.reservationList[i];
        var chip = $('<div id="' + item.CdYoyaku + '" class="reservation-chip" data-cdyoyakus="' + item.CdYoyakus + '"></div>');
        if (item.KbLtc == '1') {
            chip.css("border-color", "rgb(0, 255, 0)");
            chip.css("border-width", "7px");
        }
        if (item.CdStatus == '01') {
            chip.addClass('schedule-chip');
            $('#chip-list').append(chip);
        } else {
            chip.addClass('already-chip');
            rearArray.push(chip);
        }

        // 削除の場合
        if (item.CdStatus == '04') {
            chip.addClass('delete-chip');
        }

        var chipMain = new $('<div></div>');

        // 時刻情報
        var yoteiTime = '';
        if (item.TmYotei == '0000') {
            yoteiTime = '--:--';
        } else {
            yoteiTime = item.TmYotei.substr(0, 2) + ':' + item.TmYotei.substr(-2);
        }
        if (SC9L10101.displayMode == "1") {
            chipMain.append('<div class="chip-date"><div class="chip-time">' + yoteiTime + '</div></div>');
        } else if (SC9L10101.displayMode == "2") {
            // 予約日付
            var yoyakuDate = item.DtYoyaku.substr(4, 2) + '月' + item.DtYoyaku.substr(-2) + '日';
            var yoyaku = '<div class="chip-date">';
            yoyaku += '<div class="chip-yoyaku-date">' + yoyakuDate + '</div>';
            yoyaku += '<div class="chip-yoyaku-time">' + yoteiTime + '</div></div>';
            chipMain.append(yoyaku);

        }

        // 顧客情報
        var okyaku = '<div class="chip-okyakusama"><div class="chip-okyakusama-name">';
        if (item.CdNyusyukko && item.NoDnoseiri && (item.CdNyusyukko.substr(0, 1) == "1" || item.CdNyusyukko.substr(0, 1) == "2"))
        {
            if (item.MeigiKjOkyakum != item.SiyosyaKjOkyakum ||
                item.MeigiKnOkyakuse != item.SiyosyaKnOkyakuse ||
                item.MeigiKnOkyakume != item.SiyosyaKnOkyakume) {

                okyaku += SC9L10101.getCstNameElement('chip-meiginin-name', item.MeigiKjOkyakum, item.SiyosyaKjOkyakum, "", "", false);
            }
            else {
                okyaku += SC9L10101.getCstNameElement('chip-meiginin-name', item.MeigiKjOkyakum, "", item.MeigiKnOkyakuse, item.MeigiKnOkyakume, true);
            }

            var daisyaType = "";
            if (item.CdNyusyukko.substr(0, 1) == "1") {
                daisyaType = "代車あり";
            } else {
                daisyaType = "代車来店";
            }
            okyaku += '<div class="chip-meiginin-name-side">';
            okyaku += '<div class="chip-daisya"><img src="' + SC9L10101.daisyaImg + '" alt="代車" style="width: 50px;"><div class="chip-daisya-type">' + daisyaType + '</div></div>';
            okyaku += '<div class="chip-daisya-info">';
            okyaku += '<div class="chip-daisya-model">' + (item.MjDaisyame || '') + '</div>';
            okyaku += '<div class="chip-daisya-number01">' + (item.KjDrikusim || '') + ' ' + (item.KbDnosyasyu || '') + ' ' + ($.trim(item.CdDnogyotaid) || '') + '</div>';
            okyaku += '<div class="chip-daisya-number02">' + (item.NoDnoseiri || '') + '</div>';
            okyaku += '</div></div>';
        }else if (item.MeigiKjOkyakum != item.SiyosyaKjOkyakum ||
            item.MeigiKnOkyakuse != item.SiyosyaKnOkyakuse ||
            item.MeigiKnOkyakume != item.SiyosyaKnOkyakume) {
            okyaku += SC9L10101.getCstNameElement('chip-meiginin-name-full', item.MeigiKjOkyakum, item.SiyosyaKjOkyakum);
        } else {
            if (item.MeigiKjOkyakum != item.SiyosyaKjOkyakum ||
                item.MeigiKnOkyakuse != item.SiyosyaKnOkyakuse ||
                item.MeigiKnOkyakume != item.SiyosyaKnOkyakume) {

                okyaku += SC9L10101.getCstNameElement('chip-meiginin-name-full', item.MeigiKjOkyakum, item.SiyosyaKjOkyakum, "", "", false);
            }
            else {
                okyaku += SC9L10101.getCstNameElement('chip-meiginin-name-full', item.MeigiKjOkyakum, "", item.MeigiKnOkyakuse, item.MeigiKnOkyakume, true);
            }
        }


        okyaku += '</div><div class="chip-okyakusama-numberPlate">';
        // 顧客情報予備区分or重要メモ
        if (SC9L10101.ZyuyoFlg == '1') {
            if (item.MjZyuyomem !== null) {
                okyaku += '<div class="chip-car-zyuyo">' + item.MjZyuyomem + '</div>';
            }
            else {
                okyaku += '<div class="chip-car-zyuyo"></div>';
            }
        } else {
            okyaku += '<div class="chip-car-position">' + (item.KjKyayobi1 || '') + ' ' + (item.KjKyayobi2 || '') + '</div>';
        }
        // 担当SC, TS
        if (data.KbService == '1' && item.KjMeka) {
            okyaku += '<div class="chip-car-number" style="width:125px;">';
            if (item.KjTantoOrTenpo) {
                okyaku += item.KjTantoOrTenpo;
            }
            okyaku += '</div><div class="chip-car-number1">';
            okyaku += item.KjMeka + 'TS';
        } else {
            okyaku += '<div class="chip-car-number" style="width:251px;">';
            if (item.KjTantoOrTenpo) {
                okyaku += item.KjTantoOrTenpo;
            }
        }

        okyaku += '</div></div></div>';
        chipMain.append(okyaku);

        // ご用命情報
        if (item.MjGyme) {
            var gymeRep = item.MjGyme.replace(/,/g, "\/");
            var gyme = '<div class="chip-gyme">' + escapeHTML(gymeRep.replace(/&#44;/g, "\,") || '') + '</div>';
            chipMain.append(gyme);
        }

        // 車両情報
        var car = '<div class="chip-carinfo"><div class="chip-carinfo-model-box">';
        car += '<div class="chip-carinfo-model">' + (item.MjSyamei || '') + '</div>';
        if (item.KjColor) {
            car += '<div class="chip-carinfo-color">（' + item.KjColor + '）</div>';
        } else {
            car += '<div class="chip-carinfo-color"></div>';
        }
        car += '</div><div class="chip-carinfo-number-box">';
        car += '<div class="chip-carinfo-number01">' + (item.KjRikusim || '') + ' ' + (item.KbNosyasyu || '') + ' ' + ($.trim(item.CdNogyotaid) || '') + '</div>';
        car += '<div class="chip-carinfo-number02">' + (item.NoNoseiri || '') + '</div>';
        car += '</div></div>';
        chipMain.append(car);

        // 来店目的情報
        var mokuteki = '<div class="chip-content"><div class="chip-work">';
        mokuteki += '<div class="chip-work-state">' + (item.MjMokup || '') + '</div>';
        mokuteki += '<div class="chip-work-state-side">' + SC9L10101.getNyusyukko(item.MjNyusyukko) + '</div>';
        mokuteki += '</div><div class="chip-loaner">';
        if (item.DdHkyotei) {
            mokuteki += '引渡予定：<span>' + SC9L10101.getHikiwatashiDateTime(item.DdHkyotei, item.TmHkyotei) + '</span>';
        }
        mokuteki += '</div></div>';
        chipMain.append(mokuteki);

        if (item.CdStatus == '04') {
            // 削除の場合、復元ボタン表示
            var delBtn = '<div class="visDeleteArea"><input type="button" class="deleteCancel" value="復 元"/></div>';
            chipMain.append(delBtn);
        }
        else {
            // 削除以外の場合、アイコンを表示
            var icons = '<div class="chip-icons"><ul class="chip-icons-list"><li>';
            if (item.KbRyui != '0') {
                icons += '<img src="' + SC9L10101.cautionImg + '" alt="留意事項">';
            }
            icons += '</li><li>';
            if (item.KbGoyomei != '0') {
                icons += '<img src="' + SC9L10101.goyomeiImg + '" alt="ご用命">';
            }
            icons += '</li><li>';
            if (item.KbTransfer != '0') {
                icons += '<img src="' + SC9L10101.transferImg + '" alt="申し送り">';
            }
            icons += '</li><li>';
            if (item.KbExtbirth == 1) {
                icons += '<img src="' + SC9L10101.cakeImg + '" alt="誕生日">';
            }
            icons += '</li><li>';
            if (item.KbExtecare == 1) {
                icons += '<img src="' + SC9L10101.eCareImg + '" alt="e">';
            }
            icons += '</li><li>';
            if (item.NoDnoseiri) {
                icons += '<img src="' + SC9L10101.daisyaImg + '" alt="代車">';
            }
            icons += '</li></ul></div>';
            chipMain.append(icons);

            chipMain.append($('<div class="reservation-chip-swipe-area"></div>'));
        }
        chip.append(chipMain);

        // 左ボタンエリア
        if (item.CdStatus == '01') {
            var leftBtn = '<div class="chip-reaction-red">';
            leftBtn += '<div class="chip-reaction-red-delete">削除</div>';
            leftBtn += '<div class="chip-reaction-red-button"></div>';
            leftBtn += '</div>';
            chip.append(leftBtn);
        }

        // 右ボタンエリア
        if (SC9L10101.displayMode == "2") {
            todayStr = today.getFullYear() + ('0' + (today.getMonth() + 1)).substr(-2) + ('0' + today.getDate()).substr(-2);
            todayFlag = item.DtYoyaku == todayStr;
        }
        if ((!item.CdRtt || item.CdRtt == '0') && todayFlag && item.CdStatus != '04' && item.NoYusen == '1') {
            var rightBtn = '<div class="chip-reaction-blue">';
            rightBtn += '<div class="chip-reaction-blue-button"></div>';
            rightBtn += '<div class="chip-reaction-blue-raiten"><div class="chip-reaction-blue-raitentext">来店</div></div>';
            rightBtn += '</div>';
            chip.append(rightBtn);
        }

        // 詳細画面を開くパラメータ設定
        var parameter =
            (item.CdCstmr || '0') + ',' +
            (item.CdVcl || '0') + ',' +
            (item.DtYoyaku.replace(/\//g, "") || '0') + ',' +
            (item.TmYotei || '0');
        chipMain.append('<div class="chip-parameter">' + parameter + '</div>');
    }
    $('#chip-list').append(rearArray);

    // スワイプ処理
    var visitChips = $('div.reservation-chip-swipe-area');
    visitChips.setChipSwipeEvent({ LSwipeTargetClassName: "chip-reaction-red", RSwipeTargetClassName: "chip-reaction-blue" });

    // 詳細画面を開く
    visitChips.on('ChipTap', function () {

        var chip = $(this).parents('.reservation-chip');

        // 削除チップは詳細開かない
        if (chip.hasClass('delete-chip')) {
            return;
        }

        chip.removeClass('active');
        SC9L10101.AddShownReservationIdByChip(chip);

        var para = $(this).parent().find('.chip-parameter').text();
        SC9L10101.openDetailsDialog(para);
    });

    // お客様名のフォント調整
    $(".chip-meiginin-name-full").find(".chip-shimei-name").each(function () {
        var params = {};
        var maxlength = 24;

        params.minimum = 425;
        params.maximum = 425;
        params.minFont = 16;
        params.maxFont = 34;

        if ($(this).text().length <= maxlength) {
            params.fontRatio = $(this).text().length;
            $(this).css('line-height', '45px');
        }
        else {
            params.fontRatio = maxlength;
            $(this).css('line-height', '22px');
        };

        $(this).flowtype(params);
    });

    $(".chip-meiginin-name").find(".chip-shimei-name").each(function () {
        var params = {};
        var maxlength = 10;

        params.minimum = 165;
        params.maximum = 165;
        params.minFont = 16;
        params.maxFont = 34;

        if ($(this).text().length <= maxlength) {
            params.fontRatio = $(this).text().length;
            $(this).css('line-height', '45px');
        }
        else {
            params.fontRatio = maxlength;
            $(this).css('line-height', '22px');
        };

        $(this).flowtype(params);
    });

    $(".chip-meiginin-name-full").find(".chip-kana").each(function () {
        var params = {};
        var maxlength = 48;

        params.minimum = 425;
        params.maximum = 425;
        params.minFont = 16;
        params.maxFont = 16;

        if ($(this).text().length <= maxlength) {
            params.fontRatio = $(this).text().length;
            $(this).css('line-height', '45px');
        }
        else {
            params.fontRatio = maxlength;
            $(this).css('line-height', '22px');
        };

        $(this).flowtype(params);
    });

    $(".chip-meiginin-name").find(".chip-kana").each(function () {
        var params = {};
        var maxlength = 30;

        params.minimum = 165;
        params.maximum = 165;
        params.minFont = 16;
        params.maxFont = 16;

        if ($(this).text().length <= maxlength) {
            params.fontRatio = $(this).text().length;
            $(this).css('line-height', '45px');
        }
        else {
            params.fontRatio = maxlength;
            $(this).css('line-height', '22px');
        };

        $(this).flowtype(params);
    });




    // 来店
    //visitChips.on('RightSwipeComp', function() {
    //    SC9L10101.raiten($(this).parent().parent().attr('id'));
    //});

    //
    $('.tying-button').click(function () {

        return false;
    });

    // 削除ボタンを押した時の処理
    $('.chip-reaction-red-delete').click(function() {
        SC9L10101.dispDeleteReservation($(this).parent().parent().data('cdyoyakus'), false);
        return false;
    });

    // 来店ボタンを押したときの処理
    $('.chip-reaction-blue-raiten').click(function() {
        SC9L10101.raiten($(this).parent().parent().attr('id'));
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

    // 復元ボタンボタンを押した時の処理
    $('.deleteCancel').on('click', function () {

        var yoyakuCd = $(this).parent().parent().parent().data('cdyoyakus');

        SC9L10101.tryAjax({
            type: "POST",
            cache: false,
            url: SC9L10101.controllerPath + '/CheckAlive',
            data: {'yoyakuCd':yoyakuCd},
            success: function (data) {

                if (data.AliveSameReserveFlg) {
                    SC9L10101.confirmDialog("同時刻に同車両の予約情報が存在します", data.Message,
                        function () { SC9L10101.deleteCancelReservation(yoyakuCd, data.AliveSameReserveFlg) }, function () { })
                }
                else {
                    SC9L10101.deleteCancelReservation(yoyakuCd,data.AliveSameReserveFlg);
                    return false;
                }
            }
        });
    });
}

/**
 * カナのチップ要素を取得します。
 * @param {string} className - 名義人・利用者を区別するクラス名
 * @param {string} kanaSei - カナ姓
 * @param {string} kanaMei - カナ名
 * @param {string} kanjiName - 漢字氏名
 * @param {bool} isMeiginin - 名義人名か否か
 * @return {string} 名前のチップ要素
 */
SC9L10101.getNameElement = function(className, kanaSei, kanaMei, kanjiName, isMeiginin) {
    var nameElement = '<div class="' + className + '">';

    var titleText = "";

    if (isMeiginin) {
        titleText = "(名)";
    }
    else {
        titleText = "(使)";
    }

    // 漢字
    if (kanjiName) {
        nameElement += '<div class="chip-shimei"><span class="chip-shimei-title">' + titleText + '</span><div class="chip-shimei-name">' + kanjiName + '</div><span class="chip-shimei-sama">様</span></div>'
    } else {
        nameElement += '<div class="chip-shimei"></div>'
    }

    nameElement += '</div>'
    return nameElement;
};

/**
 * お客様名カナのチップ要素を取得します。
 * @param {string} className - 名義人・利用者を区別するクラス名
 * @param {string} maigiName - 名義人名
 * @param {string} shiyoName - 使用者名
 * @return {string} 名前のチップ要素
 */
SC9L10101.getCstNameElement = function (className, maigiName, shiyoName, kanaSei, kanaMei, kbOnaji) {
    var nameElement = '<div class="' + className + '">';

    var titleText = "";

    if (kbOnaji) {
        // 名義人名と使用者名が同じ場合は、名義人のｶﾅと漢字をだす
        var kana = (kanaSei || '');
        if (kanaMei) {
            if (kana) {
                kana = kana + ' ' + kanaMei;
            } else {
                kana = kanaMei;
            }
        }

        if (kana) {
            nameElement += '<div class="chip-shimei"><div class="chip-kana">' + kana + '</div></div>'
        } else {
            nameElement += '<div class="chip-shimei"></div>'
        }

        if (maigiName) {
            nameElement += '<div class="chip-shimei"><div class="chip-shimei-name">' + maigiName + '</div><span class="chip-shimei-sama">様</span></div>'
        } else {
            nameElement += '<div class="chip-shimei"></div>'
        }
    }
    else {
        // 名義人名と使用者名が違う場合は両方出す
        // 名義人名
        if (maigiName) {
            nameElement += '<div class="chip-shimei"><span class="chip-shimei-title">(名)</span><div class="chip-shimei-name">' + maigiName + '</div><span class="chip-shimei-sama">様</span></div>'
        } else {
            nameElement += '<div class="chip-shimei"></div>'
        }

        // 使用者名
        if (shiyoName) {
            nameElement += '<div class="chip-shimei"><span class="chip-shimei-title">(使)</span><div class="chip-shimei-name">' + shiyoName + '</div><span class="chip-shimei-sama">様</span></div>'
        } else {
            nameElement += '<div class="chip-shimei"></div>'
        }
    }

    nameElement += '</div>'
    return nameElement;
};

/**
 * 引渡予定を MM/DD HH:MM の形式で取得します
 * @param {string} DD - 引渡し日付 yyyyMMdd
 * @param {string} TM - 引渡し時刻 HHmm
 */
SC9L10101.getHikiwatashiDateTime = function(DD, TM) {
    var dateTime = '';
    var dt = new Date();
    var month = dt.getMonth() + 1;
    if (month < 10) {
        month = '0' + month;
    }
    var now = dt.getFullYear() + "" + month + "" + dt.getDate();

    if (DD && DD.length >= 8) {
        if (DD != now) {
            dateTime = DD.substr(4, 2) + '/' + DD.substr(6, 2);
        }
        if (TM && TM.length >= 4) {
            dateTime += ' ' + TM.substr(0, 2) + ':' + TM.substr(2, 2);
        }
    }
    return dateTime;
};

/**
 * 入出庫の文字列を整形します。
 * @param {string} nyusyukko - 入出庫の文字列
 * @return {string} 整形された入出庫
 */
SC9L10101.getNyusyukko = function(nyusyukko) {
    if (!nyusyukko) {
        return '';
    }
    if (nyusyukko.indexOf('待ち') != -1) {
        return '待ち';
    }
    if (nyusyukko.indexOf('預り') != -1) {
        return '預り';
    }
    return nyusyukko;
};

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
    // 検索ボタンを押していた場合、検索を実行します
    if (SC9L10101.kensakuFlag == 2) {
        $('#kensaku2').click();
    } else {
        // 現在の状態でチップにフィルターをかけます
        $('.sabFilter').each(function () {
            if ($(this).css('display') != 'none') {
                $(this).change();
            }
        });
    }
}

SC9L10101.smbWindow;
SC9L10101.interval;
// SMB画面を開く処理
SC9L10101.openSmbWindow = function (smbUrl, cdHanbaiten) {
    if (smbUrl) {
        if (!SC9L10101.smbWindow || SC9L10101.smbWindow.closed) {
            var cdStr = ('00000' + cdHanbaiten).slice(-5);
            let smbUrlFull = smbUrl.replace('{0}', cdStr);
            smbUrlFull = smbUrlFull.replace('{1}', cdStr);
            SC9L10101.smbWindow = window.open(smbUrlFull, 'popupSmb', 'width=400, height=300, menubar=no, toolbar=no, scrollbars=yes');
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
        SC9L10101.load($('#SC9L10101-datepicker').val(), false);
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
    SC9L10101.load($('#SC9L10101-datepicker').val(), false);
}

/**
* 日付変更時を一括でデータ出力ボタンの日付を変更します
*/
function updateAllDate() {
    let selectedDate = $("#SC9L10101-datepicker").datepicker("getDate");
    $("#SC9L10101-datepicker-csv-from").datepicker("setDate", selectedDate);
    $("#SC9L10101-datepicker-csv-to").datepicker("setDate", selectedDate);
}
//
function csv(gyakutenMessage, maxDateOverMessage) {
    const dateFrom = $("#SC9L10101-datepicker-csv-from").val().replaceAll("/", "-");
    const dateTo = $("#SC9L10101-datepicker-csv-to").val().replaceAll("/", "-");

    if (dateFrom > dateTo) {
        $('.csv-error-overlay').show();
        $('.csv-error-popup').show();
        $('#csv-error-popup-message').text(gyakutenMessage);
        return;
    }

    let from = new Date(dateFrom);
    let to = new Date(dateTo);
    from.setDate(from.getDate() + SC9L10101.csvMaxOutputDate);

    if (from <= to) {
        $('.csv-error-overlay').show();
        $('.csv-error-popup').show();
        $('#csv-error-popup-message').text(maxDateOverMessage);
        return;
    }

    var password = Common.createPassword();

    window.open(SC9L10101.controllerPath + "/Csv?dateFrom=" + dateFrom + "&dateTo=" + dateTo + "&displayMode=" + SC9L10101.displayMode + "&searchFlag=" + SC9L10101.searchFlag + "&searchText=" + SC9L10101.searchText + "&password=" + password);

    // パスワード通知ポップアップ表示
    $('.csv-password-overlay').show();
    $('.csv-password-popup').show();
    $('#csv-password-popup-value').text(password);

    // 閉じるボタン押下時処理
    $('.csv-password-popup-btn').click(function () {
        $('.csv-password-overlay').hide();
        $('.csv-password-popup').hide();
    });

    // クリップボードにコピー
    $('#csv-password-popup-value').click(function () {
        var targetText = $(this).text();
        var textArea = $('<textarea></textarea>');
        textArea.text(targetText);
        $(this).append(textArea);
        textArea.select();

        // コピー
        document.execCommand('copy');

        // テキストエリアの削除
        textArea.remove();
    })
}
//
$(document).ready(function () {
    const $closeButton = $('.csv-error-popup-btn');
    const $overlay = $('.csv-error-overlay');
    const $popup = $('.csv-error-popup');

    function closePopup() {
        $overlay.hide();
        $popup.hide();
    }

    $closeButton.on('click', closePopup);
    $overlay.on('click', closePopup);
});
//
$(function () {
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
            $('#zyuyoMemo').hide();
            $('#kensaku2').hide();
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
            $('#zyuyoMemo').hide();
            $('#kensaku2').hide();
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
            $('#zyuyoMemo').hide();
            $('#kensaku2').hide();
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
            $('#zyuyoMemo').hide();
            $('#kensaku2').hide();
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
            $('#zyuyoMemo').hide();
            $('#kensaku2').hide();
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
            $('#zyuyoMemo').hide();
            $('#kensaku2').hide();
            $('#service').val('すべて').change();
        } else if (optionText == '6') {
            SC9L10101.kensakuFlag = 0;
            $('#zyuyoMemo').val('');
            $('#zyuyoMemo').show();
            $('#kensaku2').show();
            $('#status').hide();
            $('#okyaku').hide();
            $('#kensaku').hide();
            $('#mokuteki').hide();
            $('#katudo').hide();
            $('#tanto').hide();
            $('#service').hide();
            $('.reservation-chip').show();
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
                if (item.CdMokutekis.split("/").filter((cdMokuteki) => cdMokuteki === optionText).length > 0) {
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
    // 重要メモ検索機能
    $('#kensaku2').click(function () {
        var zyuyoMemo = $('#zyuyoMemo').val().replace(/\s+/g, '');
        if (zyuyoMemo.trim() === '') {
            $('.reservation-chip').show();
            return;
        }
        SC9L10101.kensakuFlag = 2;
        var reservationList = new Array();
        if (SC9L10101.reservationList != null && SC9L10101.reservationList.length > 0) {
            for (var i = 0; i < SC9L10101.reservationList.length; i++) {
                var reservation = SC9L10101.reservationList[i];
                reservationList.push({ CdYoyaku: reservation.CdYoyaku, CdCstmr: reservation.CdCstmr });
            }
        }
        var postParam = {
            reservationList: reservationList,
            searchText: zyuyoMemo
        };
        $('.reservation-chip').hide();
        SC9L10101.tryAjax({
            type: 'POST',
            url: SC9L10101.controllerPath + '/SearchZyuyo',
            data: JSON.stringify(postParam),
            contentType: 'application/json',
            success: function (data) {
                if (data != null && data.length > 0) {
                    for (var i = 0; i < data.length; i++) {
                        // 重要メモに検索文字が含まれていたら表示
                        $('#' + data[i]).show();
                        continue;
                    }
                }
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                console.error(XMLHttpRequest);
                alert('重要メモの検索に失敗: ' + SC9L10101.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
            }
        })

    });
    // グラフ表示
    $('#graph-open').click(function () {
        SC9L10101.openGraphDialog();
    });
    // 画面読み込み時に実行
    $(document).ready(function () {
        // セッションストレージより値を取得
        // 検索種別の取得
        var type = SessionStorage.getSearchType();
        if (type == 0) {
            SC9L10101.searchFlag = 1;
        } else {
            SC9L10101.searchFlag = 2;
        }

        // 入力値の取得
        var value = SessionStorage.getSearchValue();
        SC9L10101.setSearch(value);
        SC9L10101.load($('#SC9L10101-datepicker').val(), false);

        // Push通知での画面更新へ変更するため、定期更新チェックはやめる
        //setInterval(SC9L10101.checkLatestUpdateDate, 1000);
    });
    // 顧客車両検索画面を開きます。
    $(document).on('click', '#newButton', function() {

        var action = function () {

            $('#divLoadingIcon').show();
            SC9L00225.Show(
                '',
                function () {
                    $('#divLoadingIcon').hide();
                    $('#overlay').show();
                },
                function (cstId, vclId) {
                    $('#overlay').hide();
                    // 予約登録画面を呼び出します
                    SC9L10101.openEditDialog(cstId, vclId);
                },
                function () {
                    $('#overlay').hide();
                });
        };

        var error = function () { $('#divLoadingIcon').hide(); };

        SC9L10101.tryAction.call(this, action, error);
    });

    // 左ボタン
    $(document).on("click", ".chip-reaction-red-button", function() {
        var target = $(this).parent(".chip-reaction-red");
        if ($(target).hasClass("active")) {
            var width = target.width() - 19;
            target.animate({ left: '-' + width + 'px' }, { queue: false, duration: 500 });
            $(target).removeClass("active");
        }
        else {
            target.animate({ left: '0px' }, { queue: false, duration: 500 });
            $(target).addClass("active");
        }
    });

    // 右ボタン
    $(document).on("click", ".chip-reaction-blue-button", function() {
        var target = $(this).parent(".chip-reaction-blue");
        if ($(target).hasClass("active")) {
            var width = target.width() - 19;
            target.animate({ right: '-' + width + 'px' }, { queue: false, duration: 500 });
            $(target).removeClass("active");
        }
        else {
            target.animate({ right: '0px' }, { queue: false, duration: 500 });
            $(target).addClass("active");
        }
    });

    // オーバーレイ押下
    $('#overlay').on('click', function() {

        // 顧客車両検索画面
        if ($('#POPUP_SC9L00225').is(':visible')) {
            $('#overlay').hide();
            // 表示中の場合は閉じる
            SC9L00225.Hide();
        }

        // 削除画面
        if ($('#del-pop').is(':visible')) {
            $('#overlay').hide();
            // 表示中の場合は閉じる
            $('#del-pop').hide();
        }
    });

    /**
   * 名前
   */
    $('#resultSearchName').on('click', function () {
        if ($('#resultSearchClear').is(':visible')) {
            return;
        }
        SC9L10101.searchFlag = 1;
        SC9L10101.setSearch(null);

        $("#resultSearchText").focus();
    });
    /**
     * 車番
     */
    $('#resultSearchNumber').on('click', function () {
        if ($('#resultSearchClear').is(':visible')) {
            return;
        }
        SC9L10101.searchFlag = 2;
        SC9L10101.setSearch(null);

        $("#resultSearchText").focus();
    });
    /**
     * 検索
     */
    $('#resultSearchEnter').on('click', function () {
        if (jQuery.trim($("#resultSearchText").val()) == '') {
            SC9L10101.setSearch(null);
            return;
        }

        if ($('#divLoadingIcon').is(':visible')) {
            return;
        }

        // 検索条件を固定化する
        $('#resultSearchEnter').css("display", "none");
        $('#resultSearchClear').css("display", "inline-block");
        $("#resultSearchText").prop('disabled', true);

        SC9L10101.search();
    });

    /* 検索条件テキストボックスでエンター押下 */
    $("#resultSearchText").on("keydown", function (e) {
        if (e.which == 13 || e.which == 123) {
            // SessionStorageへテキスト入力値を保存
            SessionStorage.setSearchValue($('#resultSearchText').val());

            $("#resultSearchEnter").click();
        }
    });

    /* 検索条件テキストボックスのフォーカス外れた処理 */
    $("#resultSearchText").on("focusout", function (e) {

        // SessionStorageへテキスト入力値を保存
        SessionStorage.setSearchValue($('#resultSearchText').val());
    });

    /**
     * 検索クリア
     */
    $('#resultSearchClear').on('click', function () {
        if ($('#divLoadingIcon').is(':visible')) {
            return;
        }
        // 検索条件を初期化する
        $('#resultSearchEnter').css("display", "inline-block");
        $('#resultSearchClear').css("display", "none");
        $("#resultSearchText").prop('disabled', false);
        $('#resultSearchText').val('');

        // SessionStorageの情報をクリアする。
        // 検索種別の削除 
        SessionStorage.removeSearchType();
        // 入力値の削除
        SessionStorage.removeSearchValue();

        $("#resultSearchText").focus();

        SC9L10101.setSearch(null);

        SC9L10101.search();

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
SC9L10101.openGraphDialog = function () {

    // ロード中は処理しない
    if ($('#divLoadingIcon').is(':visible')) {
        return;
    }

    $('#divLoadingIcon').show();

    // グラフ画面をPopUpで表示
    SC9L10108POPUP.Show(
        $('#SC9L10101-datepicker').val(),
        function () {
            $('#divLoadingIcon').hide();
        },
        function () {
            $('#divLoadingIcon').hide();
        }
    );

    //var hideLoading = function () {

    //  $('#divLoadingIcon').hide();
    //};

    //var action = function () {

    //  $('#divLoadingIcon').show();
    //  var frame = $('<iframe ' +
    //    'id="' + SC9L10101.graphDialogId + '" ' +
    //    'class="graph-dialog-popup" ' +
    //    'src="' + SC9L10101.controllerPath + '/Graph?date=' + $('#SC9L10101-datepicker').val() + '" ' +
    //    'scrolling="no" marginwidth="0" marginheight="0" frameborder="0" wmode=transparent></iframe>');
    //  $('body').append(frame);
    //  frame.load(function () {
    //    hideLoading();
    //    $(this).show();
    //  });
    //};

    //var error = hideLoading;

    //SC9L10101.tryAction.call(this, action, error);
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
 * 予約確認画面を開きます。
 * @param {string} parameter - 予約確認画面のパラメータ
 */
SC9L10101.openDetailsDialog = function(parameter) {
    if ($('#divLoadingIcon').is(':visible')) {
        return;
    }
    var params = parameter.split(',');

    var hideLoading = function () {

        $('#divLoadingIcon').hide();
    };

    var action = function () {

        $('#divLoadingIcon').show();
        SC9L00227.show(
            params[0],
            params[1],
            params[2],
            params[3],
            function () {
                // 画面読込完了
                hideLoading();
            },
            function () {
                // 画面更新
                SC9L10101.load($('#SC9L10101-datepicker').val(), false);
            });
    };

    var error = hideLoading;

    SC9L10101.tryAction.call(this, action, error);
};

/**
 * 予約登録画面を開きます。
 * @param {number} cstId - 顧客ID
 * @param {number} vclId - 車両ID
 */
SC9L10101.openEditDialog = function(cstId, vclId) {
    if ($('#divLoadingIcon').is(':visible')) {
        return;
    }

    var hideLoading = function () {

        $('#divLoadingIcon').hide();
    };

    var action = function () {

        $('#divLoadingIcon').show();

        let selectedDate = new Date($('#SC9L10101-datepicker').val().replaceAll("/", "-"));
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        // 過去日の場合は当日を設定する
        selectedDate = selectedDate < today ? new Date() : selectedDate;

        SC9L00228.showResave(
            cstId,
            vclId,
            0,
            0,
            0,
            selectedDate.toISOString().split("T")[0],
            function () {
                // 画面読込完了
                $('#divLoadingIcon').hide();
            },
            function () {
                // 画面更新
                SC9L10101.load($('#SC9L10101-datepicker').val(), false);
            },
            function () {
            }
        );
    };

    var error = hideLoading();

    SC9L10101.tryAction.call(this, action, error);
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

    SC9L10101.isOperation = true;

    $.ajax({
        type: 'POST',
        url: SC9L10101.controllerPath + '/DeleteReservation',
        data: {
            'yoyakuCd': yoyakuCd,
        },
        success: function (data) {
            if (data.ResultCode == "9999") {
                console.error(data);
                alert('予約の削除に失敗しました');
            } else if (data.ResultCode == "7000") {
                alert(data.Message);
                // 画面の再読み込みを行う
                SC9L10101.load($('#SC9L10101-datepicker').val(), false);
            } else if (close) {
                // 詳細画面のキャンセル処理を行う
                document.getElementById(SC9L10101.detailsDialogId).contentWindow.SC9L10103.cancel();
                // 詳細画面を閉じる
                SC9L10101.registDetailsDialog();
            }
            else {
                // 画面の再読み込みを行う
                SC9L10101.load($('#SC9L10101-datepicker').val(), false);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            alert(Common.getDispErrorMsg(3, '来店予定リスト', ''));
        }
    });
}

/**
 * 来店予定リストを復元します
 * @param {string} yoyakuCd - 予約ID
 */
SC9L10101.deleteCancelReservation = function (yoyakuCd,aliveSameReserveFlg) {

    SC9L10101.isOperation = true;

    $.ajax({
        type: 'POST',
        url: SC9L10101.controllerPath + '/DeleteCancelReservation',
        data: {
            'yoyakuCd': yoyakuCd,
            'aliveSameReserveFlg': aliveSameReserveFlg
        },
        success: function (data) {
            if (data.ResultCode == "9999") {
                console.error(data);
                alert('予約の復元に失敗しました');
            } else if (data.ResultCode == "7000") {
                alert(data.Message);
                // 画面の再読み込みを行う
                SC9L10101.load($('#SC9L10101-datepicker').val(), false);
            } else {
                // 画面の再読み込みを行う
                SC9L10101.load($('#SC9L10101-datepicker').val(), false);
            }
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            console.error(XMLHttpRequest);
            alert(Common.getDispErrorMsg(2, '来店予定リスト', ''));
        }
    });
}

/**
 * 来店処理を行います。
 * @param {string} yoyakuCd - 予約ID
 */
SC9L10101.raiten = function (yoyakuCd) {

    var hideLoading = function () {

        $('#divLoadingIcon').hide();

        SC9L10101.isOperation = false;
    };

    var action = function () {

        SC9L10101.isOperation = true;

        $('#divLoadingIcon').show();
        SC9L10101.tryAjax({
            type: 'POST',
            url: SC9L10101.controllerPath + '/Raiten',
            data: {
                'yoyakuCd': yoyakuCd
            },
            success: function (data) {
                if (data.ResultCode == "0") {
                    // 画面の再読み込みを行う
                    SC9L10101.load($('#SC9L10101-datepicker').val(), false);
                }
                else if (data.ResultCode == "7000") {
                    alert(data.Message);
                    SC9L10101.load($('#SC9L10101-datepicker').val(), false);
                }
                else {
                    console.error(data.Message);
                    alert('来店処理に失敗しました');
                }
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                console.error(XMLHttpRequest);
                alert('来店処理に失敗しました');
            }
        }, hideLoading);
    };

    var error = hideLoading;

    SC9L10101.tryAction.call(this, action, error);
};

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
    if ($('#POPUP_SC9L00225').is(':visible')) {
        return;
    }
    // グラフが表示されていたら更新処理を行わない
    if ($('#POPUP_SC9L10108').is(':visible')) {
        return;
    }
    // 予約確認画面が表示されていたら更新処理を行わない
    if ($('#POPUP_SC9L00227').is(':visible')) {
        return;
    }
    // 予約登録画面が表示されていたら更新処理を行わない
    if ($('#POPUP_SC9L00228').is(':visible')) {
        return;
    }
    SC9L10101.getLatestUpdateDate($('#SC9L10101-datepicker').val());
    if (SC9L10101.LatestUpdateDate > SC9L10101.kosinDt) {
        SC9L10101.load($('#SC9L10101-datepicker').val(), false);
    }

    // 予約日時の超過チェック
    SC9L10101.checkReservationTimeover(SC9L10101.noShowInterval);
}

/**
 * 予約日時を超えているチップをチェックし、表示を更新します
 * @param {number} interval - NoShowとして表示を更新するまでの時間間隔(分)
 */
SC9L10101.checkReservationTimeover = function (interval) {

    // 表示中の予約日付
    var displayedDate = new Date(Date.parse($('#SC9L10101-datepicker').val()));
    // 現在日付
    var currentDate = new Date();

    // ミリ秒に変換する
    interval = interval * SC9L10101.noShowIntervalUnit

    // 各予約チップをループ
    $.each($('.reservation-chip'), function (index, chip) {

        // 一度でも表示したチップの場合は以降の処理を行わない
        if (SC9L10101.ExistsShownReservationIdByChip(chip)) {

            return;
        }

        // チップの時刻を取得
        var chipTime = $(chip).find('.chip-time').text();
        chipTime = chipTime.split(':');

        // 年
        var year = displayedDate.getYear();
        // 月
        var month = displayedDate.getMonth();
        // 日
        var date = displayedDate.getDate();
        // 時
        var hour = parseInt(chipTime[0]);
        // 分
        var minute = parseInt(chipTime[1]);

        // 日付と時刻を結合
        var reservationDate = new Date(1900 + year
            , month
            , date
            , hour
            , minute);

        // 現在時刻との差分を取得(ミリ秒)
        var diff = currentDate.getTime() - reservationDate.getTime();

        // 時間が超えている場合
        if (interval <= diff) {

            // 表示を変更する
            $(chip).addClass('active');
        }
    });
};

/**
 * セッションストレージから、表示済み予約IDを取得します。
 * @return {Object} 表示済み予約ID
 */
SC9L10101.GetShownReservationId = function () {

    var shownReservationId = sessionStorage.getItem(SC9L10101.storageKeyShownReservationId);

    if (!shownReservationId) {

        return { data: {} };
    }

    return JSON.parse(shownReservationId);
};

/**
 * 予約IDが表示済みとしてストレージに格納されているか判定します。
 * @param {string} reservationId - 予約ID
 * @return {bool} 格納されている場合はtrue、そうでない場合はfalse
 */
SC9L10101.ExistsShownReservationId = function (reservationId) {

    reservationId = SC9L10101.prefixReservationId + reservationId;

    var reservations = SC9L10101.GetShownReservationId();

    if (reservations.data[reservationId]) {

        return true;

    } else {

        return false;
    }
};

/**
 * チップに関連する予約IDが、表示済みとして格納されているか判定します。
 * @param {Object} chip - 対象のチップ
 * @return {bool} 1つでも表示済みの予約IDが存在する場合はtrue、そうでない場合はfalse
 */
SC9L10101.ExistsShownReservationIdByChip = function (chip) {

    // 関連する予約IDを取得
    var yoyakus = $(chip).attr('data-cdyoyakus').split(',');

    // 表示済みフラグ
    var exists = false;

    for (var index = 0; index < yoyakus.length; index++) {

        exists |= SC9L10101.ExistsShownReservationId(yoyakus[index]);
    }

    return exists;
};

/**
 * 表示済み予約IDをセッションストレージに追加します。
 * @param {string} reservationId - 予約ID
 * @return {bool} 追加した場合はtrue、既に存在した場合はfalse
 */
SC9L10101.AddShownReservationId = function (reservationId) {

    reservationId = SC9L10101.prefixReservationId + reservationId;

    var reservations = SC9L10101.GetShownReservationId();

    if (reservations.data[reservationId]) {

        return false;
    }

    reservations.data[reservationId] = true;

    sessionStorage.setItem(SC9L10101.storageKeyShownReservationId,
        JSON.stringify(reservations));

    return true;
};

/**
 * 予約チップに関連する予約IDを、表示済み予約IDとして追加します。
 * @param {Object} chip - 対象のチップ
 * @return {bool} 全ての予約IDを追加した場合はtrue、そうでない場合はfalse
 */
SC9L10101.AddShownReservationIdByChip = function (chip) {

    // 関連する予約IDを取得
    var yoyakus = $(chip).attr('data-cdyoyakus').split(',');

    // 表示済みフラグ
    var isAdd = true;

    for (var index = 0; index < yoyakus.length; index++) {

        // セッションストレージに追加
        isAdd &= SC9L10101.AddShownReservationId(yoyakus[index]);
    }

    return isAdd;
};

/***
 * 検索表示
 */
SC9L10101.setSearch = function (val) {
    if (val == null) {
        val = '';
    }
    if (SC9L10101.searchFlag == 1) {
        // 名前
        SC9L10101.noSeiriNo = val;
        $('#resultSearchText').val(val);
        $('#resultSearchName').removeClass("resultSearch-target-btn-enable").addClass("resultSearch-target-btn-enable");
        $('#resultSearchNumber').removeClass("resultSearch-target-btn-enable");

        SessionStorage.setSearchType(0);
    } else if (SC9L10101.searchFlag == 2) {
        // 車番
        SC9L10101.knOkyakuseum = val;
        $('#resultSearchText').val(val);
        $('#resultSearchName').removeClass("resultSearch-target-btn-enable");
        $('#resultSearchNumber').removeClass("resultSearch-target-btn-enable").addClass("resultSearch-target-btn-enable");

        SessionStorage.setSearchType(1);
    }
    if (val == '') {
        // 入力値の削除
        SessionStorage.removeSearchValue();
    }
};

/***
 * 検索
 */
SC9L10101.search = function () {
    if ($('#resultSearchText').val() == "") {
        SC9L10101.displayMode = "1";
    } else {
        SC9L10101.displayMode = "2";
    }
    SC9L10101.searchText = $('#resultSearchText').val();
    SC9L10101.load($('#SC9L10101-datepicker').val(), false);
};


// htmlエスケープ
function escapeHTML(val) {
    return $('<div>').text(val).html();
};

/////////////////////////////////////////////////////////////////////////
// 通知関連
/////////////////////////////////////////////////////////////////////////
// Push受信
function ReceiveXML(aXmlDocument) {
    var xml = null;
    try {
        // jQueryオブジェクトに変換
        xml = $.parseXML(aXmlDocument);

        var tutiId = "";
        if ($(xml) != null && $(xml).length > 0) {
            tutiId = $(xml).find("TutiID").text();
        }

        Common.infoLog("SC9L10101 ClientLog Method[ReceiveXML] Param[TUTIID:" + tutiId + "]");

        // 画面更新対象の通知か判断
        if (SC9L10101.UpdateTutiId.indexOf(tutiId) >= 0) {
            // 画面操作中でない場合
            if (SC9L10101.isInOperation() == false) {

                Common.infoLog("SC9L10101 ClientLog Method[ReceiveXML] PushReload");

                SC9L10101.isPushReload = true;

                // 画面をリロードする
                SC9L10101.load($('#SC9L10101-datepicker').val(), true);
            }
        }
    }
    catch (e) {
        // パースできない場合は終了
        return;
    }
}

// Push通知による画面リロード中か保持
SC9L10101.isPushReload = false;

// 画面操作中か否かを保持
SC9L10101.isOperation = false;

// 画面操作中か判断
SC9L10101.isInOperation = function () {

    // Push通知によるリロード処理中
    if (SC9L10101.isPushReload == true) {
        return true;
    }

    // Push通知によるリロード処理中
    if (SC9L10101.isOperation == true) {
        return true;
    }

    // ローディングが表示されている場合
    if ($('#divLoadingIcon').is(':visible')) {
        return true;
    }

    // 予約確認画面表示中
    if ($('#POPUP_SC9L00227').is(':visible')) {
        return true;
    }

    // 予約編集画面表示中
    if ($('#POPUP_SC9L00228').is(':visible')) {
        return true;
    }

    // 顧客車両検索画面表示中
    if ($('#POPUP_SC9L00225').is(':visible')) {
        return true;
    }

    // グラフ画面表示中
    if ($('#POPUP_SC9L10108').is(':visible')) {
        return true;
    }

    // 削除確認画面表示中
    if ($('#del-pop').is(':visible')) {
        return true;
    }

    return false;
}


// 確認ダイアログを作成する
SC9L10101.confirmDialog = function (title, message, okResponse, cancelResponse) {
    var dlg = $('<div>' + message + '</div>');
    var buttons;

    if (okResponse && cancelResponse) {
        buttons = [
            {
                text: 'キャンセル',
                class: 'confirm-cancel-button',
                click: function () {
                    $(this).dialog('close');
                    if (cancelResponse) {
                        cancelResponse();
                    }
                }
            },
            {
                text: 'O K',
                class: 'confirm-ok-button',
                click: function () {
                    $(this).dialog('close');
                    if (okResponse) {
                        okResponse();
                    }
                }
            }
        ];
    } else {
        buttons = [
            {
                text: 'O K',
                class: 'confirm-ok-button',
                click: function () {
                    $(this).dialog('close');
                    if (okResponse) {
                        okResponse();
                    }
                }
            }
        ];
    }

    dlg.dialog({
        modal: true,
        overlay: { backgroundColor: '#000', opacity: '0.7' },
        draggable: true,
        title: title,
        closeText: '',
        height: 330,
        width: 620,
        buttons: buttons,
        open: function (event, ui) { $('.ui-dialog-titlebar-close').hide(); }
    });
};