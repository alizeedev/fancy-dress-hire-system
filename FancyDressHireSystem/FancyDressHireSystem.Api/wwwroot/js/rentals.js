/* rentals.js - the Reservations page.
   Four jobs:
     1. Draw the availability calendar from real due dates.
     2. Let admin OR customers create a new hire. Admin picks the
        customer from a dropdown; customers book for themselves.
     3. Show active rentals and let admin return a costume.
     4. Show the receipts table (admin: every rental, customer:
        their own) and reopen the printable receipt.
   Field names match the backend model classes. */

let availableCostumes = [];   /* costumes we can hire out */
let activeRentals = [];       /* admin: all active rentals. customer: their own. */
let allCostumes = [];         /* every costume, for receipt photos */
let receiptRows = [];         /* rows in the receipts table */

/* Show-more paging inside the costume picker modal */
let pickerShownCount = 18;
const PICKER_PAGE = 15;

/* calendar state: which month we are showing */
let calendarYear;
let calendarMonth;   /* 0 = January, 11 = December */

/* preview state: the dates the user is currently typing into the hire form.
   Highlighted as dashed gold on the calendar so you see your booking land. */
let previewStart = null;
let previewDue = null;

/* role state for this session */
let currentUser = null;
let isAdmin = false;
let currentCustomerId = null;
let currentCustomerName = null;

document.addEventListener("DOMContentLoaded", init);

/* Shared helper: fill the sidebar profile chip.
   Prefer the full name if the backend ships one, fall back to username. */
function fillSidebar(me) {
    const user = document.getElementById("sideUser");
    const avatar = document.getElementById("sideAvatar");
    /* admin has no fullName, so show a proper display name instead of "admin" */
    const label = me.fullName || (me.userRole === "Admin" ? "Atelier Admin" : me.userName) || "";
    if (user) user.textContent = label;
    if (avatar) avatar.textContent = label.charAt(0).toUpperCase();
}

async function init() {

    /* 1. Who are we? Sidebar + role class on body. */
    try {
        const me = await apiGet("/api/auth/me");
        currentUser = me;
        fillSidebar(me);
        applyRole(me);
        isAdmin = (me.userRole === "Admin");
        if (!isAdmin) {
            /* /api/auth/me now returns customerId + fullName for customers,
               so we can read them straight off. */
            currentCustomerId = me.customerId;
            currentCustomerName = me.fullName || me.userName;
            /* show "Booking as John Doe" inside the form */
            const who = document.getElementById("hireWhoisName");
            if (who) who.textContent = currentCustomerName || "(unknown)";
        }
    } catch (e) { return; }

    /* 2. Calendar (everyone) */
    const today = new Date();
    calendarYear = today.getFullYear();
    calendarMonth = today.getMonth();
    drawCalendar();
    document.getElementById("calPrev").addEventListener("click", function () { changeMonth(-1); });
    document.getElementById("calNext").addEventListener("click", function () { changeMonth(1); });

    /* 3. Load dropdowns + table based on role. */
    await loadCostumes();     /* both roles need the costume dropdown */

    if (isAdmin) {
        await loadCustomers();    /* admin picks the customer */
        await loadRentals();      /* admin sees the active-rentals table */
        wireCustomerModal();      /* admin can add a new customer */
    } else {
        /* Customer: load their own rentals so the calendar can
           show their own due dates on the right days. */
        await loadMyRentals();
    }
    drawCalendar();               /* redraw now we have real due dates */
    await loadReceipts();         /* receipts table (both roles) */

    /* 4. Cost + submit wiring (both roles use the hire form). */
    document.getElementById("startDate").addEventListener("change", updateCost);
    document.getElementById("dueDate").addEventListener("change", updateCost);
    document.getElementById("costumeSelect").addEventListener("change", updateCost);
    document.getElementById("hireForm").addEventListener("submit", submitHire);

    /* 5. Pre-select a costume if the URL has ?costumeId=GA015.
   This is how the "Reserve" button on the Collection page lands
   users here with the piece already chosen. */
    const params = new URLSearchParams(window.location.search);
    const preselectId = params.get("costumeId");
    if (preselectId) {
        const match = availableCostumes.find(c => c.costumeId === preselectId);
        if (match) pickCostume(match);
    }
    updatePreview();   /* draw the empty state if nothing is picked */

    /* 6. Receipt modal: Close + Print + click-outside + Escape */
    wireReceiptModal();

    /* 7. Costume picker modal: open from Choose button, search inside */
    wirePickerModal();

    /* Logout is handled by logout.js. */
}

