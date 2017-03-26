//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 岩松
// 作成日：2017/03/23
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017/03/23       NTPS 岩松        新規作成
//

/**
 * @fileOverview 画像チップ(L30337).
 */

/**
 * グローバル変数.
 */
var L30337;
var L30337Biz;
var L30337Model;
var L30337Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面内Model.
     */
    L30337Model = {
        draggingData: {
            rttId: 1,
            chipNo: 1,
            cstmrId: 1,
            floorCd: '01',
            areaCd: '03',
            tableNo: '01'
        }
    },
    /**
     * 画面内定数.
     */
    L30337Const = {
    },

    /**
     * 画面処理.
     */
    L30337 = {

        /**
         * 初期表示.
         */
        Load: function () {

            // クリックイベント付与.
            $('.imgCompanion').on('click', L30337.onClickCompanion);
            $('.imgClose').on('click', L30337.onClickCloseCompanion);


            // ドラッグ＆ドロップイベント付与.
            //$('.divChip').on('dragstart', L30337.onDragStartChip);
            //$('.divChip').on('dragend', L30337.onDragEndChip);
            //$('.divDrop').on('dragover', L30337.onDragOverCell);
            //$('.divDrop').on('drop', L30337.onDropCell);
            $('.divChip').draggable({
                cursor: 'move',
                helper: 'clone',
                scroll: false,
                classes: { 'ui-draggable': 'dragging-elm' },
                start: function (event, ui) {
                    L30337Model.draggingData.rttId = 1;
                    L30337Model.draggingData.chipNo = 1;
                }
            });
            $('.divChip').droppable({
                accept: '.divChip',
                drop: function(event, ui) {
                }
            });
        },

        /**
         * 同伴者ボタンクリックイベント.
         */
        onClickCompanion: function () {

            var list = $('.divCompanionList');
            var subList = $('.divSubCompanionList');

            if ((list) && (subList)) {

                // 同伴者一覧を表示.
                list.removeClass('displayNone');
                list.addClass('top');
                list.addClass('left');

                // チップ本体のドラッグ無効化.
                $('.divChip').attr('draggable', 'false');
            }
        },

        /**
         * 同伴者リストの閉じるボタンクリックイベント.
         */
        onClickCloseCompanion: function () {

            var list = $('.divCompanionList');
            var subList = $('.divSubCompanionList');

            if ((list) && (subList)) {

                // 同伴者一覧を非表示.
                list.addClass('displayNone');
                list.removeClass('top');
                list.removeClass('right');
                list.removeClass('bottom');
                list.removeClass('left');

                subList.empty();

                // チップ本体のドラッグ有効化.
                $('.divChip').attr('draggable', 'true');
            }
        },

        /**
         * チップのドラッグ開始イベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onDragStartChip: function (aEvent) {

            // 対象にドラッグクラスを追加.
            var chip = $(aEvent.target);
            chip.addClass('drag');
        },

        /**
         * チップのドラッグ終了イベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onDragEndChip: function (aEvent) {

            // 対象からドラッグクラスを削除.
            var chip = $(aEvent.target);
            chip.removeClass('drag');
        },

        /**
         * テーブルセルのドラッグ重なりイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onDragOverCell: function (aEvent) {

            // ドラッグ対象取得.
            var chip = $('.divChip.drag')[0];

            if (chip) {

                // ドラッグ対象がチップの場合のみ許可.
                aEvent.preventDefault();
            }
        },

        /**
         * テーブルセル上でのドロップイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onDropCell: function (aEvent) {

            // ドラッグ対象取得.
            var chip = $('.divChip.drag')[0];

            if (chip) {

                //ドロップセルに対象を追加.
                aEvent.currentTarget.appendChild(chip);
            }

            aEvent.preventDefault();
        },
    }

})();

/**
 * 画面イベント処理.
 */
$(function () {
});