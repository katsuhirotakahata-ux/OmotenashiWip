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
var L00252;
var L00252Biz;
var L00252Model;
var L00252Const;

/**
 * 内部処理.
 */
(function () {
    "use strict";

    /**
     * 画面内定数.
     */
    L00252Const = {
        VISITOR : "1",    // 人数変更
        VEHICLE : "2",    // 台数変更
    },

    /**
     * 画面内Model.
     */
    L00252Model = {

        /* 作業時間設定id件数 */
        WorkTimeIdxCnt:0,
        
        /* 作業人数設定id件数 */
        PeopleWorkIdxCnt: 0,
        
        /* 設定 */
        Setting: {

            /* Action URL  */
            Action: {

                /* マスタデータ取得 */
                GetMasterData: '',

                /* マスタデータ登録 */
                SetMasterData: '',

            },
        },
    },

    /**
     * 画面処理.
     */
    L00252 = {
                
        // 数値を増減させる
        setChangeCntType: function (type, val, target) {
            
            var min = 0; var max = 0;
            switch (type) {
                case L00252Const.VISITOR:   // 人数変更時
                    min = 1; max = 99;
                    break;
                case L00252Const.VEHICLE:   // 台数変更時
                    min = 1; max = 60;
                    break;
            }

            // 増減させる
            L00252.setChangeCntValue(target, val, min, max);
        },

        // 増減させた値をセットする
        setChangeCntValue: function (target, val, min, max) {
            // 文字列チェック
            var targetVal = parseInt(target.val());
            if (targetVal == NaN) {
                return;
            }

            // 範囲チェックしてセット
            targetVal += val;
            if (min <= targetVal && targetVal <= max) {
                target.val(targetVal);
            }
        },

        // 人数設定画面を登録する
        setInertRow: function () {

            var idx = L00252Model.WorkTimeIdxCnt;

            var visitor = $('#WTVisitor0').val();
            var vehicle = $('#WTVehicle0').val();

            var html = [];
            html.push('<div id="WorkTimeRow' + idx + '" class="leftArea-list">');
            html.push('    <div id="WorkTimeDel' + idx + '" class="leftArea-list-Area1">');
            html.push('        <img class="leftArea-list-Area1-del" draggable="false" src="Image/SC9L00252/close_button2.png"/>');
            html.push('    </div>');
            html.push('    <div class="leftArea-list-Area2">');
            html.push('        <div class="leftArea-list-Area-data">');
            html.push('            <div id="WTVisitorMinus' + idx + '" class ="arrowbtn visitor-left"><p class="arrow">＜</p></div>');
            html.push('            <div class ="visitor">');
            html.push('                <input id="WTVisitor' + idx + '" class="lblData" value="' + visitor + '" maxlength="2" /><p class="lblData">人</p>');
            html.push('            </div>');
            html.push('            <div id="WTVisitorPlus' + idx + '" class ="arrowbtn visitor-right"><p class="arrow">＞</p></div>');
            html.push('');
            html.push('            <div id="WTVehicleMinus' + idx + '" class ="arrowbtn vehicle-left"><p class="arrow">＜</p></div>');
            html.push('            <div class ="vehicle">');
            html.push('                <input id="WTVehicle' + idx + '" class="lblData" value="' + vehicle + '" maxlength="2" /><p class="lblData">台</p>');
            html.push('            </div>');
            html.push('            <div id="WTVehiclePlus' + idx + '" class ="arrowbtn vehicle-right"><p class="arrow">＞</p></div>');
            html.push('        </div>');
            html.push('    </div>');
            html.push('</div>');

            // テーブルに追加する
            $("#WorkTimeAddArea").append(html.join(''));

            // ボタンのイベントを有効化
            L00252.setWorkTimeEventBind();

            // id使用分をカウントする
            L00252Model.WorkTimeIdxCnt += 1;
        },

        // 作業時間設定エリアのエベント有効化
        setWorkTimeEventBind: function () {

            $('[id*=WTVisitorPlus]').off('click');
            $('[id*=WTVisitorMinus]').off('click');
            $('[id*=WTVehiclePlus]').off('click');
            $('[id*=WTVehicleMinus]').off('click');
            $('[id*=WorkTimeDel]').off('click');

            // 人数プラス
            $('[id*=WTVisitorPlus]').on("click", function () {
                L00252.setChangeCntType(L00252Const.VISITOR, 1, $('#WTVisitor' + $(this)[0].id.replace('WTVisitorPlus', '')));
            });

            // 人数マイナス
            $('[id*=WTVisitorMinus]').on("click", function () {
                L00252.setChangeCntType(L00252Const.VISITOR, -1, $('#WTVisitor' + $(this)[0].id.replace('WTVisitorMinus', '')));
            });

            // 台数プラス
            $('[id*=WTVehiclePlus]').on("click", function () {
                L00252.setChangeCntType(L00252Const.VEHICLE, 1, $('#WTVehicle' + $(this)[0].id.replace('WTVehiclePlus', '')), 1);
            });

            // 台数マイナス
            $('[id*=WTVehicleMinus]').on("click", function () {
                L00252.setChangeCntType(L00252Const.VEHICLE, -1, $('#WTVehicle' + $(this)[0].id.replace('WTVehicleMinus', '')), -1);
            });

            // 削除ボタン
            $('[id*=WorkTimeDel]').on("click", function () {
                $('#WorkTimeRow' + $(this)[0].id.replace('WorkTimeDel', '')).remove();
            });
        },

    };

    /**
     * ビジネスロジック
     */
    L00252Biz = {

    };

})();

/**
 * 画面イベント処理.
 */
$(function () {

    // 作業時間設定エリアのエベント有効化
    L00252.setWorkTimeEventBind();

    // 追加ボタン
    $('#btnWorkTimeAdd').on("click", function () {
        L00252.setInertRow();
    });


});

