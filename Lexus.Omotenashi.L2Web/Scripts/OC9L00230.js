/**
 * @fileoverview ご用命/申し送り/留意事項編集部品で利用するJavaScript
 */
OC9L00230 = function () { };

/**
 * ご用命リスト
 */
OC9L00230.goyomeiList = new Array();

/**
 * 申し送りリスト
 */
OC9L00230.transferOfList = new Array();

/**
 * 留意事項リスト
 */
OC9L00230.cautionList = new Array();

/**
 * 重要メモリスト
 */
OC9L00230.ZyuyoMemoList = new Array();

/**
 * 編集用のリスト
 */
OC9L00230.editList = new Array();

/**
 * マスタ編集用のリスト
 */
OC9L00230.editMasterList = new Array();

/**
 * マスタ表示編集用のリスト
 */
OC9L00230.displayEditMasterList = new Array();

/**
 * 今日の日付
 */
OC9L00230.today = "";

/**
 * 期間選択部品
 */
OC9L00230.Calendar =
    '<div class="period">' +
    "  <select>" +
    '    <option value="10">今回のみ</option>' +
    '    <option value="30">毎回</option>' +
    "  </select>" +
    '  <input type="hidden" class="detail-picker"/>' +
    "</div>";

/**
 * カレンダーアイコンのパス
 */
OC9L00230.calendarIconPath = "/Image/OC9L00230_calendar.png";

/**
 * 留意事項マスター表示用
 */
OC9L00230.DisplayCautionMasterList = new Array();

/**
 * メモマスター表示用
 */
OC9L00230.displayTransferOfMaster = new Array();

/**
 * カレンダーから受け取った日付を"yy’MM/dd"の形に変更します
 * @param {string} date - 日付(yyyyMMdd または yyyy/MM/dd)
 */
OC9L00230.DateFormat = function (date) {
    if (date) {
        if (date.length == 8) {
            return (
                date.substr(2, 2) + "’" + date.substr(4, 2) + "/" + date.substr(6, 2)
            );
        } else {
            var dates = date.split("/");
            return dates[0].substr(2, 2) + "’" + dates[1] + "/" + dates[2];
        }
    }
};

/**
 * 日付のフォーマットを"yyyy/MM/dd"に変更します
 * @param {string} data - 日付(yyyy/MM/dd hh mm ss)
 */
OC9L00230.getDateOnly = function (data) {
    if (data) {
        // Dateオブジェクトに変換
        let dateObj = new Date(data);

        // yyyy/MM/dd 形式にフォーマット
        let formattedDate =
            dateObj.getFullYear() +
            "/" +
            ("0" + (dateObj.getMonth() + 1)).slice(-2) +
            "/" +
            ("0" + dateObj.getDate()).slice(-2);

        return formattedDate;
    }
};

/**
 * 重要メモ編集ボタン表示フラグ
 */
OC9L00230.zyuyoMemoEditDisplayFlg = false;

/**
 * 重要メモのレコードIDを含んだ次期J画面のURL
 */
OC9L00230.zyuyoMemoRecordJikiJUrl = "";

/**
 * データを設定します。
 * @param {Object} data - データ
 */
OC9L00230.setData = function (data) {
    var date = new Date();
    OC9L00230.today =
        date.getFullYear() +
        "/" +
        ("0" + (Number(date.getMonth()) + 1)).slice(-2) +
        "/" +
        ("0" + date.getDate()).slice(-2);
    OC9L00230.goyomeiList = data.GoyomeiList;
    OC9L00230.transferOfList = data.TransferOfList;
    OC9L00230.cautionList = data.CautionList;
    OC9L00230.ZyuyoMemoList = data.ZyuyoMemoModelList;
    OC9L00230.zyuyoMemoEditDisplayFlg =
        data.JikiJRenkeiKbn === "1" && data.JikiJErrorMessage === "" ? true : false;
    OC9L00230.zyuyoMemoRecordJikiJUrl = data.ZyuyoMemoRecordJikiJUrl;
    OC9L00230.setGoyomeiMaster(OC9L00230.goyomeiList.GoyomeiMasterList);
    OC9L00230.setGoyomei(OC9L00230.goyomeiList.GoyomeiList);
    OC9L00230.setGoyomeiView(OC9L00230.goyomeiList.GoyomeiViewList);
    OC9L00230.displayTransferOfMaster = JSON.parse(
        JSON.stringify(OC9L00230.transferOfList.TransferOfMasterList)
    );
    OC9L00230.setTransferOfMaster(OC9L00230.displayTransferOfMaster);
    OC9L00230.setTransferOf(OC9L00230.transferOfList.TransferOfList);
    OC9L00230.DisplayCautionMasterList = JSON.parse(
        JSON.stringify(OC9L00230.cautionList.CautionMasterList)
    );
    OC9L00230.setCautionMaster(OC9L00230.DisplayCautionMasterList);
    OC9L00230.setCaution(OC9L00230.cautionList.CautionList);
    OC9L00230.setZyuyo(
        OC9L00230.ZyuyoMemoList.ZyuyoMemoModelList,
        OC9L00230.zyuyoMemoEditDisplayFlg
    );

    if (data.JikiJRenkeiKbn === "1" && data.JikiJErrorMessage !== "") {
        OC9L00230.confirmDialog("読込に失敗", data.JikiJErrorMessage);
    }
};

/**
 * 重要メモを設定します。
 * @param {Object} data - データ
 */
OC9L00230.setZyuyoMemoData = function (data) {
    OC9L00230.ZyuyoMemoList = data.ZyuyoMemoModelList;
    OC9L00230.zyuyoMemoEditDisplayFlg =
        data.JikiJRenkeiKbn === "1" && data.JikiJErrorMessage === "" ? true : false;
    OC9L00230.zyuyoMemoRecordJikiJUrl = data.ZyuyoMemoRecordJikiJUrl;
    OC9L00230.setZyuyo(
        OC9L00230.ZyuyoMemoList.ZyuyoMemoModelList,
        OC9L00230.zyuyoMemoEditDisplayFlg
    );
    if (data.JikiJRenkeiKbn === "1" && data.JikiJErrorMessage !== "") {
        OC9L00230.confirmDialog("読込に失敗", data.JikiJErrorMessage);
    }
};

