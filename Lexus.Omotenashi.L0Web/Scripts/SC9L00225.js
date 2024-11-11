//お客様情報編集画面用の定数
var MODE_11 = "11";

/**
 * URL定義 ※本スクリプトの呼出元で設定すること
 */
var URL = {
    /* 想定値 = Url.Content(WebUtil.PathPrefix + "/SC9L09912") */
    AI21_UNAVAILABLE: null
}

$(function () {

    // 匿名関数内で閉じた名前空間を作る
    var SC9L00225 = { };

    /**
     * エラートラップ用の関数を定義する
     * @param {object} ns - 名前空間(namespace)
     */
    (function (ns) {
      /**
        * エラートラップを行いつつ引数で指定されたアクションを実行します
        * @param {function} action - 実行したいアクション
        * @param {function} error - 例外発生時に行う処理
        * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
        */
      ns.tryAction = ns.tryAction || function (action, error, complete) {

        try {

          if (action) {

            action.call(this);
          }

        } catch (e) {

          console.log("tryAction Error: " + e.message, e);

          if (error) {

            error.call(this, e);
          }

        } finally {

          if (complete) {

            complete.call(this);
          }
        }
      };

      /**
        * エラートラップを行いつつ引数で指定されたアクションを実行する関数を作成します
        * @param {function} action - 実行したいアクション
        * @param {function} error - 例外発生時に行う処理
        * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
        */
      ns.createTryAction = ns.createTryAction || function (action, error, complete) {

        return function () {

          var args = arguments;

          ns.tryAction.call(this, function () { action.apply(this, args) }, error, complete)
        };
      };

      /**
        * エラートラップを行いつつ引数で指定されたパラメータでAjaxアクセスを実行します
        * @param {object} params - Ajaxのパラメータ
        * @param {function} finallyAction - 例外の発生有無にかかわらず最後に行う処理
        */
      ns.tryAjax = ns.tryAjax || function (params, finallyAction) {

        var innerSuccess = params.success;
        var innerError = params.error;
        var innerComplete = params.complete;

        if (params.success) {

          params.success = function () {

            var args = arguments;

            ns.tryAction.call(this, function () { innerSuccess.apply(this, args); });
          };
        }

        if (params.error) {

          params.error = function () {

            var args = arguments;

            ns.tryAction.call(this, function () { innerError.apply(this, args); });
          };
        }

        params.complete = function () {

          var args = arguments;

          ns.tryAction.call(this, function () {

            if (innerComplete) {

              innerComplete.apply(this, args);
            }

          }, null, finallyAction);
        };

        return $.ajax(params);
      };

      /** 
       * エラートラップを行いつつ引数で指定されたパラメータでAjaxによるPOSTアクセスを実行します 
       * @param {string} url - POST先URL 
       * @param {object} data - 送信データ 
       * @param {function} resultAction - サーバーからの応答に対する処理関数 
       * @param {string} dataType - サーバー応答のデータ種別 
       * @param {function} finallyAction - POSTアクセス後の処理完了後に行う後処理用関数 
       */
      ns.tryPost = ns.tryPost || function (url, data, resultAction, dataType, finallyAction) {

        var innerAction = resultAction;

        if (resultAction) {

          resultAction = function () {

            var args = arguments;

            ns.tryAction.call(this, function () { innerAction.apply(this, args); }, null, finallyAction);
          };

        } else {

          resultAction = finallyAction;
        }

        return $.post(url, data, resultAction, dataType);
      };
    })(SC9L00225);

    // 検索ボタン押下
    $('#searchCstVclMyStore').on('click', function (e) {

        var action = function () {

            // ローディングアイコン表示
            ShowLoading();

            var rikusimKj = $("#rikusimKj").val();
            var noSyasyuKb = $("#noSyasyuKb").val();
            var noGyotaiCd = $("#noGyotaiCd").val();
            var noSeiriNo = $("#noSeiriNo").val();
            var KnOkyakuse = $("#KnOkyakuse").val();
            var KnOkyakume = $("#KnOkyakume").val();
            var KjOkyakum = $("#KjOkyakum").val();
            var NoTel = $("#NoTel").val();
            var NoSaysyu = $("#NoSaysyu").val();
            var CdTantoSc = $("#CdTantoSc").val();
            if (noSeiriNo == "" && KnOkyakuse == "" && KnOkyakume == "" && NoTel == "") {
                CloseLoading();
                const spanElement = document.querySelector('.resultTblDetail');
                spanElement.textContent = '検索必須項目に入力がありません。背景黄色の入力項目いずれかに入力して再度検索して下さい。';
                $('.resultTblDetail').show();
                BindRowCliceEvent();
                return;
            }
            var checkboxes = document.querySelectorAll('input[name="customerType"]');
            var selectedValues = [];

            checkboxes.forEach(checkbox => {
                if (checkbox.checked) {
                    selectedValues.push(checkbox.value);
                }
            });
            if (selectedValues.length == 0) {
                CloseLoading();
                const spanElement = document.querySelector('.resultTblDetail');
                spanElement.textContent = 'ai客、J客、おもてなし客のチェックボックスに、1カ所以上チェックをいれて再度検索してください';
                $('.resultTblDetail').show();
                BindRowCliceEvent();
                return;
            }
            //レスポンス対応Step3_20PRJ02039
            // 前方一致で検索してもパフォーマンスがでなかったため、検索方式の選択を廃止
            //var searchPattern = $("input[name='searchPattern']:checked").val();
            //console.log("searchPattern", searchPattern)
            //if (searchPattern == null) {
            //    searchPattern = "3";
            //}
            var IsSuccess = false;
            console.log(selectedValues)
            // ai21稼働判定(稼働中の時のみ検索を実行)
            SC9L00225.tryAjax({
                type: "POST",
                cache: false,
                url: "../SC9L00225/IsAi21Usable",
                data: { },
                success: function (data) {
                    IsSuccess = true;

                    if (data.IsAi21Usable) {

                        SC9L00225.tryAjax({
                            type: "POST",
                            cache: false,
                            url: "../SC9L00225/Search",
                            traditional: true,
                            data: {
                                rikusimKj: rikusimKj,
                                noSyasyuKb: noSyasyuKb,
                                noGyotaiCd: noGyotaiCd,
                                noSeiriNo: noSeiriNo,
                                KnOkyakuse: KnOkyakuse,
                                KnOkyakume: KnOkyakume,
                                KjOkyakum: KjOkyakum,
                                NoTel: NoTel,
                                NoSaysyu: NoSaysyu,
                                CdTantoSc: CdTantoSc,
                                AllStoreFlg: '0',
                                customerType: selectedValues
                            },
                            success: function (data) {
                                // ローディングアイコン非表示
                                CloseLoading();

                                $('.searchResultDetail').html(data);
                                $('.resultTblDetail').show();
                                BindRowCliceEvent();
                            }
                        }, CloseLoading);
                    } else {
                        CloseLoading();
                        parent.location.href = URL.AI21_UNAVAILABLE + '/index';
                    }
                }
            }, function () {
                // 通信エラーである場合、ローディングアイコンをここでクローズ
                // 通信成功である場合はsuccess関数内でローディングアイコンのクローズを制御
                if (!IsSuccess) {
                    CloseLoading();
                }
            });
        };

        var error = CloseLoading;

        SC9L00225.tryAction.call(this, action, error);
    });

    $('#searchCstVclAllStore').on('click', function (e) {

      var action = function () {

        // ローディングアイコン表示
        ShowLoading();

        var rikusimKj = $("#rikusimKj").val();
        var noSyasyuKb = $("#noSyasyuKb").val();
        var noGyotaiCd = $("#noGyotaiCd").val();
        var noSeiriNo = $("#noSeiriNo").val();
          var KnOkyakuse = $("#KnOkyakuse").val();
          var KnOkyakume = $("#KnOkyakume").val();
        var KjOkyakum = $("#KjOkyakum").val();
        var NoTel = $("#NoTel").val();
        var NoSaysyu = $("#NoSaysyu").val();
          var CdTantoSc = $("#CdTantoSc").val();
          if (noSeiriNo == "" && KnOkyakuse == "" && KnOkyakume == "" && NoTel == "") {
              CloseLoading();
              const spanElement = document.querySelector('.resultTblDetail');
              spanElement.textContent = '検索必須項目に入力がありません。背景黄色の入力項目いずれかに入力して再度検索して下さい。';
              $('.resultTblDetail').show();
              BindRowCliceEvent();
              return;
          }
          var checkboxes = document.querySelectorAll('input[name="customerType"]');
          var selectedValues = [];

          checkboxes.forEach(checkbox => {
              if (checkbox.checked) {
                  selectedValues.push(checkbox.value);
              }
          });
          if (selectedValues.length == 0) {
              CloseLoading();
              const spanElement = document.querySelector('.resultTblDetail');
              spanElement.textContent = 'ai客、J客、おもてなし客のチェックボックスに、1カ所以上チェックをいれて再度検索してください';
              $('.resultTblDetail').show();
              BindRowCliceEvent();
              return;
          }
        //レスポンス対応Step3_20PRJ02039
        // 前方一致で検索してもパフォーマンスがでなかったため、検索方式の選択を廃止
        //var searchPattern = $("input[name='searchPattern']:checked").val();
        //  if (searchPattern == null) {
        //      searchPattern = "3";
        //  }
        var IsSuccess = false;

        // ai21稼働判定(稼働中の時のみ検索を実行)
        SC9L00225.tryAjax({
            type: "POST",
            cache: false,
            url: "../SC9L00225/IsAi21Usable",
            data: {},
            success: function (data) {
                IsSuccess = true;

                if (data.IsAi21Usable) {

                    SC9L00225.tryAjax({
                        type: "POST",
                        cache: false,
                        url: "../SC9L00225/Search",
                        traditional: true,
                        data: {
                            rikusimKj: rikusimKj,
                            noSyasyuKb: noSyasyuKb,
                            noGyotaiCd: noGyotaiCd,
                            noSeiriNo: noSeiriNo,
                            KnOkyakuse: KnOkyakuse,
                            KnOkyakume: KnOkyakume,
                            KjOkyakum: KjOkyakum,
                            NoTel: NoTel,
                            NoSaysyu: NoSaysyu,
                            CdTantoSc: CdTantoSc,
                            AllStoreFlg: '1',
                            customerType: selectedValues
                        },
                        success: function (data) {
                            // ローディングアイコン非表示
                            CloseLoading();

                            $('.searchResultDetail').html(data);
                            $('.resultTblDetail').show();
                            BindRowCliceEvent();
                        }
                    }, CloseLoading);
                } else {
                    CloseLoading();
                    parent.location.href = URL.AI21_UNAVAILABLE + '/index';
                }
            }
        }, function () {
            // 通信エラーである場合、ローディングアイコンをここでクローズ
            // 通信成功である場合はsuccess関数内でローディングアイコンのクローズを制御
            if (!IsSuccess) {
                CloseLoading();
            }
        });
      };

      var error = CloseLoading;

      SC9L00225.tryAction.call(this, action, error);
    });

    // 徒歩ボタン押下
    $('.popupButton').on('click', function (e) {
        if ($(this).hasClass('active')) {
            $(this).removeClass('active');
            $("#flgToho").val(0);
        } else {
            $(this).addClass('active');
            $("#flgToho").val(1);
        }
    });

    // キャンセルボタン押下
    $('#cancelBtn').on('click', function (e) {
        $('.popupInputArea').show();
        $('.popupResultArea').hide();
    });

    // 新規ボタン押下
    $('#createVcl').on('click', function (e) {

        var action = function () {

            // ローディングアイコン表示
            ShowLoading();

            var rikusimKj = $("#rikusimKj").val();
            var noSyasyuKb = $("#noSyasyuKb").val();
            var noGyotaiCd = $("#noGyotaiCd").val();
            var noSeiriNo = $("#noSeiriNo").val();
            var KnOkyakuse = $("#KnOkyakuse").val();
            var KnOkyakume = $("#KnOkyakume").val();
            var KjOkyakum = $("#KjOkyakum").val();
            var NoTel = $("#NoTel").val();
            var flgToho = $("input[name='flgToho']:checked").val();
            var mode = $("#displayMode").val();
            var NoSaysyu = $("#NoSaysyu").val();
            var CdTantoSc = $("#CdTantoSc").val();

            SC9L00225.tryAjax({
                type: "POST",
                cache: false,
                url: "../SC9L00225/CreateNew",
                data: {
                    rikusimKj: rikusimKj,
                    noSyasyuKb: noSyasyuKb,
                    noGyotaiCd: noGyotaiCd,
                    noSeiriNo: noSeiriNo,
                    KnOkyakuse: KnOkyakuse,
                    KnOkyakume: KnOkyakume,
                    KjOkyakum: KjOkyakum,
                    NoTel: NoTel,
                    flgToho: flgToho,
                    mode: mode,
                    NoSaysyu: NoSaysyu,
                    CdTantoSc: CdTantoSc
                },
                success: function (data) {
                    // ローディングアイコン非表示
                    CloseLoading();

                    data = eval(data);
                    if (data.ResultCode != "0") {
                        alert(data.Message);
                        return false;
                    }

                    // popUpクローズ処理
                    ClosePopUp(data);
                }
            }, CloseLoading);
        };

        var error = CloseLoading;

        SC9L00225.tryAction.call(this, action, error);
    });

    $('.closebtn').on('click', function (e) {
        // popUpクローズ処理
        ClosePopUp(null);
    });

    $('#rikusimKj').bind('input change', function () {
      ChangeButtonActive();
    });

    $('#noSyasyuKb').bind('input change', function () {
      ChangeButtonActive();
    });

    $('#noGyotaiCd').bind('input change', function () {
      ChangeButtonActive();
    });

    $('#noSeiriNo').bind('input change', function () {
        ChangeButtonActive();
    });

    $('#KnOkyakuse').bind('input change', function () {
        ChangeButtonActive();
    });

    $('#KnOkyakume').bind('input change', function () {
        ChangeButtonActive();
    });

    $('#KjOkyakum').bind('input change', function () {
        ChangeButtonActive();
        //ChangeRadioActive();
    });

    $('#NoTel').bind('input change', function () {
        ChangeButtonActive();
    });

    $('#NoSaysyu').bind('input change', function () {
        ChangeButtonActive();
    });

    $('#CdTantoSc').bind('change', function () {
        ChangeButtonActive();
    });

    $("input[type=text]").focus(function () {
        var inpObj = $(this)[0];
        if (inpObj.setSelectionRange) {
            inpObj.setSelectionRange(inpObj.value.length, inpObj.value.length);
        }
    });
});

