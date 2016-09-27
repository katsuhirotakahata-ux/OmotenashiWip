$.ajaxSetup({
    cache: false, // こいつを追加
});

// 操作中フラグ
var isOperation = false;

var target;

// Push機能の有効/無効
var isPush = false;

// websocketオブジェクト
var websocket;

$(function(){
    // 初期表示処理
    //init();
    initResvChip();
    
    // Push関連初期化
    initPush();
    
    /////////////////////////////////////////////////////////////////////////
    // ログclick
    /////////////////////////////////////////////////////////////////////////
    // 非表示ボタン押下
    $('#exePush').on('click', function(e){
        if(isPush){
            isPush = false;
        } else {
            isPush = true;
        }
    });

    
    /////////////////////////////////////////////////////////////////////////
    // 管理ボタン操作イベント
    /////////////////////////////////////////////////////////////////////////
    
    // 通知履歴ボタン押下
    $('#btnNofHis').on('click', function(e){
        $("#divLoadingIcon").show();
        setTimeout(function(){
            location.href='../View/SC3AX0009.html';
        }, 300);
    });
    
    /////////////////////////////////////////////////////////////////////////
    // 疑似Push
    /////////////////////////////////////////////////////////////////////////
    $(window).keydown(function(e){
        
        if(isOperation){
            return;    
        }
        
        // 「A」押下時、予約ありチップ作成
        if(e.keyCode == 65){
            var data = new Object();
            var nowDate = new Date();
            data['VIS_TIM'] = ("00" + nowDate.getHours()).slice(-2) + ":" + ("00" + nowDate.getMinutes()).slice(-2);
            data['VIS_ITI'] = "桜通";
            data['REG_CHI'] = "名古屋";
            data['REG_BUN'] = "356";
            data['REG_HAN'] = "も";
            data['REG_SHI'] = "7790";
            data['VCL_NAM'] = "LX";
            data['VCL_CNM'] = "黒";
            data['VCL_CCD'] = "214";
            data['CST_NAM'] = "後藤 有吾";
            data['CST_KAN'] = "ｺﾞﾄｳ ﾕｳｺﾞ";
            data['RCV_IF1'] = "L点検";
            data['RCV_IF2'] = "LCMP 6ヵ月ｹｱ";
            data['RCV_TIM'] = ("00" + (nowDate.getHours() + 1)).slice(-2) + ":00";
            data['RCV_TYP'] = "2";
            data['PIC_NAM'] = "浅野 重蔵";
            data['PIC_BRN'] = "高岳";
            data['ECA_FLG'] = "1";
            data['VIP_FLG'] = "0";
            data['INF_FLG'] = "0";
            data['YYK_Flg'] = "1";
            
            $('#sound-file').get(0).play();
            AddChipPush(data);
            $(".ResvChip01").addClass('ResvChipComp')
        }
        
        // 「S」押下時、予約なしチップ作成
        if(e.keyCode == 83){
            var data = new Object();
            var nowDate = new Date();
            data['VIS_TIM'] = ("00" + nowDate.getHours()).slice(-2) + ":" + ("00" + nowDate.getMinutes()).slice(-2);
            data['VIS_ITI'] = "桜通";
            data['REG_CHI'] = "名古屋";
            data['REG_BUN'] = "303";
            data['REG_HAN'] = "け";
            data['REG_SHI'] = "3357";
            data['VCL_NAM'] = "LS";
            data['VCL_CNM'] = "赤";
            data['VCL_CCD'] = "3R1";
            data['CST_NAM'] = "豊田 太郎";
            data['CST_KAN'] = "ﾄﾖﾀﾞ ﾀﾛｳ";
            data['RCV_IF1'] = "-";
            data['RCV_IF2'] = "-";
            data['RCV_TIM'] = "-";
            data['RCV_TYP'] = "1";
            data['PIC_NAM'] = "安藤 和樹";
            data['PIC_BRN'] = "高岳";
            data['ECA_FLG'] = "0";
            data['VIP_FLG'] = "1";
            data['INF_FLG'] = "1";
            data['YYK_Flg'] = "0";
            
            $('#sound-file').get(0).play();
            AddChipPush(data);
        }
        
        // DS」押下時、新規お客様チップ作成
        if(e.keyCode == 68){
            var data = new Object();
            var nowDate = new Date();
            data['VIS_TIM'] = ("00" + nowDate.getHours()).slice(-2) + ":" + ("00" + nowDate.getMinutes()).slice(-2);
            data['VIS_ITI'] = "南口";
            data['REG_CHI'] = "岐阜";
            data['REG_BUN'] = "315";
            data['REG_HAN'] = "て";
            data['REG_SHI'] = "2834";
            data['VCL_NAM'] = "-";
            data['VCL_CNM'] = "-";
            data['VCL_CCD'] = "-";
            data['CST_NAM'] = "-";
            data['CST_KAN'] = "-";
            data['RCV_IF1'] = "-";
            data['RCV_IF2'] = "-";
            data['RCV_TIM'] = "-";
            data['RCV_TYP'] = "1";
            data['PIC_NAM'] = "-";
            data['PIC_BRN'] = "-";
            data['ECA_FLG'] = "0";
            data['VIP_FLG'] = "0";
            data['INF_FLG'] = "0";
            
            $('#sound-file').get(0).play();
            AddChipPush(data);
        }
        
        // 「Q」押下時、予約ありチップ作成
        if(e.keyCode == 81){
            var data = new Object();
            var nowDate = new Date();
            data['VIS_TIM'] = ("00" + nowDate.getHours()).slice(-2) + ":" + ("00" + nowDate.getMinutes()).slice(-2);
            data['VIS_ITI'] = "桜通";
            data['REG_CHI'] = "名古屋";
            data['REG_BUN'] = "356";
            data['REG_HAN'] = "も";
            data['REG_SHI'] = "7790";
            data['VCL_NAM'] = "LS";
            data['VCL_CNM'] = "黒";
            data['VCL_CCD'] = "214";
            data['CST_NAM'] = "後藤 有吾";
            data['CST_KAN'] = "ｺﾞﾄｳ ﾕｳｺﾞ";
            data['RCV_IF1'] = "洗車";
            data['RCV_IF2'] = "-";
            data['RCV_TIM'] = ("00" + (nowDate.getHours() + 1)).slice(-2) + ":00";
            data['RCV_TYP'] = "3";
            data['PIC_NAM'] = "浅野 重蔵";
            data['PIC_BRN'] = "高岳";
            data['ECA_FLG'] = "1";
            data['VIP_FLG'] = "0";
            data['INF_FLG'] = "1";
            data['DEM_FLG'] = "1";
            
            $('#sound-file').get(0).play();
            AddChipPush(data);
            $(".ResvChip01").addClass('ResvChipComp')
        }
        
        // 「W」押下時、予約ありチップ作成
        if(e.keyCode == 87){
            var data = new Object();
            var nowDate = new Date();
            data['VIS_TIM'] = ("00" + nowDate.getHours()).slice(-2) + ":" + ("00" + nowDate.getMinutes()).slice(-2);
            data['VIS_ITI'] = "桜通";
            data['REG_CHI'] = "名古屋";
            data['REG_BUN'] = "356";
            data['REG_HAN'] = "も";
            data['REG_SHI'] = "7790";
            data['VCL_NAM'] = "LS";
            data['VCL_CNM'] = "黒";
            data['VCL_CCD'] = "214";
            data['CST_NAM'] = "後藤 有吾";
            data['CST_KAN'] = "ｺﾞﾄｳ ﾕｳｺﾞ";
            data['RCV_IF1'] = "洗車";
            data['RCV_IF2'] = "-";
            data['RCV_TIM'] = ("00" + (nowDate.getHours() + 1)).slice(-2) + ":00";
            data['RCV_TYP'] = "3";
            data['PIC_NAM'] = "浅野 重蔵";
            data['PIC_BRN'] = "高岳";
            data['ECA_FLG'] = "1";
            data['VIP_FLG'] = "0";
            data['INF_FLG'] = "1";
            data['DEM_FLG'] = "2";
            
            $('#sound-file').get(0).play();
            AddChipPush(data);
            $(".ResvChip01").addClass('ResvChipComp')
        }
    });
    
    /////////////////////////////////////////////////////////////////////////
    // その他のエリア
    /////////////////////////////////////////////////////////////////////////
    // オーバーレイ
    $('#overlay').on('click', function(e){
        $('#overlay').hide();
        $('.settingpopup').hide();
        $('.popup').hide();
    });
    
    /////////////////////////////////////////////////////////////////////////
    // 初期表示関連
    /////////////////////////////////////////////////////////////////////////
    
    // 初期表示処理
    function init(){
        // CSV読み込み
        LoadJson();
    }
    
    // Json読み込み処理
    function LoadJson(){
        $.each(chipData, function(i, data){
            AddChipPush(data, false);
        });
    }
    
    // 予約チップの初期処理
    function initResvChip(){
        // 予約チップ
        var resvChip = $('div.ResvChip');
        
        // 独自イベント設定
        resvChip.setChipEvent({ holdTimeInterval: 100 });
        
        // ホールド
        resvChip.bind('chipHold', function (aEvent, options) {
            
            options.target.addClass('selectArea').css({ opacity: 0.3 });
            options.target.dragAndDrop({
                event: options.event,
                zIndex: 40,
                dragOpacity: 0.7,
                dropOptionList: [
                    { dropElement: $('.VisitChipInner'), dropHoverClass: 'BigVisitChip' },
                    { dropElement: $('#btnChipAdd'), dropHoverClass: 'BigMngChip' }
                ],
                dragEnd: function (aEvent, targetChip, dropChip) {
                    if(dropChip == null){
                        options.target.removeClass('selectArea').css({ opacity: 1 });
                        return;
                    }
                    
                    // 新規にチップを作成する
                    if(dropChip.hasClass('MngChip')){
                        $("#divLoadingIcon").show();
                        isOperation = true;
                        setTimeout(function(){
                            var data = new Object();
                            var nowDate = new Date();
                            if($(options.event.target).parents(".ResvChipInner").hasClass('ResvChip01')){
                                    data['VIS_TIM'] = ("00" + nowDate.getHours()).slice(-2) + ":" + ("00" + nowDate.getMinutes()).slice(-2);
                                    data['VIS_ITI'] = "-";
                                    data['REG_CHI'] = "名古屋";
                                    data['REG_BUN'] = "356";
                                    data['REG_HAN'] = "も";
                                    data['REG_SHI'] = "7790";
                                    data['VCL_NAM'] = "LS";
                                    data['VCL_CNM'] = "黒";
                                    data['VCL_CCD'] = "214";
                                    data['CST_NAM'] = "後藤 有吾";
                                    data['CST_KAN'] = "ｺﾞﾄｳ ﾕｳｺﾞ";
                                    data['RCV_IF1'] = "L点検";
                                    data['RCV_IF2'] = "LCMP 6ヵ月ｹｱ";
                                    data['RCV_TIM'] = "10:00";
                                    data['RCV_TYP'] = "2";
                                    data['PIC_NAM'] = "浅野 重蔵";
                                    data['PIC_BRN'] = "高岳";
                                    data['ECA_FLG'] = "1";
                                    data['VIP_FLG'] = "0";
                                    data['INF_FLG'] = "0";
                            }

                            if($(options.event.target).parents(".ResvChipInner").hasClass('ResvChip02')){
                                    data['VIS_TIM'] = ("00" + nowDate.getHours()).slice(-2) + ":" + ("00" + nowDate.getMinutes()).slice(-2);
                                    data['VIS_ITI'] = "-";
                                    data['REG_CHI'] = "名古屋";
                                    data['REG_BUN'] = "330";
                                    data['REG_HAN'] = "な";
                                    data['REG_SHI'] = "7777";
                                    data['VCL_NAM'] = "LS";
                                    data['VCL_CNM'] = "黒";
                                    data['VCL_CCD'] = "214";
                                    data['CST_NAM'] = "豊田 次郎";
                                    data['CST_KAN'] = "ﾄﾖﾀ ｼﾞﾛｳ";
                                    data['RCV_IF1'] = "商談";
                                    data['RCV_IF2'] = "-";
                                    data['RCV_TIM'] = "11:30";
                                    data['RCV_TYP'] = "9";
                                    data['PIC_NAM'] = "村上 雄介";
                                    data['PIC_BRN'] = "高岳";
                                    data['ECA_FLG'] = "0";
                                    data['VIP_FLG'] = "0";
                                    data['INF_FLG'] = "0";
                            }

                            if($(options.event.target).parents(".ResvChipInner").hasClass('ResvChip03')){
                                    data['VIS_TIM'] = ("00" + nowDate.getHours()).slice(-2) + ":" + ("00" + nowDate.getMinutes()).slice(-2);
                                    data['VIS_ITI'] = "-";
                                    data['REG_CHI'] = "名古屋";
                                    data['REG_BUN'] = "379";
                                    data['REG_HAN'] = "く";
                                    data['REG_SHI'] = "1234";
                                    data['VCL_NAM'] = "LS";
                                    data['VCL_CNM'] = "黒";
                                    data['VCL_CCD'] = "214";
                                    data['CST_NAM'] = "豊田 四朗";
                                    data['CST_KAN'] = "ﾄﾖﾀ ｼﾛｳ";
                                    data['RCV_IF1'] = "手洗い洗車";
                                    data['RCV_IF2'] = "-";
                                    data['RCV_TIM'] = "13:30";
                                    data['RCV_TYP'] = "3";
                                    data['PIC_NAM'] = "村上 雄介";
                                    data['PIC_BRN'] = "高岳";
                                    data['ECA_FLG'] = "1";
                                    data['VIP_FLG'] = "0";
                                    data['INF_FLG'] = "1";
                            }
                            $("#divLoadingIcon").hide();
                                isOperation = false;
                                AddChipPush(data);
                                $(options.event.target).parents(".ResvChipInner").addClass('ResvChipComp')
                            }
                        , 500);
                        
                    }
                    
                    // 既存チップにマージする
                    if(dropChip.hasClass('VisitChipInner')){
                        $("#divLoadingIcon").show();
                        isOperation = true;
                        
                        setTimeout(function(){
                                dropChip.find('.cst_cmmpname').text('ﾄﾖﾀ ｼﾞﾛｳ');
                                dropChip.find('.cst_name').text('豊田 次郎 様');
                                dropChip.find('.rcv_info_val').html('商談 <br />-');
                                dropChip.find('.rcv_time_val').text('11：30');
                                dropChip.find('.rcv_pic_val').html('高岳 <br />剛田 武');
                                $("#divLoadingIcon").hide();
                                isOperation = false;
                            }
                        , 500);
                    }
                    
                    options.target.removeClass('selectArea').css({ opacity: 1 });
                },
            });
        });
    }
    
    /////////////////////////////////////////////////////////////////////////
    // Push関連
    /////////////////////////////////////////////////////////////////////////
    // Push関連初期化処理
    function initPush(){
        
        if (icrop.push && (typeof icrop.push.Execute) === 'function') {
            icrop.push.Execute("icrop:lgin:NSK001@LEXUS");
            return;
        }
    }
});

