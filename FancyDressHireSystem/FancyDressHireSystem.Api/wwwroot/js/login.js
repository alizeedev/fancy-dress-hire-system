/* login.js - handles the sign-in form for The Grand Atelier */

/* Temporary switch: true = use a test login so the page works
   on its own. Set to false once the real login API is ready. */
const USE_FAKE = false;

/* Grab the parts of the form we need from the HTML. */
const form = document.getElementById("loginForm");
const message = document.getElementById("loginMessage");
const password = document.getElementById("password");
const toggle = document.getElementById("togglePassword");

/* ---- Show / hide the password ----
   The password box starts as type="password" (dots). Clicking
   the button flips it to type="text" (readable) and back. */
toggle.addEventListener("click", function () {
    if (password.type === "password") {
        password.type = "text";
        toggle.classList.add("is-showing");
        toggle.setAttribute("aria-label", "Hide password");
    } else {
        password.type = "password";
        toggle.classList.remove("is-showing");
        toggle.setAttribute("aria-label", "Show password");
    }
});

/* ---- Handle the login when the form is submitted ---- */
form.addEventListener("submit", async function (event) {

    event.preventDefault();      /* stop the page from reloading */
    message.textContent = "";    /* clear any old error */

    /* Read what the user typed (trim removes stray spaces). */
    const username = document.getElementById("username").value.trim();
    const pass = password.value;

    /* Validation: both boxes must be filled in. */
    if (username === "" || pass === "") {
        message.textContent = "Please enter both your username and password.";
        return;
    }

    /* Temporary test login (works before the real API exists). */
    if (USE_FAKE) {
        if (username === "admin" && pass === "Admin123!") {
            window.location.href = "dashboard.html";   /* success */
        } else {
            message.textContent = "Invalid username or password.";
        }
        return;
    }

    /* Real login: send details to the server and wait for a reply. */
    try {
        const response = await fetch("/api/auth/login", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            credentials: "same-origin",
            body: JSON.stringify({ username, password: pass })
        });

        if (response.ok) {
            window.location.href = "dashboard.html";
        } else {
            // Read the error message from the response body, if any.
            let errorMsg = "Invalid username or password.";
            try {
                const data = await response.json();
                if (data.error) errorMsg = data.error;
            } catch (e) { /* no JSON body */ }
            message.textContent = errorMsg;
        }
    } catch (err) {
        message.textContent = err.message || "Could not reach the server. Please try again.";
    }
});


/* ============================================================
   FORGOT PASSWORD MODAL (3 steps)
   Step 1: user types email, clicks "Send reset link"
   Step 2: user picks a new password + confirm with match check
   Step 3: success screen
   Demo mode skips the real email link (we have no mail server).
   Flip USE_FAKE_RESET to false when the backend ships
   POST /api/auth/reset-password (Wed 9).
   ============================================================ */

/* true = pretend the reset worked, show step 3. */
const USE_FAKE_RESET = true;

/* ---- grab every part of the modal ---- */
const forgotLink = document.getElementById("forgotPasswordLink");
const forgotOverlay = document.getElementById("forgotPasswordOverlay");
const forgotClose = document.getElementById("forgotPasswordClose");

const step1 = document.getElementById("forgotStep1");
const step2 = document.getElementById("forgotStep2");
const step3 = document.getElementById("forgotStep3");

const emailForm = document.getElementById("forgotEmailForm");
const emailInput = document.getElementById("forgotEmail");
const emailMsg = document.getElementById("forgotEmailMessage");
const emailDisplay = document.getElementById("forgotEmailDisplay");

const resetForm = document.getElementById("forgotResetForm");
const newPwd = document.getElementById("forgotNewPassword");
const confirmPwd = document.getElementById("forgotConfirmPassword");
const matchMsg = document.getElementById("forgotMatchMessage");
const resetMsg = document.getElementById("forgotResetMessage");
const resetSubmit = document.getElementById("forgotResetSubmit");
const toggleNew = document.getElementById("toggleForgotNew");
const toggleConf = document.getElementById("toggleForgotConfirm");

const doneClose = document.getElementById("forgotDoneClose");

/* we remember the email across steps so step 2 can use it */
let currentEmail = "";

/* show one step, hide the other two */
function showStep(n) {
    step1.hidden = (n !== 1);
    step2.hidden = (n !== 2);
    step3.hidden = (n !== 3);
}

/* open the modal: wipe everything, go to step 1 */
function openForgot() {
    showStep(1);
    emailMsg.textContent = ""; emailMsg.className = "message";
    resetMsg.textContent = ""; resetMsg.className = "message";
    matchMsg.textContent = ""; matchMsg.className = "field__helper";
    emailInput.value = "";
    newPwd.value = "";
    confirmPwd.value = "";
    resetSubmit.disabled = true;
    forgotOverlay.classList.add("is-open");
    setTimeout(function () { emailInput.focus(); }, 50);
}