/**
 * ご用命を作成します。
 */
OC9L00230.createGoyomei = function () {
    var text = $.trim($(".edit-text").val());
    if (text && text.length <= 1000) {
        var model = new Object();
        var index = $(".OC9L00230-pop #OC9L00230-pop-free-ul li").length;
        var text = $(".edit-text").val();
        $(".edit-text").val("");
        model.CdGymelist = "0";
        model.CdRtuke = "0";
        model.CdGoyomei = "0";
        model.MjValue = text;
        model.KbDelete = "0";
        model.KbSmb = "0";
        OC9L00230.editList.push(model);
        $("#OC9L00230-pop-free-ul").append("<li></li>");
        $(".OC9L00230-pop li")
            .filter(":last")
            .append(
                '<label><input class="settingChkBox" type="checkbox" value="' +
                index +
                '" checked="checked"/>' +
                escapeHTML(text) +
                "</label>"
            );
    }
};

/**
 * 申し送りを作成します。
 */
OC9L00230.createTransferOf = function () {
    var text = $.trim($(".edit-text").val());
    if (text && text.length <= 20) {
        var model = new Object();
        var index = $(".OC9L00230-pop #OC9L00230-pop-free-ul li").length;
        // var code = $('.OC9L00230-pop .edit select').val();
        var code = "10"; // 今回のみ固定
        $(".edit-text").val("");
        model.CdMsoklist = "0";
        model.MjValue = text;
        model.KbTuti = code;
        if (code == "20") {
            model.DdTutied = $(".OC9L00230-pop .edit .detail-picker").val();
        } else {
            model.DdTutied = "";
        }
        model.KbDelete = "0";
        model.CdRtuke = "0";
        model.KbEdit = "0";
        model.DtSakusei = "";

        $("#OC9L00230-pop-free-ul").empty();
        OC9L00230.editList.unshift(model);
        $.each(OC9L00230.editList, function (index, model) {
            if (model.MjValue !== "") {
                var checked = "";
                if (model.KbDelete == "0") {
                    checked = ' checked="checked"';
                }
                $("#OC9L00230-pop-free-ul").append("<li></li>");
                $(".OC9L00230-pop li")
                    .filter(":last")
                    .append(
                        `<label><input class="settingChkBox" type="checkbox" value="${index}" ${checked} /><input id="edit-memo-${index}" class="memo-edit-text" value="${model.MjValue || ""
                        }" type="text" maxLength="20" /></label>`
                    ); //.append(OC9L00230.Calendar);
                if (model.KbTuti == "20") {
                    $(".OC9L00230-pop li")
                        .filter(":last")
                        .find("select")
                        .append(
                            $("<option>").val("20").text(OC9L00230.DateFormat(model.DdTutied))
                        );
                }
                $(".OC9L00230-pop li").filter(":last").find("select").val(model.KbTuti);
            }
        });
        // $('.OC9L00230-pop .edit .edit-text').after(OC9L00230.Calendar);
        OC9L00230.setUpCalendar();
    }
};

/**
 * 留意事項を作成します。
 */
OC9L00230.createCaution = function () {
    var text = $.trim($(".edit-text").val());
    if (text && text.length <= 20) {
        var model = new Object();
        var index = $(".OC9L00230-pop #OC9L00230-pop-free-ul li").length;
        $(".edit-text").val("");
        model.CdRyui = "0";
        model.MjRyuui = text;
        model.DtSakusei = "";
        model.KbDelete = "0";
        model.KbEdit = "0";

        $("#OC9L00230-pop-free-ul").empty();
        OC9L00230.editList.unshift(model);
        $.each(OC9L00230.editList, function (index, model) {
            if (model.MjRyuui !== "") {
                var checked = "";
                if (model.KbDelete == "0") {
                    checked = ' checked="checked"';
                }
                $("#OC9L00230-pop-free-ul").append("<li></li>");
                $(".OC9L00230-pop li")
                    .filter(":last")
                    .append(
                        `<label><input class="settingChkBox" type="checkbox" value="${index}" ${checked} /><input id="edit-ryuui-${index}" class="memo-edit-text" value="${model.MjRyuui || ""
                        }" type="text" maxLength="20" /></label>`
                    );
            }
        });
    }
};

/**
 * 動的に作った期間選択部品にイベントを設定します
 */
OC9L00230.setUpCalendar = function () {
    // 詳細画面用のカレンダー
    $(".detail-picker").datepicker({
        dateFormat: "yymmdd",
        showWeek: false,
        showMonth: false,
        showOn: "button",
        buttonImageOnly: true,
        buttonImage: OC9L00230.calendarIconPath,
        buttonText: "",
    });

    // カレンダー選択後の処理
    $(".detail-picker").unbind("change");
    $(".detail-picker").change(function () {
        $(this).parent().find('select option[value="20"]').remove();
        $(this)
            .parent()
            .find("select")
            .append(
                $("<option>")
                    .val("20")
                    .text(OC9L00230.DateFormat($(this).val()))
            );
        $(this).parent().find("select").val("20");
        $(this).parent().find("select").change();
    });

    // セレクトボックスの処理
    $(".OC9L00230-pop li select").unbind("change");
    $(".OC9L00230-pop li select").change(function () {
        var index = $(this).parent().parent().find('input[type="checkbox"]').val();
        var code = $(this).val();
        var date = $(this).parent().find(".detail-picker").val();
        var id = $(this).parents("ul")[0].id;
        if (id == "OC9L00230-pop-free-ul") {
            OC9L00230.editList[index].KbTuti = code;
            if (code == "20") {
                OC9L00230.editList[index].DdTutied = date;
            } else {
                OC9L00230.editList[index].DdTutied = "";
            }
            OC9L00230.editList[index].KbEdit = "1";
        } else {
            OC9L00230.editMasterList[index].KbTuti = code;
            if (code == "20") {
                OC9L00230.editMasterList[index].DdTutied = date;
            } else {
                OC9L00230.editMasterList[index].DdTutied = "";
            }
            OC9L00230.editMasterList[index].KbEdit = "1";
        }
    });
};

