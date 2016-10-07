$.ajaxSetup({
    cache: false, // こいつを追加
});

// 操作中フラグ
var isOperation = false;

// カウンター解除用変数
var counterInterval = null;
var csvLoadIntervalTime = 5000;

// 来店者リスト
var visitList = [ ];
var delList = ['a', 'b'];


$(function(){
    // 初期表示処理
    init();
    
    // 削除ボタン押下
    $('.visitScroll').on('click', '#delBtn', function(e){
        isOperation = true;
        target = $(this).parents(".VisitChip").get(0);
		$("#divLoadingIcon").show();
        setTimeout(function(){
                $(target).remove();
		        $("#divLoadingIcon").hide();
                isOperation = false;
            }
        , 300);
    });

    // 削除含むボタン
    $("#including-delete-btn").on('click', function(){
        $("#divLoadingIcon").show();
        setTimeout(function(){
            if($(':hidden[name="including-delete-btn-flg"]').val() == '0'){
                $(':hidden[name="including-delete-btn-flg"]').val('1');
                $("#including-delete-btn").addClass("including-btn-on");
            } 
            else {
                $(':hidden[name="including-delete-btn-flg"]').val('0');
                $("#including-delete-btn").removeClass("including-btn-on");
            }
            setChipShow();
            $("#divLoadingIcon").hide();
        }, 300);
    });

    // 前日ボタンhover
    $("div.before-day-btn").hover(
        function(){
            $(this).css("cursor","pointer");
        },
        function(){
            $(this).css("cursor","default");
        }
	);

    // 前日ボタン押下
    $(".before-day-btn").on('click', function () {
        $("#divLoadingIcon").show();
        $("#dateFlg").val("-1");
        $("form").submit();
        //setTimeout(function(){
        //      $(".today-area").text("2016年07月06日(水)");
        //      $(':hidden[name="selected-date"]').val("20160706");
        //      $("#btn-next").removeClass("btn-next-not-active");
        //      $("#btn-next").addClass("btn-next-active");
        //      $("#btn-before").removeClass("btn-before-active");
        //      $("#btn-before").addClass("btn-before-not-active");
        //      setChipShow();
        //      $("#divLoadingIcon").hide();
        //}, 300);
    });

    // 翌日ボタンhover
    $("div.next-day-btn").hover(
        function () {
            $(this).css("cursor", "pointer");
        },
        function () {
            $(this).css("cursor", "default");
        }
	);

    // 翌日ボタン
    $(".next-day-btn").on('click', function () {
        if ($(this).children("#btn-next").hasClass("btn-next-active")) {
            $("#divLoadingIcon").show();
            $("#dateFlg").val("1");
            $("form").submit();
        }
        //setTimeout(function(){
        //      $(".today-area").text("2016年07月07日(木)");
        //      $(':hidden[name="selected-date"]').val("20160707");
        //      $("#btn-before").removeClass("btn-before-not-active");
        //      $("#btn-before").addClass("btn-before-active");
        //      $("#btn-next").removeClass("btn-next-active")
        //      $("#btn-next").addClass("btn-next-not-active")
        //      setChipShow();
        //      $("#divLoadingIcon").hide();
        //}, 300);
    });

    // 戻るボタン
    $("#btnRet").hover(
        function () {
            $(this).css("cursor", "pointer");
        },
        function () {
            $(this).css("cursor", "default");
        }
	);

    // 時間タブ
    $(".time-tab").on('click', function(){
        // チップが1件もない場合、タブを切り替えない
        if(!$(this).hasClass("time-tab-on")) {
          return;
        }
        var selTime = $(this).text().substr(0,2);
        var selObj = $(this);
        
        $("#divLoadingIcon").show();
        setTimeout(function(){
            $(':hidden[name="selected-time"]').val(selTime);
            $(".time-tab").removeClass("time-tab-selected");
            selObj.addClass("time-tab-selected");
            setChipShow();
            $("#divLoadingIcon").hide();
        }, 300);
    });
    
    
    //// 鍵タグ発行ボタン押下
    //$('.visitScroll').on('click', '#keyTagBtn', function(e){
    //    $("#divLoadingIcon").show();
    //    setTimeout(function(){
    //        dispPopUp("00");
    //        $('#InformationPop').on('load',function(){
    //            document.getElementById('InformationPop').contentWindow.setMessage("顧客タグを印刷しました。");
    //        });
    //        $("#divLoadingIcon").hide();
    //    }, 300);
    //});

    //// 顧客タグ発行ボタン押下
    //$('.visitScroll').on('click', '#cstTagBtn', function(e){
    //    $("#divLoadingIcon").show();
    //    setTimeout(function(){
    //        dispPopUp("00");
    //        $('#InformationPop').on('load',function(){
    //            document.getElementById('InformationPop').contentWindow.setMessage("鍵タグを印刷しました。");
    //        });
    //        $("#divLoadingIcon").hide();
    //    }, 300);
    //});
});

