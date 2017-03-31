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

        SC_CHIP: ".ScStaffChip",                // SCチップタグのターゲット

        POPUP: 'popupFrame',

        C_CHIP_MAIN: 1,
        C_CHIP_COPY: 2,

        FLOOR_HEIGHT: '855px',                   // フロアの表示域（高さ）の指定

<<<<<<< HEAD
        FLOOR8_HEIGHT: '660px',                  // 画面右端の表示域（高さ）の指定

        CHIP_SIZE: 80,
=======
        FLOOR8_HEIGHT: '660px'                   // 画面右端の表示域（高さ）の指定
>>>>>>> master
    },

    /**
     * 画面内Model.
     */
    L30332Model = {

        /* 会社コード       */
        CdKaisya: '',

        /* 店舗コード       */
<<<<<<< HEAD
        CdTenpo: '',
=======
        CdTenpo: '',         
>>>>>>> master

        /* 初期化フラグ     */
        InitFlag: false,

        /* エラーメッセージ */
        ErrMsg: [],

        /* 通知受信ID       */
        pushIds: [2030,
                  3460,
                  4010, 4030, 4040, 4120, 4180, 4150, 4240, 4270],

        /* ドラッグモード */
        DragMode: 'Move',

        /* 自動リフレッシュ */
        AutoRefresh: 600,
        /* 自動リフレッシュ中フラグ */
        AutoRefreshFlag: false,
        /* 自動リフレッシュ中止フラグ */
<<<<<<< HEAD
        AutoRefreshAbort: false,
=======
        AutoRefreshAbort:false,
>>>>>>> master

        /* 設定 */
        Setting: {

            /* ベースURL  */
<<<<<<< HEAD
            BaseUrl: '',
=======
            BaseUrl: '',   
>>>>>>> master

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
<<<<<<< HEAD

                /* SCリスト */
                GetSc: '',

=======
                
                /* SCリスト */
                GetSc: '',
                
>>>>>>> master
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
<<<<<<< HEAD

=======
                
>>>>>>> master
                /* 再呈茶応答 */
                SetTeicyaResponce: '',

                /* コピーチップ作成 */
                SetCopyChip: '',
<<<<<<< HEAD

=======
                
>>>>>>> master
                /* チップ統合 */
                SetMergeChip: '',

                /* 同伴者画像を取得する */
                GetCompanionData: ''
            },
<<<<<<< HEAD

=======
            
>>>>>>> master
            /**
             * 他画面のURL
             */
            Screen: {

                /* お客様詳細画面 */
<<<<<<< HEAD
                Detail: '',
=======
                Detail: '',                
>>>>>>> master

                /* スタッフ在店登録画面 */
                Staff: ''
            },
        },

        /* ドラッグデータ */
        DragScData: {
<<<<<<< HEAD
            ScCode: "",
        },

=======
            ScCode :"",
        },
        
>>>>>>> master
        /* ドラッグデータ */
        DragChipData: {
        },

        /* 外出戻り時間 */
<<<<<<< HEAD
        outTime: ""
=======
        outTime : ""
>>>>>>> master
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
                    return L30332Const.FUNC_ID + '@' + L30332Model.CdKaisya + L30332Model.CdTenpo;
                };
            }

            // プッシュ通知インターバル
            gPushQueue.pushIntervalTimer = 100;
            // メッセージキューコールバックを設定
            gPushQueue.SetPopCallBack(L30332.pushRecv);
            // 通知ID設定
            gPushQueue.SetPushAbleId(L30332Model.pushIds);

            // お客様情報取得
            L30332Biz.GetAllCstmrInfo(L30332.InitCompCallback);

            // SC情報取得
            L30332Biz.GetScInfo();
        },

        // プッシュ通知受信処理
        InitCompCallback: function () {

            // PUSH通知キュー監視開始
            gPushQueue.StartMonitor();

            // 自動リフレッシュ開始
            setTimeout(function () {
                L30332.AutoRefreshStart();
            }, L30332Model.AutoRefresh * (60 * 1000));
        },

        // 自動リフレッシュ開始
        AutoRefreshStart: function () {

            /* 自動リフレッシュ禁止中 */
            if (L30332Model.AutoRefreshAbort == false) {

                L30332Model.AutoRefreshFlag = true;

                // SC情報取得
                L30332Biz.GetScInfo();

                // お客様情報取得
                L30332Biz.GetAllCstmrInfo(L30332.AutoRefreshComp);

            }
        },
<<<<<<< HEAD

=======
        
