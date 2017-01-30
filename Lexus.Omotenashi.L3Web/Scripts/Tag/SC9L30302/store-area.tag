<store-area>
    <!-- 店内エリア -->
    <style>
     :scope {
         box-sizing: border-box;
         display: block;
     }
     .L30302-table {
         box-sizing: border-box;
         height: 100%;
         margin: 0;
         padding: 0;
         table-layout: fixed;
     }
     .L30302-tbody {
         margin: 0;
         height: 100%;
         padding: 0;
         width: 100%;
     }
     .L30302-tr {
         height: 100%;
         margin: 0;
         padding: 0;
     }
     .L30302-td {
         box-sizing: border-box;
         height: auto;
         margin: 0;
         padding: 0;
         vertical-align: top;
     }
     common-area {
         float: none;
         height: 100%;
         vertical-align: top;
         width: 100%;
     }
    </style>

    <div style="display: flex; flex-direction: row;">
        <table class="L30302-table" style="width: {width}px; height: {leftHeight * 2}px;">
            <tbody class="L30302-tbody">
                <!-- 来店 -->
                <tr class="L30302-tr" style="height: {leftHeight}px;">
                    <td class="L30302-td">
                        <common-area category="02" tarea="{recept.areaCd}" style="height: {leftHeight}px;">
                        </common-area>
                    </td>
                </tr>
                <!-- 外出中 -->
                <tr class="L30302-tr" style="height: {leftHeight}px;">
                    <td class="L30302-td">
                        <common-area category="03" tarea="{outgoing.areaCd}" style="height: {leftHeight}px;">
                        </common-area>
                    </td>
                </tr>
            </tbody>
        </table>
        <table class="L30302-table" style="width: 1280px; height: {height * 3}px;">
            <tbody class="L30302-tbody">
                <tr class="L30302-tr" style="height: {height}px;">
                    <td class="L30302-td" each="{item in first}" rowSpan="{item.rowSpan}" colSpan="{item.columnSpan}">
                        <common-area category="01" tarea="{item.areaCd}"
                                     style="width: {parent.width * item.columnSpan}px; height: {item.maxHeight}px;">
                        </common-area>
                    </td>
                </tr>
                <tr class="L30302-tr" style="height: {height}px;">
                    <td class="L30302-td" each="{item in second}" rowSpan="{item.rowSpan}" colSpan="{item.columnSpan}">
                        <common-area category="01" tarea="{item.areaCd}"
                                     style="width: {parent.width * item.columnSpan}px; height: {item.maxHeight}px;">
                        </common-area>
                    </td>
                </tr>
                <tr class="L30302-tr" style="height: {height}px;">
                    <td class="L30302-td" each="{item in third}" rowSpan="{item.rowSpan}" colSpan="{item.columnSpan}">
                        <common-area category="01" tarea="{item.areaCd}"
                                     style="width: {parent.width * item.columnSpan}px; height: {item.maxHeight}px;">
                        </common-area>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>

    <script>
     var self = this;
     self.app = riot.mixin('App');
     self.width = 320;
     self.height = 335.5;
     self.leftHeight = 501;

     self.setData = function() {
         self.recept = {};      // 来店
         self.outgoing = {};    // 外出中
         self.first = [];
         self.second = [];
         self.third = [];
         for (var key in self.app.areas) {
             var area = self.app.areas[key];
             if (area.category == '02') {
                 area.maxHeight = 0;
                 self.recept = area;
                 self.recept.columnSpan = 1;
             } else if (area.category == '03') {
                 area.maxHeight = 0;
                 self.outgoing = area;
                 self.outgoing.columnSpan = 1;
             } else {
                 area.maxHeight = self.height * area.rowSpan + (area.rowSpan - 2) * 5;
                 var j = area.dispAreaNo[0];
                 if (j < 4) {
                     self.first.push(area);
                 }
                 else if (j < 8){
                     self.second.push(area);
                 }
                 else {
                     self.third.push(area);
                 }
             }
         }
         var comp = function(a, b) {
             return a.dispAreaNo[0] - b.dispAreaNo[0];
         };
         self.first.sort(comp);
         self.second.sort(comp);
         self.third.sort(comp);
         self.storeCategory = opts.category;
     }

     self.on('unmount', function() {
         delete self.setData;
         delete self.recept;
         delete self.outgoing;
         delete self.first;
         delete self.second;
         delete self.third;
     });

     self.setData();
    </script>
</store-area>
