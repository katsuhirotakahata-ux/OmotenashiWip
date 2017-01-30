<taiten-list>
    <!--退店客リストリスト -->
    <style>
    :scope {
        display: block;
    }
    .L30305-area {
      border-style: solid;
      border-width: 2px;
      border-color: rgba(255, 255, 255, 0.3);
      background-image: -moz-linear-gradient( 90deg, rgba(95,95,95,0.3) 0%, rgba(152,152,152,0.3) 45%, rgba(208,208,208,0.3) 70%);
      background-image: -webkit-linear-gradient( 90deg, rgba(95,95,95,0.3) 0%, rgba(152,152,152,0.3) 45%, rgba(208,208,208,0.3) 70%);
      background-image: -ms-linear-gradient( 90deg, rgba(95,95,95,0.3) 0%, rgba(152,152,152,0.3) 45%, rgba(208,208,208,0.3) 70%);
        border-radius: 5px;
        float: left;
        height: 100%;
        margin: 5px;
        width: 100%;
        overflow-y: hidden;
        position: relative;
    }

    .L30305-title-area {
      background-image: -moz-linear-gradient( -90deg, rgb(95,95,95) 0%, rgb(63,63,63) 12%, rgb(30,30,30) 100%);
      background-image: -webkit-linear-gradient( -90deg, rgb(95,95,95) 0%, rgb(63,63,63) 12%, rgb(30,30,30) 100%);
      background-image: -ms-linear-gradient( -90deg, rgb(95,95,95) 0%, rgb(63,63,63) 12%, rgb(30,30,30) 100%);
        border-radius: 5px;
        color: white;
        float: none;
        font-size: 24px;
        padding: 8px;
        text-align: center;
        vertical-align: middle;
    }

    .L30305-visitor-parent {
        height: 100%;
        overflow: hidden;
        width: 100%;
    }

    .L30305-visitor-scroll {
        height: 890px;
        overflow-y: scroll;
        width: 1620px;
    }

    .L30305-visitor {
        float: left;
        margin-top: 5px;
    }

    .L30305-parentvisitor{
        margin: 5px;
        width: 310px;
    }

    /* スクロールボタン */
    .L30305-scroll-up,
    .L30305-scroll-down
    {
        color: white;
        display: inline-block;
        float: none;
        height: 24px;
        padding: 0;
        text-align: center;
        width: 100%;
    }

    .L30305-scroll-down
    {
        bottom: 0;
        left: 0;
        position: absolute;
    }

    /* スクロールボタンの画像 */
    .L30305-scroll-image {
        height: 24px;
    }

    .L30305-scroll-image-up {
    }

    .L30305-scroll-image-down {
        transform: rotate(180deg);
        -moz-transform: rotate(180deg);
        -ms-transform: rotate(180deg);
        -webkit-transform: rotate(180deg);
    }
    </style>

    <div class="L30305-shadow L30305-area" >
        <div class="L30305-title-area" style="background-color: {backColor};">
            退店客リスト
        </div>
        <!--上スクロールボタン-->
        <div class="L30305-scroll-up"
             disable="{!isScroll}"
             onclick="{_onClickUp}">
            <img class="L30305-scroll-image L30305-scroll-image-up" if="{isScroll}" src="image/UpArrow1.png"/>
        </div>

        <div class="L30305-visitor-parent">
            <div id="L30305-visitor-scroll" class="L30305-visitor-scroll">
                <div class="L30305-visitor" each="{visitors}">
                    <div class="L30305-parentvisitor">
                        <chip rttId="{id}" chipno="{chipNo}" idVehicle="{idVehicle}" areaCd="TAITEN" />
                    </div>
                </div>
            </div>
        </div>

        <!--下スクロール-->
        <div class="L30305-scroll-down"
             disable="{!isScroll}"
             onclick="{_onClickDown}">
            <img class="L30305-scroll-image L30305-scroll-image-down" if="{isScroll}" src="image/UpArrow1.png"/>
        </div>
    </div>

    <script>
    var self = this;
    self.app = riot.mixin('App');
    self.horizontalchips = 5;

    /**
     * 内部処理関数
     */

    // 更新処理
    var refresh = function() {
        self.areaCd = opts.category;
        self.visitors = self.app.areas['TAITEN'].visitors;
        self.update();
    }

    /**
     * 表示可能チップ数よりも要素が多い場合のみスクロールボタンを表示
     * @return {bool} - スクロールボタン有効フラグ
     */
    self.getScroll = function() {
        return self.displayChipNum < self.visitors.length;
    }

    /**
     * スクロール時の最終インデックスを取得
     * @return {number}
     */
    self.getLastIndex = function() {
        var ret = self.visitors.length - self.displayChipNum;
        if (self.visitors.length % self.horizontalchips != 0) {
            ret += (self.horizontalchips - (self.visitors.length % self.horizontalchips));
        }
        return ret;
    }

    /**
     * 表示対象チップの開始インデックスを取得
     * @return {Array.<Visitor>}
     */
    self.getDisplayChip = function() {
        // 表示するチップを抽出
        return self.visitors.slice(self.start, self.start + self.displayChipNum);
    }


    // プロパティ設定
    self.areaCd = opts.category
    self.title = opts.title                                 // タイトル
    self.backColor = opts.color                             // 色
    self.visitors = self.app.areas['TAITEN'].visitors

    // エリア内に表示するチップの数
    self.displayChipNum = 30;
    self.isScroll = self.getScroll();

    self.start = 0;
    self.lastIndex = self.getLastIndex();

    // 1回のスクロールで移動する量
    self.scrollAmount = 80;


    self.app.ev.on('UpdateArea', function(data) {
        refresh()
    });

    self.app.ev.on('UpdateAll', function(data) {
        refresh()
    })

    self.app.ev.on('GetClosedData', function(data) {
        refresh()
    })


    //------------------------
    // イベント
    //------------------------

    /**
     * scrollUp
     */
    self._scrollUp = function() {
        var cur = $('#L30305-visitor-scroll').scrollTop();
        $('#L30305-visitor-scroll').scrollTop(cur - self.scrollAmount);
    }

    /**
     * scrollDown
     */
    self._scrollDown = function() {
        var cur = $('#L30305-visitor-scroll').scrollTop();
        $('#L30305-visitor-scroll').scrollTop(cur + self.scrollAmount);
    }


    /**
     * 上スクロールボタンクリック
     */
    self._onClickUp = function(e) {
        e.preventUpdate = true;
        self._scrollUp();
    }

    /**
     * 下スクロールボタンクリック
     */
    self._onClickDown = function(e) {
        e.preventUpdate = true;
        self._scrollDown();
    };
    </script>
</taiten-list>
