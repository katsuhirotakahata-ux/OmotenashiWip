/**
 * @fileoverview 画面遷移メニューで利用するJavaScript
 */

SC9L00401 = function () {
};

/**
 * ACTION定義
 */
SC9L00401.ACTIONS = {
    LOAD: "Load",
};

/**
 * CONST定義
 */
SC9L00401.CONST = {
    // 処理結果コード
    RESULT_CODE: {
        SUCCESS: "0",
        INPUT_ERROR: "1001",
        AI21_UNAVAILABLE: "9998",
        SYSYEM_ERROR: "9999"
    },
};

/**
 * URL定義 ※本スクリプトの呼出元で設定すること
 */
SC9L00401.URL = {
    /* 想定値 = Url.Content(WebUtil.PathPrefix + "/SC9L09912") */
    AI21_UNAVAILABLE: null
};

/**
 * 基本メニューであることを示すクラス名
 * @const {string}
 */
var BASIC_MENU_CLASS = 'basic-menu';

/**
 * チェックされたメニューであることを示すクラス名
 * @const {string}
 */
var CHECKED_MENU_CLASS = 'checked-menu';

/**
 * 選択されたメニューであることを示すクラス名
 * @const {string}
 */
var SELECTED_MENU_CLASS = 'selected-menu';

/**
 * 画面遷移メニュー設定画面のリスト件数。
 * リストの行単位でユニークなIDを生成するために利用する
 * @type {number}
 */
var headerMenuSettingListCount = 0;

/**
 * 画面遷移メニュー設定画面のリストで選択されているメニュー項目情報
 * @type {Object}
 */
var selectedHeaderMenuListItem;

/**
 * 画面遷移メニューのZインデックスを設定する
 * @param {number} zIndex - Zインデックス
 */
function setHeaderMenuZIndex(zIndex) {
    $('#header-menu li ul').css('z-index', zIndex);
    $('#header-setting li ul').css('z-index', zIndex);
}

SC9L00401.noticeUrl = '';

SC9L00401.showNoticeInModal = function () {
    var url = (SC9L00401.noticeUrl || '').toString().trim();
    if (!url) return;

    $('#portal-iframe').attr('src', url);
    $('#portal-modal-overlay').show();
    $('#portal-modal').show();
};

SC9L00401.hideNoticeModal = function () {
    $('#portal-modal').hide();
    $('#portal-modal-overlay').hide();
    $('#portal-iframe').attr('src', 'about:blank');
    if (SC9L00401.menuPostUrl) {
        SC9L00401.refreshNoticeCount(SC9L00401.menuPostUrl);
    }
};

SC9L00401.bindNoticeBellClick = function () {
    $(document)
        .off('click.noticeBell', '#notice-bell')
        .on('click.noticeBell', '#notice-bell', function (e) {
            e.preventDefault();
            e.stopPropagation();
            SC9L00401.showNoticeInModal();
        });
};

$(document)
    .off('click.portalModalClose', '#portal-modal-close')
    .on('click.portalModalClose', '#portal-modal-close', function (e) {
        e.preventDefault();
        e.stopPropagation();
        SC9L00401.hideNoticeModal();
    });

$(document)
    .off('click.portalModalOverlay', '#portal-modal-overlay')
    .on('click.portalModalOverlay', '#portal-modal-overlay', function (e) {
        e.preventDefault();
        e.stopPropagation();
        return false;
    });

/**
 * 画面遷移メニューの情報を生成する
 * @param {string} postUrl - 画面遷移メニューとロゴ情報取得処理を行うPOST先URL
 * @param {string} lexusLogo - レクサス店ロゴのファイルのフルパス
 * @param {string} channelLogo - チャネル店ロゴのファイルのフルパス
 * @param {string} displayMenuList - 画面遷移メニューリスト表示 "0"(非表示) "1"(表示)
 */
