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
             * 時間選択バーのクラス
             */
             DIALOG_SELECT_CLASS: "ans",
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
            ADJUST_MINITS: 15

        },

        
        /**
         * ダイアログ初期表示
         * @param {Function} aCallback - コールバック関数
         */
        openReturnTime: function (aCallBack) {

            //引数が関数でない場合
            if (typeof aCallBack != "function") return;

            //グローバルからキャッシュ
            var cfg = SC9L30339.CONST_CONFIG;               //設定値
            var onClickDlgBtn = SC9L30339.onClickDlgBtn;    //ボタン押下時関数

            //ダイアログに表示する要素を作成
            var addHtml = [];
            addHtml.push(  "<div class='" + cfg.DIALOG_CONTENT_CLASS + "'>");           //表示部
            addHtml.push(  "    <div class='" + cfg.DIALOG_DRUM_CLASS + "'>");          //ドラムロール
            addHtml.push(  "        <div class='" + cfg.DIALOG_SELECT_CLASS + "'>");    //選択バー
            addHtml.push(  "            <input type='hidden' value=''>");               //値格納部
            addHtml.push(  "        </div>");
            addHtml.push(  "        <ul class='day'></ul>");                            //日付選択部
            addHtml.push(  "        <ul class='hour'></ul>");                           //時間選択部
            addHtml.push(  "        <ul class='min'></ul>");                            //分選択部
            addHtml.push(  "    </div>");
            addHtml.push(  "</div>");

            //ダイアログ表示内容生成
            $("html body").append(addHtml.join(" "));

            /**
             * ※次の記述はドラムロール共通処理に依存します.
             *  TODO: 共通処理ができ次第、実行できる形に編集.
             */
            //ドラムロール内容生成
            drumRoll.drumDisp();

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
         * ダイアログボタン押下時の処理
         * @param   {Object}   aSelf      - ダイアログオブジェクト
         * @param   {Function} aCallBack  - コールバック関数
         * @param   {Number}   aFlg       - 結果　　0: キャンセル, 1: 登録
         * @return  コールバック関数実行, ダイアログクローズ, ダイアログ内容削除
         */
        onClickDlgBtn: function (aSelf, aCallBack, aFlg) {
            return function () {
                aCallBack(aFlg, SC9L30339.getDateTimeValue(SC9L30339.CONST_CONFIG.DIALOG_SELECT_CLASS));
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
            //戻り値
            var ret;
            
            //ドラムロールから値を取得
            ret = $("." + aClass + " input[type='hidden']").val();
            //取得した値を整形
            ret = SC9L30339.convertDateTimeString(ret);

            return new Date(ret);
        },


        /**
         * 日付文字列を整形する
         * @param  {String}     aDateTimeString - 日付 YYYYMMDD-HH-mm
         * @return {String}     日付 YYYY/MM/DD HH:mm
         */
        convertDateTimeString: function (aDateTimeString) {
            //引数をキャッシュ
            var strPrm = aDateTimeString;

            //「 - 」で分解
            var dtAry = strPrm.split("-");

            //年月日を分解
            var year  = dtAry[0].substr(0, 4);
            var month = dtAry[0].substr(4, 2);
            var day   = dtAry[0].substr(6, 2);

            //整形して返す
            return year + "/" + month + "/" + day + " " + dtAry[1] + ":" + dtAry[2];
        }

    }
    
})();


/***********************************************
 * 開発用 Start
 ***********************************************/
/**
 * 親要素で用意するもの
 */