/* ============================================================
   ADD CUSTOMER MODAL (admin only)
   ============================================================ */
function wireCustomerModal() {
    const overlay = document.getElementById("customerModal");

    document.getElementById("newCustomerBtn").addEventListener("click", function () {
        document.getElementById("customerForm").reset();
        document.getElementById("customerMessage").textContent = "";
        overlay.classList.add("is-open");
    });

    overlay.querySelectorAll("[data-close-customer]").forEach(function (btn) {
        btn.addEventListener("click", function () { overlay.classList.remove("is-open"); });
    });
    overlay.addEventListener("click", function (e) {
        if (e.target === overlay) overlay.classList.remove("is-open");
    });

    document.getElementById("customerForm").addEventListener("submit", submitCustomer);
}

async function submitCustomer(event) {
    event.preventDefault();
    const msg = document.getElementById("customerMessage");
    msg.className = "message message--error";
    msg.textContent = "";

    const id = document.getElementById("c_id").value.trim();
    const name = document.getElementById("c_name").value.trim();
    const email = document.getElementById("c_email").value.trim();
    const phone = document.getElementById("c_phone").value.trim();

    if (id === "") { msg.textContent = "Please enter a customer ID."; return; }
    if (name === "") { msg.textContent = "Please enter the full name."; return; }
    if (!email.includes("@")) { msg.textContent = "Email must contain an @ sign."; return; }
    if (phone.length < 7 || phone.length > 15) {
        msg.textContent = "Phone must be 7 to 15 digits."; return;
    }
    if (!/^[0-9]+$/.test(phone)) {
        msg.textContent = "Phone must contain digits only."; return;
    }

    try {
        await apiPost("/api/customers", {
            customerId: id, fullName: name, email: email, phone: phone
        });
        const select = document.getElementById("customerSelect");
        const opt = document.createElement("option");
        opt.value = id;
        opt.textContent = name;
        select.appendChild(opt);
        select.value = id;

        document.getElementById("customerModal").classList.remove("is-open");
        toast("Customer added", "ok");
    } catch (e) {
        msg.textContent = e.message || "Could not save the customer. Please try again.";
    }
}

/* ============================================================
   AVAILABILITY CALENDAR
   ============================================================ */
function changeMonth(delta) {
    calendarMonth += delta;
    if (calendarMonth < 0) { calendarMonth = 11; calendarYear--; }
    else if (calendarMonth > 11) { calendarMonth = 0; calendarYear++; }
    drawCalendar();
}