/////////////////////////////////////////////////////////////////////////
// 通知関連
/////////////////////////////////////////////////////////////////////////
function ReceiveXML(aXmlDocument){
    
    if(!isPush){
        return;
    }
    
    var xml = null;
    try
    {
        // jQueryオブジェクトに変換
        xml = $.parseXML(aXmlDocument);
    }
    catch (e)
    {
        // パースできない場合は終了
        return;
    }
    var chipJsonString = null;

    if ($(xml) != null && $(xml).length > 0)
    {
        if ($(xml).find("chipjson") != null && $(xml).find("chipjson").length > 0)
        {
            chipJsonString = $(xml).find("chipjson").text();
        }
    }
    if (chipJsonString != null)
    {
        var chipJson = eval("(" + chipJsonString + ")");
        $('#sound-file').get(0).play();
        AddChipPush(chipJson);
    }
}

/////////////////////////////////////////////////////////////////////////
//  チップ作成関連
/////////////////////////////////////////////////////////////////////////

// チップ作成処理(Push用)
function AddChipPush(data){
    var regNo1 = "";
    var regNo2 = "";
    if((data.REG_CHI == "-") || (data.REG_CHI == "-") || (data.REG_CHI == "-") || (data.REG_CHI == "-")){
        regNo1 = "【徒歩来店】";
        regNo2 = "";
    } else {
        regNo1 = data.REG_CHI + ' ' + data.REG_BUN + ' ' + data.REG_HAN;
        regNo2 = data.REG_SHI;
    }
        
    var chipHtml = "";
    
    if(data.DEM_FLG == "1"){
        chipHtml +=  '<div class="VisitChip DemoChip">'
    } else if(data.DEM_FLG == "2"){
        chipHtml +=  '<div class="VisitChip DemoChip DemoChip2">'
    } else {
        chipHtml +=  '<div class="VisitChip">'
    }
    
    chipHtml +=  '    <div class="VisitChipInner">'
    chipHtml +=  '        <div class="visitChipLeft"> '
    chipHtml +=  '            <div class="cstface">'
    
    if(data.DEM_FLG == "1" || data.DEM_FLG == "2"){
        chipHtml +=  '                <img src="../Image/SC9L20115/Car001.jpg" style="width: 180px; height: 110px; margin-top: 10px;">'
    }
    else if(data.CST_NAM == "後藤 有吾"){
        chipHtml +=  '                <img src="../Image/SC3AX0008/Face006.png" style="width: 100px; height: 130px; margin-left: 35px;">'
    } else {
        chipHtml +=  '                <img src="../Image/SC3AX0008/Face001.png" style="width: 100px; height: 130px; margin-left: 35px;">'
    }
    
    chipHtml +=  '            </div>'
    chipHtml +=  '            <div class="cstinfo">'
    chipHtml += '                <div class="visit_time">' + data.VIS_TIM + '</div>'
    chipHtml += '                <div class="visit_gkameranm">(' + data.VIS_ITI + ')</div>'
    chipHtml += '                <div class="cst_cmmpname">' + data.CST_KAN + '</div>'
    if (data.CST_NAM === "-") {
        chipHtml += '               <div class="cst_name">新規お客様</div>'
    } else {
        chipHtml += '               <div class="cst_name">' + data.CST_NAM + ' 様</div>'
    }
    chipHtml +=  '                <div class="cst_regnum">'
    chipHtml +=  '                    <div class="cst_regnum_left">' + regNo1 + '</div>'
    chipHtml +=  '                    <div class="cst_regnum_right">' + regNo2 + '</div> '
    chipHtml +=  '                </div>'
    chipHtml +=  '                <div class="cst_vclinfo">'
    chipHtml +=  '                    <div class="cst_vclname">' + data.VCL_NAM + '</div>'
    if(data.VCL_CNM === "-"){
        chipHtml +=  '                   <div class="cst_vclcolor"></div>'
    } else {
        chipHtml +=  '                   <div class="cst_vclcolor">' + data.VCL_CNM + '(' + data.VCL_CCD + ')</div>'
    }
    chipHtml +=  '                </div>'
    chipHtml +=  '            </div>'
    chipHtml +=  '            <div class="rcvinfo">'
    chipHtml += '                <div class="rcv_pic">'
    chipHtml += '                    <div class="rcv_left">担当</div>'
    chipHtml += '                    <div class="rcv_left2">SC:</div>'
    chipHtml += '                    <div class="rcv_right">' + data.PIC_BRN + '</div>'
    chipHtml += '                    <div class="rcv_left"></div>'
    chipHtml += '                    <div class="rcv_left2">サービス:</div>'
    chipHtml += '                    <div class="rcv_right">' + data.PIC_NAM + '</div>'
    chipHtml +=  '                </div>'
    chipHtml += '                <div class="rcv_kounyu">'
    chipHtml += '                    <div class="rcv_left">購入店舗</div>'
    chipHtml +=  '                    <div class="rcv_right"></div>'
    chipHtml +=  '                </div>'
    chipHtml += '            </div>'
    chipHtml += '            <div class="yykinfo">'
    if (data.YYK_Flg == "1") {
        chipHtml += '                <div class="yyk_ari">'
        chipHtml += '                    <div class="yyk_mokuteki">' + data.RCV_IF1 + '</div>'
        chipHtml += '                    <div class="yyk_katudo"></div>'
        chipHtml += '                    <div class="yyk_left">代車</div>'
        chipHtml += '                    <div class="yyk_daisha"></div>'
        chipHtml += '                    <div class="yyk_left">駐車位置</div>'
        chipHtml += '                    <div class="yyk_iti"></div>'
        chipHtml += '                </div>'

    } else {
        chipHtml += '                <div class="yyk_nasi">予約なし</div>'
    }
    chipHtml += '            </div>'
    chipHtml += '            <div class="iconArea">'
    if (data.INF_FLG == "1") {
        chipHtml += '                <div class="icon iconInfo">!</div>'
    } else {
        chipHtml += '                <div class="icon">!</div>'
    }
    if (data.VIP_FLG == "1") {
        chipHtml += '                <div class="icon iconVip">V</div>'
    } else {
        chipHtml += '                <div class="icon">V</div>'
    }
    if(data.ECA_FLG == "1"){
        chipHtml +=  '                <div class="icon iconECare">e</div>'
    } else {
        chipHtml +=  '                <div class="icon">e</div>'
    }
    chipHtml +=  '            </div>'
    chipHtml +=  '        </div>'
    chipHtml +=  '        <div class="visitChipRight">'
    chipHtml +=  '            <div class="visitPurpose">'
    chipHtml +=  '                <div class="visitPurposeValue">'
    chipHtml += '                    <div class="visitPurposeSel">'
    
    if(data.RCV_TYP == "1"){
        chipHtml += '                        <div class="selectOption">商談</div>'
    } else {
        chipHtml += '                        <div>商談</div>'
    }
    
    if(data.RCV_TYP == "2"){
        chipHtml += '                        <div class="selectOption">洗車</div>'
    } else {
        chipHtml += '                        <div>洗車</div>'
    }
    
    if(data.RCV_TYP == "3"){
        chipHtml += '                        <div class="selectOption">サービス</div>'
    } else {
        chipHtml += '                        <div>サービス</div>'
    }
    
    if (data.RCV_TYP == "9") {
        chipHtml += '                        <div class="selectOption">サービス</div>'
    } else {
        chipHtml += '                        <div>その他</div>'
    }
    chipHtml +=  '                    </select>'
    chipHtml +=  '                </div>'
    chipHtml +=  '            </div>'
    chipHtml +=  '        </div>'
    chipHtml +=  '    </div>'
    chipHtml +=  '</div>'

    $(".visitScroll").append(chipHtml);
}