SC9L00401.GetMenuList = function (postUrl, lexusLogo, channelLogo, displayMenuList) {
    $.ajax({
        type: 'POST',
        url: postUrl,
        data: null,
        success: function (data) {
            if (data.ResultCode == SC9L00401.CONST.RESULT_CODE.SUCCESS) {
                SC9L00401.menuPostUrl = postUrl;
                SC9L00401.updateNoticeCountBadge(data.NoticeCount);

                var noticeUrl = '';
                if (data.ExternalMenuInformationList &&
                    data.ExternalMenuInformationList.length > 0) {
                    noticeUrl = data.ExternalMenuInformationList[0].PortalUrl || '';
                }
                SC9L00401.noticeUrl = noticeUrl;

                if (displayMenuList == "1") {
                    SC9L00401.CreateMenu(data);
                }
                if (data.IsLexus) {
                    $('#header-logo').attr({ 'src': lexusLogo, 'alt': 'LEXUS' });
                } else {
                    $('#header-logo').attr({ 'src': channelLogo, 'alt': 'CHANNEL' });
                }
            } else if (data.ResultCode == SC9L00401.CONST.RESULT_CODE.AI21_UNAVAILABLE) {
                location.href = SC9L00401.URL.AI21_UNAVAILABLE + '/index';
            }
        },
        error: function (data) { }
    });
}

SC9L00401.refreshNoticeCount = function (postUrl) {
    $.ajax({
        type: 'POST',
        url: postUrl,
        data: null,
        success: function (data) {
            if (data.ResultCode == SC9L00401.CONST.RESULT_CODE.SUCCESS) {
                SC9L00401.updateNoticeCountBadge(data.NoticeCount);
            }
        },
        error: function () { }
    });
};

SC9L00401.updateNoticeCountBadge = function (noticeCount) {
    var count = parseInt(noticeCount, 10) || 0;

    if (count > 0 && count < 100) {
        $('#notice-count-badge').text(count).show();
    } else if (count > 99) {
        $('#notice-count-badge').text('99+').show();
    } else {
        $('#notice-count-badge').text('0').hide();
    }
};

/**
 * 画面遷移メニューを生成する
 */
SC9L00401.CreateMenu = function (data) {
    for (var i = 0; i < data.MenuInformationList.length; i++) {
        var item = data.MenuInformationList[i];
        var html = '<li class="basic-menu"><a href="' + item.MjUtl + '">' + item.KjMnitem + '</a></li>';
        $('#header-menu-list').append(html);
    }
    if (data.ExternalMenuInformationList) {
        for (var i = 0; i < data.ExternalMenuInformationList.length; i++) {
            var item = data.ExternalMenuInformationList[i];
            var html = '<li class="basic-menu"><a onClick=openWindow("' + item.PortalUrl + '")>' + item.KjMnitem + '<img src="/L0/Image/Common/potal_icon.png" width="50" height="50" style="float:right;" alt=""></a></li>';
            $('#header-menu-list').append(html);
        }
    }

}

// 新しいウィンドウで開く
function openWindow(url) {
    window.open(
        url,
        "_blank",
        "width=1920, height=1080"
    );
}


