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
 * NoImageの顔画像パスを設定する
 */
OC9L00216.setNoImagePath = function (path) {
    OC9L00216.noImagePath = path;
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
OC9L00216.teityaInfo = {};              /* 呈茶リスト */
OC9L00216.customerInfo = {};            /* 親画面から取得する顧客ごとの呈茶情報 */
OC9L00216.noImagePath = '';             /* NoImage顔画像パス */

/**
 * 定数
 */
OC9L00216.KB_TSIJI_CANCEL = "0";　　　　/* 呈茶キャンセル       */
OC9L00216.DRINK_NOT_NEED = "00";　　　　/* 呈茶不要のドリンクID */
OC9L00216.KB_THUYO_NONE = "1";          /* 呈茶不要            */
OC9L00216.KB_THUYO_DONE = "0";          /* 呈茶必要            */

/* 
 * メイン処理         
 */
OC9L00216.Load = function () {

    /* パラメータ登録 */
    var query = getUrlVars();
    OC9L00216.kaisyaCd = query.cdkaisya;
    OC9L00216.tenpoCd = query.cdtenpo;

    /* 呈茶リストのセット(Load時にはまだテーブルリストがないため遅延) */
    setTimeout(function () {

        // 顧客ごとの呈茶情報を取得
        OC9L00216.customerInfo = OC9L00216.Get();

        // ドリンクマスタ取得
        OC9L00216.GetTeitya();

    }, 10);

    return false;
};

/*
 * 顧客ごとの呈茶情報を親画面から取得する
 */
OC9L00216.Get = function () {

    /* 親画面から顧客の呈茶情報を取得 */
    var customerInfo = parent.GetCustomerList();

    return customerInfo;
};

/*
 * 呈茶ドリンクマスタ取得
 */
OC9L00216.GetTeitya = function () {
    var t = $.ajax({
        url: OC9L00216.controllerPath + '/GetTeityaMasterInfo?cdkaisya=' + OC9L00216.kaisyaCd + '&cdtenpo=' + OC9L00216.tenpoCd,
        type: 'GET',
        async: false,
        cache: false,
        success: function (data) {
            // 呈茶リストをセット
            OC9L00216.teityaInfo = data;
            // 取得した情報を表示
            OC9L00216.Show(OC9L00216.customerInfo);
        }
    });
};

/*
 * 取得した呈茶情報を基にテーブルを描画
 */
OC9L00216.Show = function (customerInfo) {

    // 顧客データ、呈茶リストが存在しない場合は表示しない
    if (customerInfo === null ||
        customerInfo.KyakuList === null ||
        OC9L00216.teityaInfo === null) {
        return false;
    }

    var tableList = [];

    for (var i = 0; i < customerInfo.KyakuList.length; i++) {
        var tFuyoFlag = true;                   // 呈茶不要判定フラグ
        var isDrink2 = "disabled";              // ドリンク2活性制御
        var eo = i % 2 != 0 ? 'Odd' : 'Even';   // テーブル背景指定

        var kaoPath = OC9L00216.noImagePath;
        // 親画面から情報に顔画像のパスが存在すれば、そちらを表示する
        if (customerInfo.KyakuList[i].KaoPath) {
            kaoPath = customerInfo.KyakuList[i].KaoPath;
        }

        tableList.push('<tr class="OC9L00216-tblRow-' + eo + ' OC9L00216-Table-Row" id="OC9L00216-Tr-' + i + '">');
        tableList.push('    <td class="OC9L00216-tblCell OC9L00216-Table-Column-Left">');
        tableList.push('        <input id="OC9L00216-Table-Image" type="image" src="' + kaoPath + '" onerror=\"this.src = \'' + OC9L00216.noImagePath + '\'" />');
        tableList.push('    </td>');
        tableList.push('    <td class="OC9L00216-tblCell OC9L00216-Table-Column-Right">');
        tableList.push('        ' + customerInfo.KyakuList[i].ZokugaraMj);
        tableList.push('        <select id="OC9L00216-Select-' + i + '" name="drink" TeicyaNone="' + customerInfo.KyakuList[i].TFuyoFlag + '">');
        tableList.push('            <option value="">―</option>');
        for (var j = 0; j < OC9L00216.teityaInfo.length; j++) {
            if ((customerInfo.KyakuList[i].TFuyoFlag === OC9L00216.KB_THUYO_NONE && tFuyoFlag === true) ||
                (customerInfo.KyakuList[i].DrinkCdList[0] === OC9L00216.teityaInfo[j].cdDrink)) {
                tableList.push('            <option value="' + OC9L00216.teityaInfo[j].cdDrink + '" selected="selected" data-retname="' + OC9L00216.escapeHTML(OC9L00216.teityaInfo[j].drinkNameA) + '">' + OC9L00216.escapeHTML(OC9L00216.teityaInfo[j].drinkName) + '</option>');
                tFuyoFlag = false;
            } else {
                tableList.push('            <option value="' + OC9L00216.teityaInfo[j].cdDrink + '" data-retname="' + OC9L00216.escapeHTML(OC9L00216.teityaInfo[j].drinkNameA) + '">' + OC9L00216.escapeHTML(OC9L00216.teityaInfo[j].drinkName) + '</option>');
            }
        }
        tableList.push('        </select>');
        tableList.push('    </td>');
        tableList.push('    <td class="OC9L00216-tblCell OC9L00216-Table-Column-Right">');
        tableList.push('　');
        if (customerInfo.KyakuList[i].DrinkCdList[0] != "" && customerInfo.KyakuList[i].DrinkCdList[0] !== OC9L00216.DRINK_NOT_NEED) {
            isDrink2 = "";
        }
        tableList.push('        <select id="OC9L00216-Select2-' + i + '" name="drink" ' + isDrink2 + ' >');
        tableList.push('            <option value="">―</option>');
        for (var k = 0; k < OC9L00216.teityaInfo.length; k++) {
            // 呈茶リスト2の生成（呈茶不要は表示しない）
            if (OC9L00216.teityaInfo[k].cdDrink !== OC9L00216.DRINK_NOT_NEED) {
                if (customerInfo.KyakuList[i].DrinkCdList[1] === OC9L00216.teityaInfo[k].cdDrink) {
                    tableList.push('            <option value="' + OC9L00216.teityaInfo[k].cdDrink + '" selected="selected" data-retname="' + OC9L00216.escapeHTML(OC9L00216.teityaInfo[k].drinkNameA) + '">' + OC9L00216.escapeHTML(OC9L00216.teityaInfo[k].drinkName) + '</option>');
                } else {
                    tableList.push('            <option value="' + OC9L00216.teityaInfo[k].cdDrink + '" data-retname="' + OC9L00216.escapeHTML(OC9L00216.teityaInfo[k].drinkNameA) + '">' + OC9L00216.escapeHTML(OC9L00216.teityaInfo[k].drinkName) + '</option>');
                }
            }
        }
        tableList.push('        </select>');
        tableList.push('    </td>');
        tableList.push('</tr>');
    }

    // テーブルに追加する
    $('.OC9L00216-Table').append(tableList.join(''));
};

/* 
 * 本画面を閉じる               
 */
OC9L00216._ClosePopup = function (bool) {

    parent.closePopup();
    return false;
};

/**
 * 呈茶実績登録ボタンの有効無効を切り替える処理
 */
OC9L00216._isbtnTeicyaJisseki = function () {

    // 画面読み込み時、飲み物が全て未選択の場合のみ登録ボタンは非活性
    var changeFlag = false;
    var tr = $(".OC9L00216-Table-Row");
    var count = 0;
    $(tr).each(function () {

        /* 呈茶情報取得 */
        var drinkId1 = $("#" + this.id).find('[id*=OC9L00216-Select-] option:selected').val();  // ドリンクID1
        var drinkId2 = $("#" + this.id).find('[id*=OC9L00216-Select2-] option:selected').val(); // ドリンクID2

        /* 画面描画時の呈茶情報取得 */
        var bDrinkId1 = OC9L00216.customerInfo.KyakuList[count].DrinkCdList[0] ? OC9L00216.customerInfo.KyakuList[count].DrinkCdList[0] : "";
        var bDrinkId2 = OC9L00216.customerInfo.KyakuList[count].DrinkCdList[1] ? OC9L00216.customerInfo.KyakuList[count].DrinkCdList[1] : "";

        // 入力情報の更新があれば変更フラグを有効にする
        if (bDrinkId1 !== drinkId1 || bDrinkId2 !== drinkId2) {
            changeFlag = true;
        }

        /* 変更フラグ */
        if (changeFlag == true) {
            $(".OC9L00216-btnRegist").prop('disabled', false).removeClass('OC9L00216-btnDisable').addClass('OC9L00216-btnShadow');
            return false;
        } else {
            $(".OC9L00216-btnRegist").prop('disabled', true).removeClass('OC9L00216-btnShadow').addClass('OC9L00216-btnDisable');
        }
        count += 1;
    });
};

/**
 * 呈茶リスト2の活性制御
 */
OC9L00216._isSelectBoxEnabled = function () {

    // 画面読み込み時、飲み物が全て未選択の場合のみ登録ボタンは非活性
    var tr = $(".OC9L00216-Table-Row");
    var count = 0;
    $(tr).each(function () {

        /* 呈茶情報取得 */
        var drinkId1 = $("#" + this.id).find('[id*=OC9L00216-Select-] option:selected').val();  // ドリンクID1

        // 呈茶リスト1が未選択、または呈茶不要が選択された場合、呈茶リスト2を未選択かつ非活性とする
        if (drinkId1 !== "" && drinkId1 !== OC9L00216.DRINK_NOT_NEED) {
            $("#OC9L00216-Select2-" + count).prop('disabled', false);
        } else {
            $("#OC9L00216-Select2-" + count).prop('disabled', true).val('');
        }
        count += 1;
    });

};

/*
 * 呈茶実績登録
 */
OC9L00216.CommitTeicyaActual = function () {

    var tr = $(".OC9L00216-Table-Row");
    var count = 0;
    $(tr).each(function () {
        var id = this.id.replace("OC9L00216-Tr-", "");

        /* 呈茶情報取得 */
        var drinkId1   = $("#" + this.id).find('[id*=OC9L00216-Select-] option:selected').val();                     // ドリンクID1
        var drinkName1 = $("#" + this.id).find('[id*=OC9L00216-Select-] option:selected').data("retname");           // ドリンク名1
        var drinkId2   = $("#" + this.id).find('[id*=OC9L00216-Select2-] option:selected').val();                    // ドリンクID2
        var drinkName2 = $("#" + this.id).find('[id*=OC9L00216-Select2-] option:selected').data("retname");          // ドリンク名2
        var huyoKbn    = (drinkId1 == OC9L00216.DRINK_NOT_NEED ? OC9L00216.KB_THUYO_NONE : OC9L00216.KB_THUYO_DONE); // 呈茶不要区分

        OC9L00216.customerInfo.KyakuList[count].DrinkCdList[0]   = drinkId1;     // ドリンクID1
        OC9L00216.customerInfo.KyakuList[count].DrinkNameList[0] = drinkName1;   // ドリンク名1
        OC9L00216.customerInfo.KyakuList[count].DrinkCdList[1]   = drinkId2;     // ドリンクID2
        OC9L00216.customerInfo.KyakuList[count].DrinkNameList[1] = drinkName2;   // ドリンク名2
        OC9L00216.customerInfo.KyakuList[count].TFuyoFlag        = huyoKbn;           // 呈茶不要区分

        count += 1;
    })

    /* 親画面へ顧客の呈茶情報を提供 */
    parent.SetCustomerList(OC9L00216.customerInfo);

};


/**
 * htmlエスケープ
 */
OC9L00216.escapeHTML = function (val) {
    return $('<div>').text(val).html();
}

/**
 * 画面イベント処理.
 */
$(function () {

    /* キャンセルボタンイベント */
    $("#OC9L00216-Cancel").on('click', function (e) {
        OC9L00216._ClosePopup(false);
        return false;
    });

    /* 呈茶実績登録ボタンイベント */
    $("#OC9L00216-Regist").on('click', function (e) {
        OC9L00216.CommitTeicyaActual();
        OC9L00216._ClosePopup(false);
        return false;
    });

    // 動的に生成されたドリンクリスト変更時、実績登録ボタンの有効無効処理と呈茶リスト2の活性制御
    $(document).on('change', '[id*=OC9L00216-Select]', function () {
        OC9L00216._isbtnTeicyaJisseki();
        OC9L00216._isSelectBoxEnabled();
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
        vars[array[0]] = decodeURIComponent(array[1]);    //先ほど確保したkeyに、値を代入。
    }
    return vars;
}