/* chat.js - the Atelier Concierge chat panel.
   Floating emerald bubble bottom-right on every logged-in page.
   Calls Anju's POST /api/chat endpoint. */

/* ---- grab the pieces from the HTML ---- */
const chatBubble = document.getElementById("chatBubble");
const chatPanel = document.getElementById("chatPanel");
const chatClose = document.getElementById("chatClose");
const chatForm = document.getElementById("chatForm");
const chatInput = document.getElementById("chatInput");
const chatSend = document.getElementById("chatSend");
const chatMessages = document.getElementById("chatMessages");
const chatWelcome = document.getElementById("chatWelcome");
const chatName = document.getElementById("chatWelcomeName");
const chatChips = document.querySelectorAll(".chat-chip");

/* key we use to store chat history in the browser */
const CHAT_STORAGE_KEY = "atelier-chat-history";

/* ---- small helpers ---- */

/* formats a Date as "10:24 AM" */
function timeLabel(d) {
    let h = d.getHours();
    const m = d.getMinutes().toString().padStart(2, "0");
    const am = h < 12 ? "AM" : "PM";
    h = h % 12;
    if (h === 0) h = 12;
    return h + ":" + m + " " + am;
}

/* keep the newest message in view */
function scrollToBottom() {
    chatMessages.scrollTop = chatMessages.scrollHeight;
}

