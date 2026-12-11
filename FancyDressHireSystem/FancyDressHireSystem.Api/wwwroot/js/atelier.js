/* atelier.js - The Atelier page.
   Hero visible first. Click Find your look → marquee + form reveal.
   Dropdowns populate from the live catalogue only. Strict filters.
   Marquee is decorative and not clickable. */

const ERA_DEFS = {
    "Antiquity to Medieval": ["Ancient Egyptian", "Ancient Roman", "Byzantine", "Iron Age", "Viking", "Medieval", "Heian", "Mughal"],
    "Renaissance and Baroque": ["Renaissance", "Elizabethan", "Tudor", "Baroque", "Rococo", "Venetian"],
    "Regency to Edwardian": ["Regency", "Napoleonic", "Georgian", "Victorian", "Habsburg", "Imperial Russian", "Edwardian", "Commedia dell'arte", "Ottoman"],
    "Early 20th Century": ["1920s", "1930s", "1940s", "1950s"],
    "Late 20th Century": ["1960s", "1970s", "1980s", "1990s"],
    "Modern": ["2000s", "2010s", "Modern"],
    "Fantasy": ["Fantasy", "Gothic", "Halloween", "Winter"]
};

const OCCASION_DEFS = {
    "Masquerade": ["Masquerade", "After Dark"],
    "Decades party": ["Decades", "Party"],
    "Period ball": ["Royal", "Historical"],
    "Festival": ["Festive", "Party"],
    "Theatre": ["Masquerade", "Historical", "After Dark"]
};

const BUDGET_DEFS = [
    { label: "Rs 500 to 800", min: 500, max: 800 },
    { label: "Rs 800 to 1100", min: 801, max: 1100 },
    { label: "Rs 1100 to 1400", min: 1101, max: 1400 },
    { label: "Over Rs 1400", min: 1401, max: 99999 }
];

const FEMALE_HINTS = ["gown", "lehenga", "kimono", "duchess", "lady", "queen", "empress", "tsarina", "countess", "princess", "swan", "witch", "widow", "flapper", "marquise", "courtesan", "shift dress", "tea dress", "party dress", "slip dress", "swing dress", "maxi dress", "bow dress", "full-skirt dress", "tulle dress", "saloon dress"];

const MALE_HINTS = ["suit", "doublet", "uniform", "tailcoat", "officer", "sultan", "pharaoh", "king", "nobleman", "lord", "chieftain", "senator", "knight", "archduke", "musketeer", "tabard", "toga", "kaftan", "viking", "gangster", "overcoat", "maharaja", "captain", "rocker", "sorcerer", "tuxedo", "dinner jacket", "frock coat", "vampire coat", "prince", "blazer", "dickensian", "sash coat", "officer coat", "raven lord", "dracula", "jumper", "gold-embroidered cape"];
function inferGender(c) {
    const n = (c.costumeName || "").toLowerCase();
    const f = FEMALE_HINTS.some(k => n.includes(k));
    const m = MALE_HINTS.some(k => n.includes(k));
    if (m && !f) return "Male";
    if (f && !m) return "Female";
    return "Unisex";
}

let allCostumes = [];
let availableBudgets = [];

document.addEventListener("DOMContentLoaded", init);

async function init() {
    try {
        const me = await apiGet("/api/auth/me");
        fillSidebar(me);
        applyRole(me);
    } catch (e) { return; }

    try {
        allCostumes = await apiGet("/api/costumes");
    } catch (e) {
        allCostumes = [];
    }

    buildDropdowns();
    renderMarquee();   /* render the track now so it's ready when revealed */

    document.getElementById("atelierOpen").addEventListener("click", openForm);
    document.getElementById("atelierQuizForm").addEventListener("submit", onSubmit);
    document.getElementById("atelierRestart").addEventListener("click", restart);
}

function fillSidebar(me) {
    const user = document.getElementById("sideUser");
    const avatar = document.getElementById("sideAvatar");
    const role = document.getElementById("sideRole");
    const label = me.fullName || me.userName || "";
    if (user) user.textContent = label;
    if (avatar) avatar.textContent = (label || "A").charAt(0).toUpperCase();
    if (role && me.userRole) role.textContent = me.userRole;
}

