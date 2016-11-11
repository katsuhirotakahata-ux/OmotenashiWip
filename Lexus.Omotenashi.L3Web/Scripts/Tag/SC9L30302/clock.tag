<clock>
    <!-- 時計 -->
    <style scoped>
     :scope {
         display: block;
     }
     .L30302-clock {
         background-color: black;
         border-top-left-radius: 5px;
         border-top-right-radius: 5px;
         margin-top: 5px;
         margin-left: 5px;
         margin-right: 5px;
         margin-bottom: 0;
         text-align: center;
     }
     .L30302-ampm {
         color: white;
         display: inline;
         font-size: 28px;
         vertical-align: bottom;
     }
     .L30302-time {
         color: white;
         display: inline;
         font-size: 36px;
         vertical-align: center;
     }
    </style>

    <div class="L30302-block L30302-clock">
        <span class="L30302-ampm">{ampm}</span> <span class="L30302-time">{time}</span>
    </div>

    <script>
     var self = this
     var app = riot.mixin('App')

     self.ampm = "AM"
     self.time = "00:00"

     var updateTime = function() {
         var date = L3Common.getDispTime()
         var hour = date.getHours()
         var min = date.getMinutes()
         if (hour >= 12) {
             self.ampm = "PM"
             hour -= 12
         }
         else {
             self.ampm = "AM"
         }

         self.time = L3Common.formatNumber(hour, 2) + ":" + L3Common.formatNumber(min, 2)
         self.update()
     }

     setInterval(updateTime, 100)
    </script>
</clock>
