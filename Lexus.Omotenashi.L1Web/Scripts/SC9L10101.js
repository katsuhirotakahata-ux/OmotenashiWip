//
function dateSubmit() {
    $("#divLoadingIcon").show();
    $("#filterForm").submit();
}
//
function csv() {
    var name = document.getElementById('csvName').value;
    var text = document.getElementById('csvData').value;
    var bom = new Uint8Array([0xEF, 0xBB, 0xBF]);

    //ファイル作成
    var blob = new Blob([bom, text], {
        type: 'text/csv'
    });

    //ダウンロード実行
    if (window.navigator.msSaveOrOpenBlob) {
        //IEの場合
        navigator.msSaveBlob(blob, name);
    } else {
        //IE以外(Chrome, Firefox)
        var downloadLink = $('<a></a>');
        downloadLink.attr('href', window.URL.createObjectURL(blob));
        downloadLink.attr('download', name);
        downloadLink.attr('target', '_blank');

        $('body').append(downloadLink);
        downloadLink[0].click();
        downloadLink.remove();
    }
}
//
$(function () {
    // フィルター切り替え機能
    $('#main').change(function () {
        var optionText = $('#main option:selected').val();
        if (optionText == '0') {
            $('#okyaku').val('');
            $('#okyaku').show();
            $('#kensaku').show();
            $('#status').hide();
            $('#mokuteki').hide();
            $('#katudo').hide();
            $('#tanto').hide();
            $('#service').hide();
        } else if (optionText == '1') {
            $('#okyaku').hide();
            $('#kensaku').hide();
            $('#status').show();
            $('#mokuteki').hide();
            $('#katudo').hide();
            $('#tanto').hide();
            $('#service').hide();
            $('.sabFilter').val('01');
        } else if (optionText == '2') {
            $('#okyaku').hide();
            $('#kensaku').hide();
            $('#status').hide();
            $('#mokuteki').show();
            $('#katudo').hide();
            $('#tanto').hide();
            $('#service').hide();
            $('.sabFilter').val('すべて');
        } else if (optionText == '3') {
            $('#okyaku').hide();
            $('#kensaku').hide();
            $('#status').hide();
            $('#mokuteki').hide();
            $('#katudo').show();
            $('#tanto').hide();
            $('#service').hide();
            $('.sabFilter').val('すべて');
        } else if (optionText == '4') {
            $('#okyaku').hide();
            $('#kensaku').hide();
            $('#status').hide();
            $('#mokuteki').hide();
            $('#katudo').hide();
            $('#tanto').show();
            $('#service').hide();
            $('.sabFilter').val('すべて');
        } else if (optionText == '5') {
            $('#okyaku').hide();
            $('#kensaku').hide();
            $('#status').hide();
            $('#mokuteki').hide();
            $('#katudo').hide();
            $('#tanto').hide();
            $('#service').show();
            $('.sabFilter').val('すべて');
        }
        $('.reservation-chip').show();
    });
    // 表示切り替え機能
    $('.sabFilter').change(function () {
        var optionText = $('#' + this.id + ' option:selected').val();
        if (optionText == 'すべて') {
            $('.reservation-chip').show();
        } else if (optionText != null) {
            $('.reservation-chip').hide();
            $('.' + optionText).show();
        }
    });
    // 名前検索機能
    $('#kensaku').click(function () {
        var name = $('#okyaku').val().replace(/\s+/g, "");
        name = changeKatakana(name);
        name = changeHankaku(name);
        $('.reservation-chip').hide();
        $('.reservation-chip').each(function () {
            var okyakuName = $(this).find('.mojitest').text().replace(/\s+/g, "");
            okyakuName = changeKatakana(okyakuName);
            okyakuName = changeHankaku(okyakuName);
            // 名前に検索文字が含まれていたら表示
            if (okyakuName.indexOf(name) != -1) {
                $(this).show();
            }
        });
    });
    // グラフ表示
    $("#graph-open").click(function () {
                $('#graph').fadeIn('fast');
    });
    $('#graph-button').click(function () {
            $('#graph').fadeOut('fast');
        });
});