/**
 * 動的に作ったチェックボックスにイベントを設定します
 */
OC9L00230.setUpCheckbox = function () {
    $('.OC9L00230-pop li input[type="checkbox"]').unbind("change");
    $('.OC9L00230-pop li input[type="checkbox"]').change(function () {
        var index = $(this).val();
        var displeyIndex;
        var text = $(this).closest("label").text();
        var id = $(this).parents("ul")[0].id;
        if ($(this).prop("checked")) {
            if (id == "OC9L00230-pop-free-ul") {
                OC9L00230.editList[index].KbDelete = "0";
            } else {
                OC9L00230.editMasterList[index].KbSelect = "1";
                $.each(OC9L00230.displayEditMasterList, function (modelNumber, model) {
                    if (text === model.MjValue) {
                        displeyIndex = modelNumber;
                    }
                });
                OC9L00230.displayEditMasterList[displeyIndex].KbSelect = "1";
                const date = new Date();
                // 現在の日付と時刻を取得
                const today =
                    date.getFullYear() +
                    "/" +
                    ("0" + (Number(date.getMonth()) + 1)).slice(-2) +
                    "/" +
                    ("0" + date.getDate()).slice(-2) +
                    " " +
                    ("0" + date.getHours()).slice(-2) +
                    ":" +
                    ("0" + date.getMinutes()).slice(-2) +
                    ":" +
                    ("0" + date.getSeconds()).slice(-2);
                OC9L00230.displayEditMasterList[displeyIndex].DtSakusei = today;
                OC9L00230.editMasterList[index].DtSakusei = today;
                OC9L00230.editMasterList[index].DtKosin = today;
            }
        } else {
            if (id == "OC9L00230-pop-free-ul") {
                OC9L00230.editList[index].KbDelete = "1";
            } else {
                OC9L00230.editMasterList[index].KbSelect = "0";
                $.each(OC9L00230.displayEditMasterList, function (modelNumber, model) {
                    if (text === model.MjValue) {
                        displeyIndex = modelNumber;
                    }
                });
                OC9L00230.displayEditMasterList[displeyIndex].KbSelect = "0";
                OC9L00230.displayEditMasterList[displeyIndex].DtSakusei = null;
            }
        }
    });
};

/**
 * ご用命マスタリストを表示部分にセットします
 * @param {Array} modelList - ご用命リスト
 */
OC9L00230.setGoyomeiMaster = function (modelList) {
    //$('.detailsbox-order02 li').remove();
    //$.each(modelList, function (index, model) {
    //    if (model.KbSelect == '1' && model.MjValue) {
    //        $('.detailsbox-order02 ul').append('<li>・' + model.MjValue + '</li>');
    //    }
    //});
};

/**
 * ご用命リストを表示部分にセットします
 * @param {Array} modelList - ご用命リスト
 */
OC9L00230.setGoyomei = function (modelList) {
    //$.each(modelList, function (index, model) {
    //    if (model.KbDelete == '0' && model.MjValue) {
    //        $('.detailsbox-order02 ul').append('<li>・' + model.MjValue + '</li>');
    //    }
    //});
};

/**
 * ご用命マスタリスト及びご用命リストを表示部分にセットします
 * @param {Array} modelList - ご用命リスト
 */
OC9L00230.setGoyomeiView = function (modelList) {
    $(".detailsbox-order02 li").remove();
    $.each(modelList, function (index, model) {
        if (model.KbDelete == "0" && model.MjValue) {
            $(".detailsbox-order02 ul").append(
                "<li>・" + escapeHTML(model.MjValue) + "</li>"
            );
        }
    });
};

/**
 * ご用命表示リストを更新します
 * @param {Array} viewList - ご用命表示リスト
 * @param {Array} masterList - ご用命マスタリスト
 * @param {Array} modelList - ご用命リスト
 */
OC9L00230.updateGoyomeiView = function (viewList, masterList, modelList) {
    // 今回追加されたフリー入力情報を削除
    var freeStartIndex = -1;
    $.each(viewList, function (viewIndex, viewModel) {
        if (viewModel.CdGymelist == "0" && viewModel.CdGoyomei == 0) {
            freeStartIndex = viewIndex;
            return false;
        }
    });
    if (freeStartIndex > 0) {
        viewList.splice(freeStartIndex, viewList.length - freeStartIndex);
    }

    $.each(masterList, function (index, masterModel) {
        var findFlg = false;
        $.each(viewList, function (viewIndex, viewModel) {
            if (masterModel.CdGoyomei == viewModel.CdGoyomei) {
                findFlg = true;
                if (masterModel.KbSelect == "1") {
                    viewModel.KbDelete = 0; // 選択されていたら削除フラグOFF
                } else {
                    viewModel.KbDelete = 1; // 選択されていなかったら削除フラグON
                }
                return false; // break の代わり
            }
        });

        if (masterModel.KbSelect == "1" && findFlg === false) {
            var addModel = new Object();
            addModel.CdGymelist = "0";
            addModel.CdRtuke = "0";
            addModel.CdGoyomei = masterModel.CdGoyomei;
            addModel.MjValue = masterModel.MjValue;
            addModel.KbDelete = "0";
            addModel.KbSmb = "0";
            viewList.push(addModel);
        }
    });

    $.each(modelList, function (index, model) {
        // SMBはスルー
        if (model.KbSmb == "1") {
            return true; // continue の代わり
        }

        if (model.CdGymelist != "0") {
            $.each(viewList, function (viewIndex, viewModel) {
                if (model.CdGymelist == viewModel.CdGymelist) {
                    findFlg = true;
                    viewModel.KbDelete = model.KbDelete;
                    return false; // break の代わり
                }
            });
        } else {
            if (model.KbDelete == 0) {
                var addModel = new Object();
                addModel.CdGymelist = "0";
                addModel.CdRtuke = "0";
                addModel.CdGoyomei = "0";
                addModel.MjValue = model.MjValue;
                addModel.KbDelete = "0";
                addModel.KbSmb = "0";
                viewList.push(addModel);
            }
        }
    });
};

