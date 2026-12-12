/* costumes.js - the Costume Catalogue page.
   Shows costumes as cards, filters by category + search, and
   manages costumes through modals:
     - View Details (read-only popup)
     - Add / Edit (a form in a modal, uses POST and PUT)
     - Delete (a confirmation modal, uses DELETE)
     - Filters (a small panel for size / availability)
   Field names match the backend Costume class. */

let allCostumes = [];
let activeCategory = "All";
let extraFilters = { size: "", availability: "" };   /* size from the More modal, availability from the toolbar */

/* Show-more paging for the collection grid (4 cols × 6 rows = 24 to start) */
let collectionShownCount = 24;
const COLLECTION_PAGE = 20;
let photoVersion = Date.now();   /* bumped after an upload so the new photo shows, not the cached one */
document.addEventListener("DOMContentLoaded", init);

async function init() {

    /* Landed here from an Atelier collection tile? (?category=Royal)
       Pick that collection BEFORE dropdown.js draws the dropdown. */
    const startCategory = new URLSearchParams(window.location.search).get("category");
    const categorySelect = document.getElementById("categorySelect");
    if (startCategory && Array.from(categorySelect.options).some(o => o.value === startCategory)) {
        categorySelect.value = startCategory;
        activeCategory = startCategory;
    }

    /* Show who is logged in, in the sidebar chip.
      applyRole tags the body so admin-only buttons hide for customers. */
    try {
        const me = await apiGet("/api/auth/me");
        fillSidebar(me);
        applyRole(me);
    } catch (e) { return; }

    /* Load every costume once, then show them. */
    try {
        allCostumes = await apiGet("/api/costumes");
        render();
    } catch (e) {
        document.getElementById("costumeGrid").innerHTML =
            `<div class="empty-state">Could not load the collection.</div>`;
    }

    /* Landed here from the Atelier Details button? Open the modal
       straight away for the picked costume (admin + customer). */
    const params = new URLSearchParams(window.location.search);
    const focusId = params.get("focus");
    if (focusId) {
        setTimeout(function () { openDetails(focusId); }, 200);
    }

    /* Category dropdown filters the grid. */
    document.getElementById("categorySelect").addEventListener("change", function (e) {
        activeCategory = e.target.value;
        collectionShownCount = 24;
        render();
    });

    /* Availability dropdown filters the grid. */
    document.getElementById("availSelect").addEventListener("change", function (e) {
        extraFilters.availability = e.target.value;
        collectionShownCount = 24;
        render();
    });

    /* Search box filters as the user types. */
    document.getElementById("searchInput").addEventListener("input", function () {
        collectionShownCount = 24;
        render();
    });
    /* Wire up the buttons and modals. */
    wireAddButton();
    wireFilters();
    wireModalClosing();

    /* Logout is handled by logout.js (shows a confirmation modal). */
}

/* Shared helper: fill the sidebar profile chip.
   Prefer full name when backend ships it, fall back to username. */
function fillSidebar(me) {
    const user = document.getElementById("sideUser");
    const avatar = document.getElementById("sideAvatar");
    /* admin has no fullName, so show a proper display name instead of "admin" */
    const label = me.fullName || (me.userRole === "Admin" ? "Atelier Admin" : me.userName) || "";
    if (user) user.textContent = label;
    if (avatar) avatar.textContent = label.charAt(0).toUpperCase();
}

/* ============================================================
   DRAW THE GRID
   ============================================================ */
function render() {
    const term = document.getElementById("searchInput").value.trim().toLowerCase();

    const shown = allCostumes.filter(function (c) {
        const matchesCategory = (activeCategory === "All") || (c.category === activeCategory);
        const matchesSearch = (term === "") ||
            c.costumeName.toLowerCase().includes(term) ||
            c.category.toLowerCase().includes(term);
        const matchesSize = (extraFilters.size === "") || (c.size === extraFilters.size);
        let matchesAvail = true;
        if (extraFilters.availability === "available") matchesAvail = isCostumeAvailable(c);
        if (extraFilters.availability === "onhire") matchesAvail = !isCostumeAvailable(c);
        return matchesCategory && matchesSearch && matchesSize && matchesAvail;
    });

    drawGrid(activeCategory === "All" ? mixCollections(shown) : shown);
}

/* "All categories": deal costumes out one per collection in turn,
   so the grid mixes collections instead of showing them in blocks. */