>>>>>>> master
        // 自動リフレッシュ終了
        AutoRefreshComp: function () {

            L30332Model.AutoRefreshFlag = false;

            // 自動リフレッシュ開始
            setTimeout(function () {
                L30332.AutoRefreshStart();
            }, L30332Model.AutoRefresh * (60 * 1000));

        },

        GetChipElementChip: function (rttId, chipNo) {
            return $(L3Common.formatString('.L30337-divChip[data-id="{0}"][data-chip-no="{1}"]', rttId, chipNo));
        },

        GetChipElementRtt: function (rttId) {
            return $(L3Common.formatString('.L30337-divChip[data-id="{0}"]', rttId));
        },
<<<<<<< HEAD

=======
        
>>>>>>> master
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
            var chip = L30332.GetChipElementChip(rtt, chipno)
            if (chip != undefined && chip != null) {
                chip.remove();
                L30332.delTFloorCompanion(chip.data('floor-code'));
<<<<<<< HEAD
                L30332.dispScroll(L30332.GetTFloorChipId(chip.data('floor-code'))[0], '.scrollArrowUp', '.scrollArrowDown');
=======
>>>>>>> master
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

            // 同伴者の表示を消す
            L30332.delTFloorCompanion(tFloor);

            // 現在のチップを削除する
            tFloorChipArea.empty();

            var chipcnt = 0;
            // チップを登録する
            $(tFloorData).find(".L30337-divChip").each(function (index, elm) {
                tFloorChipArea.append(this).trigger("create");
            });

            //スクロール対応の為のheight指定
            //CSSでheightをpx指定してもjsで後挿入されたtFloorChipAreaに適用されなかった為
            if (L30332.GetTFloor(tFloor).attr("data-Area-last") == "true") {
                $(tFloorChipArea).css("height", L30332Const.FLOOR8_HEIGHT);
            } else {
                $(tFloorChipArea).css("height", L30332Const.FLOOR_HEIGHT);
            }

            // チップの最大数
            var maxchip = tFloorData.getAttribute('data-maxchipcnt');
            // htmlの再描画
            var el = $(tFloorChipArea).get(0);
            el.innerHTML = el.innerHTML;

<<<<<<< HEAD
=======

>>>>>>> master
            //フロアスクロールボタン表示/非表示判定
            if (L30332.judgeDispArrowDown(el)) {
                L30332.changeDispDom($(tFloorChipArea).siblings(".scrollArrowDown"), true);
            }

        },
<<<<<<< HEAD

=======
        