/* escape &, <, > so AI text cannot inject HTML */
function escapeHtml(text) {
    const div = document.createElement("div");
    div.textContent = text;
    /* also escape quotes: this function replaces the one in api.js,
       and pages put names inside alt='...' attributes */
    return div.innerHTML.replace(/"/g, "&quot;").replace(/'/g, "&#39;");
}

/* ---- minimal markdown renderer for the bot's replies ----
   Handles pipe-tables, bold, italic, bullet lists and line breaks.
   Also highlights costume IDs (GA...) and rental IDs (R...) in gold. */

function renderMarkdown(text) {
    /* escape html first so the AI text cannot slip in <script> etc. */
    let safe = escapeHtml(text);

    /* 1. pull out pipe-tables and replace them with real HTML tables */
    const lines = safe.split("\n");
    const out = [];
    let i = 0;
    while (i < lines.length) {
        const line = lines[i];
        /* a table row looks like | cell | cell | */
        if (/^\s*\|.*\|\s*$/.test(line)) {
            const block = [];
            while (i < lines.length && /^\s*\|.*\|\s*$/.test(lines[i])) {
                block.push(lines[i].trim());
                i++;
            }
            out.push(renderTable(block));
        } else {
            out.push(line);
            i++;
        }
    }
    safe = out.join("\n");

    /* 2. bold: **text** */
    safe = safe.replace(/\*\*([^*\n]+)\*\*/g, "<strong>$1</strong>");

    /* 3. italic: *text* (but not **) */
    safe = safe.replace(/(^|[^*])\*([^*\n]+)\*(?!\*)/g, "$1<em>$2</em>");

    /* 4. bullet lists: lines starting with - or * */
    safe = safe.replace(/(^|\n)((?:[-*] .+(?:\n|$))+)/g, function (match, prefix, block) {
        const items = block.trim().split("\n")
            .map(l => l.replace(/^[-*] /, ""))
            .map(item => "<li>" + item + "</li>")
            .join("");
        return prefix + '<ul class="chat-list">' + items + "</ul>";
    });

    /* 5. highlight costume and rental IDs in gold */
    safe = safe.replace(/\b(GA\d{3,})\b/g, '<span class="chat-id chat-id--costume" title="Costume $1">$1</span>');
    safe = safe.replace(/\b(R\d{3,})\b/g, '<span class="chat-id chat-id--rental" title="Rental $1">$1</span>');

    /* 6. line breaks: convert plain \n to <br>, but not inside tables/lists */
    safe = safe.replace(/(<\/(?:table|ul)>)\n/g, "$1");
    safe = safe.replace(/\n(?!<)/g, "<br>");
    /* tidy up stray <br> right before/after block elements */
    safe = safe.replace(/<br>\s*(<(?:table|ul))/g, "$1");
    safe = safe.replace(/(<\/(?:table|ul)>)\s*<br>/g, "$1");

    return safe;
}

/* turn a block of pipe-table lines into an HTML table */
function renderTable(lines) {
    if (lines.length === 0) return "";

    /* parse each row: strip outer pipes, split on inner pipes */
    const rows = lines.map(line => {
        return line.replace(/^\|/, "").replace(/\|$/, "").split("|").map(c => c.trim());
    });

    let header = rows[0];
    let body = rows.slice(1);

    /* if the second row is just dashes/colons, drop it (it is the markdown divider) */
    if (body.length > 0 && body[0].every(cell => /^[-:\s]+$/.test(cell))) {
        body = body.slice(1);
    }

    let html = '<table class="chat-table"><thead><tr>';
    header.forEach(cell => { html += "<th>" + cell + "</th>"; });
    html += "</tr></thead><tbody>";
    body.forEach(row => {
        html += "<tr>";
        row.forEach(cell => { html += "<td>" + cell + "</td>"; });
        html += "</tr>";
    });
    html += "</tbody></table>";
    return html;
}

/* ---- open / close the panel ---- */
function openChat() {
    chatPanel.classList.add("is-open");
    chatPanel.setAttribute("aria-hidden", "false");
    chatBubble.classList.add("is-hidden");
    setTimeout(function () { chatInput.focus(); }, 80);
}

function closeChat() {
    chatPanel.classList.remove("is-open");
    chatPanel.setAttribute("aria-hidden", "true");
    chatBubble.classList.remove("is-hidden");
}

chatBubble.addEventListener("click", openChat);
chatClose.addEventListener("click", closeChat);

document.addEventListener("keydown", function (e) {
    if (e.key === "Escape" && chatPanel.classList.contains("is-open")) {
        closeChat();
    }
});

/* ---- maximize / restore button ---- */
const chatMaxBtn = document.getElementById("chatMaxBtn");
let isMaximized = false;

chatMaxBtn.addEventListener("click", function () {
    isMaximized = !isMaximized;
    chatPanel.classList.toggle("is-maximized", isMaximized);
    chatMaxBtn.setAttribute("aria-label", isMaximized ? "Restore" : "Maximize");
    chatMaxBtn.setAttribute("title", isMaximized ? "Restore" : "Maximize");
    /* clear any inline size set by the resize handle so the maximized
       class can take over (and restore cleanly when toggled off) */
    chatPanel.style.width = "";
    chatPanel.style.height = "";
    scrollToBottom();
});

/* ---- drag-to-resize from the top-left corner ---- */
const chatResize = document.getElementById("chatResize");
let isResizing = false;
let startX, startY, startW, startH;

chatResize.addEventListener("mousedown", function (e) {
    /* don't let resize work while maximized */
    if (isMaximized) return;
    e.preventDefault();
    isResizing = true;
    startX = e.clientX;
    startY = e.clientY;
    const rect = chatPanel.getBoundingClientRect();
    startW = rect.width;
    startH = rect.height;
    document.body.style.userSelect = "none";
    chatPanel.classList.add("is-resizing");
});

document.addEventListener("mousemove", function (e) {
    if (!isResizing) return;
    /* moving towards top-left makes the panel bigger */
    const dx = startX - e.clientX;
    const dy = startY - e.clientY;
    const newW = Math.max(360, Math.min(startW + dx, window.innerWidth - 40));
    const newH = Math.max(400, Math.min(startH + dy, window.innerHeight - 40));
    chatPanel.style.width = newW + "px";
    chatPanel.style.height = newH + "px";
});

document.addEventListener("mouseup", function () {
    if (isResizing) {
        isResizing = false;
        document.body.style.userSelect = "";
        chatPanel.classList.remove("is-resizing");
    }
});

/* ---- personalise greeting with the logged-in user's name ---- */
(async function loadName() {
    try {
        const r = await fetch("/api/me", { credentials: "same-origin" });
        if (!r.ok) return;
        const data = await r.json();
        const name = data.name || data.fullName || data.username;
        if (name) chatName.textContent = name;
    } catch (err) { /* keep default */ }
})();

/* ---- messages: add a bubble to the list ---- */

/* add a user or bot message. `savedTime` is used when restoring history. */
function addMessage(who, text, savedTime) {
    const timeStr = savedTime || timeLabel(new Date());

    const wrap = document.createElement("div");
    wrap.className = "chat-msg chat-msg--" + who;
    wrap.dataset.who = who;
    wrap.dataset.raw = text; /* store raw text for persistence */

    /* bot: little GA monogram avatar on the left */
    if (who === "bot") {
        const av = document.createElement("div");
        av.className = "chat-msg__avatar";
        av.innerHTML = "<i>A</i>";
        wrap.appendChild(av);
    }

    const body = document.createElement("div");
    body.className = "chat-msg__body";

    const bubble = document.createElement("div");
    bubble.className = "chat-msg__bubble";
    /* bot replies run through the markdown renderer; user text stays plain */
    if (who === "bot") {
        bubble.innerHTML = renderMarkdown(text);
    } else {
        bubble.textContent = text;
    }
    body.appendChild(bubble);

    const meta = document.createElement("div");
    meta.className = "chat-msg__meta";
    if (who === "user") {
        meta.innerHTML = timeStr +
            ' <svg class="chat-tick" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">' +
            '<polyline points="1 12 6 17 12 11"></polyline>' +
            '<polyline points="9 12 14 17 23 7"></polyline>' +
            '</svg>';
    } else {
        meta.textContent = timeStr;
    }
    body.appendChild(meta);

    wrap.appendChild(body);
    wrap.dataset.time = timeStr;
    chatMessages.appendChild(wrap);

    chatWelcome.classList.add("is-hidden");
    scrollToBottom();
    saveHistory();
    return wrap;
}

/* add the three-dot "typing" bubble while we wait */
function addTyping() {
    const wrap = document.createElement("div");
    wrap.className = "chat-msg chat-msg--bot chat-msg--typing";
    wrap.innerHTML =
        '<div class="chat-msg__avatar"><i>A</i></div>' +
        '<div class="chat-msg__body">' +
        '<div class="chat-msg__bubble">' +
        '<span class="chat-dot"></span>' +
        '<span class="chat-dot"></span>' +
        '<span class="chat-dot"></span>' +
        '</div>' +
        '</div>';
    chatMessages.appendChild(wrap);
    scrollToBottom();
    return wrap;
}

/* ---- reminder button: lets the user download an .ics file ----
   Triggered when the backend sends `reminder: { rentalId, url }`.
   Anju's endpoint generates the calendar file; we just link to it. */
function addReminderButton(botMessageEl, reminder) {
    const body = botMessageEl.querySelector(".chat-msg__body");
    const row = document.createElement("div");
    row.className = "chat-confirm"; /* reuse the same wrapper styling */

    /* build the link via DOM, not innerHTML, so the URL is safe */
    const link = document.createElement("a");
    link.href = reminder.url;
    link.setAttribute("download", ""); /* tells the browser to download, not navigate */
    link.className = "btn btn--primary";
    link.innerHTML =
        '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" style="width:14px;height:14px;vertical-align:-2px;margin-right:0.4rem">' +
        '<rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect>' +
        '<line x1="16" y1="2" x2="16" y2="6"></line>' +
        '<line x1="8" y1="2" x2="8" y2="6"></line>' +
        '<line x1="3" y1="10" x2="21" y2="10"></line>' +
        '</svg>' +
        'Add to calendar';
    row.appendChild(link);
    body.appendChild(row);
}

/* ---- confirm button (for when the backend starts sending confirm blocks) ---- */
function addConfirmButton(botMessageEl, confirm) {
    const body = botMessageEl.querySelector(".chat-msg__body");
    const row = document.createElement("div");
    row.className = "chat-confirm";
    row.innerHTML =
        '<button type="button" class="btn btn--primary">' +
        'Confirm return (Rs ' + Number(confirm.lateFee).toFixed(2) + ')' +
        '</button>';
    body.appendChild(row);

    row.querySelector("button").addEventListener("click", async function () {
        row.querySelector("button").disabled = true;
        try {
            const r = await fetch("/api/rentals/" + confirm.rentalId + "/return", {
                method: "POST",
                credentials: "same-origin"
            });
            if (r.ok) {
                addMessage("bot", "Done. Rental " + confirm.rentalId + " has been returned.");
                document.dispatchEvent(new CustomEvent("rental-returned", { detail: confirm.rentalId }));
            } else {
                addMessage("bot", "Could not confirm the return. Please try again.");
                row.querySelector("button").disabled = false;
            }
        } catch (err) {
            addMessage("bot", err.message || "Could not reach the server.");
            row.querySelector("button").disabled = false;
        }
    });
}

/* ---- chat history: save + load from the browser ----
   Uses sessionStorage, so history survives closing + reopening the
   panel and navigating between pages, but resets on full reload. */

function saveHistory() {
    const items = [];
    chatMessages.querySelectorAll(".chat-msg:not(.chat-msg--typing)").forEach(el => {
        items.push({
            who: el.dataset.who,
            text: el.dataset.raw,
            time: el.dataset.time
        });
    });
    try {
        sessionStorage.setItem(CHAT_STORAGE_KEY, JSON.stringify(items));
    } catch (e) { /* storage full or unavailable - not fatal */ }
}

function loadHistory() {
    let items;
    try {
        const raw = sessionStorage.getItem(CHAT_STORAGE_KEY);
        if (!raw) return;
        items = JSON.parse(raw);
    } catch (e) { return; }
    if (!Array.isArray(items) || items.length === 0) return;

    items.forEach(it => addMessage(it.who, it.text, it.time));
}

/* run once at load so returning to the page keeps the chat */
loadHistory();

/* ---- send a message to the backend ---- */
async function sendMessage(text) {
    text = (text || "").trim();
    if (text === "") return;

    addMessage("user", text);
    chatInput.value = "";
    chatSend.disabled = true;

    const typing = addTyping();

    try {
        const response = await fetch("/api/chat", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            credentials: "same-origin",
            body: JSON.stringify({ message: text })
        });

        typing.remove();

        if (response.ok) {
            const data = await response.json();
            const botMsg = addMessage("bot", data.reply || "(no reply)");
            if (data.confirm && data.confirm.rentalId) {
                addConfirmButton(botMsg, data.confirm);
            }
            if (data.reminder && data.reminder.url) {
                addReminderButton(botMsg, data.reminder);
            }
        } else {
            let errorMsg = "The assistant can't be reached right now.";
            try {
                const data = await response.json();
                if (data.error) errorMsg = data.error;
            } catch (err) { /* no body */ }
            addMessage("bot", errorMsg);
        }
    } catch (err) {
        typing.remove();
        addMessage("bot", err.message || "Could not reach the server.");
    } finally {
        chatSend.disabled = false;
        chatInput.focus();
    }
}

chatForm.addEventListener("submit", function (e) {
    e.preventDefault();
    sendMessage(chatInput.value);
});

chatChips.forEach(function (chip) {
    chip.addEventListener("click", function () {
        sendMessage(chip.dataset.prompt);
    });
});