function mixCollections(costumes) {
    const groups = {};
    const order = [];
    costumes.forEach(function (c) {
        if (!groups[c.category]) { groups[c.category] = []; order.push(c.category); }
        groups[c.category].push(c);
    });
    const mixed = [];
    let added = true;
    for (let round = 0; added; round++) {
        added = false;
        order.forEach(function (cat) {
            if (round < groups[cat].length) { mixed.push(groups[cat][round]); added = true; }
        });
    }
    return mixed;
}

function drawGrid(costumes) {
    const grid = document.getElementById("costumeGrid");
    grid.innerHTML = "";

    /* Live result count in the toolbar. */
    const count = document.getElementById("resultCount");
    if (count) {
        count.innerHTML = "<b>" + costumes.length + "</b> " +
            (costumes.length === 1 ? "piece" : "pieces");
    }

    if (costumes.length === 0) {
        grid.innerHTML = `<div class="empty-state">No costumes match your search.</div>`;
        return;
    }

    const visible = costumes.slice(0, collectionShownCount);
    visible.forEach(function (c) {
        const available = isCostumeAvailable(c);
        const status = available ? "Available" : "On Hire";
        const subtitle = c.era ? c.era : c.category;

        const card = document.createElement("div");
        card.className = "costume-card";
        /* NOTE: the favourite heart button has been removed. */
        /* costume photo loads from images/costumes/GA001.png etc.
           onerror removes the broken img, so the gold GA monogram
           placeholder behind it shows through automatically. */
        /* Two action buttons at the bottom: View Details (outline) and
           Reserve (primary). Reserve is disabled when the piece is on
           hire so customers do not land on the form with a dead costume. */
        card.innerHTML =
            "<div class='costume-card__image'>" +
            "<img src='images/costumes/" + c.costumeId + ".png?v=" + photoVersion + "' alt='" + escapeHtml(c.costumeName) + "' class='costume-card__photo' loading='lazy' onerror=\"this.remove()\" onload=\"this.parentElement.classList.add('has-photo')\">" +
            "<span class='costume-card__badge'>" + statusBadge(status) + "</span>" +
            /* little gold pin in the top-right that opens the locate modal */
            "<button type='button' class='costume-card__locate' data-locate='" + c.costumeId + "' title='Locate in storeroom' aria-label='Locate " + escapeHtml(c.costumeName) + " in the storeroom'>" +
            "<svg viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='1.6' stroke-linecap='round' stroke-linejoin='round' aria-hidden='true'>" +
            "<path d='M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0 1 18 0z'></path>" +
            "<circle cx='12' cy='10' r='3'></circle>" +
            "</svg>" +
            "</button>" +
            "<span class='costume-card__placeholder'>GA</span>" +
            "</div>" +
            "<div class='costume-card__body'>" +
            "<h3 class='costume-card__name'>" + escapeHtml(c.costumeName) + "</h3>" +
            "<p class='costume-card__era'>" + escapeHtml(subtitle) + "</p>" +
            "<p class='costume-card__price'>Rs " + c.dailyHirePrice + " / day</p>" +
            "<div class='costume-card__actions'>" +
            "<button class='btn btn--outline costume-card__view' data-id='" + c.costumeId + "'>Details</button>" +
            "<button class='btn btn--primary costume-card__reserve' data-id='" + c.costumeId + "'" + (available ? "" : " disabled title='Not available right now'") + ">Reserve</button>" +
            "</div>" +
            "</div>";
        grid.appendChild(card);
    });

    /* Each "Details" button opens the details modal. */
    document.querySelectorAll(".costume-card__view").forEach(function (btn) {
        btn.addEventListener("click", function () {
            openDetails(btn.dataset.id);
        });
    });

    /* Each "Reserve" button sends the user to the reservations page
       with the costume pre-selected via a URL query param. */
    document.querySelectorAll(".costume-card__reserve").forEach(function (btn) {
        btn.addEventListener("click", function () {
            if (btn.disabled) return;
            window.location.href = "rentals.html?costumeId=" + encodeURIComponent(btn.dataset.id);
        });
    });

    /* Each pin button opens the storeroom locate modal for that costume. */
    document.querySelectorAll(".costume-card__locate").forEach(function (btn) {
        btn.addEventListener("click", function (e) {
            e.stopPropagation();
            openLocationModal(btn.dataset.locate);
        });
    });

    /* Show-more button if the filtered set is longer than the slice */
    if (costumes.length > collectionShownCount) {
        const remaining = costumes.length - collectionShownCount;
        const next = Math.min(COLLECTION_PAGE, remaining);
        const moreBtn = document.createElement("button");
        moreBtn.type = "button";
        moreBtn.className = "collection-more";
        moreBtn.innerHTML = '<span>Show ' + next + ' more</span>' +
            '<small>' + visible.length + ' of ' + costumes.length + '</small>';
        moreBtn.addEventListener("click", function () {
            collectionShownCount += COLLECTION_PAGE;
            render();
        });
        grid.appendChild(moreBtn);
    }
}

