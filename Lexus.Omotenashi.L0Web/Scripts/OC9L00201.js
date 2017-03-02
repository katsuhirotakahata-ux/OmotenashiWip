/**
 * @fileoverview ログ出力で利用するJavaScript
 */

OC9L00201 = function () {
};

// コントローラーのパス
OC9L00201.ControllerPath = '/OC9L00201';

// ログの最大保持数
OC9L00201.MaxLoggingCount = 1000;

// テスト用
OC9L00201.GetLog = function () {
  var logs = '';
  for (var i = 1; i <= localStorage.systemConfLogCounter; i++) {
    var log = OC9L00201.GetItemFromStorage('Log' + i)
    if (log) {
      logs += (log + '\r\n');
    }
  }
  console.log(logs);
}


OC9L00201.UploadLog = function() {
  var dfd = new jQuery.Deferred();
  var logs = '';
  for (var i = 1; i <= localStorage.systemConfLogCounter; i++) {
    var log = OC9L00201.GetItemFromStorage('Log' + i)
    if (log) {
      logs += (log + '\r\n');
    }
  }
  
  $.ajax({
    type: 'POST',
    url: OC9L00201.ControllerPath + '/UploadLog',
    data: {
      'logs': logs,
    },
    success: function(data) {
      dfd.resolve();
    },
    error: function (XMLHttpRequest, textStatus, errorThrown) {
      console.error(XMLHttpRequest);
      console.error('ログの出力に失敗: ' + XMLHttpRequest, textStatus, errorThrown);
      dfd.reject('ログの出力に失敗: ' + XMLHttpRequest);
    }
  });
  return dfd.promise();
}

// 保存
OC9L00201.SetLocalStorage = function (key, data) {
  // データ容量のチェック
  var storageItem = JSON.stringify(data);
  if (storageItem.length > 2097152) {
    // 容量オーバー
    throw new Error('data size must be under 4MB.' + OC9L00201.GetCallStackString());
  } else {
    try {
      window.localStorage.setItem(key, data);
    } catch (e) {
      OC9L00201.TraceWarning('LocalSetErr:' + key + '|' + storageItem.length);
      OC9L00201.TraceWarning('e=' + OC9L00201.GetDetailError(e));

      throw new Error('Local storage quota exceeded.' + OC9L00201.GetCallStackString());
    }
  }
}

// 取得
OC9L00201.GetLocalStorage = function (key) {
  // データ保存のキーの型チェック
  if ($.type(key) != 'string') {
    throw new Error('key must be string but is ' + $.type(key)
+ OC9L00201.GetCallStackString());
  }
  return OC9L00201.GetItemFromStorage(key);
}

// 削除
OC9L00201.RemoveLocalItem = function (key) {
  // データ保存のキーの型チェック
  if ($.type(key) != 'string') {
    throw new Error('key must be string but is ' + $.type(key)
+ OC9L00201.GetCallStackString());
  }
  window.localStorage.removeItem(key);
}

OC9L00201.GetItemFromStorage = function (key) {
  var item;
  try {
    item = window.localStorage[key];
    if (item !== void 0) {
      return JSON.parse(window.localStorage.getItem(key));
    }
  } catch (e) {
    OC9L00201.TraceWarning('Failed to parse json. storage['
+ key + ']=' + JSON.stringify(item) + '). error='
+ OC9L00201.GetDetailError(e));
  }
  return null;
}

OC9L00201.GetCallStackString = function () {
  var stackTrace;
  try { throw new Error(); } catch (e) { stackTrace = e.stack; }

  var removeRegex = /^Error[^\r\n]*[\r\n]*[^\r\n]*/;
  if (stackTrace && removeRegex.test(stackTrace)) {
    return stackTrace.replace(removeRegex, '');
  }
  else {
    return '';
  }
}

/**
 * エラーオブジェクトからスタックトレースなどを含むエラー詳細を取得.
 * @param {Error} error エラーオブジェクト
 * @return {String} エラー詳細
 */
OC9L00201.GetDetailError = function (error) {
  var ua = navigator.userAgent;
  return (/like Mac OS X/i).test(ua) ? error.name + ':' + error.message + '\n\tat ' + error.stack.replace(/(\n)/g, '\n\tat $1')
  : (/Firefox/i).test(ua) ? (error.message + '\n' + error.stack.replace(/(.+)/g, '\tat $1'))
  : (error.stack || error.message + ' at ' + error.sourceURL + ':' + error.line);
}

OC9L00201.TraceWarning = function (message) {
  // コンソールとLocalStorageどちらへも出力
  console.warn(message);
  OC9L00201.LoggingLocalStrage('WARN,' + message);
}

