import { initSearch } from './search.js';

export function initSearchAjax(elements, url) {
    if (!url) {
        url = elements.searchInput.data('searchUrl');
    }

    initSearch(elements, fetchSuggestions, beforeFetch);

    let runningRequest;

    function fetchSuggestions(normalizedInput) {
        const data = {
            searchQuery: normalizedInput
        };

        runningRequest = $.getJSON(url, data);
        const currRequest = runningRequest;

        runningRequest.always(() => {
            if (currRequest === runningRequest) {
                runningRequest = null;
            }
        });

        return currRequest;
    }

    function beforeFetch() {
        if (runningRequest) {
            runningRequest.abort();
        }
    }
}