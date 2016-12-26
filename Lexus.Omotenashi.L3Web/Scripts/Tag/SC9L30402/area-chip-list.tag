<area-chip-list>
    <style>
    :scope {
        height: 100%;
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

    <div class="L30402-area-list">
        <div class="L30402-area-list-scroll">
            <area-chip each="{cd in areas}" area="{cd}"></area-chip>
        </div>
    </div>

    <script>
    var self = this;
    self.app = riot.mixin('App');

    self.areas = [];
    for (var key in self.app.areas) {
        self.areas.push(key);
    }
    self.areas.sort(function(a, b) {
        return self.app.areas[a].order - self.app.areas[b].order;
    });
    </script>
</area-chip-list>