/**
 * 申し送りマスタリストを表示部分にセットします
 * @param {Array} modelList - 申し送りリスト
 */
OC9L00230.setTransferOfMaster = function (modelList) {
    if (modelList != null) {
        // 降順にソート
        modelList.sort(function (a, b) {
            var dateA = new Date(a.DtSakusei);
            var dateB = new Date(b.DtSakusei);
            return dateB - dateA;
        })
    }
    $(".detailsbox-acceptance02 li").remove();
    $.each(modelList, function (index, model) {
        if (model.CdMsoklist == "0") {
            model.DtSakusei = OC9L00230.today;
        }
        if (model.KbSelect == "1" && model.MjValue) {
            $(".detailsbox-acceptance02 ul").append(
                "<li>・" + escapeHTML(model.MjValue) + "</li>"
            );
            //if (model.KbTuti == '10') {
            //    $('.detailsbox-acceptance02 ul').append('<li>今回のみ</li>');
            //} else if (model.KbTuti == '20') {
            //    $('.detailsbox-acceptance02 ul').append('<li>～' + OC9L00230.DateFormat(model.DdTutied) + '</li>');
            //} else if (model.KbTuti == '30') {
            //    $('.detailsbox-acceptance02 ul').append('<li>' + OC9L00230.DateFormat(model.DtSakusei) + '～</li>');
            //}
        }
    });
};

/**
 * 申し送りリストを表示部分にセットします
 * @param {Array} modelList - 申し送りリスト
 */
OC9L00230.setTransferOf = function (modelList) {
    if (modelList != null) {
        // 降順にソート
        modelList.sort(function (a, b) {
            var dateA = new Date(a.DtKosin);
            var dateB = new Date(b.DtKosin);
            return dateB - dateA;
        })
    }
    $.each(modelList, function (index, model) {
        if (model.KbDelete == "0" && model.MjValue) {
            $(".detailsbox-acceptance02 ul").append(
                "<li>・" + escapeHTML(model.MjValue) + "</li>"
            );
            //if (model.KbTuti == '10') {
            //  $('.detailsbox-acceptance02 ul').append('<li>今回のみ</li>');
            //} else if (model.KbTuti == '20') {
            //  $('.detailsbox-acceptance02 ul').append('<li>～' + OC9L00230.DateFormat(model.DdTutied) + '</li>');
            //} else if (model.KbTuti == '30') {
            //  $('.detailsbox-acceptance02 ul').append('<li>' + OC9L00230.DateFormat(model.DtSakusei) + '～</li>');
            //}
        }
    });
};

/**
 * 留意事項マスタリストを表示部分にセットします
 * @param {Array} modelList - 留意事項リスト
 */
OC9L00230.setCautionMaster = function (modelList) {
    // 降順にソート
    modelList.sort(function (a, b) {
        var dateA = new Date(a.DtSakusei);
        var dateB = new Date(b.DtSakusei);
        return dateB - dateA;
    });
    $(".detailsbox-attention03 li").remove();
    $.each(modelList, function (index, model) {
        if (model.KbSelect == "1" && model.MjValue) {
            $(".detailsbox-attention03 ul").append(
                "<li>・" + escapeHTML(model.MjValue) + "</li>"
            );
            $(".detailsbox-attention03 ul").append(
                "<li>" +
                OC9L00230.DateFormat(OC9L00230.getDateOnly(model.DtSakusei)) +
                "</li>"
            );
        }
    });
};

/**
 * 留意事項リストを表示部分にセットします
 * @param {Array} modelList - 留意事項リスト
 */
OC9L00230.setCaution = function (modelList) {
    // 降順にソート
    modelList.sort(function (a, b) {
        var dateA = new Date(a.DtKosin);
        var dateB = new Date(b.DtKosin);
        return dateB - dateA;
    });
    $.each(modelList, function (index, model) {
        if (model.KbDelete == "0" && model.MjRyuui) {
            $(".detailsbox-attention03 ul").append(
                "<li>・" + escapeHTML(model.MjRyuui) + "</li>"
            );
            $(".detailsbox-attention03 ul").append(
                "<li>" +
                OC9L00230.DateFormat(OC9L00230.getDateOnly(model.DtKosin)) +
                "</li>"
            );
        }
    });
};

/**
 * ウィンドウのフォーカス監視用のタイマーID
 * @type {number}
 */
let intervalId;

/**
 * 重要メモ リストを表示部分にセットします
 * @param {Array} modelList - 重要メモリスト
 * @param {boolean} ZyuyoMemoEditDisplayFlg - 重要メモ編集ボタン表示フラグ
 */
