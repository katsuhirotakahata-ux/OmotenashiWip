//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 岡田
// 作成日：2017103/24
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017103/24       NTPS 岡田        新規作成
//

/**
 * @fileOverview お客様詳細(L30303).
 */

/**
 * グローバル変数.
 */
var L30332;
var L30332Biz;
var L30332Model;
var L30332Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面内定数.
     */
    L30332Const = {

        FUNC_ID: 'SC9L30332',                   // 機能ID,

        CSTMR_CHIP: ".L30337-divChip",          // 顧客チップタグのターゲット

        SC_CHIP: ".divScName",                  // SCチップタグのターゲット

        SC_STATUS: ".divScStatus",              // SCステータスのターゲット

        POPUP: 'popupFrame',

        C_CHIP_MAIN: 1,
        C_CHIP_COPY: 2,

        FLOOR_HEIGHT: '861px',                   // フロアの表示域（高さ）の指定

        FLOOR8_HEIGHT: '680px',                  // 画面右端の表示域（高さ）の指定

        //FLOOR8_HEIGHT_2: '498px',              // 画面右端の表示域（高さ）の指定

        CHIP_SIZE: 92,

        DRAG_DISTANCE: 30,                        // ドラッグ開始と判定するまでの移動量

        ERROR_TYPE: {
            TIMEOUT: 'timeout',                 // ajax通信時のtextStatusの値でエラー判別する際に使用
            AUTH_TIMEOUT: 'parsererror',     // ajax通信時のtextStatusの値でエラー判別する際に使用
        },
        RESULT_CODE: {
            DB_DUPLICATE: -2,                 // ajax通信時の返却値の判別に使用
        },

        // AJAXのレスポンスがログイン画面HTMLかチェックする際に用いるセレクター
        LOGIN_HTML_CHK_SLCTR: '#loginInputArea',

    },

    /**
     * 画面内Model.
     */
        L30332Model = {

        /* 販売店コード     */
        HanbaitenCd: '',

        /* 会社コード       */
        CdKaisya: '',

        /* 店舗コード       */
        CdTenpo: '',

        /* 初期化フラグ     */
        InitFlag: false,

        /* エラーメッセージ */
        ErrMsg: [],

        /* 通知受信ID       */
        pushIds: [2030, 2040, 2330,
                  3460,
                  4010, 4030, 4040, 4120, 4140, 4180, 4150, 4200, 4220, 4240, 4270, 4280, 4360, 4390],

        /* ドラッグモード */
        DragMode: 'Move',

        /* 自動リフレッシュ */
        AutoRefresh: 600,
        /* 自動リフレッシュ中フラグ */
        AutoRefreshFlag: false,
        /* 自動リフレッシュ中止フラグ */
        AutoRefreshAbort: false,

        /* SC応対対象 */
        SCTarget: [],

        /* 設定 */
        Setting: {

            /* ベースURL  */
            BaseUrl: '',

            /* Action URL  */
            Action: {

                /* 全顧客情報取得 */
                GetAllCstmr: '',

                /* フロア単位の顧客情報取得 */
                GetTFloorCstmr: '',

                /* 来店単位の顧客情報取得 */
                GetRttCstmr: '',

                /* チップ単位の顧客情報取得 */
                GetChipCstmr: '',

                /* SCリスト */
                GetSc: '',

                /* SCステータス更新 */
                SetScStatus: '',

                /* お客様移動 */
                SetVisitorMove: '',

                /* お客様退店 */
                SetVisitorTaiten: '',

                /* 作業状況登録 */
                SetWorkStatus: '',

                /* スタッフ紐づけ登録 */
                SetScStaffBind: '',

                /* スタッフ紐づけ解除 */
                SetScStaffUnBind: '',

                /* 再呈茶応答 */
                SetTeicyaResponce: '',

                /* コピーチップ作成 */
                SetCopyChip: '',

                /* チップ統合 */
                SetMergeChip: '',

                /* 同伴者画像を取得する */
                GetCompanionData: '',

                /* お客様検索リスト */
                GetSearchResult: '',
            },

            /**
             * 他画面のURL
             */
            Screen: {

                /* お客様詳細画面 */
                Detail: '',


                /* スタッフ在店登録画面 */
                Staff: ''
            },
        },

        /* ドラッグデータ */
        DragScData: {
            ScCode: "",
        },

        /* ドラッグデータ */
        DragChipData: {
        },

        /* ドラッグデータ(L337Model) */
        drgData: {
        },

        /* 外出戻り時間 */
        outTime: {
            dt: "",
            tm: ""
        },

        /* 外出エリア有フラグ */
        IsOutArea: "",

        /* 洗車管理機能有無区分 */
        washManage: '',

    },

    /**
     * 画面処理.
     */
    L30332 = {

        // 画面初期化処理
        Init: function () {

            // PUSH通知処理初期化
            if (!L3Common.isNullOrEmpty(icrop)) {
                icrop.push.C_COMMAND_RAWXML = "icrop:lgin:";
                // PUSH通知ログインユーザー名を設定
                icrop.getUser = function () {
                    return L30332Const.FUNC_ID + '@' + L30332Model.HanbaitenCd + L30332Model.CdKaisya + L30332Model.CdTenpo;
                };
            }

            // プッシュ通知インターバル
            gPushQueue.pushIntervalTimer = 100;
            // メッセージキューコールバックを設定
            gPushQueue.SetPopCallBack(L30332.pushRecv);
            // 通知ID設定
            gPushQueue.SetPushAbleId(L30332Model.pushIds);

            //SessionStorage用定数をCommonConstに取得
            L3Common.getSessionConst();

            $.when(
                // お客様情報取得
                L30332Biz.GetAllCstmrInfo(L30332.InitCompCallback)
            ).done(
                //検索遷移処理
                L30332Biz.CheckSessionCondition
            );

            // SC情報取得
            L30332Biz.GetScInfo();

            // 検索のコールバック設定
            L30336.setSearchCallBack(L30332.searchStart);
            L30336.setSearchClearCallBack(L30332.searchClear);

            // 自動リフレッシュ開始
            L30332.InitAutoRefresh();
        },

        // プッシュ通知受信処理
        InitCompCallback: function () {

            // PUSH通知キュー監視開始
            gPushQueue.StartMonitor();
        },

        GetAutoRefreshInterval: function () {
            var minute = (60 * 1000)
            var interval = 10 * minute;
            if (L30332Model.AutoRefresh != undefined && L30332Model.AutoRefresh != null) {
                var setting = parseInt(L30332Model.AutoRefresh);
                if (setting != 0) {
                    interval = setting * minute;
                }

                if (interval < (5 * minute)) {
                    interval = 10 * minute;
                }
            }
            return interval;
        },

        InitAutoRefresh: function () {
            // 自動リフレッシュ時間を取得
            var Interval = L30332.GetAutoRefreshInterval();
            if (Interval == undefined || Interval == null) {
                return;
            }
            // 自動リフレッシュ開始
            setInterval(function () {
                if (L30332Model.AutoRefreshAbort == false) {
                    console.debug('AutoRefresh Start')
                    L30332Model.AutoRefreshFlag = true

                    // SC情報取得
                    L30332Biz.GetScInfo();

                    // お客様情報取得
                    L30332Biz.GetAllCstmrInfo();

                    L30332Model.AutoRefreshFlag = false
                    console.debug('AutoRefresh End')
                }
            }, Interval);
        },

        GetChipElementChip: function (rttId, chipNo) {
            return $(L3Common.formatString('.L30337-divChip[data-id="{0}"][data-chip-no="{1}"]', rttId, chipNo));
        },

        GetChipElementRtt: function (rttId) {
            return $(L3Common.formatString('.L30337-divChip[data-id="{0}"]', rttId));
        },

        // フロアを表示するエリアのobjectを取得
        GetTFloor: function (tFloorCd) {
            return $("#TFloor_" + tFloorCd);
        },

        // フロアのチップを表示するエリアのobjectを取得
        GetTFloorChipId: function (tFloorCd) {
            return $("#TFloorChip_" + tFloorCd);
        },

        // フロア内の同伴者表示を消す
        delTFloorCompanion: function (tFloor) {
            $.each($(".L30337-divChip"),
                function () {
                    if (tFloor == this.getAttribute('data-floor-code')) {
                        L30332.delCompanion(this.getAttribute('data-id'), this.getAttribute('data-chip-no'));
                    }
                });
        },

        // チップを削除する
        delChip: function (rtt, chipno) {
            var chip = L30332.GetChipElementChip(rtt, chipno).parents('.L30337-chip-wrap')
            if (chip != undefined && chip != null) {
                chip.remove();
                L30332.delTFloorCompanion(chip.data('floor-code'));
                L30332.dispScroll(L30332.GetTFloorChipId(chip.data('floor-code'))[0], '.scrollArrowUp', '.scrollArrowDown');

            }
        },

        // 同伴者表示を消す
        delCompanion: function (rttId, chipNo) {
            var target = $(L3Common.formatString('.L30337-divCompanionList[data-id="{0}"][data-chip-no="{1}"]', rttId, chipNo));
            if (target != undefined && target != null) {
                target.remove();
            }
        },

        // フロア情報を更新する        
        TFloorRefresh: function (tFloorData) {

            var tFloor = tFloorData.getAttribute('data-tFloor');
            var tFloorChipArea = L30332.GetTFloorChipId(tFloor);

            // 該当フロアがなければ処理しない
            if (tFloorChipArea.length == 0) {
                return;
            }

            // 同伴者の表示を消す
            L30332.delTFloorCompanion(tFloor);

            // 現在のチップを削除する
            tFloorChipArea.empty();

            var chipcnt = 0;
            // チップを登録する
            $(tFloorData).find(".L30337-chip-wrap").each(function (index, elm) {
                tFloorChipArea.append(this).trigger("create");
            });

            //スクロール対応の為のheight指定
            //CSSでheightをpx指定してもjsで後挿入されたtFloorChipAreaに適用されなかった為
            if (L30332.GetTFloor(tFloor).attr("data-Area-last") == "true") {
                    $(tFloorChipArea).css("height", L30332Const.FLOOR8_HEIGHT);
            } else if (L30332.GetTFloor(tFloor).attr("data-Area-first") == "true") {
                if (L30332Model.IsOutArea == "0") {
                    $(tFloorChipArea).css("height", L30332Const.FLOOR8_HEIGHT);
                }
                else {
                    $(tFloorChipArea).css("height", L30332Const.FLOOR_HEIGHT);
                }
            } else {
                $(tFloorChipArea).css("height", L30332Const.FLOOR_HEIGHT);
            }

            // チップ位置の調整
            L30332.AdjustChip(tFloor);

            // 付箋の三点リーダー表示
            var memo = L30332.GetTFloor(tFloor).find('.L30337-tag-body')
            if (memo.length > 0) {
                memo.each(function(index, item) {
                    L3Common.clampString(item)
                })
            }

            // htmlの再描画
            var el = $(tFloorChipArea).get(0);
            el.innerHTML = el.innerHTML;

            //フロアスクロールボタン表示/非表示判定
            if (L30332.judgeDispArrowDown(el)) {
                L30332.changeDispDom($(tFloorChipArea).siblings(".scrollArrowDown"), true);
            }

            // 対象チップを点灯させる
            L30332.setSearch(L30336Model.SearchCustomerInfo.rttId,
                             L30336Model.SearchCustomerInfo.chipNo);
        },

        // チップ情報を更新する        
        TchipRefresh: function (tchipData) {

            var tFloor = tchipData.getAttribute('data-tFloor');
            var tFloorChipArea = L30332.GetTFloorChipId(tFloor);

            // 該当フロアがなければ処理しない
            if (tFloorChipArea.length == 0) {
                return;
            }

            var chipcnt = 0;
            // チップを更新する
            $(tchipData).find(".L30337-divChip").each(function (index, elm) {
                var chip = L30332.GetChipElementChip(this.getAttribute('data-id'), this.getAttribute('data-chip-no'));
                if (chip.length > 0) {
                    chip.prop('outerHTML', this.outerHTML)
                    var chip = L30332.GetChipElementChip(this.getAttribute('data-id'), this.getAttribute('data-chip-no'));    // HTMLが書き変えられたので要素を取り直す
                    L30337.resetChipEvent()
                }
            });

            // 対象チップを点灯させる
            L30332.setSearch(L30336Model.SearchCustomerInfo.rttId,
                             L30336Model.SearchCustomerInfo.chipNo);
        },

        // フロアの調整
        AdjustChip: function (tfloor) {
            // chipの調整を切替
            var floorSetCnt = L30332.GetTFloor(tfloor).attr("data-floor-cnt");
            var target = $(L3Common.formatString('.L30337-divChip[data-floor-code="{0}"]', tfloor));
            $.each(target, function (elm) {
                $(this).addClass("L30337-floorLen" + floorSetCnt);
            });
        },

        // フロア情報を更新する        
        SCRefresh: function (ScData) {
              
            // 現在のチップを削除する
            $("#ScAreaList").empty();

            // SCチップを反映
            $("#ScAreaList").append(ScData);

            // htmlの再描画
            var el = $($("#ScAreaList")).get(0);
            el.innerHTML = el.innerHTML;

            // スクロール
            L30332.dispScroll($("#ScAreaList")[0], '.ScScrollUp', '.ScScrollDown');

            // 選択リストを初期化
            L30332.scSelectRestore();
        },

        // プッシュ通知受信処理
        pushRecv: function (pushData) {

            pushData.forEach(function (elm) {

                log.info('0000', 'PUSH通知受信 ID:' + elm.id, elm.para);

                switch (elm.id) {
                    case 2030:  // 来店受付通知
                        var tFloor = elm.para.tFloorCd;
                        L30332Biz.GetTFloorCstmrInfo(tFloor);

                        L30336.load()
                        break;

                    case 2330:  //来店通知
                        var tFloor = elm.para.tFloorCd;
                        // フロアを更新
                        L30332Biz.GetTFloorCstmrInfo(tFloor);

                        L30336.load();
                        break;

                    case 3460:  // 拭上完了通知

                        if (L30332Biz.isNullOrEmpty(elm.para.rttCd) == true) {
                            return;
                        }

                        var rtt = elm.para.rttCd;
                        var targetTFloor = [];
                        $.each(L30332.GetChipElementRtt(rtt), function (elm) {
                            var target = this.getAttribute('data-floor-code');

                            if ($.inArray(target, targetTFloor) == -1) {
                                targetTFloor.push(target);
                            }
                        });
                        // 各フロアを更新する
                        for (var i = 0; i < targetTFloor.length ; i++) {
                            // フロアを更新
                            L30332Biz.GetTFloorCstmrInfo(targetTFloor[i]);
                        }

                        break;
                    case 4010:  // 担当通知

                        // SC情報取得
                        var p = L30332Biz.GetScInfo();

                        p.done(function () {
                            var rtt = elm.para.rttCd;
                            var scSet = elm.para.mjScSet;
                            var scName = elm.para.mjScName;
                            var scCode = elm.para.cdSc
                            $.each(L30332.GetChipElementRtt(rtt), function (elm) {
                                if (scSet == "0") {
                                    L30337.setScName(rtt, true, scCode, scName);
                                } else {
                                    L30337.setScName(rtt, false, scCode, null);
                                }
                            });
                        })
                        break;
                    case 4030:  // 人エリア移動
                        if (L30332Biz.isNullOrEmpty(elm.para.movePrevTenpoFloor) == true ||
                            L30332Biz.isNullOrEmpty(elm.para.moveNextTenpoFloor)) {
                            return;
                        }

                        var orgTFloor = elm.para.movePrevTenpoFloor;
                        var dstTFloor = elm.para.moveNextTenpoFloor;

                        // 呈茶アラート表示対応の為、同一フロアでも更新する
                        L30332.delChip(elm.para.rttCd, elm.para.ChipNo);
                        // 移動先フロアを更新
                        L30332Biz.GetTFloorCstmrInfo(dstTFloor);

                        L30332.dispScroll($(L3Common.formatString('.TFloorChipArea[data-tfloor="{0}"]', orgTFloor))[0], '.scrollArrowUp', '.scrollArrowDown');
                        L30332.dispScroll($(L3Common.formatString('.TFloorChipArea[data-tfloor="{0}"]', dstTFloor))[0], '.scrollArrowUp', '.scrollArrowDown');

                        L30336.load()
                        break;
                    case 4040:  // 作業状況通知

                        var i = 1;
                        while ('rttCd' + i in elm.para) {
                            var rtt = elm.para['rttCd' + i]

                            var targetTFloor = [];
                            $.each(L30332.GetChipElementRtt(rtt), function (elm) {

                                var target = this.getAttribute('data-floor-code');

                                if ($.inArray(target, targetTFloor) == -1) {
                                    targetTFloor.push(target);
                                }
                            });
                            // 各フロアを更新する
                            for (var j = 0; j < targetTFloor.length ; j++) {
                                // フロアを更新
                                L30332Biz.GetTFloorCstmrInfo(targetTFloor[j]);
                            }
                            i++;
                        }
                        break;
                    case 4120:  // 退店通知
                        var rtt = elm.para.rttCd;
                        if (L30332Biz.isNullOrEmpty(rtt) == true) {
                            return;
                        }

                        if (elm.para.operationKbn == "0") {
                            // 退店登録
                            if (elm.para.chipKb == "1") {
                                // メインチップ
                                $.each(L30332.GetChipElementRtt(rtt), function (index, elm) {
                                    L30332.delChip(rtt, elm.getAttribute('data-chip-no'));
                                });
                            } else {
                                // コピーチップ
                                L30332.delChip(rtt, elm.para.ChipNo);
                            }
                        } else {
                            // 退店キャンセル登録
                            $.each($('.TFloorArea'), function (index, elm) {

                                var kbTFloor = this.getAttribute('data-kbtFloor');
                                var cdTFloor = this.getAttribute('data-tFloor');
                                if (kbTFloor == '03') {
                                    L30332Biz.GetTFloorCstmrInfo(cdTFloor);
                                }
                            });
                        }
                        L30336.load();
                        break;
                    case 4150:  // チップコピー通知

                        if (L30332Biz.isNullOrEmpty(elm.para.tFloorCd) == true ||
                            L30332Biz.isNullOrEmpty(elm.para.copyKb) == true) {
                            return;
                        }

                        // コピーの時
                        if (elm.para.copyKb == '0') {

                            // フロアを更新
                            var tFloor = elm.para.tFloorCd;
                            L30332Biz.GetTFloorCstmrInfo(tFloor);
                        }
                            // 統合の時
                        else if (elm.para.copyKb == '1') {

                            L30332.delChip(elm.para.rttCd, elm.para.ChipNo);
                        }


                        break;
                    case 4180:  // SC在店設定

                        // SC情報取得
                        L30332Biz.GetScInfo();
                        break;
                    case 2040:  // 目的編集通知
                    case 4140:  // 顔/目的紐づけ通知
                    case 4240:  // 受付詳細情報変更通知
                    case 4280:  // 新規お客様名変更操作
                    case 4360:  // メモ更新通知
                    case 4390:  // RFID更新通知

                        var rtt = elm.para.rttCd;
                        var targetTFloor = [];
                        $.each(L30332.GetChipElementRtt(rtt), function (elm) {

                            var target = this.getAttribute('data-floor-code');

                            if ($.inArray(target, targetTFloor) == -1) {
                                targetTFloor.push(target);
                            }
                        });
                        // 各フロアを更新する
                        for (var i = 0; i < targetTFloor.length ; i++) {
                            // フロアを更新
                            L30332Biz.GetTFloorCstmrInfo(targetTFloor[i]);
                        }
                        break;
                    case 4200:  // 来店通知の削除通知
                    case 4220:  // 来店通知の非通知通知
                        var rtt = elm.para.rttCd;
                        var kb = elm.para.deleteKb;
                        if (L30332Biz.isNullOrEmpty(rtt) == true || L30332Biz.isNullOrEmpty(kb) == true) {
                            return;
                        }

                        if (kb == "1") {
                            // 来店通知の削除/来店通知の非通知
                                // メインチップ
                                $.each(L30332.GetChipElementRtt(rtt), function (index, elm) {
                                    L30332.delChip(rtt, elm.getAttribute('data-chip-no'));
                                });
                        } else {
                            // 来店通知の削除取消/来店通知の非通知取消
                            L30332Biz.GetAllCstmrInfo();
                        }
                        L30336.load()
                        break;
                    case 4270:  // 作業報告通知

                        if (L30332Biz.isNullOrEmpty(elm.para.rttCd) == true ||
                            L30332Biz.isNullOrEmpty(elm.para.ChipNo) == true ||
                            L30332Biz.isNullOrEmpty(elm.para.reportKb) == true) {
                            return;
                        }

                        var rtt = elm.para.rttCd;
                        var ChipNo = elm.para.ChipNo;
                        var reportKb = parseInt(elm.para.reportKb);

                        switch (reportKb) {
                            case 0:  // 作業完了
                            case 1:  // 作業遅延
                            case 3:  // 作業完了(Watch)
                                $.each(L30332.GetChipElementRtt(rtt), function (elm) {
                                    L30337.setCheckWarning(rtt, this.getAttribute('data-chip-no'), reportKb + 1);
                                });
                                break;
                            case 2:  // 再呈茶指示
                                L30337.setCheckWarning(rtt, ChipNo, reportKb + 2);
                                break;
                        }
                        break;
                }
            })
        },

        /**
         * 顧客チップのイベント登録
         */
        setChipAction: function (selector) {

            // チップのD&Dイベントをbindする
            L30332.setChipDraggable($(selector));
            L30332.setChipDroppable($(selector));

            // チップのクリックイベントをbindする
            L30337.resetChipEvent();
        },

        /*
         * 同伴者の画像を取得する
         */
        getCompanion: function (obj) {

            var list = $(L3Common.formatString('.L30337-divCompanionList[data-id="{0}"][data-chip-no="{1}"]', obj.id, obj.chipNo));
            if (list.length > 0) {
                $(L3Common.formatString('.L30337-divCompanionList[data-id="{0}"][data-chip-no="{1}"]', obj.id, obj.chipNo)).remove();
            }

            var p = new $.Deferred()
            L3Common.getPartialView(L30332Model.Setting.Action.GetCompanionData,
                {
                    rttId: obj.id,
                    chipNo: obj.chipNo
                },
                function (response) {
                    // ajaxレスポンスがログイン画面の場合は
                    // ダイアログ表示してログイン画面へ遷移させる
                    if (L30332Biz.isLoginHTML(response)) {
                        alert(L30332Model.ErrMsg[21]);
                        L30332Biz.transitionToLogin();
                        return;
                    }
                    if (/L30337-imgCompanion/.test(response)) {
                        var images = $('body').append(response).find('img.L30337-imgCompanionIcon')
                        if (images.length > 0) {
                            images.draggable({
                                appendTo: 'body',
                                cursor: 'copy',
                                helper: 'clone',
                                scroll: false,
                                zIndex: 20,
                                distance: L30332Const.DRAG_DISTANCE,  // ドラッグ開始と判定するまでの移動量
                                start: function (event, ui) {

                                    // ドラッグ開始時にデータを記憶する
                                    L30337Model.draggingData.rttId = obj.id
                                    L30337Model.draggingData.chipNo = obj.chipNo
                                    L30337Model.draggingData.customerNo = $(event.target).data('customer-no')
                                    var dd = $(event.target)
                                    L30337Model.draggingData.areaCode = obj.areaCode
                                    L30337Model.draggingData.tableNo = obj.tableNo

                                },
                                stop: function (event, ui) {
                                    L30337Model.draggingData = {}
                                }
                            })
                            L30337.resetChipEvent()
                        }
                    }
                    p.resolve();
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    L30332Biz.aJaxErrData(L30332Model.ErrMsg[26]);
                    p.reject();
                });
            return p
        },

        /**
         * 顧客チップのドラッグイベント設定
         */
        setChipDraggable: function (selector) {
            selector.draggable({
                appendTo: 'body',
                cursor: 'move',
                helper: 'clone',
                scroll: false,
                distance: L30332Const.DRAG_DISTANCE,  // ドラッグ開始と判定するまでの移動量
                zIndex: 20,
                start: function (event, ui) {

                    // PUSH通知キュー監視停止
                    gPushQueue.StopMonitor();

                    // ドラッグ開始時にデータを記憶する
                    L30332.memChipDragStart(event.target);

                    //RFIDを持っている場合はアイコンをゴミ箱にする
                    if (L30337.getChipCustomAttributes($(event.target)).RFID) {
                        L30336.toDustBoxRFID()
                    }
                },
                stop: function (event, ui) {

                    // PUSH通知キュー監視開始
                    gPushQueue.StartMonitor();

                    //RFIDアイコンをもとに戻す
                    L30336.toLabelRFID()
                },
            });

            //$('.L30337-tag').draggable('destroy')
            $('.L30337-tag').draggable({
                appendTo: 'body',
                cursor: 'move',
                helper: 'clone',
                scroll: false,
                opacity: 0.5,
                distance: L30332Const.DRAG_DISTANCE,  // ドラッグ開始と判定するまでの移動量
                zIndex: 20,
                start: function (event, ui) {
                    // TODO: 付箋ドラッグ開始時処理
                    L30336.toDustBox()
                },
                stop: function (event, ui) {
                    L30336.toLabel()
                }
            })
        },

        /**
         * 顧客チップのクリックイベント(警告時)
         */
        onbtnChipClickWarning: function (id, chipno, type) {

            switch (type) {

                case L30337Const.WARNING_TYPE.C_COMPLETED:
                    // 作業完了報告
                    L30332Biz.SetWorkStatus(id, "0", "1", chipno);
                    break;

                case L30337Const.WARNING_TYPE.C_DELAYED:
                    // 作業遅延報告
                    L30332Biz.SetWorkStatus(id, "1", "0", chipno);
                    break;

                case L30337Const.WARNING_TYPE.C_TEA_TIME_FIRST:
                    //呈茶
                    //何もしない
                    break;

                case L30337Const.WARNING_TYPE.C_TEA_TIME:
                    // 再呈茶報告
                    L30332Biz.SetTeicyaResponce(id, chipno);
                    break;
            }

        },

        /**
         * 顧客チップのクリックイベント(詳細時)
         */
        onbtnChipClickDeatail: function (id, chipno, customerNo, type) {

            // ロードパネルを出す
            L3Common.Loading();

            // 詳細画面を表示する
            SC9L00243.Show(id, chipno, customerNo,
                "",
                "2", "2", "2", "2", "2", "2",
                L30332.detailLoadComp,
                L30332.detailRegist,
                L30332.detailCancel);
        },

        /**
         * 詳細画面のロードが終わった時の処理
         */
        detailLoadComp: function () {

            // ロードパネルを消す
            L3Common.LoadComplete();
        },

        /**
         * 詳細画面の登録ボタンが押された時の処理
         */
        detailRegist: function () {
            L30332.detailReStart();
        },

        /**
         * 詳細画面のキャンセルボタンが押された時の処理
         */
        detailCancel: function () {
            L30332.detailReStart();
        },

        /**
         * 詳細画面の復帰処理
         */
        detailReStart: function () {

            // お客様情報取得
            L30332Biz.GetAllCstmrInfo();

            // キューをクリアする
            gPushQueue.queueClear();

            // キューの監視を再開する
            gPushQueue.StartMonitor();

        },

        /**
         * SCのドラッグイベント設定
         */
        setScChipDraggable: function (selector) {

            $(selector).off('click');
            $(selector).on("click", L30332.onbtnScChip);

            selector.draggable({
                cursor: 'move',
                cancel: '.divScStatus, .divScRetTime',
                helper: function () {

                    var html = $('<div>').attr('class', 'ScDrags');

                    // 自分の要素を追加
                    var IsthisId = false;
                    var thisId = $(this).parents('.ScStaffChip').attr("id").replace("staff_", "");

                    // 選択分を追加
                    for (var i = 0; i < L30332Model.SCTarget.length ; i++) {
                        html.append($("#staff_" + L30332Model.SCTarget[i]).clone());
                        if (thisId == L30332Model.SCTarget[i]) {
                            IsthisId = true;
                        }
                    }

                    // 自分自身がいなかったら追加
                    if (IsthisId == false) {

                        // 選択状態にする
                        L30332.scSelect($(this).parents('.divScChip'), thisId);

                        // ドロップリストに追加する
                        html.append($(this).parents('.ScStaffChip').clone());
                    }

                    return html.css('width',  (L30332Model.SCTarget.length * 25) + 'px');;
                },
                scroll: false,
                zIndex: 20,
                distance: L30332Const.DRAG_DISTANCE,  // ドラッグ開始と判定するまでの移動量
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
        scSelect: function (obj, id) {

            if (obj.hasClass('ScSelect')) {

                // ターゲットから外す
                for (var i = 0; i < L30332Model.SCTarget.length ; i++) {
                    if (L30332Model.SCTarget[i] == id) {
                        L30332Model.SCTarget.splice(i, 1);
                    }
                }
                obj.removeClass('ScSelect');

            } else {

                // 選択したSCコードを保持
                L30332Model.SCTarget.push(id);

                obj.addClass('ScSelect');
            }
        },

        /**
         * SCチップの選択クリア
         */
        scSelectClear: function () {

            // ターゲットから外す
            for (var i = 0; i < L30332Model.SCTarget.length ; i++) {
                var tChildObj = $("#staff_" + L30332Model.SCTarget[i]).children('.divScChip');
                tChildObj.removeClass('ScSelect');
            }
            L30332Model.SCTarget = [];
        },
        
        /**
         * SCチップの選択リストア
         */
        scSelectRestore: function () {

            // ターゲットから外す
            for (var i = 0; i < L30332Model.SCTarget.length ; i++) {
                var tChildObj = $("#staff_" + L30332Model.SCTarget[i]).children('.divScChip');
                tChildObj.addClass('ScSelect');
            }
        },

        /**
         * SCチップのクリックイベント
         */
        onbtnScChip: function (event, ui) {

            // 指定した親要素を取得
            var tId = $(this).parents('.ScStaffChip').attr("id");
            var tChildObj = $(this).parent('.divScChip');
            L30332.scSelect(tChildObj, tId.replace("staff_", ""));
        },

        /**
         * SCチップのステータスイベント設定
         */
        setScChipStatusEvent: function (selector) {

            $(selector).on("click", L30332.onbtnScChipStatus);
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
            var paramObj = {
                syainCd: syainCd,
                actionKb: actionKb,
                ScModoriKb: modori,
                retTIme: time
            };

            L3Common.post(L30332Model.Setting.Action.SetScStatus,
                          paramObj,
                          function (data, textStatus, xhr) {
                              if (data != "0") {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[10]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {

                              // 不具合174_フォーム認証切れ検知除外対応
                              if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                  L30332Biz.aJaxErrAuthTimeout(textStatus);
                                  return;
                              }

                              // おもてなし-1115 対応
                              var errorObj = L3Common.createResponseLogObject("1115", paramObj, XMLHttpRequest);
                              Common.errorLog(JSON.stringify(errorObj));

                              L30332Biz.aJaxErr(L30332Model.ErrMsg[10], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /**
         * 外出戻り時間入力
         */
        openReturnTimeInputDlg: function (dfDate, dfTime) {
            var p = new $.Deferred()
            var dlg = SC9L30339.openUnSelectTimeDialog(
                '戻り時間入力',
                dfDate, dfTime,
                'キャンセル',
                '決定',
                function () {
                    p.reject()
                },
                function () {
                    var ret = SC9L30339.getUnSelectDateTimeValue();
                    L30332Model.outTime.dt = ret.dt;
                    L30332Model.outTime.tm = ret.tm;
                    p.resolve()
                },
                'drumroll', 15, 0, 0)
            return p
        },

        /**
         * ドロップイベント設定
         */
        setChipDroppable: function (selector) {
            selector.droppable({
                accept: '.L30337-divChip, .ScStaffChip, .ScDrags, .L30336-rfid, .L30336-memo, .divScName',
                greeedy: false,
                tolerance: 'pointer',
                drop: function (event, ui) {

                    if (ui.helper.hasClass('L30336-memo')) {
                        // TODO: メモ入力画面表示
                        var attrs = L30337.getChipCustomAttributes($(event.target))

                        if (attrs.chipType == '1') {
                            var id = attrs.id
                            var cstmr = attrs.mCustomerNo
                            var vcl = attrs.vehicleId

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
                            return
                        }
                        else {
                            return
                        }
                    }

                    //RFIDタグ割り付けポップアップ
                    if (ui.helper.hasClass('L30336-rfid')) {

                        var attr = L30337.getChipCustomAttributes($(event.target))

                        //対象のお客様チップがRFID割り当て済みであれば何もしない
                        //洗車目的ではない場合は何もしない
                        if (attr.RFID || (attr.const_PurposeCode_Wash != attr.PurposeCode)) {
                            return;
                        }

                        $.when(
                            // 
                            L30332Biz.ShowRFID(attr.id)

                        ).done(function (data) {

                            // ajaxレスポンスがログイン画面の場合は
                            // ダイアログ表示してログイン画面へ遷移させる
                            if (L30332Biz.isLoginHTML(data)) {
                                alert(L30332Model.ErrMsg[21]);
                                L30332Biz.transitionToLogin();
                                return;
                            }

                            if (data == 1) {
                                //割り当て可能タグなし
                                L30332Biz.aJaxErrData(L30332Model.ErrMsg[16]);
                                return;
                            } else if (data == -1) {
                                L30332Biz.aJaxErrData(L30332Model.ErrMsg[17]);
                                return;
                            }
                            else if (data == -2)
                            {
                                L30332Biz.aJaxErrData(L30332Model.ErrMsg[18]);
                                return;
                            }

                            $("body").append(data);

                            L30918.openRFIDDialog(
                                "RFタグ割り付け",
                                function (mjTagInfo) {
                                    //RFID登録処理
                                    var ret = L3Common.post(L30332Model.Setting.Action.UPDATE_RFID,
                                    {
                                        cdRtt: attr.id,
                                        mjTagInfo: mjTagInfo
                                    });
                                    ret.done(function (data) {
                                        if (data == -1) {
                                            //エラー
                                            L30332Biz.aJaxErrData(L30332Model.ErrMsg[14]);
                                        }
                                    }).fail(function (XMLHttpRequest, textStatus, errorThrown) {
                                        // 不具合174_フォーム認証切れ検知除外対応
                                        if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                            L30332Biz.aJaxErrAuthTimeout(textStatus);
                                            return;
                                        }
                                        L30332Biz.aJaxErr(L30332Model.ErrMsg[25], XMLHttpRequest, textStatus, errorThrown);
                                    })

                                },
                                function () {
                                    L30918Biz.closeRFIDDlg();

                                }
                            );
                        }).fail(function (XMLHttpRequest, textStatus, errorThrown) {
                            L30332Biz.aJaxErr(L30332Model.ErrMsg[24], XMLHttpRequest, textStatus, errorThrown);
                        })

                        return;
                    }

                    // お客様チップにドロップされた時の処理
                    L30332.setChipDroped(event, ui);
                    L30332Model.DragMode = 'Move'

                    event.stopPropagation();
                },
                over: function (event, ui) {
                    if (L30337Model.draggingData.rttId == $(event.target).data('id') &&
                        L30337Model.draggingData.chipkb == L30332Const.C_CHIP_COPY) {
                        L30332Model.DragMode = 'Merge'
                    }
                },
                out: function (event, ui) {
                    L30332Model.DragMode = 'Move'
                }
            });
        },

        // お客様チップにドロップされた時の処理
        setChipDroped: function (event, ui) {

            // ターゲット
            var attr = L30337.getChipCustomAttributes($(event.target))

            if (ui.helper.hasClass('L30337-divChip')) {

                var wId = L30337Model.draggingData.rttId;                         // 来店通知
                var wNo = L30337Model.draggingData.chipNo;                        // チップNo
                var wOrgTFloor = L30337Model.draggingData.floorCd;                // 移動前フロアコード
                var wOrgTFloorKb = L30337Model.draggingData.floorKb;              // 移動前フロア区分
                var wOrgTArea = L30337Model.draggingData.areaCd;                  // 移動前エリアコード

                // 一時保存
                L30332Model.DragChipData = {
                    id: wId, no: wNo,
                    orgTFloor: wOrgTFloor, orgTFloorKb: wOrgTFloorKb, orgTArea: wOrgTArea,
                    dstTFloor: attr.floorCode, dstTArea: attr.areaCode,
                }

                // ドロップされた側がメインで同じ来店通知IDの時
                if (L30332Model.DragMode == 'Merge' &&
                    attr.chipType == '1' &&
                    L30337Model.draggingData.chipkb == '2' &&
                    attr.id == L30337Model.draggingData.rttId) {


                    var dlg = $('#L30332-confirm-dialog').dialog({
                        dialogClass: 'L30332-dialog-frame',
                        title: 'Confirm',
                        resizable: false,
                        height: 'auto',
                        width: 400,
                        modal: true,
                        buttons: {
                            'いいえ': function () {
                                if (L30332Model.DragChipData.orgTFloor != L30332Model.DragChipData.dstTFloor) {
                                    // チップを移動する
                                    L30332Biz.SetMoveVisitor(L30332Model.DragChipData.id,
                                                             L30332Model.DragChipData.no,
                                                             L30332Model.DragChipData.orgTFloor,
                                                             L30332Model.DragChipData.orgTFloorKb,
                                                             L30332Model.DragChipData.orgTArea,
                                                             L30332Model.DragChipData.orgTAreaKb,
                                                             L30332Model.DragChipData.dstTFloor,
                                                             L30332Model.DragChipData.dstTFloorKb,
                                                             L30332Model.DragChipData.dstTArea,
                                                             L30332Model.DragChipData.dstTAreaKb,
                                                             "0", null, null);
                                }
                                $(this).dialog('close');
                            },
                            'はい': function () {
                                // チップを統合する
                                L30332Biz.SetMergeChip(L30337Model.draggingData.rttId, L30337Model.draggingData.chipNo, attr.cutomerNo, attr.floorCode, attr.areaCode, L30337Model.draggingData.tableNo)
                                $(this).dialog('close');
                            }
                        }
                    });

                }
            } else {
                // SC紐づけ
                var scCode = L30332Model.DragScData.ScCode;
                L30332Biz.SetStaffBind(attr.id, L30332Model.SCTarget);
                L30332.scSelectClear();
            }
        },

        // ドラッグスタートした時に337Modelに入れ込む
        memChipDragStart: function (target) {

            //L337のモデルをセット
            L30332Model.drgData = L30337.getChipCustomAttributes($(target));

            L30337Model.draggingData.chipkb = L30332.GetChipParameter(target, 'data-chip-type');
            L30337Model.draggingData.rttId = L30332.GetChipParameter(target, 'data-id');
            L30337Model.draggingData.chipNo = L30332.GetChipParameter(target, 'data-chip-no');
            L30337Model.draggingData.floorCd = L30332.GetChipParameter(target, 'data-floor-code');
            L30337Model.draggingData.floorKb = L30332.GetChipParameter(target, 'data-floor-kb');
            L30337Model.draggingData.areaCd = L30332.GetChipParameter(target, 'data-area-code');
            L30337Model.draggingData.areaKb = L30332.GetChipParameter(target, 'data-area-kb');
            L30337Model.draggingData.cstmrId = L30332.GetChipParameter(target, 'data-customer-no');
            L30337Model.draggingData.scCd = L30332.GetChipParameter(target, 'data-sc-code');
            L30337Model.draggingData.mCustomerNo = L30332.GetChipParameter(target, 'data-mcustomer-no');
            L30337Model.draggingData.vehicleId = L30332.GetChipParameter(target, 'data-vehicle-id');
            L30337Model.draggingData.RFIDlink = L30332.GetChipParameter(target,  'data-rfid-liked-datetime');
            L30337Model.draggingData.PurposeCode = L30332.GetChipParameter(target,  'data-purposecode');
            L30337Model.draggingData.workcomp = L30332.GetChipParameter(target,  'data-workcomp');
            L30337Model.draggingData.tableNo = L30332.GetChipParameter(target, 'data-table-no');

            // コピーチップ表示を消す
            L30332.delCompanion(L30337Model.draggingData.rttId, L30337Model.draggingData.chipNo);

        },

        GetChipParameter: function (selector, targetId) {

            if (L3Common.isNullOrEmpty(selector))
                return '';
            return selector.getAttribute(targetId);
        },

        // SCエリア切替
        onbtnScArea: function () {
            var right = $("#scArea").css("right").replace("px", "");
            if (right >= 0) {
                // SCエリアを閉じる
                $("#scArea").animate({ "right": "-240px" }, "fast",
                    function () {
                        L30332.changeDisp("#ScAreaList", false);
                        L30332.changeDisp(".ScScrollUp", false);
                        L30332.changeDisp(".ScScrollDown", false);

                    });
            } else {
                // SCエリアを開く
                $("#scArea").animate({ "right": "0px" }, "fast");
                L30332.changeDisp("#ScTitle", true);
                L30332.changeDisp("#ScAreaList", true);
                L30332.dispScroll($("#ScAreaList")[0], '.ScScrollUp', '.ScScrollDown');

            }
        },

        // 表示切替
        changeDisp: function (dom, flag) {
            if (flag) {
                $(dom).css("display", "");
            } else {
                $(dom).css("display", "none");
            }
        },

        // 表示切替(DOM指定)
        changeDispDom: function (dom, flag) {
            if (flag) {
                $(dom).show()
            } else {
                $(dom).hide()
            }
        },
        //下スクロールボタン表示判定
        judgeDispArrowDown: function (tFloorChipArea) {

            // スクロールされたピクセル数
            var scroll = tFloorChipArea.scrollTop;
            // スクロール範囲の最大のピクセル数
            var range = tFloorChipArea.scrollHeight - tFloorChipArea.offsetHeight;
            if (range <= scroll) {
                return false;
            } else {
                return true;
            }
        },

        // 対象のフロアをスクロール
        onbtnScroll: function (tFloor, move) {
            var obj = L30332.GetTFloorChipId(tFloor);
            if (obj != null && obj != undefined) {
                obj.animate({ scrollTop: (obj.scrollTop() + move) }, "fast");
                L30332.delTFloorCompanion(tFloor);
            }
        },

        // スクロールバーの制御
        dispScroll: function (obj, up, down) {

            if (obj == undefined || obj == null) {
                return;
            }

            // スクロールされたピクセル数
            var scroll = obj.scrollTop;
            // スクロール範囲の最大のピクセル数
            var range = obj.scrollHeight - obj.offsetHeight;

            if (scroll >= range) {
                L30332.changeDispDom($(obj).siblings(down), false);
            }
            if (scroll == 0) {
                L30332.changeDispDom($(obj).siblings(up), false);
            }
            if (scroll != 0) {
                L30332.changeDispDom($(obj).siblings(up), true);
            }
            if (scroll < range) {
                L30332.changeDispDom($(obj).siblings(down), true);
            }
        },

        
        /**
         * 子ウインドウからクローズに呼び出される処理
         * @param {bool} updated - 更新フラグ
         */
        closePopup: function (updated) {
            L3Common.closePopup(L30332.POPUP);
            gPushQueue.StartMonitor();
        },
        
        /**
         * 検索ボタンコールバック関数
         */
        searchStart: function (type, keyword) {

            if (jQuery.trim(keyword) == "") {
                L30332.searchClear(true);
                return;
            }

            L30332.searchClear(false);

            // 検索リスト取得
            L30332Biz.GetSearchResult(type, keyword);
        },
        
        /**
         * 検索クリアボタンコールバック関数
         */
        searchClear: function (searchClear) {

            // 検索結果クリア
            L30337.setSearch(L30336Model.SearchCustomerInfo.rttId,
                             L30336Model.SearchCustomerInfo.chipNo, false);

            // 検索キャンセル
            if (searchClear != false) {
                //SessionStorage情報クリア
                L3Common.clearSessionStorage();

                L30336.setSearchClear();
            }
        },
        
        /**
         * チップを点灯
         */
        setSearch: function (rtt, chipNo) {

            // チップを点灯
            L30337.setSearch(rtt, chipNo, true);
        },

        /**
         * 検索結果選択
         */
        searchSelect: function (aMode, aKeyWord, data) {
            
            // 対象フロアが表示されている
            var IsTargetTFloor = false;
            $('.TFloorArea').each(function (aIndex, aElement) {
                var chip = $(aElement);
                var tFloor = chip.data('kbtFloor');
                if (tFloor == data.floorCd)
                    IsTargetTFloor = true;
            });

            // 検索対象
            L30336Model.SearchCustomerInfo = {
                rttId: data.rttid,
                chipNo: data.chipNo,
                floorCd: data.floorCd,
                url: data.url
            };

            // 対象チップ検索.
            var cnt = 0;
            $('.L30337-divChip').each(function (aIndex, aElement) {
                
                var chip = $(aElement);
                var id = chip.data('id');
                var chipNo = chip.data('chip-no');
                if (id == data.rttid && chipNo == data.chipNo) {
                    // 対象チップを点灯させる
                    L30332.setSearch(L30336Model.SearchCustomerInfo.rttId,
                                     L30336Model.SearchCustomerInfo.chipNo);

                    // チップ位置までスクロール
                    L30332.scrollChipPosition($(L30332.GetChipElementChip(L30336Model.SearchCustomerInfo.rttId,
                                            L30336Model.SearchCustomerInfo.chipNo)));

                    cnt ++;
                }
            });

            if (cnt == 0) {
                // データが0件の時
                //対象データのある画面へ遷移

                //検索顧客情報をSessionStorageに格納
                L3Common.setSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_RTT, data.rttid);     //来店通知ID
                L3Common.setSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_CHIPNO, data.chipNo); //チップNO

                //画面遷移
                window.location.href = data.url;
            }
        },

        /* 選択されたチップ位置までスクロール */
        scrollChipPosition: function ($selectChip) {
            //チップをラップする要素
            var $chipWrap = $selectChip.parent();
            //エリア表示部本体
            var $chipArea = $chipWrap.parent();
            //エリア表示部スクロール量
            var aS = $chipArea.scrollTop();
            //エリア表示部高さ
            var aH = $chipArea.height();
            //チップ高さ
            var cH = $chipWrap.height();
            //チップの位置(表示部より上、または表示中 : 表示部より下)
            var position = (aH > $chipWrap.position().top) ? aS + $chipWrap.position().top : $chipWrap.position().top;

            //スクロール位置分岐 パターン( 表示部より上 : 上に見切れ : 表示中 : 表示部より下、下に見切れ )
            var scrollParam = (aS > (position + cH)) ? position
                                : (aS > position) ? position
                                : ((aS + aH) > (position + cH)) ? aS : position;
            //スクロール実行
            $chipArea.scrollTop(scrollParam);
        },
        /**
         * RFIDへのドロップ処理
         */
        onRFIDDrop: function (event) {

           
            //チップにRFIDが付与されていない場合は処理を行わない
            var attr = L30337.getCustomAttributes(L30337Model.draggingData.rttId, L30337Model.draggingData.chipNo)


            if (!attr.RFID) {
                return;
            }


            L3Common.openDialog(
                'RFID紐づけ解除確認',
                'RFIDの紐づけを解除します。<br>よろしいですか？',
                function () {
                    var ret = L3Common.post(L30332Model.Setting.Action.DELETE_RFID,
                        {
                            cdRtt: L30337Model.draggingData.rttId
                        });

                    ret.done(function (data) {

                        if (data == -1) {
                            //エラー
                            L30332Biz.aJaxErrData(L30332Model.ErrMsg[15]);
                        }

                    }).fail(function (XMLHttpRequest, textStatus, errorThrown) {
                        // 不具合174_フォーム認証切れ検知除外対応
                        if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                            L30332Biz.aJaxErrAuthTimeout(textStatus);
                            return;
                        }
                        L30332Biz.aJaxErr(L30332Model.ErrMsg[27], XMLHttpRequest, textStatus, errorThrown);
                    });

                    
                },
                function (data) {
                }
            )

        }
    };

    /**
     * ビジネスロジック
     * @typedef {object} L30332Biz
     * @constructor
     */
    L30332Biz = {

        isNullOrEmpty: function (obj) {

            if (obj == undefined || obj == null) {
                return true;
            } else {
                return false;
            }
        },

        /* 全顧客情報を取得する */
        GetAllCstmrInfo: function (callback) {
            var dfd = $.Deferred();

            L3Common.getPartialView(L30332Model.Setting.Action.GetAllCstmr, {},
                         function (data, textStatus, xhr) {
                             try {
                                 // ajaxレスポンスがログイン画面の場合は
                                 // ダイアログ表示してログイン画面へ遷移させる
                                 if (L30332Biz.isLoginHTML(data)) {
                                     alert(L30332Model.ErrMsg[21]);
                                     L30332Biz.transitionToLogin();
                                     return;
                                 }
                                 var xml = $.parseHTML(data.trim());
                                 if (xml != null) {
                                     $(xml).find(".TFloorChipArea").each(function (index, elm) {
                                         L30332.TFloorRefresh(this);
                                     });

                                     L30332.setChipAction(L30332Const.CSTMR_CHIP);
                                 }
                                 if ($.isFunction(callback)) {
                                     callback();
                                 }
                                 dfd.resolve();
                             } catch (e) { dfd.reject(); }
                         },

                         function (XMLHttpRequest, textStatus, errorThrown) {
                             if ($.isFunction(callback)) {
                                 callback();
                             }
                             L30332Biz.aJaxErrDataNoDialog(L30332Model.ErrMsg[0] + "(All)", XMLHttpRequest, textStatus, errorThrown,
                                 L30332Model.Setting.Action.GetAllCstmr, "");
                             dfd.reject();
                         });
            return dfd.promise();
        },

        /* フロア単位の顧客情報を取得する */
        GetTFloorCstmrInfo: function (aTFloor) {

            L3Common.getPartialView(L30332Model.Setting.Action.GetTFloorCstmr, { cdTFloor: aTFloor },
                          function (data, textStatus, xhr) {
                              try {
                                  // ajaxレスポンスがログイン画面の場合は
                                  // ダイアログ表示してログイン画面へ遷移させる
                                  if (L30332Biz.isLoginHTML(data)) {
                                      alert(L30332Model.ErrMsg[21]);
                                      L30332Biz.transitionToLogin();
                                      return;
                                  }
                                  var xml = $.parseHTML(data.trim());
                                  if (xml != null) {
                                      $(xml).find(".TFloorChipArea").each(function (index, elm) {
                                          L30332.TFloorRefresh(this);
                                      });
                                      L30332.setChipAction(L30332Const.CSTMR_CHIP);
                                  }
                              } catch (e) { }
                          },

                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErrDataNoDialog(L30332Model.ErrMsg[0] + "(" + aTFloor + ")", XMLHttpRequest, textStatus, errorThrown,
                                  L30332Model.Setting.Action.GetTFloorCstmr, "cdTFloor=" + aTFloor);
                          });
        },

        /* (不到達メソッド)来店単位の顧客情報を取得する */
        GetRttCstmrInfo: function (aRtt) {

            L3Common.getPartialView(L30332Model.Setting.Action.GetRttCstmr, { rttId: rtt },
                          function (data, textStatus, xhr) {

                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErrDataNoDialog(L30332Model.ErrMsg[0] + "(" + aRtt + ")", XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* (不到達メソッド)来店単位の顧客情報を取得する */
        GetRttCstmrPic: function (aRtt) {

            L3Common.getPartialView(L30332Model.Setting.Action.GetRttCstmrFloor, { rttId: aRtt },
                          function (data, textStatus, xhr) {

                              var xml = $.parseHTML(data.trim());
                              if (xml != null) {
                                  $(xml).find(".TFloorChipArea").each(function (index, elm) {
                                      L30332.TchipRefresh(this);
                                  });
                              }
                              L30332.setChipAction(L30332Const.CSTMR_CHIP);

                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErrDataNoDialog(L30332Model.ErrMsg[0] + "(" + aRtt + ")", XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* (不到達メソッド)チップ単位の顧客情報を取得する */
        GetChipCstmrInfo: function (aRtt, aNoChip) {

            L3Common.getPartialView(L30332Model.Setting.Action.GetChipCstmr, { rttId: rtt, noChip: aNoChip },
                          function (data, textStatus, xhr) {
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErrDataNoDialog(L30332Model.ErrMsg[0] + "(" + aRtt + "," + aNoChip + ")", XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* スタッフの情報を取得する */
        GetScInfo: function () {

            return L3Common.getPartialView(L30332Model.Setting.Action.GetSc, {},
                          function (data, textStatus, xhr) {
                              // ajaxレスポンスがログイン画面の場合は
                              // ダイアログ表示してログイン画面へ遷移させる
                              if (L30332Biz.isLoginHTML(data)) {
                                  alert(L30332Model.ErrMsg[21]);
                                  L30332Biz.transitionToLogin();
                                  return;
                              }
                              L30332.SCRefresh(data);
                              L30332.setScChipDraggable($(L30332Const.SC_CHIP));
                              L30332.setScChipStatusEvent($(L30332Const.SC_STATUS));
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              if (textStatus === L30332Const.ERROR_TYPE.TIMEOUT) {
                                  L30332Biz.aJaxErr2(L30332Model.ErrMsg[19], L30332Model.ErrMsg[1], XMLHttpRequest, textStatus, errorThrown,
                                     L30332Model.Setting.Action.GetSc, {}, L3Const2.MESSAGE.INFO);
                              } else {
                                  L30332Biz.aJaxErrDataNoDialog(L30332Model.ErrMsg[1], XMLHttpRequest, textStatus, errorThrown,
                                     L30332Model.Setting.Action.GetSc, "");
                              }
                          });
        },

        /* お客様位置を登録する */
        SetMoveVisitor: function (aRttid, aChipNo, aOrgTFloor, aOrgTFloorKb, aOrgTArea, aOrgTAreaKb, aDstTFloor, aDstTFloorKb, aDstTArea, aDstTAreaKb, aFlgTaiten, aDtOutTime, aTmOutTime, aChipType) {

            var msg = L30332Model.ErrMsg[2];                      // お客様位置情報の登録に失敗しました
            var url = L30332Model.Setting.Action.SetVisitorMove;
            //おもてなし-1134対応
            var param = {
                data:{
                    rttid: aRttid,
                    chipNo: aChipNo,
                    orgTFloor: aOrgTFloor, orgTFloorKb: aOrgTFloorKb, orgTArea: aOrgTArea, orgTAreaKb: aOrgTAreaKb,
                    dstTFloor: aDstTFloor, dstTFloorKb: aDstTFloorKb, dstTArea: aDstTArea, dstTAreaKb: aDstTAreaKb,
                    flgGaisyutu: aFlgTaiten,
                    dtOutTime: aDtOutTime, tmOutTime: aTmOutTime,
                    chipType: aChipType
                }
            };

            L3Common.post(url, param,
                function (data, textStatus, xhr) {
                    if (data == -2) {
                        // エラーダイアログとログ出力
                        L30332Biz.aJaxReturnCodeErr(L30332Model.ErrMsg[28], L30332Model.ErrMsg[28], data, xhr, textStatus, url, param, L3Const2.MESSAGE.ERR);
                    }
                    // 共通エラー処理の呼び出し
                    if (data == -1) {
                        L30332Biz.aJaxReturnCodeErr(msg, msg, data, xhr, textStatus, url, param, L3Const2.MESSAGE.ERR);
                    }
                },
                function (XMLHttpRequest, textStatus, errorThrown) {
                    // 不具合174_フォーム認証切れ検知除外対応
                    if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                        L30332Biz.aJaxErrAuthTimeout(textStatus);
                        return;
                    }
                    L30332Biz.aJaxErr2(msg, msg, XMLHttpRequest, textStatus, errorThrown, url, param, L3Const2.MESSAGE.ERR);
                });
        },

        /* お客様を退店登録する */
        SetTaitenVisitor: function (aRttid, aChipNo, aChipKb, aCstmrId) {
            var url = L30332Model.Setting.Action.SetVisitorTaiten;
            var param = {
                rttid: aRttid,
                chipNo: aChipNo,
                chipkb: aChipKb,
                cstmrId: aCstmrId
            };
            var postFunc = function () {
                L3Common.post(url,param,
                    function (data, textStatus, xhr) {

                        switch (data) {
                            case "0001":     // DBエラー
                                L30332Biz.aJaxErrDataNoLog(L30332Model.ErrMsg[3]);
                                break;
                            case "0002":     // 受付未完了エラー
                                L30332Biz.aJaxErrDataNoLog(L30332Model.ErrMsg[13]);
                                break;
                        }
                    },
                    function (XMLHttpRequest, textStatus, errorThrown) {
                        var logMsg = L30332Model.ErrMsg[3];
                        var dialogMsg = L30332Model.ErrMsg[3];
                        var logLevel = L3Const2.MESSAGE.ERR;
                        // 不具合174_フォーム認証切れ検知除外対応
                        if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                            L30332Biz.aJaxErrAuthTimeout(textStatus);
                            return;
                        }
                        if (textStatus === L30332Const.ERROR_TYPE.TIMEOUT)
                        {
                            dialogMsg = L30332Model.ErrMsg[19];
                            logLevel = L3Const2.MESSAGE.INFO;
                        }
                        L30332Biz.aJaxErr2(dialogMsg, logMsg, XMLHttpRequest, textStatus, errorThrown, url, param, logLevel);
                    });
            }

            // メインチップのみ洗車枠の解放処理をする
            if (aChipKb == "1" )
            {
                var p = L3Common.post(L30332Model.Setting.Action.GetFreeWash,
                    {
                        rttId: aRttid
                    })
                p.done(function (washNo) {

                    // 受付未完了
                    if (washNo == -2) {
                        L30332Biz.aJaxErrDataNoLog(L30332Model.ErrMsg[13]);
                    }
                    // 洗車枠なし
                    else if (washNo < 0 || L30332Model.washManage == "0"
                            || (L30332Model.washManage == "2" && L30337Model.draggingData.PurposeCode == "20")) {
                        // 洗車無し
                        // 洗車管理有無区分が0: なしの時
                        // 洗車管理有無区分が2: セルフ且つ、来店目的コードが20: 洗車の時
                        postFunc()
                    }
                    else {
                        L3Common.openDialog('洗車キャンセル確認', '未完了の洗車予約が存在します。<br>予約をキャンセルしますか？',
                            function () {
                                L3Common.post(L30332Model.Setting.Action.SetCancelWash,
                                    {
                                        rttId: aRttid
                                    },
                                    function () {
                                        postFunc()
                                    },
                                    function (XMLHttpRequest, textStatus, errorThrown) {
                                        // 不具合174_フォーム認証切れ検知除外対応
                                        if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                            L30332Biz.aJaxErrAuthTimeout(textStatus);
                                            return;
                                        }
                                        L30332Biz.aJaxErr(L30332Model.ErrMsg[23], XMLHttpRequest, textStatus, errorThrown);
                                    })
                            },
                            function () {
                            },
                            true)
                    }
                }).fail(function (XMLHttpRequest, textStatus, errorThrown) {
                    // 不具合174_フォーム認証切れ検知除外対応
                    if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                        L30332Biz.aJaxErrAuthTimeout(textStatus);
                        return;
                    }
                    L30332Biz.aJaxErr(L30332Model.ErrMsg[22], XMLHttpRequest, textStatus, errorThrown);
                })
            } else {
                postFunc()
            }
        },

        /* SCをお客様に紐づける */
        SetStaffBind: function (arttId, aScId) {

            L3Common.post(L30332Model.Setting.Action.SetScStaffBind,
                          {
                              rttId: arttId,
                              scId: aScId
                          },
                          function (data, textStatus, xhr) {
                              if (data != "0") {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[4]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              // 不具合174_フォーム認証切れ検知除外対応
                              if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                  L30332Biz.aJaxErrAuthTimeout(textStatus);
                                  return;
                              }
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[4], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* SCをお客様に紐づを解除する */
        SetStaffUnbind: function (arttId) {

            L3Common.post(L30332Model.Setting.Action.SetScStaffUnBind,
                          {
                              rttId: arttId
                          },
                          function (data, textStatus, xhr) {
                              if (data != "0") {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[5]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              // 不具合174_フォーム認証切れ検知除外対応
                              if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                  L30332Biz.aJaxErrAuthTimeout(textStatus);
                                  return;
                              }
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[5], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* 作業報告登録 */
        SetWorkStatus: function (arttId, adelay, acomp, achipno) {

            var url = L30332Model.Setting.Action.SetWorkStatus;
            var param = {
                rttId: arttId,
                delay: adelay,
                comp: acomp,
                chipno: achipno
            };

            L3Common.post(url,
                          param,
                          function (data, textStatus, xhr) {
                              if (data != "0") {
                                  var dialogMsg = '';
                                  var logMsg =  L30332Model.ErrMsg[6];
                                  var logLevel = 0;

                                  if (data == L30332Const.RESULT_CODE.DB_DUPLICATE.toString()) {
                                      dialogMsg = L30332Model.ErrMsg[20];
                                      logLevel = L3Const2.MESSAGE.INFO;
                                  } else {
                                      dialogMsg = L30332Model.ErrMsg[6];
                                      logLevel = L3Const2.MESSAGE.ERR;
                                  }

                                  // 共通エラー処理の呼び出し
                                  L30332Biz.aJaxReturnCodeErr(dialogMsg, logMsg, data, xhr, textStatus, url, param, logLevel);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              // 不具合174_フォーム認証切れ検知除外対応
                              if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                  L30332Biz.aJaxErrAuthTimeout(textStatus);
                                  return;
                              }
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[6], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* チップをコピーする */
        SetCopyChip: function (rttId, chipNo, cstmrId, atFloor, areaCd, tableNo) {

            L3Common.post(L30332Model.Setting.Action.SetCopyChip,
                          {
                              rttId: rttId,
                              chipNo: chipNo,
                              cstmrId: cstmrId,
                              tFloor: atFloor,
                              areaCd: areaCd,
                              tableNo: tableNo
                          },
                          function (data, textStatus, xhr) {
                              if (data == -1) {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[7]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              // 不具合174_フォーム認証切れ検知除外対応
                              if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                  L30332Biz.aJaxErrAuthTimeout(textStatus);
                                  return;
                              }
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[7], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* チップを統合する */
        SetMergeChip: function (rttId, chipNo, cstmrId, atFloor, areaCd, tableNo) {

            var param = {
                rttId: rttId,
                chipNo: chipNo,
                cstmrId: cstmrId,
                tFloor: atFloor,
                areaCd: areaCd,
                tableNo: tableNo
            }

            L3Common.post(L30332Model.Setting.Action.SetMergeChip, param,
                          function (data, textStatus, xhr) {
                              if (data == -2) {
                                  // エラーダイアログとログ出力
                                  L30332Biz.aJaxReturnCodeErr(L30332Model.ErrMsg[28], L30332Model.ErrMsg[28], data, xhr, textStatus, L30332Model.Setting.Action.SetMergeChip, param, L3Const2.MESSAGE.ERR);
                              }
                              else if (data == -1) {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[8]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              // 不具合174_フォーム認証切れ検知除外対応
                              if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                  L30332Biz.aJaxErrAuthTimeout(textStatus);
                                  return;
                              }
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[8], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* 再呈茶 */
        SetTeicyaResponce: function (rttId, chipNo) {

            var url = L30332Model.Setting.Action.SetTeicyaResponce;
            var param = {
                rttId: rttId,
                chipNo: chipNo,
            };

            L3Common.post(url,
                          param,
                          function (data, textStatus, xhr) {
                              if (data == -1) {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[9]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              var dialogMsg = "";
                              var logLevel = 0;

                              // 不具合174_フォーム認証切れ検知除外対応
                              if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                                  L30332Biz.aJaxErrAuthTimeout(textStatus);
                                  return;
                              }

                              if (textStatus === L30332Const.ERROR_TYPE.TIMEOUT) {
                                  dialogMsg = L30332Model.ErrMsg[19];
                                  logLevel = L3Const2.MESSAGE.INFO;
                              } else {
                                  dialogMsg = L30332Model.ErrMsg[9];
                                  logLevel = L3Const2.MESSAGE.ERR;

                              }

                              // 共通エラー処理の呼び出し
                              L30332Biz.aJaxErr2(dialogMsg, L30332Model.ErrMsg[9], XMLHttpRequest, textStatus, errorThrown, url, param, logLevel);
                          });
        },

        /* お客様検索 */
        GetSearchResult: function (aMode, aKeyWord) {
            L3Common.Loading();
            L30336.setSearch(aKeyWord);
            L3Common.getPartialView(L30332Model.Setting.Action.GetSearchResult,
                          {
                              mode: aMode,
                              keyWord: aKeyWord,
                          },
                          function (data, textStatus, xhr) {
                              // ajaxレスポンスがログイン画面の場合は
                              // ダイアログ表示してログイン画面へ遷移させる
                              if (L30332Biz.isLoginHTML(data)) {
                                  alert(L30332Model.ErrMsg[21]);
                                  L30332Biz.transitionToLogin();
                                  return;
                              }
                              // データが0件の時
                              if (data == -1) {
                                  L3Common.ErrDailog("お客様検索に失敗しました");
                                  // 検索キャンセル
                                  L30336.setSearchClear();
                              } else if (data == 0) {
                                  // データが0件の時
                                  L3Common.ErrDailog("該当する情報が存在しません");
                                  // 検索キャンセル
                                  L30336.setSearchClear();
                              } else if (data.CdRtt != undefined) {
                                  // データが1件の時
                                  var obj = {
                                      rttid: data.CdRtt,
                                      chipNo: data.NoRchip,
                                      floorCd: data.CdTFloor,
                                      url: data.Url
                                  };
                                  L30332.searchSelect(aMode, aKeyWord, obj);
                              } else {
                                  $("body").append(data);

                                  L30342.openSearchDialog(
                                      "お客様エリア検索",
                                      function (data) {

                                          // データが1件の時
                                          var obj = {
                                              rttid: data.rttid,
                                              chipNo: data.chipNo,
                                              floorCd: data.floorCd,
                                              url: data.url
                                          };
                                          L30332.searchSelect(aMode, aKeyWord, obj);
                                      },
                                      function () {
                                          // 検索状態解除
                                          L30332.searchClear();
                                          // ダイアログを消す
                                          L30342Biz.closeSearchDlg();
                                          // 検索キャンセル
                                          L30336.setSearchClear();
                                      });
                              }
                              L3Common.LoadComplete();
        },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[11], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /**
         * SessionStorageを確認
         */
        CheckSessionCondition: function () {
            //SessionStorage内をキャッシュ
            var sessionObj = L30332Biz.GetSessionObject();

            //検索条件があるか判別
            if (sessionObj.searchType == null || sessionObj.searchType == undefined) return;

            //検索条件を入力
            $("#L30336_SearchText").val(sessionObj.searchValue);

            //検索対象ボタンを活性させる
            L30336._changeSearchBtn(parseInt(sessionObj.searchType));

            //アクセスが検索遷移であるか判別(来店通知ID有無)
            if (sessionObj.rttId) {
                //該当データ存在チェック
                var targetElm = L30332.GetChipElementChip(sessionObj.rttId, sessionObj.chipNo);

                //該当データがない場合、検索遷移失敗処理
                if (!targetElm.length) {
                    L30332Biz.FailSearchTrans();
                    return;
                }

                //検索状態へ移行
                L30332Biz.SetSessionSearch(sessionObj);

                //対象のチップをハイライト
                L30332.searchSelect(sessionObj.searchType,
                                    sessionObj.searchValue,
                                    L30332Biz.ReplaceSessionObject(sessionObj));

                //検索に利用した来店通知IDとチップNoを削除
                L3Common.delSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_RTT);
                L3Common.delSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_CHIPNO);

            }
        },

        /**
         * SessionStorage取得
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
         * SessionStorageオブジェクトのプロパティを処理用に変更 
         *　@param {object} sObj - SessionStorageから受け取った情報
         */
        ReplaceSessionObject: function (sObj) {
            return {
                rttid: sObj.rttId,
                chipNo: sObj.chipNo,
                floorCd: sObj.floorCd,
                url: location.pathname + location.search
            };
        },

        /**
         * SessionStorage検索実行時
         *　@param {object} sObj - SessionStorageから受け取った情報
         */
        SetSessionSearch: function (sObj) {

            //検索対象ボタンを活性させる
            L30336._changeSearchBtn(parseInt(sObj.searchType));

            //検索状態画面に変更
            L30336.setSearch(sObj.searchValue);

        },

        /**
         * RFID画面取得
         */
        ShowRFID: function (cd_rtt) {
            var p = L3Common.getPartialView(L30332Model.Setting.Action.SHOW_RFID,
                {
                    rttId:cd_rtt
                });
                
            return p;
        },

        /**
         * RFID削除
         */
        DeleteRFID: function (cd_rtt) {

            var ret = L3Common.post(L30332Model.Setting.Action.DELETE_RFID,
                {
                    cdRtt: cd_rtt
                });

            ret.done(function (data) {

                if (data == -1) {
                    //エラー
                    L30332Biz.aJaxErrData(L30332Model.ErrMsg['MSG30333016']);
                }

            });
            ret.fail(function (XMLHttpRequest, textStatus, errorThrown) {
                // 不具合174_フォーム認証切れ検知除外対応
                if (textStatus === L30332Const.ERROR_TYPE.AUTH_TIMEOUT) {
                    L30332Biz.aJaxErrAuthTimeout(textStatus);
                    return;
                }
                L30332Biz.aJaxErr(L30332Model.ErrMsg[27], XMLHttpRequest, textStatus, errorThrown);
            });

        },

        /**
         * 検索遷移失敗処理
         */
        FailSearchTrans: function () {
            //エラーアラート表示
            L3Common.ErrDailog(L30332Model.ErrMsg[12]);
        },

        /* aJaxエラー時の処理 */
        aJaxErrDataNoDialog: function (msg, XMLHttpRequest, textStatus, errorThrown, url, param) {
            L3Common.LoadComplete();

            // ログ出力する文字列を生成
            var detailLog = msg;
            detailLog += L3Common.getAjaxErrorMessageDetail(XMLHttpRequest, textStatus, errorThrown, url, param);

            // 調査用にコンソール出力
            console.error(detailLog);

            // サーバーにlog送信
            if (textStatus === L30332Const.ERROR_TYPE.TIMEOUT) {
                // タイムアウトはインフォログに出力
                Common.infoLog(detailLog);
            } else {
                Common.errorLog(detailLog);
            }
        },

        /* aJaxエラー時の処理 */
        aJaxErrData: function (msg) {
            console.error(msg);
            L3Common.ErrDailog(msg);
            L3Common.LoadComplete();
            Common.errorLog(msg);       // サーバーにエラーlog送信
        },
        
        /* aJaxエラー時の処理 */
        aJaxErrDataNoLog: function (msg) {
            console.error(msg);
            L3Common.ErrDailog(msg);
            L3Common.LoadComplete();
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
         * aJaxエラー時の処理
         * 対応No:不具合-120
         * aJaxErr()との違い：
         * 　①ログ出力形式
         * 　　→引数の数が異なる
         * 　②タイムアウト時はInfoログで出力
         * 　③ダイアログ出力とログ出力でメッセージが異なる
         */
        aJaxErr2: function (dialogMsg, logMsg, XMLHttpRequest, textStatus, errorThrown, url, param,logLevel) {
            L3Common.ErrDailog(dialogMsg);
            L3Common.LoadComplete();

            // ログ出力する文字列を生成
            var detailLog = logMsg;
            detailLog += "," + L3Common.getAjaxErrorMessageDetail(XMLHttpRequest, textStatus, errorThrown, url, JSON.stringify(param));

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
        },

        /*
         * ajaxのレスポンスがログイン画面のHTMLか判定する処理
         * 対応No:不具合-174
         */
        isLoginHTML: function (data) {
            try {
                var target = $($.parseHTML(data)).find(L30332Const.LOGIN_HTML_CHK_SLCTR);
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
            L3Common.ErrDailog(L30332Model.ErrMsg[21]);

            //ログイン画面へ遷移
            L30332Biz.transitionToLogin();

            return true;
        },

        /*
         * ajaxのリターンコードがエラー時の処理
         * 対応No:不具合-115
         */
        aJaxReturnCodeErr: function (dialogMsg, logMsg, resultCode, XMLHttpRequest, textStatus, url, param, logLevel) {
            L3Common.ErrDailog(dialogMsg);
            L3Common.LoadComplete();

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
        },
    };

})();

/**
 * 画面イベント処理.
 */
$(function () {

    /* 画面初期化 */
    L30332.Init();

    // ドラッグ＆ドロップ
    L30332.setChipAction(L30332Const.CSTMR_CHIP);

    /* フロアへドロップ */
    $(".TFloorArea").droppable({

        accept: ".L30337-divChip, table.L30337-tblCompanionList > tbody > tr > td > img",
        drop: function (event, ui) {

            var orgTFloor = L30332Model.drgData.floorCode;
            var dstTFloor = event.target.getAttribute('data-tFloor');
            var dstKbTFloor = event.target.getAttribute('data-kbtFloor');
            var dstTArea = event.target.getAttribute('data-tarea');
            var dstTAreaKb = event.target.getAttribute('data-tAreaKb');

            if (ui.helper.hasClass('L30337-divChip')) {

                // フロア移動の時
                if (L30332Model.DragMode != 'Move' || orgTFloor == dstTFloor) {
                    return;
                }

                    // 外出エリアの時はポップアップを表示時
                if (dstKbTFloor == "02") {
                    var p = L30332.openReturnTimeInputDlg(L30332Model.drgData.dtretTime, L30332Model.drgData.tmretTime);
                        p.done(function () {
                        L30332Biz.SetMoveVisitor(L30332Model.drgData.id, L30332Model.drgData.chipNo,
                                                 L30332Model.drgData.floorCode, L30332Model.drgData.floorKb, L30332Model.drgData.areaCode, L30332Model.drgData.areaKb, /* 移動前 */
                                                 dstTFloor, dstKbTFloor, dstTArea, dstTAreaKb,                                                         /* 移動後 */
                                                     "1",
                                                 L30332Model.outTime.dt, L30332Model.outTime.tm,              /* 戻り時間 */
                                                 L30332Model.drgData.chipType);
                        L30332Model.drgData = [];
                        })
                    } else {
                        // お客様移動処理
                    L30332Biz.SetMoveVisitor(L30332Model.drgData.id, L30332Model.drgData.chipNo,
                                             L30332Model.drgData.floorCode, L30332Model.drgData.floorKb, L30332Model.drgData.areaCode, L30332Model.drgData.areaKb,     /* 移動前 */
                                             dstTFloor, dstKbTFloor, dstTArea, dstTAreaKb,                                                            /* 移動後 */
                                             "0",
                                             L30332Model.outTime.dt, L30332Model.outTime.tm,                  /* 戻り時間 */
                                             L30332Model.drgData.chipType);
                    L30332Model.drgData = [];
                }
            }
            else {

                if (dstTArea != L30337Model.draggingData.areaCode) {
                    // コピーチップ作成
                    L30332Biz.SetCopyChip(L30337Model.draggingData.rttId,
                                          L30337Model.draggingData.chipNo,
                                          L30337Model.draggingData.customerNo,
                                          dstTFloor,
                                          dstTArea, "");
                }

                L30337Model.draggingData.rttId = -1;
                L30337Model.draggingData.chipNo = -1;
                L30337Model.draggingData.customerNo = -1;
                L30332Model.drgData = [];
            }

            event.stopPropagation();
        }
    });

    /* SC表示/非表示ボタン */
    $("#btnScArea").on("click", function () {
        L30332.onbtnScArea();
    })

    /* SCエリアへドロップ */
    $("#ScAreaList").droppable({
        accept: ".L30337-divChip",
        greedy: true,
        drop: function (event, ui) {

            var id = L30337Model.draggingData.rttId;
            var no = L30337Model.draggingData.chipNo;
            var chip = L30337.getChipCustomAttributes(L30332.GetChipElementChip(id, no));

            // SCが紐づいていたら解除する
            //if (chip.scCode != undefined && chip.scCode != "") {
                L30332Biz.SetStaffUnbind(chip.id);
            //}

            event.stopPropagation();
        }
    });

    /* 外出エリアへドロップ */
    $("#btnOutArea").droppable({
        accept: ".L30337-divChip, .ScStaffChip",
        greedy: true,
        drop: function (event, ui) {

            // SCチップは許容しない
            if (ui.helper.hasClass('ScStaffChip')) return;

            // 戻り時間入力ポップアップ表示
            var p = L30332.openReturnTimeInputDlg(L30332Model.drgData.dtretTime, L30332Model.drgData.tmretTime);
            p.done(function () {
                L30332Biz.SetMoveVisitor(L30332Model.drgData.id,
                                         L30332Model.drgData.chipNo,
                                         L30332Model.drgData.floorCode,
                                         L30332Model.drgData.floorKb,
                                         L30332Model.drgData.areaCode,
                                         L30332Model.drgData.areaCodeKb,
                                         event.target.getAttribute('data-tFloor'),
                                         event.target.getAttribute('data-tFloorKb'),
                                         event.target.getAttribute('data-tarea'),
                                         event.target.getAttribute('data-tareaKb'),
                                         "1",
                                         L30332Model.outTime.dt,
                                         L30332Model.outTime.tm,
                                         L30332Model.drgData.chipType);

                //RFID紐づけ解除処理
                if (L30337.getCustomAttributes(L30332Model.drgData.id, L30332Model.drgData.chipNo).RFID) {
                    L30332Biz.DeleteRFID(L30332Model.drgData.id);
                }

                // 初期化
                L30332Model.drgData = [];

            })

            event.stopPropagation();
        }
    });

    /* 退店エリアへドロップ */
    $("#btnTaiten").droppable({
        accept: ".L30337-divChip, .ScStaffChip",
        greedy: true,
        drop: function (event, ui) {
            if (ui.helper.hasClass('ScStaffChip')) {
                return;
            }
            var id = L30337Model.draggingData.rttId;
            var no = L30337Model.draggingData.chipNo;
            var cstmr = L30337Model.draggingData.cstmrId;
            var kbChip = L30337Model.draggingData.chipkb;                    // チップ区分

            // お客様移動処理
            L30332Biz.SetTaitenVisitor(id, no, kbChip, cstmr);

            event.stopPropagation();
        }
    });

    // RFIDチップへのドロップ
    $('.L30336-rfid').droppable({
        accept: L3Common.formatString('.L30337-divChip, img.L30337-imgCompanionIcon'),
        tolerance: "pointer",
        drop: function (event, ui) {
            L30332.onRFIDDrop(event);
        }
    })

    /* スクロールバー移動 */
    $(".scrollArrowUp").on("click", function () {
        L30332.onbtnScroll($(this).data("tfloor"), -L30332Const.CHIP_SIZE * 4);
    });

    $(".scrollArrowDown").on("click", function () {
        L30332.onbtnScroll($(this).data("tfloor"), L30332Const.CHIP_SIZE * 4);
    });

    /*エリアスクロール*/
    $(".TFloorChipArea").scroll(function (event) {
        L30332.dispScroll(event.target, '.scrollArrowUp', '.scrollArrowDown');
        L30332.delTFloorCompanion($(this).data('tfloor'));
    });

    /* SCエリア */
    $("#ScAreaList").scroll(function () {
        L30332.dispScroll(this, '.ScScrollUp', '.ScScrollDown');
    });
    $(".ScScrollUp").on("click", function () {
        $("#ScAreaList").animate({ scrollTop: ($("#ScAreaList").scrollTop() - 59 * 10) }, "fast");
    });

    $(".ScScrollDown").on("click", function () {
        $("#ScAreaList").animate({ scrollTop: ($("#ScAreaList").scrollTop() + 59 * 10) }, "fast");
    });

    /* SCステータス更新 */
    $(document).on('change', 'select[id*=ScStatusList-]', function (e) {
        L30332.setScChipStatus(e);
    });

    /* SC戻り時間更新 */
    $(document).on('change', 'select[id*=ScOutTime-]', function (e) {
        L30332.setScChipStatus(e);
    });

    // 警告ダイアログが表示時にチップがクリックされた時の処理
    L30337.RecognizeWarning = L30332.onbtnChipClickWarning;

    // チップクリック時の詳細画面表示時
    L30337.ShowDetailView = L30332.onbtnChipClickDeatail;

    // 同伴者の画像を取得する
    L30337.CompanionView = L30332.getCompanion;

});

