<area-chip-list>
    <style>
    :scope {
        height: 100%;
        position: relative;
    }
    </style>

    <chip-list width="{width}">
        <yield to="title">
            駐車エリア
        </yield>
        <yield to="chip">
            <area-chip each="{cd in parent.areas}" area="{cd}"></area-chip>
        </yield>
    </chip-list>

    <script>
    var self = this;
    self.app = riot.mixin('App');
    self.width = parseInt(opts.width);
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

    self.one('mount', function() {
        self.isComplete = true;
    });

    /**
     * 駐車エリア一覧更新
     */
    self.app.ev.on('UpdateAreaList', function(arg) {
        self.isComplete = true;
        self.update();
    });
    </script>
</area-chip-list>
