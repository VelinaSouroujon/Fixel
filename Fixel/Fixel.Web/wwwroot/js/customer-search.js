import { initSearchAjax } from './ajax-search.js';

const elements = {
    ul: $('#customer-suggestions'),
    selectedIdInput: $('#customer-id-input'),
    searchInput: $('#customer-search-input'),
    selectedBox: $('#customer-selected-box'),
    selectedPrimary: $('#customer-selected-primary'),
    selectedSecondary: $('#customer-selected-secondary'),
    clearBtn: $('#customer-clear-btn'),
};

initSearchAjax(elements);