/* ============================================================
   STOREROOM LOCATE MODAL (Task #18)
   Calls GET /api/costumes/{id}/route, which runs Dijkstra from
   the counter to the rack. Shows the shortest walking route and
   the distance in metres.
   ============================================================ */
async function openLocationModal(costumeId) {
    const c = allCostumes.find(x => x.costumeId === costumeId);
    if (!c) return;

    /* set the costume name, show loading state, open modal straight away */
    document.getElementById("locationName").textContent = c.costumeName;
    const body = document.getElementById("locationBody");
    body.innerHTML = "<p class='location-loading'>Finding the shortest route…</p>";
    openModal("locationModal");

    try {
        const r = await apiGet("/api/costumes/" + costumeId + "/route");
        /* backend returns { costumeId, location, path, metres } */
        body.innerHTML =
            "<div class='location-row'>" +
            "<p class='location-eyebrow'>Rack</p>" +
            "<p class='location-place'>" + escapeHtml(r.location) + "</p>" +
            "</div>" +
            "<div class='location-row'>" +
            "<p class='location-eyebrow'>Shortest walking route</p>" +
            "<p class='location-path'>" + r.path.map(escapeHtml).join("<span class='location-arrow'>→</span>") + "</p>" +
            "</div>" +
            "<div class='location-row location-row--distance'>" +
            "<span>Distance from the counter</span>" +
            "<span class='location-distance'><b>" + r.metres + "</b> m</span>" +
            "</div>";
    } catch (e) {
        body.innerHTML = "<p class='location-loading'>Location unavailable at the moment.</p>";
    }
}

/* ============================================================
   VIEW DETAILS MODAL (read-only)
   ============================================================ */
function openDetails(costumeId) {
    const c = allCostumes.find(x => x.costumeId === costumeId);
    if (!c) return;

    const available = isCostumeAvailable(c);
    const status = available ? "Available" : "On Hire";
    const body = document.getElementById("detailsBody");
    /* only admins see Edit/Delete; customers see details read-only.
       Reserve button appears for everyone, disabled when the piece
       is on hire. */
    const isAdmin = document.body.classList.contains("role-admin");
    /* same image pattern as the card: if the PNG loads, the gold
       monogram + caption get hidden; if it fails, they stay. */
    body.innerHTML =
        "<div class='details-image'>" +
        "<img src='images/costumes/" + c.costumeId + ".png?v=" + photoVersion + "' alt='" + escapeHtml(c.costumeName) + "' class='details-image__photo' loading='lazy' onerror=\"this.remove()\" onload=\"this.parentElement.classList.add('has-photo')\">" +
        "<span class='details-image__corner details-image__corner--tl'></span>" +
        "<span class='details-image__corner details-image__corner--tr'></span>" +
        "<span class='details-image__corner details-image__corner--bl'></span>" +
        "<span class='details-image__corner details-image__corner--br'></span>" +
        "<span class='details-image__mono'>G<i>A</i></span>" +
        "<span class='details-image__caption'>The Grand Atelier</span>" +
        "</div>" +
        "<div class='details-info'>" +
        "<p class='details-eyebrow'>" + escapeHtml(c.category) + " · " + escapeHtml(c.era) + "</p>" +
        "<h2 class='details-name'>" + escapeHtml(c.costumeName) + "</h2>" +
        "<div class='details-badge'>" + statusBadge(status) + "</div>" +
        "<dl class='details-grid'>" +
        detailRow("Archive No.", c.costumeId) +
        detailRow("Size", c.size) +
        detailRow("Hire Price", "Rs " + c.dailyHirePrice + " / day") +
        detailRow("In Collection", c.totalQuantity) +
        detailRow("Available", c.availableQuantity) +
        "</dl>" +
        "<div class='details-actions'>" +
        (isAdmin
            ? "<button class='btn btn--outline' data-edit='" + c.costumeId + "'>Edit</button>" +
            "<button class='btn btn--danger-outline' data-delete='" + c.costumeId + "'>Delete</button>"
            : "") +
        "<button class='btn btn--primary' data-reserve='" + c.costumeId + "'" + (available ? "" : " disabled title='Not available right now'") + ">Reserve</button>" +
        "</div>" +
        "</div>";

    /* only wire the edit/delete handlers when the buttons exist */
    if (isAdmin) {
        body.querySelector("[data-edit]").addEventListener("click", function () {
            closeModal("detailsModal");
            openCostumeForm(c);
        });
        body.querySelector("[data-delete]").addEventListener("click", function () {
            closeModal("detailsModal");
            openDeleteConfirm(c);
        });
    }

    /* Reserve: jump to the reservations page with this costume pre-picked */
    const reserveBtn = body.querySelector("[data-reserve]");
    if (reserveBtn) {
        reserveBtn.addEventListener("click", function () {
            if (reserveBtn.disabled) return;
            window.location.href = "rentals.html?costumeId=" + encodeURIComponent(c.costumeId);
        });
    }

    openModal("detailsModal");
}

