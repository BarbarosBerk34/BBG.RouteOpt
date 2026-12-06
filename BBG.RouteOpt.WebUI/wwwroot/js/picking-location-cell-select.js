(function (window, $) {
    "use strict";

    if (!$) {
        return;
    }

    var COORDINATE_QUERY_REGEX = /^\(?\s*(\d+)\s*,\s*(\d+)\s*\)?$/;
    var OPTION_TURKISH_COORD_REGEX = /sat[\u0131i]r\s*[:=]?\s*(\d+)\s*,\s*s[\u00fcu]tun\s*[:=]?\s*(\d+)/i;
    var OPTION_PARENS_COORD_REGEX = /\(\s*(\d+)\s*,\s*(\d+)\s*\)/;
    var OPTION_RC_COORD_REGEX = /\bR\s*:\s*(\d+)\s*,\s*C\s*:\s*(\d+)\b/i;

    function normalizeText(value) {
        if (typeof value !== "string") {
            return "";
        }

        return value
            .toLocaleLowerCase("tr-TR")
            .replace(/\u0131/g, "i")
            .replace(/i\u0307/g, "i")
            .replace(/\u011f/g, "g")
            .replace(/\u00fc/g, "u")
            .replace(/\u015f/g, "s")
            .replace(/\u00f6/g, "o")
            .replace(/\u00e7/g, "c")
            .replace(/\s+/g, " ")
            .trim();
    }

    function parseCoordinateQuery(term) {
        if (typeof term !== "string") {
            return null;
        }

        var match = COORDINATE_QUERY_REGEX.exec(term.trim());
        if (!match) {
            return null;
        }

        return {
            row: parseInt(match[1], 10),
            col: parseInt(match[2], 10)
        };
    }

    function extractOptionCoordinate(data) {
        if (!data) {
            return null;
        }

        if (data.element) {
            var rawRow = data.element.getAttribute("data-row");
            var rawCol = data.element.getAttribute("data-col");
            if (rawRow !== null && rawRow !== "" && rawCol !== null && rawCol !== "") {
                var parsedRow = parseInt(rawRow, 10);
                var parsedCol = parseInt(rawCol, 10);
                if (!isNaN(parsedRow) && !isNaN(parsedCol)) {
                    return { row: parsedRow, col: parsedCol };
                }
            }
        }

        if (typeof data.text !== "string" || !data.text) {
            return null;
        }

        var match = OPTION_TURKISH_COORD_REGEX.exec(data.text)
            || OPTION_PARENS_COORD_REGEX.exec(data.text)
            || OPTION_RC_COORD_REGEX.exec(data.text);

        if (!match) {
            return null;
        }

        return {
            row: parseInt(match[1], 10),
            col: parseInt(match[2], 10)
        };
    }

    function getDefaultMatcher() {
        if ($.fn.select2
            && $.fn.select2.defaults
            && $.fn.select2.defaults.defaults
            && typeof $.fn.select2.defaults.defaults.matcher === "function") {
            return $.fn.select2.defaults.defaults.matcher;
        }

        return null;
    }

    function coordinateMatcher(params, data) {
        var term = params && typeof params.term === "string" ? $.trim(params.term) : "";
        if (term === "") {
            return data;
        }

        if (data && Array.isArray(data.children) && data.children.length > 0) {
            var matchedGroup = $.extend(true, {}, data);
            for (var i = data.children.length - 1; i >= 0; i--) {
                var childMatch = coordinateMatcher(params, data.children[i]);
                if (childMatch == null) {
                    matchedGroup.children.splice(i, 1);
                }
            }

            if (matchedGroup.children.length > 0) {
                return matchedGroup;
            }

            return coordinateMatcher(params, matchedGroup);
        }

        if (!data || typeof data.text !== "string") {
            return null;
        }

        var queryCoord = parseCoordinateQuery(term);
        if (queryCoord !== null) {
            var optionCoord = extractOptionCoordinate(data);
            if (!optionCoord) {
                return null;
            }

            return (optionCoord.row === queryCoord.row && optionCoord.col === queryCoord.col)
                ? data
                : null;
        }

        var defaultMatcher = getDefaultMatcher();
        if (defaultMatcher && defaultMatcher(params, data) !== null) {
            return data;
        }

        var normalizedText = normalizeText(data.text);
        var normalizedTerm = normalizeText(term);
        return normalizedTerm !== "" && normalizedText.indexOf(normalizedTerm) > -1
            ? data
            : null;
    }

    function init(selector) {
        if (!$.fn.select2) {
            return;
        }

        var $select = $(selector || "#cellSelect");
        if (!$select.length) {
            return;
        }

        if ($select.data("coordinateSelect2Initialized")) {
            return;
        }

        if ($select.hasClass("select2-hidden-accessible") || $select.data("select2")) {
            $select.select2("destroy");
        }

        $select.select2({
            width: "100%",
            matcher: coordinateMatcher
        });

        $select.data("coordinateSelect2Initialized", true);
    }

    window.RouteOptPickingCellSelect = {
        init: init,
        matcher: coordinateMatcher,
        parseCoordinateQuery: parseCoordinateQuery,
        extractOptionCoordinate: extractOptionCoordinate
    };
})(window, window.jQuery);
