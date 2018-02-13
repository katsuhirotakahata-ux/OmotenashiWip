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
        VISITOR : "1",     // 人数変更
        VEHICLE : "2",     // 台数変更
        OUTTIME : "3",     // 外出戻り時間変更
        KEEPTIME: "4",     // SMB預かり時間変更

        OK: "",
    },

    /**
     * 画面内Model.
     */
    L00252Model = {

        /* 作業時間設定id件数 */
        IdxWorkTime: 0,
        
        /* 作業人数設定id件数 */
        IdxVisitorTime: 0,
        
        /* 取得時データ */
        befData: null,

        /* キャンセル時、登録完了時に遷移するURL */
        BackUrl: '/L0/SC9L09801',

        /* Action URL  */
        Action: {

            /* 洗車設定取得 */
            GetMasterData: '',

            /* 時間設定画面取得 */
            GetTimeView: '',

            /* マスタデータ登録 */
            Commit: '',
        },
    },

    /**
     * 画面処理.
     */
    L00252 = {

        /**************************************/
        /*      増減させた値をセットする      */
        /**************************************/
        setChangeCntType: function (type, val, target) {
            
            var min = 0; var max = 0;
            switch (type) {
                case L00252Const.VISITOR:   // 人数変更時
                    min = 1; max = 99;
                    break;
                case L00252Const.VEHICLE:   // 台数変更時
                    min = 1; max = 60;
                    break;
                case L00252Const.OUTTIME:   // 戻り時間変更
                case L00252Const.KEEPTIME:  // 預かり時間変更
                    min = 0; max = 60;
                    break;
            }

            // 増減させる
            L00252.setChangeCntValue(target, val, min, max);
        },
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
            } else if(min >= targetVal) {
                target.val(min);
            } else if (targetVal >= max) {
                target.val(max);
            }
        },

        /*********************************/
        /*     人数設定画面を追加する    */
        /*********************************/
        setWashWorkNumRow: function () {

            var idx = L00252Model.IdxWorkTime;

            var visitor = $('#wwn_vtr0').val();
            var vehicle = $('#wwn_ve0').val();

            var html = [];
            html.push('<div id="wwn_row' + idx + '" class="leftArea-list">');
            html.push('    <div class="wwn-list-Area1">');
            html.push('        <img id="wwn_del' + idx + '" class="wwn-list-Area1-del" draggable="false" src="Image/SC9L00252/close_button2.png"/>');
            html.push('    </div>');
            html.push('    <div class="leftArea-list-Area2">');
            html.push('        <div class="leftArea-list-Area-data">');
            html.push('            <div id="wwn_vtr_minus' + idx + '" class ="wwn-arrow wwn-vtr-left"><p class="arrow">＜</p></div>');
            html.push('            <div class ="wwn-vtr">');
            html.push('                <input type="text" id="wwn_vtr' + idx + '" class="wwn-data" value="' + visitor + '" maxlength="2" /><p class="wwn-lbldata">人</p>');
            html.push('            </div>');
            html.push('            <div id="wwn_vtr_plus' + idx + '" class ="wwn-arrow wwn-vtr-right"><p class="arrow">＞</p></div>');
            html.push('');
            html.push('            <div id="wwn_ve_minus' + idx + '" class ="wwn-arrow wwn-ve-left"><p class="arrow">＜</p></div>');
            html.push('            <div class ="wwn-ve">');
            html.push('                <input type="text" id="wwn_ve' + idx + '" class="wwn-data" value="' + vehicle + '" maxlength="2" /><p class="wwn-lbldata">台</p>');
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

        /**************************************/
        /* 作業時間設定エリアのエベント有効化 */
        /**************************************/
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
                L00252.setChangeCntType(L00252Const.VEHICLE, 1, $('#wwn_ve' + $(this)[0].id.replace('wwn_ve_plus', '')));
            });
            // 台数マイナス
            $('[id*=wwn_ve_minus]').off('click');
            $('[id*=wwn_ve_minus]').on("click", function () {
                L00252.setChangeCntType(L00252Const.VEHICLE, -1, $('#wwn_ve' + $(this)[0].id.replace('wwn_ve_minus', '')));
            });

            // 削除ボタン
            $('[id*=wwn_del]').off('click');
            $('[id*=wwn_del]').on("click", function () {
                $('#wwn_row' + $(this)[0].id.replace('wwn_del', '')).remove();
            });
        },
        
        /*********************************/
        /*     人数設定画面を追加する    */
        /*********************************/
        setWashTimeRow: function () {

            var idx = L00252Model.IdxVisitorTime;

            var st = ""; var ed = "";

            // 開始時間の最後のリストを取得
            var stlist = $('[id*=wt_start_data]');
            var stObj = stlist[stlist.length - 1];

            // 終了時間の最後のリストを取得
            var edlist = $('[id*=wt_end_data]');
            var edObj = edlist[edlist.length - 1];

            if (stObj.id == "" || edObj.id == "") {
            } else if (stObj.id == 'wt_start_data0') {
                // 基本データ時
                st = stObj.innerText;
                var time = parseInt(stObj.innerText.substring(0, 2)) + 1;
                if (time > 23) time = 23;
                ed = L00252Biz.pad(time, 2) + ":" + edObj.innerText.substring(3, 5);
            } else {
                // 追加データ時
                st = edObj.innerText;
                var time = parseInt(edObj.innerText.substring(0, 2)) + 1;
                if (time > 23) time = 23;
                ed = L00252Biz.pad(time, 2) + ":" + edObj.innerText.substring(3, 5);
            }

            var vtr = $('#wt_vtr0').val();

            var html = [];
            html.push('<div id="wt_row' + idx + '" class="wt-list">');
            html.push('    <div class="wt-list-Area1">');
            html.push('        <div class="wt-list-Area1-del">');
            html.push('            <img id="wt-row-del' + idx + '" class="wt-list-Area1-del-btn" draggable="false" src="Image/SC9L00252/close_button2.png"/>');
            html.push('        </div>');
            html.push('    </div>');
            html.push('    <div class="wt-list-Area2">');
            html.push('        <div class="wt-Input-Area-data">');
            html.push('            <div class="wt-time-btn wt-time-left">');
            html.push('                <p id="wt_start_data' + idx + '" class="wt-time-left-data" data-vcnt="' + idx + '">' + st + '</p>');
            html.push('            </div>');
            html.push('            <div class="wt-time-scope">');
            html.push('                <p>～</p>');
            html.push('            </div>');
            html.push('            <div class="wt-time-btn wt-time-right">');
            html.push('                <p id="wt_end_data' + idx + '" class="wt-time-right-data" data-vcnt="' + idx + '">' + ed + '</p>');
            html.push('            </div>');
            html.push('            <div id="wt_vtr_minus' + idx + '" class="wt-arrow wt-vtime-left">');
            html.push('                <p class="arrow">＜</p>');
            html.push('            </div>');
            html.push('            <div class="wt-vtime">');
            html.push('                <input type="text" id="wt_vtr' + idx + '" class="wt-vtime-data" value="' + vtr + '" maxlength="2" /><p class="wt-vtime-lbldata">人</p>');
            html.push('            </div>');
            html.push('            <div id="wt_vtr_plus' + idx + '" class="wt-arrow wt-vtime-right">');
            html.push('                <p class="arrow">＞</p>');
            html.push('            </div>');
            html.push('        </div>');
            html.push('    </div>');
            html.push('</div>');

            // テーブルに追加する
            $("#wtList").append(html.join(''));

            // ボタンのイベントを有効化
            L00252.setWorkTimeEventBind();

            // id使用分をカウントする
            L00252Model.IdxVisitorTime += 1;
        },

        /**************************************/
        /* 作業時間設定エリアのイベント有効化 */
        /**************************************/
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
            $('[id*=wt-row-del]').off('click');
            $('[id*=wt-row-del]').on("click", function () {
                $('#wt_row' + $(this)[0].id.replace('wt-row-del', '')).remove();
            });
            
            /* 時刻表示イベントハンドラ追加 */
            $('.wt-time-btn').off()
            $('.wt-time-btn').on('click', L00252.timeEventHandler);

        },
        
        /****************************/
        /* 時刻表示イベントハンドラ */
        /****************************/
        timeEventHandler: function (event) {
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
        
        /************************************/
        /*        マスタデータを取得        */
        /************************************/
        getMasterData: function () {
            $.ajax({
                url: L00252Model.Action.GetMasterData,
                type: 'POST',
                data: "",
                async: true,
                dataType: 'json',
                contentType: 'application/json',
                success: function (data) {
                    L00252Model.befData = data;
                }
            })
        },

        /************************************/
        /* 作業時間設定画面の行データを取得 */
        /************************************/
        getWashWorkNumberRowData: function (rIdx) {
            return {
                row: rIdx,
                flbase: rIdx == "0" ? "1" : "0",
                pNumber: $('#wwn_vtr' + rIdx).val(),
                vehicle: $('#wwn_ve' + rIdx).val(),
            }
        },

        /************************************/
        /* 作業時間設定画面の行データを取得 */
        /************************************/
        getWashWorkNumberAllRow: function () {

            // 作業人数設定画面のデータ
            var list = [];
            $.each($('[id*=wwn_row]'), function () {
                list.push(L00252.getWashWorkNumberRowData(this.id.replace('wwn_row', '')));
            });

            return list;
        },

        /************************************/
        /* 作業人数設定画面の行データを取得 */
        /************************************/
        getWorkTimeRowData: function (rIdx) {
            return {
                row: rIdx,
                flbase: rIdx == "0" ? "1" : "0",
                start: $('#wt_start_data' + rIdx)[0].innerText,
                end: $('#wt_end_data' + rIdx)[0].innerText,
                pNumber: $('#wt_vtr' + rIdx).val(),
            }
        },

        /************************************/
        /* 作業時間設定画面の行データを取得 */
        /************************************/
        getWorkTimeAllRow: function () {

            // 作業人数設定画面のデータ
            var list = [];
            $.each($('[id*=wt_row]'), function () {
                list.push(L00252.getWorkTimeRowData(this.id.replace('wt_row', '')));
            });

            return list;
        },


        /**************************/
        /*     登録ボタン処理     */
        /**************************/
        onbtnRegist: function () {

            // 処理中パネル表示
            L00252.onLoadingPanel();

            // 作業時間設定
            var wt = L00252.getWorkTimeAllRow();
            // 作業人数設定
            var wwn = L00252.getWashWorkNumberAllRow();
            // 洗車完了時間設定
            var sp = {
                SMBHikiBefTime: $('#vekeep-time').val(),
                TenpoRetBefTime: $('#veout-time').val()
            }

            // 登録可能なデータか確認
            var errmsg = L00252.isRegist(wwn, wt, sp);
            if (errmsg != L00252Const.OK) {
                alert(errmsg);
                L00252.offLoadingPanel();
                return;
            }

            // データ登録
            $.ajax({
                url: L00252Model.Action.Commit,
                type: 'POST',
                data: JSON.stringify({
                    model: L00252Model.befData,
                    WWN: wwn,
                    WT: wt,
                    SP: sp
                }),
                dataType: 'json',
                contentType: 'application/json',
                success: function (data) {

                    // データの登録失敗
                    if (data == "1") {
                        alert("他端末で更新されましたので登録できません");
                    } else if (data == "2") {
                        alert("マスタの登録に失敗しました");
                    } else {
                        // データの登録成功
                        // マスタメンテメニューへ戻る
                        window.location = L00252Model.BackUrl;
                    }

                    // 処理中パネル表示
                    L00252.offLoadingPanel();
                },
                error: function (jqXHR, textStatus, errorThrown) {

                    alert("マスタの登録に失敗しました");
                    // 処理中パネル表示
                    L00252.offLoadingPanel();
                },
                
            })
        },

        /**************************/
        /*     登録ボタン処理     */
        /**************************/
        isRegist: function (wwn, wt, sp) {

            var errMsg = L00252Const.OK

            // 作業時間設定の入力確認
            errMsg = L00252.IsWashWorkNumber(wwn);
            if (errMsg != L00252Const.OK)
                return errMsg;

            // 作業人数設定の入力確認
            errMsg = L00252.IsWashFrame(wwn, wt);
            if (errMsg != L00252Const.OK)
                return errMsg;

            // 洗車完了時間の入力チェック
            errMsg = L00252.IsWashCompTime(sp);
            if (errMsg != L00252Const.OK)
                return errMsg;

            return L00252Const.OK;
        },
        
        /**************************/
        /* 作業時間設定の入力確認 */ 
        /**************************/
        IsWashWorkNumber: function (wwn) {

            var errMsg = L00252Const.OK;
            var numbers = [];

            // 作業人数の入力チェック
            for (var i = 0; i < wwn.length; i++) {
                // 人数の入力チェック
                errMsg = L00252Biz.IsValueScope(wwn[i].pNumber, 1, 99, "人数");
                if (errMsg != L00252Const.OK) {
                    return errMsg;
                }

                // 台数の入力チェック
                errMsg = L00252Biz.IsValueScope(wwn[i].vehicle, 1, 60, "台数");
                if (errMsg != L00252Const.OK) {
                    return errMsg;
                }

                // 人数の重複チェック
                if ($.inArray(parseInt(wwn[i].pNumber), numbers) == -1) {
                    numbers.push(parseInt(wwn[i].pNumber));
                } else {
                    return "洗車人数が重複しております \n( " + wwn[i].pNumber + " 人)";
                }
            }
            return L00252Const.OK;
        },

        /**************************/
        /* 作業人数設定の入力確認 */
        /**************************/
        IsWashFrame: function (wwn, wt) {

            var errMsg = L00252Const.OK;
            var numbers = [];
            for (var i = 0; i < wwn.length; i++) {
                numbers.push(parseInt(wwn[i].pNumber));
            }

            for (var i = 0; i < wt.length; i++) {

                // 人数の入力チェック
                errMsg = L00252Biz.IsNumeric(wt[i].pNumber);
                if (errMsg != L00252Const.OK) {
                    return "人数" + errMsg;
                }

                // 人数設定確認
                if ($.inArray(parseInt(wt[i].pNumber), numbers) == -1) {
                    return "作業時間設定されてない人数が作業人数設定に登録されています\n(人数:" + wt[i].pNumber + ")";
                }

                // 未登録チェック
                if (wt[i].start == "" || wt[i].end == "") {
                    return "作業人数設定されていないデータがあります";
                }

                // 同一時間チェック
                if (wt[i].start == wt[i].end) {
                    return "同一時間は登録できません \n( " + wt[i].start + " ～ " + wt[i].end + ")";
                }
            }
            
            //時間帯確認
            for (var i = 0; i < wt.length; i++) {

                // 基本設定は除外する
                if (wt[i].row == "0") continue;

                for (var j = 0; j < wt.length; j++) {

                    // 基本設定orチェックの同一行は除外する
                    if (wt[j].row == "0" || i == j) continue;

                    // 時間帯重複:target1
                    var stn = parseInt(wt[i].start.substring(0, 2));
                    var edn = parseInt(wt[i].end.substring(0, 2));

                    // 時間帯重複:target2
                    var stn2 = parseInt(wt[j].start.substring(0, 2));
                    var edn2 = parseInt(wt[j].end.substring(0, 2));

                    // 同一時間チェック
                    for (stn2; stn2 < edn2; stn2++) {
                        if (stn <= stn2 && stn2 < edn) {
                            return "下記のデータは重複しております" +
                                "\n     " + wt[i].start + " ～" + wt[i].end +
                                "\n     " + wt[j].start + " ～" + wt[j].end;
                        }
                    }
                }
            }

            return L00252Const.OK;
        },

        /**************************/
        /* 洗車完了時間の入力確認 */
        /**************************/
        IsWashCompTime: function (sp) {
            
            var errMsg = "";
            // 洗車外出の入力/範囲チェック
            errMsg = L00252Biz.IsValueScope(sp.TenpoRetBefTime, 0, 60, "洗車外出");
            if (errMsg != L00252Const.OK) {
                return errMsg;
            }

            // 洗車外出の入力/範囲チェック
            errMsg = L00252Biz.IsValueScope(sp.SMBHikiBefTime, 0, 60, "整備預り");
            if (errMsg != L00252Const.OK) {
                return errMsg;
            }

            return errMsg;
        },

        /**************************/
        /*  キャンセルボタン処理  */
        /**************************/
        onbtnCancel: function () {

            // 処理中パネル表示
            L00252.onLoadingPanel();

            // マスタメンテメニューへ戻る
            window.location = L00252Model.BackUrl;
        },

        /**************************/
        /*     処理中onパネル     */
        /**************************/
        onLoadingPanel: function () {
            $('#divLoadingIcon').show();
        },
        /**************************/
        /*     処理中offパネル    */
        /**************************/
        offLoadingPanel: function () {
            $('#divLoadingIcon').hide();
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

        IsValueScope: function (val, min, max, topMsg) {
            var errmsg = "";

            // 数値チェック
            errmsg = L00252Biz.IsNumeric(val);
            if (errmsg != L00252Const.OK)
                return topMsg + errmsg;

            // 数値チェック
            errmsg = L00252Biz.IsScope(val, min, max);
            if (errmsg != L00252Const.OK)
                return topMsg + errmsg;

            return L00252Const.OK;
        },

        // 数値チェック
        IsNumeric: function (val) {
            // 文字列エラー
            if ($.isNumeric(val) == false) {
                return "の設定が正しくありません";
            } else {
                return L00252Const.OK;
            }
        },

        // 範囲チェック
        IsScope: function (val, min, max) {
            // 範囲異常
            if (parseInt(val) < min || max < parseInt(val)) {
                return "の設定が範囲外です\n(範囲:" + min + "～" + max + ")";
            } else {
                return L00252Const.OK;
            }
        },

    };

})();

/**
 * 画面イベント処理.
 */
$(function () {

    // 初期データを取得する
    L00252.getMasterData();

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


    // 戻り時間のN分まえ変更処理
    $('#veout-time-minus').on("click", function () {  //  L00252Const.KEEPTIME
        L00252.setChangeCntType(L00252Const.OUTTIME, -5, $('#veout-time'));
    });
    $('#veout-time-plus').on("click", function () {
        L00252.setChangeCntType(L00252Const.OUTTIME, 5, $('#veout-time'));
    });

    // SMB預かり時間のN分まえ変更処理
    $('#vekeep-time-minus').on("click", function () {
        L00252.setChangeCntType(L00252Const.KEEPTIME, -5, $('#vekeep-time'));
    });
    $('#vekeep-time-plus').on("click", function () {
        L00252.setChangeCntType(L00252Const.KEEPTIME, 5, $('#vekeep-time'));
    });

    // 登録ボタン
    $('#btnRegist').on('click', function () {
        L00252.onbtnRegist();
    });

    // キャンセルボタン
    $('#btnCancel').on('click', function () {
        L00252.onbtnCancel();
    });
});

