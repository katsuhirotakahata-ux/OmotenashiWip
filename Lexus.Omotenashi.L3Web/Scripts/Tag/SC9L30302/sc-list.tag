<sc-list>
    <!-- SCエリア -->
    <style scoped>
     :scope {
         display: flex;
         height: 752px
     }
     .L30302-sc-area {
         background-color: #b3b3b3;
         border-radius: 5px;
         box-shadow:0px 2px 6px 1px #0f0f0f;
         box-sizing: border-box;
         height: auto;
         margin: 8px 8px 0 10px;
         width: 100%;
     }
     .L30302-sc-title-area {
         background: linear-gradient(top, #012161, #2f5597, #213b69);
         background: -ms-linear-gradient(top, #012161, #2f5597, #213b69);
         background: -webkit-linear-gradient(top, #012161, #2f5597, #213b69);
         border-radius: 5px;
         box-shadow:0px 2px 6px 1px #0f0f0f;
         box-sizing: border-box;
         color: white;
         display: block;
         float: none;
         font-size: 20px;
         height: auto;
         padding: 8px;
         text-align: center;
         vertical-align: middle;
     }
     .L30302-sc-title-text {
        margin: 0;
     }
     .L30302-staffs {
         box-sizing: border-box;
         display: block;
         float: none;
         height: 100%;
         padding: 10px;
     }
    </style>

    <div class="L30302-sc-area" ondragenter="{_onDragEnter}" ondragover="{_onDragEnter}" ondrop="{_onDrop}">
        <div class="L30302-sc-title-area">
            <p class="L30302-sc-title-text">SC</p>
        </div>
        <div class="L30302-staffs">
            <sc-chip each="{staffs}" sc="{id}" name="{name}" category="{category}" detail="{detail}"></sc-chip>
        </div>
    </div>

    <script>
     var self = this;
     self.app = riot.mixin('App');

     self._onDragEnter = function(e) {
         if (e.dataTransfer.effectAllowed == 'move')
             e.preventDefault();
         else
             return true;
     }

     /**
      * ドロップイベント
      */
     self._onDrop = function(e) {
         if (e.dataTransfer.effectAllowed == 'move') {
             var text = e.dataTransfer.getData('text');
             var data = JSON.parse(text);
             self.app.ev.trigger('UnbindStaff', data);
         }
     };

     self.staffs = [];
     for (var s in self.app.staffs) {
         self.staffs.push(self.app.staffs[s]);
     }
     self.update();
    </script>
</sc-list>