function drawCalendar() {
    const grid = document.getElementById("calendarGrid");
    const title = document.getElementById("calendarMonth");
    const today = new Date();
    const year = calendarYear;
    const month = calendarMonth;
    const monthStart = new Date(year, month, 1);

    title.textContent = monthStart.toLocaleDateString("en-GB", { month: "long", year: "numeric" });
    grid.innerHTML = "";

    const dows = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];
    dows.forEach(function (d) {
        const cell = document.createElement("div");
        cell.className = "cal2-dow";
        cell.textContent = d;
        grid.appendChild(cell);
    });

    let startOffset = monthStart.getDay() - 1;
    if (startOffset < 0) startOffset = 6;
    for (let i = 0; i < startOffset; i++) {
        const blank = document.createElement("div");
        blank.className = "cal2-cell cal2-cell--empty";
        grid.appendChild(blank);
    }

    /* mark due dates from real rentals this month */
    const reserved = [];
    const overdue = [];
    activeRentals.forEach(function (r) {
        if (!r.dueDate) return;
        if (r.status === "Returned") return;   /* done, don't block the date */
        const d = new Date(r.dueDate);
        if (d.getFullYear() !== year || d.getMonth() !== month) return;
        const day = d.getDate();
        if (r.status === "Overdue") overdue.push(day);
        else reserved.push(day);
    });

    const daysInMonth = new Date(year, month + 1, 0).getDate();
    for (let day = 1; day <= daysInMonth; day++) {
        const cell = document.createElement("div");
        cell.className = "cal2-cell";
        const isToday = (year === today.getFullYear() && month === today.getMonth() && day === today.getDate());
        if (isToday) cell.classList.add("cal2-cell--today");

        /* is this day inside the preview range the user is picking? */
        const cellDate = new Date(year, month, day);
        const inPreview = previewStart && previewDue
            && cellDate >= stripTime(previewStart) && cellDate <= stripTime(previewDue);

        if (reserved.includes(day)) {
            cell.classList.add("cal2-cell--reserved");
        } else if (overdue.includes(day)) {
            cell.classList.add("cal2-cell--overdue");
        } else if (inPreview) {
            cell.classList.add("cal2-cell--preview");
        } else {
            cell.classList.add("cal2-cell--available");
        }
        cell.innerHTML = "<span class='cal2-num'>" + day + "</span>";
        grid.appendChild(cell);
    }
}

/* helper: strip HH:MM from a Date so range comparisons work by day */
function stripTime(d) {
    return new Date(d.getFullYear(), d.getMonth(), d.getDate());
}

/* ============================================================
   DROPDOWNS
   ============================================================ */
async function loadCostumes() {
    const all = await apiGet("/api/costumes");
    allCostumes = all;
    availableCostumes = all.filter(isCostumeAvailable);
    fillCategoryFilter();
    renderPicker();
}

/* Build the category dropdown from the costumes actually in the DB.
   New categories added to the database just appear, no code change needed. */
function fillCategoryFilter() {
    const sel = document.getElementById("pickerCategory");
    if (!sel) return;
    const cats = Array.from(new Set(availableCostumes.map(c => c.category).filter(Boolean))).sort();
    sel.innerHTML = '<option value="">All categories</option>'
        + cats.map(c => '<option value="' + escapeHtml(c) + '">' + escapeHtml(c) + '</option>').join("");
}

/* Draw the picker grid. filter is the search string (name/era). */
function renderPicker() {
    const grid = document.getElementById("pickerGrid");
    if (!grid) return;
    const q = (document.getElementById("pickerSearch").value || "").trim().toLowerCase();
    const cat = document.getElementById("pickerCategory").value;
    const matches = availableCostumes.filter(function (c) {
        if (cat && c.category !== cat) return false;
        if (q === "") return true;
        return (c.costumeName || "").toLowerCase().includes(q)
            || (c.era || "").toLowerCase().includes(q);
    });
    grid.innerHTML = "";
    if (matches.length === 0) {
        grid.innerHTML = '<div class="picker-empty">No costumes match that search.</div>';
        return;
    }
    const visible = matches.slice(0, pickerShownCount);
    visible.forEach(function (c) {
        const card = document.createElement("button");
        card.type = "button";
        card.className = "picker-card";
        card.dataset.id = c.costumeId;
        card.innerHTML =
            '<div class="picker-card__image">' +
            '<img src="images/costumes/' + c.costumeId + '.png" alt="" loading="lazy" ' +
            'onerror="this.style.display=\'none\';">' +
            '<div class="picker-card__mono">G<i>A</i></div>' +
            '</div>' +
            '<div class="picker-card__body">' +
            '<div class="picker-card__name">' + escapeHtml(c.costumeName) + '</div>' +
            '<div class="picker-card__meta">' + escapeHtml(c.category || "") +
            (c.era ? ' · ' + escapeHtml(c.era) : '') + '</div>' +
            '<div class="picker-card__price">Rs ' + c.dailyHirePrice + ' / day</div>' +
            '</div>';
        card.addEventListener("click", function () { pickCostume(c); });
        grid.appendChild(card);
    });

    /* Show-more button if there are costumes beyond the current slice */
    if (matches.length > pickerShownCount) {
        const remaining = matches.length - pickerShownCount;
        const next = Math.min(PICKER_PAGE, remaining);
        const moreBtn = document.createElement("button");
        moreBtn.type = "button";
        moreBtn.className = "picker-more";
        moreBtn.innerHTML = '<span>Show ' + next + ' more</span>' +
            '<small>' + visible.length + ' of ' + matches.length + '</small>';
        moreBtn.addEventListener("click", function () {
            pickerShownCount += PICKER_PAGE;
            renderPicker();
        });
        grid.appendChild(moreBtn);
    }
}


