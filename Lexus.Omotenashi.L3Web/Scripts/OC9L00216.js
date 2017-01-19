/**
 * @fileOverview 呈茶実績登録(L00216).
 */

/**
 * グローバル変数.
 */

OC9L00216 = function () {
}

/**
 * 呈茶実績画面のコントロールパスを設定する
 */
OC9L00216.setControllerPath = function (path) {
    OC9L00216.controllerPath = path;
}

/**
 * 呈茶実績画面のコントロールパス
 */
OC9L00216.controllerPath = '~/OC9L00216';

/**
 * 内部パラメータ
 */ 
OC9L00216.kaisyaCd = '';　　        　　/* 会社コード           */
OC9L00216.tenpoCd = '';   　　　        /* 店舗コード           */
OC9L00216.rttCd = -1;　　　         　  /* 来店通知ID           */
OC9L00216.rchipNo = '';　　　         　/* チップNo             */
OC9L00216.tAreaCd = '';　　　         　/* 店内エリアコード     */
OC9L00216.tableNo = '';　　　         　/* テーブルNo           */
OC9L00216.dispTableIdx = 0; 　　        /* テーブル示位置       */
OC9L00216.tsijiKb = '';　　　         　/* 呈茶指示区分         */

/**
 * 定数
 */
OC9L00216.KB_TSIJI_CANCEL = "0";　　　　/* 呈茶キャンセル       */
OC9L00216.DRINK_NOT_NEED = "00";　　　　/* 呈茶不要のドリンクID */
OC9L00216.KB_THUYO_NONE = "1";          /* 呈茶必要             */
OC9L00216.KB_THUYO_DONE = "0";          /* 呈茶不要             */

OC9L00216.errMsg = [];　 　　         　/* エラーメッセージ     */

/* 
 * 本画面を閉じる               
 */
OC9L00216.Load = function (CdTarea, CdTableNo, initTableNo, KbTsiji) {

    /* 処理中パネル */
    //OC9L00216._Loading();

    /* パラメータ登録 */
    var query = getUrlVars();
    OC9L00216.kaisyaCd = query.cdKaisya;
    OC9L00216.tenpoCd = query.cdTenpo;
    OC9L00216.rttCd = query.cdRtt;
    OC9L00216.rchipNo = query.chipNo;

    OC9L00216.tAreaCd = CdTarea;
    OC9L00216.tableNo = CdTableNo;
    OC9L00216.initTableNo = initTableNo;
    OC9L00216.tsijiKb = KbTsiji;

    /* テーブルの初期選択(Load時にはまだテーブルリストがないため遅延) */
    setTimeout(function () {
        var i, data = $("[id^=OC9L00216-TableNo-Data-]");
        for (i = 0; i < data.length - 6; i++) {
            if ($(data[i]).attr('value') == OC9L00216.initTableNo)
                break;
        }
        if (i < 6 && (data.length - 6) > 6) {
            i = 0;
        } else if (OC9L00216.initTableNo == "") {
            i = 0;
        }
        OC9L00216.dispTableIdx = i;
        OC9L00216._SetTableNo();

        /* 処理中パネル非表示 */
        //OC9L00216._LoadComplete();
    }, 10);

    return false;
};

/* 
 * 本画面を閉じる               
 */
OC9L00216._ClosePopup = function (bool) {

    setTimeout(function () { parent.closePopUpTeicyaJisseki(bool) }, 1);
    return false;
};

// 処理中パネル非表示
OC9L00216._Loading = function () {
    //$("#OC9L00216-divLoadingIcon").show();

    $("#OC9L00216-divLoadingIcon").css("visibility", "visible");
},
        
// 処理中パネル非表示
OC9L00216._LoadComplete = function () {
    //$("#OC9L00216-divLoadingIcon").hide();

    $("#OC9L00216-divLoadingIcon").css("visibility", "hidden");
},

/* 
 * テーブル右へ
 */
OC9L00216.onbtnArrowRight = function () {
    var row = $("[id^=OC9L00216-TableNo-Data-]");

    // 非表示エリアがない時は表示しない
    if ((row.length < 6) || ((OC9L00216.dispTableIdx + 6) == row.length)) {
        return;
    }

    // Indexを移動
    OC9L00216.dispTableIdx++;

    // テーブルエリア表示
    OC9L00216._SetTableNo();
};

/* 
 * テーブル左へ
 */
