<chip-list>
    <style>
    :scope {
        display: flex;
        flex-direction: column;
        flex: 1;
        height: 100%;
    }

    :scope .L30402-area-title {
        background-color: black;
        border-radius: 5px;
        color: white;
        display: flex;
        flex: 0 0 auto;
        height: 54px;
        font-size: 36px;
        justify-content: center;
    }

    :scope .L30402-chip-list {
        flex: 1 1 100%;
        overflow-x: hidden;
    }

    :scope .L30402-chip-list-scroll {
        align-content: flex-start;
        display: flex;
        flex-direction: row;
        flex-wrap: wrap;
        height: 100%;
        justify-content: flex-start;
        overflow-y: scroll;
        scrollbar-face-color: lightgray;
        scrollbar-arrow-color: lightgray;
        scrollbar-track-color: lightgray;
        scrollbar-highlight-color: lightgray;
        scrollbar-shadow-color: lightgray;
        scrollbar-3dlight-color: lightgray;
        scrollbar-darkshadow-color: lightgray;
        filter:chroma(color=lightgray);
        filter:progid:DXImageTransform.Microsoft.Chroma(Color=lightgray)
    }
    :scope .L30402-scroll-btn-parent {
        align-items: center;
        display: flex;
        flex: 0 0 auto;
        justify-content: center;
        width: 100%;
    }
    :scope .L30402-list-main {
        display: flex;
        flex-direction: column;
        flex: 1 1 100%;
    }
    :scope .L30402-scroll-btn {
        flex: 0 0 auto;
    }
    :scope .L30402-scroll-btn-up {
    }
    :scope .L30402-scroll-btn-down {
        -moz-transform: rotate(180deg);
        -ms-transform: rotate(180deg);
        -webkit-transform: rotate(180deg);
        transform: rotate(180deg);
    }
    #news {
    }
    </style>

    <!-- タイトル -->
    <div class="L3-Drop-Shadow L30402-area-title">
        <span>
            <yield from="title" />
        </span>
    </div>
    <div class="L30402-list-main">
        <div class="L30402-scroll-btn-parent">
            <img class="L30402-scroll-btn"
                 onclick="{onClickUp}"
                 onmouseup="{onMouseUpUp}"
                 onmouseleave="{onMouseLeaveUp}"
                 onmousedown="{onMouseDownUp}"
                 show="{isScrollUp}"
                 src="Image/UpArrow1.png"/>
        </div>
        <div class="L30402-chip-list" style="width: {width}px;" onscroll="{onScrollParent}">
            <div class="L30402-chip-list-scroll" style="width: {width + 17}px;"
                 onscroll="{onScroll}">
                <yield from="chip" />
            </div>
        </div>
        <div class="L30402-scroll-btn-parent">
            <img class="L30402-scroll-btn L30402-scroll-btn-down"
                 onclick="{onClickDown}"
                 onmouseup="{onMouseUpDown}"
                 onmouseleave="{onMouseLeaveDown}"
                 onmousedown="{onMouseDownDown}"
                 show="{isScrollDown}"
                 src="Image/UpArrow1.png"/>
        </div>
    </div>

    <script>
    var self = this;
    self.app = riot.mixin('App');
    self.width = parseInt(opts.width);
    self.isScrollUp = false;
    self.isScrollDown = false;

    /**
     * スクロールボタン表示更新
     */
    self.updateScroll = function() {
        var changed = false;
        var elm = $(self.root).find('.L30402-chip-list-scroll');

        var newUp = false;
        if (typeof(elm.scrollTop()) !== 'undefined') {
            newUp = elm.scrollTop() != 0;
        }
        if (self.isScrollUp != newUp) {
            self.isScrollUp = newUp;
            changed = true;
        }

        var newDown = false;
        if (elm.get(0) != null) {
            newDown = elm.get(0).scrollHeight != elm.get(0).clientHeight + elm.scrollTop();
        }
        if (self.isScrollDown != newDown) {
            self.isScrollDown = newDown;
            changed = true;
        }

        return changed;
    }

    /**
     * スクロールイベントハンドラ
     */
    self.onScroll = function(e) {
        if (!self.updateScroll())
            e.preventUpdate = true;
    };

    self.onScrollParent = function(e) {
        e.preventUpdate = true;
        e.preventDefault();
        e.currentTarget.scrollLeft = 0;
        return true;
    };

    self._scrollUpTimer = null;
    /**
     * 上スクロール
     */
    self.scrollUp = function() {
        var elm = $(self.root).find('.L30402-chip-list-scroll');
        var cur = elm.scrollTop();
        elm.scrollTop(cur - 60);
    };
    /**
     * 上スクロールボタン
     */
    self.onClickUp = function(e) {
        e.preventUpdate = true;
        self.scrollUp();
    };
    self.onMouseDownUp = function(e) {
        e.preventUpdate = true;
        self._scrollUpTimer = setInterval(function() {
            self.scrollUp();
        }, 250);
    };
    self.onMouseUpUp = function(e) {
        e.preventUpdate = true;
        clearInterval(self._scrollUpTimer);
    };
    self.onMouseLeaveUp = function(e) {
        e.preventUpdate = true;
        clearInterval(self._scrollUpTimer);
    };

    self._scrollDownTimer = null;
    self.scrollDown = function() {
        var elm = $(self.root).find('.L30402-chip-list-scroll');
        var cur = elm.scrollTop();
        elm.scrollTop(cur + 60);
    };
    /**
     * 下スクロールボタン
     */
    self.onClickDown = function(e) {
        e.preventUpdate = true;
        self.scrollDown();
    };
    self.onMouseDownDown = function(e) {
        e.preventUpdate = true;
        self._scrollDownTimer = setInterval(function() {
            self.scrollDown();
        }, 250);
    };
    self.onMouseUpDown = function(e) {
        e.preventUpdate = true;
        clearInterval(self._scrollDownTimer);
    };
    self.onMouseLeaveDown = function(e) {
        e.preventUpdate = true;
        clearInterval(self._scrollDownTimer);
    };

    self.onUpdated = function() {
        if (self.updateScroll())
            self.update();
    };
    self.on('updated', self.onUpdated);

    self.onUpdate = function(e) {
        if (self.updateScroll())
            self.update();
    };
    self.on('update', self.onUpdate);

    /**
     * タグ更新
     */
    self.one('mount', function(e) {
        if (self.updateScroll())
            self.update();
    });

    /**
     */
    self.one('unmount', function(e) {
        self.off('update', self.onUpdate);
        self.off('updated', self.onUpdated);

        delete self.onUpdated;

        delete self.width;
        delete self.isScrollUp;
        delete self.isScrollDown;
    });

    self.updateScroll();
    self.update();
    </script>
</chip-list>
