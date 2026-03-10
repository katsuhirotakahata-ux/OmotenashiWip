/**
 * @date picker control
 * @date 2017-11-13
 * @author LeiKW
*/

/**   
 * Month Picker
 * @param   inputObj  The input object want to contain date.
 * @param   dateFormatStyle  Default Date Formatter is "yyyy/MM", you could use your own defined format.
 * @param   beginDate Default value is 1990-01
 * @param   endDate   Default value is 2020-01
 * @param   lang      0(English)|1(Chinese)  Default Language is 0(English).
 */
function setmonth(inputObj, dateFormatStyle, beginDate, endDate, lang) {
	if (null == inputObj) { return null; }
	new Calendar(inputObj, dateFormatStyle, beginDate, endDate, lang, "m").show();
	event = event || window.event;
	if (event.stopPropagation) {
		event.stopPropagation();
	} else {
		event.cancelBubble = true;
	}
	document.onclick = function () {
		document.getElementById("calendar").style.visibility = "hidden";
	}
}

/**   
 * Parse Date value from String   
 * @param format the pattern of date   
 */
String.prototype.toDate = function (format) {
	if (null == format) format = "yyyy/MM/dd";
	var pattern = format.replace("yyyy", "(\\~1{4})").replace("yy", "(\\~1{2})")
		.replace("MM", "(\\~1{2})").replace("M", "(\\~1{1,2})")
		.replace("dd", "(\\~1{2})").replace("d", "(\\~1{1,2})").replace(/~1/g, "d");

	var returnDate;
	if (new RegExp(pattern).test(this)) {
		var yPos = format.indexOf("yyyy");
		var mPos = format.indexOf("MM");
		var dPos = format.indexOf("dd");
		if (mPos == -1) mPos = format.indexOf("M");
		if (yPos == -1) yPos = format.indexOf("yy");
		if (dPos == -1) dPos = format.indexOf("d");
		var pos = new Array(yPos + "y", mPos + "m", dPos + "d");
		var data = { y: 0, m: 0, d: 1 };
		var m = this.match(pattern);
		for (var i = 1; i < m.length; i++) {
			if (i == 0) return;
			var flag = pos[i - 1].split('')[1];
			data[flag] = m[i];
			//alert(pos[i-1] + ",flag:"+flag + ",i:" + i + "," + data[flag]);
		};

		if (data.y.toString().length == 2) {
			data.y = parseInt("20" + data.y);
		}
		data.m = data.m - 1;
		returnDate = new Date(data.y, data.m, data.d);
	}
	if (returnDate == null || isNaN(returnDate)) returnDate = new Date();
	return returnDate;

};

/**   
 * Date Format 
 * @param style date format like 'yyyyMMdd'
 */
Date.prototype.format = function (style) {
	var o = {
		"M+": this.getMonth() + 1, //month   
		"d+": this.getDate(),      //day   
		"h+": this.getHours(),     //hour   
		"m+": this.getMinutes(),   //minute   
		"s+": this.getSeconds(),   //second   
		"w+": "æ—¥ä¸€äºŒä¸‰å››äº”å…­".charAt(this.getDay()),   //week   
		"q+": Math.floor((this.getMonth() + 3) / 3),  //quarter   
		"S": this.getMilliseconds() //millisecond   
	}
	if (/(y+)/.test(style)) {
		style = style.replace(RegExp.$1, (this.getFullYear() + "").substr(4 - RegExp.$1.length));
	}
	for (var k in o) {
		if (new RegExp("(" + k + ")").test(style)) {
			style = style.replace(RegExp.$1, RegExp.$1.length == 1 ? o[k] : ("00" + o[k]).substr(("" + o[k]).length));
		}
	}
	return style;
};

/**
Date add by interval
@param interval y  Year,m  Month,d  Day,w  Week
@param number

*/
Date.prototype.dateAdd = function (interval, number) {
	switch (interval) {
		case "y":
			return new Date(this.getFullYear() + number, this.getMonth(), this.getDate());
			break;
		case "m":
			return new Date(this.getFullYear(), this.getMonth() + number, checkDate(this.getFullYear(), this.getMonth() + number, this.getDate()));
			break;
		case "d":
			return new Date(this.getFullYear(), this.getMonth(), this.getDate() + number);
			break;
		case "w":
			return new Date(this.getFullYear(), this.getMonth(), 7 * number + this.getDate());
			break;
	}
}

