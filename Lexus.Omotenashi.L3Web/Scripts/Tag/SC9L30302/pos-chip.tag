<pos-chip>
    <!-- お客様位置チップ -->
    <style scoped>
     .L30302-pos-chip {
         align-items: center;
         background: -ms-linear-gradient(top, #000000, #303030, #000000);
         box-sizing: border-box;
         -moz-box-sizing: border-box;
         color: white;
         display: flex;
         flex-direction: row;
         height: auto;
         justify-content: flex-start;
         margin: 0 5px 0 5px;
         padding: 0 5px 0 5px;
     }
     .L30302-col {
         box-sizing: border-box;
         -moz-box-sizing: border-box;
         display: flex;
         float: left;
         font-size: 11px;
         margin: 0;
         padding: 0;
         width: 50%;
     }
    </style>

    <div class="L30302-shadow L30302-pos-chip">
        <span class="L30302-col">テーブルNO.：{tableNo}</span>
        <span class="L30302-col">SC：{scName}</span>
    </div>

    <script>
     var self = this;
     self.app = riot.mixin('App');

     // optsからデータを詰め替え
     self.tableNo = opts.no;
     self.scId = opts.sc;
     self.rttId = opts.rttid;

     // スタッフ名取得
     if (opts.sc in Object.keys(self.app.staffs)) {
         self.scName = self.app.staffs[opts.sc].name;
     }
     else {
         self.scName = '';
     }

     self.app.ev.on('UpdatePosChip', function(data) {
         if(data.rttId == self.rttId) {
             self.update();
         }
     })

     self.update();
    </script>
</pos-chip>
