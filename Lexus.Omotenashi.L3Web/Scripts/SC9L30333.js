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
var L30333;
// ビジネスロジック
var L30333Biz;
// 画面データモデル
var L30333Model;

(function () {
    //
    L30333Model = {
        Setting: {
            CdKaisya: "",
            CdTenpo: "",

            // アクションパス保持用
            Action: {
                GET_CHIP_DATA: '',
                MOVE_AREA: '',
                MOVE_TABLE: '',
                REGIST_OUTSIDE: '',
                COPY: ''
            }
        }
    };

    //
    L30333 = {
        FUNC_ID: "SC9L30333"
    };

    //
    L30333Biz = function () {
        var self = this;

        /**
         * チップ要素取得
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         * @return {jQuery.Element}
         */
        self.getChipElement = function (rttId, chipNo) {
            return $('#L30337-chip-' + rttId + '-' + chipNo);
        };

        self.getRttID = function (selector) {
            return selector.getAttribute('data-id');
        };

        self.getChipNo = function (selector) {
            return selector.getAttribute('data-chip-no');
        };

        self.getAreaCd = function (selector) {
            if (L3Common.isNullOrEmpty(selector))
                return '';
            return selector.getAttribute('data-area-id');
        };

        self.getTableNo = function (selector) {
            if (L3Common.isNullOrEmpty(selector))
                return '';
            return selector.getAttribute('data-table-id');
        };

        self.getButtonAreaCd = function (selector) {
            if (L3Common.isNullOrEmpty(selector))
                return '';
            return selector.getAttribute('data-area-id');
        };

        /**
         * チップ作成
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.createChip = function (rttId, chipNo, areaCd, tableNo) {
            var parentElm = null;
            if (L3Common.isNullOrEmpty(tableNo)) {
                parentElm = $('.area[data-area-id="' + areaCd + '"] > .area-chips');
            }
            else {
                parentElm = $('.area[data-area-id="' + areaCd + '"] > .area-table > div > .table[data-table-id="' + tableNo + '"]');
            }
            var p = L3Common.post(L30333Model.Setting.Action.GET_CHIP_DATA,
                {
                    rttId: rttId,
                    chipNo: chipNo
                },
                function (tagStr) {
                    parentElm.append(tagStr);
                },
                function (error) {
                    parentElm.append(error.responseText);
                    self.setDraggable($('#L30337-chip-' + rttId + '-' + chipNo));
                });
        };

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
                    var id = biz.getRttID(event.target);
                    var no = biz.getChipNo(event.target);
                    var areaRoot = $(event.target).parents('div.area')[0];
                    var areaCd = biz.getAreaCd(areaRoot);

                    L30337Model.draggingData.rttId = id;
                    L30337Model.draggingData.chipNo = no;
                    L30337Model.draggingData.areaCd = areaCd;

                    var tableElem = $(areaRoot).find('div.table');
                    if (tableElem.length > 0) {
                        var tableNo = biz.getTableNo(tableElem[0]);
                        L30337Model.draggingData.tableNo = tableNo;
                    }
                }
            });
            selector.find('.tblCompanionList > tr > td').draggable({
                cursor: 'copy',
                helper: 'clone',
                scroll: false,
                zIndex: 20,
                start: function (event, ui) {
                    var id = biz.getRttID(event.target);
                    var no = biz.getChipNo(event.target);
                    var areaRoot = $(event.target).parents('div.area')[0];
                    var areaCd = biz.getAreaCd(areaRoot);

                    L30337Model.draggingData.rttId = id;
                    L30337Model.draggingData.chipNo = no;
                    L30337Model.draggingData.areaCd = areaCd;

                    var tableElem = $(areaRoot).find('div.table');
                    if (tableElem.length > 0) {
                        var tableNo = biz.getTableNo(tableElem[0]);
                        L30337Model.draggingData.tableNo = tableNo;
                    }
                }
            });
        };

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
                });
            p.done(function (tagStr) {
                self.getChipElement(rttId, chipNo).html(tagStr);
            });
        };

        /**
         * チップ削除
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.removeChip = function (rttId, chipNo) {
            var item = self.getChipElement(rttId, chipNo);
            item.remove();
        }

        /**
         * チップ移動
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.moveLocalChip = function (rttId, chipNo, areaCd, tableNo) {
            self.removeChip(rttId, chipNo);
            self.createChip(rttId, chipNo, areaCd, tableNo);
        };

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
                });
        };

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
                });
        };

        /**
         * チップコピー
         * @param {number} rttId - 来店通知ID
         * @param {number} chipNo - チップNo
         */
        self.copyChip = function (rttId, chipNo, cstmrId, areaCd) {
            var p = L3Common.post(L30333Model.Setting.Action.COPY,
                {
                    rttId: rttId,
                    chipNo: chipNo,
                    toArea: areaCd,
                    fromArea: fromArea
                });
        };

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
                    toArea: areaCd,
                    fromArea: fromArea
                });
        };
    };
})();

