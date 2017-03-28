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
 * @fileOverview お客様チップ(L30337).
 */

/**
 * グローバル変数.
 */
var L30337;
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

        /**
         * 同伴者一覧の表示位置調整用.
         */
        C_NO_MIN_LEFT_OFFSET: 450,
        C_NO_MIN_TOP_OFFSET: 180,

    },

    /**
     * 画面処理.
     */
    L30337 = {

        /**
         * 詳細画面表示用ファンクション.
         */
        ShowDetailView: null,

        /**
         * 警告認識用ファンクション.
         */
        RecognizeWarning: null,

        /**
         * 初期表示.
         */
        Load: function () {

            // クリックイベント付与.
            $('.imgCompanionBtn').off('click');
            $('.imgClose').off('click');
            $('.divChip').off('click');
            $('.divWarning').off('click');
            $('.imgCompanionBtn').on('click', L30337.onClickCompanion);
            $('.imgClose').on('click', L30337.onClickCloseCompanion);
            $('.divChip').on('click', L30337.onClickChip);
            $('.divWarning').on('click', L30337.onClickWarning);
        },

        /**
         * 警告確認用インターバルイベント.
         */
        onIntervalCheckWarning: function () {

            // 警告判定.
            $('.divChip').each(function (aIndex, aElement) {

                var chip = $(aElement);
                var attr = L30337.getChipCustomAttributes(chip);

                var warning = chip.children('.divWarning');
                var warningText = warning.children('span');
                var check = chip.children('.imgCheck');
                var warningType = warning.data('type');

                if ((warningType == 1) || (warningType == 2)) {

                    // 作業完了 or 作業遅延表示中は何もしない.
                    return true;

                } else if ((warningType == 3) && ((!check.hasClass('hidden')))) {

                    // 再呈茶表示中 and 作業完了済みの場合は何もしない.
                    return true;
                }

                if ((attr.outTime != null) && (new Date() < attr.outTime)) {

                    alert(attr.outTime);
                    // 作業遅延判定.
                    warning.removeData('type');
                    warning.data('type', 2);
                    warningText.html('作業遅延');

                } else if ((attr.teaTime != null) && (new date() < attr.teaTime)) {

                    // 再呈茶判定.
                    warning.removeData('type');
                    warning.data('type', 3);
                    warningText.html('再呈茶');
                }
            });
        },

        /**
         * チップクリックイベント.
         *
         * @param {Object} aEvent イベント要素
         */
        onClickChip: function (aEvent) {

            var chip = $(aEvent.currentTarget);

            // カスタム属性取得.
            var attr = L30337.getChipCustomAttributes(chip);

            // 詳細表示要求.
            if (L30337.ShowDetailView && attr.id != '' && attr.chipNo != '') {

                L30337.ShowDetailView(attr.id, attr.chipNo);
            }
        },

        /**
         * 警告クリックイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onClickWarning: function (aEvent) {

            var warning = $(aEvent.currentTarget);
            var warningType = warning.data('type');
            var chip = warning.parents('.divChip');

            // 既存種別をクリア.
            warning.removeData('type');
            warning.data('type', 0);

            // 警告を非表示.
            warning.addClass('hidden');

            // カスタム属性取得.
            var attr = L30337.getChipCustomAttributes(chip);

            // 再呈茶以外の場合は再呈茶判定.
            if (warningType != 3) {

                // 次回呈茶時間取得.
                if ((attr.teaTime) && (new Date() < attr.teaTime)) {

                    // 警告を再表示.
                    warning.removeClass('hidden');
                    warning.children('span').html('再呈茶');
                    warning.removeData('type');
                    warning.data('type', 3);
                }

                // 作業完了の場合はチェックマーク表示.
                if (warningType == 1) {

                    warning.siblings('.imgCheck').removeClass('hidden');
                }

            }

            // 警告認識通知.
            if (L30337.RecognizeWarning && attr.id != '' && attr.chipNo != '') {

                L30337.RecognizeWarning(attr.id, attr.chipNo);
            }

            aEvent.stopPropagation();
        },

        /**
         * 同伴者ボタンクリックイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onClickCompanion: function (aEvent) {

            var chip = $(aEvent.target).parents('.divChip');
            var list = chip.children('.divCompanionList');

            if (list) {

                // 表示位置調整.
                var top = chip.offset().top;
                var left = chip.offset().left;

                var y = $(window).height() - top;
                var x = $(window).width() - left;

                if (y < L30337Const.C_NO_MIN_TOP_OFFSET) {

                    list.addClass('bottom');

                } else {

                    list.addClass('top');
                }

                if (x < L30337Const.C_NO_MIN_LEFT_OFFSET) {

                    list.addClass('right');

                } else {

                    list.addClass('left');
                }

                // 同伴者一覧を表示.
                list.removeClass('displayNone');

                // チップ本体のドラッグ無効化.
                //chip.draggable('disable');
            }
        },

        /**
         * 同伴者リストの閉じるボタンクリックイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onClickCloseCompanion: function (aEvent) {

            var chip = $(aEvent.target).parents('.divChip');
            var list = chip.children('.divCompanionList');

            if (list) {

                // 同伴者一覧を非表示.
                list.addClass('displayNone');
                list.removeClass('top');
                list.removeClass('right');
                list.removeClass('bottom');
                list.removeClass('left');

                // チップ本体のドラッグ有効化.
                //chip.draggable('enable');
            }
        },

        /**
         * チップからカスタム属性を取得.
         *
         * @param  {Object} aChip チップ要素
         *
         * @return {Object} id      ID
         *                  chipNo  チップNO
         *                  teaTime 次回呈茶時間
         *                  outTime 引渡／戻り時間
         */
        getChipCustomAttributes: function (aChip) {

            var id = aChip.data('id');
            var chipNo = aChip.data('chip-no');
            var teaTime = (aChip.data('tea-time') != '') ? new Date(aChip.data('tea-time')) : null;
            var outTime = (aChip.data('out-time') != '') ? new Date(aChip.data('out-time')) : null;

            return { id: id, chipNo: chipNo, teaTime: teaTime, outTime: outTime };
        }
    }
})();

/**
 * 画面イベント処理.
 */
$(function () {

    // 警告確認タイマー.
    setInterval(L30337.onIntervalCheckWarning, 1000);
});