function closeForgot() {
    forgotOverlay.classList.remove("is-open");
}

/* click the "Forgot password?" link */
forgotLink.addEventListener("click", function (e) {
    e.preventDefault();
    openForgot();
});

/* click the X */
forgotClose.addEventListener("click", closeForgot);

/* click on the dark background (outside the box) */
forgotOverlay.addEventListener("click", function (e) {
    if (e.target === forgotOverlay) closeForgot();
});

/* press Escape */
document.addEventListener("keydown", function (e) {
    if (e.key === "Escape" && forgotOverlay.classList.contains("is-open")) {
        closeForgot();
    }
});

/* ---- Step 1 submit: check the email, move to step 2 ---- */
emailForm.addEventListener("submit", function (e) {
    e.preventDefault();
    const email = emailInput.value.trim();

    /* must have something, and it must contain @ */
    if (email === "" || !email.includes("@")) {
        emailMsg.textContent = "Please enter a valid email.";
        emailMsg.className = "message message--error";
        return;
    }

    /* save the email for the backend call later */
    currentEmail = email;
    emailDisplay.textContent = email;

    /* go to step 2, focus the first password field */
    showStep(2);
    setTimeout(function () { newPwd.focus(); }, 50);
});

/* ---- live password match check (runs as the user types) ---- */
function checkMatch() {
    const a = newPwd.value;
    const b = confirmPwd.value;

    /* both empty: no message, stay disabled */
    if (a === "" && b === "") {
        matchMsg.textContent = "";
        matchMsg.className = "field__helper";
        resetSubmit.disabled = true;
        return;
    }

    /* new password too short: tell them, stay disabled */
    if (a.length < 8) {
        matchMsg.textContent = "Password must be at least 8 characters.";
        matchMsg.className = "field__helper field__helper--error";
        resetSubmit.disabled = true;
        return;
    }

    /* waiting for them to type the confirm */
    if (b === "") {
        matchMsg.textContent = "";
        matchMsg.className = "field__helper";
        resetSubmit.disabled = true;
        return;
    }

    /* match: green, enable submit */
    if (a === b) {
        matchMsg.textContent = "Passwords match.";
        matchMsg.className = "field__helper field__helper--ok";
        resetSubmit.disabled = false;
    } else {
        /* mismatch: red, stay disabled */
        matchMsg.textContent = "Passwords do not match.";
        matchMsg.className = "field__helper field__helper--error";
        resetSubmit.disabled = true;
    }
}

newPwd.addEventListener("input", checkMatch);
confirmPwd.addEventListener("input", checkMatch);

/* ---- wire up the eye toggles on both password fields ---- */
function wireEye(btn, input) {
    btn.addEventListener("click", function () {
        if (input.type === "password") {
            input.type = "text";
            btn.classList.add("is-showing");
            btn.setAttribute("aria-label", "Hide password");
        } else {
            input.type = "password";
            btn.classList.remove("is-showing");
            btn.setAttribute("aria-label", "Show password");
        }
    });
}
wireEye(toggleNew, newPwd);
wireEye(toggleConf, confirmPwd);

/* ---- Step 2 submit: actually reset the password ---- */
resetForm.addEventListener("submit", async function (e) {
    e.preventDefault();
    resetMsg.textContent = "";
    resetMsg.className = "message";

    const a = newPwd.value;
    const b = confirmPwd.value;

    /* double-check rules on submit (in case the button was enabled somehow) */
    if (a.length < 8) {
        resetMsg.textContent = "Password must be at least 8 characters.";
        resetMsg.className = "message message--error";
        return;
    }
    if (a !== b) {
        resetMsg.textContent = "Passwords do not match.";
        resetMsg.className = "message message--error";
        return;
    }

    /* demo mode: skip the backend call, jump to success */
    if (USE_FAKE_RESET) {
        showStep(3);
        return;
    }

    /* real call: hit the backend endpoint */
    try {
        const response = await fetch("/api/auth/reset-password", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            credentials: "same-origin",
            body: JSON.stringify({ email: currentEmail, newPassword: a })
        });

        if (response.ok) {
            showStep(3);
        } else {
            let errorMsg = "Could not reset your password. Please try again.";
            try {
                const data = await response.json();
                if (data.error) errorMsg = data.error;
            } catch (err) { /* no JSON body */ }
            resetMsg.textContent = errorMsg;
            resetMsg.className = "message message--error";
        }
    } catch (err) {
        resetMsg.textContent = err.message || "Could not reach the server. Please try again.";
        resetMsg.className = "message message--error";
    }
});

/* ---- Step 3: close the modal and go back to the login form ---- */
doneClose.addEventListener("click", closeForgot);