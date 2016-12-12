<taiten-list>
  <!--退店客リストリスト -->
  <style>
    :scope {
        display: block;
    }
    .L30305-area {
        background-color: #676767;
        border-radius: 5px;
        float: left;
        height:100%;
        margin: 5px;
        width: 100%;
        overflow-y: hidden;
        position:relative;
    }

    .L30305-title-area {
        border-radius: 5px;
        color: white;
        float: none;
        font-size: 24px;
        padding: 12px;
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
        width:310px;
        margin:5px;
    }

    /* スクロールボタン */
    .L30305-scroll-up,
    .L30305-scroll-down
    {
        color: white;
        display: inline-block;
        float: none;
        padding: 0;
        height: 24px;
        text-align: center;
        width: 100%;
    }

    .L30305-scroll-down
    {
        position: absolute;
        bottom: 0;
        left:0;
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
         disable="{!isScroll || start == 0}"
         onclick="{_onClickUp}">
      <img class="L30305-scroll-image L30305-scroll-image-up" if="{isScroll}" src="/image/UpArrow1.png"></img>
    </div>

    <div class="L30305-visitor-parent">
      <div id="L30305-visitor-scroll" class="L30305-visitor-scroll">
        <div class="L30305-visitor" each="{visitors}">
          <div class="L30305-parentvisitor">
            <chip rttId="{id}" chipno="{chipNo}" areaCd="TAITEN"></chip>
          </div>
        </div>
      </div>
    </div>

    <!--下スクロール-->
    <div class="L30305-scroll-down"
         disable="{!isScroll || start >= lastIndex}"
         onclick="{_onClickDown}">
      <img class="L30305-scroll-image L30305-scroll-image-down" if="{isScroll}" src="/image/UpArrow1.png"></img>

    <!--下スクロール-->
    <div class="L30305-scroll-down"
         disable="{!isScroll || start >= lastIndex}"
         onclick="{_onClickDown}">
      <img class="L30305-scroll-image L30305-scroll-image-down" if="{isScroll}" src="/image/UpArrow1.png"></img>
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
        self.count = self.app.areas['TAITEN'].visitors.length;
        self.chips = self.getDisplayChip();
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
        * @return {Array.<Visitor>
      }
      */
      self.getDisplayChip = function() {
          // 表示するチップを抽出
          return self.visitors.slice(self.start, self.start + self.displayChipNum);
      }



      // プロパティ設定
      self.areaCd = opts.category
      self.title = opts.title                                 // タイトル
      self.backColor = opts.color                             // 色
      //self.areas = self.app.areas
      self.visitors = self.app.areas['TAITEN'].visitors

      // エリア内に表示するチップの数
      self.displayChipNum = 30;
      self.isScroll = self.getScroll();

      self.start = 0;
      self.lastIndex = self.getLastIndex();
      self.chips = self.getDisplayChip();

      // 1回のスクロールで移動する量
      self.scrollAmount = 5;


      self.app.ev.on('UpdateArea', function(data) {
          refresh()
      })

      self.app.ev.on('UpdateAll', function(data) {
          refresh()
      })

      self.app.ev.on('GetClosedData', function(data) {
          refresh()
      })


      //------------------------
      // イベント
      //------------------------

      self._ondrop = function(e) {
          if (e.stopPropagation) {
              e.stopPropagation()
          }
          // IEだと"text/plain"を指定すると例外が発生する
          //var data = e.dataTransfer.getData("text/plain");
          var key = JSON.parse(e.dataTransfer.getData('text'))
          var arg = {
              id: key.rttId,
              prev: key.areaCd,
              next: self.areaCd
          }
          app.ev.trigger('MoveVisitor', arg)
      }

      self._ondragenter = function(e) {
          if (e.dataTransfer.effectAllowed == 'move') {
              e.preventDefault()
          } else {
              return true
          }
      }


      /**
      * ドラッグ領域から外れた
      */
      self._onDragLeave = function(e) {
          e.preventDefault();
      }

      /**
      * scrollUp
      */
      self._scrollUp = function() {
          var cur = $('#L30305-visitor-scroll').scrollTop();
          $('#L30305-visitor-scroll').scrollTop(cur - 80);
          /*
          self.start -= self.scrollAmount;
          if (self.start < 0)
               self.start = 0;
          self.chips = self.getDisplayChip();
          */
          self.update();
      }

      /**
       * scrollDown
       */
      self._scrollDown = function() {
          var cur = $('#L30305-visitor-scroll').scrollTop();
          $('#L30305-visitor-scroll').scrollTop(cur + 80);
          /*
          self.start += self.scrollAmount;
          if (self.start > self.lastIndex)
              self.start = self.lastIndex;
          self.chips = self.getDisplayChip();
          */
          self.update();
      }


      /**
       * 上スクロールボタンクリック
       */
      self._onClickUp = function(e) {
          self._scrollUp();
      }

      /**
      * 下スクロールボタンクリック
      */
      self._onClickDown = function(e) {
          self._scrollDown();
      };

      /**
      * マウスホイールイベント
      */
      self._onWheel = function(e) {
          if (e.deltaY > 0) {
              self._scrollDown();
          }
          else if (e.deltaY < 0) {
              self._scrollUp();
          }
      };
  </script>
</taiten-list>