var parent = {
        /**
         * ドラッグ要素のセレクタ
         */
        DRAG_ELM: ".chip",
        /**
         * ドロップ要素のセレクタ
         */
        DROP_ELM: "#goingOut",
        /**
         * 開発用コールバック関数
         */
        success: function (aFlg, aDateTime) {
            console.log("指定された日時: " + aDateTime);
        }

}

    /**
     * ドラムロール　生成ファイル
     */
    var drumRoll = {
        /**
         * ドラムロールを描画する
         */
        drumDisp: function () {
            var dr_h = $('.drumroll').height() + 2;
            var dr_ans_h = 37;
            var dr_cen = dr_h/2 - dr_ans_h/2;

            var dateObj = new Date();
            var weekDayList = ['日', '月', '火', '水', '木', '金', '土'];
            var year = dateObj.getFullYear();
            var month = dateObj.getMonth();
            var day = dateObj.getDate();

            //設定変数
            var
            frs_day = 20170910, //日付 yyyymmdd
            frs_hour = 13, //時間 0-23
            srk_min = 5, //分の刻み 1-60
            frs_min = 8; //分の処置マス目 1-(60/srk_min)

            //ドラム内容
            for(var x=0;x<365;x++){
                f_Date = new Date(year, month, day+x);
                f_year = f_Date.getFullYear();
                f_month = ('0'+(f_Date.getMonth()+1)).substr(-2);
                f_day = ('0'+f_Date.getDate()).substr(-2);
                f_date = f_year+f_month+f_day;
                if(frs_day == f_date) frs_day = x;
                $('.drumroll ul.day').append('<li day="'+f_date+'">'+f_month+'月'+f_day+'日('+weekDayList[f_Date.getDay()]+')</li>');
            }
            for(var x=0;x<24;x++){
                $('.drumroll ul.hour').append('<li>'+('0'+x).substr(-2)+'</li>');
            }
            if(srk_min <= 0 || 60 < srk_min) srk_min = 10;
            for(var x=0;x*srk_min<60;x++){
                $('.drumroll ul.min').append('<li>'+('0'+(x*srk_min)).substr(-2)+'</li>');
            }

            //ドラム初期位置
            if(frs_day < 0 || 365 < frs_day) frs_day = 0;
            if(frs_hour < 0 || 23 < frs_hour) frs_hour = 0;
            if(frs_min <= 0 || 60/srk_min < frs_min) frs_min = 1;
            $('.drumroll ul.day').css({'top': dr_cen - (dr_ans_h*frs_day) +'px'});
            $('.drumroll ul.hour').css({'top': dr_cen - (dr_ans_h*frs_hour) +'px'});
            $('.drumroll ul.min').css({'top': dr_cen - (dr_ans_h*(frs_min-1)) +'px'});


            var isTouch = ('ontouchstart' in window);
            var _ua = (function(){
                return {
                    Touch:typeof document.ontouchstart != "undefined",
                    Pointer:window.navigator.pointerEnabled,
                    MSPoniter:window.navigator.msPointerEnabled
                }
            })();
            var _start = _ua.Pointer ? 'pointerdown' : _ua.MSPointer ? 'MSPointerDown' : _ua.Touch ? 'touchstart' : 'mousedown';
            var _move  = _ua.Pointer ? 'pointermove' : _ua.MSPointer ? 'MSPointerMove' : _ua.Touch ? 'touchmove' : 'mousemove';
            var _end   = _ua.Pointer ? 'pointerup' : _ua.MSPointer ? 'MSPointerUp' : _ua.Touch ? 'touchend' : 'mouseup';

            var tD;
            var Du;
            var sY;
            var sT;
            var mY;
            $('.drumroll ul').on(_start, function(e){
                tD = $(this).closest('.drumroll');
                Du = $(this);
                if(Du.is(':animated')) return false;
                if(!tD.hasClass('on')){
                    sY = (isTouch ? event.changedTouches[0].pageY : e.pageY);
                    sT = Du.position().top;
                    tD.addClass('on');
                }

                Du.on(_move, function(e){
                    if(tD.hasClass('on')){
                        e.preventDefault();
                        mY = (isTouch ? event.changedTouches[0].pageY : e.pageY);
                        m_top = sT + (mY - sY);
                        Du.css({'top': m_top +'px'});
                    }
                });
                
                $(document).on(_end, function(){
                    if(tD.hasClass('on')){
                        mT = Du.position().top;
                        pP = Math.round((sT-mT)/dr_ans_h);
                        pT = (sT-mT)%dr_ans_h;
                        //下
                        if(pP < 1){
                            if(0 < pT && pT <= dr_ans_h/2){
                                mT = mT + pT;
                            }
                            if(dr_ans_h/2 < pT){
                                mT = mT - (dr_ans_h-pT);
                            }
                        }else{
                            mT = mT - (dr_ans_h-pT);
                        }
                        //上
                        if(pP > -1){
                            if(dr_ans_h/2*-1 < pT && pT <= 0){
                                mT = mT - pT*-1;
                            }
                            if(pT <= dr_ans_h/2*-1){
                                mT = mT + (dr_ans_h+pT);
                            }
                        }else{
                            mT = mT + (dr_ans_h+pT);
                        }
                        if(mT > dr_cen){
                            mT = dr_cen;
                        }
                        if(mT <= dr_cen - (Du.find('li').length * dr_ans_h)){
                            mT = dr_cen - ((Du.find('li').length-1) * dr_ans_h)
                        }
                        Du.animate({'top': mT +'px'}, 200, function(){
                            resultCalc(tD);
                        });
                        tD.removeClass('on');
                
                        Du.off(_move);
                        $(document).off(_end);
                
                    }
                });

            });


            //結果計算
            var resultCalc = function(tD){
                rDay = tD.find('ul.day').css('top').replace('px', '');
                rDayN = Math.floor((rDay-dr_cen)/dr_ans_h)*-1;
                rDayR = tD.find('ul.day li').eq(rDayN).attr('day');
                rHour = tD.find('ul.hour').css('top').replace('px', '');
                rHourN = Math.floor((rHour-dr_cen)/dr_ans_h)*-1;
                rHourR = tD.find('ul.hour li').eq(rHourN).html();
                rMin = tD.find('ul.min').css('top').replace('px', '');
                rMinN = Math.floor((rMin-dr_cen)/dr_ans_h)*-1;
                rMinR = tD.find('ul.min li').eq(rMinN).html();
                tD.find('input[type="hidden"]').val(rDayR+'-'+rHourR+'-'+rMinR);
            }

            resultCalc($('.drumroll'));
        }

    }
    /**************************************************
     * 開発用 End
     ***************************************************/