/* CTA click: reveal marquee + form, scroll to them */
function openForm() {
    const marquee = document.getElementById("atelierMarquee");
    const form = document.getElementById("find-your-look");
    marquee.hidden = false;
    form.hidden = false;
    /* if marquee wasn't rendered yet (first load race), try again */
    if (document.getElementById("atelierMarqueeTrack").childElementCount === 0) {
        renderMarquee();
    }
    marquee.scrollIntoView({ behavior: "smooth", block: "start" });
}

/* ----- Dropdowns: only options the catalogue can actually serve ----- */
function buildDropdowns() {
    const occasions = Object.keys(OCCASION_DEFS).filter(function (key) {
        const cats = OCCASION_DEFS[key];
        return allCostumes.some(c => cats.includes(c.category));
    });
    const eras = Object.keys(ERA_DEFS).filter(function (key) {
        const list = ERA_DEFS[key];
        return allCostumes.some(c => list.includes(c.era));
    });
    availableBudgets = BUDGET_DEFS.filter(function (b) {
        return allCostumes.some(c => c.dailyHirePrice >= b.min && c.dailyHirePrice <= b.max);
    });

    fillSelect("qOccasion", "Choose an occasion", occasions);
    fillSelect("qEra", "Choose an era", eras);
    fillSelect("qBudget", "Choose a budget", availableBudgets.map(b => b.label));

    const hasFemale = allCostumes.some(c => inferGender(c) === "Female");
    const hasMale = allCostumes.some(c => inferGender(c) === "Male");
    const gender = [];
    if (hasFemale) gender.push("Female");
    if (hasMale) gender.push("Male");
    gender.push("No preference");
    fillSelect("qGender", "Choose", gender);
}

function fillSelect(id, placeholder, options) {
    const sel = document.getElementById(id);
    if (!sel) return;
    sel.innerHTML = '<option value="">' + placeholder + '</option>'
        + options.map(o => '<option>' + escapeHtml(o) + '</option>').join("");
}

/* ----- Marquee (decorative, non-interactive) ----- */
function renderMarquee() {
    const track = document.getElementById("atelierMarqueeTrack");
    if (!track || allCostumes.length === 0) return;
    if (track.childElementCount > 0) return;

    const show = allCostumes
        .filter(c => c.availableQuantity > 0)
        .slice(0, 20);
    if (show.length === 0) return;

    const buildItem = function (c) {
        const d = document.createElement("div");
        d.className = "atelier-marquee__item";
        d.setAttribute("aria-hidden", "true");
        d.innerHTML =
            '<div class="atelier-marquee__image">' +
            '<img src="images/costumes/' + c.costumeId + '.png" alt="" loading="lazy" onerror="this.remove()">' +
            '</div>' +
            '<div class="atelier-marquee__name">' + escapeHtml(c.costumeName) + '</div>' +
            '<div class="atelier-marquee__era">' + escapeHtml(c.era || c.category) + '</div>';
        return d;
    };

    /* duplicate so the -50% CSS translate loops seamlessly */
    [...show, ...show].forEach(c => track.appendChild(buildItem(c)));
}

/* ----- Submit: strict filtering ----- */
function onSubmit(event) {
    event.preventDefault();
    const form = event.target;
    const answers = {
        occasion: form.occasion.value,
        era: form.era.value,
        budget: form.budget.value,
        gender: form.gender.value
    };

    /* require at least one choice */
    const chose = answers.occasion || answers.era || answers.budget || answers.gender;
    if (!chose) {
        showAtelierNote("Please choose at least one detail so we can style your selection.");
        return;
    }
    const matches = filterCostumes(allCostumes, answers);
    renderResults(matches.slice(0, 12), answers);

    const results = document.getElementById("atelierResults");
    results.hidden = false;
    results.scrollIntoView({ behavior: "smooth", block: "start" });
}

function showAtelierNote(text) {
    let note = document.getElementById("atelierFormNote");
    if (!note) {
        note = document.createElement("p");
        note.id = "atelierFormNote";
        note.className = "atelier-form__note";
        document.getElementById("atelierQuizForm").appendChild(note);
    }
    note.textContent = text;
    setTimeout(() => { if (note) note.textContent = ""; }, 4000);
}