// 初期表示処理
function init(){
    // CSV読み込み
    //LoadJson();
    var date = new Date();
    var year = date.getFullYear().toString();
    var month = (date.getMonth() + 1).toString();
    if (month.length == 1) {
        month = "0" + month;
    }
    var day = date.getDate().toString();
    if (day.length == 1) {
        day = "0" + day;
    }
    var formatDate = year + month + day;
    if (formatDate == $("#selectedDate").val()) {
        $("#btn-next").removeClass("btn-next-active")
        $("#btn-next").addClass("btn-next-not-active")
    } else {
        $("#btn-next").removeClass("btn-next-not-active");
        $("#btn-next").addClass("btn-next-active");
    }

    
    // チップの表示非表示の設定
    //setChipShow();
}

// Json読み込み処理
function LoadJson(){
    $.each(chipData, function(i, data){
        var key =  data.REG_CHI + ' ' + data.REG_BUN + ' ' + data.REG_HAN + ' ' + data.REG_SHI;
        var index = $.inArray(key, visitList);
        
        if(index == -1){
            newChipFlg = true;
            visitList.push(key);
            
            var chipHtml = "";
            chipHtml +=  '<div class="VisitChip">'
            chipHtml +=  '    <input type="hidden" name="delete-flg" value="' + data.DEL_FLG + '">'
            chipHtml +=  '    <input type="hidden" name="visit-date" value="' + data.VIS_DATE + '">'
            if(data.DEL_FLG == "0"){
                chipHtml +=  '    <div class="VisitChipInner">'
            } else {
                chipHtml +=  '    <div class="VisitChipInnerDeleted">'
            }
            chipHtml +=  '        <div class="visitChipLeft"> '
            chipHtml +=  '            <div class="cstface">'
            chipHtml +=  '                <img src="../Image/SC3AX0008/Face001.png" style="width: 130px; height: 130px;">'
            chipHtml +=  '            </div>'
            chipHtml +=  '            <div class="cstinfo">'
            chipHtml +=  '                <div class="visit_time">' + data.VIS_TIM + ' (' +  data.VIS_ITI + ')</div>'
            chipHtml +=  '                <div class="cst_regnum">'
            chipHtml +=  '                    <div class="cst_regnum_left">' + data.REG_CHI + ' ' + data.REG_BUN + ' ' + data.REG_HAN + '</div>'
            chipHtml +=  '                    <div class="cst_regnum_right">' + data.REG_SHI + '</div> '
            chipHtml +=  '                </div>'
            chipHtml +=  '                <div class="cst_vclinfo">'
            chipHtml +=  '                    <div class="cst_vclname">' + data.VCL_NAM + '</div>'
            if(data.VCL_CNM === "-"){
                chipHtml +=  '                   <div class="cst_vclcolor"></div>'
            } else {
                chipHtml +=  '                   <div class="cst_vclcolor">' + data.VCL_CNM + '(' + data.VCL_CCD + ')</div>'
            }
            chipHtml +=  '                </div>'
            chipHtml +=  '                <div class="cst_cmmpname">' + data.CST_KAN + '</div>'
            if(data.CST_NAM === "-"){
                chipHtml +=  '               <div class="cst_name">新規お客様</div>'
            } else {
                chipHtml +=  '               <div class="cst_name">' + data.CST_NAM + ' 様</div>'
            }
            chipHtml +=  '            </div>'
            chipHtml +=  '            <div class="rcvinfo">'
            chipHtml +=  '                <div class="rcv_order">'
            chipHtml +=  '                    <div class="rcv_left">ご予約内容</div>'
            chipHtml +=  '                    <div class="rcv_right">' + data.RCV_IF1 + '<br />' + data.RCV_IF2 + '</div>'
            chipHtml +=  '                </div>'
            chipHtml +=  '                <div class="rcv_time">'
            chipHtml +=  '                    <div class="rcv_left">ご予約時間</div>'
            chipHtml +=  '                    <div class="rcv_right">' + data.RCV_TIM + '</div>'
            chipHtml +=  '                </div>'
            chipHtml +=  '                <div class="rcv_pic">'
            chipHtml +=  '                    <div class="rcv_left">担当SC</div>'
            chipHtml +=  '                    <div class="rcv_right">' + data.PIC_BRN + '<br />' + data.PIC_NAM + '</div>'
            chipHtml +=  '                </div>'
            chipHtml +=  '            </div>'
            chipHtml +=  '            <div class="iconArea">'
            chipHtml +=  '                <div class="icon">e</div>'
            chipHtml +=  '                <div class="icon">V</div>'
            chipHtml +=  '                <div class="icon">!</div>'
            chipHtml +=  '            </div>'
            chipHtml +=  '        </div>'
            chipHtml +=  '        <div class="visitChipRight">'
            chipHtml +=  '          <table class="visitinfo">'
            chipHtml +=  '            <tr>'
            chipHtml +=  '              <td>'
            chipHtml +=  '               <div>来店時間</div>'
            chipHtml +=  '               <div class="boxarea">' + data.RECEPTION_TIME + '</div>'
            chipHtml +=  '              </td>'
            chipHtml +=  '            </tr>'
            chipHtml +=  '            <tr>'
            chipHtml +=  '              <td>'
            chipHtml +=  '               <div>受付者</div>'
            chipHtml +=  '               <div class="boxarea">' + data.RECEPTION_STAFF + '</div>'
            chipHtml +=  '              </td>'
            chipHtml +=  '            </tr>'
            chipHtml +=  '          </table>'
            chipHtml +=  '          <ul class="chipBtnArea">'
            
            if(data.DEL_FLG == "0"){
               chipHtml +=  '            <li>'
               chipHtml +=  '              <div id="keyTagBtn" class="chipBtn">'
               chipHtml +=  '                <div class="ChipBtnIcon BtnKeyTag"></div>'
               chipHtml +=  '              </div>'
               chipHtml +=  '            </li>'
               chipHtml +=  '            <li>'
               chipHtml +=  '              <div id="cstTagBtn" class="chipBtn">'
               chipHtml +=  '                <div class="ChipBtnIcon BtnCstTag"></div>'
               chipHtml +=  '              </div>'
               chipHtml +=  '            </li>'
            } else {
               chipHtml +=  '            <li>'
               chipHtml +=  '              <div id="delBtn" class="chipBtn">'
               chipHtml +=  '                <div class="ChipBtnIcon BtnDel"></div>'
               chipHtml +=  '              </div>'
               chipHtml +=  '            </li>'
            }
            chipHtml +=  '          </ul>'
            chipHtml +=  '        </div>'
            chipHtml +=  '    </div>'
            chipHtml +=  '</div>'

            $(".visitScroll").append(chipHtml);
        }
    });
}
    