// 検索ボタン及び新規作成ボタンの活性非活性を切り替え
function ChangeButtonActive() {

    var rikusimKj = $("#rikusimKj").val();
    var noSyasyuKb = $("#noSyasyuKb").val();
    var noGyotaiCd = $("#noGyotaiCd").val();
    var seiriNum = $('#noSeiriNo').val();
    var okyakuSei = $('#KnOkyakuse').val();
    var okyakuMei = $('#KnOkyakume').val();
    var kjOkyakum = $("#KjOkyakum").val();
    var tel = $('#NoTel').val();
    var syasyu = $('#NoSaysyu').val();
    var sc = $("#CdTantoSc").val();

    // カナ姓が入力されている場合は新規登録ボタンを活性
    if (okyakuSei !== "") {
        $('#createVcl').removeClass("graybutton");
    } else {
        $('#createVcl').addClass("graybutton");
    }

    // いづれかの項目が入力されている場合は検索ボタンを活性
    if (rikusimKj !== "" || noSyasyuKb !== "" || noGyotaiCd !== "" || seiriNum !== "" || okyakuSei !== "" || okyakuMei !== "" || kjOkyakum !== "" || tel !== "" || syasyu !== "" || sc !== "") {
        $('#searchCstVclMyStore').removeClass("graybutton");
        $('#searchCstVclAllStore').removeClass("graybutton");
      } else {
        $('#searchCstVclMyStore').addClass("graybutton");
        $('#searchCstVclAllStore').addClass("graybutton");
      }
}

