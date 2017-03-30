//
// SRC_VERSION=00.01.00
// 作成者：NTPS 伊藤
// 作成日：2017/03/24
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017/03/24       NTPS 伊藤        新規作成
//

/**
 *グローバル変数
 */

// 画面処理
var L30333
// ビジネスロジック
var L30333Biz
// 画面データモデル
var L30333Model

(function () {
    //
    L30333Model = {
        Setting: {
            CdKaisya: '',
            CdTenpo: '',
            Floor: '',

            // アクションパス保持用
            Action: {
                GET_CHIP_DATA: '',
                MOVE_AREA: '',
                MOVE_TABLE: '',
                REGIST_OUTSIDE: '',
                COPY: '',
                MERGE: ''
            }
        }
    }

    //
    L30333 = {
        FUNC_ID: "SC9L30333",
        /**
         * チップ要素取得
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @return {jQuery.Element}
         */
        getChipElement: function (rttId, chipNo) {
            return $(L3Common.formatString('.L30337-divChip[data-id="{0}"][data-chip-no="{1}"]', rttId, chipNo))
        },

        getRttID: function (selector) {
            return selector.data('id')
        },

        getChipNo: function (selector) {
            return selector.data('chip-no')
        },

        getAreaCd: function (selector) {
            if (L3Common.isNullOrEmpty(selector))
                return ''
            return selector.data('area-id')
        },

        getTableNo: function (selector) {
            if (L3Common.isNullOrEmpty(selector))
                return ''
            return selector.data('table-id')
        },

        getButtonAreaCd: function (selector) {
            if (L3Common.isNullOrEmpty(selector))
                return ''
            return selector.data('area-id')
        },

        /**
         * チップ削除
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        removeChip: function (rttId, chipNo) {
            var item = L30333.getChipElement(rttId, chipNo)
            item.remove()
        },

        /**
         * ドラッグイベント設定
         */
        setDraggable: function (selector) {
            var attr = L30337.getChipCustomAttributes(selector)
            selector.draggable({
                cursor: 'move',
                helper: 'clone',
                scroll: false,
                zIndex: 200,
                start: function (event, ui) {
                    var model = L30337.getChipCustomAttributes($(event.target))
                    L30337Model.draggingData = model
                },
                stop: function (event, ui) {
                    L30337Model.draggingData = {}
                }
            })
        },

        /**
         * チップソート
         */
        sortLocalChip: function (areaCd) {
            var area = $(L3Common.formatString('.area[data-area-id="{0}"]', areaCd))
            if (area.length == 0 || area[0].getAttribute('data-disp-capa-mode') != '0')
                return

            var root = area.find('.area-chips')
            var chips = area.find('.L30337-divChip').detach()

            chips.sort(function (a, b) {
                // 作業完了比較
                var aWorkComp = a.getAttribute('data-completed')
                var bWorkComp = b.getAttribute('data-completed')
                if (aWorkComp == 'True' && bWorkComp == 'False')
                    return -1
                else if (aWorkComp == 'False' && bWorkComp == 'True')
                    return 1

                // 引渡予定時間比較
                var aOutTime = a.getAttribute('data-out-time')
                var bOutTime = b.getAttribute('data-out-time')
                if (aOutTime != bOutTime) {
                    if ("" == aOutTime && "" == bOutTime) {
                        // 両方引渡が空の場合は受付日時を比較
                        var aInTime = a.getAttribute('data-in-time')
                        var bInTime = b.getAttribute('data-in-time')
                        return (new Date(aInTime)).getTime() -
                               (new Date(bInTime)).getTime()
                    }
                    else if ("" == bOutTime)
                        return -1
                    else if ("" == aOutTime)
                        return 1

                    return (new Date(aOutTime)).getTime() -
                           (new Date(bOutTime)).getTime()
                }

                // チップ区分比較
                var aChipType = a.getAttribute('data-chip-type')
                var bChipType = b.getAttribute('data-chip-type')
                return aChipType - bChipType
            })

            $.each(chips, function (index, elm) {
                root.append(elm)
            })
        },

        /**
         * 警告表示切替
         */
        setWarning: function (id, no, state) {
            var chip = getChipElement(id, no)
            switch (state) {
                case '0':   // 作業完了
                    chip.data('check-completed', 'True')
                    break;
                case '1':   // 作業遅延
                    chip.data('check-delayed', 'True')
                    break;
                case '2':   // 再呈茶
                    chip.data('check-tea-time', 'True')
                    break;
            }
            L30337.setWarning(chip)
        },

        resetChipEvent: function (chip) {
            L30333.setDraggable(chip)
            L30337.resetChipEvent()
        },


        openReturnTimeInputDlg: function () {
            var p = new $.Deferred()
            var dlg = SC9L30339.openTimeDialog(
                '戻り時間入力',
                new Date(),
                'キャンセル',
                '決定',
                function () {
                    p.reject()
                },
                function () {
                    L30333.time = SC9L30339.getDateTimeValue();
                    console.log(L30333.time)
                    p.resolve()
                },
                'drumroll',
                15,
                0,
                0)
            return p
        },

        // 同伴者リスト
        getCompanionView: function (id, no) {
            L3Common.getPartialView(L30333Model.Setting.Action.GET_COMPANION_DATA,
                {
                    rttId: id,
                    chipNo: no
                },
                function (response) {
                    if (/L30337-imgCompanion/.test(response)) {
                        var list = $(L3Common.formatString('body > .L30337-divCompanionList[data-id="{0}"][data-chip-no="{1}"]', id, no))

                        // 存在チェック
                        if (list.length == 0) {
                            list = $('body').append(response)
                        }
                        else {
                            list.load(response)
                        }

                        var images = list.find('img.L30337-imgCompanionIcon')
                        if (images.length > 0) {
                            images.draggable({
                                cursor: 'copy',
                                helper: 'clone',
                                scroll: false,
                                zIndex: 20,
                                start: function (event, ui) {
                                    L30337Model.draggingData.id = id
                                    L30337Model.draggingData.chipNo = no
                                    L30337Model.draggingData.customerNo = $(event.target).data('customer-no')
                                },
                                stop: function (event, ui) {
                                    L30337Model.draggingData = {}
                                }
                            })
                            L30337.resetChipEvent()
                        }
                    }
                })
        },

        loadAllVisitor: function () {
            var p = new $.Deferred();

            // 部分ビュー取得
            L3Common.getPartialView(L30333Model.Setting.Action.GET_ALL_VISITOR,
                {
                    floorCd: L30333Model.Setting.Floor
                },
                function (data) {
                    var chips = $.parseHTML(data)
                    // 各チップを表示エリアに振り分け
                    $.each(chips, function (index, element) {
                        var attr = L30337.getChipCustomAttributes($(element))
                        if (L3Common.isNullOrEmpty(attr.tableNo) || attr.tableNo == "") {
                            $(L3Common.formatString('.area[data-area-id="{0}"] .area-chips', attr.areaCode)).append(element)
                        }
                        else {
                            $(L3Common.formatString('.area[data-area-id="{0}"] .table[data-table-id="{1}"]', attr.areaCode, attr.tableNo)).append(element)
                        }

                        L30333.getCompanionView(attr.id, attr.chipNo)
                    })

                    // ドラッグイベント初期化
                    L30333.setDraggable($('.L30337-divChip'))

                    // 全チップを配置したら完了とする
                    p.resolve()
                })
            return p
        },

        /**
         * チップのドロップイベント追加
         */
        setDroppable: function(chip) {
            chip.droppable({
                accept: '.L30337-divChip',
                drop: function (event, ui) {
                    var chip = $(event.target)
                    var attr = L30337.getChipCustomAttributes(chip)

                    if (L30337Model.draggingData.chipType == '2' && attr.id == L30337Model.draggingData.id) {
                        L30333Biz.mergeChip(L30337Model.draggingData.id, L30337Model.draggingData.chipNo, attr.cutomerNo, attr.areaCode)
                    }

                    L30337Model.draggingData = {}
                    event.stopPropagation()
                }
            })
        },

        /* aJaxエラー時の処理 */
        aJaxErrData: function (msg) {
            Common.errorLog(msg); // サーバーにエラーlog送信
            L3Common.ErrDailog(msg);
        },

        /* aJaxエラー時の処理 */
        aJaxErr: function (msg, XMLHttpRequest, textStatus, errorThrown) {
            var err = L3Common.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown);
            if (msg == undefined || msg == "") {
                msg = msg + ":";
            }
            Common.errorLog(msg + err); // サーバーにエラーlog送信
            L3Common.ErrDailog(msg + err);
        }
    }


    //
    L30333Biz = {
        /**
         * チップ作成
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        createChip: function (rttId, chipNo, areaCd, tableNo) {
            var p = L3Common.getPartialView(L30333Model.Setting.Action.GET_CHIP_DATA,
                {
                    rttId: rttId,
                    chipNo: chipNo
                },
                function (ret) {
                    var parentElm = null
                    if (L3Common.isNullOrEmpty(tableNo)) {
                        parentElm = $(L3Common.formatString('.area[data-area-id="{0}"] > div > .area-chips', areaCd))
                    }
                    else {
                        parentElm = $(L3Common.formatString('.area[data-area-id="{0}"] > div > .area-table > div > .table[data-table-id="{1}"]', areaCd, tableNo))
                    }                    
                    var chip = parentElm.append(ret).find('.L30337-divChip')
                    L30333.resetChipEvent(chip)
                    L30333.sortLocalChip(areaCd)
                    L30333.getCompanionView(rttId, chipNo)
                    if (chip.data('chip-type') == '1')
                        L30333.setDroppable(chip)
                })
        },

        /**
         * チップ更新
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        updateChip: function (rttId, chipNo) {
            var p = L3Common.getPartialView(L30333Model.Setting.Action.GET_CHIP_DATA,
                {
                    rttId: rttId,
                    chipNo: chipNo
                })
            p.done(function (ret) {
                var chip = L30333.getChipElement(rttId, chipNo);
                chip.html(ret)
                L30333.resetChipEvent(chip)
                L30333.sortLocalChip(areaCd)
            })
        },

        /**
         * チップ移動
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        moveLocalChip: function (rttId, chipNo, areaCd, tableNo) {
            L30333.removeChip(rttId, chipNo)
            L30333Biz.createChip(rttId, chipNo, areaCd, tableNo)
        },

        /////////////
        // POST処理
        /////////////

        /**
         * チップ移動(エリア)
         */
        moveArea: function (rttId, chipNo, areaCd, fromArea) {
            var p = L3Common.post(L30333Model.Setting.Action.MOVE_AREA,
                {
                    rttId: rttId,
                    chipNo: chipNo,
                    toArea: areaCd,
                    fromArea: fromArea
                })
        },

        /**
         * チップ移動(テーブル)
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        moveTable: function (rttId, chipNo, areaCd, tableNo, fromArea, fromTable) {
            var p = L3Common.post(L30333Model.Setting.Action.MOVE_TABLE,
                {
                    rttId: rttId,
                    chipNo: chipNo,
                    toArea: areaCd,
                    toTable: tableNo,
                    fromArea: fromArea,
                    fromTable: fromTable,
                })
        },

        /**
         * チップコピー
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        copyChip: function (rttId, chipNo, cstmrId, areaCd, tableNo) {
            var p = L3Common.post(L30333Model.Setting.Action.COPY,
                {
                    rttId: rttId,
                    chipNo: chipNo,
                    cstmrId: cstmrId,
                    areaCd: areaCd,
                    tableNo: tableNo
                })
            return p
        },

        /**
         * チップ統合
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        mergeChip: function (rttId, chipNo, cstmrId, areaCd) {
            var p = L3Common.post(L30333Model.Setting.Action.MERGE,
                {
                    rttId: rttId,
                    chipNo: chipNo,
                    cstmrId: cstmrId,
                    areaCd: areaCd
                })
            return p
        },

        /**
         * 作業完了報告ステータス更新
         */
        setWorkStat: function (rttId, chipNo, delay, comp) {
            var p = L3Common.post(L30333Model.Setting.Action.SET_COMP_STAT,
                {
                    rttId: rttId,
                    chipNo: chipNo,
                    delayCheck: delay,
                    compCheck: comp
                })
            return p
        },

        /**
         * 再呈茶チェック
         */
        checkTsiji: function (rttId, chipNo) {
            var p = L3Common.post(L30333Model.Setting.Action.CHECK_TSIJI,
                {
                    rttId: rttId,
                    chipNo: chipNo
                })
            return p
        },

        /**
         * 戻り時間設定
         */
        setReturnTime: function (rttId, time) {
            var p = L3Common.post(L30333Model.Setting.Action.SET_RETURN_TIME,
                {
                    rttId: rttId,
                    time: time
                })
            return p
        }
    }
})()

