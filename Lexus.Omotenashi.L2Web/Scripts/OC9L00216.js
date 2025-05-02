/**
 * @fileOverview 呈茶実績登録(L00216).
 */

/**
 * グローバル変数.
 */

/**
 * ドラムロールの1項目の高さ
 */
const ITEM_HEIGHT = 40;

OC9L00216 = function () {
}

/**
 * 呈茶実績画面のコントロールパスを設定する
 */
OC9L00216.setControllerPath = function (path) {
    OC9L00216.controllerPath = path;
}

/**
 * NoImageの顔画像パスを設定する
 */
OC9L00216.setNoImagePath = function (path) {
    OC9L00216.noImagePath = path;
}

/**
 * 呈茶実績画面のコントロールパス
 */
OC9L00216.controllerPath = '~/OC9L00216';

/**
 * 内部パラメータ
 */
OC9L00216.kaisyaCd = '';　　        　　/* 会社コード           */
OC9L00216.tenpoCd = '';   　　　        /* 店舗コード           */
OC9L00216.rttCd = -1;　　　         　  /* 来店通知ID           */
OC9L00216.teityaInfo = {};              /* 呈茶リスト */
OC9L00216.customerInfo = {};            /* 親画面から取得する顧客ごとの呈茶情報 */
OC9L00216.noImagePath = '';             /* NoImage顔画像パス */

/**
 * 定数
 */
OC9L00216.KB_TSIJI_CANCEL = "0";　　　　/* 呈茶キャンセル       */
OC9L00216.DRINK_NOT_NEED = "0";　　　　/* 呈茶不要のドリンクID */
OC9L00216.KB_THUYO_NONE = "1";          /* 呈茶不要            */
OC9L00216.KB_THUYO_DONE = "0";          /* 呈茶必要            */

/* 
 * メイン処理         
 */
OC9L00216.Load = function () {

    /* パラメータ登録 */
    var query = getUrlVars();
    OC9L00216.kaisyaCd = query.cdkaisya;
    OC9L00216.tenpoCd = query.cdtenpo;

    /* 呈茶リストのセット(Load時にはまだテーブルリストがないため遅延) */
    setTimeout(function () {

        // 顧客ごとの呈茶情報を取得
        OC9L00216.customerInfo = OC9L00216.Get();

        // ドリンクマスタ取得
        OC9L00216.GetTeitya();

    }, 10);

    return false;
};

/*
 * 顧客ごとの呈茶情報を親画面から取得する
 */
OC9L00216.Get = function () {

    /* 親画面から顧客の呈茶情報を取得 */
    var customerInfo = parent.GetCustomerList();

    return customerInfo;
};

/*
 * 呈茶ドリンクマスタ取得
 */
OC9L00216.GetTeitya = function () {
    var t = $.ajax({
        url: OC9L00216.controllerPath + '/GetTeityaMasterInfo?cdkaisya=' + OC9L00216.kaisyaCd + '&cdtenpo=' + OC9L00216.tenpoCd,
        type: 'GET',
        async: false,
        cache: false,
        success: function (data) {
            // 呈茶リストをセット
            OC9L00216.teityaInfo = data;
            // 取得した情報を表示
            OC9L00216.Show(OC9L00216.customerInfo);
        }
    });
};

/*
 * 取得した呈茶情報を基にテーブルを描画
 */