// レスポンス対応Step3_20PRJ02039
// 前方一致で検索してもパフォーマンスがでなかったため、検索方式の選択を廃止
// 検索方式ラジオボタンの活性/非活性切り替え
//function ChangeRadioActive() {
//    var flgForWard = document.getElementById('flgForWard');
//    var flgPartial = document.getElementById('flgPartial');
//    var kjOkyakum = $("#KjOkyakum").val();

//    if (kjOkyakum != "") {
//        flgForWard.disabled = false;
//        flgPartial.disabled = false;
//    } else {
//        flgForWard.disabled = true;
//        flgPartial.disabled = true;
//    }
//}

function BindRowCliceEvent() {

    // 匿名関数内で閉じた名前空間を作る
    var SC9L00225 = {};

    /**
     * エラートラップ用の関数を定義する
     * @param {object} ns - 名前空間(namespace)
     */
    (function (ns) {
        /**
          * エラートラップを行いつつ引数で指定されたアクションを実行します
          * @param {function} action - 実行したいアクション
          * @param {function} error - 例外発生時に行う処理
          * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
          */
        ns.tryAction = ns.tryAction || function (action, error, complete) {

            try {

                if (action) {

                    action.call(this);
                }

            } catch (e) {

                console.log("tryAction Error: " + e.message, e);

                if (error) {

                    error.call(this, e);
                }

            } finally {

                if (complete) {

                    complete.call(this);
                }
            }
        };

        /**
          * エラートラップを行いつつ引数で指定されたアクションを実行する関数を作成します
          * @param {function} action - 実行したいアクション
          * @param {function} error - 例外発生時に行う処理
          * @param {function} complete - 例外の発生有無にかかわらず最後に行う処理
          */
        ns.createTryAction = ns.createTryAction || function (action, error, complete) {

            return function () {

                var args = arguments;

                ns.tryAction.call(this, function () { action.apply(this, args) }, error, complete)
            };
        };

        /**
          * エラートラップを行いつつ引数で指定されたパラメータでAjaxアクセスを実行します
          * @param {object} params - Ajaxのパラメータ
          * @param {function} finallyAction - 例外の発生有無にかかわらず最後に行う処理
          */
        ns.tryAjax = ns.tryAjax || function (params, finallyAction) {

            var innerSuccess = params.success;
            var innerError = params.error;
            var innerComplete = params.complete;

            if (params.success) {

                params.success = function () {

                    var args = arguments;

                    ns.tryAction.call(this, function () { innerSuccess.apply(this, args); });
                };
            }

            if (params.error) {

                params.error = function () {

                    var args = arguments;

                    ns.tryAction.call(this, function () { innerError.apply(this, args); });
                };
            }

            params.complete = function () {

                var args = arguments;

                ns.tryAction.call(this, function () {

                    if (innerComplete) {

                        innerComplete.apply(this, args);
                    }

                }, null, finallyAction);
            };

            return $.ajax(params);
        };

        /** 
         * エラートラップを行いつつ引数で指定されたパラメータでAjaxによるPOSTアクセスを実行します 
         * @param {string} url - POST先URL 
         * @param {object} data - 送信データ 
         * @param {function} resultAction - サーバーからの応答に対する処理関数 
         * @param {string} dataType - サーバー応答のデータ種別 
         * @param {function} finallyAction - POSTアクセス後の処理完了後に行う後処理用関数 
         */
        ns.tryPost = ns.tryPost || function (url, data, resultAction, dataType, finallyAction) {

            var innerAction = resultAction;

            if (resultAction) {

                resultAction = function () {

                    var args = arguments;

                    ns.tryAction.call(this, function () { innerAction.apply(this, args); }, null, finallyAction);
                };

            } else {

                resultAction = finallyAction;
            }

            return $.post(url, data, resultAction, dataType);
        };
    })(SC9L00225);


    //行click
    $('.resultTblDetail tr').on('click', function (e) {

        var action = function () {
            // ローディングアイコン表示
            ShowLoading();
            if ($("#displayMode").val() == MODE_11) {
                $(".searchResultDetail").css("-ms-overflow-style", "none");
            }

            var rikusimKj = $("#item_KjRikusim", this).val().trim();
            var noSyasyuKb = $("#item_KbNosyasyu", this).val().trim();
            var noGyotaiCd = $("#item_CdNogyotaid", this).val().trim();
            var noSeiriNo = $("#item_NoNoseiri", this).val().trim();
            var KnOkyakuse = $("#item_KnOkyakuse", this).val().trim();
            var KnOkyakume = $("#item_KnOkyakume", this).val().trim();
            var KjOkyakum = $("#item_KjOkyakum", this).val().trim();
            var NoTel = $("#item_NoTel", this).val().trim();
            var CdDcstmr = $("#item_CdDcstmr", this).val();
            var CdCstmr = $("#item_CdCstmr", this).val();
            var CdVcl = $("#item_CdVcl", this).val();
            var flgToho = $("input[name='flgToho']:checked").val();
            var mode = $("#displayMode").val();

            SC9L00225.tryAjax({
                type: "POST",
                cache: false,
                url: "../SC9L00225/SelctCstVdlListRow",
                data: {
                    rikusimKj: rikusimKj,
                    noSyasyuKb: noSyasyuKb,
                    noGyotaiCd: noGyotaiCd,
                    noSeiriNo: noSeiriNo,
                    KnOkyakuse: KnOkyakuse,
                    KnOkyakume: KnOkyakume,
                    KjOkyakum: KjOkyakum,
                    NoTel: NoTel,
                    CdDcstmr: CdDcstmr,
                    CdCstmr: CdCstmr,
                    CdVcl: CdVcl,
                    flgToho: flgToho,
                    mode: mode
                },
                success: function (data) {

                    data = eval(data);
                    if (data.ResultCode != "0") {
                        // ローディングアイコン非表示
                        CloseLoading();
                        alert(data.Message);
                        return false;
                    }
                    
                    if ($("#displayMode").val() == MODE_11) {
                        if ($('#divLoadingIcon').is(':visible')) {
                            return;
                        }
                        // お客様情報編集画面を開きます。
                        var action = function () {
                            SC9L09812.showResave(
                              data.CdCstmr,data.CdVcl,
                              0,0,0,
                              function () {
                                  // 画面読込完了
                                  CloseLoading();
                              },
                              function () {
                                  // 画面更新
                                  CloseLoading();
                              },
                              function () {
                              });
                        };
                        var error = CloseLoading;
                        SC9L00225.tryAction.call(this, action, error);
                    } else {
                        // ローディングアイコン非表示
                        CloseLoading();
                        // popUpクローズ処理
                        ClosePopUp(data);
                    }
                }
            });
        };

        var error = CloseLoading;

        SC9L00225.tryAction.call(this, action, error);
    });

}

// popUpクローズ処理
function ClosePopUp(data) {
    if (data == null) {
        if (window.parent.SC9L00225 == undefined || (typeof window.parent.SC9L00225.Cancel) !== "function") {
            return;
        }
        window.parent.SC9L00225.Cancel();
    }
    else {
        if (window.parent.SC9L00225 == undefined || (typeof window.parent.SC9L00225.SelectCustomer) !== "function") {
            return;
        }
        window.parent.SC9L00225.SelectCustomer(data.CdCstmr, data.CdVcl);
    }
}

// ローディングアイコン表示
function ShowLoading() {
    $("#SC9L00225_Loading").show();

    setTimeout(function () {
        $("#SC9L00225_Loading").css("z-index", "5000");
    }, 100);
}

// ローディングアイコン非表示
function CloseLoading() {
    $("#SC9L00225_Loading").hide();

    setTimeout(function () {
        $("#SC9L00225_Loading").css("z-index", "0");
        if ($("#displayMode").val() == MODE_11) {
            $(".searchResultDetail").css("-ms-overflow-style", "-ms-autohiding-scrollbar");
        }
    }, 100);
}