SC9L09813 = function () {
};

/**
 * CONST定義
 */
SC9L09813.CONST = {

    // 処理結果コード
    RESULT_CODE: {
        SUCCESS: "0",
        EXCLUSIVE_ERROR: "9998",
        SYSYEM_ERROR: "9999"
    },

    // 最大登録件数
    MAX_LENGTH: 100,

    // 店内エリア名(PC) の最大バイト数
    MAX_TANAME_BYTES: 40,

    // 店内エリア名(AW) の最大バイト数
    MAX_TANAMEA_BYTES: 12,

    // 店内エリア名カナ(読み上げ文言) の最大バイト数
    MAX_KN_TANAME_BYTES: 80,

    // 店内エリア区分
    KB_AREA: [
        { VALUE: "01", CAPTION: "店内エリア", CAN_EDIT: true },
        { VALUE: "02", CAPTION: "来店(AW表示有)", CAN_EDIT: false },
        { VALUE: "03", CAPTION: "外出中", CAN_EDIT: false },
      /*{ VALUE: "04", CAPTION: "商談", CAN_EDIT: false }, 使ってない */
        { VALUE: "05", CAPTION: "来店(AW表示無)", CAN_EDIT: false },
        { VALUE: "06", CAPTION: "受付カウンタ", CAN_EDIT: false },
    ],

    // フロア区分(通常フロア)
    KB_FLOOR_NORMAL : "01",

    // 移動先エリア設定フラグ(OFF)
    FLG_DESTINATION_AREA_OFF : "0",

    // 受付アンドン表示順
    NO_RANDON: [
        "", "1", "2", "3", "4"
    ],
    // 順番(表示順・受付行先表示順に利用)
    NO_ORDER: [
         "0",  "1",  "2",  "3",  "4",  "5",  "6",  "7",  "8",  "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
        "20", "21", "22", "23", "24", "25", "26", "27", "28", "29", "30", "31", "32", "33", "34", "35", "36", "37", "38", "39",
        "40", "41", "42", "43", "44", "45", "46", "47", "48", "49", "50", "51", "52", "53", "54", "55", "56", "57", "58", "59",
        "60", "61", "62", "63", "64", "65", "66", "67", "68", "69", "70", "71", "72", "73", "74", "75", "76", "77", "78", "79",
        "80", "81", "82", "83", "84", "85", "86", "87", "88", "89", "90", "91", "92", "93", "94", "95", "96", "97", "98", "99"
    ],
    // 残席表示区分
    KB_DISPCAPA: [
        { VALUE: "0", CAPTION: "分割なし" },
        { VALUE: "1", CAPTION: "分割あり" },
        { VALUE: "2", CAPTION: "分割+席数あり" }
    ],
    // 呈茶アラート
    KB_TEICYAALERT: [
        { VALUE: "0", CAPTION: "なし" },
        { VALUE: "1", CAPTION: "あり" }
    ],
    // 呈茶エリア名
    MJ_TEICYAAREA: [
        "0", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
        "A1", "B1", "C1", "D1", "E1", "F1", "G1", "H1", "I1", "J1", "K1", "L1", "M1", "N1", "O1", "P1", "Q1", "R1", "S1", "T1", "U1", "V1", "W1", "X1", "Y1", "Z1",
        "A2", "B2", "C2", "D2", "E2", "F2", "G2", "H2", "I2", "J2", "K2", "L2", "M2", "N2", "O2", "P2", "Q2", "R2", "S2", "T2", "U2", "V2", "W2", "X2", "Y2", "Z2",
        "A3", "B3", "C3", "D3", "E3", "F3", "G3", "H3", "I3", "J3", "K3", "L3", "M3", "N3", "O3", "P3", "Q3", "R3", "S3", "T3", "U3"
    ]
};

/**
 * MESSAGE定義
 */
SC9L09813.MESSAGE = {
    MSG09813001: "マスタデータ登録可能なレコードは" + SC9L09813.CONST.MAX_LENGTH + "件までです。",
    MSG09813002: "マスタデータ登録に失敗しました。システム管理会社にお問い合せ下さい。",
    MSG09813003: "マスタデータ取得に失敗しました。システム管理会社にお問い合せ下さい。",
    MSG09813004: "他の画面にてマスタデータが更新されました。再度やり直してください。",
    MSG09813005: "表示名(PC)が未入力です。",
    MSG09813006: "表示名(AW)が未入力です。",
    MSG09813007: "受付アンドン表示順が重複しています。",
    MSG09813008: "読み上げ文言は全角カナで入力してください。",
};

/**
 * ACTION定義
 */
SC9L09813.ACTIONS = {
    LOAD: "",
    COMMIT: ""
};

/**
 * 対象データの会社コード
 */
SC9L09813.cdKaisya = "";

/**
 * 対象データの店舗コード
 */
SC9L09813.cdTenpo = "";

/**
 * メニュー画面のURL
 */
SC9L09813.backUrl = "";

/**
 * 排他制御用のエリア最終更新日時
 */
SC9L09813.areaLastUpdate = "";

/**
 * フロア定義情報
 */
SC9L09813.floorsDef = [];

/**
 * 表示順の自動採番フラグ
 */
SC9L09813.autoNumberingFlg = false;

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
})(SC9L09813);

/**
 * 初期表示
 */