OC9L00201.LoggingLocalStrage = function (message) {
  // 直前のログ出力時カウンタ抽出
  var logCounter = parseInt(localStorage.systemConfLogCounter, 10);
  // 値が無い場合 前回は0として換算（1からはじめる）
  if (isNaN(logCounter) || $.type(logCounter) != 'number') {
    logCounter = 0;
  }

  // ログの整形
  var log = OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + message;

  // ログカウンタをインクリメント & 保存
  logCounter = logCounter + 1;

  if (logCounter / OC9L00201.MaxLoggingCount >= 1) {
    localStorage.systemConfLogCyclic = '1';
  }
  localStorage.systemConfLogCounter = logCounter % OC9L00201.MaxLoggingCount;

  // ログ出力
  localStorage['Log' + logCounter] = JSON.stringify(log);
}

/**
 * UTC日時の取得
 *
 * @return {Object}  utc日時
 */
OC9L00201.UtcDateTime = function () {
  var objDate = new Date();
  var nowDate = objDate.getTime();

  // UTC時刻に変換
  return new Date(nowDate + objDate.getTimezoneOffset() * 60 * 1000);

}

/**
 * 日付をフォーマットする
 * @param  {Date}   aDate     日付
 * @param  {String} [aFormat] フォーマット
 * @return {String}          フォーマット済み日付
 */
OC9L00201.FormatDate = function (date) {
  var format = format = 'YYYY/MM/DD hh:mm:ss SSS';
  format = format.replace(/YYYY/g, date.getFullYear());
  format = format.replace(/MM/g, ('0' + (date.getMonth() + 1)).slice(-2));
  format = format.replace(/DD/g, ('0' + date.getDate()).slice(-2));
  format = format.replace(/hh/g, ('0' + date.getHours()).slice(-2));
  format = format.replace(/mm/g, ('0' + date.getMinutes()).slice(-2));
  format = format.replace(/ss/g, ('0' + date.getSeconds()).slice(-2));
  if (format.match(/S/g)) {
    var milliSeconds = ('00' + date.getMilliseconds()).slice(-3);
    var length = format.match(/S/g).length;
    for (var i = 0; i < length; i++) format = format.replace(/S/, milliSeconds.substring(i, i + 1));
  }
  return format;
}

/**
 * WebSocket接続の初期化の上書き
 */