function checkDate(year, month, date) {
	var enddate = ["31", "28", "31", "30", "31", "30", "31", "31", "30", "31", "30", "31"];
	var returnDate = "";
	if (year % 4 == 0) {
		enddate[1] = "29";
	}
	if (date > enddate[month]) {
		returnDate = enddate[month];
	} else {
		returnDate = date;
	}
	return returnDate;
}

/**
Calendar language pack
default support english and chinese,if you want to add some other language, please extend it.
*/
Calendar.language = {
	"title": [["", ""], ["å¹´", "æœˆ"]],
	"months": [["JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC"],
	["ä¸€æœˆ", "äºŒæœˆ", "ä¸‰æœˆ", "å››æœˆ", "äº”æœˆ", "å…­æœˆ", "ä¸ƒæœˆ", "å…«æœˆ", "ä¹æœˆ", "åæœˆ", "åä¸€æœˆ", "åäºŒæœˆ"]
	],
	"weeks": [["S", "M", "T", "W", "T", "F", "S"],
	["æ—¥", "ä¸€", "äºŒ", "ä¸‰", "å››", "äº”", "å…­"]
	],
	weekday: ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"],
	"clear": [["Clear"], ["æ¸…ç©º"]],
	"today": [["Today", "Current"], ["ä»Šå¤©", "å½“æœˆ"]],
	"close": [["Close"], ["å…³é—­"]]
};

/**   
 * Calendar class 
 * @param   beginDate 1990-01-01
 * @param   endDate   2020-01-01
 * @param   lang      0(English)|1(Chinese)  
 * @param   dateFormatStyle  "yyyy/MM/dd";
 * @param   type  d Date Picker/m Month Picker 
 * @version 2010-08-20
 * @author  Coral(coraldane@gmail.com) 
 * @update 
 */
function Calendar(inputObj, dateFormatStyle, beginDate, endDate, lang, type) {

	this.beginDate = "1000/01/01".toDate();
	this.endDate = "9999/01/01".toDate();
	this.lang = 0; //default language
	this.type = "d";
	this.dateFormatStyle = "yyyy/MM/dd";
	this.submittype = true;

	if (null != type) {
		this.type = type;
		if ("m" == this.type) {
			this.dateFormatStyle = "yyyy/MM";
		}
	}

	//if (dateFormatStyle != null){
	//  this.dateFormatStyle = dateFormatStyle;
	//}

	if (dateFormatStyle == false) {
		this.submittype = dateFormatStyle;
	}


	this.currentDate = new Date();

	var currDate = new Date();
	this.date = currDate;
	if (null != inputObj.value && "" != inputObj.value) {
		this.date = inputObj.value.toDate(this.dateFormatStyle);
	} else {
		if (currDate.getDate() >= month_start) {
			currDate.setMonth(currDate.getMonth() + 1);
			this.date = currDate;
		}
	}


	if (null != beginDate) {
		this.beginDate = beginDate;
	}
	if (null != endDate) {
		this.endDate = endDate;
	}
	if (lang != null) {
		this.lang = lang;
	}

	this.dateControl = inputObj;

	this.panel = document.getElementById("calendar");
	if (this.panel == null) {
		this.draw();
		this.panel = document.getElementById("calendar");
		this.bingEvent();
	} else {
		$(this.panel).remove();
		this.draw();
		this.panel = document.getElementById("calendar");
		this.bingEvent();
	}

}



