/* atelier.js - The Atelier page.
   A scroll story: hero, the moving strip, then the 7 collections unveil
   one after another. Find your look opens the quiz (exact or closest
   matches), Surprise me shows one piece, Ask the Concierge opens the AI chat. */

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
let lastAnswers = {};       /* the quiz answers, reused by Ask the Concierge */
let lastSurpriseId = "";    /* so Surprise me never shows the same piece twice in a row */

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
    renderCollections();

    document.getElementById("atelierOpen").addEventListener("click", openForm);
    document.getElementById("atelierQuizForm").addEventListener("submit", onSubmit);
    document.getElementById("atelierRestart").addEventListener("click", restart);
    document.getElementById("atelierSurprise").addEventListener("click", function () { surpriseMe(true); });
    document.getElementById("atelierAsk").addEventListener("click", askConcierge);
    document.getElementById("atelierBack").addEventListener("click", atelierBack);
    /* spotlight and quiz start hidden; the hero buttons reveal them */

    revealOnScroll(document.querySelectorAll("[data-reveal]"));
    parallaxHero();
}

/* -----  cinematic reveal -----
   Anything marked data-reveal gets .is-revealed the first time it
   scrolls into view; the CSS turns that into the slow animations. */
function revealOnScroll(elements) {
    if (!("IntersectionObserver" in window)) {
        elements.forEach(el => el.classList.add("is-revealed"));
        return;
    }
    const observer = new IntersectionObserver(function (entries) {
        entries.forEach(function (entry) {
            if (entry.isIntersecting) {
                entry.target.classList.add("is-revealed");
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.15 });
    elements.forEach(el => observer.observe(el));
}

/* -----  the hero photo moves slower than the page (parallax) ----- */
function parallaxHero() {
    const hero = document.querySelector(".atelier-hero");
    if (!hero || window.matchMedia("(prefers-reduced-motion: reduce)").matches) return;
    let waiting = false;
    window.addEventListener("scroll", function () {
        if (waiting) return;
        waiting = true;
        requestAnimationFrame(function () {
            const y = Math.min(window.scrollY, hero.offsetHeight);
            hero.style.backgroundPositionY = "calc(50% + " + (y * 0.35) + "px)";
            waiting = false;
        });
    });
}

function fillSidebar(me) {
    const user = document.getElementById("sideUser");
    const avatar = document.getElementById("sideAvatar");
    /* admin has no fullName, so show a proper display name instead of "admin" */
    const label = me.fullName || (me.userRole === "Admin" ? "Atelier Admin" : me.userName) || "";
    if (user) user.textContent = label;
    if (avatar) avatar.textContent = label.charAt(0).toUpperCase();
}


/* Find your look (hero button): reveal the quiz section,
   show the back button, and glide down to it. */
function openForm() {
    const form = document.getElementById("find-your-look");
    form.hidden = false;
    document.getElementById("atelierBack").hidden = false;
    form.scrollIntoView({ behavior: "smooth", block: "start" });
}

/* Back button: hide the quiz, spotlight and results, return to the hero. */
function atelierBack() {
    document.getElementById("find-your-look").hidden = true;
    document.getElementById("atelierSpotlight").hidden = true;
    document.getElementById("atelierResults").hidden = true;
    document.getElementById("atelierBack").hidden = true;
    document.getElementById("atelierQuizForm").reset();
    window.scrollTo({ top: 0, behavior: "smooth" });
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

    /* each piece is a link to its details on the Collection page */
    const buildItem = function (c) {
        const d = document.createElement("a");
        d.className = "atelier-marquee__item";
        d.href = "costumes.html?focus=" + encodeURIComponent(c.costumeId);
        d.innerHTML =
            '<div class="atelier-marquee__image">' +
            '<img src="images/costumes/' + c.costumeId + '.png" alt="" loading="lazy" onerror="this.remove()">' +
            '</div>' +
            '<div class="atelier-marquee__name">' + escapeHtml(c.costumeName) + '</div>' +
            '<div class="atelier-marquee__era">' + escapeHtml(c.era || c.category) + '</div>';
        return d;
    };

    /* duplicate so the -50% CSS translate loops seamlessly.
   The copies are hidden from screen readers and the Tab key. */
    show.forEach(c => track.appendChild(buildItem(c)));
    show.forEach(function (c) {
        const copy = buildItem(c);
        copy.setAttribute("aria-hidden", "true");
        copy.tabIndex = -1;
        track.appendChild(copy);
    });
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
    lastAnswers = answers;

    let matches = filterCostumes(allCostumes, answers);
    let loosened = [];

    /* nothing exact? loosen one filter at a time until something fits */
    if (matches.length === 0) {
        const closest = findClosest(answers);
        matches = closest.items;
        loosened = closest.loosened;
    }
    renderResults(matches.slice(0, 12), answers, loosened);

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

/* Loosen the answers one at a time (budget first, then era, then
   occasion) and return the first set of costumes that matches.
   "For whom" is never loosened. */
function findClosest(answers) {
    const order = ["budget", "era", "occasion"];
    const relaxed = Object.assign({}, answers);
    const loosened = [];

    for (let i = 0; i < order.length; i++) {
        const key = order[i];
        if (!relaxed[key]) continue;       /* not chosen, nothing to loosen */
        relaxed[key] = "";
        loosened.push(key);
        const items = filterCostumes(allCostumes, relaxed);
        if (items.length > 0) return { items: items, loosened: loosened };
    }
    return { items: [], loosened: loosened };
}

function renderResults(items, answers, loosened) {
    loosened = loosened || [];
    const note = document.getElementById("atelierResultsNote");

    if (items.length > 0 && loosened.length > 0) {
        /* closest matches, not exact ones */
        document.getElementById("atelierHeadline").textContent = "Nothing exact, but these come close";
        note.textContent = "We loosened your " + loosened.join(" and ") + " to find these.";
        note.hidden = false;
    } else {
        document.getElementById("atelierHeadline").textContent = composeHeadline(answers, items.length);
        note.hidden = true;
    }

    const grid = document.getElementById("atelierGrid");
    grid.innerHTML = "";

    if (items.length === 0) {
        grid.innerHTML = '<div class="atelier-empty">' +
            '<p class="atelier-empty__eyebrow">A note from the atelier</p>' +
            '<p class="atelier-empty__text">Nothing in the archive fits this combination yet. Ask our Concierge below and it will suggest something close.</p>' +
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
            "<span class='atelier-discover atelier-discover--card'>Discover piece →</span>" +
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
    /* clicking the photo opens the details too */
    grid.querySelectorAll(".costume-card__image").forEach(function (img, i) {
        img.addEventListener("click", function () {
            window.location.href = "costumes.html?focus=" + encodeURIComponent(items[i].costumeId);
        });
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
/* -----  Ask the Concierge (opens the AI chat with the request typed in) ----- */
function conciergePrompt(a) {
    let text = "Suggest some available costumes";
    if (a.occasion) text += " for a " + a.occasion.toLowerCase();
    if (a.gender === "Male") text += " for a man";
    if (a.gender === "Female") text += " for a woman";
    if (a.era) text += ", " + a.era + " style";
    if (a.budget) text += ", budget " + a.budget + " per day";
    return text + ".";
}

function askConcierge() {
    /* openChat and sendMessage come from chat.js */
    if (typeof openChat !== "function") return;
    openChat();
    sendMessage(conciergePrompt(lastAnswers));
}

/* -----  Shop by collection (one photo tile per collection) ----- */
const COLLECTION_ORDER = ["Royal", "Historical", "Masquerade", "Decades", "After Dark", "Festive", "Party"];
const COLLECTION_LINES = {
    "Royal": "Crowns, courts and coronations",
    "Historical": "Through the centuries",
    "Masquerade": "Behind the mask",
    "Decades": "From flappers to the 2010s",
    "After Dark": "Gothic, velvet and candlelight",
    "Festive": "Winter, Christmas and celebration",
    "Party": "Made for the dance floor"
};

function renderCollections() {
    const grid = document.getElementById("atelierCollections");
    if (!grid) return;
    grid.innerHTML = "";

    COLLECTION_ORDER.forEach(function (name) {
        const pieces = allCostumes.filter(c => c.category === name);
        if (pieces.length === 0) return;          /* skip empty collections */
        const cover = pieces.find(c => c.availableQuantity > 0) || pieces[0];

        const tile = document.createElement("a");
        tile.className = "atelier-collection";
        tile.href = "costumes.html?category=" + encodeURIComponent(name);
        tile.style.setProperty("--i", grid.children.length);   /* 0, 1, 2... for the one-after-another delay */
        tile.innerHTML =
            '<img src="images/costumes/' + cover.costumeId + '.png" alt="" loading="lazy" onerror="this.remove()">' +
            '<span class="atelier-collection__text">' +
            '<span class="atelier-collection__name">' + escapeHtml(name) + '</span>' +
            '<span class="atelier-collection__line">' + escapeHtml(COLLECTION_LINES[name] || "") + '</span>' +
            '<span class="atelier-collection__count">' + pieces.length + ' pieces</span>' +
            '<span class="atelier-discover">Discover →</span>' +
            '</span>';
        grid.appendChild(tile);
    });
}


/* -----  Surprise me (one random available costume, shown big) -----
   scrollTo = true when the hero button was clicked: glide down to it. */
function surpriseMe(scrollTo) {
    const pool = allCostumes.filter(c => c.availableQuantity > 0);
    if (pool.length === 0) return;

    let pick = pool[Math.floor(Math.random() * pool.length)];
    while (pool.length > 1 && pick.costumeId === lastSurpriseId) {
        pick = pool[Math.floor(Math.random() * pool.length)];
    }
    lastSurpriseId = pick.costumeId;

    /* reveal the spotlight section and the back button on first click */
    const spotlight = document.getElementById("atelierSpotlight");
    spotlight.hidden = false;
    document.getElementById("atelierBack").hidden = false;

    const inner = document.getElementById("atelierSpotlightInner");

    /* already showing a piece? fade it out, then swap in the new one */
    if (inner.childElementCount > 0) {
        inner.classList.add("is-swapping");
        setTimeout(function () {
            fillSpotlight(inner, pick);
            inner.classList.remove("is-swapping");
        }, 350);
    } else {
        fillSpotlight(inner, pick);
    }

    if (scrollTo === true) {
        spotlight.scrollIntoView({ behavior: "smooth", block: "start" });
    }
}

/* draws one costume into the spotlight */
function fillSpotlight(inner, pick) {
    inner.innerHTML =
        '<div class="atelier-spotlight__image">' +
        '<img src="images/costumes/' + pick.costumeId + '.png" alt="' + escapeHtml(pick.costumeName) + '" onerror="this.remove()">' +
        '</div>' +
        '<div class="atelier-spotlight__info">' +
        '<p class="atelier-form__eyebrow">The atelier suggests ✦</p>' +
        '<h2 class="atelier-spotlight__name">' + escapeHtml(pick.costumeName) + '</h2>' +
        '<p class="atelier-spotlight__meta">' + escapeHtml(pick.category) + (pick.era ? ' · ' + escapeHtml(pick.era) : '') + ' · Size ' + escapeHtml(pick.size || "-") + '</p>' +
        '<p class="atelier-spotlight__price">Rs ' + pick.dailyHirePrice + ' <span>/ day</span></p>' +
        '<div class="atelier-spotlight__actions">' +
        '<a class="btn btn--primary" href="rentals.html?costumeId=' + encodeURIComponent(pick.costumeId) + '">Reserve</a>' +
        '<a class="btn btn--outline" href="costumes.html?focus=' + encodeURIComponent(pick.costumeId) + '">Details</a>' +
        '<button type="button" class="btn btn--link" id="atelierAnother">Another ↻</button>' +
        '</div>' +
        '</div>';
    document.getElementById("atelierAnother").addEventListener("click", function () { surpriseMe(false); });
}

function restart() {
    document.getElementById("atelierQuizForm").reset();
    document.getElementById("atelierResults").hidden = true;
    document.getElementById("find-your-look").scrollIntoView({ behavior: "smooth", block: "start" });
}