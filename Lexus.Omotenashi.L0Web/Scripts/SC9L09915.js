
/* =======================================================
 *  1) 設定
 *  2) 共通
 *  3) iOS イベント通知共通 (emitToApp)
 *  4) 登録値リスト
 *  5) 登録API (L09915Biz)
 *  6) UI調整 (details/lock, single-open, ドラムロール, 並び替え)
 *  7) 登録 & イベント通知 (emit & register)
 *  8) 初回イベント通知 (emit)
 *  9) 共通ログアウト
 * ======================================================= */

/* ---------- 1) 設定 ---------- */
var IS_FUTA = !!window.IS_FUTA;

L09915Const = {
    ERR_CODE: {
        SUCCESS: 0,
    }
};

L09915Model = {
    Setting: {
        BaseUrl: '',
        Action: {
            RegistMasterTable: "",
            RegisterInStoreAreaWatchDisplaySelection: "",
            RegisterWorkNotificationWatchDisplaySelection: "",
            RegisterGateCameraWatchDisplaySelection: "",
        },
    },
};


/* ---------- 2) 共通 ---------- */
// フォーム要素を扱うユーティリティ (name="Prefix[<idx>].<field>")
var Util = (function () {

    /** チェック状態 true/false → "1"/"0" に変換 */
    function toFlag(checked) { return checked ? "1" : "0"; }

    /** 数値・文字列ではない場合 def を返す（未入力/空白対策） */
    function digitsOr(v, def) {
        v = $.trim(v || "");
        return (/^\d+$/).test(v) ? v : def;
    }

    /** 連打対策：最後の呼び出しから waitms 経過後に 1 回だけ実行 */
    function debounce(fn, wait) {
        var t;
        return function () {
            clearTimeout(t);
            var a = arguments, c = this;
            t = setTimeout(function () { fn.apply(c, a); }, wait || 300);
        };
    }

    /**
     * ループ用の部品。name="Prefix[<idx>].field" 形式の input 群を走査し、行インデックスと値を iterator(idx, value) に渡す
     */
    function forEachIndexedRows(prefix, field, iterator) {
        var sel = "input[name^='" + prefix + "'][name$='." + field + "']";
        $(sel).each(function () {
            var re = new RegExp("^" + prefix.replace(/[.*+?^${}()|[\\]\\\\]/g, "\\$&") + "\\[(\\d+)\\]\\." + field + "$");
            var m = re.exec(this.name);
            if (!m) return;
            var idx = m[1];
            iterator(idx, $(this).val());
        });
    }

    /**
    * name 文字列から index（"Prefix[<idx>].Field" の <idx> 部分）だけを取り出す(マッチしない場合は null)
    */
    function idxFromName(name, prefix, field) {
        var re = new RegExp("^" + prefix + "\\[(\\d+)\\]\\." + field + "$");
        var m = re.exec(name);
        return m ? m[1] : null;
    }

    /**
    * data-*
    */
    function dataOr($el, key, fallback) {
        var v = $el.data(key);
        return (v == null || v === "") ? fallback : v;
    }

    return { toFlag: toFlag, digitsOr: digitsOr, debounce: debounce, forEachIndexedRows: forEachIndexedRows, idxFromName: idxFromName, dataOr: dataOr };
})();


/* ---------- 3) iOS イベント通知共通 ---------- */
function emitToApp(action, payload) {
    var msg = $.extend({ "CD_ACTION": action }, payload || {});
    if (window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.ToApp) {
        window.webkit.messageHandlers.ToApp.postMessage(msg);
    }
}


/* ---------- 4) 登録値リスト (画面の値からサーバ送信用リストを構築)---------- */
/* 表示項目/初期表示登録：初期表示のチェック状態を「工程コード→"1/0"」のマップで取得 */
function buildInitialDefaultMap() {
    var map = {};
    Util.forEachIndexedRows("InitialDisplay", "CdProcess", function (i, cd) {
        var chk = $("input[type='checkbox'][name='InitialDisplay[" + i + "].FlDefault']").prop("checked");
        map[cd] = Util.toFlag(chk);
    });
    return map;
}

/* 表示項目/初期表示項目（初期化時） */
function collectInitProcessList() {
    var list = [], def = buildInitialDefaultMap();
    Util.forEachIndexedRows("Process", "CdProcess", function (i, cd) {
        var flRef = Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlReference']").prop("checked"));
        var flSvc = Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlService']").prop("checked"));
        var noRef = $("input[name='Process[" + i + "].NoReference']").val();
        var noSend = $("input[name='Process[" + i + "].NoSendoff']").val();
        list.push({
            CdProcess: cd,
            FlSelection: (cd === "10") ? "0" : "1",
            FlNotification: "1",
            FlOwnAssignedOnly: "0",
            FlReference: Util.digitsOr(flRef, "0"),
            FlService: Util.digitsOr(flSvc, "0"),
            NoReference: Util.digitsOr(noRef, "0"),
            NoSendoff: Util.digitsOr(noSend, "0"),
            FlDefault: def[cd] || "0"
        });
    });
    return list;
}