/* A costume was chosen. Fill the display + hidden input, fire change
   so updateCost/updatePreview react, close the modal. */
function pickCostume(c) {
    const display = document.getElementById("costumePickerDisplay");
    const hidden = document.getElementById("costumeSelect");
    display.value = c.costumeName + "  (Rs " + c.dailyHirePrice + "/day)";
    hidden.value = c.costumeId;
    hidden.dispatchEvent(new Event("change", { bubbles: true }));
    document.getElementById("costumePickerModal").classList.remove("is-open");
}

function wirePickerModal() {
    const overlay = document.getElementById("costumePickerModal");
    const btn = document.getElementById("costumePickerBtn");
    const display = document.getElementById("costumePickerDisplay");
    const search = document.getElementById("pickerSearch");
    if (!overlay || !btn) return;

    function open() {
        pickerShownCount = 18;
        renderPicker();
        overlay.classList.add("is-open");
        setTimeout(function () { search.focus(); }, 50);
    }

    btn.addEventListener("click", open);

    overlay.querySelectorAll("[data-close-picker]").forEach(function (b) {
        b.addEventListener("click", function () { overlay.classList.remove("is-open"); });
    });
    overlay.addEventListener("click", function (e) {
        if (e.target === overlay) overlay.classList.remove("is-open");
    });
    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape" && overlay.classList.contains("is-open")) {
            overlay.classList.remove("is-open");
        }
    });
    search.addEventListener("input", function () {
        pickerShownCount = 18;
        renderPicker();
    });
    document.getElementById("pickerCategory").addEventListener("change", function () {
        pickerShownCount = 18;
        renderPicker();
    });
}

async function loadCustomers() {
    const customers = await apiGet("/api/customers");
    const select = document.getElementById("customerSelect");
    select.innerHTML = "<option value=''>Choose a customer</option>";
    customers.forEach(function (cust) {
        const opt = document.createElement("option");
        opt.value = cust.customerId;
        opt.textContent = cust.fullName;
        select.appendChild(opt);
    });
}

/* ============================================================
   COST SUMMARY
   ============================================================ */
function updateCost() {
    const start = document.getElementById("startDate").value;
    const due = document.getElementById("dueDate").value;
    const id = document.getElementById("costumeSelect").value;

    /* Live-preview the picked range on the calendar.
       Also update the cost summary below, and the selected-costume
       preview panel on the right (customer view). */
    previewStart = start ? new Date(start) : null;
    previewDue = due ? new Date(due) : null;
    drawCalendar();
    updatePreview();

    const costume = availableCostumes.find(c => String(c.costumeId) === id);
    if (!costume || start === "" || due === "") {
        document.getElementById("costDays").textContent = "0 days";
        document.getElementById("costTotal").textContent = "Rs 0";
        return;
    }
    const days = daysBetween(start, due);
    const total = days * costume.dailyHirePrice;
    document.getElementById("costDays").textContent = days + (days === 1 ? " day" : " days");
    document.getElementById("costTotal").textContent = "Rs " + total;
}

/* ============================================================
   SELECTED COSTUME PREVIEW (customer view, right column)
   Reads the costume dropdown and fills the preview card with the
   image + name + archive no + size + daily rate. Shows the empty
   state when nothing is picked.
   ============================================================ */