// 新規予約画面呼び出し
function openShinkiYoyaku() {
    alert('新規予約画面表示');
}

// 試乗予約画面呼び出し
function openShijouYoyaku() {
    alert('試乗予約画面表示');
}

// ひらがなをカタカナに変換
function changeKatakana(str) {
    return str.replace(/[\u3041-\u3096]/g, function (match) {
        var charCode = match.charCodeAt(0) + 0x60;
        return String.fromCharCode(charCode);
    });
}
// 全角カタカナを半角ｶﾀｶﾅに変換
function changeHankaku(str){
    // 
    var map = {
        'ァ': 'ｧ', 'ア': 'ｱ', 'ィ': 'ｨ', 'イ': 'ｲ', 'ゥ': 'ｩ', 'ウ': 'ｳ', 'ェ': 'ｪ', 'エ': 'ｴ', 'ォ': 'ｫ', 'オ': 'ｵ',
        'カ': 'ｶ', 'ガ': 'ｶﾞ', 'キ': 'ｷ', 'ギ': 'ｷﾞ', 'ク': 'ｸ', 'グ': 'ｸﾞ', 'ケ': 'ｹ', 'ゲ': 'ｹﾞ', 'コ': 'ｺ', 'ゴ': 'ｺﾞ',
        'サ': 'ｻ', 'ザ': 'ｻﾞ', 'シ': 'ｼ', 'ジ': 'ｼﾞ', 'ス': 'ｽ', 'ズ': 'ｽﾞ', 'セ': 'ｾ', 'ゼ': 'ｾﾞ', 'ソ': 'ｿ', 'ゾ': 'ｿﾞ',
        'タ': 'ﾀ', 'ダ': 'ﾀﾞ', 'チ': 'ﾁ', 'ヂ': 'ﾁﾞ', 'ッ': 'ｯ', 'ツ': 'ﾂ', 'ヅ': 'ﾂﾞ', 'テ': 'ﾃ', 'デ': 'ﾃﾞ', 'ト': 'ﾄ', 'ド': 'ﾄﾞ',
        'ナ': 'ﾅ', 'ニ': 'ﾆ', 'ヌ': 'ﾇ', 'ネ': 'ﾈ', 'ノ': 'ﾉ',
        'ハ': 'ﾊ', 'バ': 'ﾊﾞ', 'パ': 'ﾊﾟ', 'ヒ': 'ﾋ', 'ビ': 'ﾋﾞ', 'ピ': 'ﾋﾟ', 'フ': 'ﾌ', 'ブ': 'ﾌﾞ', 'プ': 'ﾌﾟ', 'ヘ': 'ﾍ', 'ベ': 'ﾍﾞ', 'ペ': 'ﾍﾟ', 'ホ': 'ﾎ', 'ボ': 'ﾎﾞ', 'ポ': 'ﾎﾟ',
        'マ': 'ﾏ', 'ミ': 'ﾐ', 'ム': 'ﾑ', 'メ': 'ﾒ', 'モ': 'ﾓ',
        'ャ': 'ｬ', 'ヤ': 'ﾔ', 'ュ': 'ｭ', 'ユ': 'ﾕ', 'ョ': 'ｮ', 'ヨ': 'ﾖ',
        'ラ': 'ﾗ', 'リ': 'ﾘ', 'ル': 'ﾙ', 'レ': 'ﾚ', 'ロ': 'ﾛ',
        'ヮ': 'ヮ', 'ワ': 'ﾜ', 'ヰ': 'ヰ', 'ヱ': 'ｴ', 'ヲ': 'ｦ', 'ン': 'ﾝ',
        'ヴ': 'ｳﾞ', '（' : '(', '）' : ')', 'ー' : 'ｰ',
    };
    var changeStr = '';
    for (var i = 0; i < str.length; i++) {
        var char = str.charAt(i);
        var changeChar = map[char];
        if (changeChar) {
            changeStr += changeChar;
        } else {
            changeStr += char;
        }
    }
    return changeStr;
}