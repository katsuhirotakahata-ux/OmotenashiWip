
SC9L10108 = function () {
};

/**
 * 定数定義
 */
SC9L10108.CONST = {
  BG_COLOR: {
    PLN_SC: "rgba(91,155,213,0.7)",
    PLN_SW: "rgba(237,125,49,0.7)",
    PLN_SH: "rgba(209,121,196,0.7)",
    PLN_TH: "rgba(255,192,0,0.7)",
    ACT_SC: "rgba(91,155,213,1)",
    ACT_SW: "rgba(237,125,49,1)",
    ACT_SH: "rgba(209,121,196,1)",
    ACT_TH: "rgba(255,192,0,1)"
  },
  LB_NAME: {
    PLN_SC: "サービス(予定)",
    PLN_SW: "洗車(予定)",
    PLN_SH: "商談(予定)",
    PLN_TH: "その他(予定)",
    ACT_SC: "サービス(実績)",
    ACT_SW: "洗車(実績)",
    ACT_SH: "商談(実績)",
    ACT_TH: "その他(実績)"
  },
  STACK_TYPE: {
    PLN: "来店予定",
    ACT: "来店実績",
  }
};

/**
 * ACTION定義
 */
SC9L10108.ACTIONS= {
  GET_GRAPH_DATA: "GetGraphData",
  OUTPUT_CSV: "OutputCsv",
};

SC9L10108.KbWashManage = '';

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
})(SC9L10108);

/**
 * 初期表示処理
 */
SC9L10108.init = function () {

  // 画面リロード
  SC9L10108.update();
}

/**
 * 対象日変更時処理
 */
SC9L10108.dateSubmit = function () {

  // 画面リロード
  SC9L10108.update();
}

/**
 * 対象時刻変更時
 */
SC9L10108.changeTargetTime = function () {

  // 表示用に設定
  $('#SC9L10108-timeSelecter-disp').text($('#SC9L10108-timeSelecter').val());

  // 画面リロード
  SC9L10108.update();
}

/**
 * Csv出力ボタン押下
 */
SC9L10108.csv = function () {

  // 更新条件取得
  var param = SC9L10108.getGraphUpdateConditions();

  window.open(SC9L10108.ACTIONS.OUTPUT_CSV + '?displayDate=' + param.displayDate + '&displayTime=' + param.displayTime + '&isGetPlanData=' + param.isGetPlanData + '&isGetActualData=' + param.isGetActualData);
}

/**
 * データ更新
 */
SC9L10108.update = function () {

  // 更新条件取得
  var param = SC9L10108.getGraphUpdateConditions();

  var action = function () {
    SC9L10108.tryAjax({
      type: 'POST',
      url: SC9L10108.ACTIONS.GET_GRAPH_DATA,
      data: param,
      success: function (data) {

        // アンドン更新
        SC9L10108.updateAndon(data);

        // グラフ更新
        SC9L10108.updateGraph(data);
      }
    },
    null);
  };

  SC9L10108.tryAction.call(this, action);
}

/**
 * グラフ更新時の条件を取得
 */
SC9L10108.getGraphUpdateConditions = function () {

  var parameter = {};

  // 取得日
  parameter.displayDate = $('#SC9L10108-datepicker').val();

  // 取得時間
  var time = $("#SC9L10108-timeSelecter").val();
  if (time == "--:--") {
    parameter.displayTime = "";
  } else {
    parameter.displayTime = time;
  }

  // 来店予定データの取得有無
  parameter.isGetPlanData = "0";
  if ($('#display-type-plan').prop('checked')) {
    //チェックされていた場合
    parameter.isGetPlanData = "1";
  }

  // 来店実績データの取得有無
  parameter.isGetActualData = "0";
  if ($('#display-type-actual').prop('checked')) {
    //チェックされていた場合
    parameter.isGetActualData = "1";
  }

  return parameter;
}

/**
 * グラフアンドンの更新
 */
