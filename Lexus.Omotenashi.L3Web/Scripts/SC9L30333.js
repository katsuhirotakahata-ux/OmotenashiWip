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
            Action: {}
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
            return $('#divChip-' + rttId + '-' + chipNo);
        };

        /**
         * チップ作成
         */
        self.createChip = function (rttId, chipNo, areaCd, tableNo) {
            var parentElm = null;
            if (L3Common.isNUllOrEmpty(tableNo)) {
                parentElm = $('#area-' + areaCd)
            }
            else {
                parentElm = $('#area-' + areaCd + ' > #table-' + tableNo)
            }
            var p = L3Common.post('/SC9L30333/GetChipData',
                {
                    rttId: rttId,
                    chipNo: chipNo
                });
            p.done(function (tagStr) {
                parentElm.add(tagStr);
            });
        };

        /**
         * チップ更新
         */
        self.updateChip = function (rttId, chipNo) {
            var p = L3Common.post('/SC9L30333/GetChipData',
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
         */
        self.removeChip = function (rttId, chipNo) {
            var item = self.getChipElement(rttId, chipNo);
            item.remove().fadeOut();
        }

        /**
         * チップ移動
         */
        self.moveChip = function (rttId, chipNo, areaCd, tableNo) {
            self.removeChip(rttId, chipNo);
            self.createChip(rttId, chipNo, areaCd, tableNo);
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
            biz.log.info('0000', 'PUSH通知受信 ID:' + elm.id, elm.para);
            switch (elm.id) {
                case 2030:  // 来店受付通知
                    break;
                case 3460:  // 拭上完了通知
                    biz.updateChip(elm.para.CD_RTT, elm.para.CHIP_NO);
                    break;
                case 4010:  // 担当通知
                    biz.updateChip(elm.para.CD_RTT, elm.para.CHIP_NO);
                    break;
                case 4020:  // 呈茶通知
                    biz.updateChip(elm.para.CD_RTT, elm.para.CHIP_NO);
                    break;
                case 4030:  // 人エリア移動
                    break;
                case 4040:  // 作業状況通知
                    biz.updateChip(elm.para.CD_RTT, elm.para.CHIP_NO);
                    break;
                case 4150:  // チップコピー通知
                    break;
                case 4270:  // 作業報告通知
                    biz.updateChip(elm.para.CD_RTT, elm.para.CHIP_NO);
                    break;
            }
        })
    });

    // 移動ボタンへのドロップ
    $('.btn').droppable({
        accept: ".divChip",
        drop: function (event, ui) {
        }
    });

    // 退店ボタンへのドロップ
    $('#out-btn').droppable({
        accept: ".divChip",
        drop: function (event, ui) {
            var p = L3Common.post(L30333Model.Setting.Action.RegistOutside,
                {
                    rttId: L30337Model.draggingData.rttId,
                    chipNo: L30337Model.draggingData.chipNo,
                    cstmrId: L30337Model.draggingData.cstmrId
                });
            p.done(function (response) {
                log(response);
            });
        }
    });

    // テーブルへのドロップ
    $('.table').droppable({
        accept: ".divChip",
        drop: function (event, ui) {
        }
    });

    // テーブル管理しないエリアへのドロップ
    $('.area-chips').droppable({
        accept: ".divChip",
        tolerance: "pointer",
        drop: function (event, ui) {
            console.log(L30337Model.draggingData);
        }
    });
});