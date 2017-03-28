//
// Lexus おもてなし管理
//
// SRC_VERSION=00.01.00
// 作成者：NTPS 北中
// 作成日：2017/03/24
// 更新履歴      更新日           担当者           内容
// 00.01.00      2017/03/24       NTPS 北中        新規作成
//


var SC9L30339;

(function () {

    SC9L30339 = {
        /**
         * 設定値
         */
        CONST_CONFIG: {
            /**
             * ダイアログのクラス
             */
            DIALOG_CLASS: "retTimeDlg",
            /**
             * ダイアログ表示内容のクラス
             */
            DIALOG_CONTENT_CLASS: "dlgContent",
            /**
             * 時間ドラム表示部のクラス
             */
             DIALOG_DRUM_CLASS: "drumroll",
            /**
             * ダイアログの高さ
             */
            DIALOG_HEIGHT: "300",
            /**
             * ダイアログの横幅
             */
            DIALOG_WIDTH: "400",
            /**
             * 設定できる時間間隔
             */
            ADJUST_MINITS: 15,
            /**
             * ドラッグ要素のセレクタ
             */
            DRAG_ELM: ".chip",
            /**
             * ドロップ要素のセレクタ
             */
            DROP_ELM: "#goingOut",
            /**
             * 日付選択要素
             */
            SELECTER_DATE: "",
            /**
             * 時間選択要素
             */
            SELECTER_HOUR: "",
            /**
             * 分選択要素
             */
            SELECTER_MIN: ""

        },
        
        /**
         * ダイアログ初期表示
         * @param {Function} aCallback - コールバック関数
         */
        openReturnTime: function (aCallBack) {
            //グローバルからキャッシュ
            var cfg = SC9L30339.CONST_CONFIG;               //設定値
            var onClickDlgBtn = SC9L30339.onClickDlgBtn;    //ボタン押下時関数

            //ダイアログ表示内容生成
            $("html body").append("<div class='" + cfg.DIALOG_CONTENT_CLASS + "'></div>");
            /**
             * 開発用
             */
            $("." + cfg.DIALOG_CONTENT_CLASS).append("<div class='" + cfg.DIALOG_DRUM_CLASS + "'></div>");
            $("." + cfg.DIALOG_DRUM_CLASS).append("<div class='ans'></div>");
            /**
             * 開発用 END
             */
            SC9L30339.drumDisp();

            //ダイアログ表示
            var dlg = $("." + cfg.DIALOG_CONTENT_CLASS).dialog({
                title: "外出戻り時間",                                   //タイトル
                height: cfg.DIALOG_HEIGHT,                              //高さ
                width: cfg.DIALOG_WIDTH,                                //横幅
                resizable: false,                                       //サイズ変更
                closeOnEscape: false,                                   //ESCキー押下で閉じる
                modal: true,                                            //背面モーダル
                dialogClass: cfg.DIALOG_CLASS,                          //ダイアログのclass
                buttons: {                                              //表示するボタン
                    "キャンセル": onClickDlgBtn(this, aCallBack, 0),
                    "登録": onClickDlgBtn(this, aCallBack, 1)
                }
            });

        },

        /**
         * 開発用コールバック関数
         */
        success: function (aFlg, aDateTime) {
            console.log("指定された日時: " + aDateTime);
        },

        /**
         * ダイアログボタン押下時の処理
         * @param   {Object}   aSelf      - ダイアログオブジェクト
         * @param   {Function} aCallBack  - コールバック関数
         * @param   {Number}   aFlg       - 結果　　0: キャンセル, 1: 登録
         * @return  コールバック関数実行, ダイアログクローズ, ダイアログ内容削除
         */
        onClickDlgBtn: function (aSelf, aCallBack, aFlg) {
            return function () {
                aCallBack(aFlg, SC9L30339.getDateTimeValue(SC9L30339.CONST_CONFIG.DIALOG_CLASS));
                $(this).dialog('close');
                $("." + SC9L30339.CONST_CONFIG.DIALOG_CONTENT_CLASS).remove();
            };
        },

        /**
         * ドラムで設定した値を取得する
         * @param  {String}     aClass - ダイアログのクラス名
         * @return {DateTime}   選択日時
         */
        getDateTimeValue: function (aClass) {
            //引数をキャッシュ
            var cls = aClass;

            /**
             * 開発中 TODO: 値の取得
             */
            var day = $(cls + " .day li:nth-of-type(5)").text();
            var hour = $(cls + " .hour li:nth-of-type(6)").text();
            var min = $(cls + " .min li:nth-of-type(8)").text();

            return new Date(day + " " + hour + ":" + min);
        },


        /**
         * ドラムロールを描画する
         */
        drumDisp: function () {
            //ドラムロールの高さ
            var dr_h = $('.drumroll').height() + 2;
            var dr_ans_h = 37;
            var dr_cen = dr_h / 2 - dr_ans_h / 2;

            var dateObj = new Date();
            var weekDayList = ['日', '月', '火', '水', '木', '金', '土'];
            var year = dateObj.getFullYear();
            var month = dateObj.getMonth();
            var date = dateObj.getDate();
            /**
             * 開発用追記
             */
            $('.drumroll').append("<ul class='day'></ul>");
            $('.drumroll').append("<ul class='hour'></ul>");
            $('.drumroll').append("<ul class='min'></ul>");
            /**
             * 開発用追記　END
             */
            for (var x = 0; x < 365; x++) {
                f_Date = new Date(year, month, date + x);
                f_month = f_Date.getMonth() + 1;
                f_date = f_Date.getDate();
                $('.drumroll ul.day').append('<li>' + ('0' + f_month).substr(-2) + '月' + ('0' + f_date).substr(-2) + '日(' + weekDayList[f_Date.getDay()] + ')</li>');
            }
            $('.drumroll ul.day').css({ 'top': dr_cen + 'px' });
            for (var x = 0; x < 24; x++) {
                $('.drumroll ul.hour').append('<li>' + ('0' + x).substr(-2) + '</li>');
            }
            var minInterval = 15
            for (var x = 0; x < 60; x++) {
                if(x % minInterval) continue;
                $('.drumroll ul.min').append('<li>' + ('0' + x).substr(-2) + '</li>');
            }
            $('.drumroll ul.hour').css({ 'top': dr_cen - (dr_ans_h * 9) + 'px' });
            $('.drumroll ul.min').css({ 'top': dr_cen + 'px' });

            var isTouch = ('ontouchstart' in window);
            var _ua = (function () {
                return {
                    Touch: typeof document.ontouchstart != "undefined",
                    Pointer: window.navigator.pointerEnabled,
                    MSPoniter: window.navigator.msPointerEnabled
                }
            })();
            var _start = _ua.Pointer ? 'pointerdown' : _ua.MSPointer ? 'MSPointerDown' : _ua.Touch ? 'touchstart' : 'mousedown';
            var _move = _ua.Pointer ? 'pointermove' : _ua.MSPointer ? 'MSPointerMove' : _ua.Touch ? 'touchmove' : 'mousemove';
            var _end = _ua.Pointer ? 'pointerup' : _ua.MSPointer ? 'MSPointerUp' : _ua.Touch ? 'touchend' : 'mouseup';

            var Du;
            var sY;
            var sT;
            var mY;
            $('.drumroll ul').on(_start, function (e) {
                if ($('.drumroll ul').is(':animated')) return false;
                if (!$('.drumroll').hasClass('on')) {
                    sY = (isTouch ? event.changedTouches[0].pageY : e.pageY);
                    Du = $(this);
                    sT = Du.position().top;
                    $('.drumroll').addClass('on');
                }

                Du.on(_move, function (e) {
                    if ($('.drumroll').hasClass('on')) {
                        e.preventDefault();
                        mY = (isTouch ? event.changedTouches[0].pageY : e.pageY);
                        console.log(mY);
                        m_top = sT + (mY - sY);
                        Du.css({ 'top': m_top + 'px' });
                    }
                });

                $(document).on(_end, function () {
                    if ($('.drumroll').hasClass('on')) {
                        mT = Du.position().top;
                        pP = Math.round((sT - mT) / dr_ans_h);
                        pT = (sT - mT) % dr_ans_h;
                        //下
                        if (pP < 1) {
                            if (0 < pT && pT <= dr_ans_h / 2) {
                                mT = mT + pT;
                            }
                            if (dr_ans_h / 2 < pT) {
                                mT = mT - (dr_ans_h - pT);
                            }
                        } else {
                            mT = mT - (dr_ans_h - pT);
                        }
                        //上
                        if (pP > -1) {
                            if (dr_ans_h / 2 * -1 < pT && pT <= 0) {
                                mT = mT - pT * -1;
                            }
                            if (pT <= dr_ans_h / 2 * -1) {
                                mT = mT + (dr_ans_h + pT);
                            }
                        } else {
                            mT = mT + (dr_ans_h + pT);
                        }
                        if (mT > dr_cen) {
                            mT = dr_cen;
                        }
                        if (mT <= dr_cen - (Du.find('li').length * dr_ans_h)) {
                            mT = dr_cen - ((Du.find('li').length - 1) * dr_ans_h)
                        }
                        Du.animate({ 'top': mT + 'px' }, 200);
                        $('.drumroll').removeClass('on');

                        Du.off(_move);
                        $(document).off(_end);

                    }
                });

            });
        }
    }
    
})();