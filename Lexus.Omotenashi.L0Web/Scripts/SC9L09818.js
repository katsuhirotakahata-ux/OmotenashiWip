/**
 * @fileOverview 来店目的設定(L09818).
 */

/**
 * グローバル変数.
 */
var L09818;
var L09818Biz;
var L09818Model;
var L09818Const;

/**
 * 内部処理.
 */

/**
 * 画面Model.
 */
L09818Model = {
    /**
     * 設定
    */
    Setting: {
        /**
         * アプリケーションのベースURL
         * @type {string}
         */
        BaseUrl: '',
        /**
         * Action URL
         */
        Action: {
            RegistMasterTable: "",
        },
    },

    /**
     * キャンセル時、登録完了時に遷移するURL
     */
    BackUrl: '/L0/SC9L09801',

    /**
     * アラート区分.
     */
    MESSAGE: {
        INFO: 0,     // インフォ
        WARNING: 1,  // 警告
        ERR: 2,      // エラー
    },

    /* エラーメッセージ */
    ErrMessage: [],

    /* 全角カナチェックエラーメッセージ（JS 内固定） */
    KanaErrMessage: "読み上げ文言は全角カナで入力してください。",

    /* 来店目的名重複エラーメッセージ（JS 内固定。{0} に重複した目的名を埋め込む） */
    DuplicateErrMessage: "同じ名前の来店目的は登録できません。（{0}）",

    /* マスタ登録時のパラメータobjの作成 */
    _createRegistPara: function (cdMokuteki, mjMokuteki, knMokuteki, mjSiyo, dispOrder, kbMemo) {
        return {
            cdMokuteki: cdMokuteki,
            mjMokuteki: mjMokuteki,
            knMokuteki: knMokuteki,
            mjSiyo: mjSiyo ? "1" : "0",
            mjRsiyo: mjSiyo ? "1" : "0",
            mjWrsiyo: mjSiyo ? "1" : "0",
            mjSrsiyo: mjSiyo ? "1" : "0",
            dispOrder: dispOrder,
            kbMemo: kbMemo ? "1" : "0",
        }
    },
};

/**
 * 画面内定数.
 */
L09818Const = {
    INPUT_ERR: {
        SUCCESS: 0,
        ADD_MAX: 1,
        INPUT: 2,
    },
    ERR_CODE: {
        SUCCESS: 0,
    }
};

/**
 * 画面処理.
 */