/* 表示項目/初期表示項目 */
function collectCurrentProcessList() {
    var list = [], def = buildInitialDefaultMap();
    Util.forEachIndexedRows("Process", "CdProcess", function (i, cd) {
        if ($("input[type='checkbox'][name='Process[" + i + "].FlNotification']").length) {
            // 小項目が存在するなら小項目で識別を行う
            var flNotification = Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlNotification']").prop("checked"));
        } else {
            // 存在しないなら大項目で識別を行う
            var flNotification = Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlSelection']").prop("checked"));
        }
        list.push({
            CdProcess: cd,
            FlSelection: Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlSelection']").prop("checked")),
            FlNotification: flNotification,
            FlOwnAssignedOnly: Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlOwnAssignedOnly']").prop("checked")),
            FlReference: Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlReference']").prop("checked")),
            FlService: Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlService']").prop("checked")),
            NoReference: Util.digitsOr($("input[name='Process[" + i + "].NoReference']").val(), "0"),
            NoSendoff: Util.digitsOr($("input[name='Process[" + i + "].NoSendoff']").val(), "0"),
            FlDefault: def[cd] || "0"
        });
    });
    return list;
}

/* 店内管理表示項目選択 */
function collectCurrentAreaList() {
    var list = [];
    Util.forEachIndexedRows("TAreaInfo", "CdTarea", function (i, cd) {
        list.push({
            CdTarea: cd,
            FlSelection: Util.toFlag($("input[type='checkbox'][name='TAreaInfo[" + i + "].FlSelection']").prop("checked")),
            FlWorkNotiection: Util.toFlag($("input[type='checkbox'][name='TAreaInfo[" + i + "].FlWorkNotiection']").prop("checked")),
            FlFlorMove: Util.toFlag($("input[type='checkbox'][name='TAreaInfo[" + i + "].FlFlorMove']").prop("checked"))
        });
    });
    return list;
}

/* 通知リスト通知項目選択 */
function collectCurrentWorkNotiList() {
    var list = [];
    Util.forEachIndexedRows("WorkNotificationWatchDisplaySelection", "CdWorkNoti", function (i, cd) {
        list.push({
            CdWorkNoti: cd,
            FlSelect: Util.toFlag($("input[type='checkbox'][name='WorkNotificationWatchDisplaySelection[" + i + "].FlSelect']").prop("checked")),
            FlSmbServ: Util.toFlag(($("input[type='checkbox'][name='WorkNotificationWatchDisplaySelection[" + i + "].FlSmbServ']").prop("checked")) || false),
            FlWash: Util.toFlag(($("input[type='checkbox'][name='WorkNotificationWatchDisplaySelection[" + i + "].FlWash']").prop("checked")) || false),
            FlOwnAsgOnly: Util.toFlag(($("input[type='checkbox'][name='WorkNotificationWatchDisplaySelection[" + i + "].FlOwnAsgOnly']").prop("checked")) || false)
        });
    });
    return list;
}

/* 通知受信カメラ選択 */
function collectCurrentGateCameraList() {
    var list = [];
    Util.forEachIndexedRows("GateCameraData", "CdGcamera", function (i, cd) {
        list.push({ CdGcamera: cd, FlSelection: Util.toFlag($("input[type='checkbox'][name='GateCameraData[" + i + "].FlSelection']").prop("checked")) });
    });
    return list;
}

/* 通知受信カメラ選択 (初期化用) */
function collectInitGateCameraList() {
    var list = [];
    Util.forEachIndexedRows("GateCameraData", "CdGcamera", function (_i, cd) {
        list.push({ CdGcamera: cd, FlSelection: "1" });
    });
    return list;
}


/* ---- 初期表示時イベント通知用リスト（01〜06） ---- */
/* 01: 表示項目選択 */
function buildStepInfoList() {
    var r = [];
    $("input[name^='Process'][name$='.CdProcess']").each(function () {
        var i = Util.idxFromName(this.name, "Process", "CdProcess");
        if (i == null) return;
        var cd = $(this).val();
        var $row = $(this).closest(".section-item[data-kind='process']");
        r.push({
            "CD_PROCESS": cd,
            "MJ_PROCESS": ($row.data("mj") || "").toString(),
            "NO_DISPORDR": ($row.data("order") || "").toString(),
            "KB_NOTICE": ($row.data("kb") || "").toString(),
            "FL_SELECT": Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlSelection']").prop("checked")),
            "FL_NOTI": Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlNotification']").prop("checked")),
            "FL_OWNONLY": Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlOwnAssignedOnly']").prop("checked")),
            "FL_SERVICE": Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlService']").prop("checked")),
            "FL_REFERENCE": Util.toFlag($("input[type='checkbox'][name='Process[" + i + "].FlReference']").prop("checked")),
            "NO_REFERENCE": Util.digitsOr($("input[name='Process[" + i + "].NoReference']").val(), "0"),
            "NO_SENDOFF": Util.digitsOr($("input[name='Process[" + i + "].NoSendoff']").val(), "0")
        });
    });
    return r;
}