function detailRow(label, value) {
    return "<div class='details-row'><dt>" + escapeHtml(label) + "</dt>" +
        "<dd>" + escapeHtml(value) + "</dd></div>";
}

/* ============================================================
   ADD / EDIT COSTUME FORM MODAL
   ============================================================ */
function wireAddButton() {
    document.getElementById("addCostumeBtn").addEventListener("click", function () {
        openCostumeForm(null);
    });
}

function openCostumeForm(costume) {
    const isEdit = costume !== null;
    document.getElementById("formTitle").textContent = isEdit ? "Edit Costume" : "Add Costume";

    setVal("f_id", isEdit ? costume.costumeId : "");
    setVal("f_name", isEdit ? costume.costumeName : "");
    setVal("f_cat", isEdit ? costume.category : "Royal");
    setVal("f_era", isEdit ? costume.era : "");
    setVal("f_size", isEdit ? costume.size : "M");
    setVal("f_price", isEdit ? costume.dailyHirePrice : "");
    setVal("f_total", isEdit ? costume.totalQuantity : "");
    setVal("f_avail", isEdit ? costume.availableQuantity : "");

    document.getElementById("f_id").disabled = isEdit;   /* ID can't change on edit */
    document.getElementById("formMessage").textContent = "";
    document.getElementById("costumeForm").dataset.mode = isEdit ? "edit" : "add";
    /* photo: clear the picker, show the current photo when editing */
    document.getElementById("f_photo").value = "";
    showPhotoPreview(isEdit ? "images/costumes/" + costume.costumeId + ".png?v=" + photoVersion : null);

    openModal("formModal");
}

async function submitCostumeForm(event) {
    event.preventDefault();
    const msg = document.getElementById("formMessage");
    msg.className = "message message--error";
    msg.textContent = "";

    const id = getVal("f_id").trim();
    const name = getVal("f_name").trim();
    const cat = getVal("f_cat");
    const era = getVal("f_era").trim();
    const size = getVal("f_size");
    const price = Number(getVal("f_price"));
    const total = Number(getVal("f_total"));
    const avail = Number(getVal("f_avail"));

    /* --- Validation (matches the backend rules) --- */
    if (id === "") { msg.textContent = "Please enter a costume ID."; return; }
    if (name === "") { msg.textContent = "Please enter a costume name."; return; }
    if (era === "") { msg.textContent = "Please enter the era."; return; }
    if (!(price > 0)) { msg.textContent = "Price must be greater than 0."; return; }
    if (total < 0) { msg.textContent = "Total quantity cannot be negative."; return; }
    if (avail < 0 || avail > total) {
        msg.textContent = "Available must be between 0 and total quantity.";
        return;
    }

    const mode = document.getElementById("costumeForm").dataset.mode;
    const payload = {
        costumeId: id, costumeName: name, category: cat, era: era,
        size: size, dailyHirePrice: price, totalQuantity: total, availableQuantity: avail
    };

    try {
        if (mode === "edit") {
            /* PUT updates the costume in place */
            await apiPut("/api/costumes/" + id, payload);
            const i = allCostumes.findIndex(x => x.costumeId === id);
            if (i !== -1) allCostumes[i] = payload;
            toast("Costume updated", "ok");
        } else {
            /* POST creates a new costume */
            await apiPost("/api/costumes", payload);
            allCostumes.push(payload);
            toast("Costume added", "ok");
        }
        /* photo is optional: upload it only after the costume exists */
        const photo = document.getElementById("f_photo").files[0];
        if (photo) {
            try {
                await apiUpload("/api/costumes/" + id + "/image", photo);
                photoVersion = Date.now();
                toast("Photo uploaded", "ok");
            } catch (e) {
                toast(e.message || "Photo could not be uploaded", "error");
            }
        }
        closeModal("formModal");
        render();
    } catch (e) {
        msg.textContent = e.message || "Could not save the costume. Please try again.";
    }
}

