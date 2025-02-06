//
// SRC_VERSION=00.01.00
// 作成者：NTPS 伊藤
// 作成日：2017/03/24
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017/03/24       NTPS 伊藤        新規作成
//

"use strict"

/**
 *グローバル変数
 */

// 画面処理
var L30333
// ビジネスロジック
var L30333Biz
// 画面データモデル
var L30333Model
// 定数
var L30333Const

(function () {
    L30333Const = {
        C_CLASS_CHIP: 'L30337-divChip',
        /**
         * スクロール可能要素クラス名
         */
        C_CLASS_SCROLLABLE: 'chip-scrollable',

        C_CHIP_MAIN: 1,
        C_CHIP_COPY: 2,

        DRAG_DISTANCE: 30,  // ドラッグ開始と判定するまでの移動量

        PRIVATE_ROOM_RESERV: '.L30333-private-room-frame', // 個室予約情報クラス名

        NO_DATA: '該当する情報が存在しません', // 検索件数0件のエラーメッセージ

        ERR_MSG: 'お客様検索に失敗しました。', // 検索失敗時のエラーメッセージ

        /**
         * SCエリア表示区分
         */
        SC_SHOW_KB: {
            ON: '1',
            OFF: '0',
        },

        SC_CHIP: ".divScName",                  // SCチップタグのターゲット

        SC_STATUS: ".divScStatus",              // SCステータスのターゲット

        SC_AREA_STATUS: {
            CLOSE: 0,
            MIN: 1,
            FULL: 2,
        },

        // ajax通信時のtextStatusの値でエラー判別する際に使用
        ERROR_TYPE: {
            TIMEOUT: 'timeout',
            AUTH_TIMEOUT: 'parsererror',
        },

        // ajax通信時の返却値の判別に使用
        RESULT_CODE: {
            DB_DUPLICATE: -2,                   // 一意制約違反(ORA-00001)発生時
        },

        // AJAXのレスポンスがログイン画面HTMLかチェックする際に用いるセレクター
        LOGIN_HTML_CHK_SLCTR: '#loginInputArea',
    }

    //
    L30333Model = {
        Setting: {
            CdKaisya: '',
            CdTenpo: '',
            Floor: '01',
            AutoRefreshInterval: 10,
            WashManage: '',
            KbShowSC: '0',

            // アクションパス保持用
            Action: {
                GET_CHIP_DATA: '',
                MOVE_AREA: '',
                MOVE_TABLE: '',
                REGIST_OUTSIDE: '',
                COPY: '',
                MERGE: '',
                GET_ERROR_MESSAGE: ''

            }
        },

        DragMode: 'Move',

        _autoRefreshTimer: null,

        // 検索顧客情報
        SearchInfo: {},

        // 選択顧客情報
        SearchCustomerInfo: {
            rttId: '',
            chipNo: '',
            floorCd: '',
            url: ''
        },

        /* SC応対対象 */
        SCTarget: [],

        /**
         * SCフローティング　開閉状態
         * 0: Close, 1: Min, 2: FullOpen
         */
        SCOpenseq: 0,

        /* ドラッグデータ */
        DragScData: {
            ScCode: "",
        },
    }

    //
    L30333 = {
        FUNC_ID: "SC9L30333",

        //スクロール設定値
        moveY: 120,

        /**
         * 自動更新切り替え
         */
        toggleAutoRefresh: function () {
            if (L30333Model._autoRefreshTimer == null) {
                L30333Model._autoRefreshTimer = setInterval(function () {
                    L3Common.Loading()

                    // おもてなし-1018対応
                    var beforeRemoveCnt = $('.L30337-chip-wrap').length;
                    $('.L30337-chip-wrap').remove();
                    var afterRemoveCnt = $('.L30337-chip-wrap').length;

                    if (afterRemoveCnt != 0) {
                        // 削除を別の方法でリトライ
                        var myChips = document.querySelectorAll('div.L30337-chip-wrap');
                        Array.prototype.forEach.call(myChips, function (elm) {
                            elm.parentNode.removeChild(elm);
                        });
                    }

                    var p = L30333.loadAllVisitor()
                    p.done(function () {
                        if (L30333Model.SearchCustomerInfo.rttId !== "" &&
                            L30333Model.SearchCustomerInfo.chipNo !== "") {
                            L30333.highlightChip()
                        }
                        L3Common.LoadComplete()
                    })
                }, L30333Model.Setting.AutoRefreshInterval * 60 * 1000);
            }
            else {
                clearInterval(L30333Model._autoRefreshTimer)
                L30333Model._autoRefreshTimer = null
            }
        },

        /**
         * メモ入力ポップアップ表示
         * @param {number} id - 来店通知ID
         * @param {number} cstmr - 名義人顧客ID
         * @param {number} vcl - 車両ID
         */
        showMemoPopup: function (id, cstmr, vcl) {
            gPushQueue.StopMonitor()
            SC9L00248.Show(id, cstmr, vcl,
                function () {
                },
                function () {
                    gPushQueue.StartMonitor()
                },
                function () {
                    gPushQueue.StartMonitor()
                })
        },

        /**
         * チップ要素取得
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @return {jQuery.Element}
         */
        getChipElement: function (rttId, chipNo) {
            return $(L3Common.formatString('.L30337-chip-wrap:has(.{0}[data-id="{1}"][data-chip-no="{2}"])', L30333Const.C_CLASS_CHIP, rttId, chipNo))
        },

        /**
         * チップ要素取得
         * @param {number} rttId - 来店通知ID
         * @return {jQuery.Element}
         */
        getChipElements: function (rttId) {
            return $(L3Common.formatString('.L30337-chip-wrap:has(.{0}[data-id="{1}"])', L30333Const.C_CLASS_CHIP, rttId))
        },

        /**
         * エリア要素取得
         * @param {string} areaCd - 店内エリアコード
         * @return {jQuery.Element}
         */
        getAreaElement: function (areaCd) {
            return $(L3Common.formatString('.area[data-area-id="{0}"]', areaCd))
        },

        /**
         * テーブル要素取得
         * @param {string} areaCd - 店内エリアコード
         * @param {string} tableNo
         * @return {jQuery.Element}
         */
        getTableElement: function (areaCd, tableNo) {
            return $(L3Common.formatString('.area[data-area-id="{0}"] .table[data-table-id="{1}"]', areaCd, tableNo))
        },

        /**
         * 来店通知ID取得
         */
        getRttID: function (selector) {
            return selector.data('id')
        },

        /**
         * チップNo取得
         */
        getChipNo: function (selector) {
            return selector.data('chip-no')
        },

        /**
         * 店内エリアコード取得
         * @param {jQuery} area - エリア要素
         */
        getAreaCd: function (area) {
            if (L3Common.isNullOrEmpty(area))
                return ''
            return area.data('area-id')
        },

        /**
         * 店内エリア区分取得
         * @param {jQuery} area - エリア要素
         */
        getAreaKb: function (area) {
            if (L3Common.isNullOrEmpty(area))
                return ''
            return area.attr('data-area-category')
        },

        /**
         * 店内エリア呈茶アラート区分
         * @param {jQuery} area - エリア要素
         */
        getTeicyaAlertKb: function (area) {
            if (L3Common.isNullOrEmpty(area))
                return ''
            return area.attr('data-area-teaaleart')
        },

        /**
         * 店内エリア呈茶同一エリア区分
         * @param {jQuery} area - エリア要素
         */
        getTeicyaAreaKb: function (area) {
            if (L3Common.isNullOrEmpty(area))
                return ''
            return area.attr('data-area-teicyaarea')
        },

        /**
         * テーブルNo取得
         * @param {jQuery} tbl - エリアテーブル要素
         */
        getTableNo: function (tbl) {
            if (L3Common.isNullOrEmpty(tbl))
                return ''
            return tbl.data('table-id')
        },

        /**
         */
        getButtonAreaCd: function (btn) {
            if (L3Common.isNullOrEmpty(btn))
                return ''
            return btn.data('area-id')
        },

        /**
         */
        getButtonFloorCd: function (btn) {
            if (L3Common.isNullOrEmpty(btn))
                return ''
            return btn.data('floor-id')
        },

        /**
         * チップ削除
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        removeChip: function (rttId, chipNo) {
            if (L3Common.isNullOrEmpty(chipNo)) {
                var chip = L30333.getChipElements(rttId)
                $(chip.draggable('instance')).draggable('destroy')
                chip.remove()
            }
            else {
                var item = L30333.getChipElement(rttId, chipNo)
                $(item.draggable('instance')).draggable('destroy')
                item.remove()
            }
        },

        /**
         * チップソート
         * @param {string} areaCd - 店内エリアコード
         * @param {string} tableNo - テーブルNo
         */
        sortLocalChip: function (areaCd, tableNo) {
            var root = null
            if (L3Common.isNullOrEmpty(tableNo) || tableNo == '') {
                root = L30333.getAreaElement(areaCd).find('.area-chips')
            }
            else {
                root = L30333.getTableElement(areaCd, tableNo)
            }

            // ソート不要
            if (root.find('.L30337-chip-wrap').length < 2)
                return

            var chips = root.find('.L30337-chip-wrap').detach()

            chips.sort(function (a, b) {
                a = $(a).find('.' + L30333Const.C_CLASS_CHIP)[0]
                b = $(b).find('.' + L30333Const.C_CLASS_CHIP)[0]

                // 検知日時を比較
                var aKentiTime = a.getAttribute('data-kenti-time')
                var bKentiTime = b.getAttribute('data-kenti-time')
                if (aKentiTime != bKentiTime) {
                    return (new Date(aKentiTime)).getTime() -
                        (new Date(bKentiTime)).getTime()
                }

                // チップ区分を比較
                var aKbChip = a.getAttribute('data-chip-type')
                var bKbChip = b.getAttribute('data-chip-type')
                return aKbChip - bKbChip;
            })

            chips.appendTo(root)
        },

        /**
         * 警告表示切替
         * @param {number} id - 来店通知ID
         * @param {number} no - チップNo
         * @param {number} state - 警告状態
         */
        setWarning: function (id, no, state) {
            switch (parseInt(state)) {
                case 2:
                    L30337.setCheckWarning(id, no, parseInt(state) + 2)
                    break;

                default:
                    L30337.setCheckWarning(id, no, parseInt(state) + 1)
                    break;
            }
        },

        /**
         * チップのイベントを初期化
         * @param {jQuery.Element} wrap - チップ格納要素(L30337-chip-wrap)
         */
        resetChipEvent: function (wrap) {
            var chip = wrap.find('.L30337-divChip')
            L30333.setDraggable(chip)
            wrap.find('.L30337-divChip[data-chip-type="1"]').each(function (index, element) {
                L30333.setDroppable(element)
            })

            // 付箋ドラッグイベント初期化
            var tags = wrap.find('.L30337-tag')
            tags.draggable({
                appendTo: 'body',
                cursor: 'move',
                helper: 'clone',
                scroll: false,
                opacity: 0.5,
                distance: L30333Const.DRAG_DISTANCE,  // ドラッグ開始と判定するまでの移動量
                zIndex: 20,
                start: function (event, ui) {
                    if (ui.helper.hasClass('L30337-tag-small'))
                        ui.helper.width(135)

                    // 付箋ドラッグ開始時処理
                    L30336.toDustBox()

                    gPushQueue.StopMonitor();
                },
                stop: function (event, ui) {
                    L30336.toLabel()

                    gPushQueue.StartMonitor();
                }
            })

            L30337.resetChipEvent()
            L30333.checkAllScrollButton()
        },

        /**
         * 戻り時間入力ダイアログを表示
         * @param {Date} defaultDispDateTime - 初期表示日時
         */
        openReturnTimeInputDlg: function (aDate, aTime) {
            var p = new $.Deferred()
            var dlg = SC9L30339.openUnSelectTimeDialog(
                '戻り時間入力',
                aDate,
                aTime,
                'キャンセル',
                '決定',
                function () {
                    p.reject()
                },
                function () {
                    var ret = SC9L30339.getUnSelectDateTimeValue();
                    L30333.date = ret.dt
                    L30333.time = ret.tm
                    p.resolve()
                },
                'drumroll',
                15,
                0,
                0)
            return p
        },

        /**
         * 同伴者リスト取得
         * @param {number} id - 来店通知ID
         * @param {number} no - チップNo
         * @param {number} ar - 店内エリアコード
         * @param {number} ak - 店内エリア区分
         * @param {number} tb - テーブルNo
         */
        getCompanionView: function (id, no, ar, ak, tb) {
            var p = L3Common.getPartialView(L30333Model.Setting.Action.GET_COMPANION_DATA,
                {
                    rttId: id,
                    chipNo: no
                },
                function (response) {
                    // ajaxレスポンスがログイン画面の場合は
                    // ダイアログ表示してログイン画面へ遷移させる
                    if (L30333Biz.isLoginHTML(response)) {
                        alert(L30333Model.ErrMsg['MSG30333023']);
                        L30333Biz.transitionToLogin();
                        return;
                    }
                    var elm = $($.parseHTML($.trim(response)))
                    if (elm.hasClass('L30337-divCompanionList')) {
                        var list = $(L3Common.formatString('.L30337-divCompanionList[data-id="{0}"][data-chip-no="{1}"]', id, no))

                        // 存在チェック
                        if (list.length > 0) {
                            list.remove()
                        }
                        list = $('body').append(elm)

                        var images = list.find('img.L30337-imgCompanionIcon')
                        if (images.length > 0) {
                            images.draggable({
                                cursor: 'copy',
                                helper: 'clone',
                                scroll: false,
                                zIndex: 20,
                                distance: L30333Const.DRAG_DISTANCE,  // ドラッグ開始と判定するまでの移動量
                                start: function (event, ui) {
                                    L30337Model.draggingData.id = id
                                    L30337Model.draggingData.chipNo = no
                                    L30337Model.draggingData.customerNo = $(event.target).data('customer-no')
                                    var dd = $(event.target)
                                    L30337Model.draggingData.areaCode = ar
                                    L30337Model.draggingData.areaKb = ak
                                    L30337Model.draggingData.tableNo = tb
                                    gPushQueue.StopMonitor()
                                },
                                stop: function (event, ui) {
                                    L30337Model.draggingData = {}
                                    gPushQueue.StartMonitor()
                                }
                            })
                            L30337.resetChipEvent()
                        }
                    }
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333029'], XMLHttpRequest, textStatus, errorThrown);
                    return;
                })
            return p
        },

        /**
         * 来店者情報取得
         */
        loadAllVisitor: function () {
            var p = new $.Deferred();

            var url = L30333Model.Setting.Action.GET_ALL_VISITOR;
            var param = {
                floorCd: L30333Model.Setting.Floor
            };
            // 部分ビュー取得
            L3Common.getPartialView(url, param,
                function (data) {
                    // ajaxレスポンスがログイン画面の場合は
                    // ダイアログ表示してログイン画面へ遷移させる
                    if (L30333Biz.isLoginHTML(data)) {
                        alert(L30333Model.ErrMsg['MSG30333023']);
                        L30333Biz.transitionToLogin();
                        return;
                    }
                    var chips = $($.parseHTML(data.trim())).filter('.L30337-chip-wrap')
                    // 各チップを表示エリアに振り分け
                    $.each(chips, function (index, element) {
                        var attr = L30337.getChipCustomAttributes($(element).find('.L30337-divChip'))
                        if (L3Common.isNullOrEmpty(attr.tableNo) || attr.tableNo == "") {
                            L30333.getAreaElement(attr.areaCode).find('.area-chips').append(element)
                        }
                        else {
                            L30333.getTableElement(attr.areaCode, attr.tableNo).append(element)
                        }
                        var tag = $(element).find('.L30337-tag-body, .L30337-tag-small-body')
                        if (tag.length > 0) {
                            L3Common.clampString(tag[0])
                        }
                    })
                    // チップの並び替え
                    $('.area').each(function (index, element) {
                        var sel = $(element)
                        var a = L30333.getAreaCd(sel)
                        if (sel.data('disp-capa-mode') != '0') {
                            $.each(sel.find('.table'), function (j, elm) {
                                var tableNo = $(elm).data('table-id')
                                L30333.sortLocalChip(a, tableNo)
                            })
                        }
                        else {
                            L30333.sortLocalChip(a)
                        }
                    })
                    // ドラッグイベント初期化
                    L30333.resetChipEvent($('.L30337-chip-wrap'))

                    L30333.displayPrivateRoomReserv()

                    // 全チップを配置したら完了とする
                    p.resolve()
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    L30333.aJaxErrChipDataFail(XMLHttpRequest, textStatus, errorThrown, 'loadAllVisitor', url, param);
                    p.reject();
                })
            return p
        },

        /**
         * 来店単位情報取得
         * @param {number} rttId
         */
        loadVisitorGroup: function (rttId) {
            var p = new $.Deferred();
            if (L3Common.isNullOrEmpty(rttId)) {
                p.resolve();
                return p;
            }

            var url = L30333Model.Setting.Action.GET_VISITOR_GROUP;
            var param = {
                rttId: rttId
            };
            // 部分ビュー取得
            L3Common.getPartialView(url, param,
                function (data) {
                    // ajaxレスポンスがログイン画面の場合は
                    // ダイアログ表示してログイン画面へ遷移させる
                    if (L30333Biz.isLoginHTML(data)) {
                        alert(L30333Model.ErrMsg['MSG30333023']);
                        L30333Biz.transitionToLogin();
                        return;
                    }
                    var chips = $($.parseHTML(data)).filter('.L30337-chip-wrap')
                    // 各チップを更新
                    $.each(chips, function (index, element) {
                        var attr = L30337.getChipCustomAttributes($(element).find('.' + L30333Const.C_CLASS_CHIP))
                        var chip = L30333.getChipElement(attr.id, attr.chipNo)
                        if (chip.length > 0) {
                            chip[0].outerHTML = element.outerHTML
                        }
                        var tag = L30333.getChipElement(attr.id, attr.chipNo).find('.L30337-tag-body, .L30337-tag-small-body')
                        if (tag.length > 0) {
                            L3Common.clampString(tag[0])
                        }
                        if (attr.id == L30333Model.SearchCustomerInfo.rttId && attr.chipNo == L30333Model.SearchCustomerInfo.chipNo) {

                            // 対象のチップを強調表示する
                            L30333.highlightChip();
                        }
                    })
                    // チップの並び替え
                    $('.area').each(function (index, element) {
                        var sel = $(element)
                        var a = L30333.getAreaCd(sel)
                        if (sel.data('disp-capa-mode') == '1') {
                            var tableNo = sel.find('.table').data('table-id')
                            L30333.sortLocalChip(a, tableNo)
                        }
                        else {
                            L30333.sortLocalChip(a)
                        }
                    })
                    // ドラッグイベント初期化
                    L30333.resetChipEvent($('.L30337-chip-wrap'))

                    // 全チップを配置したら完了とする
                    p.resolve()
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    L30333.aJaxErrChipDataFail(XMLHttpRequest, textStatus, errorThrown, 'loadVisitorGroup', url, param);
                    p.reject();
                })
            return p
        },

        /**
         * テーブル単位更新
         * @param {string} areaCd - 店内エリアコード
         * @param {string} tableNo - テーブルNo
         */
        loadVisitorTable: function (areaCd, tableNo) {
            if (L3Common.isNullOrEmpty(areaCd) || L3Common.isNullOrEmpty(tableNo)) {
                var p = new $.Deferred()
                p.resolve()
                return p
            }

            var url = L30333Model.Setting.Action.GET_TABLE_DATA;
            var param = {
                areaCd: areaCd,
                tableId: tableNo
            };
            // 部分ビュー取得
            var p = L3Common.getPartialView(url, param,
                function (data) {
                    // ajaxレスポンスがログイン画面の場合は
                    // ダイアログ表示してログイン画面へ遷移させる
                    if (L30333Biz.isLoginHTML(data)) {
                        alert(L30333Model.ErrMsg['MSG30333023']);
                        L30333Biz.transitionToLogin();
                        return;
                    }

                    var chips = $($.parseHTML(data)).find('.L30337-chip-wrap')
                    var table = $(L3Common.formatString('.area[data-area-id="{0}"] .table[data-table-id="{1}"]', areaCd, tableNo))

                    var beforeRemoveCnt = table.find('.L30337-chip-wrap').length;
                    table.find('.L30337-chip-wrap').remove()
                    var afterRemoveCnt = table.find('.L30337-chip-wrap').length;

                    // おもてなし-1018 調査用にログを埋め込む
                    if (afterRemoveCnt != 0) {
                        var countErrorObj = { "method": "loadVisitorTable", "code": "おもてなし-1018", "type": "remove fail", "beforeRemoveCnt": beforeRemoveCnt, "afterRemoveCnt": afterRemoveCnt };
                        Common.errorLog(JSON.stringify(countErrorObj));

                        // 削除を別の方法でリトライ
                        var tableCss = L3Common.formatString('.area[data-area-id="{0}"] .table[data-table-id="{1}"]', areaCd, tableNo);
                        var table2 = document.querySelector(tableCss);
                        var myChips = table2.querySelectorAll('div.L30337-chip-wrap');
                        Array.prototype.forEach.call(myChips, function (elm) {
                            elm.parentNode.removeChild(elm);
                        });

                        var table3 = $(L3Common.formatString('.area[data-area-id="{0}"] .table[data-table-id="{1}"]', areaCd, tableNo))
                        var afterRemoveCnt2 = table3.find('.L30337-chip-wrap').length;
                        if (afterRemoveCnt2 != 0) {
                            var countErrorObj = { "method": "loadVisitorTable", "code": "おもてなし-1018", "type": "remove retry fail", "beforeRemoveCnt": beforeRemoveCnt, "afterRemoveCnt2": afterRemoveCnt2 };
                            Common.errorLog(JSON.stringify(countErrorObj));
                        }
                    }

                    $.each(chips, function (index, elm) {
                        $(elm).appendTo(table)
                        L3Common.clampString($(elm).find('.L30337-tag-body, .L30337-tag-small-body'))
                        L30333.resetChipEvent($(elm))
                    })

                    // おもてなし-1018 調査用にログを埋め込む
                    var cdRttChipNoList = {};
                    var newChips = table.find('.L30337-chip-wrap');
                    $.each(newChips, function (index, element) {
                        var chipDetail = $(element).find('.L30337-divChip');
                        if (0 < chipDetail.length) {
                            var key = (chipDetail).data("id") + "_" + $(chipDetail).data("chip-no");
                            if (cdRttChipNoList.hasOwnProperty(key)) {
                                cdRttChipNoList[key] += 1;
                            } else {
                                cdRttChipNoList[key] = 1;
                            }
                        }
                    });
                    $.each(cdRttChipNoList, function (key, value) {
                        // 同じ来店通知ID && 同じチップNO のチップが2つ以上ある場合
                        if (2 <= value) {
                            var errorObject = { "method": "loadVisitorTable", "code": "おもてなし-1018", "type": "same chip" };
                            errorObject["cdRttChipNoList"] = cdRttChipNoList;
                            var logResData = data.replace(/</g, "&lt;");
                            logResData = logResData.replace(/>/g, "&gt;");
                            logResData = logResData.replace(/ +/g, " ");
                            errorObject["data"] = logResData;
                            Common.errorLog(JSON.stringify(errorObject));
                            return false;
                        }
                    });

                    L30333.sortLocalChip(areaCd, tableNo)
                    L30333.checkAllScrollButton()
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    L30333.aJaxErrChipDataFail(XMLHttpRequest, textStatus, errorThrown, 'loadVisitorTable', url, param);
                })
            return p
        },

        /**
         * ドラッグイベント設定
         * @param {jQuery.Element} selector - チップ本体要素(L30337-divChip)
         */
        setDraggable: function (selector) {
            selector.draggable({
                appendTo: 'body',
                cursor: 'move',
                helper: 'clone',
                containment: 'window',
                distance: L30333Const.DRAG_DISTANCE,  // ドラッグ開始と判定するまでの移動量
                scroll: false,
                zIndex: 200,
                start: function (event, ui) {
                    var model = L30337.getChipCustomAttributes($(event.target))
                    L30337Model.draggingData = model
                    gPushQueue.StopMonitor()

                    //RFIDを持っている場合はアイコンをゴミ箱にする
                    if (model.RFID) {
                        L30336.toDustBoxRFID()
                    }
                },
                stop: function (event, ui) {
                    gPushQueue.StartMonitor()

                    //RFIDアイコンをもとに戻す
                    L30336.toLabelRFID()
                }
            })
        },

        /**
         * チップドラッグイベントハンドラ
         * @param {jQuery.Event} event
         * @param {jQuery.UIHelper} ui
         */
        onChipDrop: function (event, ui) {
            var chip = $(event.target)
            var attr = L30337.getChipCustomAttributes(chip)

            if (ui.helper.hasClass('L30336-memo')) {
                // メモ入力画面表示
                var attrs = L30337.getChipCustomAttributes($(event.target))

                if (attrs.chipType == '1') {
                    var id = attrs.id
                    var cstmr = attrs.mCustomerNo
                    var vcl = attrs.vehicleId

                    L30333.showMemoPopup(id, cstmr, vcl)
                    return
                }
                else {
                    return
                }
            }

            //RFIDタグ割り付けポップアップ
            if (ui.helper.hasClass('L30336-rfid')) {

                //対象のお客様チップがRFID割り当て済みであれば何もしない
                //洗車目的ではない場合は何もしない
                if (attr.RFID || (attr.const_PurposeCode_Wash != attr.PurposeCode)){
                    return;
                }

                $.when(
                    // 
                    L30333Biz.ShowRFID(attr.id)

                ).done(function (data) {

                    // ajaxレスポンスがログイン画面の場合は
                    // ダイアログ表示してログイン画面へ遷移させる
                    if (L30333Biz.isLoginHTML(data)) {
                        alert(L30333Model.ErrMsg['MSG30333023']);
                        L30333Biz.transitionToLogin();
                        return;
                    }
                    if (data == 1) {
                        //割り当て可能タグなし
                        L30333Biz.aJaxErrData(L30333Model.ErrMsg['MSG30333017']);
                        return;
                    } else if (data == -1) {
                        L30333Biz.aJaxErrData(L30333Model.ErrMsg['MSG30333018']);
                        return;
                    }
                    else if (data == -2) {
                        L30333Biz.aJaxErrData(L30333Model.ErrMsg['MSG30333019']);
                        return;
                    }


                    $("body").append(data);

                    L30918.openRFIDDialog(
                        "RFタグ割り付け",
                        function (mjTagInfo) {
                            //RFID登録処理
                            var ret = L3Common.post(L30333Model.Setting.Action.UPDATE_RFID,
                                {
                                    cdRtt: attr.id,
                                    mjTagInfo: mjTagInfo
                                });
                            ret.done(function (data) {
                                if (data == -1) {
                                    //エラー
                                    L30333Biz.aJaxErrData(L30333Model.ErrMsg['MSG30333015']);
                                }
                            }).fail(function (XMLHttpRequest, textStatus, errorThrown) {
                                // 不具合174_フォーム認証切れ検知除外対応
                                if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                    L30333Biz.aJaxErrAuthTimeout(textStatus);
                                    return;
                                }
                                L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333027'], XMLHttpRequest, textStatus, errorThrown);
                            })

                        },
                        function () {
                            L30918Biz.closeRFIDDlg();

                        }
                    );
                }).fail(function (XMLHttpRequest, textStatus, errorThrown) {
                    L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333026'], XMLHttpRequest, textStatus, errorThrown);
                })

                return;
            }

            if (ui.helper.hasClass('ScStaffChip') ||
                ui.helper.hasClass('ScDrags') ||
                ui.helper.hasClass('divScName')) {
                // SC紐づけ
                var scCode = L30333Model.DragScData.ScCode;
                L30333Biz.SetStaffBind(attr.id, L30333Model.SCTarget);
                L30333.scSelectClear();

            }


            // コピーチップ以外のチップにドロップした時
            if (ui.helper.hasClass(L30333Const.C_CLASS_CHIP) && L30333Model.DragMode != 'Merge') {
                // テーブル管理しているエリアへのドロップ処理
                if (chip.closest('.table').length > 0) {
                    L30333.onTableDrop(event, ui, chip.closest('.table'));
                }
                // テーブル管理していないエリアへのドロップ処理
                if (chip.closest('.area-chips').length > 0) {
                    L30333.onAreaChipsDrop(event, ui, chip.closest('.area-chips'));
                }
            }

            if (L30333Model.DragMode == 'Merge') {
                L3Common.openDialog('Confirm',
                    'コピーチップを統合しますか？',
                    function () {
                        var target = $(event.target)
                        L30333Biz.mergeChip(L30337Model.draggingData.id, L30337Model.draggingData.chipNo, attr.customerNo, attr.areaCode, attr.tableNo, L30337Model.draggingData.areaCode, L30337Model.draggingData.tableNo, L30333.getAreaKb(target.parents('.area')))
                    },
                    function () {
                        var target = $(event.target)
                        var id = L30337Model.draggingData.id
                        var no = L30337Model.draggingData.chipNo
                        var warningtype = L30337Model.draggingData.warningtype
                        var tsijiKb = L30337Model.draggingData.tsijiKb
                        var fteicyaflg = L30337Model.draggingData.fteicyaFlg
                        var fromArea = L30337Model.draggingData.areaCode
                        var fromAreaKb = L30337Model.draggingData.areaKb
                        var fromTable = L30337Model.draggingData.tableNo
                        var fromTeicyaAreaKb = L30337Model.draggingData.teicyaAreaKb
                        var fromTeicyaAlertKb = L30337Model.draggingData.teicyaAlertKb
                        var toArea = L30333.getAreaCd(target.parents('.area'))
                        var toAreaKb = L30333.getAreaKb(target.parents('.area'))
                        var toTeicyaAreaKb = L30333.getTeicyaAreaKb(target.parents('.area'))
                        var toTeicyaAlertKb = L30333.getTeicyaAlertKb(target.parents('.area'))

                        // お客様位置登録API実行
                        var tbl = chip.parents('.table')
                        if (tbl.length > 0) {
                            var toTable = L30333.getTableNo(tbl)
                            L30333Biz.moveTable(id, no, tsijiKb, warningtype, fteicyaflg, toArea, toAreaKb, toTable, toTeicyaAlertKb, toTeicyaAreaKb, fromArea, fromAreaKb, fromTable, fromTeicyaAlertKb, fromTeicyaAreaKb)
                        }
                        else {
                            L30333Biz.moveArea(id, no, tsijiKb, warningtype, fteicyaflg, toArea, toAreaKb, toTeicyaAlertKb, toTeicyaAreaKb, fromArea, fromAreaKb, fromTable, fromTeicyaAlertKb, fromTeicyaAreaKb)
                        }
                    },
                    true)
                L30333Model.DragMode = 'Move'
            }

            event.stopPropagation()
        },

        /**
         * チップのドロップイベント追加
         * @param {jQuery.Element} chip - チップ本体要素(L30337-divChip)
         */
        setDroppable: function (chip) {
            $(chip).droppable({
                accept: L3Common.formatString('.{0}, .L30336-memo, .L30336-rfid, .ScStaffChip, .ScDrags, .divScName', L30333Const.C_CLASS_CHIP),
                greeedy: false,
                tolerance: 'pointer',
                drop: L30333.onChipDrop,
                over: function (event, ui) {
                    if (L30337Model.draggingData.id == $(event.target).data('id') &&
                        L30337Model.draggingData.chipType == L30333Const.C_CHIP_COPY) {
                        L30333Model.DragMode = 'Merge'
                    }
                },
                out: function (event, ui) {
                    L30333Model.DragMode = 'Move'
                }
            })
        },

        /**
         * ポップアップを閉じる
         * @param {string} areaCd - 店内エリアコード
         */
        closePopup: function (areaCd) {
            var area = L30333.getAreaElement(areaCd).find('.L30337-divChip')
            area.each(function (index, element) {
                var attr = L30337.getChipCustomAttributes($(element))
                $(L3Common.formatString('.L30337-divCompanionList[data-id="{0}"]', attr.id)).hide()
            });
        },

        /**
         * テーブルへのドロップイベント
         */
        onTableDrop: function (event, ui, trgtElm) {
            var target = trgtElm || $(event.target)
            var id = L30337Model.draggingData.id
            var no = L30337Model.draggingData.chipNo
            var areaCd = L30333.getAreaCd(target.parents('.area'))
            var areaKb = L30333.getAreaKb(target.parents('.area'))
            var tableNo = L30333.getTableNo(target)
            var teicyaAlertKb = L30333.getTeicyaAlertKb(target.parents('.area'))
            var teicyaAreaKb = L30333.getTeicyaAreaKb(target.parents('.area'))
            var tsijiKb = L30337Model.draggingData.checkTeaTime
            var warningtype = L30337Model.draggingData.warningtype
            var fteicyaflg = L30337Model.draggingData.fteicyaFlg

            if (ui.helper.hasClass(L30333Const.C_CLASS_CHIP)) {
                // コピーチップが親チップへドロップされた場合はチップ本体のイベントに任せる
                if (L30333Model.DragMode == 'Move') {

                    if (areaCd != L30337Model.draggingData.areaCode ||
                        areaCd == L30337Model.draggingData.areaCode && tableNo != L30337Model.draggingData.tableNo)
                        L30333Biz.moveTable(id, no, tsijiKb, warningtype, fteicyaflg, areaCd, areaKb, tableNo, teicyaAlertKb, teicyaAreaKb,
                            L30337Model.draggingData.areaCode, L30337Model.draggingData.areaKb, L30337Model.draggingData.tableNo, L30337Model.draggingData.teicyaAlertKb, L30337Model.draggingData.teicyaAreaKb)
                }
            }
            else {
                // 写真ならコピー
                var cstmrId = L30337Model.draggingData.customerNo
                if (areaCd != L30337Model.draggingData.areaCode || tableNo != L30337Model.draggingData.tableNo) {
                    L30333Biz.copyChip(id, no, cstmrId, areaCd, tableNo, areaKb)
                }
            }

            event.stopPropagation()
        },

        /**
         * テーブル管理していないエリアへのドロップイベント設定
         */
        onAreaChipsDrop: function (event, ui, trgtElm) {
            var target = trgtElm || $(event.target)
            var id = L30337Model.draggingData.id
            var no = L30337Model.draggingData.chipNo
            var fromTeicyaAlertKb = L30337Model.draggingData.teicyaAlertKb
            var fromTeicyaAreaKb = L30337Model.draggingData.teicyaAreaKb
            var areaCd = L30333.getAreaCd(target.parents('.area'))
            var areaKb = L30333.getAreaKb(target.parents('.area'))
            var tableNo = L30337Model.draggingData.tableNo
            var teicyaAlertKb = L30333.getTeicyaAlertKb(target.parents('.area'))
            var teicyaAreaKb = L30333.getTeicyaAreaKb(target.parents('.area'))
            var tsijiKb = L30337Model.draggingData.checkTeaTime
            var warningtype = L30337Model.draggingData.warningtype
            var fteicyaflg = L30337Model.draggingData.fteicyaFlg


            if (ui.helper.hasClass(L30333Const.C_CLASS_CHIP)) {
                // コピーチップが親チップへドロップされた場合はチップ本体のイベントに任せる
                if (L30333Model.DragMode == 'Move') {

                    // チップなら移動
                    if (areaCd != L30337Model.draggingData.areaCode)
                        L30333Biz.moveArea(id, no, tsijiKb, warningtype, fteicyaflg, areaCd, areaKb, teicyaAlertKb, teicyaAreaKb,
                            L30337Model.draggingData.areaCode, L30337Model.draggingData.areaKb, tableNo, fromTeicyaAlertKb, fromTeicyaAreaKb)
                }
            }
            else {
                // 写真ならコピー
                var cstmrId = L30337Model.draggingData.customerNo
                if (areaCd != L30337Model.draggingData.areaCode) {
                    L30333Biz.copyChip(id, no, cstmrId, areaCd, null, areaKb)
                }
            }

            event.stopPropagation()
        },


        /**
         * RFIDへのドロップ処理
         */
        onRFIDDrop: function () {

            //チップにRFIDが付与されていない場合は処理を行わない
            var attr = L30337.getCustomAttributes(L30337Model.draggingData.id, L30337Model.draggingData.chipNo)

            if (!attr.RFID) {
                return;
            }


            L3Common.openDialog(
                'RFID紐づけ解除確認',
                'RFIDの紐づけを解除します。<br>よろしいですか？',
                function () {
                    var ret = L3Common.post(L30333Model.Setting.Action.DELETE_RFID,
                        {
                            cdRtt: L30337Model.draggingData.id
                        });

                    ret.done(function (data) {

                        if (data == -1) {
                            //エラー
                            L30333Biz.aJaxErrData(L30333Model.ErrMsg['MSG30333016']);
                        }

                    });
                    ret.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                        // 不具合174_フォーム認証切れ検知除外対応
                        if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                            L30333Biz.aJaxErrAuthTimeout(textStatus);
                            return;
                        }
                        L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333028'], XMLHttpRequest, textStatus, errorThrown);
                    });
                },
                function (data) {
                }
            )

        },

        /**
         * aJaxエラー時の処理
         * @param {string} msg
         */
        aJaxErrData: function (msg) {
            Common.errorLog(msg); // サーバーにエラーlog送信
            L3Common.ErrDailog(msg);
        },

        /**
         * aJaxエラー時の処理
         */
        aJaxErr: function (msg) {
            return function (XMLHttpRequest, textStatus, errorThrown) {
                if (XMLHttpRequest.readyState == 0 || XMLHttpRequest.status == 0)
                    return;

                var err = L3Common.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown);
                if (msg != undefined && msg != "") {
                    msg = msg + ":";
                }
                Common.errorLog(msg + err); // サーバーにエラーlog送信
            }
        },

        /**
         * aJaxエラー時の処理(ログレベル指定)
         */
        aJaxErrLogLevel: function (XMLHttpRequest, textStatus, errorThrown, logMsg, url, param, level, dialogMsg) {
            var detailLog = logMsg + ",";
            detailLog += L3Common.getAjaxErrorMessageDetail(XMLHttpRequest, textStatus, errorThrown, url, JSON.stringify(param));

            // 調査用にコンソール出力
            console.error(detailLog);

            switch (level) {
                case L3Const2.MESSAGE.INFO:
                    Common.infoLog(detailLog);
                    break;
                default:
                    Common.errorLog(detailLog);
                    break;
            }
            // ダイアログメッセージがあればダイアログ表示
            if (dialogMsg !== undefined) {
                L3Common.ErrDailog(dialogMsg);
            }
        },

        /*
         * ajaxのリターンコードがエラー時の処理
         * 対応No:不具合-115
         */
        aJaxReturnCodeErr: function (logMsg, resultCode, XMLHttpRequest, textStatus, url, param, logLevel, dialogMsg) {

            // ログ出力する文字列を生成
            var detailLog = logMsg;
            detailLog += "," + L3Common.getAjaxErrorMessageDetail(XMLHttpRequest, textStatus, resultCode, url, JSON.stringify(param));

            // 調査用にコンソール出力
            console.error(detailLog);

            // サーバーにlog送信
            switch (logLevel) {
                case L3Const2.MESSAGE.INFO:
                    Common.infoLog(detailLog);
                    break;
                default:
                    Common.errorLog(detailLog);
                    break;
            }

            // ダイアログメッセージがあればダイアログ表示
            if (dialogMsg !== undefined) {
                L3Common.ErrDailog(dialogMsg);
            }
            L3Common.LoadComplete();
        },

        /**
         * aJaxエラー時の処理(チップデータ取得失敗時)
         */
        aJaxErrChipDataFail: function (XMLHttpRequest, textStatus, errorThrown, memo, url, param) {
            var logMsg = L30333Model.ErrMsg['MSG30333001'] + "(" + memo + ")";
            var level = (textStatus === L30333Const.ERROR_TYPE.TIMEOUT)
                ? L3Const2.MESSAGE.INFO
                : L3Const2.MESSAGE.ERR;
            L30333.aJaxErrLogLevel(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param, level);
        },

        /**
         * aJaxエラー時の処理(チップ移動情報登録失敗時)
         */
        aJaxErrChipMoveFail: function (XMLHttpRequest, textStatus, errorThrown, logMsg, url, param) {
            var logLevel = L3Const2.MESSAGE.ERR;
            var dialogMsg = L30333Model.ErrMsg['MSG30333003'];
            L30333.aJaxErrLogLevel(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param, logLevel, dialogMsg);
        },

        /**
         * aJaxエラー時の処理(再呈茶警告ラベル押下時)
         */
        aJaxErrCheckTsijiFail: function (XMLHttpRequest, textStatus, errorThrown, logMsg, url, param) {
            var logLevel = L3Const2.MESSAGE.INFO;
            var dialogMsg = "";

            if (textStatus === L30333Const.ERROR_TYPE.TIMEOUT) {
                dialogMsg = L30333Model.ErrMsg['MSG30333020'];
                logLevel = L3Const2.MESSAGE.INFO;
            } else {
                dialogMsg = L30333Model.ErrMsg['MSG30333008'];
                logLevel = L3Const2.MESSAGE.ERR;

            }
            L30333.aJaxErrLogLevel(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param, logLevel, dialogMsg);
        },

        /**
         * aJaxエラー時の処理(作業報告ラベル押下時)
         */
        aJaxErrWorkStatusFail: function (XMLHttpRequest, textStatus, errorThrown, logMsg, url, param) {
            var logLevel = L3Const2.MESSAGE.INFO;
            var dialogMsg = "";

            if (textStatus === L30333Const.ERROR_TYPE.TIMEOUT) {
                dialogMsg = L30333Model.ErrMsg['MSG30333020'];
                logLevel = L3Const2.MESSAGE.INFO;
            } else {
                dialogMsg = L30333Model.ErrMsg['MSG30333005'];
                logLevel = L3Const2.MESSAGE.ERR;

            }
            L30333.aJaxErrLogLevel(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param, logLevel, dialogMsg);
        },

        /**
         * aJaxエラー時の処理(スタッフ情報取得失敗時)
         */
        aJaxErrScInfoFail: function (XMLHttpRequest, textStatus, errorThrown, logMsg, url, param) {
            var logLevel = L3Const2.MESSAGE.ERR;
            var dialogMsg;

            if (textStatus === L30333Const.ERROR_TYPE.TIMEOUT) {
                dialogMsg = L30333Model.ErrMsg['MSG30333020'];
                logLevel = L3Const2.MESSAGE.INFO;
            }

            L30333.aJaxErrLogLevel(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param, logLevel, dialogMsg);
        },

        /**
         * aJaxエラー時の処理(個室予約情報登録失敗時)
         */
        aJaxErrPrivateRoomReserveFail: function (XMLHttpRequest, textStatus, errorThrown, logMsg, url, param) {
            var logLevel = L3Const2.MESSAGE.ERR;
            var dialogMsg = L30333Model.ErrMsg['MSG30333022'];
            L30333.aJaxErrLogLevel(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param, logLevel, dialogMsg);
        },

        /**
         * aJaxエラー時の処理(退店登録失敗時)
         */
        aJaxErrRegistOutsideFail: function (XMLHttpRequest, textStatus, errorThrown, logMsg, url, param) {
            var logLevel = L3Const2.MESSAGE.ERR;
            var dialogMsg;

            if (textStatus === L30333Const.ERROR_TYPE.TIMEOUT) {
                dialogMsg = L30333Model.ErrMsg['MSG30333020'];
                logLevel = L3Const2.MESSAGE.INFO;
            } else {
                dialogMsg = L30333Model.ErrMsg['MSG30333004'];
                logLevel = L3Const2.MESSAGE.ERR;
            }

            L30333.aJaxErrLogLevel(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param, logLevel, dialogMsg);
        },

        /**
         * エラーダイアログ表示
         * @param {number} kb - メッセージ区分
         * @param {string} funcName - 機能名
         * @param {string} info - 補足情報
         */
        errorDialog: function (kb, funcName, info) {
            var msg = Common.getDispErrorMsg(kb, funcName, info);
            L3Common.ErrDailog(msg);
            Common.errorLog(msg); // サーバーにエラーlog送信
        },

        /**
         * 設定した要素のスクロールボタン表示を確認
         */
        checkAllScrollButton: function () {
            $.each($('.' + L30333Const.C_CLASS_SCROLLABLE), function (index, elm) {
                L30333.dispScrollBtn(elm);
            });
        },

        /**
         * スクロールボタン確認・表示処理
         * @param {String or Object} elm - スクロール確認対象(ボタンを持つ要素)
         *                                 jQueryのセレクタになるもの
         */
        dispScrollBtn: function (elm) {
            var $elm = $(elm);
            //一度に表示できる高さ
            var limitHgt = $elm.height();
            //現在のスクロール量
            var isY = $elm.scrollTop();
            //スクロール分を含めたの高さ
            //var selfHgt = L30333.getChipsHgt(elm)
            var selfHgt = elm.scrollHeight

            //条件を満たしたボタンを表示
            if (isY != 0)
                $elm.find(".scrollArrowUp").show()
            else
                $elm.find(".scrollArrowUp").hide()

            if ((isY + limitHgt) < selfHgt - 1) //EdgeでscrollHeightの取得値が変わった為に補正で-1
                $elm.find(".scrollArrowDown").show()
            else
                $elm.find(".scrollArrowDown").hide()
        },

        // スクロールバーの制御(SCスタッフ表示のため統合管理から輸入)
        dispScroll: function (obj, up, down) {

            if (obj == undefined || obj == null) {
                return;
            }

            // スクロールされたピクセル数
            var scroll = obj.scrollTop;
            // スクロール範囲の最大のピクセル数
            var range = obj.scrollHeight - obj.offsetHeight;

            if (scroll >= range) {
                L30333.changeDispDom($(obj).siblings(down), false);
            }
            if (scroll == 0) {
                L30333.changeDispDom($(obj).siblings(up), false);
            }
            if (scroll != 0) {
                L30333.changeDispDom($(obj).siblings(up), true);
            }
            if (scroll < range) {
                L30333.changeDispDom($(obj).siblings(down), true);
            }
        },

        // 表示切替(DOM指定)(SCスタッフ表示のため統合管理から輸入)
        changeDispDom: function (dom, flag) {
            if (flag) {
                $(dom).show()
            } else {
                $(dom).hide()
            }
        },

        /**
         * チップの高さ合計を取得する
         * @param {String or Object} elm - チップの先祖要素
         *                                 jQueryのセレクタになるもの
         * @return {Number} チップの高さ合計
         */
        getChipsHgt: function (elm) {
            //チップの数を取得
            var hasChips = $(elm).find("." + L30333Const.C_CLASS_CHIP).length;
            if (hasChips > 0) {
                //チップ1つをキャッシュ
                var aChip = $(elm).find("." + L30333Const.C_CLASS_CHIP)[0];
                //チップ1つの高さを確認
                var aChipHgt = $(aChip).outerHeight(true);
                //カラムの結合数を確認
                var spanedCols = Math.floor($(elm).width() / $(aChip).outerWidth())

                return aChipHgt * Math.ceil(hasChips / spanedCols);
            }
            else {
                return 0
            }
        },

        /**
         * 個室予約情報取得
         */
        getPrivateRoomReserv: function () {
            var url = L30333Model.Setting.Action.GET_ALL_PRIVATE_ROOM_RESERV;
            var param = null;
            var p = new $.Deferred();
            L3Common.post(
                url,
                param,
                function (data) {
                    if (data != "-1") {
                        L30333.PrivateRoomReserv = data;
                        var tableList = L30333.changePrivateRoomReserv();
                        $(L30333Const.PRIVATE_ROOM_RESERV).remove();
                        $.each(tableList, function (i, table) {
                            // 個室予約HTMLを生成
                            var element = L30333Biz.createPrivateRoomReserv(table);
                            L30333.getTableElement(table.TAreaCd, table.TableNo).append(element)
                        });
                    } else {

                        // 他メソッドから参照されるオブジェクトである為、縮退処理として空配列をセットする
                        L30333.PrivateRoomReserv = [];
                    }
                    p.resolve();
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    // 不具合174_フォーム認証切れ検知除外対応
                    if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                        L30333Biz.aJaxErrAuthTimeout(textStatus);
                        return;
                    }
                    L30333.aJaxErrPrivateRoomReserveFail(XMLHttpRequest, textStatus, errorThrown, L30333Model.ErrMsg['MSG30333022'], url, param);
                    p.reject();
                });
            return p;
        },

        /**
         * 個室予約変更分取得
         */
        getChangedPrivateRoomReserv: function (yoyakuCd) {

            var p = new $.Deferred();

            L3Common.post(L30333Model.Setting.Action.GET_PRIVATE_ROOM_RESERV,
                { YoyakuCds: yoyakuCd },
                function (data) {
                    // 取得結果にある予約IDのデータを削除
                    $.each(data, function (i, val) {
                        L30333.PrivateRoomReserv.some(function (v, j) {
                            if (val.YoyakuCd === v.YoyakuCd) {
                                L30333.PrivateRoomReserv.splice(j, 1);
                            }
                        });
                    });

                    $.each(data, function (i, val) {
                        var flag = true;
                        L30333.PrivateRoomReserv.some(function (v, j) {
                            if (L3Common.isNullOrEmpty(val.Name) === false) {
                                var date1 = new Date(val.StartDate);    // 比較される側
                                var date2 = new Date(v.StartDate);      // 比較する側
                                if (date1 < date2) {
                                    L30333.PrivateRoomReserv.splice(j, 0, val);
                                    flag = false;
                                }
                            }
                        });
                        if (flag === true && L3Common.isNullOrEmpty(val.Name) === false) {
                            L30333.PrivateRoomReserv.push(val);
                        }
                    });
                    var tableList = L30333.changePrivateRoomReserv();
                    $(L30333Const.PRIVATE_ROOM_RESERV).remove();
                    $.each(tableList, function (i, table) {
                        // 個室予約HTMLを生成
                        var element = L30333Biz.createPrivateRoomReserv(table);
                        L30333.getTableElement(table.TAreaCd, table.TableNo).append(element)
                    });
                    p.resolve();
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    // 不具合174_フォーム認証切れ検知除外対応
                    if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                        L30333Biz.aJaxErrAuthTimeout(textStatus);
                        return;
                    }
                    L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333030'], XMLHttpRequest, textStatus, errorThrown);
                    p.reject();
                });

            return p;
        },

        /**
         * 個室予約情報を座席単位に並び替え
         */
        changePrivateRoomReserv: function () {
            var sortedReservList = [];
            $.each(L30333.PrivateRoomReserv, function (i, val) {

                var w = function () {
                    var table = {
                        TAreaCd: val.TAreaCd,
                        TableNo: val.TableNo,
                        PrivateRoomReservList: [reserv]
                    };
                    sortedReservList.push(table);
                };

                if (val != null) {
                    // 個室予約情報
                    var reserv = {
                        YoyakuCd: val.YoyakuCd,
                        SeqNo: val.SeqNo,
                        Name: val.Name,
                        StartDate: val.StartDate,
                        EndDate: val.EndDate
                    };
                    if (sortedReservList.length == 0) {
                        w();
                    } else {
                        if (sortedReservList[sortedReservList.length - 1].TAreaCd === val.TAreaCd &&
                            sortedReservList[sortedReservList.length - 1].TableNo === val.TableNo) {
                            sortedReservList[sortedReservList.length - 1].PrivateRoomReservList.push(reserv)
                        } else {
                            w();
                        }
                    }
                }
            });
            return sortedReservList;
        },

        /**
         *  個室予約情報表示処理
         */
        displayPrivateRoomReserv: function () {
            var tableList = L30333.changePrivateRoomReserv();
            $(L30333Const.PRIVATE_ROOM_RESERV).remove();
            $.each(tableList, function (i, table) {
                var tblElm = L30333.getTableElement(table.TAreaCd, table.TableNo)
                if (tblElm.find('.L30337-chip-wrap').length == 0) {
                    // 個室予約HTMLを生成
                    var element = L30333Biz.createPrivateRoomReserv(table);
                    tblElm.append(element)
                }
            });
        },

        /**
         * 検索ボタン　クリック処理
         *
         * @param {number} type - 検索対象　(1: 名前、2: 車番)
         * @param {string} word - 検索条件
         */
        onclickSearch: function (type, word) {

            /* 処理中パネル表示 */
            L3Common.Loading();

            //検索条件チェック
            if (word == "") {
                L3Common.LoadComplete();
                return;
            }

            //検索情報保持
            L30333Biz.setSearchInfo(type, word);

            $.when(
                // 検索処理
                L30333Biz.GetSearchCustomerData()
            ).done(function (data) {
                // ajaxレスポンスがログイン画面の場合は
                // ダイアログ表示してログイン画面へ遷移させる
                if (L30333Biz.isLoginHTML(data)) {
                    alert(L30333Model.ErrMsg['MSG30333023']);
                    L30333Biz.transitionToLogin();
                    return;
                }

                /* 処理中パネル非表示 */
                L3Common.LoadComplete();

                if (data == -1) {
                    L3Common.ErrDailog(L3Common.formatString("{0}:{1}", L30333Const.ERR_MSG, data));
                } else {

                    // 検索結果に応じて処理を分岐する
                    var element = $(data).find('.L30342-listRow');

                    // 検索件数が1件の場合
                    if (element.length == 1) {
                        L30333Biz.SetSearchCustomerInfo(
                            element.attr('data-rttid'),
                            element.attr('data-chipno'),
                            element.attr('data-floorcd'),
                            element.attr('data-url'));

                        //検索状態をタブに保存
                        L30336.setSearch(word);

                        // 検索結果をタブに保存
                        L30336.setCustomerInfo(L30333Model.SearchCustomerInfo);

                        // 対象のチップを強調表示する
                        L30333.highlightChip();

                        // 検索件数が2件以上の場合
                    } else if (element.children().length >= 2) {

                        $("body").append(data);

                        L30342.openSearchDialog(
                            "お客様エリア検索",
                            function (cInfo) {

                                L30333Biz.SetSearchCustomerInfo(
                                    cInfo.rttid,
                                    cInfo.chipNo,
                                    cInfo.floorCd,
                                    cInfo.url);

                                //検索状態をタブに保存
                                L30336.setSearch(word);

                                // 検索結果をタブに保存
                                L30336.setCustomerInfo(L30333Model.SearchCustomerInfo);

                                // 対象のチップを強調表示する
                                L30333.highlightChip();

                            },
                            function () {
                                L30342Biz.closeSearchDlg();
                                // 検索キャンセル
                                if ($.isFunction(L30336Model.SearchClearCallBack)) {
                                    L30336Model.SearchClearCallBack();
                                }
                            });


                        // 検索件数が0件、もしくはundefined
                    } else {
                        L3Common.ErrDailog(L30333Const.NO_DATA);
                        // 検索キャンセル
                        if ($.isFunction(L30336Model.SearchClearCallBack)) {
                            L30336Model.SearchClearCallBack();
                        }
                    }
                }

            }).fail(function (XMLHttpRequest, textStatus, errorThrown) {
                L3Common.ErrDailog(L30333Const.ERR_MSG);
                //検索状態解除をタブに保存
                L30336.setSearchClear();
                /* 処理中パネル非表示 */
                L3Common.LoadComplete();
            });

        },

        /**
         * 検索取消ボタン　クリック処理
         */
        onclickSearchClear: function () {

            //検索状態解除をタブに保存
            L30336.setSearchClear();

            // お客様チップの選択状態を解除
            L30337.setSearch(L30333Model.SearchCustomerInfo.rttId, L30333Model.SearchCustomerInfo.chipNo, false);

            // 検索情報初期化
            L30333Biz.clearSearchInfo();

            // 検索結果情報初期化
            L30333Biz.ClearSearchCustomerInfo();

            //SessionStorage情報クリア
            L3Common.clearSessionStorage();
        },

        /**
         *  対象チップを走査し点灯する処理
         */
        highlightChip: function () {
            //選択顧客情報をキャッシュ
            var sCstInfo = L30333Model.SearchCustomerInfo;

            //検索情報をキャッシュ
            var sInfo = L30333Model.SearchInfo;

            // 同じフロアの場合
            if (L30333.getChipElement(sCstInfo.rttId, sCstInfo.chipNo).length) {

                if (!L3Common.isNullOrEmpty(L30336Model.SearchCustomerInfo) &&
                    L30336Model.SearchCustomerInfo.rttId === sCstInfo.rttId &&
                    L30336Model.SearchCustomerInfo.chipNo === sCstInfo.chipNo) {

                    L30337.setSearch(sCstInfo.rttId, sCstInfo.chipNo, true);

                    // チップ位置までスクロール
                    L30333.scrollChipPosition($(L30333.getChipElement(L30333Model.SearchCustomerInfo.rttId,
                        L30333Model.SearchCustomerInfo.chipNo)));

                    //スクロールボタン表示確認
                    L30333.checkAllScrollButton();
                }

            } else {
                //対象データのある画面へ遷移

                //検索顧客情報をSessionStorageに格納
                L3Common.setSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_RTT, sCstInfo.rttId);     //来店通知ID
                L3Common.setSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_CHIPNO, sCstInfo.chipNo); //チップNO

                //自動遷移
                window.location.href = sCstInfo.url;
            }

        },

        /**
         * 選択されたチップ位置までスクロール
         * @param {object} $chipWrap - 選択されたチップ(jQueryコンテクスト)
         */
        scrollChipPosition: function ($chipWrap) {
            var $area = $chipWrap.parent();

            var aH = $area.height();

            var aS = $area.scrollTop();

            var cH = $chipWrap.height();

            var position = (aH > $chipWrap.position().top - 1) ? aS + $chipWrap.position().top - 1 : $chipWrap.position().top - 1;

            //スクロール位置分岐 パターン( 表示部より上 : 上に見切れ : 表示中 : 表示部より下、下に見切れ )
            var scrollParam = (aS > (position + cH)) ? position
                : (aS > position) ? position
                    : ((aS + aH) > (position + cH)) ? aS : position;
            //スクロール実行
            $area.scrollTop(scrollParam);
        },

        /**
        * SCスタッフ情報を更新する
        * @param {object} ScData - SCスタッフ情報
        */
        SCRefresh: function (ScData) {

            // 現在のチップを削除する
            $("#ScAreaList").empty();

            // SCチップを反映
            $("#ScAreaList").append(ScData);

            // htmlの再描画
            var el = $($("#ScAreaList")).get(0);
            el.innerHTML = el.innerHTML;

            // スクロール
            L30333.dispScroll($("#ScAreaList")[0], '.ScScrollUp', '.ScScrollDown');

            // 選択リストを初期化
            L30333.scSelectRestore();
        },

        /**
         * SCチップの選択リストア
         */
        scSelectRestore: function () {

            // ターゲットから外す
            for (var i = 0; i < L30333Model.SCTarget.length; i++) {
                var tChildObj = $("#staff_" + L30333Model.SCTarget[i]).children('.divScChip');
                tChildObj.addClass('ScSelect');
            }
        },

        /**
         * SCのドラッグイベント設定
         */
        setScChipDraggable: function (selector) {

            $(selector).off('click');
            $(selector).on("click", L30333.onbtnScChip);

            selector.draggable({
                cursor: 'move',
                cancel: '.divScStatus, .divScRetTime',
                helper: function () {

                    var html = $('<div>').attr('class', 'ScDrags');

                    // 自分の要素を追加
                    var IsthisId = false;
                    var thisId = $(this).parents('.ScStaffChip').attr("id").replace("staff_", "");

                    // 選択分を追加
                    for (var i = 0; i < L30333Model.SCTarget.length; i++) {
                        html.append($("#staff_" + L30333Model.SCTarget[i]).clone());
                        if (thisId == L30333Model.SCTarget[i]) {
                            IsthisId = true;
                        }
                    }

                    // 自分自身がいなかったら追加
                    if (IsthisId == false) {

                        // 選択状態にする
                        L30333.scSelect($(this).parents('.divScChip'), thisId);

                        // ドロップリストに追加する
                        html.append($(this).parents('.ScStaffChip').clone());
                    }

                    return html.css('width', (L30333Model.SCTarget.length * 25) + 'px');;
                },
                scroll: false,
                zIndex: 20,
                distance: L30333Const.DRAG_DISTANCE,  // ドラッグ開始と判定するまでの移動量
                stack: ".ScStaffChip",
                start: function (event, ui) {

                    // PUSH通知キュー監視停止
                    gPushQueue.StopMonitor();
                },
                stop: function (event, ui) {

                    // PUSH通知キュー監視開始
                    gPushQueue.StartMonitor();
                },
            });
        },

        /**
         * SCチップのクリックイベント
         */
        onbtnScChip: function (event, ui) {

            // 指定した親要素を取得
            var tId = $(this).parents('.ScStaffChip').attr("id");
            var tChildObj = $(this).parent('.divScChip');
            L30333.scSelect(tChildObj, tId.replace("staff_", ""));
        },

        /**
         * SCチップのクリックイベント
         */
        scSelect: function (obj, id) {

            if (obj.hasClass('ScSelect')) {

                // ターゲットから外す
                for (var i = 0; i < L30333Model.SCTarget.length; i++) {
                    if (L30333Model.SCTarget[i] == id) {
                        L30333Model.SCTarget.splice(i, 1);
                    }
                }
                obj.removeClass('ScSelect');

            } else {

                // 選択したSCコードを保持
                L30333Model.SCTarget.push(id);

                obj.addClass('ScSelect');
            }
        },

        /**
         * SCチップのステータスイベント設定
         */
        setScChipStatusEvent: function (selector) {

            $(selector).on("click", L30333.onbtnScChipStatus);
        },

        /**
         * SCチップのステータスイベント
         */
        onbtnScChipStatus: function () {

            $(this).children('p').css('display', 'none');
            $(this).children('select').css('display', 'inline');
        },

        /**
         * SCステータス更新
         */
        setScChipStatus: function (ev) {
            var id = ev.target.id;
            var scChip = $('#' + id).parents('.ScStaffChip');
            // SC社員コード
            var syainCd = scChip.attr('data-sc-code');
            // SCステータス
            var actionKb = scChip.find('[id^=ScStatusList] option:selected').val();
            // 時間入力対象SCステータス
            var timekb = scChip.attr('data-time-kb').split(",");
            var modori = "";    // 戻り区分
            var time = "";      // 戻り時間
            if ($.inArray(actionKb, timekb) >= 0) {
                modori = scChip.find('[id^=ScOutTime] option:selected').attr('modori')
                    ? scChip.find('[id^=ScOutTime] option:selected').attr('modori')
                    : "0";
                time = scChip.find('[id^=ScOutTime] option:selected').val();
            }

            L3Common.post(L30333Model.Setting.Action.SET_SC_STATUS,
                {
                    syainCd: syainCd,
                    actionKb: actionKb,
                    ScModoriKb: modori,
                    retTIme: time
                },
                function (data, textStatus, xhr) {
                    if (data != "0") {
                        L30333Biz.aJaxErrData(L30333Model.ErrMsg['MSG30333012']);
                    }
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    // 不具合174_フォーム認証切れ検知除外対応
                    if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                        L30333Biz.aJaxErrAuthTimeout(textStatus);
                        return;
                    }
                    L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333012'], XMLHttpRequest, textStatus, errorThrown);
                });
        },

        /**
         * SCエリア開閉ボタン押下時イベント
         */
        onClkSCAreaBtn: function () {
            var crtSeq = L30333Model.SCOpenseq;
            var $scArea = $('.SCArea');

            switch (crtSeq) {
                case L30333Const.SC_AREA_STATUS.CLOSE:
                    // SCスタッフエリアが閉じている場合

                    // ミニマム表示に設定
                    $scArea.find('.ScScrollUp').width('74px');
                    $scArea.find('.ScScrollDown').width('74px');
                    $scArea.animate({ right: '-180px' }, 150, function () {
                        // スタッフリストCSS再設定
                        $('.SCAreaBody').css("display", "flex");
                    });
                    L30333Model.SCOpenseq = L30333Const.SC_AREA_STATUS.MIN;
                    break;
                case L30333Const.SC_AREA_STATUS.MIN:
                    // SCスタッフエリアが閉じている場合

                    // ミニマム表示に設定
                    $scArea.find('.ScScrollUp').animate({ width: '260px' }, 300);
                    $scArea.find('.ScScrollDown').animate({ width: '260px' }, 300);
                    $scArea.animate({ right: '0' }, 300, function () {
                        // スタッフリストCSS再設定
                        $('.SCAreaBody').css("display", "table");
                    });
                    L30333Model.SCOpenseq = L30333Const.SC_AREA_STATUS.FULL;
                    break;
                case L30333Const.SC_AREA_STATUS.FULL:
                    // SCスタッフエリアが閉じている場合

                    // ミニマム表示に設定
                    $scArea.animate({ right: '-260px' }, 200);
                    L30333Model.SCOpenseq = L30333Const.SC_AREA_STATUS.CLOSE;
                    break;
            }
        },

        /**
         * SCチップの選択クリア
         */
        scSelectClear: function () {

            // ターゲットから外す
            for (var i = 0; i < L30333Model.SCTarget.length; i++) {
                var tChildObj = $("#staff_" + L30333Model.SCTarget[i]).children('.divScChip');
                tChildObj.removeClass('ScSelect');
            }
            L30333Model.SCTarget = [];
        },

        /**
         * jQuery-ui ドラッグ&ドロップ処理 拡張
         */
        dropExtend: function () {

            $.extend($.ui.ddmanager, {

                // ドロップ処理
                drop: function (draggable, event) {

                    var dropped = false;
                    var max_z = -1;
                    var _that, z, trgt, pos;

                    // Create a copy of the droppables in case the list changes during the drop (#9116)
                    $.each(($.ui.ddmanager.droppables[draggable.options.scope] || []).slice(), function () {

                        if (!this.options) {
                            return;
                        }

                        if (!this.options.disabled && this.visible &&
                            $.ui.intersect(draggable, this, this.options.tolerance, event)) {    // ドラッグ位置に掛かっているドロップ範囲のもののみ

                            // get z-index
                            trgt = this.element;
                            z = ((trgt.css('zIndex') == 'auto') ? 0 : trgt.css('zIndex')) || 0;

                            // 最大z-indexのものを処理対象にする
                            if (z > max_z) {
                                _that = this;
                                max_z = z;
                            }
                        }

                        if (!this.options.disabled && this.visible && this.accept.call(this.element[0],
                            (draggable.currentItem || draggable.element))) {
                            this.isout = true;
                            this.isover = false;
                            this._deactivate.call(this, event);
                        }

                    });

                    return (_that) ? _that._drop.call(_that, event) : false;

                },

                drag: function (draggable, event) {

                    // If you have a highly dynamic page, you might try this option. It renders positions
                    // every time you move the mouse.
                    if (draggable.options.refreshPositions) {
                        $.ui.ddmanager.prepareOffsets(draggable, event);
                    }

                    var dropped = false
                        , max_z = -1
                        , _that, z, trgt, pos, _c
                        ;

                    // Run through all droppables and check their positions based on specific tolerance options
                    $.each($.ui.ddmanager.droppables[draggable.options.scope] || [], function () {

                        if (this.options.disabled || this.greedyChild || !this.visible) {
                            return;
                        }

                        // ドラッグ位置に掛かっているドロップ範囲のものの中からz-indexが最大のものを見つける
                        var intersects = $.ui.intersect(draggable, this, this.options.tolerance, event);
                        if (intersects) {

                            // get z-index
                            trgt = this.element;
                            z = ((trgt.css('zIndex') == 'auto') ? 0 : trgt.css('zIndex')) || 0;

                            // 最大z-indexのものを処理対象にする
                            if (z > max_z) {

                                var c = !intersects && this.isover ?
                                    "isout" :
                                    (intersects && !this.isover ? "isover" : null);

                                _that = this;
                                max_z = z;
                                _c = c;

                            }

                        }
                    });

                    $.each($.ui.ddmanager.droppables[draggable.options.scope] || [], function () {
                        if (this.options.disabled || this.greedyChild || !this.visible) {
                            return;
                        }

                        var c;
                        if (_that === this) {                // 手前のものは通常通りover,outを処理
                            c = _c;
                        } else {                            // 手前それ以外はoutのみ処理
                            c = this.isover ? "isout" : null;
                        }

                        if (!c) {                            // 変わりないものは処理しない
                            return;
                        }

                        var parentInstance, scope, parent;

                        if (this.options.greedy) {

                            // find droppable parents with same scope
                            scope = this.options.scope;
                            parent = this.element.parents(":data(ui-droppable)").filter(function () {
                                return $(this).droppable("instance").options.scope === scope;
                            });

                            if (parent.length) {
                                parentInstance = $(parent[0]).droppable("instance");
                                parentInstance.greedyChild = (c === "isover");
                            }
                        }

                        // We just moved into a greedy child
                        if (parentInstance && c === "isover") {
                            parentInstance.isover = false;
                            parentInstance.isout = true;
                            parentInstance._out.call(parentInstance, event);
                        }

                        this[c] = true;
                        this[c === "isout" ? "isover" : "isout"] = false;
                        this[c === "isover" ? "_over" : "_out"].call(this, event);

                        // We just moved out of a greedy child
                        if (parentInstance && c === "isout") {
                            parentInstance.isout = false;
                            parentInstance.isover = true;
                            parentInstance._over.call(parentInstance, event);
                        }
                    });

                }
            });
        },
    }


    // ビジネスロジック
    L30333Biz = {
        /**
         * チップ作成
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @param {string} areaCd - エリアコード
         * @param {string} tableNo - テーブルNo
         */
        createChip: function (rttId, chipNo, areaCd, tableNo) {
            var url = L30333Model.Setting.Action.GET_CHIP_DATA;
            var param = {
                rttId: rttId,
                chipNo: chipNo
            };
            var p = L3Common.getPartialView(url, param,
                function (ret) {
                    // ajaxレスポンスがログイン画面の場合は
                    // ダイアログ表示してログイン画面へ遷移させる
                    if (L30333Biz.isLoginHTML(ret)) {
                        alert(L30333Model.ErrMsg['MSG30333023']);
                        L30333Biz.transitionToLogin();
                        return;
                    }
                    if (ret === -1) {
                        L3Common.ErrDailog("お客様情報の取得に失敗しました。\n画面を更新してください。");
                        return;
                    }

                    var c = L30333.getChipElement(rttId, chipNo)
                    if (c.length > 0) {
                        return
                    }

                    var parentElm = null
                    if (L3Common.isNullOrEmpty(tableNo) || tableNo == '') {
                        parentElm = L30333.getAreaElement(areaCd).find('.area-chips')
                    }
                    else {
                        parentElm = L30333.getTableElement(areaCd, tableNo)
                    }
                    var chip = parentElm.append(ret).find('.L30337-chip-wrap')
                    L30333.resetChipEvent(chip)
                    L30333.sortLocalChip(areaCd, tableNo)
                    // 各チップの付箋をチェック
                    $.each(chip, function (index, element) {
                        var tag = $(element).find('.L30337-tag-body, .L30337-tag-small-body')
                        //付箋を持つ場合は長さを確認
                        if (tag.length > 0) {
                            L3Common.clampString(tag[0])
                        }
                    })
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    L30333.aJaxErrChipDataFail(XMLHttpRequest, textStatus, errorThrown, 'createChip', url, param);
                })
            return p
        },

        /**
         * チップ更新
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        updateChip: function (rttId, chipNo) {
            var elm = L30333.getChipElement(rttId, chipNo)
            if (elm.length == 0)
                return

            var url = L30333Model.Setting.Action.GET_CHIP_DATA;
            var param = {
                rttId: rttId,
                chipNo: chipNo
            };
            var p = L3Common.getPartialView(url, param);
            p.done(function (ret) {
                // ajaxレスポンスがログイン画面の場合は
                // ダイアログ表示してログイン画面へ遷移させる
                if (L30333Biz.isLoginHTML(ret)) {
                    alert(L30333Model.ErrMsg['MSG30333023']);
                    L30333Biz.transitionToLogin();
                    return;
                }
                if (ret === -1) {
                    L3Common.ErrDailog("お客様情報の取得に失敗しました。\n画面を更新してください。");
                    return;
                }

                var chip = L30333.getChipElement(rttId, chipNo);
                if (chip.length > 0) {
                    chip.prop('outerHTML', ret)
                    var chip = L30333.getChipElement(rttId, chipNo);    // HTMLが書き変えられたので要素を取り直す
                    L30333.resetChipEvent(chip)
                    L30333.sortLocalChip(chip.parents('.area').data('area-id'))
                    // 各チップの付箋をチェック
                    $.each(chip, function (index, element) {
                        var tag = $(element).find('.L30337-tag-body, .L30337-tag-small-body')
                        //付箋を持つ場合は長さを確認
                        if (tag.length > 0) {
                            L3Common.clampString(tag[0])
                        }
                    })
                }
            })
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                L30333.aJaxErrChipDataFail(XMLHttpRequest, textStatus, errorThrown, 'updateChip', url, param);
            });
        },

        /**
         * チップ更新(来店通知単位)
         * @param {number} rttId - 来店通知ID
         */
        updateChips: function (rttId) {
            L30333.getChipElements(rttId).each(function (index, element) {
                var attr = L30337.getChipCustomAttributes($(element))
                L30333Biz.updateChip(rttId, attr.chipNo)
            })
        },

        /**
         * チップ移動
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @param {string} areaCd - エリアコード
         * @param {string} tableNo - テーブルNo
         */
        moveLocalChip: function (rttId, chipNo, areaCd, tableNo) {
            var chip = L30333.getChipElement(rttId, chipNo)

            var newParent = null
            if (L3Common.isNullOrEmpty(tableNo) || tableNo == '') {
                newParent = L30333.getAreaElement(areaCd).find('.area-chips')
            }
            else {
                newParent = L30333.getTableElement(areaCd, tableNo)
            }

            chip.detach().appendTo(newParent)
            L30333.sortLocalChip(areaCd, tableNo)
            L3Common.clampString(chip.find('.L30337-tag-body, .L30337-tag-small-body'))

            chip.find('.L30337-divChip').data('area-code', areaCd)
            chip.find('.L30337-divChip').data('table-no', tableNo)
            L30333.resetChipEvent(chip)
        },

        /////////////
        // POST処理
        /////////////

        /**
         * チップ移動(フロア)
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @param {string} tshijiKb - 呈茶指示区分
         * @param {string} warningtype - アラート状態
         * @param {string} fteicyaflg - 初回呈茶フラグ
         * @param {string} floorCd - フロアコード
         * @param {string} areaCd - 店内エリアコード
         * @param {string} fromArea - 移動元店内エリアコード
         * @param {string} fromTable - 移動元テーブル
         * @param {string} chipType - チップ種別
         * @param {string} btnKb - ボタン種別
         * @param {Date} outTime - 戻り時間
         */
        moveFloor: function (rttId, chipNo, tsijiKb, warningtype, fteicyaflg, floorCd, areaCd, fromArea, fromTable, chipType, btnKb, outDate, outTime) {

            var logMsg = L30333Model.ErrMsg['MSG30333003'];

            var url = L30333Model.Setting.Action.MOVE_FLOOR;
            var param = {
                rttId: rttId,
                chipNo: chipNo,
                tsijiKb: tsijiKb,
                warningtype: warningtype,
                fteicyaflg: fteicyaflg,
                toFloor: floorCd,
                toArea: areaCd,
                fromArea: fromArea,
                fromTable: fromTable,
                chipType: chipType,
                btnKb: btnKb,
                outDate: outDate,
                outTime: outTime
            }

            var p = L3Common.post(url, param);
            p.done(function (data, textStatus, xhr) {
                if (data == -2) {
                    // エラーダイアログとログ出力
                    L30333.aJaxReturnCodeErr(L30333Model.ErrMsg['MSG30333031'], data, xhr, textStatus, url, param, L3Const2.MESSAGE.ERR, L30333Model.ErrMsg['MSG30333031']);
                }
                if (data == -1) {
                    // エラーダイアログとログ出力
                    L30333.aJaxReturnCodeErr(logMsg, data, xhr, textStatus, url, param, L3Const2.MESSAGE.ERR, logMsg);
                }
            });
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 不具合174_フォーム認証切れ検知除外対応
                if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                    L30333Biz.aJaxErrAuthTimeout(textStatus);
                    return;
                }
                L30333.aJaxErrChipMoveFail(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param)
            });
        },

        /**
         * チップ移動(エリア)
         * @param {number} rttId         　　- 来店通知ID
         * @param {number} chipNo        　　- チップNo
         * @param {string} tsijiKb           - 呈茶指示区分
         * @param {string} warningtype       - アラート状態
         * @param {string} fteicyaflg        - 初回呈茶フラグ
         * @param {string} areaCd        　　- エリアコード
         * @param {string} areaKb        　　- エリア区分
         * @param {string} teicyaAlertKb 　　- 呈茶アラート区分
         * @param {string} teicyaAreKb   　　- 呈茶同一エリア区分
         * @param {string} fromArea          - 移動前エリアコード
         * @param {string} fromAreaKb        - 移動前エリア区分
         * @param {string} fromTable         - 移動前テーブルNo
         * @param {string} fromteicyaAlertKb - 移動前呈茶アラート区分
         * @param {string} fromteicyaAreaKb  - 移動前呈茶同一エリア区分
         */
        moveArea: function (rttId, chipNo, tsijiKb, warningtype, fteicyaflg, areaCd, areaKb, teicyaAlertKb, teicyaAreKb, fromArea, fromAreaKb, fromTable, fromteicyaAlertKb, fromteicyaAreaKb) {

            var logMsg = L30333Model.ErrMsg['MSG30333003'];

            var url = L30333Model.Setting.Action.MOVE_AREA;
            var param = {
                rttId: rttId,
                chipNo: chipNo,
                tsijiKb: tsijiKb,
                warningtype: warningtype,
                fteicyaflg: fteicyaflg,
                toArea: areaCd,
                toAreaKb: areaKb,
                toTeicyaAlertKb: teicyaAlertKb,
                toTeicyaAreaKb: teicyaAreKb,
                fromArea: fromArea,
                fromAreaKb: fromAreaKb,
                fromTable: fromTable,
                fromTeicyaAlertKb: fromteicyaAlertKb,
                fromTeicyaAreaKb: fromteicyaAreaKb
            };

            var p = L3Common.post(url, param);
            p.done(function (data, textStatus, xhr) {
                if (data == -2) {
                    // エラーダイアログとログ出力
                    L30333.aJaxReturnCodeErr(L30333Model.ErrMsg['MSG30333031'], data, xhr, textStatus, url, param, L3Const2.MESSAGE.ERR, L30333Model.ErrMsg['MSG30333031']);
                }
                else if (data == -1) {
                    // エラーダイアログとログ出力
                    L30333.aJaxReturnCodeErr(logMsg, data, xhr, textStatus, url, param, L3Const2.MESSAGE.ERR, logMsg);
                }
                else {
                    L30333Biz.setMoveCountIncrement(areaCd);
                }
            });
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 不具合174_フォーム認証切れ検知除外対応
                if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                    L30333Biz.aJaxErrAuthTimeout(textStatus);
                    return;
                }
                L30333.aJaxErrChipMoveFail(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param)
            });
        },

        /**
         * チップ移動(テーブル)
         * @param {number} rttId             - 来店通知ID
         * @param {number} chipNo            - チップNo
         * @param {string} tsijiKb           - 呈茶指示区分
         * @param {string} warningtype       - アラート状態
         * @param {string} fteicyaflg        - 初回呈茶フラグ
         * @param {string} areaCd            - エリアコード
         * @param {string} areaKb            - エリア区分
         * @param {string} tableNo           - テーブルNo
         * @param {string} teicyaalertKb     - 呈茶アラート区分
         * @param {string} teicyaareaKb      - 呈茶同一エリア区分
         * @param {string} fromArea          - 移動前エリアコード
         * @param {string} fromAreaKb        - 移動前エリア区分
         * @param {string} fromTable         - 移動前テーブルNo
         * @param {string} fromTeicyaAlertKb - 移動前呈茶アラート区分
         * @param {string} fromTeicyaAreaKb  - 移動前呈茶同一エリア区分
         */
        moveTable: function (rttId, chipNo, tsijiKb, warningtype, fteicyaflg,
            areaCd, areaKb, tableNo, teicyaalertKb, teicyaareaKb,
            fromArea, fromAreaKb, fromTable, fromTeicyaAlertKb, fromTeicyaAreaKb) {

            var logMsg = L30333Model.ErrMsg['MSG30333003'];

            // お客様チップのテーブル移動登録
            var url = L30333Model.Setting.Action.MOVE_TABLE;
            var param = {
                rttId: rttId,
                chipNo: chipNo,
                tsijiKb: tsijiKb,
                warningtype: warningtype,
                fteicyaflg: fteicyaflg,
                toArea: areaCd,
                toAreaKb: areaKb,
                toTable: tableNo,
                toTeicyaAlertKb: teicyaalertKb,
                toTeicyaAreaKb: teicyaareaKb,
                fromArea: fromArea,
                fromAreaKb: fromAreaKb,
                fromTable: fromTable,
                fromTeicyaAlertKb: fromTeicyaAlertKb,
                fromTeicyaAreaKb: fromTeicyaAreaKb
            };

            var p = L3Common.post(url, param);
            p.done(function (data, textStatus, xhr) {
                if (data == -2) {
                    // エラーダイアログとログ出力
                    L30333.aJaxReturnCodeErr(L30333Model.ErrMsg['MSG30333031'], data, xhr, textStatus, url, param, L3Const2.MESSAGE.ERR, L30333Model.ErrMsg['MSG30333031']);
                }
                else if (data == -1) {
                    // エラーダイアログとログ出力
                    L30333.aJaxReturnCodeErr(logMsg, data, xhr, textStatus, url, param, L3Const2.MESSAGE.ERR, logMsg);
                } else {
                    L30333Biz.setSeatCountIncrement(tableNo, areaCd);
                }
            });
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 不具合174_フォーム認証切れ検知除外対応
                if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                    L30333Biz.aJaxErrAuthTimeout(textStatus);
                    return;
                }
                L30333.aJaxErrChipMoveFail(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param)
            });
        },

        /**
         * チップコピー
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @param {string} areaCd - エリアコード
         * @param {string} tableNo - テーブルNo
         * @param {string} areaKb - エリア区分
         */
        copyChip: function (rttId, chipNo, cstmrId, areaCd, tableNo, areaKb) {
            var param = {
                rttId: rttId,
                chipNo: chipNo,
                cstmrId: cstmrId,
                areaCd: areaCd,
                tableNo: tableNo,
                areaKb: areaKb
            }
            var p = L3Common.post(L30333Model.Setting.Action.COPY, param)
            p.done(function (data, textStatus, xhr) {
                if (data == -2) {
                    L30333.aJaxReturnCodeErr(L30333Model.ErrMsg['MSG30333031'], data, xhr, textStatus, L30333Model.Setting.Action.COPY, param, L3Const2.MESSAGE.ERR, L30333Model.ErrMsg['MSG30333031']);
                }
                else if (data == -1) {
                    L30333.aJaxErrData(L30333Model.ErrMsg['MSG30333006']);
                }
                else {
                    // テーブル管理をしているエリアの場合
                    if (tableNo != null) {
                        L30333Biz.setSeatCountIncrement(tableNo, areaCd);
                    } else {
                        L30333Biz.setMoveCountIncrement(areaCd);
                    }
                }
            });
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 不具合174_フォーム認証切れ検知除外対応
                if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                    L30333Biz.aJaxErrAuthTimeout(textStatus);
                    return;
                }
                L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333006'], XMLHttpRequest, textStatus, errorThrown);
            })
            return p
        },

        /**
         * チップ統合
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @param {number} cstmrId - 顧客ID
         * @param {string} areaCd - エリアコード
         * @param {string} tableNo - テーブルNo
         * @param {string} fromArea - 移動前エリアコード
         * @param {string} fromTable - 移動前テーブルコード
         * @param {string} areaKb - エリア区分
         */
        mergeChip: function (rttId, chipNo, cstmrId, areaCd, tableNo, fromArea, fromTable, areaKb) {
            var param = {
                rttId: rttId,
                chipNo: chipNo,
                cstmrId: cstmrId,
                areaCd: areaCd,
                tableNo: tableNo,
                fromArea: fromArea,
                fromTable: fromTable,
                areaKb: areaKb
            }
            var p = L3Common.post(L30333Model.Setting.Action.MERGE, param)
            p.done(function (data, textStatus, xhr) {
                if (data.returnCode == -2) {
                    L30333.aJaxReturnCodeErr(L30333Model.ErrMsg['MSG30333031'], data, xhr, textStatus, L30333Model.Setting.Action.MERGE, param, L3Const2.MESSAGE.ERR, L30333Model.ErrMsg['MSG30333031']);
                } else if (data.returnCode == -1) {
                    L30333.aJaxErrData(L30333Model.ErrMsg['MSG30333007']);
                }
                else {
                    if (data.isCreateMove) {
                        // テーブル管理をしているエリアの場合
                        if (tableNo !== "") {
                            L30333Biz.setSeatCountIncrement(tableNo, areaCd);
                        } else {
                            L30333Biz.setMoveCountIncrement(areaCd);
                        }
                    }
                }
            });
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 不具合174_フォーム認証切れ検知除外対応
                if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                    L30333Biz.aJaxErrAuthTimeout(textStatus);
                    return;
                }
                L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333007'], XMLHttpRequest, textStatus, errorThrown);
            })
            return p
        },

        /**
         * 作業完了報告ステータス更新
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @param {string} delay - 遅延報告完了フラグ
         * @param {string} comp - 完了報告完了フラグ
         */
        setWorkStat: function (rttId, chipNo, delay, comp) {

            var url = L30333Model.Setting.Action.SET_COMP_STAT;
            var param = {
                rttId: rttId,
                chipNo: chipNo,
                delayCheck: delay,
                compCheck: comp
            }

            var p = L3Common.post(url, param);
            p.done(function (data, textStatus, xhr) {

                if (data != 0) {

                    var logMsg = L30333Model.ErrMsg['MSG30333005'];    // "作業報告の登録に失敗しました"
                    var dialogMsg = '';
                    var loglevel = '';

                    // 一意制約違反の場合はメッセージを変える
                    if (data == L30333Const.RESULT_CODE.DB_DUPLICATE.toString()) {
                        dialogMsg = L30333Model.ErrMsg['MSG30333021']; // "別の端末で操作されました 画面を更新してください"
                        loglevel = L3Const2.MESSAGE.INFO;
                    } else {
                        dialogMsg = L30333Model.ErrMsg['MSG30333005']; // "作業報告の登録に失敗しました"
                        loglevel = L3Const2.MESSAGE.ERR;
                    }

                    // エラーダイアログとログ出力
                    L30333.aJaxReturnCodeErr(logMsg, data, xhr, textStatus, url, param, loglevel, dialogMsg);
                }
            });
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 不具合174_フォーム認証切れ検知除外対応
                if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                    L30333Biz.aJaxErrAuthTimeout(textStatus);
                    return;
                }

                // エラー処理の呼び出し
                L30333.aJaxErrWorkStatusFail(XMLHttpRequest, textStatus, errorThrown, L30333Model.ErrMsg['MSG30333005'], url, param)
            });
            return p
        },

        /**
         * 再呈茶チェック
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        checkTsiji: function (rttId, chipNo) {
            var url = L30333Model.Setting.Action.CHECK_TSIJI;
            var param = {
                rttId: rttId,
                chipNo: chipNo
            };

            var p = L3Common.post(url, param);
            p.done(function (data) {
                if (data == -1) {
                    L30333.errorDialog(2, '呈茶ステータス', L3Common.formatString('来店通知ID:{0},チップNo:{1}', rttId, chipNo));
                }
            });
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 不具合174_フォーム認証切れ検知除外対応
                if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                    L30333Biz.aJaxErrAuthTimeout(textStatus);
                    return;
                }
                var logMsg = L30333Model.ErrMsg['MSG30333008'];
                // エラー処理の呼び出し
                L30333.aJaxErrCheckTsijiFail(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param);
            });
            return p
        },

        /**
         * 無料洗車情報取得
         * @param {number} id - 来店通知ID
         */
        getFreeWash: function (id) {
            var p = L3Common.post(L30333Model.Setting.Action.GET_FREE_WASH,
                {
                    rttId: id
                })
            return p
        },

        /**
         * (※不到達コード)
         * 洗車キャンセル
         * @param {number} washNo - 洗車No
         */
        cancelWash: function (washNo) {
            var p = L3Common.post(L30333Model.Setting.Action.CANCEL_WASH,
                {
                    washNo: washNo
                })
            p.done(function (data) {
                if (data == -1) {
                    L30333.errorDialog(1, '洗車キャンセル', L3Common.formatString('洗車No:{0}', washNo));
                }
            });
            return p
        },

        /**
         * 退店
         * @param {number} id - 来店通知ID
         * @param {number} no - チップNo
         * @param {number} cstmr - 顧客ID
         * @param {string} chipType - チップ種別
         */
        registOutside: function (id, no, cstmr, chipType) {
            var url = L30333Model.Setting.Action.REGIST_OUTSIDE;
            var param = {
                rttId: id,
                chipNo: no,
                cstmrId: cstmr,
                chipType: chipType
            };

            var p = L3Common.post(url, param);
            p.done(function (data) {
                if (data == -1) {
                    L30333.errorDialog(1, '退店', L3Common.formatString('来店通知ID:{0},チップNo:{1},顧客ID:{2}', id, no, cstmr));
                }
            });
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 不具合174_フォーム認証切れ検知除外対応
                if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                    L30333Biz.aJaxErrAuthTimeout(textStatus);
                    return;
                }
                var logMsg = L30333Model.ErrMsg['MSG30333004'];
                // エラー処理の呼び出し
                L30333.aJaxErrRegistOutsideFail(XMLHttpRequest, textStatus, errorThrown, logMsg, url, param);
            });
            return p;
        },

        /* スタッフの情報を取得する */
        GetScInfo: function () {
            var url = L30333Model.Setting.Action.GET_SC;

            return L3Common.getPartialView(url, {},
                function (data, textStatus, xhr) {
                    // ajaxレスポンスがログイン画面の場合は
                    // ダイアログ表示してログイン画面へ遷移させる
                    if (L30333Biz.isLoginHTML(data)) {
                        alert(L30333Model.ErrMsg['MSG30333023']);
                        L30333Biz.transitionToLogin();
                        return;
                    }
                    L30333.SCRefresh(data);
                    L30333.setScChipDraggable($(L30333Const.SC_CHIP));
                    L30333.setScChipStatusEvent($(L30333Const.SC_STATUS));
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    L30333.aJaxErrScInfoFail(XMLHttpRequest, textStatus, errorThrown, L30333Model.ErrMsg['MSG30333002'], url, {});
                });
        },

        /* SCをお客様に紐づける */
        SetStaffBind: function (arttId, aScId) {

            L3Common.post(L30333Model.Setting.Action.SET_SC_STAFF_BIND,
                {
                    rttId: arttId,
                    scId: aScId
                },
                function (data, textStatus, xhr) {
                    if (data != "0") {
                        L30333Biz.aJaxErrData(L30333Model.ErrMsg['MSG30333013']);
                    }
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    // 不具合174_フォーム認証切れ検知除外対応
                    if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                        L30333Biz.aJaxErrAuthTimeout(textStatus);
                        return;
                    }
                    L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333013'], XMLHttpRequest, textStatus, errorThrown);
                });
        },

        /* SCをお客様に紐づけを解除する */
        SetStaffUnbind: function (arttId) {

            L3Common.post(L30333Model.Setting.Action.SET_SC_STAFF_UNBIND,
                {
                    rttId: arttId
                },
                function (data, textStatus, xhr) {
                    if (data != "0") {
                        L30333Biz.aJaxErrData(L30333Model.ErrMsg['MSG30333014']);
                    }
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    // 不具合174_フォーム認証切れ検知除外対応
                    if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                        L30333Biz.aJaxErrAuthTimeout(textStatus);
                        return;
                    }
                    L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333014'], XMLHttpRequest, textStatus, errorThrown);
                });
        },

        /**
         * 個室予約HTMLを生成
         */
        createPrivateRoomReserv: function (table) {
            var disp = L30333.getTableElement(table.TAreaCd, table.TableNo).find('.L30337-divChip')[0] ? "none" : "block";
            var reservBoard2 = '<div class="L30333-private-room-frame" style="display:' + disp + '">';
            var marginMain = table.PrivateRoomReservList.length == 1 ? "6%" : "3% 6%";
            var marginBottom = table.PrivateRoomReservList.length == 1 ? "5%" : "3%";

            $.each(table.PrivateRoomReservList, function (i, reserv) {
                if (i == 0) {
                    reservBoard2 += '   <div class="L30333-private-room-main" style="margin:' + marginMain + ';">';
                    reservBoard2 += '       <div style="margin-bottom: ' + marginBottom + '">';
                    reservBoard2 += '           <span class="L30333-private-room-name"><p>' + reserv.Name + '</p></span>';
                    reservBoard2 += '           <span class="L30333-private-room-sama">様</span>';
                    reservBoard2 += '       </div>';
                    reservBoard2 += '       <div>ご予約: ' + reserv.StartDate.substr(-5) + '～' + reserv.EndDate.substr(-5) + '</div>';
                    reservBoard2 += '   </div>';
                } else if (i == 1) {
                    reservBoard2 += '   <div class="L30333-private-room-sub">';
                    reservBoard2 += '       <div>';
                    reservBoard2 += '           <span class="L30333-private-room-name"><p>' + reserv.Name + '</p></span>';
                    reservBoard2 += '           <span>様</span>　<span>' + reserv.StartDate.substr(-5) + '～</span>';
                    reservBoard2 += '       </div>';
                    reservBoard2 += '   </div>';
                }
            });

            reservBoard2 += '</div>';
            return reservBoard2;
        },

        /**
         *  個室予約情報の時間監視による更新
         */
        updatePrivateRoomReserv: function () {
            var clearReserv = function () {

                $.each(L30333.PrivateRoomReserv, function (i, val) {
                    if (val != null) {
                        var endDate = new Date(val.EndDate);
                        var nowDate = new Date();
                        if (endDate <= nowDate) {
                            delete L30333.PrivateRoomReserv[i];
                        }
                    }
                });
                L30333.displayPrivateRoomReserv();

                if (L30333.PrivateRoomReserv.length != 0) {
                    $.each(L30333.PrivateRoomReserv, function (i, val) {
                        if (val == null) {
                            L30333.PrivateRoomReserv.splice(i, 1);
                        }
                    });
                }

                setTimeout(clearReserv, 60 * 1000);
            };
            clearReserv();
        },

        /**
         * 座席使用情報取得
         * @param {string} cdTfloor
         * @param {string} areaCd
         * @param {string} tableNo
         */
        serarchSeatList: function (areaCd, tableNo) {
            // URL設定
            var url = L30333Model.Setting.Action.GET_SEAT_LIST;

            // 受け渡しデータ設定
            var param = {
                cdTarea: areaCd,
                cdTableNo: tableNo
            }

            var p = L3Common.post(url, param);
            p.done(function (data) {
                if (data == -1) {
                    L30333.aJaxErrData(L30333Model.ErrMsg['MSG30333032']);
                    /* 処理中パネル非表示 */
                    L3Common.LoadComplete();

                    // ポップアップを非表示
                    $('.seat-list-popup-overlay').hide();
                    $('.seat-list-popup').hide();
                }
                else {
                    // 一覧を削除後に作成
                    $(".seat-list-table").children("tbody").remove();

                    // 画面にデータを表示
                    $.each(data, function (index, value) {
                        var html = "";

                        html += '<tr>';
                        html +=
                            `<td class="sit-time">${value.DtMove}</td>`
                        html +=
                            `<td class="name ellipsis">${value.KjOkyakum}</td>`
                        html +=
                            `<td class="responsibleperson ellipsis">${value.KjTanscmei}</td>`
                        html +=
                            `<td class="model ellipsis">${value.MjSyasyu}</td>`
                        html +=
                            `<td class="number ellipsis">${value.MjNoToroku}</td>`
                        html +=
                            `<td class="purpose ellipsis">${value.MjRtmokuteki}</td>`
                        html +=
                            `<td class="status">${value.CdUkest}</td>`
                        html += "</tr>";

                        $(".seat-list-table").append(html);
                    })
                    /* 処理中パネル非表示 */
                    L3Common.LoadComplete();
                }
            });
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333032'], XMLHttpRequest, textStatus, errorThrown);
            });
        },

        /**
         * 検索情報保持
         * @param {number} type - 検索対象(1: 名前,2: 車番)
         * @param {string} word - 検索文字列
         */
        setSearchInfo: function (type, word) {

            //検索情報
            L30333Model.SearchInfo = {
                //検索状況(検索文字列が空の場合はfalse)
                status: (word) ? true : false,
                //検索対象
                target: type,
                //検索文字列
                word: word
            }
        },

        /* 検索情報初期化 */
        clearSearchInfo: function () {
            //検索情報
            L30333Model.SearchInfo = {
                //検索状況
                status: false,
                //検索対象
                target: '',
                //検索文字列
                word: ''
            }
        },

        /**
         * 検索結果取得
         * @param {object} sInfo - 検索情報
         */
        GetSearchCustomerData: function () {
            var p = L3Common.getPartialView(L30333Model.Setting.Action.GET_SEARCH_CUSTOMER_DATA,
                {
                    target: L30333Model.SearchInfo.target,
                    word: L30333Model.SearchInfo.word
                });
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                L30333.aJaxErr('GetSearchCustomerData');
            });
            return p;
        },

        /**
         *  検索結果格納
         */
        SetSearchCustomerInfo: function (rttId, chipNo, floorCd, url) {
            L30333Model.SearchCustomerInfo = {
                rttId: rttId,
                chipNo: chipNo,
                floorCd: floorCd,
                url: url,
            };
        },

        /**
         *  検索結果クリア
         */
        ClearSearchCustomerInfo: function () {
            L30333Model.SearchCustomerInfo = {
                rttId: "",
                chipNo: "",
                floorCd: "",
                url: ""
            };
        },
        /**
         * クエリ文字列を確認
         */
        CheckSessionCondition: function () {
            //クエリ文字列をキャッシュ
            var sessionObj = L30333Biz.GetSessionObject();

            //検索条件があるか判別
            if (sessionObj.searchType == null || sessionObj.searchType == undefined) return;

            //検索条件を入力
            $("#L30336_SearchText").val(sessionObj.searchValue);

            //検索対象ボタンを活性させる
            L30336._changeSearchBtn(parseInt(sessionObj.searchType));

            L30333Biz.setSearchInfo(sessionObj.searchType, sessionObj.searchValue);

            if (sessionObj.rttId) {
                //該当データ存在チェック
                var targetElm = L30333.getChipElement(sessionObj.rttId, sessionObj.chipNo);

                //該当データがない場合、検索遷移失敗処理
                if (!targetElm.length) {
                    L30333Biz.FailSearchTrans();
                    return;
                }

                //検索状態へ移行
                L30333Biz.SetSessionSearch(sessionObj);

                L30333Biz.SetSearchCustomerInfo(sessionObj.rttId,
                    sessionObj.chipNo,
                    sessionObj.Floor,
                    location.pathname + "?Tab=" + sessionObj.Tab + "&Floor=" + sessionObj.Floor);

                // 検索結果をタブに保存
                L30336.setCustomerInfo(L30333Model.SearchCustomerInfo);

                //対象チップを点灯
                L30333.highlightChip();

                //検索に利用した来店通知IDとチップNoを削除
                L3Common.delSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_RTT);
                L3Common.delSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_CHIPNO);

            }
        },

        /**
         * SessionStorage情報取得
         * @return {object} SessionStorage情報オブジェクト key: value
         */
        GetSessionObject: function () {
            return {
                searchType: L3Common.getSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_TYPE),
                searchValue: L3Common.getSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_VALUE),
                rttId: L3Common.getSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_RTT),
                chipNo: L3Common.getSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_CHIPNO)
            }
        },

        /**
         * SessionStorage情報検索実行時
         */
        SetSessionSearch: function (sObj) {

            //検索対象ボタンを活性させる
            L30336._changeSearchBtn(parseInt(sObj.searchType));

            //検索状態画面に変更
            L30336.setSearch(sObj.searchValue);

        },

        /**
         * 検索遷移失敗処理
         */
        FailSearchTrans: function () {
            //エラーアラート表示
            L3Common.ErrDailog(L30333Const.NO_DATA);
        },

        /* aJaxエラー時の処理 */
        aJaxErrData: function (msg) {
            console.error(msg);
            L3Common.ErrDailog(msg);
            L3Common.LoadComplete();
            Common.errorLog(msg);       // サーバーにエラーlog送信
        },

        /* aJaxエラー時の処理 */
        aJaxErr: function (msg, XMLHttpRequest, textStatus, errorThrown) {
            var err = L3Common.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown);
            if (msg != undefined && msg != "") {
                msg = msg + ":";
            }
            console.error(XMLHttpRequest);
            L3Common.ErrDailog(msg + err);
            L3Common.LoadComplete();
            Common.errorLog(msg + err); // サーバーにエラーlog送信
        },

        /*
         * ajaxのレスポンスがログイン画面のHTMLか判定する処理
         * 対応No:不具合-174
         */
        isLoginHTML: function (data) {
            try {
                var target = $($.parseHTML(data)).find(L30333Const.LOGIN_HTML_CHK_SLCTR);
                return (target.length > 0);
            } catch (e) {
                return false;
            }
        },

        /*
         * ログイン画面への遷移処理
         * 対応No:不具合-174
         */
        transitionToLogin: function () {
            //遷移先をログイン画面としてログイン画面へ飛ばされる為、
            //リロードすることで現在の画面を遷移先として
            //基盤にログイン画面へ遷移処理をさせる
            location.reload();
            return true;
        },

        /*
         * aJaxエラー時の処理
         * 対応No:不具合-174
         * aJaxErr()との違い：
         * 　①ログ出力しない点
         * 　②ダイアログ表示後ログイン画面に遷移
         *   ③フォーム認証切れ判定を返却して
         *     リダイレクトが行われるまでの間に
         *     呼出元で後続処理を行わないように処理を終了させる
         */
        aJaxErrAuthTimeout: function (textStatus) {
            // ダイアログ表示
            L3Common.ErrDailog(L30333Model.ErrMsg['MSG30333023']);

            //ログイン画面へ遷移
            L30333Biz.transitionToLogin();

            return true;
        },

        /**
         * RFID画面取得
         */
        ShowRFID: function (cd_rtt) {
            var p = L3Common.getPartialView(L30333Model.Setting.Action.SHOW_RFID,
                {
                    rttId: cd_rtt
                });
            p.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                return;
            });
            return p;
        },

        /**
         * RFID削除
         */
        DeleteRFID: function (cd_rtt) {

            var ret = L3Common.post(L30333Model.Setting.Action.DELETE_RFID,
                {
                    cdRtt: cd_rtt
                });

            ret.done(function (data) {

                if (data == -1) {
                    //エラー
                    L30333Biz.aJaxErrData(L30333Model.ErrMsg['MSG30333016']);
                }

            });
            ret.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 不具合174_フォーム認証切れ検知除外対応
                if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                    L30333Biz.aJaxErrAuthTimeout(textStatus);
                    return;
                }
            });

        },

        /**
         * 座席の使用回数をインクリメント
         * @param {string} tableNo
         * @param {string} areaCd
         */
        setSeatCountIncrement: function (tableNo, areaCd) {
            var parent = $('[data-area-id="' + areaCd + '"]');
            var child = parent.find('[data-table-id="' + tableNo + '"]');
            var tableCount = child.children('.table-count');
            var count = Number(tableCount.text());
            tableCount.text(++count).toString();
        },

        /**
         * テーブル管理をしない場所の移動回数をインクリメント
         * @param {string} areaCd
         */
        setMoveCountIncrement: function (areaCd) {
            var parent = $('[data-area-id="' + areaCd + '"]');
            var tableCount = parent.find('.table-count');
            var count = Number(tableCount.text());
            tableCount.text(++count).toString();
        },

        /**
         * 移動回数取得
         */
        serarchMoveCount: function () {
            // URL設定
            var url = L30333Model.Setting.Action.GET_MOVE_COUNT;

            var p = L3Common.post(url);
            p.done(function (data) {
                $('.area').each(function () {
                    const areaId = $(this).data('area-id');
                    $.each(data, function (index, value) {
                        // エリアコードが同じ場合
                        if (areaId == value.Id) {
                            // テーブルが0件ではない場合
                            if (value.Tables.length != 0) {
                                $.each(value.Tables, function (index, table) {
                                    // 移動回数が0回ではない場合
                                    if (table.SitCount != 0) {
                                        var element = $('[data-area-id="' + areaId + '"]').find('[data-table-id="' + table.Id + '"]');
                                        element.find('a').text(table.SitCount);
                                    }
                                });
                            }
                            else {
                                var element = $('[data-area-id="' + areaId + '"]');
                                if (value.MoveCount != 0) {
                                    element.find('a').text(value.MoveCount);
                                }
                            }
                            return false;
                        }
                    })
                });

            });
            p.fail(function () {
                console.log("移動回数取得エラー");
            });
        }
    }
})()

