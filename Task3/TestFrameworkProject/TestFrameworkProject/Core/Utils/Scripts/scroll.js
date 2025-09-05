(function(element, alignToTop, offset) {
    element.scrollIntoView(alignToTop);
    window.scrollBy(0, offset);
    return true;
})(arguments[0], arguments[1], arguments[2]);