icrop.push._initializeWebSocket = function () {
  // WebSocket を使用してPC基盤へセッション確立
  var webSocket = new WebSocket(icrop.push.C_WEB_SOCKET_URL);

  // WebSocketID
  var webSocketId = '';

  // PINGを投げるタイミングを設定する(ミリ秒)
  var pingTimer = 10000;

  // PINGのログ出力用メッセージ
  var pingMessage = ' message : PING';

  // PONGをチェックするタイミングを設定する(ミリ秒)
  var pongTimer = 5000;

  // PONGのログ出力用メッセージ
  var pongMessage = ' message : PONG';

  // PONGのチェック後にPINGを投げるタイミング
  var pingInterval = pingTimer - pongTimer;

  // PONGを受け取っているかの判定用
  var pongFlag = false;

  // 直前のログ出力時カウンタ抽出
  var logCounter = parseInt(localStorage.systemConfLogCounter, 10);
  // 値が無い場合 前回は0として換算（1からはじめる）
  if (isNaN(logCounter) || $.type(logCounter) != 'number') {
    logCounter = 0;
  }

  // ログカウンタをインクリメント & 保存
  logCounter = logCounter + 1;

  if (logCounter / OC9L00201.MaxLoggingCount >= 1) {
    localStorage.systemConfLogCyclic = '1';
  }
  localStorage.systemConfLogCounter = logCounter % OC9L00201.MaxLoggingCount;


  // 初期化
  OC9L00201.ClearLog = function () {
    console.log('-- Clear Log Start ---' + OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + '-------------------------------');
    for (var i = 1; i <= localStorage.systemConfLogCounter; i++) {
      localStorage.removeItem('Log' + i);
    }

    logCounter = 1;
    localStorage.systemConfLogCounter = logCounter;
    localStorage.systemConfLogCyclic = '0';
    console.log('-- Clear Log End -----' + OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + '-------------------------------');

  }


  webSocket.onmessage = function (aEvent) {
    var start = aEvent.data.indexOf('<WebSocketID>');
    if (start != -1) {
      start += 13;
      var end = aEvent.data.indexOf('</WebSocketID>');
      var log = OC9L00201.GetLocalStorage('Log' + logCounter);
      webSocketId = '[WebSocketID:' + aEvent.data.substring(start, end) + ']';
      if (log) {
        localStorage['Log' + logCounter] = JSON.stringify(log + webSocketId);
      } else {
        localStorage['Log' + logCounter] = JSON.stringify(webSocketId);
      }
      return;
    } else {
      var log = OC9L00201.GetLocalStorage('Log' + logCounter);
      if (aEvent.data == 'PONG') {
        pongFlag = true;
        if (log) {
          localStorage['Log' + logCounter] = JSON.stringify(log + '\r\n' + OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + 'WebSocketService OnMessage. ' + webSocketId + pongMessage);
        } else {
          localStorage['Log' + logCounter] = JSON.stringify(OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + 'WebSocketService OnMessage. ' + webSocketId + pongMessage);
        }
        return;
      }
      if (log) {
        localStorage['Log' + logCounter] = JSON.stringify(log + '\r\n' + OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + 'WebSocketService OnMessage. ' + webSocketId);
      } else {
        localStorage['Log' + logCounter] = JSON.stringify(OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + 'WebSocketService OnMessage. ' + webSocketId);
      }
    }

    try {
      if ((typeof ReceiveXML) === "function") {
        ReceiveXML(aEvent.data);
        executed = true;
      } else {
        icrop.push._log("ReceiveXMLは関数ではありません");
      }
    }
    catch (e) {
      icrop.push._log("error at icrop.push._onmessageCallback aEvent.data="
        + aEvent.data + " - error=" + icrop.push._getDetailError(e));
    }
  }
  
  webSocket.onopen = function (aEvent) {
    // ログ出力
    localStorage['Log' + logCounter] = JSON.stringify(OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + 'WebSocketService OnOpended. ');
    icrop.push._log("called WebSocket#onopen");
    
    // 登録されているユーザを全て通知しなおす。
    for (var i = 0, l = icrop.push._loginUsers.length; i < l; i++) {
      var command = icrop.push._generateLoginXml(icrop.push._loginUsers[i]);
      icrop.push._websocket.send(command);
      icrop.push._log("icrop.push._executeWithWebSoket send aCommandString=" + command);
    }
    // キューに溜まっているコマンドを全て実行しキューを空にする
    while (icrop.push._commandQueue.length != 0) {
      var command = icrop.push._commandQueue.shift();
      icrop.push._websocket.send(command);
      icrop.push._log("icrop.push._executeWithWebSoket send aCommandString=" + command);
    }
    setTimeout(OC9L00201.SendPing, pingTimer);
  };

  webSocket.onclose = function (aEvent) {
    var log = OC9L00201.GetLocalStorage('Log' + logCounter);
    if (log) {
      localStorage['Log' + logCounter] = JSON.stringify(log + '\r\n' + OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + 'WebSocketService OnClosed. ' + webSocketId);
    } else {
      localStorage['Log' + logCounter] = JSON.stringify(OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + 'WebSocketService OnClosed. ' + webSocketId);
    }
    icrop.push._log("called WebSocket#onclose");
    icrop.push._websocket = null;

    // 切断されたら1秒後に再接続
    setTimeout(icrop.push._initializeWebSocket, 1000);
  };

  webSocket.onerror = function (aEvent) {
    var log = OC9L00201.GetLocalStorage('Log' + logCounter);
    if (log) {
      localStorage['Log' + logCounter] = JSON.stringify(log + '\r\n' + OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + 'WebSocketService OnError. ' + webSocketId);
    } else {
      localStorage['Log' + logCounter] = JSON.stringify(OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + 'WebSocketService OnError. ' + webSocketId);
    }
    icrop.push._log("called WebSocket#onerror");
    icrop.push._log(aEvent);
  };

  // pingを送信する
  OC9L00201.SendPing = function () {
    icrop.push._websocket.send('PING');
    var log = OC9L00201.GetLocalStorage('Log' + logCounter);
    if (log) {
      localStorage['Log' + logCounter] = JSON.stringify(log + '\r\n' + OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + 'WebSocketService Send. ' + webSocketId + pingMessage);
    } else {
      localStorage['Log' + logCounter] = JSON.stringify(OC9L00201.FormatDate(OC9L00201.UtcDateTime()) + ',' + 'WebSocketService Send. ' + webSocketId + pingMessage);
    }
    setTimeout(OC9L00201.CheckPong, pongTimer);
  }

  // pongを受け取ったかを確認する
  OC9L00201.CheckPong = function () {
    if (pongFlag) {
      pongFlag = false;
      setTimeout(OC9L00201.SendPing, pingInterval);
    } else {
      // 切断されたら1秒後に再接続
      setTimeout(icrop.push._initializeWebSocket, 1000);
    }
  }

  icrop.push._websocket = webSocket;
};

// 画面遷移イベント
window.onbeforeunload = function() {
  $.when(
    OC9L00201.UploadLog())
  .done(function() {
    OC9L00201.ClearLog();
  });
}

// ログを出力
OC9L00201.NextDayUploadLog = function () {
  $.when(
    OC9L00201.UploadLog())
  .done(function() {
    OC9L00201.ClearLog();
  });
}

// 1時間に1回実行する
setInterval(OC9L00201.NextDayUploadLog, 3600000);