SC9L09813.init = function () {
    SC9L09813.showLoading();

    var action = function () {
        SC9L09813.tryAjax({
            type: 'POST',
            url: SC9L09813.ACTIONS.LOAD,
            data: null,
            success: function (data) {
                if (data.ResultCode == SC9L09813.CONST.RESULT_CODE.SUCCESS) {
                    // 排他制御用にエリア最終更新日時を取得
                    SC9L09813.areaLastUpdate = data.LastUpdate;
                    // フロア定数の作成
                    SC9L09813.createFloorsDef(data);
                    // 表示順の自動採番フラグの設定
                    SC9L09813.setAutoNumberingFlg(data);
                    // エリア追加行の作成
                    SC9L09813.createAdditionalRow();
                    // エリアリストの作成
                    SC9L09813.createList(data);
                } else {
                    alert(SC9L09813.MESSAGE.MSG09813003);
                }
            },
            error: function (data) {
                alert(SC9L09813.MESSAGE.MSG09813003);
            }
        },
        SC9L09813.hideLoading);
    };

    var error = SC9L09813.hideLoading;

    SC9L09813.tryAction.call(this, action, error);
};

/**
 * フロアの定数を作成
 * @param {object}
 */
SC9L09813.createFloorsDef = function (data) {
    if (data.Floors != null) {
        SC9L09813.floorsDef = [];
        $.each(data.Floors, function (index, value) {
            var floor = {};
            floor.cdTFloor = value.cdTFloor;
            floor.kbTFloor = value.kbTFloor;
            floor.mjTFloor = value.mjTFloora;
            SC9L09813.floorsDef.push(floor);
        });
    }
};

/**
 * 表示順の自動採番フラグの設定
 * @param {object}
 */
SC9L09813.setAutoNumberingFlg = function (data) {
    // 表示順を配列として抽出
    var nuDispordrList = [];
    $.each(data.Areas, function (idx, val) {
        nuDispordrList.push(val.nuDispordr);
    });

    // 重複のみを取得
    var duplicatedList = nuDispordrList.filter(function (x, i, self) {
        return self.indexOf(x) !== self.lastIndexOf(x);
    });

    if (0 < duplicatedList.length) {
        // 重複がある場合は表示順の自動採番しない
        SC9L09813.autoNumberingFlg = false;
    } else {
        SC9L09813.autoNumberingFlg = true;
    }
};


/**
 * エリア追加行の作成
 */
SC9L09813.createAdditionalRow = function () {

    // 再度呼び出されるケースもあるため該当要素をはじめに削除する
    $("div.SC9L09813-list-add-area").remove();

    var canEdit = true;
    var isAddtionalRow = true;
    var row = $("<div class='SC9L09813-list-add-area'>");

    // 削除チェックボックス・エリアID・受付行先表示順
    var checkDelete = SC9L09813.createCheckDelete(canEdit, isAddtionalRow);
    var cdTArea = $("<input name='cdTArea' type='hidden' value=''>");
    var noRecpdest = $("<input name='noRecpdest' type='hidden' value=''>");
    row.append($("<div class='SC9L09813-list-delete SC9L09813-list-add-text'>").append(checkDelete).append(cdTArea).append(noRecpdest));

    // エリア区分
    var tarea = SC9L09813.getKbTAreaConf("", canEdit);
    row.append($("<div class='SC9L09813-list-cd-tarea SC9L09813-list-add-text'>")
        .append("<label>" + tarea.CAPTION + "</label>")
        .append("<input class='SC9L09813-list-add-cd-tarea' name='kbTArea' type='hidden' value='" + tarea.VALUE + "'>"));

    // 表示名(PC)
    row.append($("<div class='SC9L09813-list-mj-taname SC9L09813-list-add-text'>")
        .append("<input class='SC9L09813-list-add-mj-taname SC9L09813-text' name='mjTaname' type='text' placeholder='新規追加' maxlength='" + SC9L09813.CONST.MAX_TANAME_BYTES + "'>"));
    row.find("input[name=mjTaname]").on("change", function () {
        SC9L09813.checkInputTAname(this);
    });

    // 表示名(AW)
    row.append($("<div class='SC9L09813-list-mj-tanamea SC9L09813-list-add-text'>")
        .append("<input class='SC9L09813-list-add-mj-tanamea SC9L09813-text' name='mjTanamea' type='text' placeholder='新規追加' maxlength='" + SC9L09813.CONST.MAX_TANAMEA_BYTES + "'>"));
    row.find("input[name=mjTanamea]").on("change", function () {
        SC9L09813.checkInputTAnamea(this);
    });

    // フロア
    var selCdTFloor = SC9L09813.createSelectCdTFloor("", canEdit, isAddtionalRow);
    row.append($("<div class='SC9L09813-list-cd-tfloor SC9L09813-list-add-text'>").append(selCdTFloor));

    // 読み上げ文言（カナ）
    // ※入力自体はなんでも可能とし、追加ボタン/登録ボタン押下時に全角カナチェックを行う
    row.append($("<div class='SC9L09813-list-kn-taname SC9L09813-list-add-text'>")
        .append("<input class='SC9L09813-list-add-kn-taname SC9L09813-text' name='knTaname' type='text' placeholder='新規追加' maxlength='" + SC9L09813.CONST.MAX_KN_TANAME_BYTES + "'>"));
    row.find("input[name=knTaname]").on("change", function () {
        SC9L09813.checkInputKnTAname(this);
    });

    // 表示順
    var selNuDisporder = SC9L09813.createSelectNuDispordr("");
    row.append($("<div class='SC9L09813-list-nu-dispordr SC9L09813-list-add-text'>").append(selNuDisporder));

    // 受付アンドン表示順
    var selNoRandon = SC9L09813.createSelectNoRandon("", canEdit);
    row.append($("<div class='SC9L09813-list-no-randon SC9L09813-list-add-text'>").append(selNoRandon));

    // 残数表示区分
    var selKbDispcapa = SC9L09813.createSelectKbDispcapa("", canEdit);
    row.append($("<div class='SC9L09813-list-kb-dispcapa SC9L09813-list-add-text'>").append(selKbDispcapa));

    // 呈茶アラート
    var selKbTeicyaalert = SC9L09813.createSelectKbTeicyaalert("");
    row.append($("<div class='SC9L09813-list-kb-teicyaalert SC9L09813-list-add-text'>").append(selKbTeicyaalert));

    // 呈茶同一エリア区分
    var selKbTeichaArea = SC9L09813.createSelectKbTeichaArea("");
    row.append($("<div class='SC9L09813-list-kb-teicyaarea SC9L09813-list-add-text'>").append(selKbTeichaArea));

    // 追加ボタン
    row.append($("<div class='SC9L09813-list-addbtn SC9L09813-list-add-text'><input class='SC9L09813-addbtn SC9L09813-list-add-addbtn' id='SC9L09813-add-row-btn' type='button' value='＋'></div>"));
    $("div.SC9L09813-list-add").append(row);

    // 追加(＋)ボタン押下時
    $("#SC9L09813-add-row-btn").on("click", function () {
        SC9L09813.addRowToList();
    });
};

