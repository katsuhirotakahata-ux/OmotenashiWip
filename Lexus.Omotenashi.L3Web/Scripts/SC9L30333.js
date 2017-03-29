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
        FUNC_ID: "SC9L30333"
    }

    //
    L30333Biz = function () {
        var self = this

        /**
         * チップ要素取得
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @return {jQuery.Element}
         */
        self.getChipElement = function (rttId, chipNo) {
            return $(L3Common.formatString('.L30337-divChip[data-id="{0}"][data-chip-no="{1}"]', rttId, chipNo))
        }

        self.getRttID = function (selector) {
            return selector.data('id')
        }

        self.getChipNo = function (selector) {
            return selector.data('chip-no')
        }

        self.getAreaCd = function (selector) {
            if (L3Common.isNullOrEmpty(selector))
                return ''
            return selector.data('area-id')
        }

        self.getTableNo = function (selector) {
            if (L3Common.isNullOrEmpty(selector))
                return ''
            return selector.data('table-id')
        }

        self.getButtonAreaCd = function (selector) {
            if (L3Common.isNullOrEmpty(selector))
                return ''
            return selector.data('area-id')
        }

        /**
         * チップ作成
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.createChip = function (rttId, chipNo, areaCd, tableNo) {
            var p = L3Common.post(L30333Model.Setting.Action.GET_CHIP_DATA,
                {
                    rttId: rttId,
                    chipNo: chipNo
                },
                function (tagStr) {
                    parentElm.append(tagStr)
                },
                function (error) {
                    //var areaCd = /data-area-code="(\w+)"/.exec(error.responseText)[1]
                    var parentElm = null
                    if (L3Common.isNullOrEmpty(tableNo)) {
                        parentElm = $(L3Common.formatString('.area[data-area-id="{0}"] > div > .area-chips', areaCd))
                    }
                    else {
                        parentElm = $(L3Common.formatString('.area[data-area-id="{0}"] > div > .area-table > div > .table[data-table-id="{1}"]', areaCd, tableNo))
                    }
                    parentElm.append(error.responseText)
                    self.setDraggable(self.getChipElement(rttId, chipNo))
                    L30337.resetChipEvent()
                    biz.sortLocalChip(areaCd)
                })
        }

        /**
         * ドラッグイベント設定
         */
        self.setDraggable = function (selector) {
            selector.draggable({
                cursor: 'move',
                helper: 'clone',
                scroll: false,
                zIndex: 20,
                start: function (event, ui) {
                    var model = L30337.getChipCustomAttributes($(event.target))
                    L30337Model.draggingData = model
                },
                stop: function (event, ui) {
                    L30337Model.draggingData = {}
                }
            })
            $('.tblCompanionList > tbody > tr > td > img').draggable({
                cursor: 'copy',
                helper: 'clone',
                scroll: false,
                zIndex: 20,
                start: function (event, ui) {
                    var id = biz.getRttID($(event.target.parents('.L30337-divChip')))
                    var no = biz.getChipNo($(event.target.parents('.L30337-divChip')))

                    L30337Model.draggingData.id = id
                    L30337Model.draggingData.chipNo = no
                    L30337Model.draggingData.customerNo = $(event.target).data('customer-no')
                },
                stop: function (event, ui) {
                    L30337Model.draggingData = null
                }
            })
        }

        /**
         * チップ更新
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.updateChip = function (rttId, chipNo) {
            var p = L3Common.post(L30333Model.Setting.Action.GET_CHIP_DATA,
                {
                    rttId: rttId,
                    chipNo: chipNo
                })
            p.done(function (tagStr) {
                self.getChipElement(rttId, chipNo).html(tagStr)
            })
        }

        /**
         * チップ削除
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.removeChip = function (rttId, chipNo) {
            var item = self.getChipElement(rttId, chipNo)
            item.remove()
        }

        /**
         * チップ移動
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.moveLocalChip = function (rttId, chipNo, areaCd, tableNo) {
            self.removeChip(rttId, chipNo)
            self.createChip(rttId, chipNo, areaCd, tableNo)
        }

        /**
         * チップソート
         */
        self.sortLocalChip = function (areaCd) {
            var area = $(L3Common.formatString('.area[data-area-id="{0}"]', areaCd))
            if (area.length == 0 || area[0].getAttribute('data-disp-capa-mode') != '0')
                return

            var root = area.find('.area-chips')
            var chips = area.find('.L30337-divChip').detach()
            
            chips.sort(function(a, b) {
                // 作業完了比較
                var aWorkComp = a.getAttribute('data-work-comp')
                var bWorkComp = b.getAttribute('data-work-comp')
                if (aWorkComp == 'true' && bWorkComp == 'false')
                    return -1
                else if (aWorkComp == 'false' && bWorkComp == 'true')
                    return 1

                // 引渡予定時間比較
                var aOutTime = a.getAttribute('data-out-time')
                var bOutTime = b.getAttribute('data-out-time')
                if (aOutTime != bOutTime) {
                    if (L3Common.isNullOrEmpty(aOutTime) && L3Common.isNullOrEmpty(bOutTime)) {
                        // 両方引渡が空の場合は受付日時を比較
                        var aInTime = a.getAttribute('data-in-time')
                        var bInTime = b.getAttribute('data-in-time')
                        return L3Common.toDateFromCSStr(aInTime).getTime() -
                               L3Common.toDateFromCSStr(bInTime).getTime()
                    }
                    else if (L3Common.isNullOrEmpty(bOutTime))
                        return -1
                    else if (L3Common.isNullOrEmpty(bOutTime))
                        return 1

                    return L3Common.toDateFromCSStr(aOutTime).getTime() -
                           L3Common.toDateFromCSStr(bOutTime).getTime()
                }

                // チップ区分比較
                var aChipType = a.getAttribute('data-chip-type')
                var bChipType = b.getAttribute('data-chip-type')
                return aChipType - bChipType
            })

            $.each(chips, function(index, elm) {
                root.append(elm)
            })
        }

        /////////////
        // POST処理
        /////////////

        /**
         * チップ移動(エリア)
         */
        self.moveArea = function (rttId, chipNo, areaCd, fromArea) {
            var p = L3Common.post(L30333Model.Setting.Action.MOVE_AREA,
                {
                    rttId: rttId,
                    chipNo: chipNo,
                    toArea: areaCd,
                    fromArea: fromArea
                })
        }

        /**
         * チップ移動(テーブル)
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.moveTable = function (rttId, chipNo, areaCd, tableNo, fromArea, fromTable) {
            var p = L3Common.post(L30333Model.Setting.Action.MOVE_TABLE,
                {
                    rttId: rttId,
                    chipNo: chipNo,
                    toArea: areaCd,
                    toTable: tableNo,
                    fromArea: fromArea,
                    fromTable: fromTable,
                })
        }

        /**
         * チップコピー
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.copyChip = function (rttId, chipNo, cstmrId, areaCd, tableNo) {
            var p = L3Common.post(L30333Model.Setting.Action.COPY,
                {
                    rttId: rttId,
                    chipNo: chipNo,
                    cstmrId: cstmrId,
                    areaCd: areaCd,
                    tableNo: tableNo
                })
        }

        /**
         * チップ統合
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.mergeChip = function (rttId, chipNo, cstmrId, areaCd) {
            var p = L3Common.post(L30333Model.Setting.Action.MERGE,
                {
                    rttId: rttId,
                    chipNo: chipNo,
                    cstmrId: cstmrId,
                    areaCd: areaCd
                })
        }
    }
})()

// 初期化
$(function () {
    L30337.Load()

    // ビジネス処理クラス生成
    biz = new L30333Biz()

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
                    biz.createChip(elm.para.rttCd, elm.para.ChipNo, elm.para.tAreaCd, null)
                    break
                case 3460:  // 拭上完了通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo)
                    break
                case 4010:  // 担当通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo)
                    break
                case 4020:  // 呈茶通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo)
                    break
                case 4030:  // 人エリア移動
                    biz.moveLocalChip(elm.para.rttCd, elm.para.ChipNo, elm.para.moveNextTenpoArea, elm.para.tableNo)
                    break
                case 4040:  // 作業状況通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo)
                    break
                case 4120:  // 退店通知
                    biz.removeChip(elm.para.rttCd, elm.para.ChipNo)
                    break
                case 4150:  // チップコピー通知
                    biz.createChip(elm.para.rttCd, elm.para.ChipNo, elm.para.tAreaCd, elm.para.tableNo)
                    break
                case 4160:  // テーブルNo変更通知
                    biz.moveLocalChip(elm.para.rttCd, elm.para.ChipNo, elm.para.moveNextTenpoArea, elm.para.tableNo)
                    break
                case 4240:  // 受付詳細情報変更通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo)
                    break
                case 4270:  // 作業報告通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo)
                    break
            }
        })
    })
    var pushIds = [
        2030,   // 来店受付通知
        3460,   // 拭上完了通知
        4010,   // 担当通知
        4020,   // 呈茶通知
        4030,   // 人エリア移動
        4040,   // 作業状況通知
        4120,   // 退店通知
        4150,   // チップコピー通知
        4160,   // テーブルNo変更通知
        4240,   // 受付詳細情報変更通知
        4270    // 作業報告通知
    ]
    gPushQueue.SetPushAbleId(pushIds)
    // PUSH通知キュー監視開始
    gPushQueue.StartMonitor()

    biz.setDraggable($('.L30337-divChip'))

    var popups = $('.L30337-divCompanionList').detach()
    $('body').append(popups)

    // チップへのドロップ
    $('.L30337-divChip').droppable({
        accept: '.L30337-divChip',
        drop: function (event, ui) {
            biz.mergeChip(L30337Model.draggingData.rttId, L30337Model.draggingData.chipNo)

            event.stopPropagation()
        }
    })

    // 移動ボタンへのドロップ
    $('.move-btn').droppable({
        accept: ".L30337-divChip",
        drop: function (event, ui) {
            var id = L30337Model.draggingData.id
            var no = L30337Model.draggingData.chipNo
            var areaCd = biz.getButtonAreaCd($(event.target))
            biz.moveArea(id, no, areaCd, L30337Model.draggingData.areaCode)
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
            var areaCd = biz.getAreaCd(target.parents('.area'))
            var tableNo = biz.getTableNo(target)

            if (ui.helper.hasClass('L30337-divChip')) {
                // 移動
                if (areaCd != L30337Model.draggingData.areaCode ||
                    areaCd == L30337Model.draggingData.areaCode && tableNo != L30337Model.draggingData.tableNo)
                    biz.moveTable(id, no, areaCd, tableNo, L30337Model.draggingData.areaCode, L30337Model.draggingData.tableNo)
            }
            else {
                // コピー
                var cstmrId = L30337Model.draggingData.customerNo
                biz.copyChip(id, no, cstmrId, areaCd, tableNo)
            }

            L30337Model.draggingData.rttId = null
            L30337Model.draggingData.chipNo = null
            L30337Model.draggingData.areaCd = null
            L30337Model.draggingData.tableNo = null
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
            var areaCd = biz.getAreaCd($(event.target).parents('.area'))

            if (ui.helper.hasClass('L30337-divChip')) {
                // 移動
                if (areaCd != L30337Model.draggingData.areaCode)
                    biz.moveArea(id, no, areaCd, L30337Model.draggingData.areaCode)
            }
            else {
                // コピー
                var cstmrId = L30337Model.draggingData.customerNo
                biz.copyChip(id, no, cstmrId, areaCd, null)
            }

            L30337Model.draggingData = null
            event.stopPropagation()
        }
    })
})