OC9L00230.setZyuyo = function (modelList, zyuyoMemoEditDisplayFlg) {
    $(".countmemo2").remove();
    $(".countmemo3").remove();
    $(".detailsbox-attention04 li").remove();
    $("#infoIconemo").append(
        '<div class="countmemo2">全' + modelList.length + "件<div>"
    );
    $("#OC9L00230-ZyuyoMemoEdit").remove();
    if (zyuyoMemoEditDisplayFlg) {
        $(
            '<input class="OC9L00230-ZyuyoMemoEdit" id="OC9L00230-ZyuyoMemoEdit" type="button" value="編集" />'
        ).appendTo("#infoIconemo");
    }
    $("#OC9L00230-ZyuyoMemoEdit").on("click", function () {
        var width = screen.width;
        var height = screen.height;
        var size = "width=" + width + ",height=" + height + ",top=0,left=0";
        window.open(OC9L00230.zyuyoMemoRecordJikiJUrl, "_blank", size);

        intervalId = setInterval(() => {
            if (document.hasFocus()) {
                // フォーカスが戻った際の処理（画面を更新する）
                if (location.href.indexOf("SC9L00227") !== -1) {
                    SC9L00227.loadZyuyoMemo(
                        SC9L00227.kaisyaCd,
                        SC9L00227.tenpoCd,
                        SC9L00227.cstmrCd
                    );
                } else if (location.href.indexOf("SC9L00228") !== -1) {
                    SC9L00228.loadZyuyoMemo(
                        SC9L00228.kaisyaCd,
                        SC9L00228.tenpoCd,
                        SC9L00228.cstmrCd
                    );
                } else if (location.href.indexOf("SC9L00243") !== -1) {
                    SC9L00243.loadZyuyoMemo(SC9L00243.cstmrCd);
                } else if (location.href.indexOf("SC9L09812") !== -1) {
                    SC9L09812.loadZyuyoMemo(
                        SC9L09812.kaisyaCd,
                        SC9L09812.tenpoCd,
                        SC9L09812.cstmrCd
                    );
                }
                clearInterval(intervalId);
            }
        }, 1000); // 1秒ごとにフォーカス状態をチェック
    });

    if (modelList.length > 1) {
        $("#infoIconemo").append(
            '<div class="countmemo3"><div class="countmemofont">履歴</div></div>'
        );
        if (zyuyoMemoEditDisplayFlg) {
            $(".countmemo3").css("margin-left", "0px");
        }
    }
    if (modelList.length > 0) {
        $.each(modelList, function (index, model) {
            if (model.MjZyuyoMem) {
                $(".detailsbox-attention04 ul").append(
                    "<li>・" + escapeHTML(model.MjZyuyoMem) + "</li>"
                );
            }
            if (model.JymtkyMd) {
                $(".detailsbox-attention04 ul").append(
                    "<li>" + OC9L00230.DateFormat(model.JymtkyMd) + "</li>"
                );
            } else {
                $(".detailsbox-attention04 ul").append(
                    "<li>" + OC9L00230.DateFormat(OC9L00230.today) + "</li>"
                );
            }
            return false; //break
        });
    }
};

/**
 * 編集画面を表示します
 */
OC9L00230.showPop = function () {
    $(".detailsbox-order02").hide();
    $(".detailsbox-acceptance02").hide();
    $(".detailsbox-attention03").hide();
    $(".OC9L00230-pop").show();
    $(".edit-text").focus();
};

/**
 * 編集画面を非表示にします
 */
OC9L00230.hidePop = function () {
    $(".detailsbox-order02").show();
    $(".detailsbox-acceptance02").show();
    $(".detailsbox-attention03").show();
    $(".OC9L00230-pop").hide();
};