$(function () {
    $('#header-menu li').click(function () {
        if ($('#header-menu-overlay')[0]) {
            return;
        }

        if ($(this).find('.basic-menu').length == 0) {
            return;
        }

        var overlay = $('<div id="header-menu-overlay"></div>');
        overlay.click(function () {
            $('#header-menu li').children('ul').hide();
            $(this).hide();
            $(this).remove();
        });
        $('body').append(overlay);
        $(this).children('ul').show();
    });

    // 日時表示の実行
    setHeaderDateTime();
    setInterval(setHeaderDateTime, 1000);

    /**
     * 編集内容を破棄して設定画面を閉じる
     */
    $('#header-menu-setting-cancel').click(function () {
        $('#header-menu-setting-overlay,#header-menu-setting').fadeOut('fast', function () {
            $('#header-menu-setting-overlay').remove();
        });
    });

    /**
     * 新規メニュー項目を追加する
     */
    $('#header-menu-setting-add').click(function () {
        var item = new Object();
        item.name = escapeHtml($('#header-menu-setting-name').val());
        item.url = $('#header-menu-setting-url').val();
        item.checked = true;
        item.isBasicMenu = false;

        clearErrorMessage();
        var error = false;
        if (item.name == '') {
            $('#header-menu-setting-name-error').text('画面名が未入力です');
            error = true;
        }
        if (item.url == '') {
            $('#header-menu-setting-url-error').text('URLが未入力です');
            error = true;
        } else if (isUrl(item.url) == false) {
            $('#header-menu-setting-url-error').text('URLの値が不正です');
            error = true;
        }

        if (error == false) {
            addHeaderMenuListItem(item);
            $('#header-menu-setting-name').val('');
            $('#header-menu-setting-url').val('');
        }
    });

    /**
     * 選択しているメニュー項目を削除する
     */
    $('#header-menu-setting-delete').click(function () {
        clearErrorMessage();
        if (selectedHeaderMenuListItem != null) {
            if (selectedHeaderMenuListItem.isBasicMenu) {
                $('#header-menu-setting-error').text('基本メニューは削除できません');
                return;
            }
            var tr = $('#' + selectedHeaderMenuListItem.id);
            tr.remove();
        }
    });

    /**
     * 選択しているメニュー項目を一段上げる
     */
    $('#header-menu-setting-up').click(function () {
        if (selectedHeaderMenuListItem != null) {
            var tr = $('#' + selectedHeaderMenuListItem.id);
            if (tr.prev('tr')) {
                tr.insertBefore(tr.prev('tr')[0]);
            }
        }
    });

    /**
     * 選択しているメニュー項目を一段下げる
     */
    $('#header-menu-setting-down').click(function () {
        if (selectedHeaderMenuListItem != null) {
            var tr = $('#' + selectedHeaderMenuListItem.id);
            if (tr.next('tr')) {
                tr.insertAfter(tr.next('tr')[0]);
            }
        }
    });
});

/**
 * メニュー項目ファイルを読み込み、画面遷移メニューを生成する
 * @param {string} fileName - メニュー項目ファイルのフルパス
 */
function writeHeaderMenu(fileName) {
    $.ajax({
        url: fileName,
        cache: false,
        async: false,
        success: function (html) {
            var lines = html.split('\n');
            for (var i = 0; i < lines.length; i++) {
                var item = getMenuItemFromLine(lines[i]);
                if (item.checked == true && item.name != '' && item.url != '') {
                    addHeaderMenuListItem(item);
                    document.write(getHeaderMenuTag(item));
                }
            }
        }
    });
}

/**
 * 画面遷移メニューを指定したメニュー項目情報リストで更新する
 * @param {Array.<Object>} items - メニュー項目情報のリスト
 */
function updateHeaderMenu(items) {
    var s = '<ul id="header-menu-list">';
    for (var i = 0; i < items.length; i++) {
        var item = items[i];
        if (item.checked == true && item.name != '' && item.url != '') {
            s = s + getHeaderMenuTag(item);
        }
    }
    s = s + '</ul>';
    $('#header-menu-list').replaceWith(s);
}

/**
 * 画面遷移メニューを構成するタグ文字列を取得する
 * @param {Object} item - メニュー項目情報
 * @return {string}
 */
function getHeaderMenuTag(item) {
    var s = (item.isBasicMenu ? '<li class="basic-menu">' : '<li>');
    s = s + '<a href="' + item.url + '">' + item.name + '</a></li>';
    return s;
}

/**
 * 画面遷移メニュー設定画面を開く
 * @param {string} fileName - メニュー項目ファイルのフルパス
 * @this {a}
 * @return {boolean} 既に開いている場合は false
 */
function OpenHeaderMenuSetting(fileName) {
    $(this).blur();
    if ($('#header-menu-setting-overlay')[0]) return false;

    $.ajax({
        url: fileName,
        cache: false,
        async: false,
        success: function (html) {

            $('#header-menu-setting-list-body').remove();
            $('#header-menu-setting-list').append('<tbody id="header-menu-setting-list-body"></body>');
            headerMenuSettingListCount = 0;
            selectedHeaderMenuListItem = null;
            clearErrorMessage();

            var lines = html.split('\n');
            for (var i = 0; i < lines.length; i++) {
                var item = getMenuItemFromLine(lines[i]);
                if (item.name != '' && item.url != '') {
                    addHeaderMenuListItem(item);
                }
            }

            $('body').append('<div id="header-menu-setting-overlay"></div>');
            $('#header-menu-setting-overlay').fadeIn('fast');

            centeringBlock('header-menu-setting');
            $('#header-menu-setting').fadeIn('fast');
        }
    });
}