/* 02: 初期表示画面設定 */
function buildInitialDisplayInfoList() {
    var r = [];
    $("input[name^='InitialDisplay'][name$='.CdProcess']").each(function () {
        var j = Util.idxFromName(this.name, "InitialDisplay", "CdProcess");
        if (j == null) return;
        var cd = $(this).val();
        var $row = $(this).closest(".section-item[data-kind='initial']");
        var mj = ($row.data("mj") || $row.find(".summary-inner > span:first").text() || "").toString();
        var order = ($row.data("order") || ($row.index() + 1)).toString();
        r.push({
            "CD_PROCESS": cd,
            "MJ_PROCESS": mj,
            "NO_DISPORDR": order,
            "FL_DEFAULT": Util.toFlag($("input[type='checkbox'][name='InitialDisplay[" + j + "].FlDefault']").prop("checked"))
        });
    });
    return r;
}

/* 03: 店内管理表示項目選択 */
function buildVisitpurposeInfoList() {
    var r = [];
    $("input[name^='TAreaInfo'][name$='.CdTarea']").each(function () {
        var i = Util.idxFromName(this.name, "TAreaInfo", "CdTarea");
        if (i == null) return;
        var cd = $(this).val();
        var $row = $(this).closest(".section-item");
        var order = Util.dataOr($row, "order", $row.index());
        r.push({
            "CD_TAREA": cd,
            "KB_TAREA": ($row.data("kb") || "").toString(),
            "MJ_TANAME": ($row.data("mj") || $row.find(".summary-inner > span:first").text() || "").toString(),
            "NU_DSPORDRA": String(order),
            "FL_SELECT": Util.toFlag($("input[type='checkbox'][name='TAreaInfo[" + i + "].FlSelection']").prop("checked")),
            "FL_WORKNOTI": Util.toFlag($("input[type='checkbox'][name='TAreaInfo[" + i + "].FlWorkNotiection']").prop("checked")),
            "FL_FLOORMOVE": Util.toFlag($("input[type='checkbox'][name='TAreaInfo[" + i + "].FlFlorMove']").prop("checked"))
        });
    });
    return r;
}

/* 04: 通知リスト通知項目選択 */
function buildWorkpushInfoList() {
    var r = [];
    $("input[name^='WorkNotificationWatchDisplaySelection'][name$='.CdWorkNoti']").each(function () {
        var i = Util.idxFromName(this.name, "WorkNotificationWatchDisplaySelection", "CdWorkNoti");
        if (i == null) return;
        r.push({
            "CD_WORKNOTI": $(this).val(),
            "FL_SELECT": Util.toFlag($("input[type='checkbox'][name='WorkNotificationWatchDisplaySelection[" + i + "].FlSelect']").prop("checked")),
            "FL_SMBSERV": Util.toFlag($("input[type='checkbox'][name='WorkNotificationWatchDisplaySelection[" + i + "].FlSmbServ']").prop("checked")),
            "FL_WASH": Util.toFlag($("input[type='checkbox'][name='WorkNotificationWatchDisplaySelection[" + i + "].FlWash']").prop("checked")),
            "FL_OWNASGONLY": Util.toFlag($("input[type='checkbox'][name='WorkNotificationWatchDisplaySelection[" + i + "].FlOwnAsgOnly']").prop("checked"))
        });
    });
    return r;
}

/* 05: 通知受信カメラ選択 */
function buildGatecameraInfoList() {
    var r = [];
    $("input[name^='GateCameraData'][name$='.CdGcamera']").each(function () {
        var j = Util.idxFromName(this.name, "GateCameraData", "CdGcamera");
        if (j == null) return;
        var $row = $(this).closest(".section-item");
        r.push({
            "CD_GCAMERA": $(this).val(),
            "MJ_GCAMERANM": ($row.find(".summary-inner > span:first").text() || "").trim(),
            "NO_DISPODR": String(parseInt(j, 10) + 1),
            "FL_SELECT": Util.toFlag($("input[type='checkbox'][name='GateCameraData[" + j + "].FlSelection']").prop("checked"))
        });
    });
    return r;
}

/* 06: 詳細並び順選択 */
function buildSortInfoList() {
    var r = [];
    $("#detailSortGroup .sortable-row").each(function () {
        var mj = $(this).find(".summary-inner > span").first().text().trim();
        r.push({ "MJ_DETAIL": mj });
    });
    return r;
}


/* ---- イベント通知用リスト（24） ---- */
/* 24: 現在の表示順 ["呈茶","車両進捗",...] 配列で返す */
function buildSortList() {
    return $("#detailSortGroup .sortable-row").map(function () {
        return $.trim($(this)
            .find(".summary-inner")
            .children("span:first-child")
            .text());
    }).get();
}