OC9L00216.Show = function (customerInfo) {

    // 顧客データ、呈茶リストが存在しない場合は表示しない
    if (customerInfo === null ||
        customerInfo.KyakuList === null ||
        OC9L00216.teityaInfo === null) {
        return false;
    }

    var tableList = [];

    for (var i = 0; i < customerInfo.KyakuList.length; i++) {
        var tFuyoFlag = true;                   // 呈茶不要判定フラグ
        var isDrink2 = "drumDisabled";          // ドリンク2活性制御
        var eo = i % 2 != 0 ? 'Odd' : 'Even';   // テーブル背景指定

        var kaoPath = OC9L00216.noImagePath;
        // 親画面から情報に顔画像のパスが存在すれば、そちらを表示する
        if (customerInfo.KyakuList[i].KaoPath) {
            kaoPath = customerInfo.KyakuList[i].KaoPath;
        }

        tableList.push('<tr class="OC9L00216-tblRow-' + eo + ' OC9L00216-Table-Row" id="OC9L00216-Tr-' + i + '">');
        tableList.push('    <td class="OC9L00216-tblCell OC9L00216-Table-Column-Left">');
        tableList.push('        <input id="OC9L00216-Table-Image" type="image" src="' + kaoPath + '" onerror=\"this.src = \'' + OC9L00216.noImagePath + '\'" />');
        tableList.push('    </td>');
        tableList.push('    <td class="OC9L00216-tblCell OC9L00216-Table-Column-Right">');
        tableList.push('        ' + customerInfo.KyakuList[i].ZokugaraMj);
        tableList.push('        <div class="selectContainer">');
        tableList.push('          <input type="hidden" id="selectedValue1-' + i + '"/>');
        tableList.push('          <div class="selectBox" id="selectBox1-' + i + '">');
        tableList.push('            <p class="selectedLabel" id="selectedLabel1-' + i + '"></p>');
        tableList.push('            <svg');
        tableList.push('              xmlns="http://www.w3.org/2000/svg"');
        tableList.push('              width="24"');
        tableList.push('              height="24"');
        tableList.push('              viewBox="0 0 24 24"');
        tableList.push('              fill="none"');
        tableList.push('              stroke="currentColor"');
        tableList.push('              stroke-width="2"');
        tableList.push('            >');
        tableList.push('              <path d="m6 9 6 6 6-6" />');
        tableList.push('            </svg>');
        tableList.push('          </div>');
        tableList.push('          <div class="drumContainer" id="drumContainer1-' + i + '">');
        tableList.push('            <div class="drumRoll" id="drumRoll1-' + i + '">');
        tableList.push('              <div class="drumCenterBackground"></div>');
        tableList.push('            </div>');
        tableList.push('          </div>');
        tableList.push('        </div>');
        tableList.push('    <td class="OC9L00216-tblCell OC9L00216-Table-Column-Right">');
        tableList.push('　');
        if (customerInfo.KyakuList[i].DrinkCdList[0] != "" && customerInfo.KyakuList[i].DrinkCdList[0] !== OC9L00216.DRINK_NOT_NEED) {
            isDrink2 = "";
        }

        tableList.push('        <div class="selectContainer">');
        tableList.push('          <input type="hidden" id="selectedValue2-' + i + '"/>');
        tableList.push('          <div class="selectBox ' + isDrink2 + '" id="selectBox2-' + i + '">');
        tableList.push('            <p class="selectedLabel" id="selectedLabel2-' + i + '"></p>');
        tableList.push('            <svg');
        tableList.push('              xmlns="http://www.w3.org/2000/svg"');
        tableList.push('              width="24"');
        tableList.push('              height="24"');
        tableList.push('              viewBox="0 0 24 24"');
        tableList.push('              fill="none"');
        tableList.push('              stroke="currentColor"');
        tableList.push('              stroke-width="2"');
        tableList.push('            >');
        tableList.push('              <path d="m6 9 6 6 6-6" />');
        tableList.push('            </svg>');
        tableList.push('          </div>');
        tableList.push('          <div class="drumContainer" id="drumContainer2-' + i + '">');
        tableList.push('            <div class="drumRoll" id="drumRoll2-' + i + '">');
        tableList.push('              <div class="drumCenterBackground"></div>');
        tableList.push('            </div>');
        tableList.push('          </div>');
        tableList.push('        </div>');

        tableList.push('    </td>');
        tableList.push('</tr>');
    }

    // テーブルに追加する
    $('.OC9L00216-Table').append(tableList.join(''));

    // ドラムロールを初期化する
    for (var i = 0; i < customerInfo.KyakuList.length; i++) {
        var initialKey1 = "";
        var initialKey2 = "";

        for (var j = 0; j < OC9L00216.teityaInfo.length; j++) {
            if ((customerInfo.KyakuList[i].TFuyoFlag === OC9L00216.KB_THUYO_NONE && tFuyoFlag === true) || (customerInfo.KyakuList[i].DrinkCdList[0] === OC9L00216.teityaInfo[j].cdDrink)) {
                initialKey1 = OC9L00216.teityaInfo[j].cdDrink;
                tFuyoFlag = false;
            }
        }

        createDrumForSelectBox(
            "selectBox1-" + i,
            "drumContainer1-" + i,
            "drumRoll1-" + i,
            "selectedLabel1-" + i,
            [
                { key: "", value: "", label: "―" },
                ...OC9L00216.teityaInfo
                    .map((item) => ({
                        key: item.cdDrink,
                        value: item.drinkNameA,
                        label: item.drinkName
                    }))
            ],
            initialKey1 || undefined,
            "selectedValue1-" + i
        );

        for (var k = 0; k < OC9L00216.teityaInfo.length; k++) {
            if (customerInfo.KyakuList[i].DrinkCdList[1] === OC9L00216.teityaInfo[k].cdDrink) {
                initialKey2 = OC9L00216.teityaInfo[k].cdDrink;
            }
        }

        createDrumForSelectBox(
            "selectBox2-" + i,
            "drumContainer2-" + i,
            "drumRoll2-" + i,
            "selectedLabel2-" + i,
            [
                { key: "", value: "", label: "―" },
                ...OC9L00216.teityaInfo
                    .map((item) => ({
                        key: item.cdDrink,
                        value: item.drinkNameA,
                        label: item.drinkName
                    }))
                    .filter((item) => item.key !== OC9L00216.DRINK_NOT_NEED)
            ],
            initialKey2 || undefined,
            "selectedValue2-" + i
        );
    }
};