/**
 * エリアリストの作成
 */
SC9L09813.createList = function (data) {

    if (data.Areas != null) {

        // 繰り返し呼び出されるため該当要素をはじめに削除する。
        $("div.SC9L09813-list-row").remove();

        $.each(data.Areas, function (index, value) {

            var canEdit = SC9L09813.getCanEdit(value.kbTArea, value.flgDstnArea);
            var isAddtionalRow = false;
            var row = $("<div class='SC9L09813-list-row'>");

            // 削除チェックボックス・エリアID・受付行先表示順
            var checkDelete = SC9L09813.createCheckDelete(canEdit, isAddtionalRow);
            var cdTArea = $("<input name='cdTArea' type='hidden' value='" + value.cdTArea + "'>");
            var noRecpdest = $("<input name='noRecpdest' type='hidden' value='" +  value.noRecpdest + "'>");
            row.append($("<div class='SC9L09813-list-delete SC9L09813-list-add-text'>").append(checkDelete).append(cdTArea).append(noRecpdest));

            // エリア区分
            var tarea = SC9L09813.getKbTAreaConf(value.kbTArea, canEdit);
            row.append($("<div class='SC9L09813-list-cd-tarea SC9L09813-list-add-text'>")
                .append("<label>" + tarea.CAPTION + "</label>")
                .append("<input class='SC9L09813-list-add-cd-tarea' name='kbTArea' type='hidden' value='" + tarea.VALUE + "'>"));

            // 表示名(PC)
            row.append($("<div class='SC9L09813-list-mj-taname SC9L09813-list-add-text'><input class='SC9L09813-list-add-mj-taname SC9L09813-text' name='mjTaname' maxlength='" + SC9L09813.CONST.MAX_TANAME_BYTES + "' type='text' value='" + value.mjTaname + "'></div>"));
            row.find("input[name=mjTaname]").on("change", function () {
                SC9L09813.checkInputTAname(this);
            });

            // 表示名(AW)
            row.append($("<div class='SC9L09813-list-mj-tanamea SC9L09813-list-add-text'><input class='SC9L09813-list-add-mj-tanamea SC9L09813-text' name='mjTanamea' maxlength='" + SC9L09813.CONST.MAX_TANAMEA_BYTES + "' type='text' value='" + value.mjTanamea + "'></div>"));
            row.find("input[name=mjTanamea]").on("change", function () {
                SC9L09813.checkInputTAnamea(this);
            });

            // フロア
            var selCdTFloor = SC9L09813.createSelectCdTFloor(value.cdTFloor, canEdit, isAddtionalRow);
            row.append($("<div class='SC9L09813-list-cd-tfloor SC9L09813-list-add-text'>").append(selCdTFloor));

            // 読み上げ文言（カナ）
            // ※入力自体はなんでも可能とし、追加ボタン/登録ボタン押下時に全角カナチェックを行う
            var knTanameVal = (value.knTaname == null) ? "" : value.knTaname;
            row.append($("<div class='SC9L09813-list-kn-taname SC9L09813-list-add-text'><input class='SC9L09813-list-add-kn-taname SC9L09813-text' name='knTaname' maxlength='" + SC9L09813.CONST.MAX_KN_TANAME_BYTES + "' type='text' value='" + SC9L09813.escapeAttr(knTanameVal) + "'></div>"));
            row.find("input[name=knTaname]").on("change", function () {
                SC9L09813.checkInputKnTAname(this);
            });

            // 表示順
            var selNuDisporder = SC9L09813.createSelectNuDispordr(value.nuDispordr);
            row.append($("<div class='SC9L09813-list-nu-dispordr SC9L09813-list-add-text'>").append(selNuDisporder));

            // 受付アンドン表示順
            var selNoRandon = SC9L09813.createSelectNoRandon(value.noRandon, canEdit);
            row.append($("<div class='SC9L09813-list-no-randon SC9L09813-list-add-text'>").append(selNoRandon));

            // 残数表示区分
            var selKbDispcapa = SC9L09813.createSelectKbDispcapa(value.kbDispcapa, canEdit);
            row.append($("<div class='SC9L09813-list-kb-dispcapa SC9L09813-list-add-text'>").append(selKbDispcapa));

            // 呈茶アラート
            var selKbTeicyaalert = SC9L09813.createSelectKbTeicyaalert(value.kbTeicyaalert);
            row.append($("<div class='SC9L09813-list-kb-teicyaalert SC9L09813-list-add-text'>").append(selKbTeicyaalert));

            // 呈茶同一エリア区分
            var selKbTeichaArea = SC9L09813.createSelectKbTeichaArea(value.kbTeicyaarea);
            row.append($("<div class='SC9L09813-list-kb-teicyaarea SC9L09813-list-add-text'>").append(selKbTeichaArea));

            // 削除ボタン(列のみ)
            row.append($("<div class='SC9L09813-list-kb-addbtn SC9L09813-list-add-text'>"));

            $("div.SC9L09813-list-body").append(row);
        });

        // 表示順の自動採番フラグの設定がオンの場合
        if (SC9L09813.autoNumberingFlg) {
            // 表示順変更時のイベントハンドラーのセット
            SC9L09813.setNuDispordrEvntHndlr();
        }
    }
};

