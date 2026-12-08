/* dashboard.js — fills the dashboard with data.
   Two shapes, one per role:
   - Admin sees the whole collection: Total / Available / On Hire / Overdue
     plus the latest reservations across all customers.
   - Customer sees only their own account: On Hire / Overdue / Returned
     plus their own recent reservations.
   Field names match the backend model classes. */

document.addEventListener("DOMContentLoaded", init);

async function init() {

    /* 1. Who is logged in? Fill the sidebar chip and the hero.
       applyRole tags the body with role-admin / role-customer so the
       right stat row and table header get shown on dashboard.html. */
    let me;
    try {
        me = await apiGet("/api/auth/me");
        fillSidebar(me);
        applyRole(me);
        const nameEl = document.getElementById("welcomeName");
        if (nameEl) nameEl.textContent = me.fullName || me.userName;
    } catch (e) {
        return;   /* not logged in: api.js already sent us to login */
    }

    /* 2. Show today's date in the topbar. */
    document.getElementById("todayDate").textContent =
        new Date().toLocaleDateString("en-GB", { weekday: "long", day: "numeric", month: "long", year: "numeric" });

    /* 3. Load stats for this role and fill the tiles + recent list. */
    const role = (me.userRole || "").toLowerCase();
    try {
        if (role === "admin") {
            const stats = await apiGet("/api/dashboard/stats");
            setText("statTotal", stats.totalCostumes);
            setText("statAvailable", stats.available);
            setText("statOnHire", stats.onHire);
            setText("statOverdue", stats.overdue);
            fillRecent(stats.recentRentals || [], true);
        } else {
            /* Customer: compute the three tiles from /api/me/rentals.
               Backend returns the list newest first, so slice(0, 5) gives
               us the "Recent Reservations" rows too. */
            const mine = await apiGet("/api/me/rentals");
            let onHire = 0, overdue = 0, returned = 0;
            (mine || []).forEach(function (r) {
                if (r.status === "On Hire") onHire++;
                else if (r.status === "Overdue") overdue++;
                else if (r.status === "Returned") returned++;
            });
            setText("myOnHire", onHire);
            setText("myOverdue", overdue);
            setText("myReturned", returned);
            fillRecent((mine || []).slice(0, 5), false);
        }
    } catch (e) {
        /* If data can't load, leave the dashes showing. */
    }

    /* 4. Logout is handled by logout.js (shows a confirmation modal). */
}

/* Shared helper: fill the sidebar profile chip (used on every page).
   Prefer the full name if the backend ships one, fall back to username. */
function fillSidebar(me) {
    const user = document.getElementById("sideUser");
    const avatar = document.getElementById("sideAvatar");
    const role = document.getElementById("sideRole");
    const label = me.fullName || me.userName || "";
    if (user) user.textContent = label;
    if (avatar) avatar.textContent = (label || "A").charAt(0).toUpperCase();
    if (role && me.userRole) role.textContent = me.userRole;
}

/* Helper: put a value into an element by its id. Skips missing ids so
   the same function works for either stat row. */
function setText(id, value) {
    const el = document.getElementById(id);
    if (el) el.textContent = value;
}

/* Fill the "Recent Reservations" table with rows.
   showCustomer = true  -> admin view, keeps the customer column
   showCustomer = false -> customer view, drops it (always them). */
function fillRecent(rentals, showCustomer) {
    const body = document.getElementById("recentBody");
    if (!body) return;
    body.innerHTML = "";

    /* If there are none, show a friendly message instead of an empty table. */
    if (rentals.length === 0) {
        const cols = showCustomer ? 4 : 3;
        body.innerHTML = `<tr><td colspan="${cols}" class="empty-state">No recent reservations.</td></tr>`;
        return;
    }

    /* Build one table row per rental. */
    rentals.forEach(function (r) {
        const row = document.createElement("tr");
        if (r.status === "Overdue") row.className = "is-overdue";   /* red tint */
        let html = "";
        if (showCustomer) html += "<td>" + escapeHtml(r.customerName) + "</td>";
        html +=
            "<td>" + escapeHtml(r.costumeName) + "</td>" +
            "<td>" + escapeHtml(r.dueDate) + "</td>" +
            "<td>" + statusBadge(r.status) + "</td>";
        row.innerHTML = html;
        body.appendChild(row);
    });
}