OC9L00216.onbtnArrowLeft = function () {
    var row = $("[id^=OC9L00216-TableNo-Data-]");

    // 非表示エリアがない時は表示しない
    if ((row.length < 6) || (OC9L00216.dispTableIdx == 0)) {
        return;
    }

    // Indexを移動
    OC9L00216.dispTableIdx--;

    // テーブルエリア表示
    OC9L00216._SetTableNo();
};



/**
 * テーブル表示切替
 */
OC9L00216._SetTableNo = function () {
    $("[id^=OC9L00216-TableNo-Data-]").each(function () {
        var id = parseInt($(this).attr('id').replace("OC9L00216-TableNo-Data-", ""));
        if ((OC9L00216.dispTableIdx <= id) && (id < (OC9L00216.dispTableIdx + 6))) {
            $(this).css('display', "");
        }
        else {
            $(this).css('display', "none");
        }
    });
}

/**
 * 呈茶実績登録ボタンの有効無効を切り替える処理
 */
OC9L00216._isbtnTeicyaJisseki = function () {
    // テーブルNo変更時に活性と非活性を制御
    if (OC9L00216.tableNo !== OC9L00216.initTableNo) {
        $(".OC9L00216-btnRegist").prop('disabled', false).removeClass('OC9L00216-btnDisable').addClass('OC9L00216-btnShadow');
        return false;
    } else {
        $(".OC9L00216-btnRegist").prop('disabled', true).removeClass('OC9L00216-btnShadow').addClass('OC9L00216-btnDisable');
    }

    // 画面読み込み時、飲み物が全て未選択の場合のみ登録ボタンは非活性
    var changeFlag = false;
    var tr = $(".OC9L00216-Table-Row");
    $(tr).each(function () {
        var id = this.id.replace("OC9L00216-Tr-", "");
        var drinkId = $("#" + this.id).find('select option:selected').val();
        var TeicyaNone = $("#" + "OC9L00216-Select-" + id).attr("TeicyaNone");
        if ((TeicyaNone == "1" && (drinkId != "00")) ||   // 呈茶不要の時で変更された
            (TeicyaNone == "0" && (drinkId != ""))) {     // 呈茶必要の時で変更された
            changeFlag = true;
        }
        
        /* 変更フラグ */
        if (changeFlag == true) {
            $(".OC9L00216-btnRegist").prop('disabled', false).removeClass('OC9L00216-btnDisable').addClass('OC9L00216-btnShadow');
        } else {
            $(".OC9L00216-btnRegist").prop('disabled', true).removeClass('OC9L00216-btnShadow').addClass('OC9L00216-btnDisable');
        }
    });
};

/**
 * 呈茶指示取消ボタンの有効無効を判定する処理
 */
OC9L00216._isbtnTeicyaSiji = function () {
    if (OC9L00216.tsijiKb === OC9L00216.KB_TSIJI_CANCEL) {
        $(".OC9L00216-btnCancel").prop('disabled', true).removeClass('OC9L00216-btnShadow').addClass('OC9L00216-btnDisable');
    }
};

/**
 * テーブルNoクリック
 */
OC9L00216.onbtnTableNo = function (obj) {

    var nonFocus = {
        "border": "none",
        "background": "rgba(127, 127, 127, 1)",
        "font-size": "22px"
    };
    $("[id^=OC9L00216-TableNo-Data-]").css(nonFocus);
    var focus = {
        "border": "double 1px #ff3c00",
        "background": "rgba(237,125,49,0.4)",
        "font-size": "22px"
    };
    OC9L00216.tableNo = $(obj).attr('value');

    $(obj).css(focus);
    OC9L00216._isbtnTeicyaJisseki();
    return false;
},

/* 
 * 呈茶指示キャンセル
 */
OC9L00216.CommitTeicyaCancel = function (bool) {

    /* 処理中パネル */
    OC9L00216._Loading();

    var result = $.ajax({
        type: 'POST',
        url: OC9L00216.controllerPath + '/SetSiji',
        contentType: 'application/json',
        data: JSON.stringify({
            kaisyaCd: OC9L00216.kaisyaCd,
            tenpoCd: OC9L00216.tenpoCd,
            aData: {
                rttCd: OC9L00216.rttCd,
                chipNo: OC9L00216.rchipNo,
                instructKbn: OC9L00216.KB_TSIJI_CANCEL,
            }
        }),
        success: function (msg) {
            if (msg == 'OK') {
                OC9L00216._ClosePopup(true);
            } else {
                alert(OC9L00216.errMsg[0]);
            }

            /* 処理中パネル非表示 */
            OC9L00216._LoadComplete();

        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            alert(OC9L00216.errMsg[0] + ':' + L3Common.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));

            /* 処理中パネル非表示 */
            OC9L00216._LoadComplete();

        }
    });
};

