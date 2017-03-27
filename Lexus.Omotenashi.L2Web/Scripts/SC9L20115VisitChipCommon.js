// タッチデバイスの判定用
var gIsTouch = false;
var gAgent = navigator.userAgent.toLowerCase();
if (0 <= gAgent.indexOf('iphone') || 0 <= gAgent.indexOf('ipad') || ( gAgent.indexOf('windows') > 0 && gAgent.indexOf('phone') > 0)) {
    gIsTouch = true;
}

// タッチ系イベント名
var C_TOUCH_START = gIsTouch ? 'touchstart' : 'mousedown';
var C_TOUCH_MOVE = gIsTouch ? 'touchmove' : 'mousemove';
var C_TOUCH_END = gIsTouch ? 'touchend' : 'mouseup';

// プラグイン定義
(function ($) {
    $.fn.setChipSwipeEvent = function (aOptions) {
        var options = $.extend({
            swipeIntervalX: 50          // スワイプ時の許容範囲 : 横軸
          , LSwipeTargetClassName: ""   // 左スワイプ時に表示するタグ名
          , RSwipeTargetClassName: ""   // 右スワイプ時に表示するタグ名
        }, aOptions);
        
        var isTouchStart = false;
        var isTouchMove = false;
        var isSetSwipe = false;
        var isSetLeftSwipe = false;
        var isSetRightSwipe = false;
        
        var startPageX = null;
        
        var isLeftSwipeComp = false;
        var isRightSwipeComp = false;
        var isRightHalfSwipeComp = false;
        
        $(this).on(C_TOUCH_START, function (aEvent) {
            isTouchStart = true;
            isTouchMove = false;
            isSetSwipe = false;
            startPageX = getPositionX(aEvent);
        });
        
        $(this).on(C_TOUCH_MOVE, function (aEvent) {
            if (!isTouchStart) {
                return;
            }

            var leftTarget = $(this).parents("div.visitChipInner").find("." + options.LSwipeTargetClassName);
            var rightTarget = $(this).parents("div.visitChipInner").find("." + options.RSwipeTargetClassName);

            var movePageX = getPositionX(aEvent);
            var move = startPageX - movePageX;
            
            // 設定値以上のスワイプ操作にてスワイプと判断する
            if (Math.abs(move) <= options.swipeIntervalX) {
                return;
            }
            
            isTouchMove = true;
            isSetSwipe = true;
            
            // 左右どちらのスワイプか判断
            if (move <= 0) {
                // スワイプ対象が存在しない場合は処理しない
                if (leftTarget.length == 0) {
                    return;
                }

                // 右スワイプ中は処理しない
                if (isSetRightSwipe) {
                    return;
                }

                isSetLeftSwipe = true;
                
                var absMove = Math.abs(move) - $(leftTarget).width() - options.swipeIntervalX + 17;
                if (absMove < 0) {
                    isLeftSwipeComp = false;
                    $(leftTarget).css({ left: absMove + 'px' });
                }
                else {
                    isLeftSwipeComp = true;
                    $(leftTarget).css({ left: '0px' });
                }
            }
            else {

                // スワイプ対象が存在しない場合は処理しない
                if (rightTarget.length == 0) {
                    return;
                }

                // 左スワイプ中は処理しない
                if (isSetLeftSwipe) {
                    return;
                }

                isSetRightSwipe = true;

                var dispWidth = 0;
                if ($(rightTarget).hasClass("active")) {
                    dispWidth = 110;
                }

                var absMove = Math.abs(move) - $(rightTarget).width() - options.swipeIntervalX + dispWidth + 17;
                if (absMove >= 0) {
                    isRightSwipeComp = true;
                    isRightHalfSwipeComp = false;
                    $(rightTarget).css({ right: '0px' });
                }
                else if (absMove < 0 && absMove > -690) {
                    isRightSwipeComp = false;
                    isRightHalfSwipeComp = true;
                    $(rightTarget).css({ right: absMove + 'px' });
                }
                else {
                    isRightSwipeComp = false;
                    isRightHalfSwipeComp = false;
                    $(rightTarget).css({ right: absMove + 'px' });
                }
            }
        });
        
        $(this).on(C_TOUCH_END, function (aEvent) {

            if (!isTouchStart) {
                return;
            }

            if (!isSetSwipe) {
                init();

                resetLeftArea($(this).parents("div.visitChipInner").find("." + options.LSwipeTargetClassName));
                resetRightArea($(this).parents("div.visitChipInner").find("." + options.RSwipeTargetClassName));

                $(this).trigger('ChipTap');
                return;
            }

            if (isLeftSwipeComp) {

                init();

                $(this).parents("div.visitChipInner").find("." + options.LSwipeTargetClassName).addClass("active");

                $(this).trigger('LeftSwipeComp');
                return;
            }

            if (isRightHalfSwipeComp) {

                init();

                $(this).parents("div.visitChipInner").find("." + options.RSwipeTargetClassName).animate({ right: '-690px' }, { queue: false, duration: 500 });
                $(this).parents("div.visitChipInner").find("." + options.RSwipeTargetClassName).addClass("active");
                return;
            }

            if (isRightSwipeComp) {

                init();

                $(this).trigger('RightSwipeComp');
                return;
            }

            init();

            resetLeftArea($(this).parents("div.visitChipInner").find("." + options.LSwipeTargetClassName));
            resetRightArea($(this).parents("div.visitChipInner").find("." + options.RSwipeTargetClassName));
        });
        
        $(this).on("mouseleave", function (aEvent) {

            if (!isTouchStart) {
                return;
            }
            if (!isTouchMove) {
                return;
            }

            init();

            resetLeftArea($(this).parents("div.visitChipInner").find("." + options.LSwipeTargetClassName));
            resetRightArea($(this).parents("div.visitChipInner").find("." + options.RSwipeTargetClassName));

        });

        // フラグ初期化
        function init() {
            isTouchStart = false;
            isTouchMove = false;
            isLeftSwipeComp = false;
            isRightSwipeComp = false;
            isRightHalfSwipeComp = false;
            isSetSwipe = false;
            isSetLeftSwipe = false;
            isSetRightSwipe = false;
        }
        
        // 左スワイプエリアの表示リセット
        function resetLeftArea(target) {

            if (target.length == 0) {
                return;
            }

            var width = $(target).width() - 19;
            $(target).animate({ left: '-' + width + 'px' }, { queue: false, duration: 500 });
        }

        // 右スワイプエリアの表示リセット
        function resetRightArea(target) {

            if (target.length == 0) {
                return;
            }

            var width = $(target).width() - 19;
            $(target).animate({ right: '-' + width + 'px' }, { queue: false, duration: 500 });
        }

        return this;
    }
    
    function getPositionX(aEvent) {
        return gIsTouch ? aEvent.originalEvent.touches[0].pageX : aEvent.pageX;
    }
})(jQuery);