// jQuery
$(function () {
    // ご用命の編集画面表示
    $(".detailsbox-order02 ul").click(function () {
        if (OC9L00230.goyomeiList.EditMode == 0) {
            return;
        }
        OC9L00230.editList = JSON.parse(
            JSON.stringify(OC9L00230.goyomeiList.GoyomeiList)
        );
        $(".OC9L00230-pop li").remove();
        $(".edit-text").val("");

        $("#OC9L00230-transfer-func-setting").css("display", "none");

        // マスターの内容を表示
        OC9L00230.editMasterList = JSON.parse(
            JSON.stringify(OC9L00230.goyomeiList.GoyomeiMasterList)
        );
        $.each(OC9L00230.editMasterList, function (index, model) {
            var checked = "";
            if (model.KbSelect == "1") {
                checked = ' checked="checked"';
            }
            $("#OC9L00230-pop-choice-ul").append("<li></li>");
            $(".OC9L00230-pop li")
                .filter(":last")
                .append(
                    '<label><input class="settingChkBox" type="checkbox" value="' +
                    index +
                    '"' +
                    checked +
                    "/>" +
                    escapeHTML(model.MjText || "") +
                    "</label>"
                );
        });
        // リストの内容を表示
        $.each(OC9L00230.editList, function (index, model) {
            var checked = "";
            var disable = "";
            if (model.KbDelete == "0") {
                checked = ' checked="checked"';
            }
            if (model.KbSmb == "1") {
                disable = ' disabled="disabled"';
            }
            $(".OC9L00230-pop ul").append("<li></li>");
            $(".OC9L00230-pop li")
                .filter(":last")
                .append(
                    '<label><input class="settingChkBox" type="checkbox" value="' +
                    index +
                    '"' +
                    checked +
                    disable +
                    "/>" +
                    escapeHTML(model.MjValue || "") +
                    "</label>"
                );
        });
        OC9L00230.setUpCheckbox();
        $(".OC9L00230-pop .tit").text("ご用命");
        $(".OC9L00230-pop .tit").addClass("infoIconMaintenance");
        $(".OC9L00230-pop .tit").removeClass("infoIconShin");
        $(".OC9L00230-pop .tit").removeClass("infoIcon");
        $(".OC9L00230-pop .tit").removeClass("infoIconMemo");
        $(".OC9L00230-pop .edit-text").attr("maxlength", "1000");
        $(".OC9L00230-pop .period").hide();
        // 追加ボタン
        $(".next").unbind("click");
        $(".next").click(function () {
            OC9L00230.createGoyomei();
            OC9L00230.setUpCheckbox();
            $(".edit-text").focus();
        });
        // 登録
        $(".OC9L00230-commit").unbind("click");
        $(".OC9L00230-commit").click(function () {
            if ($(".edit-text").val()) {
                OC9L00230.createGoyomei();
                OC9L00230.setUpCheckbox();
                $(".edit-text").focus();
            }

            OC9L00230.goyomeiList.GoyomeiMasterList = JSON.parse(
                JSON.stringify(OC9L00230.editMasterList)
            );
            OC9L00230.setGoyomeiMaster(OC9L00230.goyomeiList.GoyomeiMasterList);
            OC9L00230.goyomeiList.GoyomeiList = JSON.parse(
                JSON.stringify(OC9L00230.editList)
            );
            OC9L00230.setGoyomei(OC9L00230.goyomeiList.GoyomeiList);
            OC9L00230.updateGoyomeiView(
                OC9L00230.goyomeiList.GoyomeiViewList,
                OC9L00230.goyomeiList.GoyomeiMasterList,
                OC9L00230.goyomeiList.GoyomeiList
            );
            OC9L00230.setGoyomeiView(OC9L00230.goyomeiList.GoyomeiViewList);
            OC9L00230.hidePop();
        });
        OC9L00230.showPop();
    });

    // 申し送りの編集画面表示
    $(".detailsbox-acceptance02 ul").click(function () {
        if (OC9L00230.transferOfList.EditMode == 0) {
            return;
        }
        OC9L00230.editList = JSON.parse(
            JSON.stringify(OC9L00230.transferOfList.TransferOfList)
        );
        $(".OC9L00230-pop li").remove();
        $(".edit-text").val("");
        $("#OC9L00230-transfer-func-setting").css("display", "block");

        // マスターの内容を表示
        OC9L00230.editMasterList = JSON.parse(
            JSON.stringify(OC9L00230.transferOfList.TransferOfMasterList)
        );
        OC9L00230.displayEditMasterList = JSON.parse(
            JSON.stringify(OC9L00230.displayTransferOfMaster)
        );
        $.each(OC9L00230.editMasterList, function (index, model) {
            var checked = "";
            if (model.KbSelect == "1") {
                checked = ' checked="checked"';
            }

            if (model.FgFuncSetting == "1") {
                $("#OC9L00230-func-setting-ul").append(
                    '<li style="padding-left:31px;"></li>'
                );
                $(".OC9L00230-pop li")
                    .filter(":last")
                    .append(
                        '<label style="position: relative;"><input class="settingChkBox2" type="checkbox" value="' +
                        index +
                        '"' +
                        checked +
                        '/><span class="image"></span>' +
                        escapeHTML(model.MjText || "") +
                        "</label>"
                    );
                if (model.KbTuti == "20") {
                    $(".OC9L00230-pop li")
                        .filter(":last")
                        .find("select")
                        .append(
                            $("<option>").val("20").text(OC9L00230.DateFormat(model.DdTutied))
                        );
                }
                $(".OC9L00230-pop li").filter(":last").find("select").val(model.KbTuti);
            } else {
                $("#OC9L00230-pop-choice-ul").append("<li></li>");
                $(".OC9L00230-pop li")
                    .filter(":last")
                    .append(
                        '<label><input class="settingChkBox" type="checkbox" value="' +
                        index +
                        '"' +
                        checked +
                        "/>" +
                        escapeHTML(model.MjText || "") +
                        "</label>"
                    ); //.append(OC9L00230.Calendar);
                if (model.KbTuti == "20") {
                    $(".OC9L00230-pop li")
                        .filter(":last")
                        .find("select")
                        .append(
                            $("<option>").val("20").text(OC9L00230.DateFormat(model.DdTutied))
                        );
                }
                $(".OC9L00230-pop li").filter(":last").find("select").val(model.KbTuti);
            }
        });

        // リストの内容を表示
        $.each(OC9L00230.editList, function (index, model) {
            if (model.MjValue !== "") {
                var checked = "";
                if (model.KbDelete == "0") {
                    checked = ' checked="checked"';
                }
                $("#OC9L00230-pop-free-ul").append("<li></li>");
                $(".OC9L00230-pop li")
                    .filter(":last")
                    .append(
                        `<label><input class="settingChkBox" type="checkbox" value="${index}" ${checked} /><input id="edit-memo-${index}" class="memo-edit-text" value="${model.MjValue || ""
                        }" type="text" maxLength="20" /></label>`
                    ); //.append(OC9L00230.Calendar);
                if (model.KbTuti == "20") {
                    $(".OC9L00230-pop li")
                        .filter(":last")
                        .find("select")
                        .append(
                            $("<option>").val("20").text(OC9L00230.DateFormat(model.DdTutied))
                        );
                }
                $(".OC9L00230-pop li").filter(":last").find("select").val(model.KbTuti);
            }
        });
        OC9L00230.setUpCheckbox();
        $(".OC9L00230-pop .tit").text("メモ");
        $(".OC9L00230-pop .tit").removeClass("infoIconMaintenance");
        $(".OC9L00230-pop .tit").addClass("infoIconShin");
        $(".OC9L00230-pop .tit").removeClass("infoIcon");
        $(".OC9L00230-pop .tit").removeClass("infoIconemo");
        $(".OC9L00230-pop .edit-text").attr("maxlength", "20");
        $(".OC9L00230-pop .period").show();
        OC9L00230.setUpCalendar();
        // 追加ボタン
        $(".next").unbind("click");
        $(".next").click(function () {
            OC9L00230.createTransferOf();
            OC9L00230.setUpCheckbox();
            $(".edit-text").focus();
        });
        // 登録
        $(".OC9L00230-commit").unbind("click");
        $(".OC9L00230-commit").click(function () {
            if ($(".edit-text").val()) {
                OC9L00230.createTransferOf();
                OC9L00230.setUpCheckbox();
                $(".edit-text").focus();
            }

            // 入力内容をeditListに設定する
            OC9L00230.editList.map((model, index) => {
                const editText = $(`#edit-memo-${index}`).val();
                if ($(`#edit-memo-${index}`).val()) {
                    // 新規作成
                    if (model.DtSakusei === "") {
                        OC9L00230.editList[index].MjValue = editText;
                        const date = new Date();
                        //現在の日付と時刻を取得
                        const today =
                            date.getFullYear() +
                            "/" +
                            ("0" + (Number(date.getMonth()) + 1)).slice(-2) +
                            "/" +
                            ("0" + date.getDate()).slice(-2) +
                            " " +
                            ("0" + date.getHours()).slice(-2) +
                            ":" +
                            ("0" + date.getMinutes()).slice(-2) +
                            ":" +
                            ("0" + date.getSeconds()).slice(-2);
                        OC9L00230.editList[index].DtKosin = today;
                        OC9L00230.editList[index].DtSakusei = today;
                        // 編集あり
                    } else if (editText !== model.MjValue) {
                        OC9L00230.editList[index].MjValue = editText;
                        OC9L00230.editList[index].KbEdit = 1;
                        const date = new Date();
                        //現在の日付と時刻を取得
                        const today =
                            date.getFullYear() +
                            "/" +
                            ("0" + (Number(date.getMonth()) + 1)).slice(-2) +
                            "/" +
                            ("0" + date.getDate()).slice(-2) +
                            " " +
                            ("0" + date.getHours()).slice(-2) +
                            ":" +
                            ("0" + date.getMinutes()).slice(-2) +
                            ":" +
                            ("0" + date.getSeconds()).slice(-2);
                        OC9L00230.editList[index].DtKosin = today;
                    }
                } else {
                    OC9L00230.editList[index].MjValue = "";
                    OC9L00230.editList[index].KbDelete = 1;
                }
            });

            OC9L00230.transferOfList.TransferOfMasterList = JSON.parse(
                JSON.stringify(OC9L00230.editMasterList)
            );
            OC9L00230.displayTransferOfMaster = JSON.parse(
                JSON.stringify(OC9L00230.displayEditMasterList)
            );
            OC9L00230.setTransferOfMaster(OC9L00230.displayTransferOfMaster);
            OC9L00230.transferOfList.TransferOfList = JSON.parse(
                JSON.stringify(OC9L00230.editList)
            );
            OC9L00230.setTransferOf(OC9L00230.transferOfList.TransferOfList);
            OC9L00230.hidePop();
        });
        OC9L00230.showPop();
    });

    // 留意事項の編集画面表示
    $(".detailsbox-attention03 ul").click(function () {
        if (OC9L00230.cautionList.EditMode == 0) {
            return;
        }
        OC9L00230.editList = JSON.parse(
            JSON.stringify(OC9L00230.cautionList.CautionList)
        );
        $(".OC9L00230-pop li").remove();
        $(".edit-text").val("");
        $("#OC9L00230-transfer-func-setting").css("display", "none");

        // マスターの内容を表示
        OC9L00230.editMasterList = JSON.parse(
            JSON.stringify(OC9L00230.cautionList.CautionMasterList)
        );
        OC9L00230.displayEditMasterList = JSON.parse(
            JSON.stringify(OC9L00230.DisplayCautionMasterList)
        );
        $.each(OC9L00230.editMasterList, function (index, model) {
            var checked = "";
            if (model.KbSelect == "1") {
                checked = ' checked="checked"';
            }
            $("#OC9L00230-pop-choice-ul").append("<li></li>");
            $(".OC9L00230-pop li")
                .filter(":last")
                .append(
                    '<label><input class="settingChkBox" type="checkbox" value="' +
                    index +
                    '"' +
                    checked +
                    "/>" +
                    escapeHTML(model.MjText || "") +
                    "</label>"
                );
        });
        // リストの内容を表示
        $.each(OC9L00230.editList, function (index, model) {
            if (model.MjRyuui !== "") {
                var checked = "";
                if (model.KbDelete == "0") {
                    checked = ' checked="checked"';
                }
                $("#OC9L00230-pop-free-ul").append("<li></li>");
                $(".OC9L00230-pop li")
                    .filter(":last")
                    .append(
                        `<label><input class="settingChkBox" type="checkbox" value="${index}" ${checked} /><input id="edit-ryuui-${index}" class="memo-edit-text" value="${model.MjRyuui || ""
                        }" type="text" maxLength="20" /></label>`
                    );
            }
        });
        OC9L00230.setUpCheckbox();
        $(".OC9L00230-pop .tit").text("留意事項");
        $(".OC9L00230-pop .tit").removeClass("infoIconMaintenance");
        $(".OC9L00230-pop .tit").removeClass("infoIconShin");
        $(".OC9L00230-pop .tit").addClass("infoIcon");
        $(".OC9L00230-pop .tit").removeClass("infoIconemo");
        $(".OC9L00230-pop .edit-text").attr("maxlength", "20");
        $(".OC9L00230-pop .period").hide();
        // 追加ボタン
        $(".next").unbind("click");
        $(".next").click(function () {
            OC9L00230.createCaution();
            OC9L00230.setUpCheckbox();
            $(".edit-text").focus();
        });
        // 登録
        $(".OC9L00230-commit").unbind("click");
        $(".OC9L00230-commit").click(function () {
            if ($(".edit-text").val()) {
                OC9L00230.createCaution();
                OC9L00230.setUpCheckbox();
                $(".edit-text").focus();
            }

            // 入力内容をeditListに設定する
            OC9L00230.editList.map((model, index) => {
                const editText = $(`#edit-ryuui-${index}`).val();
                if ($(`#edit-ryuui-${index}`).val()) {
                    // 新規作成
                    if (model.DtSakusei === "") {
                        OC9L00230.editList[index].MjRyuui = editText;
                        OC9L00230.editList[index].CdRyui = Number(model.CdRyui);
                        const date = new Date();
                        //現在の日付と時刻を取得
                        const today =
                            date.getFullYear() +
                            "/" +
                            ("0" + (Number(date.getMonth()) + 1)).slice(-2) +
                            "/" +
                            ("0" + date.getDate()).slice(-2) +
                            " " +
                            ("0" + date.getHours()).slice(-2) +
                            ":" +
                            ("0" + date.getMinutes()).slice(-2) +
                            ":" +
                            ("0" + date.getSeconds()).slice(-2);
                        OC9L00230.editList[index].DtKosin = today;
                        OC9L00230.editList[index].DtSakusei = today;
                        // 編集あり
                    } else if (editText !== model.MjRyuui) {
                        OC9L00230.editList[index].MjRyuui = editText;
                        OC9L00230.editList[index].CdRyui = Number(model.CdRyui);
                        OC9L00230.editList[index].KbEdit = 1;
                        const date = new Date();
                        //現在の日付と時刻を取得
                        const today =
                            date.getFullYear() +
                            "/" +
                            ("0" + (Number(date.getMonth()) + 1)).slice(-2) +
                            "/" +
                            ("0" + date.getDate()).slice(-2) +
                            " " +
                            ("0" + date.getHours()).slice(-2) +
                            ":" +
                            ("0" + date.getMinutes()).slice(-2) +
                            ":" +
                            ("0" + date.getSeconds()).slice(-2);
                        OC9L00230.editList[index].DtKosin = today;
                    }
                } else {
                    OC9L00230.editList[index].MjRyuui = "";
                    OC9L00230.editList[index].CdRyui = Number(model.CdRyui);
                    OC9L00230.editList[index].KbDelete = 1;
                }
            });

            OC9L00230.cautionList.CautionMasterList = JSON.parse(
                JSON.stringify(OC9L00230.editMasterList)
            );
            OC9L00230.DisplayCautionMasterList = JSON.parse(
                JSON.stringify(OC9L00230.displayEditMasterList)
            );
            OC9L00230.setCautionMaster(OC9L00230.DisplayCautionMasterList);
            OC9L00230.cautionList.CautionList = JSON.parse(
                JSON.stringify(OC9L00230.editList)
            );
            OC9L00230.setCaution(OC9L00230.cautionList.CautionList);
            OC9L00230.hidePop();
        });
        OC9L00230.showPop();
    });

    // 重要メモの詳細画面表示
    $(".detailsbox-attention04 ul").click(function () {
        if (OC9L00230.ZyuyoMemoList.EditMode == 0) {
            return;
        }
        OC9L00230.editList = JSON.parse(
            JSON.stringify(OC9L00230.ZyuyoMemoList.ZyuyoMemoModelList)
        );
        $(".OC9L00230-pop li").hide();
        $(".OC9L00230-pop .edit").hide();
        $(".OC9L00230-free").hide();
        $("#OC9L00230-transfer-func-setting").css("display", "none");
        // リストの内容を表示
        if (OC9L00230.editList.length > 0) {
            $.each(OC9L00230.editList, function (index, model) {
                if (model.MjZyuyoMem) {
                    $("#OC9L00230-pop-free-ul").append(
                        '<li style="width:250px;float: left;">・' +
                        escapeHTML(model.MjZyuyoMem) +
                        "</li>"
                    );
                }
                if (model.JymtkyMd) {
                    $("#OC9L00230-pop-free-ul").append(
                        '<li style="float: left;width:129px">' +
                        OC9L00230.DateFormat(model.JymtkyMd) +
                        "</li>"
                    );
                } else {
                    $("#OC9L00230-pop-free-ul").append(
                        '<li style="float: left;width:129px;">' +
                        OC9L00230.DateFormat(OC9L00230.today) +
                        "</li>"
                    );
                }
            });
        }
        $(".OC9L00230-pop .tit").text("重要メモ");
        $(".OC9L00230-pop .tit").removeClass("infoIconMaintenance");
        $(".OC9L00230-pop .tit").removeClass("infoIconShin");
        $(".OC9L00230-pop .tit").removeClass("infoIcon");
        $(".OC9L00230-pop .tit").addClass("infoIconMemo");
        $(".OC9L00230-pop .edit-text").attr("maxlength", "20");
        $(".OC9L00230-pop .period").hide();
        $(".OC9L00230-commit").hide();
        OC9L00230.showPop();
    });
    // キャンセルボタン
    $(".OC9L00230-cancel").click(function () {
        $(".OC9L00230-pop li").show();
        $(".OC9L00230-pop .edit").show();
        $(".OC9L00230-free").show();
        $(".OC9L00230-commit").show();
        OC9L00230.hidePop();
    });
});