/**
 * 表示順変更時のイベントハンドラーのセット
 */
SC9L09813.setNuDispordrEvntHndlr = function () {

    // 繰り返し呼び出されるため、はじめにイベントハンドラーを削除
    $("div.SC9L09813-list-body select[name=nuDispordr]").off("focus");
    $("div.SC9L09813-list-body select[name=nuDispordr]").off("change");

    var prevNuDispordr;
    $("div.SC9L09813-list-body select[name=nuDispordr]").on("focus", function () {
        // 表示順のフォーカス時
        prevNuDispordr = Number($(this).val());
    }).change(function () {
        // 表示順の変更時
        var crntNuDispordr = Number($(this).val());

        var hitFlg = false;
        $("div.SC9L09813-list-body select[name=nuDispordr]").not($(this)).each(function (idx, val) {
            if (crntNuDispordr == $(val).val()) {
                hitFlg = true;
                return false;
            }
        });

        // 変更後の表示順が重複する場合
        if (hitFlg) {
            if (prevNuDispordr < crntNuDispordr) {
                // 3 > 5 = 対象は 4, 5 → 3, 4 にする。
                for (var i = prevNuDispordr + 1; i <= crntNuDispordr; i++) {
                    var newValue = String(i - 1);
                    $("div.SC9L09813-list-body select[name=nuDispordr]").not($(this)).find("option[value=" + i + "]:selected").parent().val(newValue);
                }
            } else {
                // 3 > 1 = 対象は 1, 2 → 2, 3 にする。
                for (var i = prevNuDispordr - 1; crntNuDispordr <= i; i--) {
                    var newValue = String(i + 1);
                    $("div.SC9L09813-list-body select[name=nuDispordr]").not($(this)).find("option[value=" + i + "]:selected").parent().val(newValue);
                }
            }
        }
        // 変更前の表示順を正しく取得するため、表示順の変更後はフォーカスを外す
        $(this).blur();
    });
}


/**
 * エリア追加行の入力チェック
 */
SC9L09813.validateAdditionalRowData = function () {

    var src = $("div.SC9L09813-list-add-area");

    // 表示名(PC)
    var mjTaname = src.find("input[name=mjTaname]").val();
    if (mjTaname == "") {
        alert(SC9L09813.MESSAGE.MSG09813005);
        return false;
    }

    // 表示名(AW)
    var mjTanamea = src.find("input[name=mjTanamea]").val();
    if (mjTanamea == "") {
        alert(SC9L09813.MESSAGE.MSG09813006);
        return false;
    }

    // 読み上げ文言（カナ）：全角カナチェック
    var knTaname = src.find("input[name=knTaname]").val();
    if (!SC9L09813.isValidKana(knTaname)) {
        alert(SC9L09813.MESSAGE.MSG09813008);
        return false;
    }

    // 受付アンドン表示順
    var result = true;
    var noRandon = src.find("select[name=noRandon]").val();
    if (noRandon != "") {
        $("div.SC9L09813-list-row div select[name=noRandon]").each(function () {
            var crntNoRandon = Number($(this).val());

            // 未選択の場合は次の繰り返しへ
            if (crntNoRandon == "") {
                return true;
            }
            if (noRandon == crntNoRandon) {
                alert(SC9L09813.MESSAGE.MSG09813007);
                result = false;
                return false;
            }
        });
    }

    return result;
}

/**
 * 引数の文字列を最大入力可能文字列として整形する
 * @param {string}
 * @param {number}
 */
SC9L09813.getMaxBytesString = function (str, maxLength) {
    var resultLen = 0;
    var len = 0;

    // 文字列を配列に変換
    var strAry = str.split("");

    for (i = 0; i < strAry.length; i++, resultLen++) {
        if (str[i].match(/[ｦ-ﾟ]+/)) {
            // 半角カタカナ(0xA6-0xDF)
            len++;
        } else {
            var esc = escape(str[i]);
            if (esc.match(/^\%u/)) {
                // 全角
                len += 2;
            } else {
                // 半角英数
                len++;
            }
        }

        if (maxLength == len) {
            // 添字は 0 始まりのため + 1
            resultLen += 1;
            break;
        } else if (maxLength < len) {
            // 添字は 0 始まりのため + 1
            resultLen += 1;
            // バイト数オーバーのため 1 文字削る
            resultLen -= 1;
            break;
        }
    }

    return str.substr(0, resultLen);
};


/**
 * エリア名(PC)入力時の文字バイト数チェック
 * @param {Object}
 */
SC9L09813.checkInputTAname = function (areaNameObj) {
    var str = SC9L09813.getMaxBytesString($(areaNameObj).val(), SC9L09813.CONST.MAX_TANAME_BYTES);

    // 元の文字列とバイト数チェック後の文字列が違う場合に入れ替える
    if (str != $(areaNameObj).val()) {
        $(areaNameObj).val(str);
    }
};

/**
 * エリア名(AW)入力時の文字バイト数チェック
 * @param {Object}
 */