/**
 * 編集したメニュー項目を保存する
 * @param {string} postUrl - 保存処理を行うためのPOST先URL
 */
function WriteHeaderMenuSetting(postUrl) {
    var nameEmpty = false;
    var urlEmpty = false;
    var urlIllegal = false;
    var menuItems = getMenuItemsFromTable();
    for (var i = 0; i < menuItems.length; i++) {
        var item = menuItems[i];
        if (item.name == '') {
            nameEmpty = true;
        }
        if (item.url == '') {
            urlEmpty = true;
        } else if (isUrl(item.url) == false) {
            urlIllegal = true;
        }
    }
    if (nameEmpty || urlEmpty || urlIllegal) {
        var errorMessage = '';
        if (nameEmpty) errorMessage = errorMessage + '　画面名が未入力';
        if (urlEmpty) errorMessage = errorMessage + '　URLが未入力';
        if (urlIllegal) errorMessage = errorMessage + '　URLが不正な値';
        errorMessage = errorMessage + 'のデータが存在します';
        $('#header-menu-setting-error').text(errorMessage);
        return;
    }

    $.ajax({
        type: 'POST',
        url: postUrl,
        contentType: 'application/json',
        data: JSON.stringify(menuItems),
        success: function (msg) {
            if (msg != 'OK') {
                $('#header-menu-setting-error').text('登録時にエラーが発生');
                return;
            }
            updateHeaderMenu(menuItems);
            $('#header-menu-setting-overlay,#header-menu-setting').fadeOut('fast', function () {
                $('#header-menu-setting-overlay').remove();
            });
        },
        error: function (msg) {
            $('#header-menu-setting-error').text('登録時にエラーが発生');
            console.error(msg);
        }
    });
}

/**
 * ダイアログを画面中央に移動する
 * @param {string} id - ダイアログのID
 */
function centeringBlock(id) {
    var w = $(window).width();
    var h = $(window).height();
    var cw = $('#' + id).width();
    var ch = $('#' + id).height();
    var pxleft = ((w - cw) / 2);
    var pxtop = ((h - ch) / 2);
    $('#' + id).css({ 'left': pxleft + 'px' });
    $('#' + id).css({ 'top': pxtop + 'px' });
}

/**
 * メニュー項目ファイルの一行からメニュー項目情報を取得する
 * @param {string} line - メニュー項目ファイルの一行
 * @return {Object} メニュー項目情報
 */
function getMenuItemFromLine(line) {
    var lineHtml = $(line);
    var item = new Object();
    item.id = '';
    item.checked = lineHtml.first().hasClass(CHECKED_MENU_CLASS);
    item.name = escapeHtml(lineHtml.find('a').text());
    item.url = lineHtml.find('a').attr('href');
    item.isBasicMenu = lineHtml.first().hasClass(BASIC_MENU_CLASS);
    return item;
}

/**
 * 画面遷移メニュー設定画面のリストの一行からメニュー項目情報を取得する
 * @param {Element} tr - 画面遷移メニュー設定画面のリストの一行
 * @return {Object} メニュー項目情報
 */
function getMenuItemFromTr(tr) {
    var cells = tr.children();
    var item = new Object();
    item.id = tr.attr('id');
    item.checked = cells.eq(0).find('input').eq(0).prop('checked');
    item.name = escapeHtml(cells.eq(0).find('input').eq(1).val());
    item.url = cells.eq(1).find('input').eq(0).val();
    item.isBasicMenu = tr.hasClass(BASIC_MENU_CLASS);
    return item;
}

/**
 * 画面遷移メニュー設定画面のリストからメニュー項目情報のリストを取得する
 * @return {Array.<Object>} メニュー項目情報リスト
 */
