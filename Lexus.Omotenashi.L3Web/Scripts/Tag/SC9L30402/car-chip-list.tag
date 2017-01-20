<car-chip-list>
    <style>
    :scope {
        height: 100%;
    }
    </style>

    <chip-list area="{area}" width="{width}"
        ondrop="{onDrop}" ondragenter="{onDrag}" ondragover="{onDrag}"
        ondragleave="{onDrag}">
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

    var comp = function(a, b) {
        var aDate = new Date(9999, 12, 31);
        if (!L3Common.isNullOrEmpty(a.returnDate))
            aDate = L3Common.toDateFromCSStr(a.returnDate);

        var bDate = new Date(9999, 12, 31);
        if (!L3Common.isNullOrEmpty(b.returnDate))
            bDate = L3Common.toDateFromCSStr(b.returnDate);

        return aDate.getTime() - bDate.getTime();
    };
    self.cars = self.app.areas[self.area].carList.sort(comp);

    /**
     * ドラッグイベントハンドラ
     */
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
        if (!self.fix) {
            self.area = arg;
            self.areaName = self.app.areas[self.area].areaName;
            self.cars = self.app.areas[self.area].carList;
            self.update();
        }
    });

    self.on('unmount', function(e) {
        self.app.ev.off('onListDrop');
        self.app.ev.off('UpdateCarList');
    });
    </script>
</car-chip-list>
