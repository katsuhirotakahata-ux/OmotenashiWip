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
         * 登録ボタン 
         */
        onbtnRegister: function () {
            // 更新情報を格納するパラメータ
            var para = [];

            // テーブル情報からパラメータを設定
            var tr = $('[id*=L30403-Parea-]');
            $(tr).each(function (index, val) {

                // 現在の駐車不可台数
                var current = Number($('#L30403-Parea-' + index).children('.L30403-Table-Count').text());

                // 駐車不可台数の初期値
                var initValue = Number($('#L30403-Parea-' + index).attr('initValue'));

                // 駐車不可台数が変更されている場合のみパラメータを設定
                if (current !== initValue) {
                    // 駐車エリアコード
                    var cd = $('#L30403-Parea-' + index).attr('cd');

                    var obj = L30403Model._createUpdatePara(cd, current);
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

            // 現在の駐車不可台数
            var current = Number($('#L30403-Parea-' + id).children('.L30403-Table-Count').text());

            // 駐車不可台数上限
            var max = Number($('#L30403-Parea-' + id).attr('max'));

            // 最大駐車可能台数未満ならば、+1 する
            if (current < max) {
                current += 1;
                // 描画を更新する
                $('#L30403-NuDisable-' + id).text(current);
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

            // 現在の駐車不可台数
            var current = Number($('#L30403-Parea-' + id).children('.L30403-Table-Count').text());

            // 0 より大きい値ならば、-1 する
            if (current > 0) {
                current -= 1;
                // 描画を更新する
                $('#L30403-NuDisable-' + id).text(current);
            }

            // 登録ボタンの活性状態を制御
            this._checkRegisterButton();
        },

        /** 
         * 登録ボタンの活性状態を制御 
         */
        _checkRegisterButton: function () {
            
            var isEnable = true;

            // テーブル情報からパラメータを設定
            var tr = $('[id*=L30403-Parea-]');
            $(tr).each(function (index, val) {

                // 現在の駐車不可台数
                var current = Number($('#L30403-Parea-' + index).children('.L30403-Table-Count').text());

                // 駐車不可台数の初期値
                var initValue = Number($('#L30403-Parea-' + index).attr('initValue'));

                if (current !== initValue) {
                    isEnable = false;
                    return false;
                }
            });

            if (isEnable) {
                $('#L30403-Regist').prop('disabled', true).removeClass('L3-btnShadow').addClass('L3-btn-Disable');
            }
            else {
                $('#L30403-Regist').prop('disabled', false).removeClass('L3-btn-Disable').addClass('L3-btnShadow');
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
                    aData: para
                });
            p.done(function (response) {
                if (response === L3Const.ERR_CODE.SUCCESS) {
                    setTimeout(function () { parent.L30402.closePopup(false) }, 1);
                }
                else {
                    alert(L30403Model.Setting.ErrMsg);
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

    /* 処理中パネル非表示 */
    L30403._LoadComplete();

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