/*
 * 呈茶実績登録
 */
OC9L00216.CommitTeicyaActual = function () {

    /* 処理中パネル */
    OC9L00216._Loading();

    var tr = $(".OC9L00216-Table-Row");
    var customerInfoArray = [];
    $(tr).each(function () {
        var id = this.id.replace("OC9L00216-Tr-", "");

        var drinkId = $("#" + this.id).find('select option:selected').val();
        var TeicyaNone = $("#" + "OC9L00216-Select-" + id).attr("TeicyaNone");
        if ((TeicyaNone == "1" && (drinkId != "00")) ||   // 呈茶不要の時で変更された
            (TeicyaNone == "0" && (drinkId != ""))) {     // 呈茶必要の時で変更された

            var huyoKbn = (drinkId == OC9L00216.DRINK_NOT_NEED ? OC9L00216.KB_THUYO_NONE : OC9L00216.KB_THUYO_DONE);

            var drinkData = {
                CstmrCd: id,
                HuyoKbn: huyoKbn,
                DrinkId: drinkId
            };
            customerInfoArray.push(drinkData);
        }
    })

    var result = $.ajax({
        type: 'POST',
        url: OC9L00216.controllerPath + '/SetJisseki',
        contentType: 'application/json',
        data: JSON.stringify({
            kaisyaCd: OC9L00216.kaisyaCd,
            tenpoCd: OC9L00216.tenpoCd,
            aData: {
                RttCd: OC9L00216.rttCd,
                RchipNo: OC9L00216.rchipNo,
                TAreaCd: OC9L00216.tAreaCd,
                TableNo: OC9L00216.tableNo,
                CustomerInfoArray: customerInfoArray
            }
        }),
        success: function (msg) {
            if (msg == 'OK') {
                OC9L00216._ClosePopup(true);
            } else {
                alert(OC9L00216.errMsg[1]);
                OC9L00216._LoadComplete();
            }
            /* 処理中パネル非表示 */
        },
        error: function (XMLHttpRequest, textStatus, errorThrown) {
            alert(OC9L00216.errMsg[1] + ':' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
            /* 処理中パネル非表示 */
            OC9L00216._LoadComplete();
        }
    });

};

/**
 * 画面イベント処理.
 */
$(function () {

    // 画面読み込み時呈茶実績登録ボタンの有効判定
    OC9L00216._isbtnTeicyaJisseki();

    // 画面読み込み時呈茶指示取消ボタンの有効判定
    OC9L00216._isbtnTeicyaSiji();

    /* 閉じるボタンイベント */
    $("#OC9L00216-btnClose").on('click', function (e) {
        OC9L00216._ClosePopup(false);
        return false;
    });

    /* 呈茶指示取消ボタンイベント */
    $(".OC9L00216-btnCancel").on('click', function (e) {
        OC9L00216.CommitTeicyaCancel();
        return false;
    });

    /* 呈茶実績登録ボタンイベント */
    $(".OC9L00216-btnRegist").on('click', function (e) {
        OC9L00216.CommitTeicyaActual();
        return false;
    });

    /* 横スクロールの左方向 */
    $(".OC9L00216-TableNo-Arrow-Before").on('click', function (e) {
        OC9L00216.onbtnArrowLeft();
        return false;
    });

    /* 横スクロールの右方向 */
    $(".OC9L00216-TableNo-Arrow-Next").on('click', function (e) {
        OC9L00216.onbtnArrowRight();
        return false;
    });

    // テーブルNoの選択
    $("[id*=OC9L00216-TableNo-Data-]").on('click', function () {
        OC9L00216.onbtnTableNo(this);
        return false;
    });

    // selectタグ変更時、実績登録ボタンの有効無効処理
    $('select').change(function () {
        OC9L00216._isbtnTeicyaJisseki();
    });
});

/// <summary>
/// QueryStringを取得する
/// </summary>
function getUrlVars() {
    var vars = [], max = 0, hash = "", array = "";
    var url = window.location.search;

    hash = url.slice(1).split('&');
    max = hash.length;
    for (var i = 0; i < max; i++) {
        array = hash[i].split('=');   //keyと値に分割。
        //vars.push(array[0]);        //末尾にクエリ文字列のkeyを挿入。
        vars[array[0]] = decodeURIComponent(array[1]);    //先ほど確保したkeyに、値を代入。
    }
    return vars;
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