function updatePreview() {
    const card = document.getElementById("previewCard");
    const empty = document.getElementById("previewEmpty");
    /* preview panel is customer-only, so on admin pages these ids
       are not in the DOM. Skip quietly then. */
    if (!card || !empty) return;

    const id = document.getElementById("costumeSelect").value;
    const costume = availableCostumes.find(c => String(c.costumeId) === id);

    if (!costume) {
        card.hidden = true;
        empty.hidden = false;
        return;
    }

    /* Fill the card */
    empty.hidden = true;
    card.hidden = false;

    const img = document.getElementById("previewImage");
    img.src = "images/costumes/" + costume.costumeId + ".png";
    img.alt = costume.costumeName;
    img.style.display = "";   /* reset in case onerror hid it last time */

    document.getElementById("previewEyebrow").textContent =
        costume.category + " · " + (costume.era || "");
    document.getElementById("previewName").textContent = costume.costumeName;
    document.getElementById("previewId").textContent = costume.costumeId;
    document.getElementById("previewSize").textContent = costume.size || "—";
    document.getElementById("previewPrice").textContent = "Rs " + costume.dailyHirePrice + " / day";
}

function daysBetween(start, due) {
    const ms = new Date(due) - new Date(start);
    const days = Math.ceil(ms / (1000 * 60 * 60 * 24));
    return days < 1 ? 1 : days;
}

/* ============================================================
   SUBMIT A NEW HIRE (admin or customer self-book)
   ============================================================ */
async function submitHire(event) {
    event.preventDefault();
    const msg = document.getElementById("hireMessage");
    msg.className = "message message--error";
    msg.textContent = "";

    /* admin picks from the dropdown; customer uses their own id */
    const customerId = isAdmin
        ? document.getElementById("customerSelect").value
        : currentCustomerId;
    const customerName = isAdmin
        ? document.getElementById("customerSelect").selectedOptions[0]?.textContent
        : currentCustomerName;

    const costumeId = document.getElementById("costumeSelect").value;
    const start = document.getElementById("startDate").value;
    const due = document.getElementById("dueDate").value;

    /* --- Validation --- */
    if (isAdmin && (!customerId || customerId === "")) {
        msg.textContent = "Please choose a customer."; return;
    }
    if (!isAdmin && !customerId) {
        msg.textContent = "We could not find your customer record. Please contact support.";
        return;
    }
    if (costumeId === "") { msg.textContent = "Please choose a costume."; return; }
    if (start === "") { msg.textContent = "Please choose a start date."; return; }
    if (due === "") { msg.textContent = "Please choose a due date."; return; }
    if (new Date(due) < new Date(start)) {
        msg.textContent = "The due date must be after the start date.";
        return;
    }

    try {
        const response = await apiPost("/api/rentals", {
            customerId: customerId,
            costumeId: costumeId,
            startDate: start,
            dueDate: due
        });

        /* Success */
        msg.className = "message message--ok";
        msg.textContent = "Reservation confirmed.";
        toast("Reservation confirmed", "ok");
        setTimeout(function () { msg.textContent = ""; msg.className = "message"; }, 3500);

        /* Build the receipt from form data + backend response.
           Backend returns { rentalId, totalCost }. */
        const costume = availableCostumes.find(c => c.costumeId === costumeId);
        const days = daysBetween(start, due);
        showReceipt({
            rentalId: response.rentalId || "(pending)",
            totalCost: response.totalCost != null ? response.totalCost : (days * (costume ? costume.dailyHirePrice : 0)),
            customerName: customerName || "(unknown)",
            costume: costume,
            startDate: start,
            dueDate: due,
            days: days
        });

        /* push the new booking in locally so the calendar flashes
           to the new state right away, before the server round-trip. */
        activeRentals.push({
            rentalId: response.rentalId,
            customerName: customerName,
            costumeName: costume ? costume.costumeName : "",
            dueDate: due,
            status: "On Hire"
        });

        document.getElementById("hireForm").reset();
        previewStart = null;
        previewDue = null;
        updateCost();

        /* refresh with server truth (admin: all active, customer: own). */
        if (isAdmin) {
            await loadRentals();
        } else {
            await loadMyRentals();
        }
        await loadCostumes();   /* availability changed */
        await loadReceipts();    /* new booking shows up in the receipts table */
        drawCalendar();          /* repaint so new booking shows gold */
    } catch (e) {
        msg.textContent = e.message || "Could not save the reservation. Please try again.";
    }
}

