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

        FUNC_ID: 'SC9L30302',                   // 機能ID 
    },

    /**
     * 画面内Model.
     */
    L30332Model = {

        /* 会社コード       */
        CdKaisya: '',

        /* 店舗コード       */
        CdTenpo: '',         

        /* エラーメッセージ */
        ErrMsg: [],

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
     * @typedef {object} L30302Biz
     * @constructor
     */
    L30302Biz = function () {
        
        /* 全顧客情報を取得する */
        GetAllCstmrInfo = function (){

            L3Common.post(L30332Model.Setting.Action.GetAllCstmr, 
                          {}, 
                          function(data, textStatus, xhr){
                          }, 
                          function(data, textStatus, xhr){
                          });
        },
            
        /* フロア単位の顧客情報を取得する */
        GetTFloorCstmrInfo = function (aTFloor) {

            L3Common.post(L30332Model.Setting.Action.GetTFloorCstmr, 
                          {
                              cdTFloor: aTFloor
                          }, 
                          function(data, textStatus, xhr){
                          }, 
                          function(data, textStatus, xhr){
                          });
        },

        /* 来店単位の顧客情報を取得する */
        GetRttCstmrInfo = function (aRtt) {

            L3Common.post(L30332Model.Setting.Action.GetRttCstmr,
                          {
                              rttId: rtt,
                          }, 
                          function(data, textStatus, xhr){
                          }, 
                          function(data, textStatus, xhr){
                          });
        },

        /* チップ単位の顧客情報を取得する */
        GetChipCstmrInfo = function (aRtt, aNoChip) {
            
            L3Common.post(L30332Model.Setting.Action.GetChipCstmr,
                          {
                              rttId: rtt,
                              noChip: aNoChip
                          }, 
                          function(data, textStatus, xhr){
                          }, 
                          function(data, textStatus, xhr){
                          });
        },
        
        /* スタッフの情報を取得する */
        GetScInfo = function () {
            
            L3Common.post(L30332Model.Setting.Action.GetSc,
                          {}, 
                          function(data, textStatus, xhr){
                          }, 
                          function(data, textStatus, xhr){
                          });
        },

        /* お客様位置を登録する */
        SetMoveVisitor = function () {
            
            L3Common.post(L30332Model.Setting.Action.SetVisitorMove,
                          {
                              cdTFloor:tFloor
                          }, 
                          function(data, textStatus, xhr){
                          }, 
                          function(data, textStatus, xhr){
                          });
        },

        /* お客様を退店登録する */
        SetTaitenVisitor = function () {
            
            L3Common.post(L30332Model.Setting.Action.SetVisitorTaiten,
                          {
                              cdTFloor:tFloor
                          }, 
                          function(data, textStatus, xhr){
                          }, 
                          function(data, textStatus, xhr){
                          });
        },
        
        /* SCをお客様に紐づける */
        SetStaffBind = function () {
            
            L3Common.post(L30332Model.Setting.Action.SetScStaffBind,
                          {
                              cdTFloor:tFloor
                          }, 
                          function(data, textStatus, xhr){
                          }, 
                          function(data, textStatus, xhr){
                          });
        },
        
        /* SCをお客様に紐づを解除する */
        SetStaffUnbind = function () {
            
            L3Common.post(L30332Model.Setting.Action.SetScStaffUnBind,
                          {
                              cdTFloor:tFloor
                          }, 
                          function(data, textStatus, xhr){
                          }, 
                          function(data, textStatus, xhr){
                          });
        }
    };

})();

/**
 * 画面イベント処理.
 */
$(function () {

    /* SC表示/非表示ボタン */
    $("#btnScArea").on("click", function () {
        L30332.onbtnScArea();
    })
});