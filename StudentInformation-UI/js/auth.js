/* ==========================================================================
   Sign-in, demo access, password visibility, lockout, change password
   ========================================================================== */

(function () {
  "use strict";

  var SIS = (window.SIS = window.SIS || {});
  var util = SIS.util;

  var failedAttempts = 0;
  var lockedUntil = 0;
  var lockTimer = null;

  function loginAlert(container, message, tone) {
    if (!container) return;
    if (!message) {
      container.innerHTML = "";
      container.hidden = true;
      return;
    }
    container.hidden = false;
    container.innerHTML =
      '<div class="alert alert--' +
      (tone || "error") +
      '" role="' +
      (tone === "error" ? "alert" : "status") +
      '">' +
      SIS.ui.icon(tone === "success" ? "check-circle" : tone === "error" ? "alert-circle" : "info") +
      "<div>" +
      message +
      "</div></div>";
  }

  function findUserByCredentials(db, email, password) {
    var normalized = String(email || "").trim().toLowerCase();
    return db.users.find(function (user) {
      return user.email.toLowerCase() === normalized && user.password === password;
    });
  }

  function demoUserForRole(role) {
    var db = SIS.store.get();
    var preferred = {
      admin: "admin@northbridge.edu.ph",
      instructor: "r.salazar@northbridge.edu.ph",
      student: "alyssa.santos@student.northbridge.edu.ph"
    };
    return (
      db.users.find(function (user) {
        return user.email === preferred[role] && user.isActive;
      }) ||
      db.users.find(function (user) {
        return user.role === role && user.isActive;
      })
    );
  }

  function signIn(user) {
    var db = SIS.store.get();
    user.lastLogin = SIS.mock.demoToday + " 08:00";
    SIS.store.save(db);
    SIS.session.set(user.id);
    window.location.replace(SIS.paths.roleHome(user.role));
  }

  function startLockout(button, alert) {
    lockedUntil = Date.now() + 30000;
    button.disabled = true;
    var remaining = 30;
    loginAlert(
      alert,
      "Too many unsuccessful attempts. Try again in 30 seconds.",
      "error"
    );

    window.clearInterval(lockTimer);
    lockTimer = window.setInterval(function () {
      remaining -= 1;
      if (remaining <= 0) {
        window.clearInterval(lockTimer);
        lockTimer = null;
        button.disabled = false;
        lockedUntil = 0;
        failedAttempts = 0;
        loginAlert(alert, "", "info");
        return;
      }
      loginAlert(
        alert,
        "Too many unsuccessful attempts. Try again in " + remaining + " seconds.",
        "error"
      );
    }, 1000);
  }

  function initLogin() {
    var form = document.getElementById("login-form");
    if (!form) return;

    var email = document.getElementById("login-email");
    var password = document.getElementById("login-password");
    var showPassword = document.getElementById("show-password");
    var button = document.getElementById("login-button");
    var alert = document.getElementById("login-alert");
    var demoButtons = document.querySelectorAll("[data-demo]");
    var reason = util.query("reason");
    var requestedRole = util.query("role");

    if (reason === "auth") {
      loginAlert(alert, "Your session has ended. Sign in to continue.", "info");
    } else if (reason === "signout") {
      loginAlert(alert, "You have been signed out.", "info");
    } else if (reason === "reset") {
      loginAlert(alert, "Demo data has been reset. Use a demo account to sign in.", "success");
    } else if (reason === "password") {
      loginAlert(alert, "Your password was updated. Sign in with your new password.", "success");
    } else if (reason === "role") {
      loginAlert(
        alert,
        "Sign in with an account that can open that page. The page you requested is limited to " +
          util.html(requestedRole || "authorized") +
          " users.",
        "info"
      );
    }

    if (password) password.type = "password";

    if (showPassword) {
      showPassword.addEventListener("change", function () {
        password.type = showPassword.checked ? "text" : "password";
      });
    }

    [email, password].forEach(function (input) {
      if (!input) return;
      input.addEventListener("input", function () {
        SIS.ui.clearFieldError(input);
        if (alert && !lockTimer) loginAlert(alert, "", "info");
      });
    });

    function submitSignIn(providedEmail, providedPassword) {
      if (Date.now() < lockedUntil) return;

      var valid = SIS.ui.validateForm(form, {
        email: {
          required: true,
          email: true,
          requiredMessage: "Enter your email address.",
          emailMessage: "Enter a valid email address."
        },
        password: {
          required: true,
          requiredMessage: "Enter your password."
        }
      });

      if (!valid) {
        loginAlert(alert, "", "error");
        return;
      }

      loginAlert(alert, "", "info");
      var restore = SIS.ui.buttonLoading(button, "Signing in…");
      var emailValue = providedEmail !== undefined ? providedEmail : email.value;
      var passwordValue = providedPassword !== undefined ? providedPassword : password.value;

      window.setTimeout(function () {
        var db = SIS.store.get();
        var user = findUserByCredentials(db, emailValue, passwordValue);

        if (!user) {
          restore();
          failedAttempts += 1;
          if (failedAttempts >= 5) {
            startLockout(button, alert);
          } else {
            loginAlert(
              alert,
              "Email or password is incorrect. Check your details and try again.",
              "error"
            );
          }
          if (password) {
            password.value = "";
            password.focus();
          }
          return;
        }

        if (!user.isActive) {
          restore();
          loginAlert(
            alert,
            "This account is inactive. Contact the Registrar's Office to restore access.",
            "error"
          );
          return;
        }

        restore();
        signIn(user);
      }, 520);
    }

    form.addEventListener("submit", function (event) {
      event.preventDefault();
      submitSignIn();
    });

    demoButtons.forEach(function (demoButton) {
      demoButton.addEventListener("click", function () {
        var role = demoButton.getAttribute("data-demo");
        var user = demoUserForRole(role);
        if (!user) {
          loginAlert(alert, "The demo account for this role is not available.", "error");
          return;
        }
        email.value = user.email;
        password.value = user.password;
        if (showPassword) showPassword.checked = false;
        if (password) password.type = "password";
        submitSignIn(user.email, user.password);
      });
    });

    if (!email.value) email.focus();

    var resetButton = document.querySelector("[data-reset-demo]");
    if (resetButton) {
      resetButton.addEventListener("click", function () {
        SIS.ui
          .confirm({
            title: "Reset the demo data?",
            message:
              "All changes made in this browser will be discarded and the original sample records and accounts will be restored.",
            confirmLabel: "Reset demo data",
            tone: "danger"
          })
          .then(function (confirmed) {
            if (!confirmed) return;
            SIS.store.reset();
            SIS.session.clear();
            window.location.href = "index.html?reason=reset";
          });
      });
    }
  }

  function initChangePassword(context) {
    var form = document.getElementById("change-password-form");
    if (!form) return;
    var user = context.user;
    var current = document.getElementById("current-password");
    var next = document.getElementById("new-password");
    var confirm = document.getElementById("confirm-password");
    var show = document.getElementById("show-passwords");
    var alert = document.getElementById("password-alert");
    var button = document.getElementById("change-password-button");

    var fields = [current, next, confirm];
    if (show) {
      show.addEventListener("change", function () {
        fields.forEach(function (field) {
          if (field) field.type = show.checked ? "text" : "password";
        });
      });
    }

    fields.forEach(function (field) {
      if (!field) return;
      field.addEventListener("input", function () {
        SIS.ui.clearFieldError(field);
        loginAlert(alert, "", "info");
      });
    });

    form.addEventListener("submit", function (event) {
      event.preventDefault();

      var valid = SIS.ui.validateForm(form, {
        currentPassword: {
          required: true,
          requiredMessage: "Enter your current password."
        },
        newPassword: {
          required: true,
          requiredMessage: "Enter a new password.",
          validate: function (value) {
            if (value.length < 8) return "Use at least 8 characters.";
            if (!/[A-Z]/.test(value)) return "Include at least one uppercase letter.";
            if (!/[0-9]/.test(value)) return "Include at least one number.";
            if (value === current.value) return "Choose a password different from the current one.";
            return true;
          }
        },
        confirmPassword: {
          required: true,
          requiredMessage: "Re-enter the new password.",
          validate: function (value) {
            return value === next.value ? true : "The passwords do not match.";
          }
        }
      });

      if (!valid) return;

      if (current.value !== user.password) {
        SIS.ui.fieldError(current, "The current password is incorrect.");
        current.focus();
        return;
      }

      var restore = SIS.ui.buttonLoading(button, "Updating…");
      window.setTimeout(function () {
        user.password = next.value;
        SIS.store.save();
        loginAlert(
          alert,
          "Password updated. You will be signed out and asked to sign in again.",
          "success"
        );
        restore();
        window.setTimeout(function () {
          SIS.session.clear();
          window.location.replace(SIS.paths.login + "?reason=password");
        }, 1400);
      }, 500);
    });
  }

  SIS.auth = {
    initLogin: initLogin,
    initChangePassword: initChangePassword
  };

  SIS.pages["account:change-password"] = initChangePassword;
})();
