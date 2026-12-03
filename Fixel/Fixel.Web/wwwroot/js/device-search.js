import { initSearchAjax } from './ajax-search.js';

const elements = {
    ul: $('#device-suggestions'),
    selectedIdInput: $('#device-id-input'),
    searchInput: $('#device-search-input'),
    selectedBox: $('#device-selected-box'),
    selectedPrimary: $('#device-selected-primary'),
    selectedSecondary: $('#device-selected-secondary'),
    clearBtn: $('#device-clear-btn'),
};

initSearchAjax(elements);