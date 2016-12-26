<redirect-chip-list>
    <style>
    :scope {
    }
    .L30402-redirect-chip-list {
        overflow: hidden; 
    }

    .L30402-redirect-chip-list-scroll {
        overflow-y: scroll
        width: 392px;
    }
    </style>

    <div class="L30402-redirect-chip-list">
        <div class="L30402-redirect-chip-list-scroll">
            <redirect-chip each="{carId in cars}" carid="{carId}"></redirect-chip>
        </div>
    </div>

    <script>
      var self = this;
      self.app = riot.mixin('App');

      self.cars = self.app.redirects;
      self.cars.sort(function (a, b) {
        var aCar = self.app.cars[a];
        var bCar = self.app.cars[b];

        var aDate = Date.parse(aCar.date + ' ' + aCar.time);
        var bDate = Date.parse(bCar.date + ' ' + bCar.time);
        return aDate - bDate;
      });
    </script>
</redirect-chip-list>
