/**
 * @fileOverview 時間指定画面(SC9L00253).
 */

'use strict';

/**
 * グローバル変数.
 */
var L00253;
var L00253Biz;
var L00253Const;

L00253 = {
    /**
     *  作業時間情報
     */
    SpecifiedTime:  { 
        Title: "時間指定",
        StartTime: "",
        EndTime: "",
        DispDateFlag: false,
        Interval: 60
    },

    /**
     *  iPad判定フラグ
     */
    iPadFlag: false,

    /**
     *  ダイアログ初期表示
     * @param {Function} registerClickCallBack - 登録ボタン押下コールバック関数
     * @param {Function} cancelClickCallBack   - キャンセルボタン押下コールバック関数
     */
    OpenDialog: function (SpecifiedTime, registerClickCallBack, cancelClickCallBack) {

        L00253.SetSpecifiedTime(SpecifiedTime);

        var dlg = L00253Biz.DispDialog();

        L00253.SetDrumroll();

        var registerCallBack = (registerClickCallBack && typeof registerClickCallBack == "function")    //左ボタンコールバック関数
                                    ? registerClickCallBack : function () { return; };
        var cancelCallBack = (cancelClickCallBack && typeof cancelClickCallBack == "function")          //右ボタンコールバック関数
                            ? cancelClickCallBack : function () { return; };

        L00253.EnableDialogFunction(registerCallBack, cancelCallBack);
    },

    /**
     *  時間情報を変数に格納
     * @param {object} SpecifiedTime - 呼出元画面の時間情報
     */
    SetSpecifiedTime: function (SpecifiedTime) {

        if (SpecifiedTime) {
            if (SpecifiedTime.Title) {
                L00253.SpecifiedTime.Title = SpecifiedTime.Title;
            }
            if (SpecifiedTime.StartTime) {
                L00253.SpecifiedTime.StartTime = SpecifiedTime.StartTime;
            }
            if (SpecifiedTime.EndTime) {
                L00253.SpecifiedTime.EndTime = SpecifiedTime.EndTime;
            }
            if (SpecifiedTime.DispDateFlag) {
                L00253.SpecifiedTime.DispDateFlag = SpecifiedTime.DispDateFlag;
            }
            if (SpecifiedTime.Interval) {
                L00253.SpecifiedTime.Interval = SpecifiedTime.Interval;
            }
        }
    },

    /**
     *  ドラムロールの生成
     */
    SetDrumroll: function () {

        var startTime = L00253.SpecifiedTime.StartTime ? new Date(L00253.SpecifiedTime.StartTime) : new Date(); // 開始時刻
        var endTime = L00253.SpecifiedTime.EndTime ? new Date(L00253.SpecifiedTime.EndTime) : new Date();       // 終了時刻

        initDatetimeDrumroll('L00253-StartTime', startTime, L00253.SpecifiedTime.Interval, 0, false);
        initDatetimeDrumroll('L00253-EndTime', endTime, L00253.SpecifiedTime.Interval, 0, false);

        if (!L00253.SpecifiedTime.DispDateFlag) {
            // 日付部分非表示の追加css
            $('.L00253-DrumrollBox').css({ 'width': '190px' });
            $('.L00253-DrumrollBox ul.day').css('display', 'none');
            $('.L00253-DrumrollBox ul.hour').css('left', '0px');
            $('.L00253-DrumrollBox ul.min').css('left', '87px');
            $('.L00253-DrumrollBox .ans').css('top', '96px');

            // iPad用の追加css
            if (L00253.iPadFlag == true) {
                $('.L00253-DrumrollBox').css({ 'width': '180px', 'zoom': '200%', 'height': '100%' });
                $('.L00253-DrumrollBox .ans').css('top', '73px');
                $('.L00253-td').css('width', '45%');
            }
        }
    },

    /**
     * ダイアログ内の関数を有効化する
     * @param   {Function} registerClickCallBack - 登録ボタン押下コールバック関数
     * @param   {Function} cancelClickCallBack   - キャンセルボタン押下コールバック関数
     */
    EnableDialogFunction: function (registerClickCallBack, cancelClickCallBack) {

        var event = L00253.iPadFlag ? L00253Const.TAP : L00253Const.CLICK;

        $('#L00253-btnRegister').on(event, function () {
            L00253Biz.RegisterClickCallBack(this, event, registerClickCallBack);
            return;
        });

        $('#L00253-btnCancel').on(event, function () {
            L00253Biz.CancelClickCallBack(this, event, cancelClickCallBack);
        });
    },



};