// チップの表示非表示の設定
function setChipShow(){
    
  // すべてのチップをShowにする
  $(".VisitChip").show();
  
  // すべてのタブを無効にする
  $(".time-tab").removeClass("time-tab-on");
  
  var selectedDate = $(':hidden[name="selected-date"]').val();
  var selectedTime = $(':hidden[name="selected-time"]').val();
  
  // タブ制御のための配列
  var tabArray = [];
  
  $(".VisitChip").each(function(i, data){
    
    // 来店時間
    var visitHour = $(data).find(".visit_time").text().substr(0,2);
    
    // 時間タブを活性にするかどうか
    var isTabEnabled = true;
    
    // 日付によって表示非表示を切り替える
    if(selectedDate != $(data).find(':hidden[name="visit-date"]').val()){
      $(data).hide();
      isTabEnabled = false;
    }
    
    // 時間によって表示非表示を切り替える
    if(selectedTime != visitHour){
      $(data).hide();
    }
    
    // 削除含むがOFFの場合、削除フラグによって表示非表示を切り替える
    if($(':hidden[name="including-delete-btn-flg"]').val() == '0') {
      if($(data).find(':hidden[name="delete-flg"]').val() != '0') {
        $(data).hide();
        isTabEnabled = false;
      }
    }
    
    //時間タブ制御のための処理
    if(isTabEnabled && $.inArray(visitHour, tabArray) == -1) {
      tabArray.push(visitHour);
    }
  });
  
  //時間タブの活性非活性を設定
  $(".time-tab").each(function(i, data){
    if($.inArray($(data).text().substr(0,2), tabArray) != -1) {
      $(data).addClass("time-tab-on");
    }
  });
}
    
// 各種PopUp表示処理
function dispPopUp(type){
    var html = "";
    $('#overlay').show();
    switch (type){
        case "00":
            // Information
            html = '<iframe id="InformationPop" src="../View/InformationPop.html" class="header" width="1000" height="580" scrolling="no" marginwidth="0" marginheight="0" frameborder="0"></iframe>';
            break;
        default:
            break;
    }
    $("body").append(html);
}

// 各種PopUp非表示処理
function closePopUp(type, isHideOverlay){
    if(isHideOverlay){
        $('#overlay').hide();
    }
    switch (type){
        case "00":
            // Information
            $("#InformationPop").remove();
            break;
        default:
            break;
    }
}