SC9L09813.checkInputTAnamea = function (areaNameObj) {
    var str = SC9L09813.getMaxBytesString($(areaNameObj).val(), SC9L09813.CONST.MAX_TANAMEA_BYTES);

    // 元の文字列とバイト数チェック後の文字列が違う場合に入れ替える
    if (str != $(areaNameObj).val()) {
        $(areaNameObj).val(str);
    }
};

/**
 * エリア名カナ(読み上げ文言)入力時の文字バイト数チェック
 * @param {Object}
 */
SC9L09813.checkInputKnTAname = function (areaNameObj) {
    var str = SC9L09813.getMaxBytesString($(areaNameObj).val(), SC9L09813.CONST.MAX_KN_TANAME_BYTES);

    // 元の文字列とバイト数チェック後の文字列が違う場合に入れ替える
    if (str != $(areaNameObj).val()) {
        $(areaNameObj).val(str);
    }
};

/**
 * 値が全角カナで構成されているかチェックする
 * 許可：全角カタカナ（ァ-ヶ・ヴ）、長音符（ー）、中黒（・）、濁点・半濁点、全角スペース
 * 空文字は許可（任意項目のため）
 * @param {string} val
 * @returns {boolean} true:全角カナのみ（または空）、false:カナ以外を含む
 */
SC9L09813.isValidKana = function (val) {
    if (val == null || val === "") {
        return true;
    }
    return /^[ァ-ヶー・゛゜　]+$/.test(val);
};

/**
 * HTML属性値用エスケープ（ダブルクォート/アンパサンド/小なり/大なりを除去）
 */