// 新規チップ作成処理
function AddNewChip(data){
    isOperation = true;
	$("#divLoadingIcon").show();
    AddChipPush(data);
    setTimeout(function(){
	        $("#divLoadingIcon").hide();
            isOperation = false;
        }
    , 300);
}

// チップ削除処理
function DelChip(){
    $("#divLoadingIcon").show();
    setTimeout(function(){
            $(target).remove();
            $("#divLoadingIcon").hide();
            isOperation = false;
        }
    , 300);
}

/////////////////////////////////////////////////////////////////////////
//  各種PopUp関連
/////////////////////////////////////////////////////////////////////////

// 各種PopUp表示処理
function dispPopUp(type){
    var html = "";
    $('#overlay').show();
    switch (type){
        case "00":
            // 来店目的 商談
            html = '<iframe id="VisPulSelPop" class="popup" src="../View/SC3AX0006.html" scrolling="no" marginwidth="0" marginheight="0" frameborder="0"></iframe>';
            break;
        case "01":
            // 来店目的 洗車
            html = '<iframe id="VisPulWshPop" class="popup" src="../View/SC3AX0004.html" scrolling="no" marginwidth="0" marginheight="0" frameborder="0"></iframe>';
            break;
        case "02":
            // 来店目的 サービス
            html = '<iframe id="VisPulSvcPop" class="popup" src="../View/SC3AX0005.html" scrolling="no" marginwidth="0" marginheight="0" frameborder="0"></iframe>';
            break;
        case "03":
            // 来店目的 その他
            html = '<iframe id="VisPulOthPop" class="popup" src="../View/SC3AX0007.html" scrolling="no" marginwidth="0" marginheight="0" frameborder="0"></iframe>';
            break;
        case "04":
            // チップ追加
            html = '<iframe id="chipAddPop" class="popup" src="../View/SC3AX0010.html" scrolling="no" marginwidth="0" marginheight="0" frameborder="0"></iframe>';
            break;
        case "05":
            // 非通知一覧
            html = '<iframe id="NofSetPop" class="popup" src="../View/SC3AX0013.html" scrolling="no" marginwidth="0" marginheight="0" frameborder="0"></iframe>';
            break;
        case "06":
            // 顧客車両検索
            html = '<iframe id="CstVclPop" class="popup" src="../View/SC3AX0020.html" scrolling="no" marginwidth="0" marginheight="0" frameborder="0"></iframe>';
            break;
        case "07":
            // 特徴入力
            html = '<iframe id="FeatureInputPop" class="popup" src="../View/SC3AX0008.html" scrolling="no" marginwidth="0" marginheight="0" frameborder="0"></iframe>';
            break;
        case "08":
            // 洗車待ち状況
            html = '<iframe id="CarWashPop" class="popup" src="../View/SC3AX0018.html" scrolling="no" marginwidth="0" marginheight="0" frameborder="0"></iframe>';
            break;
        default:
            break;
    }
    $("body").append(html);
    isOperation = true;
}

