"use strict";

var L30336Const = {

    QUERY_STRINGS: {
        searchType: "searchType",
        searchValue: "searchValue",
        rttId: "rttId",
        chipNo: "chipNo"
    }

}

var L30336Model = {
    ActionPath: {
        GetTab: '',
        DeleteMemo: ''
    },
    IconPath: {
        Memo: '',
        DustBox: '',
        RFID:''
    },

    SearchCallBack: null,          // 検索コールバック
    SearchClearCallBack: null,     // 検索キャンセルコールバック 

    SearchCustomerInfo: {
        rttId   : "",
        chipNo  : "",
        floorCd : "",
        url     : ""
    },
    }

var L30336 = {

    /**
     * クリックイベントハンドラ
     * @param {EventHandler} e
     * @param {string} address - 遷移先アドレス
     */
    onClick: function (e, address) {
        if (!L3Common.isNullOrEmpty(address))
            $('#L3-divLoadingIcon').show();
        window.location = address
    },

    /**
     * タブ読み込み
     */
    load: function () {
        var tabId = L3Common.getUrlVars()['Tab']
        var p = L3Common.getPartialView(L30336Model.ActionPath.GetTab,
            { selectTab: tabId })
        p.done(function (data) {
            $('.L30336-tab-holder').html(data)
            L30336.loadMemo($('.L30336-memo').data('memo-disp'));
            L30336.loadRfid($('.L30336-rfid').data('rfid-disp'));
        })
    },

    loadMemo: function (disp) {
        if (disp != null && disp == 'True') {
            $('.L30336-memo').css('display', '');
        }
    },
    
    loadRfid: function (disp) {
        if (disp != null && disp == 'True') {
            $('.L30336-rfid').css('display', '');
        }
    },

    /* メモ削除 */
    deleteMemo: function (rttId, cstmrId, vclId) {
        L3Common.post(L30336Model.ActionPath.DeleteMemo,
            {
                rttId: rttId,
                cstmrId: cstmrId,
                vclId: vclId
            },
            function (data, textStatus, xhr) {
            },
            function (XMLHttpRequest, textStatus, errorThrown) {
            })
    },

    toDustBox: function () {
        $('.L30336-memo').html($('<img>').attr('src', L30336Model.IconPath.DustBox))
    },

    toLabel: function () {
        $('.L30336-memo').html($('<img>').attr('src', L30336Model.IconPath.Memo))
    },

    //RFIDゴミ箱・アイコン切替処理
    toDustBoxRFID: function () {
        $('.L30336-rfid').html($('<img>').attr('src', L30336Model.IconPath.DustBox))
    },

    toLabelRFID: function () {
        $('.L30336-rfid').html($('<img>').attr('src', L30336Model.IconPath.RFID))
    },

    /* 検索時ボタン押した時のコールバック */
    setSearchCallBack: function (func) {
        L30336Model.SearchCallBack = func;
    },

    /* 検索時ボタン押した時のコールバック */
    setSearchClearCallBack: function (func) {
        L30336Model.SearchClearCallBack = func;
    },

    /* 検索ボタンクリックイベント */
    search: function () {
        
        var searchMode = $('.L30336-search-target-btn-enable');
        if (searchMode.length == 0) return;

        const dateFrom = $("#SC9L30336-datepicker-from").val();
        const dateTo = $("#SC9L30336-datepicker-to").val();

        if (dateFrom > dateTo) {
            $('.error-overlay').show();
            $('.error-popup').show();
            return;
        }

        switch ($('#L30336_Search').data('mode')) {
            case 1:
                // 検索開始
                var type = $('#' + searchMode[0].id).data('search-mode');
                if ($.isFunction(L30336Model.SearchCallBack)) {
                    L30336Model.SearchCallBack(type, $("#L30336_SearchText").val(), dateFrom, dateTo);
                }
                break;
            case 2:
                // 検索キャンセル
                if ($.isFunction(L30336Model.SearchClearCallBack)) {
                    L30336Model.SearchClearCallBack();
                }
                break;
        }
    },

    setSearch: function (target) {
        $("#L30336_SearchText").val(target);
        $("#L30336_SearchText").attr('disabled', 'disabled');
        var target = $('#L30336_Search');
        target.attr("src", "Image/SC9L30336/close1.png");
        target.data('mode', 2);
        target.attr('data-mode', 2);
    },

    setSearchClear: function () {
        $("#L30336_SearchText").val("");
        $("#L30336_SearchText").removeAttr('disabled');
        var target = $('#L30336_Search');
        target.attr("src", "Image/SC9L30336/Search1.png");
        target.data('mode', 1);
        target.attr('data-mode', 1);
        L30336.clearCustomerInfo();
        L30336._clearSearchText();
    },

    /* 検索時ボタン押した時のコールバック */
    _changeSearchBtn: function (target) {

        // 検索中は変更できない
        if ($('#L30336_Search').data('mode') == 2) {
            return;
        }

        var tEnableCss = "L30336-search-target-btn-enable";

        $('#L30336_SearchHName').removeClass(tEnableCss);
        $('#L30336_SearchVehicle').removeClass(tEnableCss);

        switch (target) {
            case 0:
                $('#L30336_SearchHName').addClass(tEnableCss);
                break;
            case 1:
                $('#L30336_SearchVehicle').addClass(tEnableCss);
                break;
        }

        L30336.setSearchInfo();
        L30336._clearSearchText();
    },

    /**
    * 検索ボックスのクリア&フォーカス
    */
    _clearSearchText: function(){
        $('#L30336_SearchText').val("");
        $('#L30336_SearchText').focus();
    },

    /**
     *  検索情報の格納
     */
    setCustomerInfo: function (customerInfo) {
        L30336Model.SearchCustomerInfo = {
            rttId: customerInfo.rttId,
            chipNo: customerInfo.chipNo,
            floorCd: customerInfo.floorCd,
            url: customerInfo.url
        };
    },

    /**
     *  検索情報の解除
     */
    clearCustomerInfo: function () {
        L30336Model.SearchCustomerInfo = {
            rttId: "",
            chipNo: "",
            floorCd: "",
            url: ""
        };
    },

    /**
     * 検索情報のSessionStorageへの格納
     */
    setSearchInfo: function () {
        //検索情報をSessionStorageに格納
        L3Common.setSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_TYPE,
                                   $(".L30336-search-target-btn-enable").data("search-mode"));              //検索対象
        L3Common.setSessionStorage(L3Const2.SESSION_STRAGE.SEARCH_VALUE, $("#L30336_SearchText").val());    //検索条件
    }

}

