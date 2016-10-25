// タッチデバイスの判定用
var gIsTouch = false;
var gAgent = navigator.userAgent.toLowerCase();
if (0 <= gAgent.indexOf('iphone') || 0 <= gAgent.indexOf('ipad')) {
    gIsTouch = true;
}

// タッチ系イベント名
var C_TOUCH_START = 'touchstart';

// タッチ系イベント名
var C_TOUCH_START = gIsTouch ? 'touchstart' : 'mousedown';
var C_TOUCH_MOVE = gIsTouch ? 'touchmove' : 'mousemove';
var C_TOUCH_END = gIsTouch ? 'touchend' : 'mouseup';

// プラグイン定義
(function ($) {
    // 汎用スクロールイベント
    $.fn.setScrollEvent = function (aOptions) {

        var options = $.extend({
            LinkScrollY: false        // 連動スクロールの有無 : 縦軸
          , LinkScrollX: false        // 連動スクロールの有無 : 横軸
          , LinkScrollTargetY: null   // 連動スクロールの対象エリア : 縦軸
          , LinkScrollTargetX: null   // 連動スクロールの対象エリア : 横軸
        }, aOptions);

        var isTouchStart = false;
        var startY = 0;
        var startX = 0;
        var dragY = 0;
        var dragX = 0;
        var moveY = 0;
        var moveX = 0;
        var oldMovY = 0;
        var oldMovX = 0;

        var isUpDuwn = false;
        var isCheakMove = false;

        $(this).on(C_TOUCH_START, function (aEvent) {

            if (gIsTouch && aEvent.originalEvent.touches == undefined) {
                return;
            }

            // タップ時の位置取得
            startY = gIsTouch ? aEvent.originalEvent.touches[0].clientY : aEvent.clientY;
            startX = gIsTouch ? aEvent.originalEvent.touches[0].clientX : aEvent.clientX;

            // タッチ開始
            isTouchStart = true;
        });

        $(this).on(C_TOUCH_MOVE, function (aEvent) {

            aEvent.preventDefault();

            // タッチイベント中以外は反応させない。
            if (!isTouchStart) {
                return;
            }

            if (gIsTouch && aEvent.originalEvent.touches == undefined) {
                return;
            }

            //ドラッグ時の位置取得
            dragY = gIsTouch ? aEvent.originalEvent.touches[0].clientY : aEvent.clientY;
            dragX = gIsTouch ? aEvent.originalEvent.touches[0].clientX : aEvent.clientX;

            //上下左右判定
            if (!isCheakMove) {
                isCheakMove = true;
                if (Math.abs(startX - dragX) > Math.abs(startY - dragY)) {
                    // 左右時
                    isUpDuwn = false;
                }
                else {
                    // 上下時
                    isUpDuwn = true;
                }
            }

            // タップ時から移動した距離を取得
            moveY = startY - dragY;
            moveX = startX - dragX;
            var moveValY = moveY - oldMovY;
            var moveValX = moveX - oldMovX;
            oldMovY = moveY;
            oldMovX = moveX;

            if (isUpDuwn) {
                // 上下のみ反応
                $(this).scrollTop($(this).scrollTop() + moveValY);
            }
            else {
                // 左右のみ反応
                $(this).scrollLeft($(this).scrollLeft() + moveValX);
            }

            if (options.LinkScrollY) {
                if (isUpDuwn) {
                    for (var i = 0; i < options.LinkScrollTargetY.length; ++i) {
                        options.LinkScrollTargetY[i].scrollTop($(this).scrollTop());
                    }
                }
            }
            if (options.LinkScrollX) {
                if (!isUpDuwn) {
                    for (var i = 0; i < options.LinkScrollTargetX.length; ++i) {
                        options.LinkScrollTargetX[i].scrollLeft($(this).scrollLeft());
                    }
                }
            }
        });

        $(this).on(C_TOUCH_END, function (aEvent) {

            // タッチイベント中以外は反応させない。
            if (!isTouchStart) {
                return;
            }

            // フラグ初期化
            isTouchStart = false;
            isUpDuwn = false;
            isCheakMove = false;
            oldMovY = 0;
            oldMovX = 0;
        });

        return $(this);
    }
    
    // チップタップイベント
    // ・ドラッグ時は動作しない
    // チップスワイプイベント
    // チップホールドイベント
    $.fn.setChipEvent = function (aOptions) {

        var options = $.extend({
            swipeIntervalX: 80        // スワイプ時の許容範囲 : 横軸
          , swipeIntervalY: 10        // スワイプ時の許容範囲 : 縦軸
          , holdTimeInterval: 600     // ホールド判定時間     : ms
        }, aOptions);
        
        var touchStart = false;
        var touchMove = false;
        var eventTarget = null;
        
        var startPageX = null;
        var startPageY = null;
        var isSetSwipe = false;

        var holdAction = null;
        var touchHold = false;

        $.fn.setChipEvent.cancelEventFlag = false;

        $(this).bind(C_TOUCH_START, function (aEvent) {

            if (holdAction != null) {
                clearTimeout(holdAction);
            }

            touchStart = true;
            touchMove = false;
            touchHold = false;
            $.fn.setChipEvent.cancelEventFlag = false;

            eventTarget = aEvent.target;

            isSetSwipe = false;
            startPageX = gIsTouch ? aEvent.originalEvent.touches[0].pageX : aEvent.pageX;
            startPageY = gIsTouch ? aEvent.originalEvent.touches[0].pageY : aEvent.pageY;

            // ホールドイベント
            var holdObj = $(this);
            holdAction = setTimeout(function () {
                touchHold = true;
                if(!$.fn.setChipEvent.cancelEventFlag) {
                    holdObj.trigger("chipHold", {event:aEvent, target:holdObj});
                }
                clearTimeout(holdAction);
            }, options.holdTimeInterval);

        });

        $(this).bind(C_TOUCH_MOVE, function (aEvent) {

            if (!touchStart) {
                return;
            }
            
            if (holdAction != null && !touchMove) {
                clearTimeout(holdAction);
            }

            touchMove = true;
            touchHold = false;

            if (!isSetSwipe) {

                var movePageY = gIsTouch ? aEvent.originalEvent.touches[0].pageY : aEvent.pageY;
                if (Math.abs(startPageY - movePageY) >= options.swipeIntervalY) {
                    return;
                }

                var movePageX = gIsTouch ? aEvent.originalEvent.touches[0].pageX : aEvent.pageX;

                if (Math.abs(startPageX - movePageX) >= options.swipeIntervalX) {
                    isSetSwipe = true;
                    if(!$.fn.setChipEvent.cancelEventFlag) {
                        $(this).trigger('chipSwipe');
                    }
                }

            }
        });

        $(this).bind(C_TOUCH_END, function (aEvent) {

            // ムーブで入ってきた場合なので処理対象除外
            if (!touchStart) {
                return;
            }

            // ムーブした場合なので処理対象除外
            if (touchMove) {
                return;
            }

            // ホールドが完了しているので処理対象除外
            if (touchHold) {
                return;
            }
            if (holdAction != null) {
                clearTimeout(holdAction);
            }

            // 初期化
            touchStart = false;
            touchMove = false;
            touchHold = false;

            if(!$.fn.setChipEvent.cancelEventFlag) {
                $(this).trigger("chipTap", eventTarget);
            }

        });

    }
    
    // ドラッグ&ドロップ
    $.fn.dragAndDrop = function (aOptions) {

		var options = $.extend({
            event: null,                // イベントオブジェクト
            dragObject: $(this),        // ドラッグ対象オブジェクト
            zIndex: 0,                  // ドラッグ移動中の要素のz-index
            dragOpacity: 0.9,           // ドラッグ移動中の要素のopacity 
            dropOptionList: [{
                dropElement: null,      // ドロップされる要素
                dropHoverClass: null,   // ドロップされる要素の移動中に設定するクラス
                dropArea: null          // ドロップされる要素のエリア（省略可能）
            }],
            dragStart: null,            // ドラッグ開始時コールバック関数
            dragEnd: null,              // ドラッグ終了時コールバック関数
            offsetX: 0,                 // オフセットX
            offsetY: 0,                 // オフセットY
            initX: 5,                   // 初期移動量X
            initY: 1                    // 初期移動量Y
		}, aOptions);

        var dropObject = null;

        $.fn.dragAndDrop.dragHelper = options.dragObject.clone();
        $.fn.dragAndDrop.dragHelper.attr('id', 'dragChip').css({ 
            opacity: options.dragOpacity, 
            zIndex: options.zIndex, 
            position: 'absolute', 
            top: (options.dragObject.offset().top + options.offsetY + options.initY) + "px", 
            left: (options.dragObject.offset().left + options.offsetX + options.initX) + "px"
        });

        if (options.dragStart != null && typeof options.dragStart == 'function') {
            options.dragStart(event);
        }

        // 親フレームのBODY末尾に追加
        $(parent.document.body).append($.fn.dragAndDrop.dragHelper);

        var startPageX = options.event.pageX;
        var startPageY = options.event.pageY;

        var positionX = startPageX - options.dragObject.offset().left - options.initX;
        var positionY = startPageY - options.dragObject.offset().top - options.initY;

        var movePageX;
        var movePageY;

        $(document).bind(C_TOUCH_MOVE + ".dragAndDrop", function (aEvent) {

            movePageX = aEvent.pageX;
            movePageY = aEvent.pageY;

            var top = movePageY + options.offsetY - positionY;
            var left = movePageX + options.offsetX - positionX;
            
            $.fn.dragAndDrop.dragHelper.css({ 
                top: top + "px", 
                left: left + "px" 
            });
            
            dropObject = null;
            var isSearch = false;

            // ドロップされる要素のスタイルを操作する
            $.each(options.dropOptionList, function (aIndex, aValue) {

                isSearch = false;
                    
                if (dropObject == null) {
                    // エリア判定
                    if (aValue.dropArea != null) {
                        // 指定エリア分繰り替えす
                        aValue.dropArea.each(function () {
                            // X軸が範囲内
                            if ($(this).offset().left <= movePageX && movePageX <= ($(this).offset().left + $(this).width())) {
                                // Y軸が範囲内
                                if ($(this).offset().top <= movePageY && movePageY <= ($(this).offset().top + $(this).height())) {
                                    isSearch = true;
                                }
                            }
                        });
                    }
                    else {
                        isSearch = true;
                    }
                }

                if (isSearch) {

                    // 要素数分繰り返す
                    aValue.dropElement.each(function () {

                        // X軸が範囲内
                        if ($(this).offset().left <= movePageX && movePageX <= ($(this).offset().left + $(this).width())) {
                            // Y軸が範囲内
                            if ($(this).offset().top <= movePageY && movePageY <= ($(this).offset().top + $(this).height())) {
                                dropObject = $(this);
                            }
                        }
                    });
                }

                // チップが存在しない場合
                if (dropObject == null || dropObject.length == 0) {
                    $('.' + aValue.dropHoverClass).removeClass(aValue.dropHoverClass);
                }
                // 他のチップに選択が移動した場合
                else if (!dropObject.hasClass(aValue.dropHoverClass)) {
                    $('.' + aValue.dropHoverClass).removeClass(aValue.dropHoverClass);
                    dropObject.addClass(aValue.dropHoverClass);
                } 
            });

        });

        $(document).bind(C_TOUCH_END + ".dragAndDrop", function (aEvent) {

            endDrop(aEvent);
        });

        $(document).bind(C_TOUCH_START + ".dragAndDrop", function (aEvent) {

            dropObject = null;

            endDrop(aEvent);
        });

        function endDrop(aEvent) {
        
            //バインド解除
            $(document).unbind(C_TOUCH_MOVE + ".dragAndDrop");
            $(document).unbind(C_TOUCH_END + ".dragAndDrop");
            $(document).unbind(C_TOUCH_START + ".dragAndDrop");

            // ドロップされる要素のスタイルを元に戻す
            $.each(options.dropOptionList, function (aIndex, aValue) {

                $('.' + aValue.dropHoverClass).removeClass(aValue.dropHoverClass);
            });

            if (dropObject != null) {

                // 吸い込まれるように消えるアニメーション
                $.fn.dragAndDrop.dragHelper.css({
                    "transition" : "all linear 400ms",
                    "transform": "scale(0.0, 0.0)",
                    top: dropObject.offset().top + (dropObject.height() / 2) - ($.fn.dragAndDrop.dragHelper.height() / 2) + options.offsetY,
                    left: dropObject.offset().left + (dropObject.width() / 2) - ($.fn.dragAndDrop.dragHelper.width() / 2) + options.offsetX
                });
                $.fn.dragAndDrop.dragHelper.one('transitionend', function () {
                    $.fn.dragAndDrop.dragHelper.remove();
                    $.fn.dragAndDrop.dragHelper = null;
                });

                if (options.dragEnd != null && typeof options.dragEnd == 'function') {
                    options.dragEnd(aEvent, options.dragObject, dropObject);
                }

            }
            else {

                $.fn.dragAndDrop.dragHelper.css({
                    "transition": "400ms ease-out",
                    "top": options.dragObject.offset().top + options.offsetY,
                    "left": options.dragObject.offset().left + options.offsetX
                });
                $.fn.dragAndDrop.dragHelper.one("transitionend", function (e) {
                    $.fn.dragAndDrop.dragHelper.remove();
                    $.fn.dragAndDrop.dragHelper = null;

                    if (options.dragEnd != null && typeof options.dragEnd == 'function') {
                        options.dragEnd(aEvent, options.dragObject, dropObject);
                    }
                });
            }

        }

        return $(this);
    }
    
})(jQuery);