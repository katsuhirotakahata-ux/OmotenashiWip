//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 岡田
// 作成日：2016/10/07
// 更新履歴      更新日           担当者           内容
// 00.01.00      2016/11/16       NTPS 岡田        新規作成
//

/**
 * @fileOverview お客様詳細(L30303).
 */

/**
 * グローバル変数.
 */
var L30303;
var L30303Biz;
var L30303Model;
var L30303Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面内Model.
     */
    L30303Model = {

        /* 設定 */
        Setting: {
            
            /* 会社コード */
            cdKaisya: '',

            /* 店舗コード */
            cdTenpo: '',

            /* 車両ID */
            idVehicle: -1,
            
            /* 顧客ID */
            idCustomer: -1,

            /* 来店通知ID */
            idRtt: -1,

            /* ToDoID */
            idTodo: -1,

            /* チップID */
            chipNo: -1,
        },
    },

    /**
     * 画面内定数.
     */
    L30303Const = {

    },

    /**
     * 画面処理.
     */
    L30303 = {

        /**
         * 初期表示
         */
        Load: function () {
            /* 各部品の描画 */

            /* 各パラメータ設定 */
            var kaisyaCd = L30303Model.Setting.cdKaisya;
            var tenpoCd = L30303Model.Setting.cdTenpo;
            var vclCd = L30303Model.Setting.idVehicle;
            var cstmrCd = L30303Model.Setting.idCustomer;
            var todoId = L30303Model.Setting.idTodo;
            var rttCd = L30303Model.Setting.idRtt;

            /* クエリストリングを取得 */
            var query = L3Common.getUrlVars();
            L30303Model.Setting.chipNo = query.chipNo;
            var chipNo = L30303Model.Setting.chipNo;

            // 並列に読み込み
            $.when(
                //OC9L00206.load(kaisyaCd, vclCd, cstmrCd, rttCd),             // お客様情報
                OC9L00207.load(kaisyaCd, vclCd, cstmrCd),                    // 車両情報
                OC9L00214.load(kaisyaCd, tenpoCd, rttCd),                    // 作業状況
                OC9L00213.load(kaisyaCd, tenpoCd, rttCd),                    // 来店者情報
                OC9L00215.load(kaisyaCd, tenpoCd, cstmrCd, rttCd, chipNo)//,   // 来店者メモ情報
                //OC9L00210.load(kaisyaCd, todoId)//,                            // 留意事項
                //OC9L00211.load(kaisyaCd, null, vclCd, cstmrCd)               // ToDoリスト 
            )
            .done(function () {
                // 全データの読み込みが完了
            })
            .fail(function (msg) {
                // エラーが発生
                alert(msg);
            });
        },

        /**
         * 更新
         */
        Commit: function () {

          //// 順番に保存
          OC9L00206.commit()             // お客様情報
          .then(OC9L00213.commit)        // 来店者情報
          //.then(OC9L00210.commit)        // 留意事項
          //.then(OC9L00211.commit)        // ToDoリスト 
          .done(function () {
              //
          })
          .fail(function (msg) {
              // エラーが発生
              alert(msg);
          });
        },
        
        /**
         * 更新ボタンをクリック
         */
        OnClickRegist: function () {
        },
        
        /**
         * 呈茶実績ボタンをクリック
         */
        OnClickActual: function () {
            /* 変更内容の登録 */
            L30303.Commit();
        },

        /**
         * 画面を閉じる
         */
        OpenPopupTeicyaJisseki: function (bool) {
            parent.L30302.closePopup(bool);
        },

        /**
         * 画面を閉じる
         */
        Close: function (bool) {
            parent.L30302.closePopup(bool);
        }
    },

    /**
     * ビジネスロジック.
     */
    L30303Biz = {

    }

})();

/**
 * 画面イベント処理.
 */
$(function () {

    /* 更新ボタン */
    $("#30303_regist").on("click", function () {
        L30303.OnClickRegist();
    }),

    /* 閉じるボタン */
    $("#L30303_close").on("click", function () {
        L30303.Close(false);
    }),

    /* ×ボタン */
    $("#common-details-close-img").on("click", function () {
        L30303.Close(false);
    })

});