$(document).ready(function () {
    const $closeButton = $('.error-popup-btn');
    const $overlay = $('.error-overlay');
    const $popup = $('.error-popup');

    function closePopup() {
        $overlay.hide();
        $popup.hide();
    }

    $closeButton.on('click', closePopup);
    $overlay.on('click', closePopup);
});

$(function () {
    L30336.load()

    
    /* 名前ボタンクリック */
    $("#L30336_SearchHName").on("click", function () {
        L30336._changeSearchBtn($('#L30336_SearchHName').data('search-mode'));
    }),

    /* 車両ボタンクリック */
    $("#L30336_SearchVehicle").on("click", function () {
        L30336._changeSearchBtn($('#L30336_SearchVehicle').data('search-mode'));
    }),

    /* 検索ボタンボタンクリック */
    $("#L30336_btnSearch").on("click", function () {
        L30336.search();
    }),

    /* 検索条件テキストボックスでエンター押下 */
    $("#L30336_SearchText").on("keydown", function (e) {
        if (e.which == 13 || e.which == 123) {
            //検索情報をSessionStorageに格納
            L30336.setSearchInfo();
            //検索ボタン押下処理発火
            $("#L30336_btnSearch").click();
        }
    });

    /* 検索条件テキストボックスからカーソルが外れたとき */
    $("#L30336_SearchText").blur(function () {
        //検索情報をSessionStorageに格納
        L30336.setSearchInfo();
    });

    $('.L30336-memo').draggable({
        cursor: 'move',
        helper: 'clone',
        scroll: false,
        zIndex: 20,
        distance: 30,  // ドラッグ開始と判定するまでの移動量
        start: function (event, ui) {
        },
        stop: function (event, ui) {
        }
    })

    $('.L30336-memo').droppable({
        accept: '.L30337-tag',
        tolerance: 'pointer',
        drop: function (event, ui) {
            if (ui.helper.hasClass('L30337-tag')) {
                var elm = $(ui.helper)
                var id = elm.data('id')
                var cstmr = elm.data('cstmr')
                var vcl = elm.data('vcl')
                L30336.deleteMemo(id, cstmr, vcl);
                return;
            }
        }
    })

    $('.L30336-rfid').draggable({
        cursor: 'move',
        helper: 'clone',
        scroll: false,
        zIndex: 20,
        distance: 30,  // ドラッグ開始と判定するまでの移動量
        start: function (event, ui) {
        },
        stop: function (event, ui) {
        }
    })

})
