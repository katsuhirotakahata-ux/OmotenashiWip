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
            $('.L30337-divImgWrap').on('click', L30337.onClickCompanion);
            $('.L30337-imgClose').on('click', L30337.onClickCloseCompanion);
            $('.L30337-divChip').on('dblclick', L30337.onDblClickChip);
            $('.L30337-divCompanionList').on('click', L30337.onClickCompanionList);
            $('.L30337-divWarning').on('click', L30337.onClickWarning);
        },

        /**
         * 警告確認用インターバルイベント.
         */
        onIntervalCheckWarning: function () {

            // 警告判定.
            $('.L30337-divChip').each(function (aIndex, aElement) {

                var chip = $(aElement);

                var warning = chip.children('.L30337-divWarning');
                var check = chip.children('.L30337-imgCheck');
                var warningType = warning.data('type');

                if ((warningType == 1) || (warningType == 2)) {

                    // 作業完了 or 作業遅延表示中は何もしない.
                    return true;
                }

                var attr = L30337.getChipCustomAttributes(chip);
                var spnDelayed = warning.children('.L30337-spnDelayed');
                var spnTeaTime = warning.children('.L30337-spnTeaTime');
                if (!attr.checkCompleted) {

                    // 未完了の場合のみ作業遅延確認.
                    if ((attr.outTime != null) && (!attr.checkDelayed) && (attr.outTime < new Date())) {

                        // 作業遅延.
                        warning.removeClass('L30337-hidden');
                        warning.data('type', 2);
                        spnDelayed.removeClass('L30337-hidden');
                        
                        // 再呈茶を非表示.
                        if (warningType == 3) {

                            spnTeaTime.addClass('L30337-hidden');
                        }

                        return true;
                    }
                }

                if ((attr.teaTime != null) && (!attr.checkTeaTime) && (attr.teaTime < new Date())) {

                    // 再呈茶.
                    warning.removeClass('L30337-hidden');
                    warning.data('type', 3);
                    spnTeaTime.removeClass('L30337-hidden');
                }
            });
        },

        /**
         * チップダブルクリックイベント.
         *
         * @param {Object} aEvent イベント要素
         */
        onDblClickChip: function (aEvent) {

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
            var chip = warning.parents('.L30337-divChip');

            // 警告を非表示.
            warning.addClass('L30337-hidden');
            warning.data('type', 0);

            // カスタム属性取得.
            var attr = L30337.getChipCustomAttributes(chip);

            if (warningType == 3) {

                // 再呈茶の場合.
                chip.data('checkTeaTime', 'True');
                warning.children('.L30337-spnTeaTime').addClass('L30337-hidden');

            } else {

                // 再呈茶判定.
                if ((attr.teaTime) && (!attr.checkTeaTime) && (attr.teaTime < new Date())) {

                    // 警告を再表示.
                    warning.removeClass('L30337-hidden');
                    warning.data('type', 3);
                    warning.children('.L30337-spnTeaTime').removeClass('L30337-hidden');
                }

                // 作業完了の場合はチェックマーク表示.
                if (warningType == 1) {

                    warning.siblings('.L30337-imgCheck').removeClass('L30337-hidden');
                    chip.data('checkCompleted', 'True');
                    warning.children('.L30337-spnCompleted').addClass('L30337-hidden');

                } else {

                    // 作業遅延の場合.
                    chip.data('checkDelayed', 'True');
                    warning.children('.L30337-spnDelayed').addClass('L30337-hidden');
                }

            }

            // 警告認識通知.
            if (L30337.RecognizeWarning && attr.id != '' && attr.chipNo != '') {

                L30337.RecognizeWarning(attr.id, attr.chipNo);
            }

            aEvent.stopPropagation();
        },

        /**
         * 同伴者一覧クリックイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onClickCompanionList: function (aEvent) {

            aEvent.stopPropagation();
        },

        /**
         * 同伴者ボタンクリックイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onClickCompanion: function (aEvent) {

            var chip = $(aEvent.target).parents('.L30337-divChip');
            var list = chip.children('.L30337-divCompanionList');

            if (list) {

                // 表示位置調整.
                var top = chip.offset().top;
                var left = chip.offset().left;

                var y = $(window).height() - top;
                var x = $(window).width() - left;

                if (y < L30337Const.C_NO_MIN_TOP_OFFSET) {

                    list.addClass('L30337-bottom');

                } else {

                    list.addClass('L30337-top');
                }

                if (x < L30337Const.C_NO_MIN_LEFT_OFFSET) {

                    list.addClass('L30337-right');

                } else {

                    list.addClass('L30337-left');
                }

                // 同伴者一覧を表示.
                list.removeClass('L30337-displayNone');

                // チップ本体のドラッグ無効化.
                //chip.draggable('disable');
            }

            aEvent.stopPropagation();
        },

        /**
         * 同伴者リストの閉じるボタンクリックイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onClickCloseCompanion: function (aEvent) {

            var chip = $(aEvent.target).parents('.L30337-divChip');
            var list = chip.children('.L30337-divCompanionList');

            if (list) {

                // 同伴者一覧を非表示.
                list.addClass('L30337-displayNone');
                list.removeClass('L30337-top');
                list.removeClass('L30337-right');
                list.removeClass('L30337-bottom');
                list.removeClass('L30337-left');

                // チップ本体のドラッグ有効化.
                //chip.draggable('enable');
            }
        },

        /**
         * チップからカスタム属性を取得.
         *
         * @param  {Object} aChip チップ要素
         *
         * @return {Object} id             ID
         *                  chipNo         チップNO
         *                  customerNo     カスタマーNO
         *                  chipType       チップ種別
         *                  floorCode      フロアコード
         *                  areaCode       エリアコード
         *                  tableNo        テーブルNO
         *                  teaTime        次回呈茶時間
         *                  outTime        引渡／戻り時間
         *                  checkCompleted 完了確認フラグ
         *                  checkDelayed   遅延確認フラグ
         *                  checkTeaTime   呈茶確認フラグ
         */
        getChipCustomAttributes: function (aChip) {

            var id = aChip.data('id');
            var chipNo = aChip.data('chip-no');
            var customerNo = aChip.data('customer-no');
            var chipType = aChip.data('chip-type');
            var floorCode = aChip.data('floor-code');
            var areaCode = aChip.data('area-code');
            var tableNo = aChip.data('table-no');
            var teaTime = (aChip.data('tea-time') != '') ? new Date(aChip.data('tea-time')) : null;
            var outTime = (aChip.data('out-time') != '') ? new Date(aChip.data('out-time')) : null;
            var checkCompleted = (aChip.data('check-completed') == 'True');
            var checkDelayed = (aChip.data('check-delayed') == 'True');
            var checkTeaTime = (aChip.data('check-tea-time') == 'True');

            return {
                id: id, chipNo: chipNo, customerNo: customerNo, chipType: chipType,
                floorCode: floorCode, areaCode: areaCode, tableNo: tableNo,
                teaTime: teaTime, outTime: outTime,
                checkCompleted: checkCompleted, checkDelayed: checkDelayed, checkTeaTime: checkTeaTime };
        },

        /**
         * IdとチップNoからカスタム属性を取得.
         *
         * @param  {Number} aId            ID
         * @param  {Number} aChipNo        チップNO
         *
         * @return {Object} id             ID
         *                  chipNo         チップNO
         *                  customerNo     カスタマーNO
         *                  chipType       チップ種別
         *                  floorCode      フロアコード
         *                  areaCode       エリアコード
         *                  tableNo        テーブルNO
         *                  teaTime        次回呈茶時間
         *                  outTime        引渡／戻り時間
         *                  checkCompleted 完了確認フラグ
         *                  checkDelayed   遅延確認フラグ
         *                  checkTeaTime   呈茶確認フラグ
         */
        getCustomAttributes: function (aId, aChipNo) {

            var chip = null;

            // 対象チップ検索.
            $('.L30337-divChip').each(function (aIndex, aElement) {

                var _chip = $(aElement);
                var id = _chip.data('id');
                var chipNo = _chip.data('chip-no');

                if (id == aId && chipNo == aChipNo) {

                    chip = _chip;
                    return false;
                }
            });

            return (chip) ? L30337.getChipCustomAttributes(chip) : null;
        },
    }
})();

/**
 * 画面イベント処理.
 */
$(function () {

    // 警告確認タイマー.
    setInterval(L30337.onIntervalCheckWarning, 1000);
});