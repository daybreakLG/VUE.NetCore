// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
window.httpRequest = (function () {

    function setQueryValue(url, queryName, value) {
        var reg = new RegExp('(&|\\?)' + queryName + '=([^&]*)(&|$)', 'i');

        return url.replace(reg, '$1' + queryName + '=' + encodeURIComponent(value) + '$3');
    }

    function getUrl(url) {
        //注：这里不能使用decodeURIComponent解码url因为有些参数可能传递的就是网址，一担解码后正则匹配就会出错
        //如:1.apsx?returnUrl=/home?id=1&name=2
        return (url || window.location.pathname + window.location.search).toLowerCase();
    }

    function getQuery(url) {
        return getUrl(url).split('?')[1];
    }

    var request = {
        parseQueryString: function (url) {

            var items = getQuery(url).split('&');
            var result = {};
            var arr;
            for (var i = 0; i < items.length; i++) {
                arr = items[i].split("=");
                result[arr[0]] = arr[1];
            }
            return result;
        },
        //取获参数值
        getQueryValue: function (queryName, url) {

            var match = getUrl(url).match(new RegExp('(^|[&\?])' + queryName + '=([^&]*)(&|$)', 'i'));

            return match != null ? decodeURIComponent(match[2]) : null;
        },
        setQueryValue: function () {

            var query = arguments[0];

            if (typeof query === 'string') {
                return setQueryValue(getUrl(arguments[2]), query, arguments[1]);
            }
            else {
                var url = getUrl(arguments[1]);
                for (var name in query) {
                    url = setQueryValue(url, name, query[name]);
                }

                return url;
            }
        }
    };

    return request;
})();

if (window.httpContent) {
    window.httpContent.request = window.httpRequest;
}


(function flexible(window, document) {
    var docEl = document.documentelement
    var dpr = window.devicePixelRatio || 1

    // adjust body font size
    function setBodyFontSize() {
        if (document.body) {
            document.body.style.fontSize = (12 * dpr) + 'px'
        }
        else {
            document.addEventListener('DOMContentLoaded', setBodyFontSize)
        }
    }
    setBodyFontSize();

    // set 1rem = viewWidth / 10
    function setRemUnit() {
        var rem = docEl.clientWidth / 10
        docEl.style.fontSize = rem + 'px'
    }

    setRemUnit()

    // reset rem unit on page resize
    window.addEventListener('resize', setRemUnit)
    window.addEventListener('pageshow', function (e) {
        if (e.persisted) {
            setRemUnit()
        }
    })

    // detect 0.5px supports
    if (dpr >= 2) {
        var fakeBody = document.createElement('body')
        var testElement = document.createElement('div')
        testElement.style.border = '.5px solid transparent'
        fakeBody.appendChild(testElement)
        docEl.appendChild(fakeBody)
        if (testElement.offsetHeight === 1) {
            docEl.classList.add('hairlines')
        }
        docEl.removeChild(fakeBody)
    }
}(window, document))