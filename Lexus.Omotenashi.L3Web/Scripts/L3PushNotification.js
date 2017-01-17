//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 岡田
// 作成日：2016/09/26
// 更新履歴      更新日           担当者           内容
// 00.01.00      2016/09/26       NTPS 岡田        新規作成
//

/**
 * @fileOverview PushNotification Push通知.
 */

var gPushQueue;                   // mqueue処理
var log = new L3Log('PushNotification', 'PushNotification');

// Push通知基盤からの受信処理
function ReceiveXML(aXmlDocument) {
    try {
        // 受信XMLをログ出力
        log.info('PUSH', 'ReceiveXML', { xml: aXmlDocument });

        // jQueryオブジェクトに変換
        var a = aXmlDocument.trim();
        var xml = $.parseXML(a);

        // Mqueueに追加
        gPushQueue._Push(xml);
    }
    catch (e) {
        return;
    }
}

(function () {
    "use strict";
    gPushQueue = {

        // 定数
        ACTION: {
            REFRESH_ALL: 0,
            REFRESH_AREA: 1,
            REFRESH_TIP_VEHICLE: 2,
            REFRESH_TIP_PERSON: 3,
        },

        // 変数
        isPopflg: true,                              // メッセージキュー取得可
        ableId: [],                                  // 通知受信可能なID
        popCallBack: null,                           // MessageQueue受信時のコールバック関数
        que: [],                                     // Queue
        pushInterval: null,                          // 監視タイマ
        pushIntervalTimer: 5000,                     // 監視周期時間(5秒)

        // -- 初期設定 --------------------------------->
        // 通知受信可能なIDを設定する
        SetPushAbleId: function (aAbleId) {
            gPushQueue.ableId = aAbleId;
        },

        // Mque取得時にコールバックされる関数設定
        SetPopCallBack: function (func) {
            if ($.isFunction(func)) {
                gPushQueue.popCallBack = func;
            }
            else {
                gPushQueue.popCallBack = null;
            }
        },

        // -- 画面操作処理 ----------------------------->

        // mqueueの監視開始
        StartMonitor: function () {
            gPushQueue.isPopflg = true;
            gPushQueue.pushInterval = setInterval(gPushQueue._Main, gPushQueue.pushIntervalTimer);
        },

        // mqueueの監視終了
        StopMonitor: function () {
            gPushQueue.isPopflg = false;
            clearTimeout(gPushQueue.pushInterval);
        },

        // -- メイン処理 ------------------------------->
        _Main: function () {

            // 監視を終了したら止める
            if (gPushQueue.isPopflg == false)
                return;

            // 画面側にコールバックする
            gPushQueue._Get();
        },

        // POP
        _Pop: function () {
            var obj = null;
            if (gPushQueue.que.length > 0) {
                // 先頭要素を取得/削除
                obj = gPushQueue.que[0];
                gPushQueue.que.shift();
            }
            return obj;
        },

        // Mqueからデータが取得できるかを確認する
        _IsPop: function () {
            var ret = true;
            if (gPushQueue.isPopflg == false) 
                ret = false;

            if (gPushQueue.que.length == 0) 
                ret = false;

            return ret;
        },

        // Mqueからデータが取得できるかを確認する
        _IsPopCombine: function () {
            var ret = true;
            if (gPushQueue.que.length == 0)
                ret = false;

            return ret;
        },

        // PUSH
        _Push: function (aXml) {

            // Mqueue登録obj
            var obj = {
                id: 0,
                para: {}
            };

            // XML解析
            obj.id = parseInt($(aXml).find('Request Destination TutiID').text()); // 通知ID取得
            $(aXml).find('Request Parameters item').each(function (index, elm) {
                // パラメータ取得
                var key = $(elm).find('key').text();
                var val = $(elm).find('value').text();
                obj.para[key] = val;
            });

            // 通知受信許可IDチェック
            if (gPushQueue._IsPush(obj.id) == false)
                return;

            // Queueにpush
            gPushQueue.que.push(obj);

            // 画面側にコールバックする
            //gPushQueue._Main();
        },

        // Mqueに登録可能な通知IDか確認する
        _IsPush: function (pushID) {

            var ret = true;
            if (($.inArray(pushID, gPushQueue.ableId) < 0))
                ret = false;

            return ret;
        },

        // getMqueue
        _Get: function () {
            var ret = null;
            // mqueueが取得可能か確認
            if (gPushQueue._IsPop() == false)
                return ret

            // mqueueがあるので画面側の関数をコールバックする
            if (gPushQueue.popCallBack != null) {
                // 画面側にデータを渡す
                var ret = [];

                while (gPushQueue._IsPopCombine()) {
                    ret[ret.length] = gPushQueue._Pop();
                }
                gPushQueue.popCallBack(ret);
            }
        },

    };

})();