/* ---------- 5) 登録API (L09915Biz) ---------- */
L09915Biz = {
    /* 表示項目/初期表示登録 */
    _setRegisterProcessList: function (ProcessList) {
        /* 処理中パネル表示 */
        $("#divLoadingIcon").show();
        L09915Biz.post(L09915Model.Setting.Action.RegistMasterTable,
            {
                ProcessList: ProcessList,
            },
            function (data, textStatus, xhr) {
                // 成功時
                if (data.ResultCode != L09915Const.ERR_CODE.SUCCESS) {
                    // エラーアラートを表示する
                    alert("コールバック失敗");
                    /* 処理中パネル非表示 */
                    $("#divLoadingIcon").hide();
                }
            },
            function (XMLHttpRequest, textStatus, errorThrown) {
                // 通信エラー等時の処理
                //alert(L09915Model.ErrMessage[3]);
                alert("コールバック失敗");

                /* 処理中パネル非表示 */
                $("#divLoadingIcon").hide();
            });
    },

    /* 店内管理登録 */
    _setRegisterInStoreAreaWatchDisplaySelection: function (tAreaInfo) {
        $("#divLoadingIcon").show();
        L09915Biz.post(L09915Model.Setting.Action.RegisterInStoreAreaWatchDisplaySelection,
            {
                TAreaInfo: tAreaInfo,
            },
            function (data, textStatus, xhr) {
                if (!data || data.ResultCode != L09915Const.ERR_CODE.SUCCESS) {
                    // エラーアラートを表示する
                    alert("コールバック失敗");
                    /* 処理中パネル非表示 */
                    $("#divLoadingIcon").hide();
                }
            },
            function (XMLHttpRequest, textStatus, errorThrown) {
                // 通信エラー等時の処理
                //alert(L09915Model.ErrMessage[3]);
                alert("コールバック失敗");

                /* 処理中パネル非表示 */
                $("#divLoadingIcon").hide();
            });
    },

    /* 通知リスト登録 */
    _setRegisterWorkNotificationWatchDisplaySelection: function (workList) {
        $("#divLoadingIcon").show();
        L09915Biz.post(L09915Model.Setting.Action.RegisterWorkNotificationWatchDisplaySelection,
            {
                WorkList: workList,
            },
            function (data, textStatus, xhr) {
                if (!data || data.ResultCode != L09915Const.ERR_CODE.SUCCESS) {
                    // エラーアラートを表示する
                    alert("コールバック失敗");
                    /* 処理中パネル非表示 */
                    $("#divLoadingIcon").hide();
                }
            },
            function (XMLHttpRequest, textStatus, errorThrown) {
                // 通信エラー等時の処理
                //alert(L09915Model.ErrMessage[3]);
                alert("コールバック失敗");

                /* 処理中パネル非表示 */
                $("#divLoadingIcon").hide();
            });
    },

    /* 通知受信カメラ登録 */
    _setRegisterGateCameraWatchDisplaySelection: function (gateCameraData) {
        $("#divLoadingIcon").show();
        L09915Biz.post(L09915Model.Setting.Action.RegisterGateCameraWatchDisplaySelection,
            {
                GateCameraData: gateCameraData,
            },
            function (data, textStatus, xhr) {
                if (!data || data.ResultCode != L09915Const.ERR_CODE.SUCCESS) {
                    // エラーアラートを表示する
                    alert("コールバック失敗");
                    /* 処理中パネル非表示 */
                    $("#divLoadingIcon").hide();
                }
            },
            function (XMLHttpRequest, textStatus, errorThrown) {
                // 通信エラー等時の処理
                //alert(L09915Model.ErrMessage[3]);
                alert("コールバック失敗");

                /* 処理中パネル非表示 */
                $("#divLoadingIcon").hide();
            });
    },

    /* 並び順登録 */
    _setRegisterDetailSortSelection: function (orderList) {
        $("#divLoadingIcon").show();
        L09915Biz.post(L09915Model.Setting.Action.RegisterDetailSortSelection,
            {
                DetailSortOrder: orderList,
            },
            function (data, textStatus, xhr) {
                if (!data || data.ResultCode != L09915Const.ERR_CODE.SUCCESS) {
                    // エラーアラートを表示する
                    alert("コールバック失敗");
                    /* 処理中パネル非表示 */
                    $("#divLoadingIcon").hide();
                }
            },
            function (XMLHttpRequest, textStatus, errorThrown) {
                // 通信エラー等時の処理
                //alert(L09915Model.ErrMessage[3]);
                alert("コールバック失敗");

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
    }
}


/* ---------- 6) UI調整 ---------- */
// details を同セクションで1つだけ open
$(document).on('click', '.settings-section details > summary', function () {
    var $d = $(this).closest('details');
    if (!$d.prop('open')) {
        var $sec = $d.closest('.settings-section');
        $sec.find('details.section-item[open]').not($d).removeAttr('open');
    }
});
// 選択フラグOFFの行は+非表示＆開けない
(function () {
    function applyLock($details) {
        var $summary = $details.children("summary");
        var $sel = $summary.find("input[type='checkbox']").first();
        var isOn = $sel.prop("checked");
        if (isOn) { $summary.removeClass("no-detail"); $details.removeAttr("data-locked"); }
        else { $summary.addClass("no-detail"); $details.attr("data-locked", "1").prop("open", false); }
    }
    function syncAll() { $(".settings-section details.section-item").each(function () { applyLock($(this)); }); }
    $(document).ready(syncAll);
    $(document).on("change", "details > summary .summary-inner input[type='checkbox']", function () {
        applyLock($(this).closest("details"));
    });
    $(document).on("click", "details > summary", function (e) {
        var $d = $(this).closest("details");
        if ($d.attr("data-locked") !== "1") return;
        var $t = $(e.target);
        if ($t.is("input, label") || $t.closest(".switch-container").length) return;
        e.preventDefault(); e.stopPropagation(); $d.prop("open", false); return false;
    });
})();

// 同セクションで常に1つだけON（アクション14も送る）
(function () {
    var SEL = "input[type='checkbox'][name^='InitialDisplay'][name$='.FlDefault']";

    $(document).on("change", SEL, function () {
        if (this.disabled) return;

        // 変更した行の index / CD_PROCESS
        var j = Util.idxFromName(this.name, "InitialDisplay", "FlDefault");
        if (j == null) return;
        var cd = $("input[name='InitialDisplay[" + j + "].CdProcess']").val() || "";
        var fl = $(this).prop("checked") ? "1" : "0";

        // ONにしたら、同セクションの他のONをOFFにし、OFF分もアクション14を送る
        if (fl === "1") {
            var $section = $(this).closest(".settings-section");
            $section.find(SEL + ":checked").not(this).each(function () {
                var j2 = Util.idxFromName(this.name, "InitialDisplay", "FlDefault");
                if (j2 == null) return;
                var cd2 = $("input[name='InitialDisplay[" + j2 + "].CdProcess']").val() || "";
                // 見た目をOFFにして（changeは発火させない）、OFF通知だけ送る
                $(this).prop("checked", false);
                emitToApp("14", { CD_PROCESS: cd2, CD_DEFAULT: "0" });
            });
        }

        // 14: 初期表示 選択(FlDefault) トグル
        emitToApp("14", { CD_PROCESS: cd, CD_DEFAULT: fl });
    });
})();

// ドラムロール
var Drum = {
    welcomeList: [1, 5, 10, 20, 30, 50],
    sendOffList: [1, 2, 3, 4, 5, 6, 7, 8, 9, 10],
    numBtn: null,
    init: function () {
        var self = this;
        $(".item-row .drum-trigger").off("click focus").on("click focus", function () {
            $("#drumrollOverlay").addClass("show"); self.openMenu(this); self.numBtn = $(this);
        });
        $('.summary-inner').off("click").on("click", function () { self.close(); });
        $(".end-btn").off("click").on("click", function () { self.close(); });
        $(".commit-btn").off("click").on("click", function () {
            var txt = Drum.getCenterItem().textContent.replace(/[^0-9]/g, '');
            var $input = Drum.numBtn;
            if (!$input || !$input.length) { Drum.close(); return; }
            $input.val(txt);
            $input.trigger("change");
            Drum.close();
        });
    },
    openMenu: function (input) {
        var list = $(input).hasClass("num-welcome") ? this.welcomeList.slice()
            : $(input).hasClass("num-sendoff") ? this.sendOffList.slice() : null;
        if (!list) return;
        var $list = $("#drumrollOverlay #drumrollList");
        $list.empty().append('<ul class="spacer-top"></ul>');
        for (var i = 0; i < list.length; i++) $list.append('<li><button>' + list[i] + '</button></li>');
        $list.append('<ul class="spacer-bottom"></ul>');
        $("#drumrollList li button").off("click").on("click", this.scrollToCenter.bind(this));
    },
    close: function () { $("#drumrollOverlay").removeClass("show"); },
    scrollToCenter: function (btn) {
        var item = btn.target;
        $("#drumrollList")[0].scrollTo({ top: item.offsetTop - $("#drumrollList")[0].clientHeight / 2 + item.offsetHeight / 2, behavior: "smooth" });
    },
    getCenterItem: function () {
        var items = $("#drumrollList")[0].querySelectorAll("li");
        var closest = items[0], diffMin = Infinity, center = $("#drumrollList")[0].scrollTop + $("#drumrollList")[0].clientHeight / 2;
        Array.prototype.forEach.call(items, function (it) {
            var c = it.offsetTop + it.offsetHeight / 2;
            var d = Math.abs(center - c);
            if (d < diffMin) { diffMin = d; closest = it; }
        });
        return closest;
    }
};
$(document).ready(function () { Drum.init(); });

// 並び替え
(function () {
    var sortable = null;
    function enable() {
        if (typeof Sortable === "undefined") { return; }
        if (sortable) { sortable.option("disabled", false); return; }
        sortable = Sortable.create(document.getElementById("detailSortGroup"), {
            handle: ".sort-handle", animation: 150, ghostClass: "sortable-ghost", chosenClass: "sortable-chosen"
        });
    }
    function disable() { if (sortable) sortable.option("disabled", true); }
    $(document).on("click", "#detailSortEditBtn", function (e) {
        e.preventDefault();
        var $b = $(this), mode = $b.data("mode") || "view";
        if (mode === "view") { $b.text("完了").data("mode", "edit"); $("#detailSortGroup").addClass("sortable-edit"); enable(); }
        else {
            $b.text("編集").data("mode", "view"); $("#detailSortGroup").removeClass("sortable-edit"); disable();

            // 並び順の番号再採番→登録
            var orderList = []; $("#detailSortGroup .sortable-row").each(function (idx) { orderList.push({ CdDetail: $(this).data("cd"), NuDispordr: String(idx + 1) }); });
            L09915Biz._setRegisterDetailSortSelection(orderList);

            // 24: 並び替え詳細 表示順(sortList)
            var sortList = buildSortList();
            emitToApp("24", { SORT_LIST: sortList });
        }
    });
})();

// 店内管理（CdProcess=02）のON/OFFに応じて店内管理表示項目選択セクション表示/非表示
(function () {
    var SECTION_SEL = "#inStoreSection";

    function syncInStoreSection() {
        // 工程コード=02の行から「選択」チェックボックス状態を取得
        var $row = $(".section-item[data-kind='process'][data-cd='02']");
        if (!$row.length) return;
        var isOn = $row.find("input[type='checkbox'][name$='.FlSelection']").prop("checked");

        // セクションの表示/非表示
        $(SECTION_SEL).toggle(isOn);
    }

    // 初期表示で反映
    $(document).ready(syncInStoreSection);

    // 工程 選択(FlSelection) 変更時に反映
    $(document).on("change", "input[type='checkbox'][name^='Process'][name$='.FlSelection']", function () {
        // 変更された行が工程=02かどうかで判定（data-cd 使用）
        var $row = $(this).closest(".section-item[data-kind='process']");
        if (String($row.data("cd")) === "02") {
            syncInStoreSection();
        }
    });
})();


/* ---------- 7) 登録 & イベント通知（emit + register） ---------- */
// 共通：サーバ登録のデバウンス(数秒待ってデータ登録を行う)
var saveProcess = Util.debounce(function () { L09915Biz._setRegisterProcessList(collectCurrentProcessList()); }, 300);
var saveArea = Util.debounce(function () { L09915Biz._setRegisterInStoreAreaWatchDisplaySelection(collectCurrentAreaList()); }, 300);
var saveWorkNoti = Util.debounce(function () { L09915Biz._setRegisterWorkNotificationWatchDisplaySelection(collectCurrentWorkNotiList()); }, 300);
var saveGateCam = Util.debounce(function () { L09915Biz._setRegisterGateCameraWatchDisplaySelection(collectCurrentGateCameraList()); }, 300);

// 07: 工程初期化ボタン
$(document).on("click", "#Processreset", function () {
    var message = $(this).data("message");
    SC9L09916.Show("初期化", message, function () {
        emitToApp("07");
        $("input[name^='Process'][name$='.FlSelection']:not(:disabled)").prop("checked", true);
        $("input[name^='Process'][name$='.FlNotification']:not(:disabled)").prop("checked", true);
        $("input[name^='Process'][name$='.FlOwnAssignedOnly']:not(:disabled)").prop("checked", false);
        if (IS_FUTA == true) {
            $("input[type='checkbox'][name='Process[5].FlSelection']").prop("checked", false);
            $("input[type='checkbox'][name='Process[5].FlNotification']").prop("checked", false);
        }
        $("input[name^='Process'][name$='.FlSelection']").trigger("change");
        L09915Biz._setRegisterProcessList(collectInitProcessList());
    });
});

// 22: カメラ初期化ボタン
$(document).on("click", "#Camerareset", function () {
    var msg = $(this).data("message");
    SC9L09916.Show("初期化", msg, function () {
        emitToApp("22");
        $("input[type='checkbox'][name^='GateCameraData'][name$='.FlSelection']").prop("checked", true);
        L09915Biz._setRegisterGateCameraWatchDisplaySelection(collectInitGateCameraList());
    });
});

// 26: 工程 選択(FlSelection) トグル
$(document).on("change", "input[type='checkbox'][name^='Process'][name$='.FlSelection']", function () {
    if (this.disabled) return;
    var i = Util.idxFromName(this.name, "Process", "FlSelection");
    if (i == null) return;
    $("input[type='checkbox'][name='Process[" + i + "].FlNotification']").prop("checked", $(this).prop("checked"));
    var cd = $("input[name='Process[" + i + "].CdProcess']").val() || "";
    emitToApp("26", { CD_PROCESS: cd, FL_SELECT: $(this).prop("checked") ? "1" : "0" });
    emitToApp("08", { CD_PROCESS: cd, FL_NOTI: $("input[type='checkbox'][name='Process[" + i + "].FlNotification']").prop("checked") ? "1" : "0" });
});

// 08: 工程 通知(FlNotification) トグル
$(document).on("change", "input[type='checkbox'][name^='Process'][name$='.FlNotification']", function () {
    if (this.disabled) return;
    var i = Util.idxFromName(this.name, "Process", "FlNotification"); if (i == null) return;
    var cd = $("input[name='Process[" + i + "].CdProcess']").val() || "";
    emitToApp("08", { CD_PROCESS: cd, FL_NOTI: $(this).prop("checked") ? "1" : "0" });
});

// 09: 工程 担当顧客のみ(FlOwnAssignedOnly) トグル
$(document).on("change", "input[type='checkbox'][name^='Process'][name$='.FlOwnAssignedOnly']", function () {
    if (this.disabled) return;
    var i = Util.idxFromName(this.name, "Process", "FlOwnAssignedOnly"); if (i == null) return;
    var cd = $("input[name='Process[" + i + "].CdProcess']").val() || "";
    emitToApp("09", { CD_PROCESS: cd, FL_OWNASGONLY: $(this).prop("checked") ? "1" : "0" });
});

// 10: 工程 参照のみ(FlReference) トグル
$(document).on("change", "input[type='checkbox'][name^='Process'][name$='.FlReference']", function () {
    if (this.disabled) return;
    var i = Util.idxFromName(this.name, "Process", "FlReference"); if (i == null) return;
    var cd = $("input[name='Process[" + i + "].CdProcess']").val() || "";
    emitToApp("10", { CD_PROCESS: cd, FL_REFERENCE: $(this).prop("checked") ? "1" : "0" });
});

// 11: 工程 表示件数(参照のみ) NoReference 入力
$(document).on("change blur", "input[name^='Process'][name$='.NoReference']", function () {
    if (this.disabled) return;
    var i = Util.idxFromName(this.name, "Process", "NoReference"); if (i == null) return;
    var cd = $("input[name='Process[" + i + "].CdProcess']").val() || "";
    var val = ($.trim($(this).val() || "").match(/^\d+$/) ? $(this).val() : "0");
    emitToApp("11", { CD_PROCESS: cd, NO_REFERENCE: val });
});

// 12: 工程 サービスモード(FlService) トグル
$(document).on("change", "input[type='checkbox'][name^='Process'][name$='.FlService']", function () {
    if (this.disabled) return;
    var i = Util.idxFromName(this.name, "Process", "FlService"); if (i == null) return;
    var cd = $("input[name='Process[" + i + "].CdProcess']").val() || "";
    emitToApp("12", { CD_PROCESS: cd, FL_SERVICE: $(this).prop("checked") ? "1" : "0" });
});

// 13: 工程 表示件数(送迎) NoSendoff 入力
$(document).on("change blur", "input[name^='Process'][name$='.NoSendoff']", function () {
    if (this.disabled) return;
    var i = Util.idxFromName(this.name, "Process", "NoSendoff"); if (i == null) return;
    var cd = $("input[name='Process[" + i + "].CdProcess']").val() || "";
    var val = ($.trim($(this).val() || "").match(/^\d+$/) ? $(this).val() : "0");
    emitToApp("13", { CD_PROCESS: cd, NO_SENDOFF: val });
});

// 15: 店内エリア 選択(FlSelection) トグル
$(document).on(
    "change",
    "input[type='checkbox'][name^='TAreaInfo'][name$='.FlSelection']",
    function () {
        if (this.disabled) return;
        var i = Util.idxFromName(this.name, "TAreaInfo", "FlSelection");
        if (i == null) return;
        $("input[type='checkbox'][name='TAreaInfo[" + i + "].FlWorkNotiection']").prop("checked", $(this).prop("checked"));
        var cd = $("input[name='TAreaInfo[" + i + "].CdTarea']").val() || "";
        var fl = $(this).prop("checked") ? "1" : "0";
        var flw = $("input[type='checkbox'][name='TAreaInfo[" + i + "].FlWorkNotiection']").prop("checked") ? "1" : "0";
        emitToApp("15", { CD_TAREA: cd, FL_SELECT: fl });
        emitToApp("16", { CD_TAREA: cd, FL_WORKNOTI: flw });
    }
);

// 16: 店内エリア 作業通知(FlWorkNotiection) トグル
$(document).on(
    "change",
    "input[type='checkbox'][name^='TAreaInfo'][name$='.FlWorkNotiection']",
    function () {
        if (this.disabled) return;
        var i = Util.idxFromName(this.name, "TAreaInfo", "FlWorkNotiection");
        if (i == null) return;
        var cd = $("input[name='TAreaInfo[" + i + "].CdTarea']").val() || "";
        var fl = $(this).prop("checked") ? "1" : "0";
        emitToApp("16", { CD_TAREA: cd, FL_WORKNOTI: fl });
    }
);

// 17: 店内エリア 店内移動通知(FlFlorMove) トグル
$(document).on(
    "change",
    "input[type='checkbox'][name^='TAreaInfo'][name$='.FlFlorMove']",
    function () {
        if (this.disabled) return;
        var i = Util.idxFromName(this.name, "TAreaInfo", "FlFlorMove");
        if (i == null) return;
        var cd = $("input[name='TAreaInfo[" + i + "].CdTarea']").val() || "";
        var fl = $(this).prop("checked") ? "1" : "0";
        emitToApp("17", { CD_TAREA: cd, FL_FLOORMOVE: fl });
    }
);

// 18: 通知リスト 選択(FlSelect) トグル
$(document).on(
    "change",
    "input[type='checkbox'][name^='WorkNotificationWatchDisplaySelection'][name$='.FlSelect']",
    function () {
        if (this.disabled) return;
        var i = Util.idxFromName(this.name, "WorkNotificationWatchDisplaySelection", "FlSelect");
        if (i == null) return;
        var cd = $("input[name='WorkNotificationWatchDisplaySelection[" + i + "].CdWorkNoti']").val() || "";
        var fl = $(this).prop("checked") ? "1" : "0";
        emitToApp("18", { CD_WORKNOTI: cd, FL_SELECT: fl });
    }
);

// 19: 通知リスト サービス(SMB)(FlSmbServ) トグル
$(document).on(
    "change",
    "input[type='checkbox'][name^='WorkNotificationWatchDisplaySelection'][name$='.FlSmbServ']",
    function () {
        if (this.disabled) return;
        var i = Util.idxFromName(this.name, "WorkNotificationWatchDisplaySelection", "FlSmbServ");
        if (i == null) return;
        var cd = $("input[name='WorkNotificationWatchDisplaySelection[" + i + "].CdWorkNoti']").val() || "";
        var fl = $(this).prop("checked") ? "1" : "0";
        emitToApp("19", { CD_WORKNOTI: cd, FL_SMBSERV: fl });
    }
);

// 20: 通知リスト 洗車のみ(FlWash) トグル
$(document).on(
    "change",
    "input[type='checkbox'][name^='WorkNotificationWatchDisplaySelection'][name$='.FlWash']",
    function () {
        if (this.disabled) return;
        var i = Util.idxFromName(this.name, "WorkNotificationWatchDisplaySelection", "FlWash");
        if (i == null) return;
        var cd = $("input[name='WorkNotificationWatchDisplaySelection[" + i + "].CdWorkNoti']").val() || "";
        var fl = $(this).prop("checked") ? "1" : "0";
        emitToApp("20", { CD_WORKNOTI: cd, FL_WASH: fl });
    }
);

// 21: 通知リスト 担当顧客のみ通知(FlOwnAsgOnly) トグル
$(document).on(
    "change",
    "input[type='checkbox'][name^='WorkNotificationWatchDisplaySelection'][name$='.FlOwnAsgOnly']",
    function () {
        if (this.disabled) return;
        var i = Util.idxFromName(this.name, "WorkNotificationWatchDisplaySelection", "FlOwnAsgOnly");
        if (i == null) return;
        var cd = $("input[name='WorkNotificationWatchDisplaySelection[" + i + "].CdWorkNoti']").val() || "";
        var fl = $(this).prop("checked") ? "1" : "0";
        emitToApp("21", { CD_WORKNOTI: cd, FL_OWNASGONLY: fl });
    }
);

// 23: 通知受信カメラ(FlSelection) トグル
$(document).on(
    "change",
    "input[type='checkbox'][name^='GateCameraData'][name$='.FlSelection']",
    function () {
        if (this.disabled) return;
        var j = Util.idxFromName(this.name, "GateCameraData", "FlSelection");
        if (j == null) return;

        var cd = $("input[name='GateCameraData[" + j + "].CdGcamera']").val() || "";
        var fl = $(this).prop("checked") ? "1" : "0";

        emitToApp("23", { CD_GCAMERA: cd, FL_SELECT: fl });
    }
);

// 25: アップデートボタン
$(document).on("click", ".update-button", function (e) {
    e.preventDefault();
    emitToApp("25");
});

// サーバ保存トリガ
$(document).on("change", "input[type='checkbox'][name^='Process[']", saveProcess);
$(document).on("blur change", "input[name^='Process'][name$='.NoReference'], input[name^='Process'][name$='.NoSendoff']", saveProcess);
$(document).on("change", "input[type='checkbox'][name^='InitialDisplay'][name$='.FlDefault']", saveProcess);
$(document).on("change", "input[type='checkbox'][name^='TAreaInfo[']", saveArea);
$(document).on("change", "input[type='checkbox'][name^='WorkNotificationWatchDisplaySelection[']", saveWorkNoti);
$(document).on("change", "input[type='checkbox'][name^='GateCameraData'][name$='.FlSelection']", saveGateCam);



/* ---------- 8) 初回イベント通知 ---------- */
$(function () {
    setTimeout(function () {
        // 01～06 : 表示項目選択 / 初期表示画面設定 / 店内管理表示項目選択 / 通知リスト通知項目選択 / 通知受診カメラ選択 / 詳細並び順選択
        emitToApp("01", { STEP_INFO: buildStepInfoList() });
        emitToApp("02", { INITIALDISPLAY_INFO: buildInitialDisplayInfoList() });
        emitToApp("03", { VISITPURPOSE_INFO: buildVisitpurposeInfoList() });
        emitToApp("04", { WORKPUSH_INFO: buildWorkpushInfoList() });
        emitToApp("05", { GATECAMERA_INFO: buildGatecameraInfoList() });
        emitToApp("06", { SORT_INFO: buildSortInfoList() });
    }, 0);
});



/* ---------- 9) 共通ログアウト ---------- */
$(document).ready(function () {

    // OKボタン押下時の処理
    okBtn = function () {
        // iPhone側に渡すパラメータ
        var parameter = {
            "CD_ACTION": "99"
        }
        if (window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.ToApp) {
            // iPhone側でログアウトポップアップ表示
            window.webkit.messageHandlers.ToApp.postMessage(parameter);
        }
    };

    // ログアウト押下時処理
    $(".logout").on("click", function () {
        const message = $(this).data("message");
        // ログアウトポップアップ表示
        SC9L09916.Show("ログアウト", message, okBtn);
    });
});
