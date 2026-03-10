// 日付入力欄へdatepickerを設定
$(document).ready(function () {
    BindZebraDatePicker();
});

//****************************************************************
//通知期間Fromと通知期間Toの日付入力用TextBoxに対するカレンダー設定
//****************************************************************/
function BindZebraDatePicker() {

    var calendarInputArray = $(".CalendarInput");

    $.each(calendarInputArray, function (i, item) {
        var textId = $(item).attr("id");
        //$("#" + textId).Zebra_DatePicker({
        $("#" + textId).datepicker(
            {
                dateFormat: 'yy/mm/dd',
                show_icon: false
            });
    });
}

//****************************************************************
//機能： 上書きファイルチェック
//概要： 更新画面で既存添付と同名ファイルが選択されている場合、submit前に確認ダイアログを表示する
//****************************************************************/
const MSG01 = "添付ファイルの上書きを行いますが、よろしいでしょうか。";

$(function () {
    function hasOverwrite() {
        var isUpdate = new URLSearchParams(location.search).get('id') != null;
        if (!isUpdate) return false;

        // 既存ファイル名一覧を作成
        var existing = Object.create(null);
        $('.fileText[data-existing="1"]').each(function () {
            var n = (($(this).data('existing-name') || '') + '').trim();
            if (n) existing[n.toLowerCase()] = true;
        });

        // 選択された新規ファイル名と既存ファイル名を比較
        var will = false;
        $('.fileInput').each(function () {
            var full = (this.value || '') + '';
            if (!full) return;
            var name = full.split('\\').pop().split('/').pop().trim();
            if (!name) return;

            if (existing[name.toLowerCase()]) {
                will = true;
                return false;
            }
        });

        return will;
    }

    // submit時に上書き確認を行う
    $('form').on('submit', function (e) {
        if (hasOverwrite()) {
            if (!confirm(MSG01)) {
                e.preventDefault();
                return false;
            }
        }
    });
});

//****************************************************************
// 機能： 分類ドロップダウンのプレースホルダ表示制御
// 概要： 値が入っている場合はプレースホルダを隠す
//****************************************************************/
$(function () {
    var $ddl = $('select[id$="_ddl_Bunrui"]');
    if ($ddl.length === 0) return;

    var $wrap = $ddl.closest('.ddl-wrap');

    function refresh() {
        $wrap.toggleClass('has-value', ($ddl.val() || '') !== '');
    }

    refresh();
    $ddl.on('change', refresh);
});

//****************************************************************
// 機能： 添付ファイル選択UI
//****************************************************************/
$(function () {
    // 新規の場合、空のfileTextを1行追加
    if ($('.fileRow').length === 0) {
        var firstRow =
            '<div class="fileRow" style="margin-top:6px;">' +
            '<input type="text" class="fileText" style="width:400px" readonly="readonly" />' +
            '<input type="file" class="fileInput" name="TempFile0" />' +
            '<input type="button" class="btnBrowse" style="margin-left:5px" value="参照" />' +
            '</div>';

        $('#fileRows').append(firstRow);
    }

    // 追加するfileInputの連番
    var fileIndex = $('.fileInput').length;

    // fileText押下時に対象のfileInputを開く
    $(document).on('click', '.fileText', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $(this).closest('.fileRow').find('.fileInput').trigger('click');
    });

    // 参照ボタン押下時に対象のfileInputを開く
    $(document).on('click', '.btnBrowse', function (e) {
        e.preventDefault();
        e.stopPropagation();
        $(this).closest('.fileRow').find('.fileInput').trigger('click');
    });

    // ファイル選択時に fileText へファイル名を表示
    $(document).on('change', '.fileInput', function () {
        var fullPath = $(this).val() || '';
        $(this).closest('.fileRow').find('.fileText').val(fullPath);
    });

    // ＋ボタン押下で新しい添付行を追加
    $('#btnAddFile').on('click', function () {
        var rowHtml =
            '<div class="fileRow" style="margin-top:6px;">' +
            '<input type="text" class="fileText" style="width:400px" readonly="readonly" />' +
            '<input type="file" class="fileInput" name="TempFile' + fileIndex + '" />' +
            '<input type="button" class="btnBrowse" style= "margin-left:5px;" value="参照" />' +
            '</div>';

        $('#fileRows').append(rowHtml);
        fileIndex++;
    });
});

//****************************************************************
// 機能： 対象販売店リストの選択
//****************************************************************/
// 一括選択
$(function () {

    // 全て選択
    $(document).on('click', '.choice-button', function (e) {
        e.preventDefault();

        var $root = $(this).closest('.notice-right');
        var $cbs = $root.find('input[type="checkbox"]');

        $cbs.prop('checked', true).trigger('change');
    });

    // 全て解除
    $(document).on('click', '.clear-button', function (e) {
        e.preventDefault();

        var $root = $(this).closest('.notice-right');
        var $cbs = $root.find('input[type="checkbox"]');

        $cbs.prop('checked', false).trigger('change');
    });

});

// チェックボックス、販売店コード、略称名押下で選択
$(function () {
    $(document).on('click', '.hanbaiten-row', function (e) {
        if ($(e.target).is('input[type="checkbox"]')) {
            return;
        }

        var $chk = $(this).find('input[type="checkbox"]').first();
        $chk.prop('checked', !$chk.prop('checked')).trigger('change');
    });
});