/* ============================================================
   ACTIVE RENTALS (admin only)
   ============================================================ */
async function loadRentals() {
    const rentals = await apiGet("/api/rentals/active");
    activeRentals = rentals;
    const body = document.getElementById("rentalsBody");
    if (!body) return;
    body.innerHTML = "";

    if (rentals.length === 0) {
        body.innerHTML = `<tr><td colspan="5" class="empty-state">No active rentals.</td></tr>`;
        return;
    }

    rentals.forEach(function (r) {
        const overdue = r.status === "Overdue";
        const row = document.createElement("tr");
        if (overdue) row.className = "is-overdue";
        row.innerHTML =
            "<td>" + escapeHtml(r.customerName) + "</td>" +
            "<td>" + escapeHtml(r.costumeName) + "</td>" +
            "<td>" + escapeHtml(r.dueDate) + "</td>" +
            "<td>" + statusBadge(r.status) + "</td>" +
            "<td><button class='btn btn--link return-btn' data-id='" + r.rentalId + "'>Return</button></td>";
        body.appendChild(row);
    });

    document.querySelectorAll(".return-btn").forEach(function (btn) {
        btn.addEventListener("click", function () {
            returnCostume(btn.dataset.id);
        });
    });
}

async function returnCostume(rentalId) {
    try {
        await apiPost("/api/rentals/" + rentalId + "/return", {});
        toast("Costume returned", "ok");
        await loadRentals();
        await loadCostumes();
        await loadReceipts();    /* status flips to Returned in the receipts table */
        drawCalendar();
    } catch (e) {
        await loadRentals();
    }
}

/* ============================================================
   MY RENTALS (customer only)
   Feeds activeRentals so the calendar shows this customer's own
   due dates. /api/me/rentals returns the shape:
   { rentalId, costumeName, startDate, dueDate, status, totalCost }
   ============================================================ */
async function loadMyRentals() {
    try {
        const mine = await apiGet("/api/me/rentals");
        /* Skip Returned ones so they don't block their old due dates
           on the calendar. */
        activeRentals = (mine || [])
            .filter(function (r) { return r.status !== "Returned"; })
            .map(function (r) {
                return {
                    rentalId: r.rentalId,
                    customerName: currentCustomerName,
                    costumeName: r.costumeName,
                    startDate: r.startDate,
                    dueDate: r.dueDate,
                    status: r.status,
                    totalCost: r.totalCost
                };
            });
    } catch (e) {
        activeRentals = [];
    }
}

/* ============================================================
   RECEIPTS TABLE (both roles)
   Admin: every rental from /api/rentals/receipts
   Customer: their own from /api/me/rentals
   ============================================================ */
async function loadReceipts() {
    const body = document.getElementById("receiptsBody");
    if (!body) return;
    try {
        receiptRows = await apiGet(isAdmin ? "/api/rentals/receipts" : "/api/me/rentals") || [];
    } catch (e) {
        receiptRows = [];
    }
    body.innerHTML = "";

    if (receiptRows.length === 0) {
        body.innerHTML = `<tr><td colspan="${isAdmin ? 6 : 5}" class="empty-state">No reservations yet.</td></tr>`;
        return;
    }

    receiptRows.forEach(function (r, i) {
        const row = document.createElement("tr");
        if (r.status === "Overdue") row.className = "is-overdue";
        row.innerHTML =
            (isAdmin ? "<td>" + escapeHtml(r.customerName) + "</td>" : "") +
            "<td>" + escapeHtml(r.costumeName) + "</td>" +
            "<td>" + escapeHtml(r.dueDate) + "</td>" +
            "<td>" + statusBadge(r.status) + "</td>" +
            "<td>" + escapeHtml(r.rentalId) + "</td>" +
            "<td><button class='btn btn--link receipt-btn' data-index='" + i + "'>Receipt</button></td>";
        body.appendChild(row);
    });

    body.querySelectorAll(".receipt-btn").forEach(function (btn) {
        btn.addEventListener("click", function () {
            openReceipt(receiptRows[btn.dataset.index]);
        });
    });
}