Calendar.prototype.draw = function () {
	var currDate = this.date.format("yyyy/MM").toDate("yyyy/MM");
	if (currDate < this.beginDate) {
		this.date = this.beginDate;
	}

	if (currDate > this.endDate) {
		this.date = this.endDate;
	}

	this.year = this.date.getFullYear();
	this.month = this.date.getMonth();

	var thisMonthFirstDate = this.date.dateAdd("d", 1 - this.date.getDate());
	var lastMonthEndDate = thisMonthFirstDate.dateAdd("d", -1);
	var lastMonthDate = thisMonthFirstDate.getDay();
	lastMonthEndDate = lastMonthEndDate.getDate();
	var thisMonthLastDate = thisMonthFirstDate.dateAdd("m", 1).dateAdd("d", -1);
	var thisMonthEndDate = thisMonthLastDate.getDate();
	var thisMonthEndDay = thisMonthLastDate.getDay();

	var lis = "<div id='calendar' class='calendar' style='width:";
	if ("d" == this.type) {
		lis += "150";
	} else {
		lis += "150";
	}
	lis += "px;'>";
	lis += "<div class='calendarTitle'><ul>";
	lis += "<li id='PrevYear' class='mark' style='width:12%;' title='Previous Year'>&laquo;</li>";
	if ("d" == this.type) {
		lis += "<li id='PrevMonth' class='mark' style='width:12%;' title='Previous Month'>&lsaquo;</li>";
		lis += "<li style='width:30%;'><span id='selectThisYear' class='selectThisYear'>" + this.date.getFullYear() + "</span>" + Calendar.language["title"][this.lang][0] + "</li>";
		if (0 == this.lang) {
			lis += "<li style='width:20%;'><span id='selectThisMonth' class='selectThisMonth'>" + Calendar.language["months"][this.lang][this.date.getMonth()] + "</span></li>";
		} else {
			lis += "<li style='width:20%;'><span id='selectThisMonth' class='selectThisMonth'>" + (this.date.getMonth() + 1) + "</span>" + Calendar.language["title"][this.lang][1] + "</li>";
		}
		lis += "<li id='NextMonth' class='mark' style='width:12%;' title='Next Month'>&rsaquo;</li>";
		lis += "<li id='NextYear' class='mark' style='width:12%;' title='Next Year'>&raquo;</li></ul></div>";
		lis += "<div class='calendarBody'>";
		lis += "<ul class='day'>";
		for (var i = 0; i < Calendar.language.weeks[this.lang].length; i++) {
			lis += "<li title='" + Calendar.language.weekday[i] + "'>" + Calendar.language.weeks[this.lang][i] + "</li>";
		}
		lis += "</ul><ul class='date' id='thisMonthDate'>";
		var lastMonthLis = "";
		for (var i = 0; i < lastMonthDate; i++) { // Last Month's Date
			//alert(lastMonthDate + "," + lastMonthEndDate);
			lastMonthLis = "<li class='lastMonthDate'>" + lastMonthEndDate + "</li>" + lastMonthLis;
			lastMonthEndDate--;
		}
		lis += lastMonthLis;
		for (i = 1; i <= thisMonthEndDate; i++) { // Current Month's Date
			var currentDate = thisMonthFirstDate.dateAdd("d", (i - 1));
			if (currentDate < this.beginDate || currentDate > this.endDate) {
				lis += "<li class='lastMonthDate'>" + i + "</li>";
				continue;
			}
			lis += "<li class='thisMonth' title='" + currentDate.format("yyyy/MM/dd") + "'><a href='javascript:void(0);' ";
			if (currentDate.format("yyyy/MM/dd") == (this.date).format("yyyy/MM/dd")) {
				lis += "class='today' ";
			}
			lis += ">" + i + "</a></li>";
		}
		var j = 1;
		for (i = thisMonthEndDay; i < 6; i++) { // Next Month's Date
			lis += "<li class='nextMonthDate'>" + j + "</li>";
			j++;
		}
		lis += "</ul>"

		lis += "</div>";//close calendarBody
		lis += "<div class='calendarBottom'><ul>";
		lis += "<li id='emptyCalendar' style='width:27%;' title='Clear'>" + Calendar.language.clear[this.lang] + "</li>";
		lis += "<li id='selectCurrent' style='width:45%;' title='Today'>" + Calendar.language.today[this.lang][0] + "</li>";
	} else {
		lis += "<li style='width:74%;'><span id='selectThisYear' class='selectThisYear'>" + this.date.getFullYear() + "</span>" + Calendar.language["title"][this.lang][0] + "</li>";
		lis += "<li id='NextYear' class='mark' style='width:12%;' title='Next Year'>&raquo;</li></ul></div>";
		lis += "<div class='calendarBody'>";
		lis += "</ul><ul class='month' id='thisMonth'>";
		for (var i = 1; i <= 12; i++) {
			var currentDate = (this.year + "/" + (i > 9 ? i : "0" + i)).toDate("yyyy/MM");
			if (currentDate < this.beginDate || currentDate > this.endDate) {
				lis += "<li class='lastMonthDate'>" + i + "</li>";
				continue;
			}
			lis += "<li class='thisMonth' title='" + this.year + "/" + (i > 9 ? i : "0" + i) + "/01'><a href='javascript:void(0);'";
			if ((this.year + "/" + (i > 9 ? i : "0" + i)) == (this.date).format("yyyy/MM")) {
				lis += " class='today' ";
			}
			lis += ">" + i + "</a></li>";
		}
		lis += "</ul>"

		lis += "</div>";//close calendarBody
		lis += "<div class='calendarBottom'><ul>";
		lis += "<li id='emptyCalendar' style='width:27%;' title='Clear'>" + Calendar.language.clear[this.lang] + "</li>";
		lis += "<li id='selectCurrent' style='width:45%;' title='Current Month'>" + Calendar.language.today[this.lang][1] + "</li>";
	}

	lis += "<li id='closeCalendar' style='width:27%;' title='Close'>" + Calendar.language.close[this.lang] + "</li>";
	lis += "</ul></div>";//close calendarBottom
	lis += "</div>";//close calendar

	document.body.insertAdjacentHTML("beforeend", lis);
}

