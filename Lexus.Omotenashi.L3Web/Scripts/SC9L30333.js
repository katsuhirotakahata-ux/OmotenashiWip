//
// SRC_VERSION=00.01.00
// 作成者：NTPS 伊藤
// 作成日：2017/03/24
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017/03/24       NTPS 伊藤        新規作成
//

/**
 *グローバル変数
 */

// 画面処理
var L30333;
// ビジネスロジック
var L30333Biz;
// 画面データモデル
var L30333Model;

(function () {
    //
    L30333Model = {
        Setting: {
            CdKaisya: "",
            CdTenpo: ""
        }
    };

    //
    L30333 = {
        FUNC_ID: "SC9L30333"
    };

    //
    L30333Biz = function (app) {
    };
})();

// 初期化
$(function () {
    // ビジネス処理クラス生成
    //biz = new L30333Biz(app);

    // PUSH通知処理初期化
    if (!L3Common.isNullOrEmpty(icrop)) {
        icrop.push.C_COMMAND_RAWXML = "icrop:lgin:";
        // PUSH通知ログインユーザー名を設定
        icrop.getUser = function () {
            return L30333.FUNC_ID + '@' + L30333Model.Setting.CdKaisya + L30333Model.Setting.CdTenpo;
        };
    }

    gPushQueue.pushIntervalTimer = 100;
    // メッセージキューコールバックを設定
    gPushQueue.SetPopCallBack(function (pushData) {
        pushData.forEach(function (elm) {
            biz.log.info('0000', 'PUSH通知受信 ID:' + elm.id, elm.para);

        })
    });

    $('#out-btn').droppable({
        drop: function (event, ui) {
        }
    });

    $('.area').droppable({
        drop: function (event, ui) {
        }
    });
});