L00253Biz = {

    /**
     *  ダイアログの表示処理
     */
    DispDialog: function () {

        var height = L00253Const.HEIGHT;
        var width = L00253.SpecifiedTime.DispDateFlag ? L00253Const.LARGE_WIDTH : L00253Const.SMALL_WIDTH;

        // 解像度を取得
        var sh = window.screen.height;
        var sw = window.screen.width;

        // 解像度からiPadと判断した場合、ダイアログサイズを変更
        if (sh == '1024' && sw == '768') {
            L00253.iPadFlag = true;
            height = L00253Const.IPAD_HEIGHT;
            width = L00253Const.IPAD_WIDTH;
        }


        var dlg = $('#L00253').dialog({
            title: L00253.SpecifiedTime.Title,
            height: height,
            width: width,
            resizable: false,     //サイズ変更
            closeOnEscape: false, //ESCキー押下で閉じない
            modal: true,          //背面モーダル
            dialogClass: "L00253-Dialog", //ダイアログのclass
            draggable: false,
            position: { my: 'center', at: 'center', of: window },
        });

        //画面幅取得
        var width = window.innerWidth;
        var height = window.innerHeight;

        //ダイアログ幅取得
        var digWidth = $(".L00253-Dialog").width();
        var digHeight = $(".L00253-Dialog").height();

        //画面の中での真ん中位置
        var left = (width - digWidth) / 2;
        var top = (height - digHeight) / 2;

        // 表示位置を指定
        $(".L00253-Dialog").css("left", left + "px");
        $(".L00253-Dialog").css("top", top + "px");

        return dlg;
    },

    /**
     *  ダイアログを閉じる処理
     */
    CloseDialog: function () {
        $('#L00253').dialog('close');
        $('#L00253').remove();
    },

    /**
     * 登録ボタン押下時コールバック関数を実行・ダイアログクローズ
     *
     * @param {object}   self         - クリック要素
     * @param {function} callBackFunc - コールバック関数
     */
    RegisterClickCallBack: function (self, event, callBackFunc) {

        var start = $('#L00253-StartTimeValue').val();
        var end = $('#L00253-EndTimeValue').val();

        if (new Date(start) < new Date(end)) {
            // 更新情報の格納
            L00253.SpecifiedTime.StartTime = start;
            L00253.SpecifiedTime.EndTime = end;

            callBackFunc(L00253.SpecifiedTime);

            L00253Biz.CloseDialog();
        } else {
            setTimeout(function () { alert("終了時間は開始時間より後の時間を入力してください"); }, 0);
        }
    },

    /**
     * キャンセルボタン押下時コールバック関数を実行・ダイアログクローズ
     *
     * @param {object}   self         - クリック要素
     * @param {function} callBackFunc - コールバック関数
     */
    CancelClickCallBack: function (self, event, callBackFunc) {

        callBackFunc();

        L00253Biz.CloseDialog();
    }
};

L00253Const = {

    /**
     *  画面サイズ
     */
    HEIGHT: "470",       // 高さ
    LARGE_WIDTH: "1000", // 幅(日付けあり)
    SMALL_WIDTH: "650",  // 幅(日付けなし)

    /**
     *  画面サイズ(iPad)
     */
    IPAD_HEIGHT: "1000",
    IPAD_WIDTH: "1200",

    CLICK: 'click',
    TAP: 'touchstart',

};