/**
* Bind Click Event into Calendar
*/
Calendar.prototype.bingEvent = function () {
	var calendar = this;

	this.setAutoHeight();


	this.getElementById("selectCurrent").onclick = function () {
		calendar.date = new Date();
		if (calendar.date.getDate() >= month_start) {
			calendar.date.setMonth(calendar.date.getMonth() + 1)
			calendar.valueSelected(calendar.date);
		} else {
			calendar.valueSelected(calendar.date);
		}

		event = event || window.event;
		if (event.stopPropagation) {
			event.stopPropagation();
		} else {
			event.cancelBubble = true;
		}
	}
	this.getElementById("emptyCalendar").onclick = function () {
		calendar.dateControl.value = "";
		event = event || window.event;
		if (event.stopPropagation) {
			event.stopPropagation();
		} else {
			event.cancelBubble = true;
		}
	}
	this.getElementById("closeCalendar").onclick = function () {
		calendar.hide();
	}

	this.getElementById("PrevYear").onclick = function (event) {
		calendar.date = calendar.date.dateAdd("y", -1);
		document.getElementById("selectThisYear").innerText = calendar.date.getFullYear();
		event = event || window.event;
		if (event.stopPropagation) {
			event.stopPropagation();
		} else {
			event.cancelBubble = true;
		}
	}


	this.getElementById("NextYear").onclick = function (event) {
		calendar.date = calendar.date.dateAdd("y", 1);
		document.getElementById("selectThisYear").innerText = calendar.date.getFullYear();
		event = event || window.event;
		if (event.stopPropagation) {
			event.stopPropagation();
		} else {
			event.cancelBubble = true;
		}
	}


	this.getElementById("selectThisYear").onclick = function () {
		//if(document.getElementById("selectThisYear").firstChild.nodeName!="SELECT"){
		//    calendar.selectThisYear(calendar);
		//}
		event = event || window.event;
		if (event.stopPropagation) {
			event.stopPropagation();
		} else {
			event.cancelBubble = true;
		}
	}


	var elements = getElementsByClassName(this.document, "li", "thisMonth");

	for (var i = 0; i < elements.length; i++) {
		elements[i].onclick = function () {
			var selectedMonth = this.title.toDate().getMonth();
			calendar.date.setMonth(selectedMonth)
			calendar.valueSelected(calendar.date);
			calendar.hide();
		}
	}

}

Calendar.prototype.selectThisYear = function (e) {
	var calendar = e;
	var curYear = calendar.date.getFullYear();
	var beginYear = calendar.beginDate.getFullYear();
	var endYear = calendar.endDate.getFullYear();
	var spanObj = calendar.getElementById("selectThisYear");
	var selectStr = "<select style='font-size:10px;'>";
	for (var i = endYear; i >= beginYear; i--) {
		selectStr += "<option value='" + i + "'>" + i + "</option>";
	}
	selectStr += "</select>";
	spanObj.innerHTML = selectStr;
	var selectYearObj = spanObj.childNodes[0];
	selectYearObj.value = curYear;
	selectYearObj.onchange = function () {
		calendar.date.setFullYear(selectYearObj.value);
	}
}

