$(function(){
    // 初期表示処理
    init();
    
    // 戻るボタン押下
    $('.popupMain .closebtn').on('click', function (e) {
        Common.OpenLoading();
        location.href = "../View/SC9L20115.html"
    });

    // 戻るボタン押下
    $('#btnRet').on('click', function(e){
        Common.OpenLoading();
        location.href = "../View/SC9L20115.html"
    });
    
    // 
    $("#overlay,.settingpopup .closebtn,.insertpopup .closebtn").on('click', function () {
        $(".settingpopup").hide();
        $(".insertpopup").hide();
        $("#overlay").hide();
    });

    $("input[name='delete']").on("click", function () {
        $(this).closest(".settingChip").hide();
    });

    $("input[name='addNew']").on("click", function () {
        var tempRow = $(".searchResultDetail table tr").eq(0).clone();
        tempRow.find(".syainMei").val($("#FirstName").val() + ' ' + $("#SecendName").val());
        tempRow.appendTo(".searchResultDetail table tbody");
        $(".insertpopup").hide();
        $("#overlay").hide();
        $("#FirstName").val("");
        $("#SecendName").val("");
    });

    //検索ボタン
    $("input[name='search']").on("click", function () {
        if ($("#searchName").val()=="") {
            return false;
        }
        $("#SC9L20138_Loading").show();
        $.post("../SC9L20138/SearchInfo",
            {
                name: $("#searchName").val()
            },
            function (data) {
                $('.searchResultDetail').html(data);
                $("#SC9L20138_Loading").hide();
            });
    });

    // 初期表示処理
    function init(){
        $('#addSetting').datepicker({
            showWeek: false,
            showMonth: false,
            dateFormat: 'yy/mm/dd',
            onSelect: function (date,ins) {
                $('#addSetting').val("追加");
                var html = "";
                html = html + '<li class="settingChip">                                                   ';
                html = html + '    <div class="settingWord">2016/12/18</div>                              ';
                html = html + '    <input type="button" class="settingbtn" name="delete" value="削除" />  ';
                html = html + '</li>                                                                      ';
                $(".settingpopup .listArea").append(html);
            }
        });
    }
    
});

ShowSettingPop = function () {
    $(".settingpopup").show();
    $("#overlay").show();
}

ShowInsertPop = function () {
    $(".insertpopup").show();
    $("#overlay").show();
}

UpdateStaffInfo = function (syainCd, mjMail, cdPeasyain, cdYakusyoku) {
    $("#SC9L20138_Loading").show();
    $.post("../SC9L20138/UpdateStaffInfo",
            {
                syainCd: syainCd,
                mjMail: mjMail,
                cdPeasyain: cdPeasyain,
                cdYakusyoku: cdYakusyoku,
                name: $("#searchName").val()
            },
            function (data) {
                $('.searchResultDetail').html(data);
                $("#SC9L20138_Loading").hide();
            });
}