// 初期化
$(function () {
    L30337.Load()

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
        pushData.forEach(function (elm) {
            //biz.log.info('0000', 'PUSH通知受信 ID:' + elm.id, elm.para)
            switch (elm.id) {
                case 2030:  // 来店受付通知
                    var areaCd = L3Common.post(L30333Model.Setting.Action.GET_CHIP_AREA,
                        {
                            rttId: elm.para.rttCd,
                            chipNo: elm.para.ChipNo
                        },
                        function (ret) {
                            L30333Biz.createChip(elm.para.rttCd, elm.para.ChipNo, model.AreaCode, model.TableNo)
                        });
                    break
                case 3460:  // 拭上完了通知
                    L30333Biz.updateChip(elm.para.rttCd, elm.para.ChipNo)
                    break
                case 4010:  // 担当通知
                    L30333Biz.updateChip(elm.para.rttCd, elm.para.ChipNo)
                    break
                case 4030:  // 人エリア移動
                    L30333Biz.moveLocalChip(elm.para.rttCd, elm.para.ChipNo, elm.para.moveNextTenpoArea, elm.para.tableNo)
                    break
                case 4040:  // 作業状況通知
                    L30333Biz.updateChip(elm.para.rttCd, elm.para.ChipNo)
                    break
                case 4120:  // 退店通知
                    L30333.removeChip(elm.para.rttCd, elm.para.ChipNo)
                    break
                case 4150:  // チップコピー通知
                    if (elm.para.copyKb == '0') {
                        L30333Biz.createChip(elm.para.rttCd, elm.para.ChipNo, elm.para.tAreaCd, elm.para.tableNo)
                    }
                    else if (elm.para.copyKb == '1') {
                        L30333.removeChip(elm.para.rttCd, elm.para.ChipNo)
                    }
                    break
                case 4240:  // 受付詳細情報変更通知
                    L30333Biz.updateChip(elm.para.rttCd, elm.para.ChipNo)
                    break
                case 4270:  // 作業報告通知
                    L30333.setWarning(elm.para.rttCd, elm.para.ChipNo, elm.para.state)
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
        4150,   // チップコピー通知
        4240,   // 受付詳細情報変更通知
        4270    // 作業報告通知
    ]
    gPushQueue.SetPushAbleId(pushIds)
    // PUSH通知キュー監視開始
    gPushQueue.StartMonitor()

    // 来店情報取得
    var p = L30333.loadAllVisitor()
    p.done(function () {
        // チップへのドロップイベント追加
        L30333.setDroppable($('.L30337-divChip[data-chip-type="1"]'))
    })

    // ダブルクリックイベントコールバック設定
    L30337.ShowDetailView = function (id, chipNo) {
        // TODO: 詳細表示
    }
    // 警告タップイベントコールバック設定
    L30337.RecognizeWarning = function (id, chipNo, type) {
        switch (type) {
            case L30337Const.WARNING_TYPE.C_NONE:
                break;
            case L30337Const.WARNING_TYPE.C_COMPLETED:
                L30333Biz.setWorkStat(id, chipNo, '1', '1')
                break;
            case L30337Const.WARNING_TYPE.C_DELAYED:
                L30333Biz.setWorkStat(id, chipNo, '1', '0')
                break;
            case L30337Const.WARNING_TYPE.C_TEA_TIME:
                L30333Biz.checkTsiji(id, chipNo)
                break;
        }
    }

    // 移動ボタンへのドロップ
    $('.move-btn').droppable({
        accept: ".L30337-divChip",
        drop: function (event, ui) {
            var id = L30337Model.draggingData.id
            var no = L30337Model.draggingData.chipNo
            var areaCd = L30333.getButtonAreaCd($(event.target))

            if (areaCd == '02') {
                var p = L30333.openReturnTimeInputDlg()
                p.done(function () {
                    L30333Biz.setReturnTime(id, L30333.time)
                    L30333Biz.moveArea(id, no, areaCd, L30337Model.draggingData.areaCode)
                })
            }
            else {
                L30333Biz.moveArea(id, no, areaCd, L30337Model.draggingData.areaCode)
            }

            L30337Model.draggingData = {}
            event.stopPropagation()
        }
    })

    // 退店ボタンへのドロップ
    $('#out-btn').droppable({
        accept: ".L30337-divChip",
        drop: function (event, ui) {
            var p = L3Common.post(L30333Model.Setting.Action.REGIST_OUTSIDE,
                {
                    rttId: L30337Model.draggingData.id,
                    chipNo: L30337Model.draggingData.chipNo,
                    cstmrId: L30337Model.draggingData.customerNo
                })
            p.done(function (response) {
                console.log(response)
            })
            L30337Model.draggingData = {}
            event.stopPropagation()
        }
    })

    // テーブルへのドロップ
    $('.table').droppable({
        accept: ".L30337-divChip, table.L30337-tblCompanionList > tbody > tr > td > img",
        tolerance: "pointer",
        drop: function (event, ui) {
            var id = L30337Model.draggingData.id
            var no = L30337Model.draggingData.chipNo
            var target = $(event.target)
            var areaCd = L30333.getAreaCd(target.parents('.area'))
            var tableNo = L30333.getTableNo(target)

            if (ui.helper.hasClass('L30337-divChip')) {
                // 移動
                if (areaCd != L30337Model.draggingData.areaCode ||
                    areaCd == L30337Model.draggingData.areaCode && tableNo != L30337Model.draggingData.tableNo)
                    L30333Biz.moveTable(id, no, areaCd, tableNo, L30337Model.draggingData.areaCode, L30337Model.draggingData.tableNo)
            }
            else {
                // コピー
                var cstmrId = L30337Model.draggingData.customerNo
                L30333Biz.copyChip(id, no, cstmrId, areaCd, tableNo)
            }

            L30337Model.draggingData = {}
            event.stopPropagation()
        }
    })

    // テーブル管理しないエリアへのドロップ
    $('.area-chips').droppable({
        accept: ".L30337-divChip, table.tblCompanionList > tbody > tr > td > img",
        tolerance: "pointer",
        drop: function (event, ui) {
            var id = L30337Model.draggingData.id
            var no = L30337Model.draggingData.chipNo
            var areaCd = L30333.getAreaCd($(event.target).parents('.area'))

            if (ui.helper.hasClass('L30337-divChip')) {
                // 移動
                if (areaCd != L30337Model.draggingData.areaCode)
                    L30333Biz.moveArea(id, no, areaCd, L30337Model.draggingData.areaCode)
            }
            else {
                // コピー
                var cstmrId = L30337Model.draggingData.customerNo
                L30333Biz.copyChip(id, no, cstmrId, areaCd, null)
            }

            L30337Model.draggingData = {}
            event.stopPropagation()
        }
    })
})
