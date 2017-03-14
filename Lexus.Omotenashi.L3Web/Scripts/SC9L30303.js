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

        controllerPath: '',              /* コントロールパス */
        commitAction: "0",               /* コミットの更新トリガー */
        commitAreaInfo: null,            /* 来店者メモから取得したエリア情報   */
        commitIsMarge: false,            /* コピーチップをマージするかのフラグ */

        params: null,                     /* 各部品のパラメータ */

        Setting: {                       /* 設定           */
            cdKaisya: '',                /* 会社コード     */
            cdTenpo: '',                 /* 店舗コード     */
            idVehicle: null,             /* 車両ID         */
            idCustomer: -1,              /* 顧客ID         */
            idCustomerChip: -1,          /* 顧客ID(チップ) */
            idRtt: -1,                   /* 来店通知ID     */
            idTodo: -1,                  /* ToDoID         */
            chipNo: -1,                  /* チップID       */
            cdYoyaku: -1,                /* 予約ID         */
            dtYoyaku: ''                 /* 予約日         */
        },
    }, 
    /**
     * 画面内定数.
     */
    L30303Const = {

        /* 更新トリガー */
        ACTION: {
            NONE: "0",
            TEICYA_JISSEKI: "1",
            UPDATE_BUTTON: "2"
        }

    },

    /**
     * 画面処理.
     */
    L30303 = {

        /**
         * 初期表示
         */
        Load: function () {

            /* 処理中パネル表示 */
            L30303._Loading();

            // 一括で読み込み
            $.ajax({
                type: 'POST',
                url: L30303Model.controllerPath + '/LoadAll',
                data: {
                    'cdKaisya': L30303Model.Setting.cdKaisya,
                    'cdTenpo': L30303Model.Setting.cdTenpo,
                    'cdRtt': L30303Model.Setting.idRtt,
                    'chipNo': L30303Model.Setting.chipNo,
                },
                success: function (data) {

                    // 各部品へのパラメータを保持
                    L30303Model.params = data.parameter;
                    var params = L30303Model.params;
                    
                    // 全データの読み込みが完了
                    OC9L00206.setData(data.partsData.OC9L00206, params.cdKaisya, params.cdTenpo, params.idVehicle, params.idCustomer, params.idRtt, 0);
                    OC9L00207.setData(data.partsData.OC9L00207, params.cdKaisya, params.idVehicle, params.idCustomer);
                    OC9L00210.setData(data.partsData.OC9L00210, params.cdKaisya, params.cdTenpo, params.idTodo, params.cdYoyaku, params.idRtt, "店内");
                    OC9L00211.setData(data.partsData.OC9L00211, params.cdKaisya, params.cdTenpo, params.idVehicle, params.idCustomer, params.dtYoyaku, "店内");
                    OC9L00213.setData(data.partsData.OC9L00213, params.cdKaisya, params.cdTenpo, params.idRtt, params.idCustomerChip, params.noChip);
                    OC9L00214.setData(data.partsData.OC9L00214, params.cdKaisya, params.cdTenpo, params.idRtt);
                    OC9L00215.setData(data.partsData.OC9L00215, params.cdKaisya, params.cdTenpo, params.idCustomerChip, params.idRtt, params.noChip);

                    L30303._LoadComplete();                  /* 処理中パネル非表示 */
                    L30303._setReadOnly();                   /* ReadOnly設定 */

                    // 来店者変更時のコールバック関数設定
                    OC9L00213.SetCallBackVisitorChange(OC9L00215.CallBackVisitorChange);

                    // 来店者削除時のコールバック関数設定
                    OC9L00213.SetCallBackVisitorDelete(OC9L00215.CallBackVisitorDelete);

                    // 来店者情報コミット時
                    OC9L00213.SetCallBackCommit(L30303.Commit_OC9L00215);

                    // 呈茶実績ボタンをおされた時のコールバック関数
                    OC9L00215.SetCallbackTeicya(L30303.OnClickActual);

                    // コピーチップダイアログを表示するかのコールバック関数
                    OC9L00215.SetCallbackIsMargeChip(L30303.ConfirmCopyChip);

                    // 車両管理画面への遷移コールバック関数
                    OC9L00214.SetCallbackGotoVehicle(L30303.moveVehicle);

                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    // エラーが発生
                    console.error(XMLHttpRequest);
                    alert(msg);
                    $("#L30303_regist").css("background", "gray");
                    $("#L30303_regist").attr("disabled", "true");
                    L30303._LoadComplete();                  /* 処理中パネル非表示 */
                    L30303._setReadOnly();                   /* ReadOnly設定 */
                }
            });

        },
        
        // 画面の読み取り専用設定
        _setReadOnly: function () {
            //OC9L00206.setReadOnly(true);
            OC9L00207.setReadOnly(true);
        },

        // 処理中パネル非表示
        _Loading: function () {
            $("#L30303-divLoadingIcon").css("visibility", "visible");
        },
        
        // 処理中パネル非表示
        _LoadComplete: function () {
            $("#L30303-divLoadingIcon").css("visibility", "hidden");
        },

        /**
         * 各ビューを更新(来店者メモ情報以外)
         */
        Commit: function () {

          /* 処理中パネル表示 */
          L30303._Loading();

          //// 順番に保存
          OC9L00206.commit()             // お客様情報
          .then(OC9L00213.commit)        // 来店者情報
          .then(OC9L00210.commit)        // 留意事項
          .then(OC9L00211.commit)        // ToDoリスト 
          .done(function () {
              //
          })
          .fail(function (msg) {
              // エラーが発生
              alert(msg);
              L30303._LoadComplete();
          });
        },
        
        /**
         * 来店者メモ情報を更新
         */
        Commit_OC9L00215: function (obj) {
            
            // エリア情報取得
            L30303Model.commitAreaInfo = OC9L00215.GetAreaInfo();

            OC9L00215.commit(obj, L30303Model.commitIsMarge)  // 来店者メモ情報
            .then(L30303.CommitFinally)                               // メインチップ顧客変更
            .done(function () {

                // 処理中パネル非表示
                L30303._LoadComplete();

                /* 更新ボタンを押した */
                switch (L30303Model.commitAction) {
                    case L30303Const.ACTION.TEICYA_JISSEKI:   // 呈茶実績画面を表示
                        /* ローカルのごみデータを削除するため画面を再読み込みさせる */
                        L30303.Load();
                        OC9L00215.openPopupTeicya();
                        break;
                    default:                                  // 画面を閉じる
                        L30303.Close(true);
                        break;
                }
            })
            .fail(function (msg) {
                // エラーが発生
                alert(msg);
                // 処理中パネル非表示
                L30303._LoadComplete();

            });
        },
        /**
         * 更新ボタンをクリック
         */
        OnClickRegist: function () {

            // 更新ボタンからの処理
            L30303Model.commitAction = L30303Const.ACTION.UPDATE_BUTTON;

            // コピーチップを作成するかチェック
            OC9L00215.GetSameTenpoAreaChipCnt();

            // 各ビューの更新処理
            //L30303.Commit();
        },
        
        /**
         * 呈茶実績ボタンをクリック
         */
        OnClickActual: function () {

            // 実績ボタンからの処理
            L30303Model.commitAction = L30303Const.ACTION.TEICYA_JISSEKI;

            // コピーチップを作成するかチェック
            OC9L00215.GetSameTenpoAreaChipCnt();

            // 来店者情報コミット時
            //L30303.Commit();
        },
        
        /**
         *　コピーチップの統合ダイアログを表示
         */
        ConfirmCopyChip: function (bool) {

            // マージするかのフラグを一時保存
            L30303Model.commitIsMarge = bool;

            // 来店者情報コミット時
            L30303.Commit();

        },

        /*
         * 画面を閉じる
         */
        Close: function (bool) {
            /* 遅延しないとjQueryでエラーとなる (objectがnullと。。。) */
            if (parent.L30302 != null) {
                parent.L30302.closePopup(bool);
            }

            if (parent.L30305 != null) {
                setTimeout(function () { parent.L30305.closePopup(bool) }, 10);
            }

            if (parent.L30402 != null) {
                parent.L30402.closePopup(bool);
            }
        },

        /*
         * 更新ボタン処理の後処理
         */
        CommitFinally: function () {

            var dfd = jQuery.Deferred();
            $.ajax({
                type: 'POST',
                url: L30303Model.controllerPath + '/CommitFinally',
                data: {
                    'cdKaisya': L30303Model.Setting.cdKaisya,
                    'cdTenpo': L30303Model.Setting.cdTenpo,
                    'rttId': L30303Model.Setting.idRtt,
                    'chipNo': L30303Model.Setting.chipNo,
                    'befTArea': L30303Model.commitAreaInfo.befTArea,
                    'aftTArea': L30303Model.commitAreaInfo.aftTArea,
                    'idVehicle': L30303Model.params.idVehicle
                    'befTableNo': L30303Model.commitAreaInfo.befTableNo,
                    'aftTableNo': L30303Model.commitAreaInfo.aftTableNo
                },
                success: function (data) {
                    dfd.resolve();
                },
                error: function (XMLHttpRequest, textStatus, errorThrown) {
                    console.error(XMLHttpRequest);
                    dfd.reject('通知失敗: ' + getAjaxErrorMessage(XMLHttpRequest, textStatus, errorThrown));
                }
            });
            return dfd.promise();
        },

        moveVehicle: function () {
            var rttId = L30303Model.Setting.idRtt;
            var chipNo = L30303Model.Setting.chipNo;
            var vclId = L30303Model.Setting.idVehicle;
            var path = location.pathname.split('/');
            path.splice(-1, 1, 'SC9L30402');
            var str = path.reduce(function (n, elm, index) {
                return n + '/' + elm;
            }, '');
            var url = str + '?Detail=true&RttId=' + encodeURIComponent(rttId) + '&ChipNo=' + encodeURIComponent(chipNo)
                + '&VclId=' + encodeURIComponent(vclId);
            history.replaceState('', '', url.replace('//', '/'));
            window.location = url.replace('//', '/');
        }
    }

})();

/**
 * 画面イベント処理.
 */
$(function () {

    /* 更新ボタン */
    $("#L30303_regist").on("click", function () {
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