function filterCostumes(costumes, a) {
    return costumes.filter(function (c) {
        if (a.occasion) {
            const cats = OCCASION_DEFS[a.occasion] || [];
            if (!cats.includes(c.category)) return false;
        }
        if (a.era) {
            const eras = ERA_DEFS[a.era] || [];
            if (!eras.includes(c.era)) return false;
        }
        if (a.budget) {
            const b = availableBudgets.find(x => x.label === a.budget);
            if (b && (c.dailyHirePrice < b.min || c.dailyHirePrice > b.max)) return false;
        }
        if (a.gender === "Female" && inferGender(c) !== "Female") return false;
        if (a.gender === "Male" && inferGender(c) !== "Male") return false;
        return true;
    }).sort(function (a, b) {
        if ((a.availableQuantity > 0) !== (b.availableQuantity > 0)) {
            return (b.availableQuantity > 0) - (a.availableQuantity > 0);
        }
        return a.dailyHirePrice - b.dailyHirePrice;
    });
}

function renderResults(items, answers) {
    document.getElementById("atelierHeadline").textContent = composeHeadline(answers, items.length);

    const grid = document.getElementById("atelierGrid");
    grid.innerHTML = "";

    if (items.length === 0) {
        grid.innerHTML = '<div class="atelier-empty">' +
            '<p class="atelier-empty__eyebrow">A note from the atelier</p>' +
            '<p class="atelier-empty__text">The atelier is being curated for this combination. Tell us what you are looking for and our stylist will prepare suggestions.</p>' +
            '<a class="btn btn--outline" href="mailto:styling@grandatelier.mu?subject=Styling%20request">Write to the stylist</a>' +
            '</div>';
        return;
    }

    items.forEach(function (c) {
        const available = c.availableQuantity > 0;
        const card = document.createElement("div");
        card.className = "costume-card";
        card.innerHTML =
            "<div class='costume-card__image'>" +
            "<img src='images/costumes/" + c.costumeId + ".png' alt='" + escapeHtml(c.costumeName) + "' class='costume-card__photo' loading='lazy' onerror=\"this.remove()\" onload=\"this.parentElement.classList.add('has-photo')\">" +
            "<span class='costume-card__placeholder'>GA</span>" +
            "</div>" +
            "<div class='costume-card__body'>" +
            "<h3 class='costume-card__name'>" + escapeHtml(c.costumeName) + "</h3>" +
            "<p class='costume-card__era'>" + escapeHtml(c.category) + (c.era ? " · " + escapeHtml(c.era) : "") + "</p>" +
            "<p class='costume-card__price'>Rs " + c.dailyHirePrice + " / day</p>" +
            "<div class='costume-card__actions'>" +
            "<button class='btn btn--outline costume-card__view' data-id='" + c.costumeId + "'>Details</button>" +
            "<button class='btn btn--primary costume-card__reserve' data-id='" + c.costumeId + "'" + (available ? "" : " disabled") + ">Reserve</button>" +
            "</div>" +
            "</div>";
        grid.appendChild(card);
    });

    grid.querySelectorAll(".costume-card__reserve").forEach(function (btn) {
        btn.addEventListener("click", function () {
            if (btn.disabled) return;
            window.location.href = "rentals.html?costumeId=" + encodeURIComponent(btn.dataset.id);
        });
    });
    grid.querySelectorAll(".costume-card__view").forEach(function (btn) {
        btn.addEventListener("click", function () {
            window.location.href = "costumes.html?focus=" + encodeURIComponent(btn.dataset.id);
        });
    });
}

function composeHeadline(a, count) {
    const when = a.occasion === "Theatre" ? "for the stage"
        : a.occasion === "Festival" ? "for the festival"
            : a.occasion === "Decades party" ? "for a decades evening"
                : a.occasion === "Period ball" ? "for the ballroom"
                    : a.occasion === "Masquerade" ? "for the masquerade"
                        : "for your moment";

    const era = a.era ? a.era.toLowerCase() : "";
    const who = a.gender === "Female" ? ", for her" : a.gender === "Male" ? ", for him" : "";

    if (count === 0) return "Nothing matches just yet";
    if (era) return "Pieces " + when + ", set in the " + era + who;
    return "Pieces " + when + who;
}

function restart() {
    document.getElementById("atelierQuizForm").reset();
    document.getElementById("atelierResults").hidden = true;
    document.getElementById("find-your-look").scrollIntoView({ behavior: "smooth", block: "start" });
}