// htmlエスケープ
function escapeHTML(val) {
    return $("<div>").text(val).html();
}

/**
 * 確認ダイアログを表示します。
 * @param {string} title - タイトル
 * @param {string} message - メッセージ
 * @param {Object} okResponse - OK時に実行される処理
 * @param {Object} cancelResponse - Cancel時に実行される処理
 */
OC9L00230.confirmDialog = function (
    title,
    message,
    okResponse,
    cancelResponse
) {
    var dlg = $("<div>" + message + "</div>");
    var buttons;

    if (okResponse || cancelResponse) {
        buttons = [
            {
                text: "キャンセル",
                class: "confirm-cancel-button",
                click: function () {
                    $(this).dialog("close");
                    if (cancelResponse) {
                        cancelResponse();
                    }
                },
            },
            {
                text: "O K",
                class: "confirm-ok-button",
                click: function () {
                    $(this).dialog("close");
                    if (okResponse) {
                        okResponse();
                    }
                },
            },
        ];
    } else {
        buttons = [
            {
                text: "O K",
                class: "confirm-ok-button",
                click: function () {
                    $(this).dialog("close");
                },
            },
        ];
    }

    dlg.dialog({
        modal: true,
        overlay: { backgroundColor: "#000", opacity: "0.7" },
        draggable: true,
        title: title,
        closeText: "",
        height: 330,
        width: 620,
        buttons: buttons,
        open: function (event, ui) {
            $(".ui-dialog-titlebar-close").hide();
        },
    });
};