/* ============================================================
   DELETE CONFIRMATION MODAL
   ============================================================ */
function openDeleteConfirm(costume) {
    document.getElementById("deleteName").textContent = costume.costumeName;
    const confirmBtn = document.getElementById("deleteConfirm");

    /* Replace the button to clear any old handler, then add a fresh one. */
    const fresh = confirmBtn.cloneNode(true);
    confirmBtn.parentNode.replaceChild(fresh, confirmBtn);
    fresh.addEventListener("click", async function () {
        try {
            /* DELETE removes the costume from the backend */
            await apiDelete("/api/costumes/" + costume.costumeId);
            allCostumes = allCostumes.filter(x => x.costumeId !== costume.costumeId);
            closeModal("deleteModal");
            render();
            toast("Costume removed", "ok");
        } catch (e) {
            /* keep the modal open on failure, show a toast so the user knows */
            toast(e.message || "Could not delete the costume.", "error");
        }
    });

    openModal("deleteModal");
}

/* ============================================================
   FILTERS PANEL
   ============================================================ */
function wireFilters() {
    document.getElementById("filtersBtn").addEventListener("click", function () {
        openModal("filtersModal");
    });
    /* The More modal now holds the size filter only; availability
       lives in the toolbar dropdown, so we leave it untouched here. */
    document.getElementById("applyFilters").addEventListener("click", function () {
        extraFilters.size = getVal("filterSize");
        collectionShownCount = 24;
        closeModal("filtersModal");
        render();
    });
    document.getElementById("clearFilters").addEventListener("click", function () {
        extraFilters.size = "";
        setVal("filterSize", "");
        collectionShownCount = 24;
        closeModal("filtersModal");
        render();
    });
}

/* ============================================================
   SHARED MODAL HELPERS
   ============================================================ */
function openModal(id) { document.getElementById(id).classList.add("is-open"); }
function closeModal(id) { document.getElementById(id).classList.remove("is-open"); }

function wireModalClosing() {
    document.querySelectorAll(".modal-overlay").forEach(function (overlay) {
        overlay.addEventListener("click", function (e) {
            if (e.target === overlay) overlay.classList.remove("is-open");
        });
        overlay.querySelectorAll("[data-close]").forEach(function (btn) {
            btn.addEventListener("click", function () {
                overlay.classList.remove("is-open");
            });
        });
    });
    document.getElementById("costumeForm").addEventListener("submit", submitCostumeForm);
    document.getElementById("f_photo").addEventListener("change", checkPhoto);
}

function getVal(id) { return document.getElementById(id).value; }
function setVal(id, v) { document.getElementById(id).value = v; }
/* ============================================================
   PHOTO PICKER (add / edit form)
   ============================================================ */
/* checks the file before it is sent (the server checks again) */
function checkPhoto() {
    const input = document.getElementById("f_photo");
    const msg = document.getElementById("formMessage");
    const file = input.files[0];
    msg.textContent = "";
    if (!file) { showPhotoPreview(null); return; }

    if (file.type !== "image/png") {
        msg.textContent = "Only PNG images are allowed.";
        input.value = "";
        showPhotoPreview(null);
        return;
    }
    if (file.size > 2 * 1024 * 1024) {
        msg.textContent = "Image must be 2 MB or smaller.";
        input.value = "";
        showPhotoPreview(null);
        return;
    }
    showPhotoPreview(URL.createObjectURL(file));   /* local preview, nothing uploaded yet */
}

/* shows a photo in the little frame, or the GA monogram if there is none */
function showPhotoPreview(src) {
    const box = document.getElementById("f_photoPreview");
    box.innerHTML = "<span>G<i>A</i></span>";
    if (!src) return;
    const img = document.createElement("img");
    img.src = src;
    img.alt = "";
    img.onerror = function () { img.remove(); };   /* no photo yet: keep the monogram */
    box.appendChild(img);
}