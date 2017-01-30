<outside-button>
    <!-- 退店ボタン -->
    <style>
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
    border-style: solid;
    border-width: 1px;
    border-color: rgb(0, 59, 79);
         border-radius: 5px;
    background-image: -moz-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
    background-image: -webkit-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
    background-image: -ms-linear-gradient( 90deg, rgba(255,255,255,0) 0%, rgb(255,255,255) 100%);
    background-image: -moz-linear-gradient( 90deg, rgb(77,126,192) 0%, rgb(0,88,169) 11%, rgb(0,103,181) 36%, rgb(64,131,197) 91%);
    background-image: -webkit-linear-gradient( 90deg, rgb(77,126,192) 0%, rgb(0,88,169) 11%, rgb(0,103,181) 36%, rgb(64,131,197) 91%);
    background-image: -ms-linear-gradient( 90deg, rgb(77,126,192) 0%, rgb(0,88,169) 11%, rgb(0,103,181) 36%, rgb(64,131,197) 91%);
         box-sizing: border-box;
         color: white;
         display: block;
         font-size: 24px;
         margin: 0;
         position: relative;
         text-align: center;
         cursor:pointer;
     }
     .L30302-btn-label {
         display: block;
         float: none;
         margin: 5px;
         position: absolute;
         text-align: left;
    bottom:13%;
    left:37%;
    width:30%;
    top:75%;
     }
     .L30302-btn-icon {
         float: none;
    height: 60%;
         margin: 10% auto 10% auto;
         width: auto;
     }
    </style>

    <div class="L30302-outside" ondrop="{_onDrop}" ondragenter="{_onDragEnter}"
         ondragover="{_onDragEnter}">
        <div class="L3-Size-Max L3-Drop-Shadow L30302-outside-btn" onclick="{_onClick}">
      <div class="L30302-btn-label">退<span style="margin-right:30%;"/>店</div>
      <img class="L30302-btn-icon" src="image/SC9L30302/Taiten.png"></img>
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
         L3Common.openDialog("確認","車も納車？",
                            function () {
                                // 退店
                                data.nousya = true;
                                self.app.ev.trigger('RegistOutside', data)
                            },
                            function () {
                                // 退店
                                self.app.ev.trigger('RegistOutside', data)
                            });
     }
     
    </script>
</outside-button>
