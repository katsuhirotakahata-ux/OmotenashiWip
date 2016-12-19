/**
 * @fileOverview 駐車不可台数設定(L30403).
 */

/**
 * グローバル変数.
 */
var L30403;
var L30403Biz;
var L30403Model;
var L30403Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面Model.
     */
    L30403Model = {

        /**
         * 設定
         */
        Setting: {

            /**
             * アプリケーションのベースURL
             * @type {string}
             */
            BaseUrl: '',

            /**
             * Action URL
             */
            Action: {
                RegisterMasterTable: '',

            },

            /**
             * エラーメッセージ 
             */
            ErrMsg: '',
        },

        /** 
         * マスタ更新時のパラメータobj作成 
         */
        _createUpdatePara: function (pareaCd, disableNu) {
            var obj = {
                PareaCd: pareaCd,
                DisableNu: disableNu
            };
            return obj;
        },

        /**
         * 取得情報配列
         */
        PareaInfo: [],
    },

    /**
     * 画面内定数.
     */
    L30403Const = {},

    /**
     * 画面処理.
     */
    L30403 = {

        /**
         * 画面取得時、テーブル情報を配列に格納
         */
        load: function () {
            
            // テーブル情報からパラメータを設定
            var tr = $('[id*=L30403-Parea-]');
            $(tr).each(function (index, val) {
                var cd = $(val).children('.L30403-Table-Cd').text();
                var nu = $(val).children('.L30403-Table-Count').text();
                var capa = $(val).children('.L30403-Table-Capa').text();
                var obj = {
                    Cd: cd,
                    InitDisableNu: Number(nu),
                    DisableNu: Number(nu),
                    Capa: Number(capa)
                };
                L30403Model.PareaInfo.push(obj);
            });

            /* 処理中パネル非表示 */
            L30403._LoadComplete();
        },

        /** 
         * 登録ボタン 
         */
        onbtnRegister: function () {
            // 更新情報を格納するパラメータ
            var para = [];

            // 取得情報配列からパラメータを設定
            $.each(L30403Model.PareaInfo, function (index, val) {
                // 駐車不可台数が変更されている場合のみパラメータを設定
                if (!L3Common.isNullOrEmpty(val.Cd) && val.DisableNu !== val.InitDisableNu) {
                    var obj = L30403Model._createUpdatePara(val.Cd, val.DisableNu);
                    para.push(obj);
                }
            });

            // DB登録
            L30403Biz._setMasterTable(para);
        },

        /**
         * + ボタン 
         */
        onbtnPlus: function (ev) {
            // 押された箇所を取得
            var id = Number($(ev).attr('id').replace("L30403-Plus-", ""));

            // 最大駐車可能台数未満ならば、+1 する
            if (L30403Model.PareaInfo[id].DisableNu < L30403Model.PareaInfo[id].Capa) {
                L30403Model.PareaInfo[id].DisableNu += 1;
                // 描画を更新する
                $('#L30403-NuDisable-' + id).text(L30403Model.PareaInfo[id].DisableNu);
            }

            // 登録ボタンの活性状態を制御
            this._checkRegisterButton();
        },

        /** 
         * - ボタン 
         */
        onbtnMinus: function (ev) {
            // 押された箇所を取得
            var id = Number($(ev).attr('id').replace("L30403-Minus-", ""));

            // 0 未満ならば、-1 する
            if (L30403Model.PareaInfo[id].DisableNu > 0) {
                L30403Model.PareaInfo[id].DisableNu -= 1;
                // 描画を更新する
                $('#L30403-NuDisable-' + id).text(L30403Model.PareaInfo[id].DisableNu);
            }

            // 登録ボタンの活性状態を制御
            this._checkRegisterButton();
        },

        /** 
         * 登録ボタンの活性状態を制御 
         */
        _checkRegisterButton: function () {
            
            var isEnable = true;

            $.each(L30403Model.PareaInfo, function (index, val) {
                // 各行の要素が初期値と異なれば登録ボタンを有効にする
                if (val.DisableNu !== val.InitDisableNu) {
                    $('#L30403-Regist').prop('disabled', false).removeClass('L3-btn-Disable').addClass('L3-btnShadow');
                    isEnable = false;
                    return false;
                }
            });

            if (isEnable) {
                $('#L30403-Regist').prop('disabled', true).removeClass('L3-btnShadow').addClass('L3-btn-Disable');
            }
        },

        /**
         * 処理中パネル表示
         */
        _Loading: function () {
            $("#L30403-divLoadingIcon").css("visibility", "visible");
        },

        /**
         * 処理中パネル非表示
         */
        _LoadComplete: function () {
            $("#L30403-divLoadingIcon").css("visibility", "hidden");
        },
    },

    /**
     * ビジネスロジック.
     */
    L30403Biz = {

        /* マスタ登録 */
        _setMasterTable: function (para) {

            /* 処理中パネル表示 */
            L30403._Loading();

            var p = L3Common.post(L30403Model.Setting.Action.RegisterMasterTable,
                {
                    jsonDataList: JSON.stringify(para)
                });
            p.done(function (response) {
                if (response === L3Const.ERR_CODE.SUCCESS) {
                    setTimeout(function () { parent.L30402.closePopup(false) }, 1);
                }
                else {
                    alert(L30403Model.Setting.ErrMsg + response);
                }

                /* 処理中パネル非表示 */
                L30403._LoadComplete();
            });
            p.fail(function (response) {
                alert(L30403Model.Setting.ErrMsg + response);

                /* 処理中パネル非表示 */
                L30403._LoadComplete();
            });
        }
    }

})();

$(function () {

    // 画面読み込み時処理
    L30403.load();

    // 登録ボタン
    $('#L30403-Regist').on('click', function () {
        // 登録処理
        L30403.onbtnRegister();
    });

    // キャンセルボタン
    $('#L30403-Cancel').on('click', function () {
        // ポップアップを閉じる
        parent.L30402.closePopup(false);
    });

    // + ボタン
    $('[id*=L30403-Plus-]').on('click', function () {
        L30403.onbtnPlus(this);
    });

    // - ボタン
    $('[id*=L30403-Minus-]').on('click', function () {
        L30403.onbtnMinus(this);
    });
});