L09818 = {
    // 新規追加レコード番号
    NewRecodeCnt: 0,

    /* 追加ボタン */
    onbtnRowAdd: function () {
        // 来店目的コードを割り振る
        var rtmCd = L09818Biz._creatertmCd();
        var rtmName = $("#L09818_txtNewMokutekiName").val();
        var dispOd = L09818._getMaxDispOd();

        // 追加チェック
        var errCode = L09818._IsAddRow(rtmCd, rtmName);
        if (errCode != L09818Const.INPUT_ERR.SUCCESS) {
            L09818._errorAlert(errCode);
            return false;
        }

        // テーブルに行を追加する
        L09818._createRow(rtmCd, dispOd, rtmName);

        // 入力値をクリアする
        $("#L09818_txtNewMokutekiName").val("");

        // **行追加後に矢印の表示を更新**
        L09818._updateSortButtonVisibility();
    },

    /* 登録ボタン */
    onbtnRegist: function () {
        var MokutekiList = [];
        var tr = $("[id*=L09818_tr_]");
        var setCnt = 1;
        var hasError = false;
        var seenNames = Object.create(null);  // 重複チェック用：来店目的名→出現済みフラグ

        $(tr).each(function () {
            var id = parseInt(this.id.replace("L09818_tr_", ""), 10);
            var mjMokuteki = $("#L09818_mjMokuteki_" + id).val();
            var knMokuteki = $("#L09818_knMokuteki_" + id).val();
            var kbMemo = $("#L09818_kbMemo_" + id).prop("checked");
            var mjSiyo = $("#L09818_mjSiyo_" + id).prop("checked");

            // 追加チェック
            var errCode = L09818._IsRegist(id, mjMokuteki, setCnt);
            if (errCode != L09818Const.INPUT_ERR.SUCCESS) {
                alert(L09818Model.ErrMessage[2]);
                hasError = true;
                return false;
            }

            // 読み上げ文言（カナ）：全角カナチェック
            if (!L09818.isValidKana(knMokuteki)) {
                alert(L09818Model.KanaErrMessage);
                hasError = true;
                return false;
            }

            // 来店目的名の重複チェック（リスト上から走査し、最初に見つかった重複でエラー終了）
            if (mjMokuteki && seenNames[mjMokuteki]) {
                alert(L09818Model.DuplicateErrMessage.replace("{0}", mjMokuteki));
                hasError = true;
                return false;
            }
            seenNames[mjMokuteki] = true;

            MokutekiList.push(L09818Model._createRegistPara(id, mjMokuteki, knMokuteki, mjSiyo, setCnt, kbMemo));

            setCnt++;
        });

        if (hasError) return false;

        // サーバーへ送信（共通関数で処理）
        L09818Biz._setMasterTable(MokutekiList);
    },

    /* 登録ボタンのチェック */
    _IsRegist: function (id, mjMokuteki, dispOd) {
        var err = L09818Const.INPUT_ERR.SUCCESS;

        // 必須項目エラー（mjMokutekiがNULLまたは空）
        if (!mjMokuteki || mjMokuteki.trim() === "") {
            err = L09818Const.INPUT_ERR.INPUT;
        }

        return err;
    },

    /* 閉じる */
    onbtnClose: function () {
        // 処理中パネル表示
        $("#divLoadingIcon").show();
        // マスタメンテメニューへ戻る
        location = L09818Model.BackUrl;
    },

    /* 上へボタン */
    onbtnSortUp: function (obj) {
        // クリック行と上の行を入替
        var tr = obj.parentNode.parentNode;

        if (tr.previousElementSibling != null) {
            $(tr).insertBefore(tr.previousElementSibling);
        }

        // 表示順番を更新する
        L09818._setdispOd();

        return false;
    },

    /* 下へボタン */
    onbtnSortDown: function (obj) {
        // クリック行と下の行を入替
        var tr = obj.parentNode.parentNode;

        if (tr.nextElementSibling != null) {
            $(tr).insertAfter(tr.nextElementSibling);
        }

        // 表示順番を更新する
        L09818._setdispOd();

        return false;
    },

    /* 表示順番を取得する */
    _getMaxDispOd: function () {
        var obj = $("[id*=L09818_dispOrder_]");
        var dispMaxNo = 0;

        $(obj).each(function () {
            var dispOd = parseInt(this.innerText);
            if (dispMaxNo < dispOd) {
                dispMaxNo = dispOd;
            }
        })
        return (dispMaxNo + 1);
    },

    /* 表示順番を振り直す */
    _setdispOd: function () {
        var dispOd = 1;
        var obj = $("[id*=L09818_dispOrder_]");

        $(obj).each(function () {
            this.innerText = dispOd;
            dispOd++;
        })
    },

    /* 新規追加できるか確認する */
    _IsAddRow: function (rtmCd, rtmName) {
        var err = L09818Const.INPUT_ERR.SUCCESS;

        // 必須項目エラー
        if (rtmName.trim() == "") {
            err = L09818Const.INPUT_ERR.INPUT;
            return err;
        }

        // 登録限界チェックエラー
        if (Number(rtmCd) > 999) {
            err = L09818Const.INPUT_ERR.ADD_MAX;
        }

        return err;
    },

    /* テーブルに行を追加する */
    _createRow: function (rtmCd, DispOrder, MokutekiName) {
        var addhtml = [];

        // id設定
        var trID = "L09818_tr_" + rtmCd;
        var dispID = "L09818_dispOrder_" + rtmCd;
        var Name = "L09818_mjMokuteki_" + rtmCd;
        var KnName = "L09818_knMokuteki_" + rtmCd;
        var kbMemo = "L09818_kbMemo_" + rtmCd;
        var upID = "L09818_btnSortUp_" + rtmCd;
        var downID = "L09818_btnSortDown_" + rtmCd;
        var mjSiyo = "L09818_mjSiyo_" + rtmCd;

        // cdMokuteki が 99 以下なら disabled にする
        var isDisabled = (parseInt(rtmCd) <= 99) ? 'disabled' : '';

        addhtml.push('<div id="' + trID + '" class="L09818-Add-Mokuteki-tr2">');
        addhtml.push('    <div class="L09818-Add-Mokuteki-td1">');
        addhtml.push('        <div class="L09818-Add-Mokuteki-td1-btn" id="' + dispID + '">' + DispOrder + '</div>');
        addhtml.push('    </div>');
        addhtml.push('    <div class="L09818-Add-Mokuteki-td2">');
        addhtml.push('        <div>');
        addhtml.push('            <input class="L09818-Add-Mokuteki-td2-bar" type="image" src="Image/verticalline1.png" />');
        addhtml.push('        </div>');
        addhtml.push('    </div>');
        addhtml.push('    <div class="L09818-Add-Mokuteki-td4">');
        addhtml.push('        <input type="text" maxlength="10" id="' + Name + '" class="L09818-Add-Mokuteki-input" value="' + escapeHTML(MokutekiName) + '" ' + isDisabled + ' />');
        addhtml.push('    </div>');
        addhtml.push('    <div class="L09818-Add-Mokuteki-td-kn">');
        addhtml.push('        <input type="text" maxlength="45" id="' + KnName + '" class="L09818-Add-Mokuteki-kn-input" value="" placeholder="" ' + isDisabled + ' />');
        addhtml.push('    </div>');
        addhtml.push('    <div class="L09818-Add-Mokuteki-td5">');
        addhtml.push('        <input id="' + kbMemo + '" class="L0-chk L0-chk-light" type="checkbox" ' + isDisabled + '>');
        addhtml.push('        <label class="L0-chk-btn" for="' + kbMemo + '"></label>');
        addhtml.push('    </div>');
        addhtml.push('    <div class="L09818-Add-Mokuteki-td6">');
        addhtml.push('        <input id="' + upID + '" class="L0-btn L09818-btn" type="button" value="↑" />');
        addhtml.push('        <input id="' + downID + '" class="L0-btn L09818-btn" type="button" value="↓" />');
        addhtml.push('    </div>');
        addhtml.push('    <div class="L09818-Add-Mokuteki-td7">');
        addhtml.push('        <input id="' + mjSiyo + '" class="L0-chk L0-chk-light" type="checkbox" ' + isDisabled + '>');
        addhtml.push('        <label class="L0-chk-btn" for="' + mjSiyo + '"></label>');
        addhtml.push('    </div>');
        addhtml.push('</div>');

        // テーブルに追加する
        $("#L09818_masterTable").append(addhtml.join(''));

        // 各ボタンのイベントを追加する
        $("#" + kbMemo).prop("checked", true);
        $("#" + mjSiyo).prop("checked", true);
        $("#" + upID).on("click", L09818_eventSortUp);
        $("#" + downID).on("click", L09818_eventSortDown);

        // 追加された行までスクロールする
        setTimeout(function () {
            document.getElementById(trID).scrollIntoView({ behavior: "smooth", block: "center" });
        }, 100);
    },

    /* エラーメッセージを設定 */
    _errorAlert: function (errCode) {
        var ErrMsg = "";
        switch (errCode) {
            case L09818Const.INPUT_ERR.INPUT:
                ErrMsg = L09818Model.ErrMessage[0];
                break;
            case L09818Const.INPUT_ERR.ADD_MAX:
                ErrMsg = L09818Model.ErrMessage[1];
                break;
        }

        /* エラーメッセージ表示 */
        if (ErrMsg != "") {
            L09818Biz.doErrAlert(L09818Model.MESSAGE.ERR, ErrMsg, errCode);
        }
    },

    /* エラーメッセージを表示 */
    _DbErrorAlert: function (errCode) {
        var ErrMsg = L09818Model.ErrMessage[3];
        L09818Biz.doErrAlert(L09818Model.MESSAGE.ERR, ErrMsg, errCode);
    },

    /* 登録時の入力チェック */
    _IsRegist: function (id, mjMokuteki, dispOd) {
        var err = L09818Const.INPUT_ERR.SUCCESS;

        if (!mjMokuteki || mjMokuteki.trim() === "") {
            err = L09818Const.INPUT_ERR.INPUT;
            return err;
        }

        return err;
    },

    /* テーブル名入力時の文字バイト数チェック*/
    getMaxBytesString: function (str, maxLength) {
        var resultLen = 0;
        var len = 0;

        // 文字列を配列に変換
        var strAry = str.split("");

        for (var i = 0; i < strAry.length; i++, resultLen++) {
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
    },

    checkInputmjMokuteki: function (mjMokuteki) {
        // 元の文字列からバイト数指定して文字列取得
        var str = L09818.getMaxBytesString($(mjMokuteki).val(), 10);

        // 元の文字列とバイト数チェック後の文字列が違う場合に入れ替える
        if (str != $(mjMokuteki).val()) {
            $(mjMokuteki).val(str);
        }
    },

    //来店目的名(読み上げ文言)入力時の文字バイト数チェック
    checkInputKnMokuteki: function (knMokuteki) {
        // 元の文字列からバイト数指定して文字列取得
        var str = L09818.getMaxBytesString($(knMokuteki).val(), 40);

        // 元の文字列とバイト数チェック後の文字列が違う場合に入れ替える
        if (str != $(knMokuteki).val()) {
            $(knMokuteki).val(str);
        }
    },

    /**
     * 値が全角カナで構成されているかチェックする
     * 許可：全角カタカナ（ァ-ヶ・ヴ）、長音符（ー）、中黒（・）、濁点・半濁点、全角スペース
     * 空文字は許可（任意項目のため）
     * @param {string} val
     * @returns {boolean} true:全角カナのみ（または空）、false:カナ以外を含む
     */
    isValidKana: function (val) {
        if (val == null || val === "") {
            return true;
        }
        return /^[ァ-ヶー・゛゜　]+$/.test(val);
    },
};

/**
 * ビジネスロジック.
 */
L09818Biz = {
    /* 新規の来店目的コードを割り振る */
    _creatertmCd: function () {
        let cdMokuteki = $("[id^=L09818_tr_]").map(function () {
            return parseInt(this.id.replace("L09818_tr_", ""), 10);
        }).get();

        let maxCdMokuteki = Math.max(...cdMokuteki, 99);

        L09818.NewRecodeCnt = maxCdMokuteki + 1;

        let str = L09818.NewRecodeCnt.toString();

        L09818.NewRecodeCnt++;
        return str;
    },


    /* マスタ登録 */
    _setMasterTable: function (mokutekiList) {
        /* 処理中パネル表示 */
        $("#divLoadingIcon").show();
        L09818Biz.post(L09818Model.Setting.Action.RegistMasterTable,
            {
                mokutekiList: mokutekiList,
            },
            function (data, textStatus, xhr) {
                // 成功時
                if (data.ResultCode != L09818Const.ERR_CODE.SUCCESS) {
                    // エラーアラートを表示する
                    alert(L09818Model.ErrMessage[3]);
                    /* 処理中パネル非表示 */
                    $("#divLoadingIcon").hide();
                } else {
                    L09818.onbtnClose();
                }
            },
            function (XMLHttpRequest, textStatus, errorThrown) {
                // 通信エラー等時の処理
                alert(L09818Model.ErrMessage[3]);

                /* 処理中パネル非表示 */
                $("#divLoadingIcon").hide();
            });
    },

    /* htmlエスケープ */
    escapeHTML: function (val) {
        return $('<div>').text(val).html();
    },

    /* エラーメッセージ表示 */
    doErrAlert: function (type, msg, msgCode) {
        alert(msg);
    },

    /* Ajax[post]通信をします。 */
    post: function (url, arg, successCallback, errorCallback) {

        var ajaxDo = $.ajax({
            type: "POST",
            url: url,
            data: JSON.stringify(arg),
            dataType: "json",
            contentType: "application/json; charset=utf-8",

            // 送信前
            beforeSend: function (aJqXHR, aSettings) {
            }
        })
            //成功時の処理
            .done(function (data, textStatus, xhr) {

                if ($.isFunction(successCallback)) {
                    successCallback(data, textStatus, xhr);
                }

            })
            //失敗時の処理
            .fail(function (XMLHttpRequest, textStatus, errorThrown) {

                if ($.isFunction(errorCallback)) {
                    errorCallback(XMLHttpRequest, textStatus, errorThrown);
                }

            })
            //成功/失敗時の後処理
            .always(function (XMLHttpRequest, textStatus) {

            });
        return ajaxDo;
    },
}

/**
 * 画面イベント処理.
 */
$(function () {
    $(".L09818_tr7 :checked").prop("checked", false);

    /* 追加ボタン */
    $("#L09818_btnRowAdd").on('click', function (e) {
        return L09818.onbtnRowAdd();
    });

    /* 登録ボタン */
    $("#L09818_btnRegist").on('click', function (e) {
        return L09818.onbtnRegist();
    });

    /* キャンセルボタン */
    $("#L09818_btnClose").on('click', function (e) {
        return L09818.onbtnClose();
    });

    /* ヘッダー部の×ボタン */
    $("#L0_btnPopUpClose").on('click', function (e) {
        return L09818.onbtnClose();
    });

    /* 上へボタン */
    $("[id*=L09818_btnSortUp_]").on('click', L09818_eventSortUp);

    /* 下へボタン */
    $("[id*=L09818_btnSortDown_]").on('click', L09818_eventSortDown);

    // テーブル名の入力時バイト数チェック
    $(document).on("change", ".L09818-Add-Mokuteki-input, .L0-txt", function () {
        L09818.checkInputmjMokuteki($(this));
    });

    // 読み上げ文言（カナ）の入力時バイト数チェック
    $(document).on("change", ".L09818-Add-Mokuteki-kn-input, .L0-txt", function () {
        L09818.checkInputKnMokuteki($(this));
    });

    // 読み上げ文言（カナ）の入力チェックは登録ボタン押下時に行う（即時フィルタはなし）
});

/* 上へボタン */
function L09818_eventSortUp(e) {
    L09818.onbtnSortUp(this);
    L09818._updateSortButtonVisibility();
};

/* 下へボタン */
function L09818_eventSortDown(e) {
    L09818.onbtnSortDown(this);
    L09818._updateSortButtonVisibility();
};

/* 先頭行と最終行のソートボタンの表示を更新 */
L09818._updateSortButtonVisibility = function () {
    var rows = $("[id*=L09818_tr_]");

    // すべてのボタンを一旦表示
    rows.find(".L09818-btn[value='↑']").show();
    rows.find(".L09818-btn[value='↓']").show();

    // 先頭行の ↑ を非表示
    rows.first().find(".L09818-btn[value='↑']").hide();

    // 最終行の ↓ を非表示
    rows.last().find(".L09818-btn[value='↓']").hide();
};

// 初期表示時の矢印を設定
$(document).ready(function () {
    L09818._updateSortButtonVisibility();
});

// htmlエスケープ
function escapeHTML(val) {
    return $("<div>").text(val).html();
}