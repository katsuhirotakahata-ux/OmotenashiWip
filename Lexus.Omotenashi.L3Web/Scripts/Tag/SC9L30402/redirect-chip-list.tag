<redirect-chip-list>
    <style>
    :scope {
        height: 100%;
        display: flex;
        flex-direction: column;
    }
    .L30402-redirect-chip-list {
        height: 100%;
        overflow: hidden; 
    }

    .L30402-redirect-chip-list-scroll {
        flex: 1 0 auto;
        flex-direction: column;
        height: 100%;
        overflow-y: scroll;
        width: 392px;
    }
    </style>

    <!-- 上スクロール -->
    <div class="L30402-scroll-btn-parent">
        <div class="L30402-scroll-btn" show="{cars.length > max}"></div>
    </div>
    <div class="L30402-redirect-chip-list">
        <div class="L30402-redirect-chip-list-scroll">
            <redirect-chip each="{car in cars}" carid="{car.carId}"></redirect-chip>
        </div>
    </div>
    <!-- 下スクロール -->
    <div class="L30402-scroll-btn-parent">
        <div class="L30402-scroll-btn" show="{cars.length > max}"></div>
    </div>

    <script>
      var self = this;
      self.app = riot.mixin('App');
      self.max = 8;
      self.cars = [];

      self.refresh = function() {
          self.cars = self.app.redirects;
          self.cars.sort(function (a, b) {
            var aDate = Date.parse(a.date + ' ' + a.time);
            var bDate = Date.parse(b.date + ' ' + b.time);
            return aDate - bDate;
          });
      }

      self.app.ev.on('UpdateRedirectList', function(arg) {
          self.refresh();
          self.update();
      });

      self.refresh();
      self.update();
    </script>
</redirect-chip-list>