SC9L10108.updateAndon = function (data) {

  if (data == null || data.AndonData == null) {
    return;
  }

  // アンドン(予定)
  if (data.AndonData.Plan != null) {
    $("#andon-pln-vis").text(data.AndonData.Plan.VisitCount);
    $("#andon-pln-svc").text(data.AndonData.Plan.ServiceCount);
    $("#andon-pln-crw").text(data.AndonData.Plan.CarWashCount);
    $("#andon-pln-opp").text(data.AndonData.Plan.OpportunityCount);
    $("#andon-pln-oht").text(data.AndonData.Plan.OtherCount);
  }
  else {
    $("#andon-pln-vis").text("0");
    $("#andon-pln-svc").text("0");
    $("#andon-pln-crw").text("0");
    $("#andon-pln-opp").text("0");
    $("#andon-pln-oht").text("0");
  }

  // アンドン(実績)
  if (data.AndonData.Actual != null) {
    $("#andon-act-vis").text(data.AndonData.Actual.VisitCount);
    $("#andon-act-svc").text(data.AndonData.Actual.ServiceCount);
    $("#andon-act-crw").text(data.AndonData.Actual.CarWashCount);
    $("#andon-act-opp").text(data.AndonData.Actual.OpportunityCount);
    $("#andon-act-oht").text(data.AndonData.Actual.OtherCount);
  }
  else {
    $("#andon-act-vis").text("0");
    $("#andon-act-svc").text("0");
    $("#andon-act-crw").text("0");
    $("#andon-act-opp").text("0");
    $("#andon-act-oht").text("0");
  }

  // 洗車機能有効/無効
  if (data.KbWashManage == "1") {
    // 洗車機能が有効の場合、アンドン「洗車」を表示
    $('#andon-title-crw').text("洗車");
  }
  else {
    // 洗車機能が無効の場合、アンドン「洗車」を非表示
    $('#andon-title-crw').text("");
    $("#andon-pln-crw").text("");
    $("#andon-act-crw").text("");
    //$("#andon-pln-vis").text(data.AndonData.Plan.VisitCount - data.AndonData.Plan.CarWashCount);
    //$("#andon-act-vis").text(data.AndonData.Actual.VisitCount - data.AndonData.Actual.CarWashCount);
  }
}

/**
 * グラフの更新
 */
SC9L10108.updateGraph = function (data) {

  if (data == null || data.GraphData == null) {
    return;
  }

  // 古いのを破棄する
  if (window.myBar !== undefined) {
    window.myBar.destroy();
  }

  // グラフデータ作成
  var barChartData = SC9L10108.createGraphData(data);

  // canvas再描画
  var ctx = $("#chart").get(0).getContext("2d");

  window.myBar = new Chart(ctx, {
    type: 'bar',
    data: barChartData,
    options: {
      // 積み上げ表示
      scales: {
        xAxes: [{
          stacked: true,
          ticks: {
            fontColor: "#FFF",
            fontSize: 20
          },
          gridLines: {
            display: false,
            color: "rgba(255, 255, 255, 0.2)",
            zeroLineColor: "rgba(255, 255, 255, 0.2)"
          }
        }],
        yAxes: [{
          stacked: true,
          ticks: {
            fontColor: "#FFF",
            fontSize: 20,
            beginAtZero: true,
            userCallback: function (label, index, labels) {
              if (Math.floor(label) === label) {
                return label;
              }
            }
          },
          gridLines: {
            tickMarkLength: 10,
            color: "rgba(255, 255, 255, 0.2)",
            zeroLineColor: "rgba(255, 255, 255, 0.2)"
          }
        }]
      },
      // 凡例非表示
      legend: {
        labels: {
          fontSize: 20,
          fontFamily: '"メイリオ", Meiryo, "ヒラギノ角ゴ Pro W3", "Hiragino Kaku Gothic Pro", Osaka, "ＭＳ Ｐゴシック", "MS PGothic", sans-serif',
          fontColor: "rgba(255, 255, 255, 1)"
        },
      }, 
      // ツールチップ非表示
      tooltips: {
        enabled: false
      },
      animation: false,
      responsive: false
    }
  });
}

/**
 * グラフ更新用のデータを作成します
 */
