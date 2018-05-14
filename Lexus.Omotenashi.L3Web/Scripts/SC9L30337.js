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
            chipkb: 1,
            cstmrId: 1,
            floorCd: '01',
            floorKb: '',
            areaCd: '03',
            areaKb: '',
            tableNo: '01',
            teicyaalertKb: '0',
            teicyaareaKb: '0'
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

        /**
         * 警告種別.
         */
        WARNING_TYPE: {

            /**
             * 警告なし.
             */
            C_NONE: 0,

            /**
             * 作業完了.
             */
            C_COMPLETED: 1,

            /**
             * 作業遅延.
             */
            C_DELAYED: 2,

            /**
             * 呈茶.
             */
            C_TEA_TIME_FIRST: 3,

            /**
             * 再呈茶.
             */
            C_TEA_TIME: 4,

            /**
             * 作業完了(WATCH).
             */
            C_COMPLETED_WATCH: 5

    },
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
         * 同伴者ボタン押下時のコールバック関数.
         */
        CompanionView : null,

        /**
         * 警告確認用ファンクション.
         */
        RecognizeWarning: null,

        /**
         * 初期表示.
         */
        Load: function () {

            // イベント設定.
            L30337.resetChipEvent();
        },

        /**
         * 警告確認用インターバルイベント.
         */
        onIntervalCheckWarning: function () {

            // 警告判定.
            $('.L30337-divChip').each(function (aIndex, aElement) {

                var chip = $(aElement);

                // 警告設定.
                L30337.setWarning(chip);
            });
        },

        /**
         *  チップクリックイベント(検索状態解除)
         */
        onClickChip: function (aEvent) {

            var chip = $(aEvent.currentTarget);

            // カスタム属性取得.
            var attr = L30337.getChipCustomAttributes(chip);

            if (L3Common.isNullOrEmpty(L30336Model.SearchCustomerInfo) === false &&
                (L30336Model.SearchCustomerInfo.rttId == chip.data('id')&&
                 L30336Model.SearchCustomerInfo.chipNo == attr.chipNo)) {

                L30337.setSearch(chip.data('id'), attr.chipNo, false);

                // 検索状態の解除
                L30336.setSearchClear();
                L30336.clearCustomerInfo();
            }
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
            var spnCompleted = warning.find('.L30337-spnCompleted');
            var spnDelayed = warning.find('.L30337-spnDelayed');
            var spnTeaTime = warning.find('.L30337-spnTeaTime');
            var spnTeaTimeFirst = warning.find('.L30337-spnTeaTimeFirst');

            // カスタム属性取得.
            var chip = warning.parents('.L30337-divChip');
            var attr = L30337.getChipCustomAttributes(chip);
            
            // 対象を判定.
            var type = L30337Const.WARNING_TYPE.C_NONE;
            if (!spnCompleted.hasClass('L30337-hidden')) {

                // 作業完了.
                //chip.data('check-completed', 'True');
                type = L30337Const.WARNING_TYPE.C_COMPLETED;

            } else if ((!spnDelayed.hasClass('L30337-hidden'))) {

                // 作業遅延.
                //chip.data('check-delayed', 'True');
                type = L30337Const.WARNING_TYPE.C_DELAYED;

            } else if (!spnTeaTimeFirst.hasClass('L30337-hidden')) {
                //呈茶
                type = L30337Const.WARNING_TYPE.C_TEA_TIME_FIRST;

            } else {

                // 再呈茶.
                //chip.data('check-tea-time', 'True');
                type = L30337Const.WARNING_TYPE.C_TEA_TIME;
            }

            if (type != L30337Const.WARNING_TYPE.C_NONE) {

                // 警告を設定.
                //L30337.setWarning(chip);

                // 警告確認通知.
                if (L30337.RecognizeWarning && attr.id != '' && attr.chipNo != '') {

                    L30337.RecognizeWarning(attr.id, attr.chipNo, type);
                }
            }
        },

        /**
         * 顔写真ダブルクリックイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onDblClickImage: function (aEvent) {

            aEvent.stopPropagation();
        },

        /**
         * 同伴者一覧ダブルクリックイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onDblClickCompanionList: function (aEvent) {

            aEvent.stopPropagation();
        },

        /**
         * 同伴者ボタンクリックイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onClickCompanion: function (aEvent) {

            var chip = $(aEvent.currentTarget).parents('.L30337-divChip');

            var attr = L30337.getChipCustomAttributes(chip)

            // 同伴者画像を表示する
            if ($.isFunction(L30337.CompanionView)) {
                var p = L30337.CompanionView(L30337.getChipCustomAttributes(chip));
                p.done(function () {
                    var list = $(L3Common.formatString('.L30337-divCompanionList[data-id="{0}"][data-chip-no="{1}"]', attr.id, attr.chipNo));
                    if (list) {

                        // 表示位置調整.
                        var top = chip.offset().top;
                        var left = chip.offset().left;

                        if (list.find('.L30337-imgCompanionIcon').length > 3) {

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
                        }

                        // 同伴者一覧を表示.
                        list.show();
                        list.css('top', top)
                        list.css('left', left)
                    }
                })
            }
        },

        /**
         * 同伴者リストの閉じるボタンクリックイベント.
         *
         * @param  {Object} aEvent イベント要素
         */
        onClickCloseCompanion: function (aEvent) {

            var list = $(aEvent.currentTarget).parents('.L30337-divCompanionList');

            if (list) {

                // 同伴者一覧を非表示.
                list.hide();
                list.removeClass('L30337-top');
                list.removeClass('L30337-right');
                list.removeClass('L30337-bottom');
                list.removeClass('L30337-left');
            }
        },

        /**
         * 付箋ダブルクリックイベント.
         * @param {Object} aEvent イベント要素
         */
        onDblClickTag: function (aEvent) {
            // TODO: メモ入力ポップアップ表示
            var elm = $(aEvent.target).parents('.L30337-tag')
            var id = elm.data('id')
            var cstmr = elm.data('cstmr')
            var vcl = elm.data('vcl')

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
         * チップの警告を設定.
         *
         * @param  {Object} aChip 対象チップ
         */
        setWarning: function (aChip) {

            // 対象要素.
            var warning = aChip.find('.L30337-divWarning');
            var spnCompleted = warning.find('.L30337-spnCompleted');
            var spnDelayed = warning.find('.L30337-spnDelayed');
            var spnTeaTimeFirst = warning.find('.L30337-spnTeaTimeFirst');
            var spnTeaTime = warning.find('.L30337-spnTeaTime');

            var attr = L30337.getChipCustomAttributes(aChip);
            
            // 作業状況をチェックする
            if (attr.IsWork) {
                // 作業完了.

                if ((attr.workComp == true) && (!attr.checkCompleted) && (new Date(attr.elapsedTimeCompleted).getTime() < new Date(Date.now()).getTime()) && attr.chipType == "1"
                  && attr.NoticeCompletedKb == "1" && !(attr.WashManagementKb == "2" && attr.PurposeCode == attr.const_PurposeCode_Wash))
                {

                    // 作業完了を表示.
                    L30337.removeClass(warning, 'L30337-hidden');
                    L30337.removeClass(spnCompleted, 'L30337-hidden');
                    L30337.addClass(spnDelayed, 'L30337-hidden');
                    L30337.addClass(spnTeaTimeFirst, 'L30337-hidden');
                    L30337.addClass(spnTeaTime, 'L30337-hidden');
                    aChip.attr('data-warningtype', 1);
                    return;
                }
                if (attr.completed) {

                    // 作業完了アイコン表示.
                    L30337.removeClass(warning.siblings('.L30337-imgCheck'), 'L30337-hidden');
                }

                // 作業遅延.
                if ((attr.outTime != null) && (!attr.checkCompleted) && (!attr.checkDelayed) && (new Date(attr.elapsedTimeDelayed).getTime() < new Date(Date.now()).getTime()) && attr.chipType == "1"
                  && attr.NoticeDelayKb == "1" && !(attr.WashManagementKb == "2" && attr.PurposeCode == attr.const_PurposeCode_Wash))
                {
                    // 作業遅延を表示.
                    L30337.removeClass(warning, 'L30337-hidden');
                    L30337.addClass(spnCompleted, 'L30337-hidden');
                    L30337.removeClass(spnDelayed, 'L30337-hidden');
                    L30337.addClass(spnTeaTimeFirst, 'L30337-hidden');
                    L30337.addClass(spnTeaTime, 'L30337-hidden');
                    aChip.attr('data-warningtype', 2);
                    return;
                }
            }
            // 呈茶(親チップ)
            if (attr.chipType == "1" && (new Date(attr.elapsedTimeTea).getTime() < new Date(Date.now()).getTime())
                && attr.teicyaAlertKb == "1" && attr.fteicyaFlg == "0" && attr.nteicyaFlg == "1") {

                // 呈茶を表示.
                L30337.removeClass(warning, 'L30337-hidden');
                L30337.addClass(spnCompleted, 'L30337-hidden');
                L30337.addClass(spnDelayed, 'L30337-hidden');
                L30337.removeClass(spnTeaTimeFirst, 'L30337-hidden');
                L30337.addClass(spnTeaTime, 'L30337-hidden');
                aChip.attr('data-warningtype', 3);
                return;
            }

            // 呈茶(コピーチップ)
            if (attr.chipType != "1" && (new Date(attr.elapsedTimeTea).getTime() < new Date(Date.now()).getTime())
                && attr.teicyaAlertKb == "1" && attr.fteicyaFlg == "0" && attr.nteicyaFlg == "1") {
                // 呈茶を表示.
                L30337.addClass(warning, 'L30337-hidden');
                L30337.addClass(spnCompleted, 'L30337-hidden');
                L30337.addClass(spnDelayed, 'L30337-hidden');
                L30337.addClass(spnTeaTimeFirst, 'L30337-hidden');
                L30337.addClass(spnTeaTime, 'L30337-hidden');
                //attr.warningtype = 3;
                aChip.attr('data-warningtype', 3);
                return;
            }

            // 再呈茶.
            if ((attr.teaTime != null) && (!attr.checkTeaTime) && (new Date(attr.elapsedTimeTea).getTime() < new Date(Date.now()).getTime()
                && attr.fteicyaFlg == "1" && attr.nteicyaFlg == "1") && attr.teicyaAlertKb == "1") {

                // 再呈茶を表示.
                L30337.removeClass(warning, 'L30337-hidden');
                L30337.addClass(spnCompleted, 'L30337-hidden');
                L30337.addClass(spnDelayed, 'L30337-hidden');
                L30337.addClass(spnTeaTimeFirst, 'L30337-hidden');
                L30337.removeClass(spnTeaTime, 'L30337-hidden');
                aChip.attr('data-warningtype', 4);
                return;
            }

            // 全て表示しない.
            L30337.addClass(warning, 'L30337-hidden');
            L30337.addClass(spnCompleted, 'L30337-hidden');
            L30337.addClass(spnDelayed, 'L30337-hidden');
            L30337.addClass(spnTeaTimeFirst, 'L30337-hidden');
            L30337.addClass(spnTeaTime, 'L30337-hidden');
        },

        /**
         * 応対SCの名称を切り替える.
         *
         * @param  {Number} aId     ID
         */
        setScName: function (aId, set, scCode, scName) {
            var parent = $('#L30337_TagName_' + aId).parents('.L30337-divChip')

            if (set == true) {
                $('#L30337_TagName_' + aId).removeClass("L30337-hidden");
                $('#L30337_ScName_' + aId).text(scName);
                parent.data('sc-code', scCode)
                parent.attr('data-sc-code', scCode)
            } else {
                $('#L30337_TagName_' + aId).addClass("L30337-hidden");
                $('#L30337_ScName_' + aId).text("");
                parent.attr('data-sc-code', scCode)
                parent.removeData('sc-code')
            }
        },

        /**
         * 応対SCの名称を切り替える.
         *
         * @param  {Number} aId     ID
         */
        setPic: function (aId, chipNo, path, purpose) {
            // 対象チップ検索.
            $('.L30337-divChip').each(function (aIndex, aElement) {

                var chip = $(aElement);
                var id = chip.data('id');
                var chipNo = chip.data('chip-no');

                if ((id == aId) && (chipNo == aChipNo)) {

                }
            });
        },
        
        /**
         * 検索用時のチップ表示の切替.
         *
         * @param  {Number} aId       ID
         * @param  {Number} aChipNo   チップNO
         * @param  {bool}   setSearch 検索表示切替
         */
        setSearch: function (aId, aChipNo, searchBool) {

            // 対象チップ検索.
            $('.L30337-divChip').each(function (aIndex, aElement) {
                var chip = $(aElement);
                var id = chip.data('id');
                var chipNo = chip.data('chip-no');

                if ((id == aId) && (chipNo == aChipNo)) {
                    if (searchBool == true) {
                        L30337.addClass(chip, 'L30337-divChip-search');
                    }
                    else {
                        L30337.removeClass(chip, 'L30337-divChip-search');
                    }
                }
            });
        },

        /**
         * 対象チップの作業を完了.
         *
         * @param  {Number} aId     ID
         * @param  {Number} aChipNo チップNO
         */
        setCompleted: function (aId, aChipNo) {

            // 対象チップ検索.
            $('.L30337-divChip').each(function (aIndex, aElement) {

                var chip = $(aElement);
                var id = chip.data('id');
                var chipNo = chip.data('chip-no');

                if ((id == aId) && (chipNo == aChipNo)) {

                    // フラグ更新.
                    chip.data('completed', 'True');

                    // 警告設定.
                    L30337.setWarning(chip);
                }
            });
        },

        /**
         * 対象チップの警告確認を設定.
         *
         * @param  {Number} aId          ID
         * @param  {Number} aChipNo      チップNO
         * @param  {Number} aWarningType WARNING_TYPEの値
         */
        setCheckWarning: function (aId, aChipNo, aWarningType) {

            // 必須チェック.
            if ((aWarningType < L30337Const.WARNING_TYPE.C_COMPLETED) || (L30337Const.WARNING_TYPE.C_COMPLETED_WATCH < aWarningType)) {

                return;
            }

            // 対象チップ検索.
            $('.L30337-divChip').each(function (aIndex, aElement) {

                var chip = $(aElement);
                var id = chip.data('id');
                var chipNo = chip.data('chip-no');

                if ((id == aId) && (chipNo == aChipNo)) {

                    // フラグ更新.
                    switch (aWarningType) {
                        case L30337Const.WARNING_TYPE.C_DELAYED:
                            chip.data('check-delayed', 'True');
                            chip.attr('data-check-delayed', 'True');
                            break;

                        case L30337Const.WARNING_TYPE.C_TEA_TIME:
                            chip.data('check-tea-time', 'True');
                            chip.attr('data-check-tea-time', 'True');
                            break;

                        case L30337Const.WARNING_TYPE.C_COMPLETED_WATCH:
                        case L30337Const.WARNING_TYPE.C_COMPLETED:
                            chip.data('check-completed', 'True');
                            chip.attr('data-check-completed', 'True');
                            chip.data('completed', 'True');
                            chip.attr('data-completed', 'True');
                            break;

                    }

                    // 警告設定.
                    L30337.setWarning(chip);
                }
                else if (id == aId) {

                    // フラグ更新.
                    switch (aWarningType) {
                        case L30337Const.WARNING_TYPE.C_TEA_TIME:
                            chip.data('check-tea-time', 'True');
                            chip.attr('data-check-tea-time', 'True');
                            break;
                    }

                    // 警告設定.
                    L30337.setWarning(chip);
                }

            });
        },

        /**
         * チップからカスタム属性を取得.
         *
         * @param  {Object} aChip チップ要素
         *
         * @return {Object} id                   ID
         *                  chipNo               チップNO
         *                  customerNo           カスタマーNO
         *                  mCustomerNo           名義人顧客ID
         *                  vclId                車両ID
         *                  chipType             チップ種別
         *                  floorCode            フロアコード
         *                  areaCode             エリアコード
         *                  tableNo              テーブルNO
         *                  completed            完了フラグ
         *                  teaTime              次回呈茶時間
         *                  outTime              引渡／戻り時間
         *                  scCode               応対SCコード
         *                  checkCompleted       完了確認フラグ
         *                  checkDelayed         遅延確認フラグ
         *                  checkTeaTime         呈茶確認フラグ
         *                  companionCount       同伴者人数
         *                  IsWork               作業ステータスフラグ
         *                  isCheckTeaTimeInfo   再呈茶遅延通知フラグ
         *                  scCodeTea            再呈茶応対社員コード
         *                  isCheckDelayedInfo   作業遅延報告通知フラグ
         *                  isCheckCompletedInfo 作業完了報告通知フラグ
         *                  endTime              終了実績日時
         *                  elapsedTimeTea       再呈茶遅延経過時間
         *                  elapsedTimeDelayed   再呈茶遅延経過時間
         *                  elapsedTimeCompleted 再呈茶遅延経過時間
         *                  PurposeCode 来店目的コード
         *                  const_PurposeCode_Wash 来店目的コード（洗車）
         */
        getChipCustomAttributes: function (aChip) {

            var chipNo = aChip.data('chip-no');
            var customerNo = aChip.data('customer-no');
            var mCustomerNo = aChip.data('mcustomer-no');
            var chipType = aChip.data('chip-type');
            var floorCode = aChip.data('floor-code');
            var floorKb = aChip.data('floor-kb');
            var areaCode = aChip.data('area-code');
            var areaKb = aChip.data('area-kb');
            var tableNo = aChip.data('table-no');
            var teicyaAlertKb = aChip.data('teicyaalert-kb');
            var nteicyaFlg = aChip.data('nteicya-flg')
            var fteicyaFlg = aChip.data('fteicya-flg')
            var warningtype = aChip.data('warningtype')
            var teicyaAreaKb = aChip.data('teicyaarea-kb');
            var completed = (aChip.data('completed') == 'True');
            var teaTime = (aChip.data('tea-time') != '') ? new Date(aChip.data('tea-time')) : null;
            var outTime = (aChip.data('out-time') != '') ? new Date(aChip.data('out-time')) : null;

            var scCode = aChip.data('sc-code');
            var checkCompleted = (aChip.data('check-completed') == 'True');
            var checkDelayed = (aChip.data('check-delayed') == 'True');
            var checkTeaTime = aChip.data('check-tea-time');    
            var companionCount = aChip.data('companion-count');
            var IsWork = (aChip.data('iswork') == 'True');
            var isCheckTeaTimeInfo = (aChip.data('ischeckteatimeinfo') == 'True');
            var isCheckDelayedInfo = (aChip.data('ischeckdelayedinfo') == 'True');
            var isCheckCompletedInfo = (aChip.data('ischeckcompletedinfo') == 'True');

            var elapsedTimeTea = aChip.data('elapsed-time-tea');
            var elapsedTimeDelayed = aChip.data('elapsed-time-delayed');
            var elapsedTimeCompleted = aChip.data('elapsed-time-tea-completed');
            var WashManageKb = aChip.data('washmanagementkb');
            var NoticeCompletedKb = aChip.data('noticecompletedkb');
            var NoticeDelayKb = aChip.data('noticedelaykb');
            var PurposeCode = aChip.data('purposecode');
            var const_PurposeCode_Wash = aChip.data('const-purposecode-wash');

            return {
                chipNo: chipNo,
                customerNo: customerNo,
                mCustomerNo: mCustomerNo,
                chipType: chipType,
                floorCode: floorCode,
                areaCode: areaCode,
                tableNo: tableNo,
                completed: completed,
                teaTime: teaTime,
                outTime: outTime,
                scCode: scCode,
                checkCompleted: checkCompleted,
                checkDelayed: checkDelayed,
                checkTeaTime: checkTeaTime,
                companionCount: companionCount,
                IsWork: IsWork,
                isCheckTeaTimeInfo: isCheckTeaTimeInfo,
                isCheckDelayedInfo: isCheckDelayedInfo, 
                isCheckCompletedInfo: isCheckCompletedInfo, 
                elapsedTimeTea: elapsedTimeTea,
                elapsedTimeDelayed: elapsedTimeDelayed,
                elapsedTimeCompleted: elapsedTimeCompleted,

                /* 来店通知ID        */  id: aChip.data('id'),
                /* 車両ID            */  vehicleId: aChip.data('vehicle-id'),

                /* 作業完了(各ｽﾃｰﾀｽ) */  workComp: (aChip.data('workcomp') == 'True'),

                /* 戻り時間          */  retTime: (aChip.data('ret-time') != '') ? new Date(aChip.data('ret-time')) : null,
                /* 戻り時間(日付)    */  dtretTime: aChip.data('dtret-time'),
                /* 戻り時間(時間)    */  tmretTime: aChip.data('tmret-time'),
                /* フロア区分    　　*/  floorKb: floorKb,
                /* エリア区分    　　*/  areaKb: areaKb,
                /* 呈茶アラート区分　*/  teicyaAlertKb: teicyaAlertKb,
                /* 呈茶同一エリア区分*/  teicyaAreaKb: teicyaAreaKb,
                /* 呈茶/再呈茶アラート表示フラグ*/  nteicyaFlg: nteicyaFlg,
                /* 初回呈茶指示フラグ*/  fteicyaFlg: fteicyaFlg,
                /* アラート状態      */  warningtype: warningtype,
                /* 洗車管理有無区分  */  WashManagementKb : WashManageKb,
                /* 作業完了通知有無区分*/ NoticeCompletedKb : NoticeCompletedKb,
                /* 作業遅延通知有無区分*/ NoticeDelayKb: NoticeDelayKb,
                /* 来店目的コード */ PurposeCode: PurposeCode,
                /* 来店目的コード(固定値) */ const_PurposeCode_Wash: const_PurposeCode_Wash,
                /* RFIDタグ情報      */  RFID: aChip.data('rfid-id'),
                /* RFIDタグ紐づけ日時*/  RFIDLink: aChip.data('rfid-liked-datetime'),
            };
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
         *                  completed      完了フラグ
         *                  teaTime        次回呈茶時間
         *                  outTime        引渡／戻り時間
         *                  scCode         応対SCコード
         *                  checkCompleted 完了確認フラグ
         *                  checkDelayed   遅延確認フラグ
         *                  checkTeaTime   呈茶確認フラグ
         *                  companionCount 同伴者人数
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

        /**
         * お客様チップに対するイベントを再設定.
         */
        resetChipEvent: function () {

            // イベント削除.
            $('.L30337-divImgWrap').off('click');
            $('.L30337-imgCompanionBtn').off('click');
            $('.L30337-imgClose').off('click');
            $('.L30337-divWarning').off('click');
            $('.L30337-divChip').off('dblclick');
            $('.L30337-divCompanionList').off('dblclick');
            $('.L30337-tag').off('dblclick');

            // イベント追加.
            $('.L30337-divImgWrap').on('click', L30337.onClickCompanion);
            $('.L30337-imgCompanionBtn').on('click', L30337.onClickCompanion);
            $('.L30337-imgClose').on('click', L30337.onClickCloseCompanion);
            $('.L30337-divWarning').on('click', L30337.onClickWarning);
            $('.L30337-divChip').on('click', L30337.onClickChip);
            $('.L30337-divChip').on('dblclick', L30337.onDblClickChip);
            $('.L30337-imgUserIcon').on('dblclick', L30337.onDblClickImage);
            $('.L30337-divCompanionList').on('dblclick', L30337.onDblClickCompanionList);
            $('.L30337-tag').on('dblclick', L30337.onDblClickTag);
        },

        /**
         * クラスが存在しない場合にクラスを追加.
         *
         * @param  {Object} aElement   対象要素
         * @param  {String} aClassName クラス名称
         */
        addClass: function (aElement, aClassName) {

            if (!aElement.hasClass(aClassName)) {

                aElement.addClass(aClassName);
            }
        },

        /**
         * クラスが存在する場合にクラスを削除.
         *
         * @param  {Object} aElement   対象要素
         * @param  {String} aClassName クラス名称
         */
        removeClass: function (aElement, aClassName) {

            if (aElement.hasClass(aClassName)) {

                aElement.removeClass(aClassName);
            }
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