/* 
 * 本画面を閉じる               
 */
OC9L00216._ClosePopup = function (bool) {

    parent.closePopup();
    return false;
};

/**
 * 呈茶実績登録ボタンの有効無効を切り替える処理
 */
OC9L00216._isbtnTeicyaJisseki = function () {

    // 画面読み込み時、飲み物が全て未選択の場合のみ登録ボタンは非活性
    var changeFlag = false;
    var tr = $(".OC9L00216-Table-Row");
    var count = 0;
    $(tr).each(function () {

        /* 呈茶情報取得 */
        var drinkId1 = $(`#selectedValue1-${count}`).val(); // ドリンクID1
        var drinkId2 = $(`#selectedValue2-${count}`).val(); // ドリンクID2

        /* 画面描画時の呈茶情報取得 */
        var bDrinkId1 = OC9L00216.customerInfo.KyakuList[count].DrinkCdList[0] ? OC9L00216.customerInfo.KyakuList[count].DrinkCdList[0] : "";
        var bDrinkId2 = OC9L00216.customerInfo.KyakuList[count].DrinkCdList[1] ? OC9L00216.customerInfo.KyakuList[count].DrinkCdList[1] : "";

        // 入力情報の更新があれば変更フラグを有効にする
        if (bDrinkId1 !== drinkId1 || bDrinkId2 !== drinkId2) {
            changeFlag = true;
        }

        /* 変更フラグ */
        if (changeFlag == true) {
            $(".OC9L00216-btnRegist").prop('disabled', false).removeClass('OC9L00216-btnDisable').addClass('OC9L00216-btnShadow');
            return false;
        } else {
            $(".OC9L00216-btnRegist").prop('disabled', true).removeClass('OC9L00216-btnShadow').addClass('OC9L00216-btnDisable');
        }
        count += 1;
    });
};

/**
 * 呈茶リスト2の活性制御
 */
OC9L00216._isSelectBoxEnabled = function () {

    // 画面読み込み時、飲み物が全て未選択の場合のみ登録ボタンは非活性
    var tr = $(".OC9L00216-Table-Row");
    var count = 0;
    $(tr).each(function () {

        /* 呈茶情報取得 */
        var drinkId1 = $(`#selectedValue1-${count}`).val(); // ドリンクID1

        // 呈茶リスト1が未選択、または呈茶不要が選択された場合、呈茶リスト2を未選択かつ非活性とする
        if (drinkId1 !== "" && drinkId1 !== OC9L00216.DRINK_NOT_NEED) {
            $("#selectBox2-" + count).removeClass("drumDisabled");
        } else {
            $("#selectBox2-" + count).addClass("drumDisabled");
        }
        count += 1;
    });

};

/*
 * 呈茶実績登録
 */
