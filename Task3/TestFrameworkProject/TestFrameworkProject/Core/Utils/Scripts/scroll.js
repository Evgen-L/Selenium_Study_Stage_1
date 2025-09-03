function scrollIntoView(element, alignToTop, offset) {
    element.scrollIntoView(alignToTop);
    window.scrollBy(0, offset);
}