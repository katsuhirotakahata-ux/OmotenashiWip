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
        IdxWorkTime: 0,
        
        /* 作業人数設定id件数 */
        IdxVisitorTime: 0,
        
        /* Action URL  */
        Action: {

            /* 時間設定画面取得 */
            GetTimeView: '',

            /* マスタデータ登録 */
            SetMasterData: '',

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
        setWashWorkNumRow: function () {

            var idx = L00252Model.IdxWorkTime;

            var visitor = $('#wwn_vtr0').val();
            var vehicle = $('#wwn_ve0').val();

            var html = [];
            html.push('<div id="wwn_row' + idx + '" class="leftArea-list">');
            html.push('    <div id="wwn_del' + idx + '" class="wwn-list-Area1">');
            html.push('        <img class="wwn-list-Area1-del" draggable="false" src="/Image/SC9L00252/close_button2.png"/>');
            html.push('    </div>');
            html.push('    <div class="leftArea-list-Area2">');
            html.push('        <div class="leftArea-list-Area-data">');
            html.push('            <div id="wwn_vtr_minus' + idx + '" class ="wwn-arrow wwn-vtr-left"><p class="arrow">＜</p></div>');
            html.push('            <div class ="wwn-vtr">');
            html.push('                <input id="wwn_vtr' + idx + '" class="wwn-data" value="' + visitor + '" maxlength="2" /><p class="wwn-data">人</p>');
            html.push('            </div>');
            html.push('            <div id="wwn_vtr_plus' + idx + '" class ="wwn-arrow wwn-vtr-right"><p class="arrow">＞</p></div>');
            html.push('');
            html.push('            <div id="wwn_ve_minus' + idx + '" class ="wwn-arrow wwn-ve-left"><p class="arrow">＜</p></div>');
            html.push('            <div class ="wwn-ve">');
            html.push('                <input id="wwn_ve' + idx + '" class="wwn-data" value="' + vehicle + '" maxlength="2" /><p class="wwn-data">台</p>');
            html.push('            </div>');
            html.push('            <div id="wwn_ve_plus' + idx + '" class ="wwn-arrow wwn-ve-right"><p class="arrow">＞</p></div>');
            html.push('        </div>');
            html.push('    </div>');
            html.push('</div>');

            // テーブルに追加する
            $("#wwnList").append(html.join(''));

            // ボタンのイベントを有効化
            L00252.setWashWorkNumEventBind();

            // id使用分をカウントする
            L00252Model.IdxWorkTime += 1;
        },

        // 作業時間設定エリアのエベント有効化
        setWashWorkNumEventBind: function () {

            // 人数プラス
            $('[id*=wwn_vtr_plus]').off('click');
            $('[id*=wwn_vtr_plus]').on("click", function () {
                L00252.setChangeCntType(L00252Const.VISITOR, 1, $('#wwn_vtr' + $(this)[0].id.replace('wwn_vtr_plus', '')));
            });
            // 人数マイナス
            $('[id*=wwn_vtr_minus]').off('click');
            $('[id*=wwn_vtr_minus]').on("click", function () {
                L00252.setChangeCntType(L00252Const.VISITOR, -1, $('#wwn_vtr' + $(this)[0].id.replace('wwn_vtr_minus', '')));
            });

            // 台数プラス
            $('[id*=wwn_ve_plus]').off('click');
            $('[id*=wwn_ve_plus]').on("click", function () {
                L00252.setChangeCntType(L00252Const.VEHICLE, 1, $('#wwn_ve' + $(this)[0].id.replace('wwn_ve_plus', '')), 1);
            });
            // 台数マイナス
            $('[id*=wwn_ve_minus]').off('click');
            $('[id*=wwn_ve_minus]').on("click", function () {
                L00252.setChangeCntType(L00252Const.VEHICLE, -1, $('#wwn_ve' + $(this)[0].id.replace('wwn_ve_minus', '')), -1);
            });

            // 削除ボタン
            $('[id*=wwn_del]').off('click');
            $('[id*=wwn_del]').on("click", function () {
                $('#WorkTimeRow' + $(this)[0].id.replace('wwn-del', '')).remove();
            });
        },
        
        // 人数設定画面を登録する
        setWashTimeRow: function () {

            var idx = L00252Model.IdxVisitorTime;

            var st = $('#wt_start0').val();
            var ed = $('#wt_end0').val();
            var vtr = $('#wt_vtr0').val();

            var html = [];
            html.push('');

            // テーブルに追加する
            $("#wtList").append(html.join(''));

            // ボタンのイベントを有効化
            L00252.setWorkTimeEventBind();

            // id使用分をカウントする
            L00252Model.IdxVisitorTime += 1;
        },

        // 作業時間設定エリアのエベント有効化
        setWorkTimeEventBind: function () {

            // 台数プラス
            $('[id*=wt_vtr_plus]').off('click');
            $('[id*=wt_vtr_plus]').on("click", function () {
                L00252.setChangeCntType(L00252Const.VISITOR, 1, $('#wt_vtr' + $(this)[0].id.replace('wt_vtr_plus', '')), 1);
            });
            // 台数マイナス
            $('[id*=wt_vtr_minus]').off('click');
            $('[id*=wt_vtr_minus]').on("click", function () {
                L00252.setChangeCntType(L00252Const.VISITOR, -1, $('#wt_vtr' + $(this)[0].id.replace('wt_vtr_minus', '')), -1);
            });

            // 削除ボタン
            $('[id*=wwn_del]').off('click');
            $('[id*=wwn_del]').on("click", function () {
                $('#WorkTimeRow' + $(this)[0].id.replace('wwn-del', '')).remove();
            });
            
            /* 時刻表示イベントハンドラ追加 */
            $('.wt-time-btn').off()
            $('.wt-time-btn').on('click', L00252.timeEventHandler);

        },
        
        /**
         * 時刻表示イベントハンドラ
         */
        timeEventHandler: function (event) {
            var a = 1;
            $.when(
                $.ajax({
                    url: L00252Model.Action.GetTimeView,
                    type: 'GET',
                    async: true,
                    success: function (data) { }
                })
            ).done(function (data) {
                $("body").append(data);

                var target = event.target.getAttribute('data-vcnt');
                var start = $('#wt_start_data' + target)[0].innerText;
                var end = $('#wt_end_data' + target)[0].innerText;
                var now = new Date()
                L00253.OpenDialog({
                    Title: '洗車時間指定',
                    StartTime: now.getFullYear() + '/' + (now.getMonth() + 1) + '/' + now.getDay() + ' ' + start,
                    EndTime: now.getFullYear() + '/' + (now.getMonth() + 1) + '/' + now.getDay() + ' ' + end,
                    DispDateFlag: false,
                    Interval: 60
                },
                function (data) {
                    $('#wt_start_data' + target)[0].innerText = L00252Biz.cnvTime(data.StartTime);
                    $('#wt_end_data' + target)[0].innerText =  L00252Biz.cnvTime(data.EndTime);
                },
                function () {
                })
            })
        },

    };

    /**
     * ビジネスロジック
     */
    L00252Biz = {

        // 時間変換
        cnvTime: function (date) {
            var s = new Date(date)
            return L00252Biz.pad(s.getHours(), 2) + ':' + L00252Biz.pad(s.getMinutes(), 2);

        },
        
        pad: function (str, max) {
            str = str.toString();
            return str.length < max ? L00252Biz.pad("0" + str, max) : str;
        },
    };

})();

/**
 * 画面イベント処理.
 */
$(function () {

    // 作業時間設定エリアのエベント有効化
    L00252.setWashWorkNumEventBind();

    // 作業人数設定エリアのエベント有効化
    L00252.setWorkTimeEventBind();

    // 作業時間設定 - 追加ボタン
    $('#btnWwnAdd').on("click", function () {
        L00252.setWashWorkNumRow();
    });

    // 作業人数設定 - 追加ボタン
    $('#btnWtAdd').on("click", function () {
        L00252.setWashTimeRow();
    });


});