/* aJaxエラー時の処理 */
L30333Biz.ajaxErrDataNoLog = function (msg) {
    console.error(msg);
    L3Common.ErrDailog(msg);
    L3Common.LoadComplete();
}

// 初期化
$(function () {
    L30337.Load()

    var log = new L3Log('SC9L30333', '');

    // PUSH通知処理初期化
    if (!L3Common.isNullOrEmpty(icrop)) {
        icrop.push.C_COMMAND_RAWXML = "icrop:lgin:"
        // PUSH通知ログインユーザー名を設定
        icrop.getUser = function () {
            return L30333.FUNC_ID + '@' + L30333Model.Setting.CdKaisya + L30333Model.Setting.CdTenpo
        }
    }

    gPushQueue.pushIntervalTimer = 100
    // メッセージキューコールバックを設定
    gPushQueue.SetPopCallBack(function (pushData) {
        var url = "";
        var param = {};
        pushData.forEach(function (elm) {
            log.info('0000', 'PUSH通知受信 ID:' + elm.id, elm.para)
            switch (elm.id) {
                case 2030:  // 来店受付通知
                    url = L30333Model.Setting.Action.GET_CHIP_AREA;
                    param = {
                        rttId: elm.para.rttCd,
                        chipNo: 1
                    };
                    L3Common.post(url, param,
                        function (model) {
                            var chip = L30333.getChipElement(elm.para.rttCd, 1)
                            if (chip.length > 0) {
                                L30333Biz.updateChip(elm.para.rttCd, 1)
                            }
                            else {
                                L30333Biz.createChip(elm.para.rttCd, 1, model.AreaCode, model.TableNo)
                            }
                            L30333.closePopup(model.AreaCode)
                        },
                        function (XMLHttpRequest, textStatus, errorThrown) {
                            // 不具合174_フォーム認証切れ検知除外対応
                            if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                L30333Biz.aJaxErrAuthTimeout(textStatus);
                                return;
                            }
                            L30333.aJaxErrChipDataFail(XMLHttpRequest, textStatus, errorThrown, 'push 2030', url, param);
                        });

                    L30336.load()
                    break
                case 2330:  //来店通知
                    url = L30333Model.Setting.Action.GET_CHIP_AREA;
                    param = {
                        rttId: elm.para.rttCd,
                        chipNo: 1
                    };
                    L3Common.post(url, param,
                        function (model) {
                            var chip = L30333.getChipElement(elm.para.rttCd, 1)
                            if (chip.length > 0) {
                                L30333Biz.updateChip(elm.para.rttCd, 1)
                            }
                            else {
                                L30333Biz.createChip(elm.para.rttCd, 1, model.AreaCode, model.TableNo)
                            }
                        },
                        function (XMLHttpRequest, textStatus, errorThrown) {
                            // 不具合174_フォーム認証切れ検知除外対応
                            if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                L30333Biz.aJaxErrAuthTimeout(textStatus);
                                return;
                            }
                            L30333.aJaxErrChipDataFail(XMLHttpRequest, textStatus, errorThrown, 'push 2330', url, param);
                        });

                    L30336.load()
                    break
                case 3460:  // 拭上完了通知
                    var chip = L30333.getChipElement(elm.para.rttCd, 1)
                    if (chip.length > 0)
                        L30333Biz.updateChip(elm.para.rttCd, 1)
                    break
                case 4030:  // 人エリア移動
                    var onComp = function () {
                        L30333.closePopup(elm.para.movePrevTenpoArea)
                        L30333.closePopup(elm.para.moveNextTenpoArea)

                        L30333.displayPrivateRoomReserv()
                        L30333.checkAllScrollButton()
                    }

                    // 移動元更新
                    var src = new $.Deferred()
                    var prevArea = $(L3Common.formatString('.area[data-area-id="{0}"]', elm.para.movePrevTenpoArea))
                    if (prevArea.length == 0) {
                        // 別フロアからの移動時は移動元更新は無し
                        src.resolve()
                    }
                    else if (prevArea.data('disp-capa-mode') != '0') {
                        // テーブル
                        var chip = L30333.getChipElement(elm.para.rttCd, elm.para.ChipNo)
                        var tableNo = chip.parents('.table').data('table-id')
                        var p = L30333.loadVisitorTable(elm.para.movePrevTenpoArea, tableNo)
                        p.done(function () {
                            src.resolve()
                        })
                    }
                    else {
                        // エリア
                        L30333.removeChip(elm.para.rttCd, elm.para.ChipNo)
                        src.resolve()
                    }

                    // 移動先更新
                    var updateDst = function () {
                        var dst
                        if (!L3Common.isNullOrEmpty(elm.para.tableNo) && elm.para.tableNo != '') {
                            // テーブル
                            dst = L30333.loadVisitorTable(elm.para.moveNextTenpoArea, elm.para.tableNo)
                        }
                        else {
                            // エリア
                            dst = L30333Biz.createChip(elm.para.rttCd, elm.para.ChipNo, elm.para.moveNextTenpoArea, elm.para.tableNo)
                        }

                        dst.done(onComp)
                    }
                    src.done(updateDst)

                    // タブを更新
                    L30336.load();

                    break
                case 4040:  // 作業状況通知
                    var i = 1;
                    while ('rttCd' + i in elm.para) {
                        var rtt = elm.para['rttCd' + i]
                        L30333Biz.updateChip(rtt, 1)
                        i++;
                    }
                    break
                case 4120:  // 退店通知
                    if (elm.para.operationKbn == '0') {         // 退店登録
                        if (elm.para.chipKb == '1') {
                            L30333.removeChip(elm.para.rttCd)
                        }
                        else if (elm.para.chipKb == '2') {
                            L30333.removeChip(elm.para.rttCd, elm.para.ChipNo)
                        }
                        L30333.closePopup()
                        L30333.checkAllScrollButton()
                    }
                    else if (elm.para.operationKbn == '1') {    // 退店キャンセル
                        var chip = L30333.getChipElement(elm.para.rttCd, 1)
                        if (chip.length == 0) {
                            url = L30333Model.Setting.Action.GET_CHIP_AREA;
                            param = {
                                rttId: elm.para.rttCd,
                                chipNo: elm.para.ChipNo
                            };
                            L3Common.post(url, param,
                                function (model) {
                                    L30333Biz.createChip(elm.para.rttCd, elm.para.ChipNo, model.AreaCode, model.TableNo)
                                    L30333.closePopup(model.AreaCode)
                                },
                                function (XMLHttpRequest, textStatus, errorThrown) {
                                    // 不具合174_フォーム認証切れ検知除外対応
                                    if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                        L30333Biz.aJaxErrAuthTimeout(textStatus);
                                        return;
                                    }
                                    L30333.aJaxErrChipDataFail(XMLHttpRequest, textStatus, errorThrown, 'push 4120', url, param);
                                })
                        }
                    }
                    L30333.displayPrivateRoomReserv();

                    L30336.load()
                    break
                case 4150:  // チップコピー通知
                    if (elm.para.copyKb == '0') {
                        // コピー
                        if (!L3Common.isNullOrEmpty(elm.para.tableNo) && elm.para.tableNo != '') {
                            L30333.loadVisitorTable(elm.para.tAreaCd, elm.para.tableNo)
                        }
                        else {
                            var chip = L30333.getChipElement(elm.para.rttCd, elm.para.ChipNo)
                            if (chip.length > 0) {
                                L30333Biz.updateChip(elm.para.rttCd, elm.para.ChipNo)
                            }
                            else {
                                L30333Biz.createChip(elm.para.rttCd, elm.para.ChipNo, elm.para.tAreaCd, elm.para.tableNo)
                            }
                        }
                        // コピー先の個室予約を消す
                        var r = L30333.getTableElement(elm.para.tAreaCd, elm.para.tableNo).find(L30333Const.PRIVATE_ROOM_RESERV);
                        if (r.length > 0) {
                            r.hide();
                        }
                        L30333.closePopup(elm.para.tAreaCd)

                    }
                    else if (elm.para.copyKb == '1') {
                        // 統合
                        var updateTable = function (chipNo) {
                            var d = new $.Deferred()
                            var chip = L30333.getChipElement(elm.para.rttCd, chipNo)
                            var area = chip.parents('.area')
                            if (area.data('disp-capa-mode') != '0') {
                                var areaCd = area.data('area-id')
                                var tableNo = chip.parents('.table').data('table-id')
                                L30333.loadVisitorTable(areaCd, tableNo)
                                d.resolve()
                            }
                            else if (chipNo != 1) {
                                L30333.removeChip(elm.para.rttCd, elm.para.ChipNo)
                                d.resolve()
                            }
                            return d
                        }

                        $.when(updateTable(1),
                            updateTable(elm.para.ChipNo))
                            .done(function () {
                                L30333.displayPrivateRoomReserv();
                            })
                    }

                    break
                case 4180:  // SC在店設定

                    if (L30333Model.Setting.KbShowSC == L30333Const.SC_SHOW_KB.ON) {
                        // SC情報取得
                        L30333Biz.GetScInfo()
                    }
                    break
                case 2040:  // 目的編集通知
                case 4010:  // 担当通知
                case 4140:  // 顔/目的紐づけ通知
                case 4240:  // 受付詳細情報変更通知
                case 4280:  // 新規お客様名変更操作
                    var chips = L30333.getChipElements(elm.para.rttCd)
                    chips.map(function (idx, element) {
                        var chip = $(element);
                        if (chip.parents('.area').data('disp-capa-mode') != '0') {
                            var areaCd = chip.parents('.area').data('area-id')
                            var table = chip.parents('.table').data('table-id')
                            L30333.loadVisitorTable(areaCd, table)
                        }
                        else {
                            var chipNo = chip.find('.L30337-divChip').data('chip-no');
                            L30333Biz.updateChip(elm.para.rttCd, chipNo)
                        }
                    });
                    break
                case 4360:  // メモ更新通知
                case 4390:  // RFID更新通知

                    var chip = L30333.getChipElement(elm.para.rttCd, 1)
                    if (chip.length > 0) {
                        if (chip.parents('.area').data('disp-capa-mode') != '0') {
                            var areaCd = chip.parents('.area').data('area-id')
                            var table = chip.parents('.table').data('table-id')
                            L30333.loadVisitorTable(areaCd, table)
                        }
                        else {
                            L30333.loadVisitorGroup(elm.para.rttCd)
                        }
                    }
                    break
                case 4200:  // 来店通知の削除通知
                case 4220:  // 来店通知の非通知通知
                    var kb = elm.para.deleteKb;
                    if (kb == '1') {         // 来店通知の削除/来店通知の非通知
                        L30333.closePopup()
                        L30333.removeChip(elm.para.rttCd)
                    }
                    else if (kb == '0') {    // 来店通知の削除取消/来店通知の非通知取消
                        // おもてなし-1018対応
                        var beforeRemoveCnt = $('.L30337-chip-wrap').length;
                        $('.L30337-chip-wrap').remove();
                        var afterRemoveCnt = $('.L30337-chip-wrap').length;
                        // おもてなし-1018 調査用にログを埋め込む
                        if (afterRemoveCnt != 0) {
                            var countErrorObj = { "method": "SetPopCallBack", "code": "おもてなし-1018", "type": "remove fail", "beforeRemoveCnt": beforeRemoveCnt, "afterRemoveCnt": afterRemoveCnt };
                            Common.errorLog(JSON.stringify(countErrorObj));

                            // 削除を別の方法でリトライ
                            var myChips = document.querySelectorAll('div.L30337-chip-wrap');
                            Array.prototype.forEach.call(myChips, function (elm) {
                                elm.parentNode.removeChild(elm);
                            });

                            var afterRemoveCnt2 = $('.L30337-chip-wrap').length;
                            if (afterRemoveCnt2 != 0) {
                                var countErrorObj = { "method": "SetPopCallBack", "code": "おもてなし-1018", "type": "remove retry fail", "beforeRemoveCnt": beforeRemoveCnt, "afterRemoveCnt2": afterRemoveCnt2 };
                                Common.errorLog(JSON.stringify(countErrorObj));
                            }
                        }

                        // 来店情報取得
                        var p = L30333.loadAllVisitor()
                        p.done(function () {
                            L30333.checkAllScrollButton()
                        })
                    }

                    L30336.load()
                    break
                case 4270:  // 作業報告通知
                    L30333.setWarning(elm.para.rttCd, elm.para.ChipNo, elm.para.reportKb)
                    break
                case 4290:  // 個室予約情報変更通知
                    L30333.getChangedPrivateRoomReserv(elm.para.yoyakuCd)
                    break
            }
        })
    })
    var pushIds = [
        2030,   // 来店受付通知
        3460,   // 拭上完了通知
        4010,   // 担当通知
        4030,   // 人エリア移動
        4040,   // 作業状況通知
        4120,   // 退店通知
        4140,   // 顔/目的紐づけ通知
        4150,   // チップコピー通知
        4180,   // SC在店通知
        4200,   // 来店通知の削除通知
        4220,   // 来店通知の非通知通知
        4240,   // 受付詳細情報変更通知
        4270,   // 作業報告通知
        4280,   // 新規お客様名変更操作
        2040,   // 来店目的登録通知
        2330,   // 来店通知
        4360,   // メモ更新通知
        4390,   // RFID更新通知
        4290    // 個室予約情報変更通知
    ]
    gPushQueue.SetPushAbleId(pushIds)

    //SessionStorage用定数をCommonConstに取得
    L3Common.getSessionConst();

    // 来店情報取得
    var p = L30333.loadAllVisitor()
    p.done(function () {
        L30333.checkAllScrollButton();
        L30333Biz.CheckSessionCondition();
        // PUSH通知キュー監視開始
        gPushQueue.StartMonitor();
    });

    // 個室予約情報取得
    var reserv = L30333.getPrivateRoomReserv()
    reserv.done(function () {
        L30333Biz.updatePrivateRoomReserv();
    });

    // 自動リフレッシュ有効
    L30333.toggleAutoRefresh()

    // ダブルクリックイベントコールバック設定
    L30337.ShowDetailView = function (id, chipNo) {
        L30333.toggleAutoRefresh()

        L3Common.Loading()

        // 詳細表示
        gPushQueue.StopMonitor();
        SC9L00243.Show(id, chipNo, "", '2', '2', '2', '2', '2', '2',
            // callBackLoadComplete
            function () {
                L3Common.LoadComplete()
            },
            // callBackRegist
            function () {
                L30333.toggleAutoRefresh()
                gPushQueue.StartMonitor();
            },
            // callBackCancel
            function () {
                L30333.toggleAutoRefresh()
                gPushQueue.StartMonitor();
            })
    }

    // 警告タップイベントコールバック設定
    L30337.RecognizeWarning = function (id, chipNo, type) {
        switch (type) {
            case L30337Const.WARNING_TYPE.C_NONE:
                break;
            case L30337Const.WARNING_TYPE.C_COMPLETED:
                L30333Biz.setWorkStat(id, chipNo, '0', '1')
                break;
            case L30337Const.WARNING_TYPE.C_DELAYED:
                L30333Biz.setWorkStat(id, chipNo, '1', '0')
                break;
            case L30337Const.WARNING_TYPE.C_TEA_TIME_FIRST:
                //呈茶は何もしない
                break;
            case L30337Const.WARNING_TYPE.C_TEA_TIME:
                L30333Biz.checkTsiji(id, chipNo)
                break;
        }
    }

    // 同伴者リスト表示イベントハンドラ設定
    L30337.CompanionView = function (attr) {
        var d = new $.Deferred()
        var p = L30333.getCompanionView(attr.id, attr.chipNo, attr.areaCode, attr.areaKb, attr.tableNo)
        p.done(function () { d.resolve() })
        p.fail(function () { d.reject() })
        return d
    }

    // SC表示区分がONの場合
    if (L30333Model.Setting.KbShowSC == L30333Const.SC_SHOW_KB.ON) {
        // SC情報取得
        L30333Biz.GetScInfo()

        // ドラッグアンドドロップ機能拡張 - z-index重なり対応
        L30333.dropExtend();

        /* SCエリアへドロップ */
        $("#ScAreaList").droppable({
            accept: ".L30337-divChip",
            greedy: true,
            tolerance: 'pointer',
            drop: function (event, ui) {

                var id = L30337Model.draggingData.id;
                var no = L30337Model.draggingData.chipNo;
                var chip = L30337.getChipCustomAttributes($(L3Common.formatString('.L30337-divChip[data-id="{0}"][data-chip-no="{1}"]', id, no)));

                // SCが紐づいていたら解除する
                L30333Biz.SetStaffUnbind(chip.id);

                event.stopPropagation();

                event.preventDefault();
            }
        });
        // SCエリア開閉ボタンイベント
        $('.SCAreaButton').on('click', function (e) {
            L30333.onClkSCAreaBtn();
        });

        /* SCエリア */
        $("#ScAreaList").scroll(function () {
            L30333.dispScroll(this, '.ScScrollUp', '.ScScrollDown');
        });
        $(".ScScrollUp").on("click", function () {
            $("#ScAreaList").animate({ scrollTop: ($("#ScAreaList").scrollTop() - 59 * 10) }, "fast");
        });
        $(".ScScrollDown").on("click", function () {
            $("#ScAreaList").animate({ scrollTop: ($("#ScAreaList").scrollTop() + 59 * 10) }, "fast");
        });

        /* SCステータス更新 */
        $(document).on('change', 'select[id*=ScStatusList-]', function (e) {
            L30333.setScChipStatus(e);
        });

        /* SC戻り時間更新 */
        $(document).on('change', 'select[id*=ScOutTime-]', function (e) {
            L30333.setScChipStatus(e);
        });
    }

    // 移動ボタンへのドロップ
    $('.move-btn').droppable({
        accept: '.' + L30333Const.C_CLASS_CHIP,
        drop: function (event, ui) {
            var target = $(event.target)
            var id = L30337Model.draggingData.id
            var no = L30337Model.draggingData.chipNo
            var chipType = L30337Model.draggingData.chipType
            var tableNo = L30337Model.draggingData.tableNo
            var areaCd = L30333.getButtonAreaCd(target)
            var floorCd = L30333.getButtonFloorCd(target)
            var btnKb = target.data('btn-kb')
            var tsijiKb = L30337Model.draggingData.tsijiKb
            var warningtype = L30337Model.draggingData.warningtype
            var fteicyaflg = L30337Model.draggingData.fteicyaFlg
            //var RFID = target.data('RFID')

            if (btnKb == '1 ') {
                var date = L30337Model.draggingData.dtretTime
                var time = L30337Model.draggingData.tmretTime
                var p = L30333.openReturnTimeInputDlg(date, time)
                p.done(function () {
                    L30333Biz.moveFloor(id, no, tsijiKb, warningtype, fteicyaflg, floorCd, areaCd, L30337Model.draggingData.areaCode, tableNo, chipType, btnKb, L30333.date, L30333.time)

                    //RFID紐づけ解除処理
                    if (L30337.getCustomAttributes(id, no).RFID) {
                        L30333Biz.DeleteRFID(id);
                    }

                })
            }
            else {
                L30333Biz.moveFloor(id, no, tsijiKb, warningtype, fteicyaflg, floorCd, areaCd, L30337Model.draggingData.areaCode, tableNo, chipType, btnKb, '', '')
            }

            event.stopPropagation()
        }
    })

    // 退店ボタンへのドロップ
    $('#out-btn').droppable({
        accept: '.' + L30333Const.C_CLASS_CHIP,
        drop: function (event, ui) {

            // ドラッグ&ドロップの連続操作による書き換えで不整合を起こさないようにクローンする
            var cloneDraggingData = $.extend(true, {}, L30337Model.draggingData);

            var outProc = function () {
                var p = L30333Biz.registOutside(
                    cloneDraggingData.id,
                    cloneDraggingData.chipNo,
                    cloneDraggingData.customerNo,
                    cloneDraggingData.chipType);

                p.done(function (data) {
                    switch (data) {
                        case "0001":     // DBエラー
                            L30333Biz.ajaxErrDataNoLog(L30333Model.ErrMsg['MSG30333004'])
                            break;
                        case "0002":     // 受付未完了エラー
                            L30333Biz.aJaxErrDataNoLog(L30333Model.ErrMsg['MSG30333011']);
                            break;
                    }
                });
            };
            if (cloneDraggingData.chipType == '2') {
                outProc();
            }
            else {
                var d = L30333Biz.getFreeWash(cloneDraggingData.id)
                d.done(function (washNo) {
                    if (washNo == -2) {
                        L30333Biz.ajaxErrDataNoLog(L30333Model.ErrMsg['MSG30333011'])
                    }
                    else if (washNo == -1 || L30333Model.Setting.WashManage == "0"
                        || (L30333Model.Setting.WashManage == "2" && cloneDraggingData.PurposeCode == "20")) {
                        // 洗車無し
                        // 洗車管理有無区分が0: なしの時
                        // 洗車管理有無区分が2: セルフ且つ、来店目的コードが20: 洗車の時
                        outProc();
                    }
                    else if (0 <= washNo) {
                        L3Common.openDialog('洗車キャンセル確認',
                            '未完了の洗車予約が存在します。<br>予約をキャンセルしますか？',
                            function () {
                                var cancel = L3Common.post(L30333Model.Setting.Action.CANCEL_WASH,
                                    {
                                        rttId: cloneDraggingData.id
                                    });

                                cancel.done(function () {
                                    outProc();
                                })
                                cancel.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                                    // 不具合174_フォーム認証切れ検知除外対応
                                    if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                        L30333Biz.aJaxErrAuthTimeout(textStatus);
                                        return;
                                    }
                                    L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333025'], XMLHttpRequest, textStatus, errorThrown);
                                });
                            },
                            function (data) {
                            }
                        )
                    }
                }).fail(function (XMLHttpRequest, textStatus, errorThrown) {
                    // 不具合174_フォーム認証切れ検知除外対応
                    if (textStatus === L30333Const.ERROR_TYPE.AUTH_TIMEOUT) {
                        L30333Biz.aJaxErrAuthTimeout(textStatus);
                        return;
                    }
                    L30333Biz.aJaxErr(L30333Model.ErrMsg['MSG30333024'], XMLHttpRequest, textStatus, errorThrown);
                })
            }

            event.stopPropagation()
        }
    })

    // テーブルへのドロップ
    $('.table').droppable({
        accept: L3Common.formatString('.{0}, img.L30337-imgCompanionIcon', L30333Const.C_CLASS_CHIP),
        tolerance: "pointer",
        drop: function (event, ui) {
            L30333.onTableDrop(event, ui, null);
        }
    })

    // テーブル管理しないエリアへのドロップ
    $('.area-chips').droppable({
        accept: L3Common.formatString('.{0}, img.L30337-imgCompanionIcon', L30333Const.C_CLASS_CHIP),
        tolerance: "pointer",
        drop: function (event, ui) {
            L30333.onAreaChipsDrop(event, ui, null);
        }
    })

    // RFIDチップへのドロップ
    $('.L30336-rfid').droppable({
        accept: L3Common.formatString('.{0}, img.L30337-imgCompanionIcon', L30333Const.C_CLASS_CHIP),
        tolerance: "pointer",
        drop: function (event, ui) {
            L30333.onRFIDDrop();
        }
    })

    //テーブルに高さを指定
    $(".layout-table > tbody").height($(".main").height());

    //スクロール上ボタン　押下時処理
    $(".scrollArrowUp").on("click", function (e) {
        //クリック要素をキャッシュ
        var $self = $(e.target);
        //現在のスクロール量を取得
        var isY = $self.parents('.' + L30333Const.C_CLASS_SCROLLABLE).scrollTop();
        //スクロール計算
        if ($self.hasClass('scrollEnterShopArrow')) {
            var area = $self.parents('td').length > 0;
            if (area) {
                var scale = $self.parents('.chip-scrollable ').height() / 2;
                var doneY = ((isY - scale) > 0) ? isY - scale : 0;
            }
            else {
                var doneY = ((isY - L30333.moveY * 4) > 0) ? isY - L30333.moveY * 4 : 0;
            }
        }
        else {
            var doneY = ((isY - L30333.moveY) > 0) ? isY - L30333.moveY : 0;
        }
        //スクロール処理
        $self.parents('.' + L30333Const.C_CLASS_SCROLLABLE).animate({ scrollTop: doneY }, 250, function () {
            //スクロールボタン表示確認
            L30333.checkAllScrollButton()

            L30333.closePopup($self.parents('.area').data('area-id'))
        });

        e.stopPropagation()
    });

    //スクロール下ボタン　押下時処理
    $(".scrollArrowDown").on("click", function (e) {
        //クリック要素をキャッシュ
        var $self = $(e.target);
        //現在のスクロール量を取得
        var isY = $self.parents('.' + L30333Const.C_CLASS_SCROLLABLE).scrollTop();
        //スクロール計算
        if ($self.hasClass('scrollEnterShopArrow')) {
            var area = $self.parents('td').length > 0;
            if (area) {
                var doneY = isY + $self.parents('.chip-scrollable ').height() / 2;
            }
            else {
                var doneY = isY + L30333.moveY * 4;
            }
        }
        else {
            var doneY = isY + L30333.moveY;
        }
        //スクロール処理
        $self.parents('.' + L30333Const.C_CLASS_SCROLLABLE).animate({ scrollTop: doneY }, 250, function () {
            //スクロールボタン表示確認
            L30333.checkAllScrollButton()

            L30333.closePopup($self.parents('.area').data('area-id'))
        })

        e.stopPropagation()
    });

    // 座席の使用回数リンク 押下時処理
    $(".table-count").on("click", function (event) {
        // 遷移機能停止
        event.preventDefault();
        var target = $(event.target);
        var areaCd = L30333.getAreaCd(target.parents('.area'));
        var tableNo = target.parents().attr('data-table-id');

        /* 処理中パネル非表示 */
        L3Common.Loading()

        // ポップアップを表示
        $('.seat-list-popup-overlay').show();
        $('.seat-list-popup').show();

        L30333Biz.serarchSeatList(areaCd, tableNo);
    });

    // 閉じるボタン 押下時処理
    $(".seat-list-popup-btn").on("click", function () {
        // ポップアップを非表示
        $('.seat-list-popup-overlay').hide();
        $('.seat-list-popup').hide();
    })

    // 背景 押下時処理
    $(".seat-list-popup-overlay").on("click", function () {
        // ポップアップを非表示
        $('.seat-list-popup-overlay').hide();
        $('.seat-list-popup').hide();
    })

    // 検索コールバック関数登録
    L30336.setSearchCallBack(L30333.onclickSearch);
    L30336.setSearchClearCallBack(L30333.onclickSearchClear);

    // 移動回数表示処理
    L30333Biz.serarchMoveCount();
})
