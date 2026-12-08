/* register.js — handles the customer registration form.
   Validates input on the frontend, then POSTs to /api/auth/register.
   On success the API returns 201 with { userName, customerId } and
   does NOT sign the user in, so we send them to the login page with
   a flag that shows a success toast there. */

const form = document.getElementById("registerForm");
const message = document.getElementById("registerMessage");
const password = document.getElementById("password");
const confirmPassword = document.getElementById("confirmPassword");
const toggle = document.getElementById("togglePassword");
const toggleConfirm = document.getElementById("toggleConfirmPassword");
const matchMessage = document.getElementById("passwordMatchMessage");
const submitButton = form.querySelector("button[type='submit']");

/* Show / hide for the main password field. */
toggle.addEventListener("click", function () {
    togglePasswordInput(password, toggle);
});

/* Show / hide for the confirm password field. */
toggleConfirm.addEventListener("click", function () {
    togglePasswordInput(confirmPassword, toggleConfirm);
});

function togglePasswordInput(inputEl, buttonEl) {
    if (inputEl.type === "password") {
        inputEl.type = "text";
        buttonEl.classList.add("is-showing");
        buttonEl.setAttribute("aria-label", "Hide password");
    } else {
        inputEl.type = "password";
        buttonEl.classList.remove("is-showing");
        buttonEl.setAttribute("aria-label", "Show password");
    }
}

/* Live password match check. Runs on every keystroke in either field. */
function checkPasswordMatch() {
    const pass = password.value;
    const confirm = confirmPassword.value;

    if (confirm === "") {
        /* Nothing typed in confirm yet, don't show a message. */
        matchMessage.textContent = "";
        matchMessage.className = "field__helper";
        submitButton.disabled = false;
        return;
    }

    if (pass === confirm) {
        matchMessage.textContent = "✓ Passwords match";
        matchMessage.className = "field__helper field__helper--ok";
        submitButton.disabled = false;
    } else {
        matchMessage.textContent = "Passwords do not match";
        matchMessage.className = "field__helper field__helper--error";
        submitButton.disabled = true;
    }
}

password.addEventListener("input", checkPasswordMatch);
confirmPassword.addEventListener("input", checkPasswordMatch);

/* Handle the submit. */
form.addEventListener("submit", async function (event) {

    event.preventDefault();
    message.className = "message message--error";
    message.textContent = "";

    const fullName = document.getElementById("fullName").value.trim();
    const email = document.getElementById("email").value.trim();
    const phone = document.getElementById("phone").value.trim();
    const username = document.getElementById("username").value.trim();
    const pass = password.value;
    const confirm = confirmPassword.value;

    /* --- Frontend validation --- */
    if (fullName === "") { message.textContent = "Please enter your full name."; return; }
    if (!email.includes("@")) { message.textContent = "Email must contain an @ sign."; return; }
    if (phone.length < 7 || phone.length > 15) {
        message.textContent = "Phone must be 7 to 15 digits."; return;
    }
    if (!/^[0-9]+$/.test(phone)) {
        message.textContent = "Phone must contain digits only."; return;
    }
    if (username.length < 3 || username.length > 20) {
        message.textContent = "Username must be 3 to 20 characters."; return;
    }
    if (pass.length < 8) {
        message.textContent = "Password must be at least 8 characters."; return;
    }
    if (pass !== confirm) {
        message.textContent = "Passwords must match."; return;
    }

    /* Call the register endpoint. Disable the button while we wait
       so the form can't be submitted twice. */
    submitButton.disabled = true;
    try {
        await apiPost("/api/auth/register", {
            fullName: fullName,
            email: email,
            phone: phone,
            userName: username,
            password: pass
        });
        window.location.href = "login.html?registered=1";
    } catch (e) {
        /* apiPost throws with the server's error message on 400,
           for example "Username already taken" or "Email already in use". */
        message.textContent = e.message || "Could not create the account. Please try again.";
        submitButton.disabled = false;
    }
});