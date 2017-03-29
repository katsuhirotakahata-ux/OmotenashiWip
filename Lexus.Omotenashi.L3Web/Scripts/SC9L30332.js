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

        FUNC_ID: 'SC9L30332',                   // 機能ID 
    },

    /**
     * 画面内Model.
     */
    L30332Model = {

        /* 会社コード       */
        CdKaisya: '',

        /* 店舗コード       */
        CdTenpo: '',         

        /* 初期化フラグ     */
        InitFlag: false,

        /* エラーメッセージ */
        ErrMsg: [],

        /* 通知受信ID       */
        pushIds: [2030,
                  3460,
                  4010, 4030, 4040, 4120, 4180, 4150, 4240, 4270],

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
                
                /* お客様移動 */
                SetVisitorMove: '',

                /* お客様退店 */
                SetVisitorTaiten: '',

                /* スタッフ紐づけ登録 */
                SetScStaffBind: '',

                /* スタッフ紐づけ解除 */
                SetScStaffUnBind: '',

            },

            /**
             * 他画面のURL
             */
            Screen: {

                Detail: ''                /* お客様詳細画面 */
            },
        },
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
                    return L30332Const.FUNC_ID + '@' + L30332Model.Setting.CdKaisya + L30332Model.Setting.CdTenpo;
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
        },

        GetChipElementChip: function (rttId, chipNo) {
            return $(L3Common.formatString('.L30337-divChip[data-id="{0}"][data-chip-no="{1}"]', rttId, chipNo));
        },

        GetChipElementRtt: function (rttId) {
            return $(L3Common.formatString('.L30337-divChip[data-id="{0}"]', rttId));
        },
        
        // フロアのチップを表示するエリアのobjectを取得
        GetTFloor: function (tFloorCd) {
            return $("#TFloor_" + tFloorCd);
        },

        // フロアのチップを表示するエリアのobjectを取得
        GetTFloorChipId: function (tFloorCd) {
            return $("#TFloorChip_" + tFloorCd);
        },
        
        // フロアのチップを表示するエリアのobjectを取得
        GetTFloorChipHeadId: function (tFloorCd) {
            return $("#TFloorChipHead_" + tFloorCd);
        },
        
        // フロア情報を更新する        
        TFloorRefresh: function (tFloorData) {

            var tFloor = tFloorData.getAttribute('data-tFloor');
            var tFloorChipArea = L30332.GetTFloorChipId(tFloor);

            // 現在のチップを削除する
            tFloorChipArea.empty();

            // チップを登録する
            $(tFloorData).find(".L30337-divChip").each(function (index, elm) {
                tFloorChipArea.append(this).trigger("create");
            });

            // htmlの再描画
            var el = $(tFloorChipArea).get(0);
            el.innerHTML = el.innerHTML;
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

                        if (L3Common.isNullOrEmpty(elm.para.rttCd) == true ) {
                            return;
                        }

                        var rtt = elm.para.rttCd;
                        $.each(L30332.GetChipElementRtt(rtt), function (elm) {
                            //var attr = L30337.getChipCustomAttributes(this);
                            L30337.setCheckWarning(rtt, this.getAttribute('data-chip-no'), reportKb);
                        });

                        break;
                    case 4010:  // 担当通知
                        break;
                    case 4030:  // 人エリア移動
                        if (L3Common.isNullOrEmpty(orgTFloor) == true ||
                            L3Common.isNullOrEmpty(dstTFloor)) {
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
                            var target = this.getAttribute('floor-code');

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
                        if (L3Common.isNullOrEmpty(rtt) == true) {
                            return;
                        }
                        $.each(L30332.GetChipElementRtt(rtt), function (elm) {

                            //var attr = L30337.getChipCustomAttributes(this);
                            L30332.delChip(rtt, this.getAttribute('data-chip-no'));
                        });
                        break;
                    case 4150:  // チップコピー通知

                        if (L3Common.isNullOrEmpty(elm.para.tFloorCd) == true ||
                            L3Common.isNullOrEmpty(elm.para.reportKb) == true) {
                            return;
                        }

                        var tFloor = elm.para.tFloorCd;
                        var rtt = elm.para.rttCd;

                        // フロアを更新
                        L30332Biz.GetTFloorCstmrInfo(tFloor);

                        break;
                    case 4180:  // SC在店設定
                        break;
                    case 4240:  // 受付詳細情報変更通知

                        var rtt = elm.para.rttCd;
                        var targetTFloor = [];
                        $.each(L30332.GetChipElementRtt(rtt), function (elm) {

                            //var attr = L30337.getChipCustomAttributes(this);
                            var target = this.getAttribute('floor-code');

                            if ($.inArray(target, targetTFloor) == -1) {
                                targetTFloor.push(target);
                            }
                        });
                        // 各フロアを更新する
                        for(var i = 0; i < targetTFloor.length ; i++ ){
                            // フロアを更新
                            L30332Biz.GetTFloorCstmrInfo(targetTFloor[i]);
                        }
                        break;
                    case 4270:  // 作業報告通知

                        if (L3Common.isNullOrEmpty(elm.para.rttCd) == true ||
                            L3Common.isNullOrEmpty(elm.para.ChipNo) == true ||
                            L3Common.isNullOrEmpty(elm.para.reportKb) == true) {
                            return;
                        }

                        var rtt = elm.para.rttCd;
                        var ChipNo = elm.para.ChipNo;
                        var reportKb = parseInt(elm.para.reportKb);

                        switch (reportKb) {
                            case "0":  // 作業完了
                            case "1":  // 作業遅延
                                $.each(L30332.GetChipElementRtt(rtt), function (elm) {
                                    L30337.setCheckWarning(rtt, this.getAttribute('data-chip-no'), reportKb);
                                });
                                break;
                            case "2":  // 再呈茶指示
                                L30337.setCheckWarning(rtt, ChipNo, reportKb);
                                break;
                        }
                        break;
                }
            })
        },
        
        /**
         * チップを削除する
         */
        delChip: function (rtt, chipno) {
            var chip = L30332.GetChipElementChip(rtt, chipno)
            if (chip != undefined && chip != null) {
                chip.remove();
            }
        },

        /**
         * ドラッグイベント設定
         */
        setDraggable : function (selector) {
            selector.draggable({
                cursor: 'move',
                helper: 'clone',
                scroll: false,
                zIndex: 20,
                start: function (event, ui) {

                    // ドラッグ開始時にデータを記憶する
                    L30332.memChipDragStart(event.target);
                }
            });
            selector.find('.L30337-tblCompanionList > tr > td').draggable({
                cursor: 'copy',
                helper: 'clone',
                scroll: false,
                zIndex: 20,
                start: function (event, ui) {

                    // ドラッグ開始時にデータを記憶する
                    L30332.memChipDragStart(event.target);
                }
            });
        },

        // ドラッグスタートした時に337Modelに入れ込む
        memChipDragStart: function (target) {

            L30337Model.draggingData.rttId = L30332.GetChipParameter(target, 'data-id');
            L30337Model.draggingData.chipNo = L30332.GetChipParameter(target, 'data-chip-no');
            L30337Model.draggingData.floorCd = L30332.GetChipParameter(target, 'data-floor-code');
            L30337Model.draggingData.areaCd = L30332.GetChipParameter(target, 'data-area-code');
            L30337Model.draggingData.cstmrId = L30332.GetChipParameter(target, 'data-customer-no');
            L30337Model.draggingData.scCd = L30332.GetChipParameter(target, 'data-sc-code');
        },
        
        GetChipParameter : function (selector, targetId) {
            if (L3Common.isNullOrEmpty(selector))
                return '';
            return selector.getAttribute(targetId);
        },


        // SCエリア切替
        onbtnScArea: function () {
            var right = $("#scArea").css("right").replace("px", "");
            if (right >= 10) {
                // SCエリアを閉じる
                $("#scArea").animate({ "right": "0px" }, "slow",
                    function () {
                        L30332.changeDisp("ScTitle", false);
                        L30332.changeDisp("ScAreaList", false);
                    });
            } else {
                // SCエリアを開く
                $("#scArea").animate({ "right": "270px" }, "slow");
                L30332.changeDisp("ScTitle", true);
                L30332.changeDisp("ScAreaList", true);
            }
        },

        // 表示切替
        changeDisp: function (id, flag) {
            if (flag) {
                $("#" + id).css("display", "");
            } else {
                $("#" + id).css("display", "none");
            }
        }
    };

    /**
     * ビジネスロジック
     * @typedef {object} L30332Biz
     * @constructor
     */
    L30332Biz = {
        
        /* 全顧客情報を取得する */
        GetAllCstmrInfo : function (callback){

            L3Common.get(L30332Model.Setting.Action.GetAllCstmr, 
                         function (data, textStatus, xhr) {
                             try{
                                 var xml = $.parseXML(data.trim());
                                 if (xml != null) {
                                     $(xml).find(".TFloorChipArea").each(function (index, elm) {
                                         L30332.TFloorRefresh(this);
                                     });

                                     L30332.setDraggable($('.L30337-divChip'));
                                 }
                                 if ($.isFunction(callback)) {
                                     callback();
                                 }
                             } catch (e) {}
                         }, 
                         function (XMLHttpRequest, textStatus, errorThrown) {
                             if ($.isFunction(callback)) {
                                 callback();
                             }
                             L30332Biz.aJaxErr(L30332Model.ErrMsg[0], XMLHttpRequest, textStatus, errorThrown);
                         });
        },
            
        /* フロア単位の顧客情報を取得する */
        GetTFloorCstmrInfo : function (aTFloor) {

            L3Common.get(L30332Model.Setting.Action.GetTFloorCstmr + "?cdTFloor=" + aTFloor,
                          function (data, textStatus, xhr) {
                              try {
                                  var xml = $.parseXML(data.trim());
                                  if (xml != null) {
                                      $(xml).find(".TFloorChipArea").each(function (index, elm) {
                                          L30332.TFloorRefresh(this);
                                      });
                                      L30332.setDraggable($('.L30337-divChip'));
                                  }

                                  if ($.isFunction(callback)) {
                                      callback();
                                  }
                              } catch (e) { }
                          }, 
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[0], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* 来店単位の顧客情報を取得する */
        GetRttCstmrInfo : function (aRtt) {

            L3Common.post(L30332Model.Setting.Action.GetRttCstmr,
                          {
                              rttId: rtt,
                          }, 
                          function(data, textStatus, xhr){
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[0], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* チップ単位の顧客情報を取得する */
        GetChipCstmrInfo : function (aRtt, aNoChip) {
            
            L3Common.post(L30332Model.Setting.Action.GetChipCstmr,
                          {
                              rttId: rtt,
                              noChip: aNoChip
                          }, 
                          function(data, textStatus, xhr){
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[0], XMLHttpRequest, textStatus, errorThrown);
                          });
        },
        
        /* スタッフの情報を取得する */
        GetScInfo : function () {
            
            L3Common.post(L30332Model.Setting.Action.GetSc,
                          {}, 
                          function(data, textStatus, xhr){
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[1], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* お客様位置を登録する */
        SetMoveVisitor : function (aRttid, aChipNo, aOrgTFloor, aOrgTArea, aDstTFloor, aDstTArea) {
            
            L3Common.post(L30332Model.Setting.Action.SetVisitorMove,
                          {
                              rttid: aRttid,
                              chipNo: aChipNo, 
                              orgTFloor: aOrgTFloor, 
                              orgTArea: aOrgTArea, 
                              dstTFloor: aDstTFloor, 
                              dstTArea: aDstTArea,
                              tsiji: false
                          }, 
                          function (data, textStatus, xhr) {
                              if (data != "0"){
                                  L3Common.ErrDailog(L30332Model.ErrMsg[2]);
                              }
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[2], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* お客様を退店登録する */
        SetTaitenVisitor : function (aRttid, aChipNo, aCstmrId) {
            
            L3Common.post(L30332Model.Setting.Action.SetVisitorTaiten,
                          {
                              rttid: aRttid,
                              chipNo: aChipNo,
                              cstmrId: aCstmrId
                          }, 
                          function(data, textStatus, xhr){
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[3], XMLHttpRequest, textStatus, errorThrown);
                          });
        },
        
        /* SCをお客様に紐づける */
        SetStaffBind : function (arttId, aScId) {
            
            L3Common.post(L30332Model.Setting.Action.SetScStaffBind,
                          {
                              rttId: arttId,
                              scId: aScId
                          }, 
                          function(data, textStatus, xhr){
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[4], XMLHttpRequest, textStatus, errorThrown);
                          });
        },
        
        /* SCをお客様に紐づを解除する */
        SetStaffUnbind : function (arttId, aScId) {
            
            L3Common.post(L30332Model.Setting.Action.SetScStaffUnBind,
                          {
                              rttId: arttId,
                              scId: aScId
                          }, 
                          function(data, textStatus, xhr){
                          },
                          function (XMLHttpRequest, textStatus, errorThrown) {
                              L30332Biz.aJaxErr(L30332Model.ErrMsg[5], XMLHttpRequest, textStatus, errorThrown);
                          });
        },

        /* aJaxエラー時の処理 */
        aJaxErr: function (msg, XMLHttpRequest, textStatus, errorThrown)
        {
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

    // ドラッグ
    L30332.setDraggable($('.L30337-divChip'));

    /* フロアへドロップ */
    $(".TFloorArea").droppable({
        accept: ".L30337-divChip",
        drop: function (event, ui) {

            var id = L30337Model.draggingData.rttId;
            var no = L30337Model.draggingData.chipNo;
            var orgTFloor = L30337Model.draggingData.floorCd;
            var orgTArea = L30337Model.draggingData.areaCd;

            var dstTFloor = event.target.getAttribute('data-tFloor');
            var dstTArea = event.target.getAttribute('data-tarea');

            // 別フロアへの移動時のみ
            if (orgTFloor != dstTFloor) {
                // お客様移動処理
                L30332Biz.SetMoveVisitor(id, no, orgTFloor, orgTArea, dstTFloor, dstTArea);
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
    
});