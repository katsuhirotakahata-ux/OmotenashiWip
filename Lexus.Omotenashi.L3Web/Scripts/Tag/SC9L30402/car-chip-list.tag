<car-chip-list>
    <style>
    :scope {
        height: 100%;
    }
    </style>

    <chip-list area="{area}" width="{width}">
        <yield to="title">
            {parent.areaName}
        </yield>
        <yield to="chip">
            <car-chip each="{car in parent.cars}" carid="{car.carId}" width="196px" height="auto" />
        </yield>
    </chip-list>

    <script>
    var self = this;
    self.app = riot.mixin('App');
    self.area = opts.area;
    self.width = opts.width;
    self.areaName = self.app.areas[self.area].areaName;
    if (opts.fix == 'true')
        self.fix = true;
    else if (opts.fix == 'false')
        self.fix = false;
    else
        self.fix = false;

    self.cars = self.app.areas[self.area].carList;

    /**
     * ドロップ処理
     */
    self.app.ev.on('onListDrop', function(e) {
        var str = e.dataTransfer.getData('text');
        var data = JSON.parse(str);
        if (self.area != data.fromAreaCd) {
            data.toAreaCd = self.area;
            self.app.ev.trigger('SelectAction', data);
        }
    });

    /**
     * リスト更新イベントハンドラ
     */
    self.app.ev.on('UpdateCarList', function(arg) {
        if (!self.fix) {
            self.area = arg;
            self.areaName = self.app.areas[self.area].areaName;
            self.cars = self.app.areas[self.area].carList;
            self.update();
        }
    });
    </script>
</car-chip-list>