function getMenuItemsFromTable() {
    var tr = $('#header-menu-setting-list-body tr');
    var items = new Array(tr.length - 1);
    for (var i = 0; i < tr.length; i++) {
        items[i] = getMenuItemFromTr(tr.eq(i));
    }
    return items;
}

/**
 * 画面遷移メニュー設定画面のリストにメニュー項目を追加する
 * @param {Object} item - メニュー項目情報
 */
function addHeaderMenuListItem(item) {
    headerMenuSettingListCount++;


    var chk = $('<input type=checkbox />');
    chk.prop('checked', item.checked);

    var name = $('<input type=text />');
    name.addClass('header-menu-setting-list-name');
    name.val(unescapeHtml(item.name));

    var url = $('<input type=text />');
    url.addClass('header-menu-setting-list-url');
    url.val(item.url);

    var tr = $('<tr></tr>');
    tr.attr('id', 'hmsltr-' + headerMenuSettingListCount);

    if (item.isBasicMenu) {
        tr.addClass(BASIC_MENU_CLASS);
        name.prop('readOnly', true);
        url.prop('readOnly', true);
    }

    var td1 = $('<td></td>');
    td1.append(chk);
    td1.append(name);

    var td2 = $('<td></td>');
    td2.append(url);

    tr.append(td1);
    tr.append(td2);

    tr.on('click', headerMenuListItemClick);
    $('#header-menu-setting-list-body').append(tr);
}

/**
 * 画面遷移メニュー設定画面のリストクリックで行選択状態にする
 * @this {tr}
 */
function headerMenuListItemClick() {
    $(this).addClass(SELECTED_MENU_CLASS);
    var item = getMenuItemFromTr($(this));
    if (selectedHeaderMenuListItem != null && selectedHeaderMenuListItem.id != item.id) {
        $('#' + selectedHeaderMenuListItem.id).removeClass(SELECTED_MENU_CLASS);
    }
    selectedHeaderMenuListItem = item;
}

/**
 * エラーメッセージの表示を消去する
 */
function clearErrorMessage() {
    $('#header-menu-setting-name-error').text('');
    $('#header-menu-setting-url-error').text('');
    $('#header-menu-setting-error').text('');
}

/**
 * URLとして正しいか判定する
 * @param {string} url - 判定対象の文字列
 * @return {boolean} URLとして正しい場合は true
 */
function isUrl(url) {
    if (url && url.substr(0, 2) == '/L') {
        return true;
    }
    return /^(https?|ftp)(:\/\/[-_.!~*\'()a-zA-Z0-9;\/?:\@&=+\$,%#]+)$/.test(url);
}

/**
 * HTMLの要素をエスケープする
 * @param {string} str - 対象文字列
 * @return {string} エスケープされた文字列
 */
function escapeHtml(str) {
    var character = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;'
    };

    return str.replace(/[&<>"]/g, function (chr) {
        return character[chr];
    });
}

/**
 * HTMLの要素をアンエスケープする
 * @param {string} str - 対象文字列
 * @return {string} アンエスケープされた文字列
 */
function unescapeHtml(str) {
    var div = document.createElement('div');
    div.innerHTML = str.replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/ /g, '&nbsp;')
        .replace(/\r/g, '&#13;')
        .replace(/\n/g, '&#10;');
    return div.textContent || div.innerText;
}

/**
 * 現在時刻を設定する
 */
function setHeaderDateTime() {
    $('#header-time').text(formatDateTime(new Date()));
}

/**
 * 日時をフォーマットする
 * @param {Date} dateTime 日時
 * @return {string} yyyy年MM月dd日 hh:mm にフォーマットされた文字列
 */
function formatDateTime(dateTime) {
    var date = '';
    date += dateTime.getFullYear() + '年';
    date += ('0' + (dateTime.getMonth() + 1)).slice(-2) + '月';
    date += ('0' + dateTime.getDate()).slice(-2) + '日　';
    date += ('0' + dateTime.getHours()).slice(-2) + ':';
    date += ('0' + dateTime.getMinutes()).slice(-2);
    return date;
}
