<outside-button>
    <!-- 退店ボタン -->
    <style scoped>
     :scope {
         display: block;
     }
     .L30302-outside {
         display: block;
         margin: 10px 8px 10px 10px;
         height: 240px;
         width: auto;
     }
     .L30302-outside-btn {
         background: linear-gradient(top, green, darkgreen);
         background: -ms-linear-gradient(top, green, darkgreen);
         background: -webkit-linear-gradient(top, green, darkgreen);
         border: 0;
         border-radius: 5px;
         box-sizing: border-box;
         color: white;
         display: block;
         font-size: 24px;
         margin: 0;
         position: relative;
         text-align: center;
     }
     .L30302-btn-label {
         display: block;
         float: none;
         margin: 5px;
         position: absolute;
         text-align: left;
     }
     .L30302-btn-icon {
         float: none;
         height: 80%;
         margin: 10% auto 10% auto;
         width: auto;
     }
    </style>

    <div class="L30302-outside" ondrop="{_onDrop}" ondragenter="{_onDragEnter}"
         ondragover="{_onDragEnter}">
        <div class="L3-Size-Max L3-Drop-Shadow L30302-outside-btn" onclick="{_onClick}">
            <div class="L30302-btn-label">退店</div>
            <img class="L30302-btn-icon" src="image/CustomerIcon1.png"></img>
        </div>
    </div>

    <script>
     var self = this
     self.app = riot.mixin('App')

     self._onClick = function(e) {
         e.preventUpdate = true;
         
         // 退店客リスト画面に遷移
         self.app.ev.trigger('SC9L30305');
     }

     self._onDragEnter = function(e) {
         e.preventUpdate = true;
         
         if (e.dataTransfer.effectAllowed == 'move')
             e.preventDefault()
         else
             return true
     }

     self._onDrop = function(e) {
         e.preventUpdate = true;
         
         var text = e.dataTransfer.getData('text')
         var data = JSON.parse(text)
         self.app.ev.trigger('RegistOutside', data)
     }

     self.update()
    </script>
</outside-button>