OC9L00216.CommitTeicyaActual = function () {

    var tr = $(".OC9L00216-Table-Row");
    var count = 0;
    $(tr).each(function () {

        /* 呈茶情報取得 */
        var drinkId1 = $(`#selectedValue1-${count}`).val();             // ドリンクID1
        var drinkName1 = $(`#selectedValue1-${count}`).data("retname"); // ドリンク名1
        var drinkId2 = $(`#selectedValue2-${count}`).val();             // ドリンクID2
        var drinkName2 = $(`#selectedValue2-${count}`).data("retname"); // ドリンク名2
        var huyoKbn = (drinkId1 == OC9L00216.DRINK_NOT_NEED ? OC9L00216.KB_THUYO_NONE : OC9L00216.KB_THUYO_DONE); // 呈茶不要区分

        OC9L00216.customerInfo.KyakuList[count].DrinkCdList[0] = drinkId1;     // ドリンクID1
        OC9L00216.customerInfo.KyakuList[count].DrinkNameList[0] = drinkName1;   // ドリンク名1
        OC9L00216.customerInfo.KyakuList[count].DrinkCdList[1] = drinkId2;     // ドリンクID2
        OC9L00216.customerInfo.KyakuList[count].DrinkNameList[1] = drinkName2;   // ドリンク名2
        OC9L00216.customerInfo.KyakuList[count].TFuyoFlag = huyoKbn;           // 呈茶不要区分

        count += 1;
    })

    /* 親画面へ顧客の呈茶情報を提供 */
    parent.SetCustomerList(OC9L00216.customerInfo);

};


/**
 * htmlエスケープ
 */
OC9L00216.escapeHTML = function (val) {
    return $('<div>').text(val).html();
}

/**
 * 画面イベント処理.
 */
$(function () {

    /* キャンセルボタンイベント */
    $("#OC9L00216-Cancel").on('click', function (e) {
        OC9L00216._ClosePopup(false);
        return false;
    });

    /* 呈茶実績登録ボタンイベント */
    $("#OC9L00216-Regist").on('click', function (e) {
        OC9L00216.CommitTeicyaActual();
        OC9L00216._ClosePopup(false);
        return false;
    });

    $(document).on('change', '[id*=selectedValue]', function () {
        OC9L00216._isbtnTeicyaJisseki();
        OC9L00216._isSelectBoxEnabled();
    });

});

/// <summary>
/// QueryStringを取得する
/// </summary>
function getUrlVars() {
    var vars = [], max = 0, hash = "", array = "";
    var url = window.location.search;

    hash = url.slice(1).split('&');
    max = hash.length;
    for (var i = 0; i < max; i++) {
        array = hash[i].split('=');   //keyと値に分割。
        vars[array[0]] = decodeURIComponent(array[1]);    //先ほど確保したkeyに、値を代入。
    }
    return vars;
}

/**
 * ドラムロールを初期化
 * @param {string} selectBoxId セレクトボックス選択要素のID
 * @param {string} drumContainerId ドラムロールの親要素を表示する要素のID
 * @param {string} drumRollId ドラムロールを表示する要素のID
 * @param {string} selectedLabelId 選択中のラベルを表示する要素のID
 * @param {{key: string; value: string; label: string;}[]} items 項目のリスト
 * @param {string | undefined} initialKey 初期値
 * @param {string} valueElementId データを設定する要素のID
 */