/* Turn one table row into the shape showReceipt() expects */
function openReceipt(r) {
    const costume = allCostumes.find(c => c.costumeName === r.costumeName);
    showReceipt({
        title: "Receipt",
        rentalId: r.rentalId,
        customerName: isAdmin ? r.customerName : currentCustomerName,
        costume: costume,
        startDate: r.startDate,
        dueDate: r.dueDate,
        days: daysBetween(r.startDate, r.dueDate),
        totalCost: r.totalCost,
        returnDate: r.returnDate,
        lateFee: r.lateFee
    });
}

/* ============================================================
   RECEIPT MODAL
   ============================================================ */

/* nicely formats "5 December 2026" from a yyyy-mm-dd input */
function formatLongDate(iso) {
    try {
        return new Date(iso).toLocaleDateString("en-GB", { day: "numeric", month: "long", year: "numeric" });
    } catch (e) {
        return iso;
    }
}

/* nicely formats "Rs 1,200" */
function formatRs(amount) {
    const n = Number(amount) || 0;
    return "Rs " + n.toLocaleString("en-GB");
}

function showReceipt(data) {
    document.getElementById("receiptTitle").textContent = data.title || "Reservation Confirmed";
    document.getElementById("receiptId").textContent = data.rentalId;
    document.getElementById("receiptGuest").textContent = data.customerName;

    if (data.costume) {
        document.getElementById("receiptCategory").textContent =
            data.costume.category + " · " + data.costume.era;
        document.getElementById("receiptName").textContent = data.costume.costumeName;
        document.getElementById("receiptDaily").textContent = formatRs(data.costume.dailyHirePrice) + " per day";
        const img = document.getElementById("receiptPhoto");
        img.src = "images/costumes/" + data.costume.costumeId + ".png";
        img.alt = data.costume.costumeName;
        img.style.display = "";    /* reset in case onerror hid it last time */
        const fb = document.querySelector(".receipt__photo-fallback");
        if (fb) fb.style.display = "none";
    }

    document.getElementById("receiptPeriod").textContent =
        formatLongDate(data.startDate) + " to " + formatLongDate(data.dueDate);
    document.getElementById("receiptDays").textContent = data.days + (data.days === 1 ? " day" : " days");
    /* returned date + late fee rows only show when there is something to show */
    const lateFee = Number(data.lateFee) || 0;
    document.getElementById("receiptReturnedRow").hidden = !data.returnDate;
    if (data.returnDate) document.getElementById("receiptReturned").textContent = formatLongDate(data.returnDate);
    document.getElementById("receiptLateRow").hidden = lateFee === 0;
    if (lateFee > 0) document.getElementById("receiptLate").textContent = formatRs(lateFee);
    document.getElementById("receiptTotal").textContent = formatRs(Number(data.totalCost) + lateFee);

    document.getElementById("receiptModal").classList.add("is-open");
}

function wireReceiptModal() {
    const overlay = document.getElementById("receiptModal");

    /* X button + Close button both carry data-close */
    overlay.querySelectorAll("[data-close]").forEach(function (btn) {
        btn.addEventListener("click", function () { overlay.classList.remove("is-open"); });
    });
    /* click on the dark area closes */
    overlay.addEventListener("click", function (e) {
        if (e.target === overlay) overlay.classList.remove("is-open");
    });
    /* Escape closes */
    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape" && overlay.classList.contains("is-open")) {
            overlay.classList.remove("is-open");
        }
    });

    /* Print: tag the body so the print stylesheet hides everything else */
    document.getElementById("receiptPrint").addEventListener("click", function () {
        document.body.classList.add("is-printing-receipt");
        window.print();
        /* clean up after print dialog closes (both paths) */
        setTimeout(function () {
            document.body.classList.remove("is-printing-receipt");
        }, 500);
    });
}