SC9L09813.escapeAttr = function (val) {
    if (val == null) {
        return "";
    }
    return String(val)
        .replace(/&/g, "&amp;")
        .replace(/"/g, "&quot;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;");
};

/**
 * エリアリストに追加行のデータを加える
 */
SC9L09813.addRowToList = function () {

    // エリアリストの行数のチェック
    if (SC9L09813.CONST.MAX_LENGTH <= $("div.SC9L09813-list-row").length) {
        alert(SC9L09813.MESSAGE.MSG09813001);
        return;
    }

    // 入力チェック
    if (!SC9L09813.validateAdditionalRowData()) {
        return;
    }

    var canEdit = true;
    var isAddtionalRow = false;
    var src = $("div.SC9L09813-list-add-area");
    var row = $("<div class='SC9L09813-list-row'>");

    // 削除チェックボックス・エリアID・受付行先表示順
    var checkDelete = SC9L09813.createCheckDelete(canEdit, isAddtionalRow);
    var cdTArea = src.find("input[name=cdTArea]").val();
    var noRecpdest = src.find("input[name=noRecpdest]").val();
    row.append($("<div class='SC9L09813-list-delete SC9L09813-list-add-text'>").append(checkDelete).append(cdTArea).append(noRecpdest));

    // エリア区分
    var kbTArea = src.find("input[name=kbTArea]").val();
    var tarea = SC9L09813.getKbTAreaConf(kbTArea, canEdit);
    row.append($("<div class='SC9L09813-list-cd-tarea SC9L09813-list-add-text'>")
        .append("<label>" + tarea.CAPTION + "</label>")
        .append("<input class='SC9L09813-list-add-cd-tarea' name='kbTArea' type='hidden' value='" + tarea.VALUE + "'>"));

    // 表示名(PC)
    var mjTaname = src.find("input[name=mjTaname]").val();
    row.append($("<div class='SC9L09813-list-mj-taname SC9L09813-list-add-text'><input class='SC9L09813-list-add-mj-taname SC9L09813-text' name='mjTaname' type='text' maxlength='" + SC9L09813.CONST.MAX_TANAME_BYTES + "' value='" + mjTaname + "'></div>"));

    row.find("input[name=mjTaname]").on("change", function () {
        SC9L09813.checkInputTAname(this);
    });

    // 表示名(AW)
    var mjTanamea = src.find("input[name=mjTanamea]").val();
    row.append($("<div class='SC9L09813-list-mj-tanamea SC9L09813-list-add-text'><input class='SC9L09813-list-add-mj-tanamea SC9L09813-text' name='mjTanamea' type='text' maxlength='" + SC9L09813.CONST.MAX_TANAMEA_BYTES + "' value='" + mjTanamea + "'></div>"));
    row.find("input[name=mjTanamea]").on("change", function () {
        SC9L09813.checkInputTAnamea(this);
    });

    // フロア
    var cdTFloor = src.find("select[name=cdTFloor]").val();
    var selCdTFloor = SC9L09813.createSelectCdTFloor(cdTFloor, canEdit, isAddtionalRow);
    row.append($("<div class='SC9L09813-list-cd-tfloor SC9L09813-list-add-text'>").append(selCdTFloor));

    // 読み上げ文言（カナ）
    // ※入力自体はなんでも可能とし、追加ボタン/登録ボタン押下時に全角カナチェックを行う
    var knTaname = src.find("input[name=knTaname]").val();
    row.append($("<div class='SC9L09813-list-kn-taname SC9L09813-list-add-text'><input class='SC9L09813-list-add-kn-taname SC9L09813-text' name='knTaname' type='text' maxlength='" + SC9L09813.CONST.MAX_KN_TANAME_BYTES + "' value='" + SC9L09813.escapeAttr(knTaname) + "'></div>"));
    row.find("input[name=knTaname]").on("change", function () {
        SC9L09813.checkInputKnTAname(this);
    });

    // 表示順
    var nuDispordr = src.find("select[name=nuDispordr]").val();
    var selNuDisporder = SC9L09813.createSelectNuDispordr(nuDispordr);
    row.append($("<div class='SC9L09813-list-nu-dispordr SC9L09813-list-add-text'>").append(selNuDisporder));

    // 受付アンドン表示順
    var noRandon = src.find("select[name=noRandon]").val();
    var selNoRandon = SC9L09813.createSelectNoRandon(noRandon, canEdit);
    row.append($("<div class='SC9L09813-list-no-randon SC9L09813-list-add-text'>").append(selNoRandon));

    // 残数表示区分
    var kbDispcapa = src.find("select[name=kbDispcapa]").val();
    var selKbDispcapa = SC9L09813.createSelectKbDispcapa(kbDispcapa, canEdit);
    row.append($("<div class='SC9L09813-list-kb-dispcapa SC9L09813-list-add-text'>").append(selKbDispcapa));

    // 呈茶アラート
    var kbTeicyaalert = src.find("select[name=kbTeicyaalert]").val();
    var selKbTeicyaalert = SC9L09813.createSelectKbTeicyaalert(kbTeicyaalert);
    row.append($("<div class='SC9L09813-list-kb-teicyaalert SC9L09813-list-add-text'>").append(selKbTeicyaalert));

    // 呈茶同一エリア区分
    var kbTeicyaarea = src.find("select[name=kbTeicyaarea]").val();
    var selKbTeichaArea = SC9L09813.createSelectKbTeichaArea(kbTeicyaarea);
    row.append($("<div class='SC9L09813-list-kb-teicyaarea SC9L09813-list-add-text'>").append(selKbTeichaArea));

    // 削除ボタン(列のみ)
    row.append($("<div class='SC9L09813-list-kb-addbtn SC9L09813-list-add-text'>"));


    // 表示順の自動採番フラグの設定がオンの場合
    if (SC9L09813.autoNumberingFlg) {

        // 追加行の表示順を取得
        var nuDispordrNum = Number(nuDispordr);

        // 追加行の表示順が抜け番かチェック
        var missNumFlg = true;
        $("div.SC9L09813-list-row div select[name=nuDispordr]").each(function (idx, val) {
            if (nuDispordrNum == Number($(val).val())) {
                missNumFlg = false;
                return false;
            }
        });

        if (missNumFlg == true) {
            // 抜け番の場合は何もしない
        } else {
            // 抜け番でない場合は、既存行の表示順をずらす

            // 表示順変更対象の表示順を配列として抽出
            var nuDispordrList = [];
            $("div.SC9L09813-list-row div select[name=nuDispordr]").each(function () {
                var crntNuDispordrNum = Number($(this).val());
                if (nuDispordrNum <= crntNuDispordrNum) {
                    nuDispordrList.push(crntNuDispordrNum);
                }
            });

            // 表示順変更対象の表示順配列を数値順に昇順にソート
            nuDispordrList.sort(function (a,  b) {
                return (a < b ? -1 : 1);
            });

            // 表示順変更対象の表示順配列から対象の targetSelectList を取得する
            var targetSelectList = [];
            $.each(nuDispordrList, function (i, val) {
                // val が表示順として設定されている要素を取得する
                var targetSelect = $("div.SC9L09813-list-body select[name=nuDispordr]").find("option[value=" + val + "]:selected").parent();
                targetSelectList.push(targetSelect);
            });

            // 表示順をずらす
            $.each(targetSelectList, function (i, val) {
                // 現在行の表示順を取得
                var crntNuDispordrNum = Number($(this).val());
                // インクリメント表示順を取得(現在行 + 1)
                var incrmntNuDispordrNum = crntNuDispordrNum + 1;
                // インクリメント表示順の行が既にあるかどうかチェックする
                var hitFlg = false;
                $("div.SC9L09813-list-row div select[name=nuDispordr]").each(function (idx, val) {
                    if (incrmntNuDispordrNum == Number($(val).val())) {
                        hitFlg = true;
                        return false;
                    }
                });
                // 現在行の表示順にインクリメント表示順を代入する
                $(this).val(incrmntNuDispordrNum);
                // ずらす対象が抜け番だった場合は、以降をずらす必要がないため、繰り返しを抜ける
                if (hitFlg == false) {
                    return false;
                }
            });
        }
    }

    $("div.SC9L09813-list-body").append(row);

    // 表示順の自動採番フラグの設定がオンの場合
    if (SC9L09813.autoNumberingFlg) {
        // 表示順変更時のイベントハンドラーのセット
        SC9L09813.setNuDispordrEvntHndlr();
    }

    // 追加行の入力値をクリア
    SC9L09813.clearAddtionalRow();
};

/**
 * エリア追加行の入力欄をリセットする
 */
SC9L09813.clearAddtionalRow = function () {
    $("div.SC9L09813-list-add-area input[type='text']").each(function () {
        $(this).val("");
    });
    $("div.SC9L09813-list-add-area div select").each(function () {
        $(this).find("option:first").prop("selected", true);
    });
};

/**
 * エリア区分定数の取得
 * @param {string}
 * @param {bool}
 */
SC9L09813.getKbTAreaConf = function (kbTArea, canEdit) {
    var result = "";
    if (kbTArea == "" && canEdit) {
        $.each(SC9L09813.CONST.KB_AREA, function (idx, val) {
            if (val.CAN_EDIT) {
                result = val;
                return false;
            }
        });
    } else {
        $.each(SC9L09813.CONST.KB_AREA, function (idx, val) {
            if (val.VALUE == kbTArea) {
                result = val;
                return false;
            }
        });
    }
    return result;
};

/**
 * 特定カラムの編集フラグを取得する
 * @param {string}
 * @param {bool}
 */
SC9L09813.getCanEdit = function (kbTarea, flgDstnArea) {
    result = false;

    // 店内エリア区分ループ
    $.each(SC9L09813.CONST.KB_AREA, function (idx, val) {
        // 編集可能エリアで且つ
        if (kbTarea == val.VALUE) {
            if (val.CAN_EDIT) {
                // 移動先店内エリアでない場合
                if (flgDstnArea == SC9L09813.CONST.FLG_DESTINATION_AREA_OFF) {
                    // 特定カラムの編集を許可
                    result = true;
                }
            }
        }
    });

    return result;
};

/**
 * 削除チェックボックス作成
 * @param {bool}
 * @param {bool}
 */
SC9L09813.createCheckDelete = function (canEdit, isAddtionalRow) {
    var check;
    if (isAddtionalRow) {
        check = $("<label>-</label>");
    } else {
        if (canEdit) {
            check = $("<input class='SC9L09813-list-add-delete' name='kbDelete' type='checkbox'>");
        } else {
            check = $("<label>-</label>");
        }
    }
    return check;
};

/**
 * 表示フロア セレクトボックス作成
 * @param {string}
 * @param {bool}
 * @param {bool}
 */
SC9L09813.createSelectCdTFloor = function (cdTFloor, canEdit,isAdditionalRow) {
    var select = $("<select class='SC9L09813-list-add-cd-tfloor SC9L09813-select'>");

    var KB_NRML_FLR = SC9L09813.CONST.KB_FLOOR_NORMAL;

    select.prop("name", "cdTFloor");
    var isNormalFloorRow = false;
    $.each(SC9L09813.floorsDef, function (idx, val) {
        if (cdTFloor == val.cdTFloor) {

            if (val.kbTFloor == KB_NRML_FLR) {
                isNormalFloorRow = true;
                return false;
            }
        }
    });
    $.each(SC9L09813.floorsDef, function (idx, val) {
        if (val.kbTFloor == KB_NRML_FLR) {
            if (isNormalFloorRow || isAdditionalRow) {
                var option = $("<option>");
                option.val(val.cdTFloor);
                option.text(val.mjTFloor);
                if (cdTFloor == val.cdTFloor) {
                    option.prop("selected", "selected");
                }
                select.append(option);
            }
        } else {
            if (cdTFloor == val.cdTFloor) {
                var option = $("<option>");
                option.val(cdTFloor);
                option.text(val.mjTFloor);
                option.prop("selected", "selected");
                select.append(option);
            }
        }
    });
    if (!canEdit) {
        select.prop("disabled", true);
    }
    return select;
};

/**
 * 受付アンドン表示順 セレクトボックス作成
 * @param {string}
 * @param {bool}
 */
SC9L09813.createSelectNoRandon = function (noRandon, canEdit) {
    var select = $("<select class='SC9L09813-list-add-no-randon SC9L09813-select'>");
    select.prop("name", "noRandon");
    $.each(SC9L09813.CONST.NO_RANDON, function (idx, val) {
        var option = $("<option>");
        option.val(val);
        option.text(val);
        if (val == noRandon) {
            option.prop("selected", "selected");
        }
        select.append(option);
    });
    if (!canEdit) {
        select.prop("disabled", true);
    }
    return select;
};

/**
 * 表示順 セレクトボックス作成
 * @param {string}
 */
SC9L09813.createSelectNuDispordr = function (nuDispordr) {
    var select = $("<select class='SC9L09813-list-add-nu-dispordr SC9L09813-select'>");
    select.prop("name", "nuDispordr");
    $.each(SC9L09813.CONST.NO_ORDER, function (idx, val) {
        var option = $("<option>");
        option.val(val);
        option.text(val);
        if (val == nuDispordr) {
            option.prop("selected", "selected");
        }
        select.append(option);
    });
    return select;
};

/**
 * 残席数表示方法 セレクトボックス作成
 * @param {string}
 * @param {bool}
 */
SC9L09813.createSelectKbDispcapa = function (kbDispcapa, canEdit) {
    var select = $("<select class='SC9L09813-list-add-kb-dispcapa SC9L09813-select'>");
    select.prop("name", "kbDispcapa");
    $.each(SC9L09813.CONST.KB_DISPCAPA, function (idx, val) {
        var option = $("<option>");
        option.val(val.VALUE);
        option.text(val.CAPTION);
        if (val.VALUE == kbDispcapa) {
            option.prop("selected", "selected");
        }
        select.append(option);
    });
    if (!canEdit) {
        select.prop("disabled", true);
    }
    return select;
};

/**
 * 呈茶アラート セレクトボックス作成
 * @param {string}
 */
SC9L09813.createSelectKbTeicyaalert = function (kbTeicyaalert) {
    var select = $("<select class='SC9L09813-list-add-kb-teicyaalert SC9L09813-select'>");
    select.prop("name", "kbTeicyaalert");
    $.each(SC9L09813.CONST.KB_TEICYAALERT, function (idx, val) {
        var option = $("<option>");
        option.val(val.VALUE);
        option.text(val.CAPTION);
        if (val.VALUE == kbTeicyaalert) {
            option.prop("selected", "selected");
        }
        select.append(option);
    });
    return select;
};

/**
 * 呈茶同一エリア区分 セレクトボックス作成
 * @param {string}
 */
SC9L09813.createSelectKbTeichaArea = function (kbTeichaArea) {
    var select = $("<select class='SC9L09813-list-add-kb-teicyaarea SC9L09813-select'>");
    select.prop("name", "kbTeicyaarea");
    $.each(SC9L09813.CONST.MJ_TEICYAAREA, function (idx, val) {
        var option = $("<option>");
        option.val(val);
        option.text(val);
        if (val == kbTeichaArea) {
            option.prop("selected", "selected");
        }
        select.append(option);
    });
    return select;
};

/**
 * キャンセルボタン押下時
 */
SC9L09813.cancel = function () {
    SC9L09813.showLoading();
    window.location.href = SC9L09813.backUrl;
};

/**
 * 登録ボタン押下時
 */
SC9L09813.commit = function () {
    // 入力チェック
    if (!SC9L09813.validateListData()) {
        return;
    }

    var action = function () {
        var data = {};
        data.lastUpdate = SC9L09813.areaLastUpdate;
        data.areas = SC9L09813.getModel();

        SC9L09813.tryAjax({
            type: 'POST',
            url: SC9L09813.ACTIONS.COMMIT,
            data: JSON.stringify(data),
            dataType: 'json',
            contentType: 'application/json',
            success: function (data) {
                if (data.ResultCode == SC9L09813.CONST.RESULT_CODE.SUCCESS) {
                    // 登録完了 > メニュー画面に戻る
                    window.location.href = SC9L09813.backUrl;
                } else if (data.ResultCode == SC9L09813.CONST.RESULT_CODE.EXCLUSIVE_ERROR) {
                    // 排他エラーを通知
                    alert(SC9L09813.MESSAGE.MSG09813004);
                    // エリア情報を再読み込み
                    SC9L09813.init();
                } else {
                    alert(SC9L09813.MESSAGE.MSG09813002);
                }
            },
            error: function (data) {
                alert(SC9L09813.MESSAGE.MSG09813002);
            }
        },
        SC9L09813.hideLoading);
    };

    var error = SC9L09813.hideLoading;
    SC9L09813.tryAction.call(this, action, error);
};

/**
 * 登録時の入力チェック
 */
SC9L09813.validateListData = function () {
    var result = true;

    // 表示名(PC)
    $("div.SC9L09813-list-body input[name=mjTaname]").each(function (idx, val) {
        if ($(this).val() == "") {
            alert(SC9L09813.MESSAGE.MSG09813005);
            result = false;
            return false;
        }
    });
    if (!result) {
        return false;
    }

    // 表示名(AW)
    $("div.SC9L09813-list-body input[name=mjTanamea]").each(function (idx, val) {
        if ($(this).val() == "") {
            alert(SC9L09813.MESSAGE.MSG09813006);
            result = false;
            return false;
        }
    });
    if (!result) {
        return false;
    }

    // 読み上げ文言（カナ）：全角カナチェック
    $("div.SC9L09813-list-body input[name=knTaname]").each(function (idx, val) {
        if (!SC9L09813.isValidKana($(this).val())) {
            alert(SC9L09813.MESSAGE.MSG09813008);
            result = false;
            return false;
        }
    });
    if (!result) {
        return false;
    }

    // 受付アンドン表示順
    var noRandonList = [];
    $("div.SC9L09813-list-body select[name=noRandon]").each(function (idx, val) {
        var crntNoRandon = $(val).val();
        if (crntNoRandon != "") {
            noRandonList.push(crntNoRandon);
        }
    });

    // 重複のみを取得
    var duplicatedList = noRandonList.filter(function (x, i, self) {
        return self.indexOf(x) !== self.lastIndexOf(x);
    });

    // 重複がある場合はエラーとみなす
    if (0 < duplicatedList.length) {
        alert(SC9L09813.MESSAGE.MSG09813007);
        result = false;
        return false;
    }

    return result;
};

/**
 * フォームからモデルを取得する
 */
SC9L09813.getModel = function () {
    var model = new Array();
    var deleteFlg = false;
    $("div.SC9L09813-list-row").each(function (idx, val) {
        var kbDelete = $(val).find("input[name=kbDelete]").prop("checked");

        // 削除にチェックがある場合はリクエストパラメータに含めない
        if (kbDelete) {
            deleteFlg = true;
            return true;
        }

        var m = {};
        m.cdTArea = $(val).find("input[name=cdTArea]").val();
        m.noRecpdest = $(val).find("input[name=noRecpdest]").val();
        m.mjTaname = $(val).find("input[name=mjTaname]").val();
        m.mjTanamea = $(val).find("input[name=mjTanamea]").val();
        m.knTaname = $(val).find("input[name=knTaname]").val();
        m.kbTArea = $(val).find("input[name=kbTArea]").val();
        m.cdTFloor = $(val).find("select[name=cdTFloor]").val();
        m.kbDispcapa = $(val).find("select[name=kbDispcapa]").val();
        m.nuDispordr = $(val).find("select[name=nuDispordr]").val();
        m.noRandon = $(val).find("select[name=noRandon]").val();
        m.kbTeicyaalert = $(val).find("select[name=kbTeicyaalert]").val();
        m.kbTeicyaarea= $(val).find("select[name=kbTeicyaarea]").val();
        model.push(m);
    });

    // 表示順の自動採番フラグの設定がオンの場合
    if (SC9L09813.autoNumberingFlg) {
        // 削除が行われた場合
        if (deleteFlg) {
            // 表示順でソート
            model.sort(function (a, b) {
                return (a.nuDispordr < b.nuDispordr ? -1 : 1);
            });
            // 配列インデックスを表示順として利用(番号を詰める)
            model.forEach(function (val, idx) {
                val.nuDispordr = String(idx);
            });
        }
    }
    return model;
};

/**
 * Loading表示
 */
SC9L09813.showLoading = function () {
    $("#SC9L09813-Loading").show();
};

/**
 * Loading非表示
 */
SC9L09813.hideLoading = function () {
    $("#SC9L09813-Loading").hide();
};

$(function () {
    // 初期表示処理
    SC9L09813.init();

    // キャンセルボタン押下時
    $("#SC9L09813-cancel-button").on("click", function () {
        SC9L09813.cancel();
    });

    // 登録ボタン押下時
    $("#SC9L09813-update-button").on("click", function () {
        SC9L09813.commit();
    });
});