Calendar.prototype.selectThisMonth = function () {
	var calendar = this;
	var curMonth = this.date.getMonth() + 1;
	var curYear = this.date.getFullYear();
	var endYear = this.endDate.getFullYear();
	var endMonth = 12;
	if (curYear == endYear) {
		endMonth = this.endDate.getMonth + 1;
	}
	var spanObj = this.getElementById("selectThisMonth");
	var selectStr = "<select style='font-size:10px;'>";
	for (var i = 1; i <= endMonth; i++) {
		selectStr += "<option value='" + i + "'>" + Calendar.language["months"][this.lang][i - 1] + "</option>";
	}
	selectStr += "</select>";
	spanObj.innerHTML = selectStr;
	var selectMonthObj = spanObj.childNodes(0);
	selectMonthObj.value = curMonth;
	selectMonthObj.onchange = function () {
		calendar.date.setMonth(selectMonthObj.value - 1);
	}
}

Calendar.prototype.valueSelected = function (date) {
	this.dateControl.value = date.format(this.dateFormatStyle);
	if (this.submittype) {
		document.forms[0].submit();
	}
	$(this.dateControl).trigger("input");
}

/**
* Set Auto Height for Calendar Panel Div
*/
Calendar.prototype.setAutoHeight = function () {
	// var height = this.document.body.scrollHeight;
	// var width = this.getElementById("calendar").style.width;
	// width = (parseInt(width.substr(0,width.length-1)) + 2) + "px";
	// //this.iframe.style.height = height;
	// this.panel.style.height = height;
	// this.panel.style.width = width;
}

//Extend document.getElementById(id)
Calendar.prototype.getElementById = function (id) {
	//   if (typeof(id) != "string" || id == "") return null;
	//   if(null == this.document) return null;
	//   if (this.document.getElementById) return this.document.getElementById(id);   
	//   if (this.document.all) return this.document.all(id);   
	//   try {return eval(id);} catch(e){ return null;}   

	return document.getElementById(id);
}

//Extend object.getElementsByTagName(tagName)   
Calendar.prototype.getElementsByTagName = function (tagName) {
	if (null == this.document) return null;
	if (this.document.getElementsByTagName) return this.document.getElementsByTagName(tagName);
	if (this.document.all) return this.document.all.tags(tagName);
}

/**
* Find a HTML Object by TagName and className
* @param oElm  parentNode Object
* @param strTagName tag name want to find
* @param strClassName class name
*/
function getElementsByClassName(oElm, strTagName, strClassName) {
	var arrElements = document.getElementsByTagName(strTagName);
	var arrReturnElements = new Array();
	strClassName = strClassName.replace(/\-/g, "\\-");
	var oRegExp = new RegExp("(^|\\s)" + strClassName + "(\\s|$)");
	var oElement;
	for (var i = 0; i < arrElements.length; i++) {
		oElement = arrElements[i];
		if (oRegExp.test(oElement.className)) {
			arrReturnElements.push(oElement);
		}
	}
	return (arrReturnElements)
}


//find the absolute position
Calendar.prototype.getAbsPoint = function (e) {
	//var x = e.offsetLeft;   
	//var y = e.offsetTop;   
	//while(e = e.offsetParent){   
	//  x += e.offsetLeft;   
	//  y += e.offsetTop;   
	//}   
	//var x = $(e).position().left;
	var x = $(e).position().left + $(e).offsetParent().offset().left;
	var y = $(e).position().top + $(e).offsetParent().offset().top;
	return { "x": x, "y": y };
}


Calendar.prototype.show = function () {
	var xy = this.getAbsPoint(this.dateControl);
	this.panel.style.left = xy.x + "px";
	this.panel.style.top = (xy.y + this.dateControl.offsetHeight) + "px";
	this.setDisplayStyle("select", "hidden");
	this.panel.style.visibility = "visible";
}

//Hide Calendar   
Calendar.prototype.hide = function () {
	this.setDisplayStyle("select", "visible");
	this.panel.style.visibility = "hidden";
	document.getElementById("selectThisYear").innerText = this.date.getFullYear();
}

//Set Calendar Picker visible or invisible
Calendar.prototype.setDisplayStyle = function (tagName, style) {
	//   var tags = this.getElementsByTagName(tagName)   
	//   for(var i = 0; i < tags.length; i++) {   
	//     if (tagName.toLowerCase() == "select" && 
	//        (tags[i].name == "calendarYear" ||   
	//       tags[i].name == "calendarMonth")){   
	//       continue;
	//     }
	//     tags[i].style.visibility = style;   
	//   }
}
