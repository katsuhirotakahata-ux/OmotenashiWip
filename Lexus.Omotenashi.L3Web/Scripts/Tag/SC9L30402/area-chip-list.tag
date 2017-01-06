<area-chip-list>
    <style>
    :scope {
        height: 100%;
        display: flex;
        flex-direction: column;
    }
    .L30402-area-list {
        height: 100%;
        overflow: hidden;
    }
    .L30402-area-list-scroll {
        flex: 1 0 auto;
        flex-direction: column;
        height: 100%;
        overflow-y: scroll;
        width: 392px;
    }
    </style>

    <!-- 上スクロール -->
    <div class="L30402-scroll-btn-parent">
        <div class="L30402-scroll-btn" show="{areas.length > max}"></div>
    </div>
    <div class="L30402-area-list">
        <div class="L30402-area-list-scroll">
            <area-chip each="{cd in areas}" area="{cd}"></area-chip>
        </div>
    </div>
    <!-- 下スクロール -->
    <div class="L30402-scroll-btn-parent">
        <div class="L30402-scroll-btn" show="{areas.length > max}"></div>
    </div>

    <script>
    var self = this;
    self.app = riot.mixin('App');
    self.max = 11;

    // 表示用リストを生成
    self.areas = [];
    for (var key in self.app.areas) {
        self.areas.push(key);
    }
    // 表示順でソート
    self.areas = self.areas.sort(function(a, b) {
        return self.app.areas[a].order - self.app.areas[b].order;
    });

    self.app.ev.on('UpdateAreaList', function(arg) {
        self.update();
    });
    </script>
</area-chip-list>
