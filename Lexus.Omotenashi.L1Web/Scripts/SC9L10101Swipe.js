// タッチデバイスの判定用
var _ua = (function () {
    return {
        Touch: typeof document.ontouchstart != "undefined",
        Pointer: window.navigator.pointerEnabled,
        MSPoniter: window.navigator.msPointerEnabled
    }
})();

// タッチ系イベント名
var C_TOUCH_START = _ua.Pointer ? 'pointerdown' : _ua.MSPointer ? 'MSPointerDown' : _ua.Touch ? 'touchstart' : 'mousedown';
var C_TOUCH_MOVE = _ua.Pointer ? 'pointermove' : _ua.MSPointer ? 'MSPointerMove' : _ua.Touch ? 'touchmove' : 'mousemove';
var C_TOUCH_END = _ua.Pointer ? 'pointerup' : _ua.MSPointer ? 'MSPointerUp' : _ua.Touch ? 'touchend' : 'mouseup';

// プラグイン定義
(function ($) {
    $.fn.setChipSwipeEvent = function (aOptions) {
        var options = $.extend({
            swipeIntervalX: 50          // スワイプ時の許容範囲 : 横軸
          , swipeIntervalY: 50          // スワイプ時の許容範囲 : 縦軸
          , LSwipeTargetClassName: ""   // 左スワイプ時に表示するタグ名
          , RSwipeTargetClassName: ""   // 右スワイプ時に表示するタグ名
          , scrollSpeed: 10             // 上下フリック時のスクロールの速度
        }, aOptions);

        var isTouchStart = false;
        var isTouchMove = false;
        var isSetSwipe = false;
        var isSetLeftSwipe = false;
        var isSetRightSwipe = false;
        var isCheakMove = false;
        var isUpDuwn = false;

        var startPageX = 0;
        var startPageY = 0;
        var oldScrollY = 0;
        var moveValY = 0;

        var isLeftSwipeComp = false;
        var isRightSwipeComp = false;
        var isRightHalfSwipeComp = false;

        $(this).parents("#chip-list").off("mouseleave");
        $(this).parents("#chip-list").on("mouseleave", function () {
            init();
        });

        $(this).off(C_TOUCH_START);
        $(this).on(C_TOUCH_START, function (aEvent) {
            init();
            isTouchStart = true;
            startPageX = getPositionX(aEvent);
            startPageY = getPositionY(aEvent);
        });

        $(this).off(C_TOUCH_MOVE);
        $(this).on(C_TOUCH_MOVE, function (aEvent) {

            if (!isTouchStart) {
                return;
            }

            // 移動距離取得
            var movePageX = getPositionX(aEvent);
            var movePageY = getPositionY(aEvent);
            var moveY = startPageY - movePageY;
            var moveX = startPageX - movePageX;

            //上下左右判定
            if (!isCheakMove) {
                // 左右共に規定値以内のスワイプ量の場合は処理しない
                if ((Math.abs(moveY) <= options.swipeIntervalY) && (Math.abs(moveX) <= options.swipeIntervalX)) {
                    return;
                }

                if (Math.abs(moveY) > options.swipeIntervalY) {
                    isUpDuwn = true;
                }
                else {
                    isUpDuwn = false;
                }

                isCheakMove = true;
            }

            isTouchMove = true;

            if (isUpDuwn) {
                // 上下時処理
                // 来店チップエリアを上下にスクロールさせる
                if (oldScrollY == 0) {
                    moveValY = moveY - options.swipeIntervalY;
                }
                else {
                    moveValY = moveY - oldScrollY;
                }

                if (moveValY < 0) {
                    moveValY = moveValY - options.scrollSpeed;
                }
                else {
                    moveValY = moveValY + options.scrollSpeed;
                }

                oldScrollY = moveY;
                $(this).parents("#chip-list").scrollTop($(this).parents("#chip-list").scrollTop() + moveValY);
            }
            else {
                // 左右時処理
                var leftTarget = $(this).parents("div.reservation-chip").find("." + options.LSwipeTargetClassName);
                var rightTarget = $(this).parents("div.reservation-chip").find("." + options.RSwipeTargetClassName);

                // 設定値以上のスワイプ操作にてスワイプと判断する
                if (Math.abs(moveX) <= options.swipeIntervalX) {
                    return;
                }

                isSetSwipe = true;

                // 左右どちらのスワイプか判断
                if (moveX <= 0) {
                    // スワイプ対象が存在しない場合は処理しない
                    if (leftTarget.length == 0) {
                        return;
                    }

                    // 右スワイプ中は処理しない
                    if (isSetRightSwipe) {
                        return;
                    }

                    if ($(rightTarget).hasClass("active")) {
                        resetRightArea(rightTarget);
                    }

                    isSetLeftSwipe = true;

                    // 既に表示済みの場合は処理しない
                    if ($(leftTarget).hasClass("active")) {
                        isLeftSwipeComp = true;
                        return;
                    }

                    var absMove = Math.abs(moveX) - $(leftTarget).width() - options.swipeIntervalX + 17;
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

                    if ($(leftTarget).hasClass("active")) {
                        resetLeftArea(leftTarget);
                    }

                    isSetRightSwipe = true;

                    // 既に表示済みの場合は処理しない
                    if ($(rightTarget).hasClass("active")) {
                        isRightSwipeComp = true;
                        return;
                    }

                    var dispWidth = 0;
                    if ($(rightTarget).hasClass("active")) {
                        dispWidth = 110;
                    }

                    var absMove = Math.abs(moveX) - $(rightTarget).width() - options.swipeIntervalX + dispWidth + 17;

                    // UT-197：暫定対応
                    if (absMove < 0) {
                        isRightSwipeComp = false;
                        $(rightTarget).css({ right: absMove + 'px' });
                    }
                    else {
                        isRightSwipeComp = true;
                        $(rightTarget).css({ right: '0px' });
                    }

                    // UT-197：暫定対応
                    //if (absMove >= 0 || (absMove < 0 && absMove > -400)) {
                    //    isRightSwipeComp = true;
                    //    isRightHalfSwipeComp = false;
                    //    if (absMove >= 0) {
                    //        absMove = 0;
                    //    }
                    //}
                    //else if (absMove < 0 && absMove > -790) {
                    //    isRightSwipeComp = false;
                    //    isRightHalfSwipeComp = true;
                    //}
                    //else {
                    //    isRightSwipeComp = false;
                    //    isRightHalfSwipeComp = false;
                    //}
                    //$(rightTarget).css({ right: absMove + 'px' });
                }
            }
        });

        $(this).off(C_TOUCH_END);
        $(this).on(C_TOUCH_END, function (aEvent) {

            if (!isTouchStart) {
                return;
            }

            // 上下スワイプ時
            if (isUpDuwn) {
                init();
                return;
            }

            if (!isSetSwipe) {
                init();

                resetLeftArea($(this).parents("div.reservation-chip").find("." + options.LSwipeTargetClassName));
                resetRightArea($(this).parents("div.reservation-chip").find("." + options.RSwipeTargetClassName));

                $(this).trigger('ChipTap');
                return;
            }

            if (isLeftSwipeComp) {

                init();

                $(this).parents("div.reservation-chip").find("." + options.LSwipeTargetClassName).addClass("active");

                $(this).trigger('LeftSwipeComp');
                return;
            }

            if (isRightHalfSwipeComp) {

                init();

                $(this).parents("div.reservation-chip").find("." + options.RSwipeTargetClassName).animate({ right: '-190px' }, { queue: false, duration: 500 });
                $(this).parents("div.reservation-chip").find("." + options.RSwipeTargetClassName).addClass("active");
                return;
            }

            if (isRightSwipeComp) {

                init();

                // UT-197：暫定対応
                $(this).parents("div.reservation-chip").find("." + options.RSwipeTargetClassName).addClass("active");
                $(this).trigger('RightSwipeComp');
                return;
            }

            init();

            resetLeftArea($(this).parents("div.reservation-chip").find("." + options.LSwipeTargetClassName));
            resetRightArea($(this).parents("div.reservation-chip").find("." + options.RSwipeTargetClassName));
        });

        $(this).off("mouseleave");
        $(this).on("mouseleave", function (aEvent) {

            if (!isTouchStart) {
                return;
            }
            if (!isTouchMove) {
                return;
            }

            if (isUpDuwn) {
                return;
            }

            if (isLeftSwipeComp) {
                init();
                $(this).parents("div.reservation-chip").find("." + options.LSwipeTargetClassName).addClass("active");
                $(this).trigger('LeftSwipeComp');
                return;
            }

            if (isRightSwipeComp) {

                init();
                // UT-197：暫定対応
                $(this).parents("div.reservation-chip").find("." + options.RSwipeTargetClassName).addClass("active");
                $(this).trigger('RightSwipeComp');
                return;
            }

            init();

            resetLeftArea($(this).parents("div.reservation-chip").find("." + options.LSwipeTargetClassName));
            resetRightArea($(this).parents("div.reservation-chip").find("." + options.RSwipeTargetClassName));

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
            isCheakMove = false;
            isUpDuwn = false;
            oldScrollY = 0;
        }

        // 左スワイプエリアの表示リセット
        function resetLeftArea(target) {

            if (target.length == 0) {
                return;
            }

            var width = $(target).width() - 19;
            $(target).animate({ left: '-' + width + 'px' }, { queue: false, duration: 500 });
            $(target).removeClass("active");
        }

        // 右スワイプエリアの表示リセット
        function resetRightArea(target) {

            if (target.length == 0) {
                return;
            }

            var width = $(target).width() - 19;
            $(target).animate({ right: '-' + width + 'px' }, { queue: false, duration: 500 });
            $(target).removeClass("active");
        }

        return this;
    }

    // 横軸の位置取得
    function getPositionX(aEvent) {
        var point = aEvent.originalEvent.changedTouches ? aEvent.originalEvent.changedTouches[0] : aEvent;
        return point.pageX;
    }

    // 縦軸の位置取得
    function getPositionY(aEvent) {
        var point = aEvent.originalEvent.changedTouches ? aEvent.originalEvent.changedTouches[0] : aEvent;
        return point.pageY;
    }
})(jQuery);