SC9L10108.createGraphData = function (data) {

  // グラフデータ作成
  var barChartData = {}
  barChartData.labels = data.GraphData.Labels;

  // 洗車機能有効/無効
  if (data.KbWashManage == "1") {
    // 洗車機能が有効の場合、アンドン「洗車」を表示
    if (data.GraphData.Plan != null && data.GraphData.Actual != null) {
      barChartData.datasets = [
        { label: SC9L10108.CONST.LB_NAME.PLN_SW, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SW, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SW, data: data.GraphData.Plan.CarWash },
        { label: SC9L10108.CONST.LB_NAME.PLN_SC, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SC, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SC, data: data.GraphData.Plan.Service },
        { label: SC9L10108.CONST.LB_NAME.PLN_SH, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SH, data: data.GraphData.Plan.Opportunity },
        { label: SC9L10108.CONST.LB_NAME.PLN_TH, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_TH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_TH, data: data.GraphData.Plan.Other },
        { label: SC9L10108.CONST.LB_NAME.ACT_SW, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SW, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SW, data: data.GraphData.Actual.CarWash },
        { label: SC9L10108.CONST.LB_NAME.ACT_SC, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SC, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SC, data: data.GraphData.Actual.Service },
        { label: SC9L10108.CONST.LB_NAME.ACT_SH, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SH, data: data.GraphData.Actual.Opportunity },
        { label: SC9L10108.CONST.LB_NAME.ACT_TH, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_TH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_TH, data: data.GraphData.Actual.Other }
      ];
    } else if (data.GraphData.Plan == null) {
      barChartData.datasets = [
        { label: SC9L10108.CONST.LB_NAME.ACT_SW, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SW, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SW, data: data.GraphData.Actual.CarWash },
        { label: SC9L10108.CONST.LB_NAME.ACT_SC, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SC, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SC, data: data.GraphData.Actual.Service },
        { label: SC9L10108.CONST.LB_NAME.ACT_SH, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SH, data: data.GraphData.Actual.Opportunity },
        { label: SC9L10108.CONST.LB_NAME.ACT_TH, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_TH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_TH, data: data.GraphData.Actual.Other }
      ];
    } else {
      barChartData.datasets = [
        { label: SC9L10108.CONST.LB_NAME.PLN_SW, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SW, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SW, data: data.GraphData.Plan.CarWash },
        { label: SC9L10108.CONST.LB_NAME.PLN_SC, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SC, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SC, data: data.GraphData.Plan.Service },
        { label: SC9L10108.CONST.LB_NAME.PLN_SH, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SH, data: data.GraphData.Plan.Opportunity },
        { label: SC9L10108.CONST.LB_NAME.PLN_TH, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_TH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_TH, data: data.GraphData.Plan.Other }
      ];
    }
  } else {
    // 洗車機能が無効の場合、アンドン「洗車」を非表示
    if (data.GraphData.Plan != null && data.GraphData.Actual != null) {
      barChartData.datasets = [
        { label: SC9L10108.CONST.LB_NAME.PLN_SC, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SC, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SC, data: data.GraphData.Plan.Service },
        { label: SC9L10108.CONST.LB_NAME.PLN_SH, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SH, data: data.GraphData.Plan.Opportunity },
        { label: SC9L10108.CONST.LB_NAME.PLN_TH, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_TH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_TH, data: data.GraphData.Plan.Other },
        { label: SC9L10108.CONST.LB_NAME.ACT_SC, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SC, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SC, data: data.GraphData.Actual.Service },
        { label: SC9L10108.CONST.LB_NAME.ACT_SH, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SH, data: data.GraphData.Actual.Opportunity },
        { label: SC9L10108.CONST.LB_NAME.ACT_TH, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_TH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_TH, data: data.GraphData.Actual.Other }
      ];
    } else if (data.GraphData.Plan == null) {
      barChartData.datasets = [
        { label: SC9L10108.CONST.LB_NAME.ACT_SC, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SC, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SC, data: data.GraphData.Actual.Service },
        { label: SC9L10108.CONST.LB_NAME.ACT_SH, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_SH, data: data.GraphData.Actual.Opportunity },
        { label: SC9L10108.CONST.LB_NAME.ACT_TH, stack: SC9L10108.CONST.STACK_TYPE.ACT, backgroundColor: SC9L10108.CONST.BG_COLOR.ACT_TH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.ACT_TH, data: data.GraphData.Actual.Other }
      ];
    } else {
      barChartData.datasets = [
        { label: SC9L10108.CONST.LB_NAME.PLN_SC, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SC, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SC, data: data.GraphData.Plan.Service },
        { label: SC9L10108.CONST.LB_NAME.PLN_SH, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_SH, data: data.GraphData.Plan.Opportunity },
        { label: SC9L10108.CONST.LB_NAME.PLN_TH, stack: SC9L10108.CONST.STACK_TYPE.PLN, backgroundColor: SC9L10108.CONST.BG_COLOR.PLN_TH, hoverBackgroundColor: SC9L10108.CONST.BG_COLOR.PLN_TH, data: data.GraphData.Plan.Other }
      ];
    }
  }

  return barChartData;
}

$(function () {

  // 画面読み込み時
  $(document).ready(function () {
    SC9L10108.init();
  });

  // 対象時間変更時
  $(document).on("change", "#SC9L10108-timeSelecter", function () {
    // フォーカスを外す
    SC9L10108.changeTargetTime();
  });

  // 表示条件切り替え
  $(document).on("change", ".display-type", function () {

    // チェックを外した場合
    if (!$('#display-type-plan').prop('checked') && !$('#display-type-actual').prop('checked')) {

      //全ての項目がチェックされていない場合、チェックを戻す
      $(this).prop('checked', true);

      return;
    }

    // 画面リロード
    SC9L10108.update();
  });

  // 閉じるボタン押下
  $(document).on("click", ".common-details-close", function () {
    // フォーカスを外す
    if (window.parent.SC9L10108POPUP == undefined || (typeof window.parent.SC9L10108POPUP.Hide) !== "function") {
      return;
    }
    window.parent.SC9L10108POPUP.Hide();
  });

});