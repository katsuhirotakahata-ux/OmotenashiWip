<redirect-chip-list>
    <style>
    :scope {
        height: 100%;
    }
    </style>

    <chip-list width="{width}">
        <yield to="title">
            回送車
        </yield>
        <yield to="chip">
            <redirect-chip each="{car in parent.cars}" carid="{car.carId}" />
        </yield>
    </chip-list>

    <script>
    var self = this;
    self.app = riot.mixin('App');
    self.width = opts.width;
    self.cars = self.app.redirects;

    self.refresh = function() {
        self.cars = self.app.redirects;
        self.cars.sort(function (a, b) {
            var aDate = Date.parse(a.date + ' ' + a.time);
            var bDate = Date.parse(b.date + ' ' + b.time);
            return aDate - bDate;
        });

        self.update();
    }

    self.app.ev.on('UpdateRedirectList', function(arg) {
        self.refresh();
    });

    self.one('mount', function() {
        self.isComplete = true;
    });

    self.refresh();
    </script>
</redirect-chip-list>