// 初期化
$(function () {
    L30337.Load();

    // ビジネス処理クラス生成
    biz = new L30333Biz();

    // PUSH通知処理初期化
    if (!L3Common.isNullOrEmpty(icrop)) {
        icrop.push.C_COMMAND_RAWXML = "icrop:lgin:";
        // PUSH通知ログインユーザー名を設定
        icrop.getUser = function () {
            return L30333.FUNC_ID + '@' + L30333Model.Setting.CdKaisya + L30333Model.Setting.CdTenpo;
        };
    }

    gPushQueue.pushIntervalTimer = 100;
    // メッセージキューコールバックを設定
    gPushQueue.SetPopCallBack(function (pushData) {
        pushData.forEach(function (elm) {
            //biz.log.info('0000', 'PUSH通知受信 ID:' + elm.id, elm.para);
            switch (elm.id) {
                case 2030:  // 来店受付通知
                    biz.createChip(elm.para.rttCd, elm.para.ChipNo, elm.para.AREA);
                    break;
                case 3460:  // 拭上完了通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo);
                    break;
                case 4010:  // 担当通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo);
                    break;
                case 4020:  // 呈茶通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo);
                    break;
                case 4030:  // 人エリア移動
                    biz.moveLocalChip(elm.para.rttCd, elm.para.ChipNo, elm.para.moveNextTenpoArea, elm.para.tableNo);
                    break;
                case 4040:  // 作業状況通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo);
                    break;
                case 4120:  // 退店通知
                    biz.removeChip(elm.para.rttCd, elm.para.ChipNo);
                    break;
                case 4150:  // チップコピー通知
                    biz.createChip(elm.para.rttCd, elm.para.ChipNo, elm.para.AREA);
                    break;
                case 4160:  // テーブルNo変更通知
                    biz.moveLocalChip(elm.para.rttCd, elm.para.ChipNo, elm.para.moveNextTenpoArea, elm.para.tableNo);
                    break;
                case 4240:  // 受付詳細情報変更通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo);
                    break;
                case 4270:  // 作業報告通知
                    biz.updateChip(elm.para.rttCd, elm.para.ChipNo);
                    break;
            }
        })
    });
    var pushIds = [
        2030,
        3460,
        4010,
        4020,
        4030,
        4040,
        4120,
        4150,
        4160,
        4270
    ];
    gPushQueue.SetPushAbleId(pushIds);
    // PUSH通知キュー監視開始
    gPushQueue.StartMonitor();

    biz.setDraggable($('.divChip'));

    // チップへのドロップ
    $('.divChip').droppable({
        accept: '.divChip',
        drop: function (event, ui) {
        }
    });

    // 移動ボタンへのドロップ
    $('.move-btn').droppable({
        accept: ".divChip",
        drop: function (event, ui) {
            var id = L30337Model.draggingData.rttId;
            var no = L30337Model.draggingData.chipNo;
            var areaCd = biz.getButtonAreaCd(event.target);
            biz.moveArea(id, no, areaCd, L30337Model.draggingData.areaCd);

            event.stopPropagation();
        }
    });

    // 退店ボタンへのドロップ
    $('#out-btn').droppable({
        accept: ".divChip",
        drop: function (event, ui) {
            var p = L3Common.post(L30333Model.Setting.Action.REGIST_OUTSIDE,
                {
                    rttId: L30337Model.draggingData.rttId,
                    chipNo: L30337Model.draggingData.chipNo,
                    cstmrId: L30337Model.draggingData.cstmrId
                });
            p.done(function (response) {
                console.log(response);
            });
        }
    });

    // テーブルへのドロップ
    $('.table').droppable({
        accept: ".divChip, table.tblCompanionList > tr > td",
        drop: function (event, ui) {
            var id = L30337Model.draggingData.rttId;
            var no = L30337Model.draggingData.chipNo;
            var areaCd = biz.getAreaCd($(event.target).parents('div.area')[0]);

            if (/divChip/.test(ui.helper[0].className)) {
                // 移動
                var tableNo = biz.getTableNo(event.target);
                biz.moveTable(id, no, areaCd, tableNo, L30337Model.draggingData.areaCd, L30337Model.draggingData.tableNo);
            }
            else {
                // コピー
                var cstmrId = $(event.target).getAttribute('data-cstmr-id');
                biz.copyChip(id, no, cstmrId, areaCd);
            }

            event.stopPropagation();
        }
    });

    // テーブル管理しないエリアへのドロップ
    $('.area-chips').droppable({
        accept: ".divChip, table.tblCompanionList > tr > td",
        tolerance: "pointer",
        drop: function (event, ui) {
            var id = L30337Model.draggingData.rttId;
            var no = L30337Model.draggingData.chipNo;
            var areaCd = biz.getAreaCd($(event.target).parents('div.area')[0]);

            if (/divChip/.test(ui.helper[0].className)) {
                // 移動
                biz.moveArea(id, no, areaCd, L30337Model.draggingData.areaCd);
            }
            else {
                // コピー
                var cstmrId = $(event.target).getAttribute('data-cstmr-id');
                biz.copyChip(id, no, cstmrId, areaCd);
            }

            event.stopPropagation();
        }
    });
});