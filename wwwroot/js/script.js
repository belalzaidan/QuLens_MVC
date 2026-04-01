dayjs.extend(dayjs_plugin_relativeTime);

document.querySelectorAll('[data-created-at]').forEach(el => {
    const timestamp = el.getAttribute('data-created-at');
    el.textContent = dayjs(timestamp).fromNow();
});

function toggleSearch() {
    let searchForm = document.getElementById("searchForm");
    let bsCollapse = new bootstrap.Collapse(searchForm, {
      toggle: true
    });
  }