// 各種PopUp非表示処理
function closePopUp(type, isHideOverlay){
    if(isHideOverlay){
        $('#overlay').hide();
        isOperation = false;
    }
    switch (type){
        case "00":
            // 来店目的 商談
            $("#VisPulSelPop").remove();
            break;
        case "01":
            // 来店目的 洗車
            $("#VisPulWshPop").remove();
            break;
        case "02":
            // 来店目的 サービス
            $("#VisPulSvcPop").remove();
            break;
        case "03":
            // 来店目的 その他
            $("#VisPulOthPop").remove();
            break;
        case "04":
            // チップ追加
            $("#chipAddPop").remove();
            break;
        case "05":
            // 非通知一覧
            $("#NofSetPop").remove();
            break;
        case "06":
            // 顧客車両検索
            $("#CstVclPop").remove();
            break;
        case "07":
            // 顧客車両検索
            $("#FeatureInputPop").remove();
            break;
        case "08":
            // 洗車待ち状況
            $("#CarWashPop").remove();
            break;
        default:
            break;
    }
}

/////////////////////////////////////////////////////////////////////////
//  顧客活動詳細ブリッジ処理
/////////////////////////////////////////////////////////////////////////
// 表示処理
function opunCstVcl(){
    dispPopUp("06");
}