function createDrumForSelectBox(
    selectBoxId,
    drumContainerId,
    drumRollId,
    selectedLabelId,
    items,
    initialKey,
    valueElementId
) {
    /**
     * リスト項目の総数
     */
    const itemsCount = items.length;
    /**
     * 項目の2つ分の高さ（表示を中央に合わせる用途で使用）
     */
    const twoItemHeight = ITEM_HEIGHT * 0;
    /**
     * valueを一時保存するためのオブジェクト
     */
    const tmpValue = { key: "", value: "", label: "" };
    /**
     * クリック判定に使用
     */
    let isClick = true;
    /**
     * ドラッグ開始時のY座標
     */
    let startY = 0;
    /**
     * 選択中のインデックス
     */
    let selectedIndex = itemsCount;
    /**
     * 現在のtop値
     */
    let currentTop = 0;
    /**
     * 項目のループ回数（奇数）
     */
    let loopCount = 5;

    // 項目の数に合わせてループ回数を設定
    if (itemsCount < 10) {
        loopCount = 99;
    } else if (itemsCount < 25) {
        loopCount = 55;
    } else if (itemsCount < 50) {
        loopCount = 33;
    } else if (itemsCount < 100) {
        loopCount = 9;
    } else {
        loopCount = 3;
    }

    /**
     * 画面に表示するリスト項目
     */
    const extendedItems = Array(loopCount).fill(items).flat();

    // 各種要素を取得
    const $selectBox = $(`#${selectBoxId}`);
    const $drumContainer = $(`#${drumContainerId}`);
    const $drumRoll = $(`#${drumRollId}`);
    const $selectedLabel = $(`#${selectedLabelId}`);
    const $valueElement = $(`#${valueElementId}`);

    // ドラムロールを作成
    const $drumUl = $("<ul></ul>");
    $drumRoll.append($drumUl);

    // ドラムロールにループ回数分、項目を追加
    extendedItems.forEach((item) => {
        const $li = $(`<li>${item.label}</li>`);
        $drumUl.append($li);

        // 項目を直接クリックした場合に選択状態を更新
        $li.on("click", function () {
            if (!isClick) return;

            selectedIndex = items.findIndex((i) => i.key === item.key) + itemsCount;
            currentTop = -selectedIndex * ITEM_HEIGHT + twoItemHeight - ITEM_HEIGHT * itemsCount * (Math.floor(loopCount / 2) - 1);

            resetDrumRoll();
            $drumUl.css("top", `${currentTop}px`);
            highlightSelected();

            updateValue();

            $selectBox.css("cursor", "pointer");
        });
    });

    /**
     * ドラムロールを中心にリセットする
     */
    function resetDrumRoll() {
        const minTop = -itemsCount * ITEM_HEIGHT * Math.floor(loopCount / 2) + twoItemHeight;

        while (currentTop < minTop) {
            currentTop += itemsCount * ITEM_HEIGHT;
        }
        while (currentTop > minTop) {
            currentTop -= itemsCount * ITEM_HEIGHT;
        }
    }

    /**
     * 選択状態のハイライトを更新
     */
    function highlightSelected() {
        const topItemIndex = Math.floor(Math.abs(parseInt($drumUl.css("top"), 10)) / ITEM_HEIGHT) % itemsCount;
        const centerIndex = (topItemIndex) % itemsCount;

        // データを一時的に保持しておく
        tmpValue.key = items[centerIndex].key;
        tmpValue.value = items[centerIndex].value;
        tmpValue.label = items[centerIndex].label;

        $drumUl.children().each(function (index) {
            $(this).removeClass("selected");
            if (index % itemsCount === centerIndex) {
                $(this).addClass("selected");
            }
        });

        $selectedLabel.text(items[centerIndex].label);
    }

    /**
     * 値の更新を確定する
     */
    function updateValue() {
        $valueElement.data("retname", tmpValue.value).val(tmpValue.key).trigger("change");
    }

    /**
     * スクロール操作
     */
    $drumRoll.on("wheel", function (e) {
        e.preventDefault();

        // 移動位置を計算
        const delta = e.originalEvent.deltaY > 0 ? ITEM_HEIGHT : -ITEM_HEIGHT;
        currentTop -= delta;

        resetDrumRoll();
        $drumUl.css("top", `${currentTop}px`);
        highlightSelected();
    });

    /**
     * ドラッグ開始時の処理
     */
    function startDrag(e) {
        $(".OC9L00216-Scrollbar").css("overflow-y", "hidden");

        isClick = true;
        $drumRoll.css("cursor", "grabbing");

        startY = e.originalEvent.touches ? e.originalEvent.touches[0].clientY : e.clientY;

        /**
         * ドラッグ操作中の処理
         */
        function moveDrag(event) {
            isClick = false;

            // 移動量を計算
            const currentY = event.originalEvent.touches ? event.originalEvent.touches[0].clientY : event.clientY;
            const deltaY = currentY - startY;

            $drumUl.css("top", `${currentTop + deltaY}px`);
        }

        /**
         * ドラッグ終了時の処理
         */
        function endDrag(event) {
            // 移動位置を計算
            const endY = event.originalEvent.changedTouches ? event.originalEvent.changedTouches[0].clientY : event.clientY;
            const deltaY = endY - startY;
            const roundedDeltaY = Math.round(deltaY / ITEM_HEIGHT) * ITEM_HEIGHT;

            currentTop += roundedDeltaY;

            resetDrumRoll();
            $drumUl.css("top", `${currentTop}px`);
            highlightSelected();

            $(".OC9L00216-Scrollbar").css("overflow-y", "scroll");

            // イベントを解除解除する
            $(document).off("mousemove", moveDrag);
            $(document).off("mouseup", endDrag);
            $(document).off("touchmove", moveDrag);
            $(document).off("touchend", endDrag);
        }

        // イベントを登録する
        $(document).on("mousemove", moveDrag);
        $(document).on("mouseup", endDrag);
        $(document).on("touchmove", moveDrag);
        $(document).on("touchend", endDrag);
    }

    // ドラッグイベントを登録する
    $drumRoll.on("touchstart", startDrag);
    $drumRoll.on("mousedown", startDrag);

    /**
     * ドラムロール非活性時に位置とデータをリセットする
     */
    const observer = new MutationObserver((mutationsList) => {
        for (const mutation of mutationsList) {
            if (
                mutation.type === "attributes" &&
                mutation.attributeName === "class"
            ) {
                if ($selectBox.hasClass("drumDisabled")) {
                    // ドラムロールの位置を初期状態に戻す
                    currentTop =
                        -itemsCount * ITEM_HEIGHT +
                        twoItemHeight -
                        ITEM_HEIGHT * itemsCount * (Math.floor(loopCount / 2) - 1);

                    $drumUl.css("top", `${currentTop}px`);
                    highlightSelected();

                    // データをリセットする
                    updateValue();
                }
            }
        }
    });

    // selecetBoxの変更を監視する
    observer.observe($selectBox[0], {
        attributes: true,
        attributeFilter: ["class"],
    });

    /**
     * ドラムロールを開閉する
     */
    $selectBox.on("click", function (e) {
        e.stopPropagation();

        if (!$selectBox.hasClass("drumDisabled")) {
            const isHidden = $drumContainer.css("display") === "none";

            if (isHidden) {
                $("#drumOverlay").show();

                // ドラムロールを上に表示するか、下に表示するかを判定する
                if ($selectBox.offset().top < 370) {
                    $drumContainer.css("top", $selectBox.offset().top + 40);
                    $drumContainer.css("left", $selectBox.offset().left);
                } else {
                    $drumContainer.css("top", $selectBox.offset().top - 360);
                    $drumContainer.css("left", $selectBox.offset().left);
                }

                $drumContainer.show();
            } else {
                updateValue();
                $("#drumOverlay").hide();
                $drumContainer.hide();
            }
        }
    });

    /**
     * ドラムロールの外側をクリックした場合にドラムロールを閉じる処理
     */
    $(document).on("click", function (event) {
        if (!isClick) {
            isClick = true;
            return;
        }

        if (!$drumContainer.has(event.target).length && event.target !== $selectBox[0]) {
            if ($drumContainer.css("display") === "block") {
                updateValue();
                $("#drumOverlay").hide();
                $drumContainer.hide();
                $selectBox.css("cursor", "pointer");
                isClick = true;
            }
        }

        if ($(`#${drumContainerId}`).css("display") === "block") {
            updateValue();
            $("#drumOverlay").hide();
            $drumContainer.hide();
            $selectBox.css("cursor", "pointer");
        }
    });

    // ドラムロールを初期化する
    if (initialKey !== undefined && items.some((item) => item.key === initialKey)) {
        selectedIndex = items.findIndex((item) => item.key === initialKey) + itemsCount;
        currentTop = -selectedIndex * ITEM_HEIGHT + twoItemHeight - ITEM_HEIGHT * itemsCount * (Math.floor(loopCount / 2) - 1);
    } else {
        currentTop = -selectedIndex * ITEM_HEIGHT + twoItemHeight - ITEM_HEIGHT * itemsCount * (Math.floor(loopCount / 2) - 1);
    }
    $drumUl.css("top", `${currentTop}px`);
    highlightSelected();
    updateValue();
}
