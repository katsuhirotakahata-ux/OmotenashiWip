<car-chip-list>
    <style>
    :scope {
        display: flex;
        flex-direction: column;
        height: 100%;
    }

    .L30402-car-chip-list {
        overflow: hidden;
        height: 100%;
    }

    .L30402-car-chip-list-scroll {
        align-content: flex-start;
        display: flex;
        flex-direction: row;
        flex-wrap: wrap;
        height: 100%;
        overflow-y: scroll;
    }
    </style>

    <!-- タイトル -->
    <div class="L3-Drop-Shadow L30402-area-title">
        <span id="L30402-select-area-title">
            {(L3Common.isNullOrEmpty(areaName) || areaName == '') ? '------' : areaName}
        </span>
    </div>
    <div class="L30402-list-container">
        <div class="L30402-scroll-btn-parent">
            <div class="L30402-scroll-btn">
            </div>
        </div>
        <div class="L30402-car-chip-list" ondrop="{onDrop}" ondragenter="{onDrag}" ondragover="{onDrag}"
             ondragleave="{onDrag}" style="width: {width}px;">
            <div class="L30402-car-chip-list-scroll" style="width: {width + 17}px;">
                <car-chip each="{car in cars}" areacd="{parent.area}" carid="{car.carId}" width="196px" height="auto"></car-chip>
            </div>
        </div>
        <div class="L30402-scroll-btn-parent">
            <div class="L30402-scroll-btn">
            </div>
        </div>
    </div>

    <script>
        var self = this;
        self.app = riot.mixin('App');
        self.area = opts.area;
        self.width = parseInt(opts.width);
        self.height = opts.height;
        self.areaName = self.app.areas[self.area].areaName;

        self.cars = self.app.areas[self.area].carList;

        self.onDrag = function(e) {
            if (e.preventDefault) 
                e.preventDefault();
        };

        /**
         * ドロップ処理
         */
        self.onDrop = function(e) {
            var str = e.dataTransfer.getData('text');
            var data = JSON.parse(str);
            if (self.area != data.fromAreaCd) {
                data.toAreaCd = self.area;
                self.app.ev.trigger('SelectAction', data);
            }
        };

        /**
         * リスト更新イベントハンドラ
         */
        self.app.ev.on('UpdateCarList', function(arg) {
            self.update();
            self.area = opts.area;
            self.areaName = self.app.areas[self.area].areaName;
            self.cars = self.app.areas[self.area].carList;
            self.update();
        });
    </script>
</car-chip-list>
