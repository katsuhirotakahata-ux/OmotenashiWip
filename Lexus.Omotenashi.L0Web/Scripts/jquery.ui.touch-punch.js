/*！
 * RWAPソフトウェアによって変更されたjQueryUITouch Punch 1.0.8
 * 2014年以降更新されていないオリジナルのtouchpunchv0.2.3に基づいています
 *
 * 元のコードの問題に関するさまざまな提案された変更を考慮したRWAPソフトウェアによる更新
 *
 * オリジナル：https：//github.com/furf/jquery-ui-touch-punch
 * Copyright 2011–2014、Dave Furfero
 * MITまたはGPLバージョン2ライセンスの下でデュアルライセンスされています。
 *
 * フォーク：https：//github.com/RWAP/jquery-ui-touch-punch
 *
 * 依存：
 * jquery.ui.widget.js
 * jquery.ui.mouse.js
 */

(function (factory) {
    if (typeof define === "function" && define.amd) {

        // AMD. 匿名モジュールとして登録する
        define(["jquery", "jquery.ui"], factory);
    } else {

        // グローバルブラウザ
        factory(jQuery);
    }
}(function ($) {

    // タッチサポートの検出-WindowsSurfaceデバイスおよびその他のタッチデバイス
    $.support.mspointer = window.navigator.msPointerEnabled;
    $.support.touch = ('ontouchstart' in document
    || 'ontouchstart' in window
    || window.TouchEvent
    || (window.DocumentTouch && document instanceof DocumentTouch)
    || navigator.maxTouchPoints > 0
    || navigator.msMaxTouchPoints > 0
    );

    // タッチまたはマウスをサポートしていないブラウザを無視する
    if ((!$.support.touch && !$.support.mspointer) || !$.ui.mouse) {
        return;
    }

    var mouseProto = $.ui.mouse.prototype,
    _mouseInit = mouseProto._mouseInit,
    _mouseDestroy = mouseProto._mouseDestroy,
    touchHandled;

    /**
    * タッチイベントのx、y位置を取得する
    * @param {Object} event タッチイベント
    */
    function getTouchCoords(event) {
        return {
            x: event.originalEvent.changedTouches[0].pageX,
            y: event.originalEvent.changedTouches[0].pageY
        };
    }

    /**
    * 対応するタッチイベントに基づいてマウスイベントをシミュレートする
    * @param {Object} event タッチイベント
    * @param {String} simulatedType 対応するマウスイベント
    */
    function simulateMouseEvent(event, simulatedType) {

        // マルチタッチイベントを無視する
        if (event.originalEvent.touches.length > 1) {
            return;
        }

        // touchmoveイベントのデフォルト動作がキャンセルされないエラーの対応
        if (event.cancelable) {
            event.preventDefault();
        }

        var touch = event.originalEvent.changedTouches[0],
        simulatedEvent = document.createEvent('MouseEvents');

        /*
        * タッチイベントの座標を使用して、マウスイベントを初期化してシミュレートする
        * initMouseEventメソッド    作成されたマウスイベントの値を初期化する。
        * ＜引数＞
        * type	        設定するイベントのtypeの文字列を指定する。 マウスイベントの指定可能なタイプ：click、mousedown、mouseup、 mouseover、mousemove、mouseout
        * canBubble	    イベントがバブリング出来るか否かを指定する。 event.bubblesの値を設定する。
        * cancelable	イベントのデフォルトの動作をキャンセルさせることが出来るか否かを指定する。 event.cancelableの値を設定する。
        * view	        イベントのAbstractViewを指定する。 これにはwindowを渡す必要があります。 event.viewの値を設定する。
        * detail	    イベントのマウスのクリック回数です。 event.detailの値を設定する。
        * screenX	    イベントのスクリーンのx座標です。 event.screenXの値を設定する。
        * screenY	    イベントのスクリーンのy座標です。 event.screenYの値を設定する。
        * clientX	    イベントのクライアントのx座標です。 event.clientXの値を設定する。
        * clientY	    イベントのクライアントのy座標です。 event.clientYの値を設定する。
        * ctrlKey	    イベント中にCtrlキーが押されていたか否かを指定する。 event.ctrlKeyの値が設定されます。
        * altKey	    イベント中にAltキーが押されていたか否かを指定する。 event.altKeyの値が設定されます。
        * shiftKey	    イベント中にShiftキーが押されていたか否かを指定する。 event.shiftKeyの値が設定されます。
        * metaKey	    イベント中にMetaキーが押されていたか否かを指定する。 event.metaKeyの値が設定されます。
        * button	    イベントのマウスのevent.buttonです。
        * relatedTarget	イベントに関連するイベントターゲットです。 特定のイベントのタイプでのみ使用されます。(例えば、mouseover、mouseout) また、nullを渡すことも出来ます。
        */
        simulatedEvent.initMouseEvent(
        simulatedType, // type
        true, // bubbles
        true, // cancelable
        window, // view
        1, // detail
        touch.screenX, // screenX
        touch.screenY, // screenY
        touch.clientX, // clientX
        touch.clientY, // clientY
        false, // ctrlKey
        false, // altKey
        false, // shiftKey
        false, // metaKey
        0, // button
        null // relatedTarget
        );

        // シミュレートされたイベントをターゲット要素にディスパッチする
        event.target.dispatchEvent(simulatedEvent);
    }

    /**
    * jQueryUIウィジェットのtouchstartイベントを処理する
    * @param {Object} event ウィジェット要素のタッチスタートイベント
    */
    mouseProto._touchStart = function (event) {

        var self = this;

        // タッチ開始のタイムスタンプを設定する
        this._startedMove = event.timeStamp;

        // タッチ開始時のx、y位置を取得する
        self._startPos = getTouchCoords(event);

        // 別のウィジェットがすでに処理されている場合は、イベントを無視する
        if (touchHandled || !self._mouseCapture(event.originalEvent.changedTouches[0])) {
            return;
        }

        // 他のウィジェットがタッチイベントを継承しないようにフラグを設定する
        touchHandled = true;

        // タッチ操作時点ではtouchmoveと判定しないようにフラグを設定する
        self._touchMoved = false;

        // mouseoverイベントをシミュレートする
        simulateMouseEvent(event, 'mouseover');

        // mousemoveイベントをシミュレートする
        simulateMouseEvent(event, 'mousemove');

        // mousedownイベントをシミュレートする
        simulateMouseEvent(event, 'mousedown');
    };

    /**
    * jQueryUIウィジェットのtouchmoveイベントを処理する
    * @param {Object} event ドキュメントのtouchmoveイベント
    */
    mouseProto._touchMove = function (event) {

        // 処理されない場合はイベントを無視する
        if (!touchHandled) {
            return;
        }

        // touchmoveと判定
        this._touchMoved = true;

        // mousemoveイベントをシミュレートする
        simulateMouseEvent(event, 'mousemove');
    };

    /**
    * jQueryUIウィジェットのtouchendイベントを処理する
    * @param {Object} event ドキュメントのtouchendイベント
    */
    mouseProto._touchEnd = function (event) {

        // 処理されない場合はイベントを無視する
        if (!touchHandled) {
            return;
        }

        // mouseupイベントをシミュレートする
        simulateMouseEvent(event, 'mouseup');

        // mouseoutイベントをシミュレートする
        simulateMouseEvent(event, 'mouseout');

        // ダブルタップ判定フラグ
        var isDblTap = false;
        if (this._endedTouch != null) {
            // 前回タップ終了時の時刻～現在の時刻の差分を取得
            var timeFromPrevTouchEnd = event.timeStamp - this._endedTouch;

            // 250ms より小さい場合はダブルタップ（true）と判定 
            isDblTap = timeFromPrevTouchEnd < 250;
        }

        // タッチ開始後に動かなかった場合はクリック扱いとする
        // これをシミュレーションの時間の長さと移動距離で判定する
        // AppleStylus(タッチペン)も使用できるようにする
        var timeMoving = event.timeStamp - this._startedMove;
        
        if (!this._touchMoved || timeMoving < 500) {
            if (isDblTap) {
                // ダブルクリックイベントをシミュレートする
                simulateMouseEvent(event, 'dblclick');
            } else {
                // クリックイベントをシミュレートする
                simulateMouseEvent(event, 'click');
            }
        } else {
            // タッチ終了時のx、y位置を取得する
            var endPos = getTouchCoords(event);
            if ((Math.abs(endPos.x - this._startPos.x) < 10) && (Math.abs(endPos.y - this._startPos.y) < 10)) {

                // タッチ開始後に動かなかった場合はクリック扱いとする
                if (!this._touchMoved || event.originalEvent.changedTouches[0].touchType === 'stylus') {
                    if (isDblTap) {
                        // ダブルクリックイベントをシミュレートする
                        simulateMouseEvent(event, 'dblclick');
                    } else {
                        // クリックイベントをシミュレートする
                        simulateMouseEvent(event, 'click');
                    }
                }
            }
        }

        // タッチ終了時のタイムスタンプを前回タップ終了時刻として設定する
        this._endedTouch = event.timeStamp;

        // touchmove中のフラグ設定を解除する
        this._touchMoved = false;

        // 他のウィジェットがタッチイベントを継承できるようにフラグ設定を解除する
        touchHandled = false;
    };

    /**
    * タッチイベントをサポートするための$.ui.mouse_mouseInitメソッドのダック・タイピング。
    * バインドされたタッチイベントハンドラーでウィジェットを拡張する為に
    * タッチイベントをマウスイベントに変換してウィジェットに渡すオリジナルの
    * マウスイベント処理メソッド。
    */
    mouseProto._mouseInit = function () {

        var self = this;

        // Microsoft Surface Support　(元のタッチアクションを削除)
        if ($.support.mspointer) {
            self.element[0].style.msTouchAction = 'none';
        }

        // タッチハンドラーをウィジェットの要素に委任する
        self.element.on({
            touchstart: $.proxy(self, '_touchStart'),
            touchmove: $.proxy(self, '_touchMove'),
            touchend: $.proxy(self, '_touchEnd')
        });

        // 元の$.ui.mouseinitメソッドを呼び出す
        _mouseInit.call(self);
    };

    /**
    * タッチイベントハンドラーを削除する
    */
    mouseProto._mouseDestroy = function () {

        var self = this;

        // タッチハンドラーをウィジェットの要素に委任する
        self.element.off({
            touchstart: $.proxy(self, '_touchStart'),
            touchmove: $.proxy(self, '_touchMove'),
            touchend: $.proxy(self, '_touchEnd')
        });

        // 元の$.ui.mousedestroyメソッドを呼び出す
        _mouseDestroy.call(self);
    };

    jQuery.event.special.touchstart = {
        setup: function (_, ns, handle) {
            if (ns.includes("noPreventDefault")) {
                this.addEventListener("touchstart", handle, { passive: false });
            } else {
                this.addEventListener("touchstart", handle, { passive: true });
            }
        }
    };

    jQuery.event.special.touchmove = {
        setup: function (_, ns, handle) {
            if (ns.includes("noPreventDefault")) {
                this.addEventListener("touchmove", handle, { passive: false });
            } else {
                this.addEventListener("touchmove", handle, { passive: true });
            }
        }
    };

}));