// 行選択
function selectCstVclInfo(data){
    document.getElementById('chipAddPop').contentWindow.setCstVclInfo(data);
    closePopUp("06", false);
}

function returnCstVcl(data){
    closePopUp("06", false);
}

function CstVclAllClose(data){
    closePopUp("06", false);
    closePopUp("04", true);
}

/////////////////////////////////////////////////////////////////////////
// 特徴入力ブリッジ処理
/////////////////////////////////////////////////////////////////////////
// 表示処理
function opunFeatureInput(isSetCstPic){
    dispPopUp("07");
    
    $('#FeatureInputPop').on('load',function(){
        document.getElementById('FeatureInputPop').contentWindow.dipsInit(true, isSetCstPic);
    });
}

function changeFace(className){
    
    if($('#VisPulSelPop').length){
        document.getElementById('VisPulSelPop').contentWindow.changeFacePic(className);
    }
    if($('#VisPulWshPop').length){
        document.getElementById('VisPulWshPop').contentWindow.changeFacePic(className);
    }
    if($('#VisPulSvcPop').length){
        document.getElementById('VisPulSvcPop').contentWindow.changeFacePic(className);
    }
    if($('#VisPulOthPop').length){
        document.getElementById('VisPulOthPop').contentWindow.changeFacePic(className);
    }
}