>>>>>>> master
        // フロア情報を更新する        
        SCRefresh: function (ScData) {

            // 現在のチップを削除する
            $("#ScAreaList").empty();

            // SCチップを反映
            $("#ScAreaList").append(ScData);

            // htmlの再描画
            var el = $($("#ScAreaList")).get(0);
            el.innerHTML = el.innerHTML;
<<<<<<< HEAD

            // スクロール
            L30332.dispScroll($("#ScAreaList")[0], '.ScScrollUp', '.ScScrollDown');
=======
>>>>>>> master
        },

        // プッシュ通知受信処理
        pushRecv: function (pushData) {

            pushData.forEach(function (elm) {

                switch (elm.id) {
                    case 2030:  // 来店受付通知
                        var tFloor = elm.para.tFloorCd;
                        L30332Biz.GetTFloorCstmrInfo(tFloor);
                        break;
                    case 3460:  // 拭上完了通知

                        if (L30332Biz.isNullOrEmpty(elm.para.rttCd) == true) {
                            return;
                        }

                        var rtt = elm.para.rttCd;
                        $.each(L30332.GetChipElementRtt(rtt), function (elm) {
                            L30337.setCheckWarning(rtt, this.getAttribute('data-chip-no'), L30337Const.WARNING_TYPE.C_COMPLETED);
                        });

                        break;
                    case 4010:  // 担当通知

                        // SC情報取得
                        L30332Biz.GetScInfo();

                        var rtt = elm.para.rttCd;
                        var scSet = elm.para.mjScSet;
                        var scName = elm.para.mjScName;
                        $.each(L30332.GetChipElementRtt(rtt), function (elm) {
                            if (scSet == "0") {
                                L30337.setScName(rtt, true, scName);
                            } else {
                                L30337.setScName(rtt, false, null);
                            }
                        });
                        break;
                    case 4030:  // 人エリア移動
                        if (L30332Biz.isNullOrEmpty(elm.para.movePrevTenpoFloor) == true ||
                            L30332Biz.isNullOrEmpty(elm.para.moveNextTenpoFloor)) {
                            return;
                        }

                        var orgTFloor = elm.para.movePrevTenpoFloor;
                        var dstTFloor = elm.para.moveNextTenpoFloor;

                        if (orgTFloor != dstTFloor) {

                            //L30332Biz.GetTFloorCstmrInfo(orgTFloor);
                            L30332.delChip(elm.para.rttCd, elm.para.ChipNo);

                            // 移動先フロアを更新
                            L30332Biz.GetTFloorCstmrInfo(dstTFloor);
                        }
                        break;
                    case 4040:  // 作業状況通知
                        var rtt = elm.para.rttCd;
                        var targetTFloor = [];
                        $.each(L30332.GetChipElementRtt(rtt), function (elm) {

                            //var attr = L30337.getChipCustomAttributes(this);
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
                    case 4120:  // 退店通知
                        var rtt = elm.para.rttCd;
                        if (L30332Biz.isNullOrEmpty(rtt) == true) {
                            return;
                        }

                        if (elm.para.operationKbn == "0") {
                            // 退店登録
                            if (elm.para.chipKb == "1") {
                                // メインチップ
                                $.each(L30332.GetChipElementRtt(rtt), function (elm) {
                                    L30332.delChip(rtt, this.getAttribute('data-chip-no'));
                                });
                            } else {
                                // コピーチップ
                                L30332.delChip(rtt, elm.para.ChipNo);
                            }
                        } else {
                            // 退店キャンセル登録
                            $.each($('.TFloorArea'), function (elm) {

                                var kbTFloor = this.getAttribute('data-kbtFloor');
                                var cdTFloor = this.getAttribute('data-tFloor');
                                if (kbTFloor == '03') {
                                    L30332Biz.GetTFloorCstmrInfo(cdTFloor);
                                }
                            });
                        }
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
<<<<<<< HEAD
                            // 統合の時
=======
                        // 統合の時
>>>>>>> master
                        else if (elm.para.copyKb == '1') {

                            L30332.delChip(elm.para.rttCd, elm.para.ChipNo);
                        }


                        break;
                    case 4180:  // SC在店設定

                        // SC情報取得
                        L30332Biz.GetScInfo();
                        break;
                    case 4240:  // 受付詳細情報変更通知

                        var rtt = elm.para.rttCd;
                        var targetTFloor = [];
                        $.each(L30332.GetChipElementRtt(rtt), function (elm) {

                            var target = this.getAttribute('floor-code');

                            if ($.inArray(target, targetTFloor) == -1) {
                                targetTFloor.push(target);
                            }
                        });
                        // 各フロアを更新する
<<<<<<< HEAD
                        for (var i = 0; i < targetTFloor.length ; i++) {
=======
                        for(var i = 0; i < targetTFloor.length ; i++ ){
>>>>>>> master
                            // フロアを更新
                            L30332Biz.GetTFloorCstmrInfo(targetTFloor[i]);
                        }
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
                            case 1:  // 作業完了
                            case 2:  // 作業遅延
                                $.each(L30332.GetChipElementRtt(rtt), function (elm) {
                                    L30337.setCheckWarning(rtt, this.getAttribute('data-chip-no'), reportKb);
                                });
                                break;
                            case 3:  // 再呈茶指示
                                L30337.SetTeicyaResponce(rtt, ChipNo);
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
<<<<<<< HEAD

=======
            
>>>>>>> master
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
                    console.log(response)
                    if (/L30337-imgCompanion/.test(response)) {
                        var images = $('body').append(response).find('img.L30337-imgCompanionIcon')
                        if (images.length > 0) {
                            images.draggable({
                                cursor: 'copy',
                                helper: 'clone',
                                scroll: false,
                                zIndex: 20,
                                start: function (event, ui) {

                                    // ドラッグ開始時にデータを記憶する
                                    L30337Model.draggingData.rttId = obj.id
                                    L30337Model.draggingData.chipNo = obj.chipNo
                                    L30337Model.draggingData.customerNo = $(event.target).data('customer-no')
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
                function () {
                    p.reject();
                });
<<<<<<< HEAD
            return p
=======
                return p
>>>>>>> master
        },

        /**
         * 顧客チップのドラッグイベント設定
         */
        setChipDraggable: function (selector) {
            selector.draggable({
                cursor: 'move',
                helper: 'clone',
                scroll: false,
                zIndex: 20,
                start: function (event, ui) {

                    // PUSH通知キュー監視停止
                    gPushQueue.StopMonitor();

                    // ドラッグ開始時にデータを記憶する
                    L30332.memChipDragStart(event.target);
                },
                stop: function (event, ui) {

                    // PUSH通知キュー監視開始
                    gPushQueue.StartMonitor();
                },
            });
        },
<<<<<<< HEAD

=======
        
>>>>>>> master
        /**
         * 顧客チップのクリックイベント(警告時)
         */
        onbtnChipClickWarning: function (id, chipno, type) {

            switch (type) {

                case L30337Const.WARNING_TYPE.C_COMPLETED:
                    // 作業完了報告
                    L30332Biz.SetWorkStatus(id, "0", "1");
                    break;

                case L30337Const.WARNING_TYPE.C_DELAYED:
                    // 作業遅延報告
                    L30332Biz.SetWorkStatus(id, "1", "0");
                    break;

                case L30337Const.WARNING_TYPE.C_TEA_TIME:
                    // 再呈茶報告
                    L30332Biz.SetTeicyaResponce(id, chipno);
                    break;
            }

        },
<<<<<<< HEAD

=======
        
>>>>>>> master
        /**
         * 顧客チップのクリックイベント(詳細時)
         */
        onbtnChipClickDeatail: function (id, chipno, type) {

            // 詳細画面を表示する
            SC9L00243.Show(id, chipno,
                location.href,
                "1", "1", "1", "1", "1", "1",
                L30332.detailLoadComp,
                L30332.detailRegist,
                L30332.detailCancel);
        },

        /**
         * 詳細画面のロードが終わった時の処理
         */
        detailLoadComp: function () {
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
                helper: 'clone',
                scroll: false,
                zIndex: 20,
<<<<<<< HEAD
                stack: ".ScStaffChip",
=======
>>>>>>> master
                start: function (event, ui) {

                    // PUSH通知キュー監視停止
                    gPushQueue.StopMonitor();

                    // SCの社員コードを取得保持
                    L30332Model.DragScData.ScCode = L30332.GetChipParameter(event.target, 'data-sc-code');
<<<<<<< HEAD
                },
=======
                },                
>>>>>>> master
                stop: function (event, ui) {

                    // PUSH通知キュー監視開始
                    gPushQueue.StartMonitor();
                },
            });
        },
<<<<<<< HEAD

=======
        
>>>>>>> master
        /**
         * SCチップのクリックイベント
         */
        onbtnScChip: function (e) {
            gPushQueue.StopMonitor();
            var url = L30332Model.Setting.Screen.Staff
                + '?cdSyain=' + e.currentTarget.getAttribute('data-sc-code')
                + '&staffName=' + e.currentTarget.getAttribute('data-sc-name');
            L3Common.openPopup({
                id: L30332.POPUP,
                size: [415, 960],
                posi: [34.5, 25],
                src: url,
                zidx: 999
            });
        },

        /**
         * 外出戻り時間入力
         */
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
                    L30332Model.outTime = SC9L30339.getDateTimeValue();
                    console.log(L30332Model.outTime)
                    p.resolve()
                },
                'drumroll',
                15,
                0,
                0)
            return p
        },

        /**
         * ドロップイベント設定
         */
        setChipDroppable: function (selector) {
            selector.droppable({
                accept: '.L30337-divChip, .ScStaffChip',
                greeedy: false,
                drop: function (event, ui) {

                    var id = event.target.getAttribute('data-id');
<<<<<<< HEAD

=======
                    
>>>>>>> master
                    if (ui.helper.hasClass('L30337-divChip')) {

                        var chip = $(event.target)
                        var attr = L30337.getChipCustomAttributes(chip)

                        if (L30332Model.DragMode == 'Merge' &&
                            attr.chipType == '1' &&
                            L30337Model.draggingData.chipkb == '2' &&
                            attr.id == L30337Model.draggingData.rttId) {
                            L30332Biz.SetMergeChip(L30337Model.draggingData.rttId, L30337Model.draggingData.chipNo, attr.cutomerNo, attr.floorCode, attr.areaCode)
                        }

                    } else {
                        // SC紐づけ
                        var scCode = L30332Model.DragScData.ScCode;
                        L30332Biz.SetStaffBind(id, scCode);
                        L30332Model.DragScData.ScCode = "";
                    }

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

        // ドラッグスタートした時に337Modelに入れ込む
        memChipDragStart: function (target) {

            L30337Model.draggingData.chipkb = L30332.GetChipParameter(target, 'data-chip-type');
            L30337Model.draggingData.rttId = L30332.GetChipParameter(target, 'data-id');
            L30337Model.draggingData.chipNo = L30332.GetChipParameter(target, 'data-chip-no');
            L30337Model.draggingData.floorCd = L30332.GetChipParameter(target, 'data-floor-code');
            L30337Model.draggingData.areaCd = L30332.GetChipParameter(target, 'data-area-code');
            L30337Model.draggingData.cstmrId = L30332.GetChipParameter(target, 'data-customer-no');
            L30337Model.draggingData.scCd = L30332.GetChipParameter(target, 'data-sc-code');
        },
<<<<<<< HEAD

        GetChipParameter: function (selector, targetId) {
=======
        
        GetChipParameter : function (selector, targetId) {
>>>>>>> master
            if (L3Common.isNullOrEmpty(selector))
                return '';
            return selector.getAttribute(targetId);
        },

        // SCエリアが表示されているか確認
        IsDispScArea: function () {

            var right = $("#scArea").css("right").replace("px", "");
            if (right >= 0) {
                return true;
            } else {
                return false;
            }
        },

        // SCエリア切替
        onbtnScArea: function () {
            var right = $("#scArea").css("right").replace("px", "");
            if (right >= 0) {
                // SCエリアを閉じる
                $("#scArea").animate({ "right": "-240px" }, "fast",
                    function () {
                        //L30332.changeDisp("ScTitle", false);
<<<<<<< HEAD
                        L30332.changeDisp("#ScAreaList", false);
                        L30332.changeDisp(".ScScrollUp", false);
                        L30332.changeDisp(".ScScrollDown", false);
=======
                        L30332.changeDisp("ScAreaList", false);
>>>>>>> master
                    });
            } else {
                // SCエリアを開く
                $("#scArea").animate({ "right": "0px" }, "fast");
<<<<<<< HEAD
                L30332.changeDisp("#ScTitle", true);
                L30332.changeDisp("#ScAreaList", true);
                //L30332.changeDisp(".ScScrollUp", true);
                //L30332.changeDisp(".ScScrollDown", true);
                L30332.dispScroll($("#ScAreaList")[0], '.ScScrollUp', '.ScScrollDown');
=======
                L30332.changeDisp("ScTitle", true);
                L30332.changeDisp("ScAreaList", true);
>>>>>>> master
            }
        },

        // 表示切替
<<<<<<< HEAD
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
                $(dom).css("display", "block");
            } else {
                $(dom).css("display", "none");
            }
        },
        //下スクロールボタン表示判定
        judgeDispArrowDown: function (tFloorChipArea) {
            //チップ表示前のチップ表示エリアの高さ
            var initFloorHeight = $(tFloorChipArea).height();
            //チップ表示後のチップ表示エリアの高さ
            var ChipDispFloorHeight = tFloorChipArea.scrollHeight;
            if (initFloorHeight < ChipDispFloorHeight) {
                return true;
            } else {
                return false;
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
=======
        changeDisp: function (id, flag) {
            if (flag) {
                $("#" + id).css("display", "");
            } else {
                $("#" + id).css("display", "none");
            }},

            // 表示切替(DOM指定)
            changeDispDom: function (dom, flag) {
                if (flag) {
                    $(dom).css("display", "block");
                } else {
                    $(dom).css("display", "none");
                }
            },
            //下スクロールボタン表示判定
            judgeDispArrowDown: function (tFloorChipArea) {
                //チップ表示前のチップ表示エリアの高さ
                var initFloorHeight = $(tFloorChipArea).height();
                //チップ表示後のチップ表示エリアの高さ
                var ChipDispFloorHeight = tFloorChipArea.scrollHeight;
                if (initFloorHeight < ChipDispFloorHeight) {
                    return true;
                } else {
                    return false;
                }
            }
        
>>>>>>> master
    };

    /**
     * ビジネスロジック
     * @typedef {object} L30332Biz
     * @constructor
     */
    L30332Biz = {
<<<<<<< HEAD

=======
        
>>>>>>> master
        isNullOrEmpty: function (obj) {

            if (obj == undefined || obj == null) {
                return true;
            } else {
                return false;
            }
        },

        /* 全顧客情報を取得する */
<<<<<<< HEAD
        GetAllCstmrInfo: function (callback) {

            L3Common.get(L30332Model.Setting.Action.GetAllCstmr,
                         function (data, textStatus, xhr) {
                             try {
=======
        GetAllCstmrInfo : function (callback){

            L3Common.get(L30332Model.Setting.Action.GetAllCstmr, 
                         function (data, textStatus, xhr) {
                             try{
>>>>>>> master
                                 var xml = $.parseXML(data.trim());
                                 if (xml != null) {
                                     $(xml).find(".TFloorChipArea").each(function (index, elm) {
                                         L30332.TFloorRefresh(this);
                                     });

                                     L30332.setChipAction(L30332Const.CSTMR_CHIP);
                                 }
                                 if ($.isFunction(callback)) {
                                     callback();
                                 }
<<<<<<< HEAD
                             } catch (e) { }
                         },
=======
                             } catch (e) {}
                         }, 
>>>>>>> master
                         function (XMLHttpRequest, textStatus, errorThrown) {
                             if ($.isFunction(callback)) {
                                 callback();
                             }
                             L30332Biz.aJaxErr(L30332Model.ErrMsg[0], XMLHttpRequest, textStatus, errorThrown);
                         });
        },
<<<<<<< HEAD

        /* フロア単位の顧客情報を取得する */
        GetTFloorCstmrInfo: function (aTFloor) {
=======
            
        /* フロア単位の顧客情報を取得する */
        GetTFloorCstmrInfo : function (aTFloor) {
>>>>>>> master

            L3Common.get(L30332Model.Setting.Action.GetTFloorCstmr + "?cdTFloor=" + aTFloor,
                          function (data, textStatus, xhr) {
                              try {
                                  var xml = $.parseXML(data.trim());
                                  if (xml != null) {
                                      $(xml).find(".TFloorChipArea").each(function (index, elm) {
                                          L30332.TFloorRefresh(this);
                                      });
                                      L30332.setChipAction(L30332Const.CSTMR_CHIP);
                                  }

                                  if ($.isFunction(callback)) {
                                      callback();
                                  }
                              } catch (e) { }
<<<<<<< HEAD
                          },
=======
                          }, 
>>>>>>> master
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[0], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* 来店単位の顧客情報を取得する */
<<<<<<< HEAD
        GetRttCstmrInfo: function (aRtt) {

            L3Common.get(L30332Model.Setting.Action.GetRttCstmr + "?rttId=" + rtt,
                          function (data, textStatus, xhr) {
=======
        GetRttCstmrInfo : function (aRtt) {

            L3Common.get(L30332Model.Setting.Action.GetRttCstmr + "?rttId=" + rtt,
                          function(data, textStatus, xhr){
>>>>>>> master
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[0], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* チップ単位の顧客情報を取得する */
<<<<<<< HEAD
        GetChipCstmrInfo: function (aRtt, aNoChip) {

            L3Common.get(L30332Model.Setting.Action.GetChipCstmr + "?rttId=" + rtt + "&noChip=" + aNoChip,
                          function (data, textStatus, xhr) {
=======
        GetChipCstmrInfo : function (aRtt, aNoChip) {
            
            L3Common.get(L30332Model.Setting.Action.GetChipCstmr + "?rttId=" + rtt + "&noChip=" + aNoChip,
                          function(data, textStatus, xhr){
>>>>>>> master
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[0], XMLHttpRequest, textStatus, errorThrown);
                          });
        },
<<<<<<< HEAD

        /* スタッフの情報を取得する */
        GetScInfo: function () {

=======
        
        /* スタッフの情報を取得する */
        GetScInfo : function () {
            
>>>>>>> master
            L3Common.get(L30332Model.Setting.Action.GetSc,
                          function (data, textStatus, xhr) {
                              L30332.SCRefresh(data);
                              L30332.setScChipDraggable($(L30332Const.SC_CHIP));
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[1], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* お客様位置を登録する */
<<<<<<< HEAD
        SetMoveVisitor: function (aRttid, aChipNo, aOrgTFloor, aOrgTArea, aDstTFloor, aDstTArea, aFlgTaiten, aOutTime) {

            L3Common.post(L30332Model.Setting.Action.SetVisitorMove,
                          {
                              rttid: aRttid,
                              chipNo: aChipNo,
                              orgTFloor: aOrgTFloor,
                              orgTArea: aOrgTArea,
                              dstTFloor: aDstTFloor,
=======
        SetMoveVisitor : function (aRttid, aChipNo, aOrgTFloor, aOrgTArea, aDstTFloor, aDstTArea, aFlgTaiten, aOutTime) {
            
            L3Common.post(L30332Model.Setting.Action.SetVisitorMove,
                          {
                              rttid: aRttid,
                              chipNo: aChipNo, 
                              orgTFloor: aOrgTFloor, 
                              orgTArea: aOrgTArea, 
                              dstTFloor: aDstTFloor, 
>>>>>>> master
                              dstTArea: aDstTArea,
                              flgTaiten: aFlgTaiten,
                              outTime: aOutTime

<<<<<<< HEAD
                          },
                          function (data, textStatus, xhr) {
                              if (data != "0") {
=======
                          }, 
                          function (data, textStatus, xhr) {
                              if (data != "0"){
>>>>>>> master
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[2]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[2], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* お客様を退店登録する */
<<<<<<< HEAD
        SetTaitenVisitor: function (aRttid, aChipNo, aCstmrId) {

=======
        SetTaitenVisitor : function (aRttid, aChipNo, aCstmrId) {
            
>>>>>>> master
            L3Common.post(L30332Model.Setting.Action.SetVisitorTaiten,
                          {
                              rttid: aRttid,
                              chipNo: aChipNo,
                              cstmrId: aCstmrId
<<<<<<< HEAD
                          },
                          function (data, textStatus, xhr) {
=======
                          }, 
                          function(data, textStatus, xhr){
>>>>>>> master
                              if (data != "0") {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[3]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[3], XMLHttpRequest, textStatus, errorThrown);
                          });
        },
<<<<<<< HEAD

        /* SCをお客様に紐づける */
        SetStaffBind: function (arttId, aScId) {

=======
                
        /* SCをお客様に紐づける */
        SetStaffBind : function (arttId, aScId) {
            
>>>>>>> master
            L3Common.post(L30332Model.Setting.Action.SetScStaffBind,
                          {
                              rttId: arttId,
                              scId: aScId
<<<<<<< HEAD
                          },
                          function (data, textStatus, xhr) {
=======
                          }, 
                          function(data, textStatus, xhr){
>>>>>>> master
                              if (data != "0") {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[4]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[4], XMLHttpRequest, textStatus, errorThrown);
                          });
        },
<<<<<<< HEAD

        /* SCをお客様に紐づを解除する */
        SetStaffUnbind: function (arttId, aScId) {

=======
        
        /* SCをお客様に紐づを解除する */
        SetStaffUnbind : function (arttId, aScId) {
            
>>>>>>> master
            L3Common.post(L30332Model.Setting.Action.SetScStaffUnBind,
                          {
                              rttId: arttId,
                              scId: aScId
<<<<<<< HEAD
                          },
                          function (data, textStatus, xhr) {
=======
                          }, 
                          function(data, textStatus, xhr){
>>>>>>> master
                              if (data != "0") {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[5]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[5], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* 作業報告登録 */
        SetWorkStatus: function (arttId, adelay, acomp) {

            L3Common.post(L30332Model.Setting.Action.SetWorkStatus,
                          {
                              rttId: arttId,
                              delay: adelay,
                              comp: acomp
                          },
                          function (data, textStatus, xhr) {
                              if (data != "0") {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[6]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[6], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* チップをコピー合する */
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
                              if (data != "0") {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[7]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[7], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* チップを統合する */
        SetMergeChip: function (rttId, chipNo, cstmrId, atFloor, areaCd) {

            L3Common.post(L30332Model.Setting.Action.SetMergeChip,
                          {
                              rttId: rttId,
                              chipNo: chipNo,
                              cstmrId: cstmrId,
                              tFloor: atFloor,
                              areaCd: areaCd
                          },
                          function (data, textStatus, xhr) {
                              if (data != "0") {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[8]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[8], XMLHttpRequest, textStatus, errorThrown);
                          });
        },
<<<<<<< HEAD

=======
        
>>>>>>> master
        /* 再呈茶 */
        SetTeicyaResponce: function (rttId, chipNo) {

            L3Common.post(L30332Model.Setting.Action.SetTeicyaResponce,
                          {
                              rttId: rttId,
                              chipNo: chipNo,
                          },
                          function (data, textStatus, xhr) {
                              if (data != "0") {
                                  L30332Biz.aJaxErrData(L30332Model.ErrMsg[9]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[9], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* aJaxエラー時の処理 */
<<<<<<< HEAD
        aJaxErrData: function (msg) {
=======
        aJaxErrData: function (msg)
        {
>>>>>>> master
            Common.errorLog(msg); // サーバーにエラーlog送信
            L3Common.ErrDailog(msg);
        },

        /* aJaxエラー時の処理 */
<<<<<<< HEAD
        aJaxErr: function (msg, XMLHttpRequest, textStatus, errorThrown) {
=======
        aJaxErr: function (msg, XMLHttpRequest, textStatus, errorThrown)
        {
>>>>>>> master
            var err = L3Common.getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown);
            if (msg == undefined || msg == "") {
                msg = msg + ":";
            }
            Common.errorLog(msg + err); // サーバーにエラーlog送信
            L3Common.ErrDailog(msg + err);
        }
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

            // SCエリアが表示されていたら処理しない
            if (L30332.IsDispScArea() == true && event.target.getAttribute('data-Area-last') == "true") {
                return;
            }

            var wId = L30337Model.draggingData.rttId;                         // 来店通知
            var wNo = L30337Model.draggingData.chipNo;                        // チップNo
            var wOrgTFloor = L30337Model.draggingData.floorCd;                // 移動前フロアコード
            var wOrgTArea = L30337Model.draggingData.areaCd;                  // 移動前エリアコード
            var wDstTFloor = event.target.getAttribute('data-tFloor');        // 移動後フロアコード
            var wDstTArea = event.target.getAttribute('data-tarea');          // 移動後エリアコード
            var wDstkbTFloor = event.target.getAttribute('data-kbtFloor');    // 移動後エリアコード

            // 一時保存
            L30332Model.DragChipData = {
<<<<<<< HEAD
                id: wId, no: wNo,
                orgTFloor: wOrgTFloor, orgTArea: wOrgTArea,
=======
                id: wId, no: wNo,                 
                orgTFloor: wOrgTFloor, orgTArea: wOrgTArea,     
>>>>>>> master
                dstTFloor: wDstTFloor, dstTArea: wDstTArea,
            }

            if (ui.helper.hasClass('L30337-divChip')) {

                // フロア移動の時
                if (L30332Model.DragMode == 'Move' && wOrgTFloor != wDstTFloor) {

                    // 外出エリアの時はポップアップを表示時
                    if (wDstkbTFloor == "02") {

                        var p = L30332.openReturnTimeInputDlg()
                        p.done(function () {
                            L30332Biz.SetMoveVisitor(L30332Model.DragChipData.id,
                                                     L30332Model.DragChipData.no,
                                                     L30332Model.DragChipData.orgTFloor,
                                                     L30332Model.DragChipData.orgTArea,
                                                     L30332Model.DragChipData.dstTFloor,
                                                     L30332Model.DragChipData.dstTArea,
                                                     "1",
                                                     L30332Model.outTime);
                        })

                    } else {
                        // お客様移動処理
                        L30332Biz.SetMoveVisitor(wId, wNo, wOrgTFloor, wOrgTArea, wDstTFloor, wDstTArea, "0", null);
                    }
                }
            }
            else {
                // コピー
                var cstmrId = L30337Model.draggingData.customerNo;
                L30332Biz.SetCopyChip(wId, wNo, cstmrId, wDstTFloor, wDstTArea, "");
            }

            event.stopPropagation();
        }
    });

    /* SC表示/非表示ボタン */
    $("#btnScArea").on("click", function () {
        L30332.onbtnScArea();
    })

<<<<<<< HEAD

=======
>>>>>>> master
    /* SCエリアへドロップ */
    $("#ScAreaList").droppable({
        accept: ".L30337-divChip",
        drop: function (event, ui) {

            var id = L30337Model.draggingData.rttId;
            var no = L30337Model.draggingData.chipNo;
            var chip = L30337.getChipCustomAttributes(L30332.GetChipElementChip(id, no));

            // SCが紐づいていたら解除する
            if (chip.scCode != undefined && chip.scCode != "") {
                L30332Biz.SetStaffUnbind(chip.id, chip.scCode);
            }

            event.stopPropagation();
        }
    });

    /* 退店エリアへドロップ */
    $("#btnTaiten").droppable({
        accept: ".L30337-divChip",
        drop: function (event, ui) {

            var id = L30337Model.draggingData.rttId;
            var no = L30337Model.draggingData.chipNo;
            var cstmr = L30337Model.draggingData.cstmrId;

            // お客様移動処理
            L30332Biz.SetTaitenVisitor(id, no, cstmr);

            event.stopPropagation();
        }
    });

<<<<<<< HEAD

    /* スクロールバー移動 */
    $(".scrollArrowUp").on("click", function () {
        L30332.onbtnScroll($(this).data("tfloor"), -L30332Const.CHIP_SIZE);
    });

    $(".scrollArrowDown").on("click", function () {
        L30332.onbtnScroll($(this).data("tfloor"), L30332Const.CHIP_SIZE);
    });
    
    /*エリアスクロール*/
    $(".TFloorChipArea").scroll(function () {
        L30332.dispScroll(this, '.scrollArrowUp', '.scrollArrowDown');
        L30332.delTFloorCompanion($(this).data('tfloor'));
    });

    /* SCエリア */
    $("#ScAreaList").scroll(function () {
        L30332.dispScroll(this, '.ScScrollUp', '.ScScrollDown');
    });
    $(".ScScrollUp").on("click", function () {
        $("#ScAreaList").animate({ scrollTop: ($("#ScAreaList").scrollTop() - 59) }, "fast");
    });

    $(".ScScrollDown").on("click", function () {
        $("#ScAreaList").animate({ scrollTop: ($("#ScAreaList").scrollTop() + 59) }, "fast");
    });

=======
    /*エリアスクロール*/

    $(".TFloorChipArea").scroll(function () {
        // スクロールされたピクセル数
        var scroll = this.scrollTop;
        // スクロール範囲の最大のピクセル数
        var range = this.scrollHeight - this.offsetHeight;


        if (scroll >= range) {
            L30332.changeDispDom($(this).siblings(".scrollArrowDown"),false);
        }
        if (scroll == 0) {
            L30332.changeDispDom($(this).siblings(".scrollArrowUp"), false);
        }
        if (scroll != 0) {
            L30332.changeDispDom($(this).siblings(".scrollArrowUp"), true);
        }
        if (scroll < range) {
            L30332.changeDispDom($(this).siblings(".scrollArrowDown"), true);
        }
    });
    
    
>>>>>>> master
    // 警告ダイアログが表示時にチップがクリックされた時の処理
    L30337.RecognizeWarning = L30332.onbtnChipClickWarning;

    // チップクリック時の詳細画面表示時
    L30337.ShowDetailView = L30332.onbtnChipClickDeatail;

    // 同伴者の画像を取得する
    L30337.CompanionView = L30332.getCompanion;
});

/**
 * 子ウインドウからクローズに呼び出される処理
 * @param {bool} updated - 更新フラグ
 */
function closePopup(updated) {
    L3Common.closePopup(L30332.POPUP);
    gPushQueue.StartMonitor();
}

