/* ==========================================================================
   Reusable UI components: icons, tables, dialogs, toasts, validation
   ========================================================================== */

(function () {
  "use strict";

  var SIS = (window.SIS = window.SIS || {});
  var util = SIS.util;

  var paths = {
    dashboard:
      '<rect x="3.5" y="3.5" width="7" height="7" rx="1.2"/><rect x="13.5" y="3.5" width="7" height="7" rx="1.2"/><rect x="3.5" y="13.5" width="7" height="7" rx="1.2"/><rect x="13.5" y="13.5" width="7" height="7" rx="1.2"/>',
    students:
      '<circle cx="9" cy="8" r="3.2"/><path d="M3.5 20c.5-3.3 2.7-5.2 5.5-5.2s5 1.9 5.5 5.2"/><path d="M15.2 5.3a3 3 0 0 1 0 5.5"/><path d="M17.3 14.8c2 .6 3.2 2.3 3.5 5.2"/>',
    records:
      '<path d="M6 3.5h8l4 4v13H6z"/><path d="M14 3.5v4h4"/><path d="M9 12h6M9 15.5h6M9 8.5h2.5"/>',
    programs:
      '<path d="M12 3.5 3.8 7.8 12 12l8.2-4.2z"/><path d="m4 12 8 4.2 8-4.2"/><path d="m4 16.2 8 4.3 8-4.3"/>',
    subjects:
      '<path d="M4 5.5c2.7-1.2 5.3-1.2 8 0v14c-2.7-1.2-5.3-1.2-8 0z"/><path d="M20 5.5c-2.7-1.2-5.3-1.2-8 0v14c2.7-1.2 5.3-1.2 8 0z"/>',
    instructors:
      '<circle cx="9.5" cy="8" r="3.2"/><path d="M3.5 20c.5-3.3 2.8-5.1 6-5.1 1 0 1.9.2 2.7.6"/><circle cx="17.5" cy="16.5" r="3.5"/><path d="m16 16.5 1.1 1.1 2.1-2.3"/>',
    terms:
      '<rect x="3.5" y="5" width="17" height="15.5" rx="1.5"/><path d="M7.5 3v4M16.5 3v4M3.5 9.5h17"/><path d="M8 13h2M14 13h2M8 17h2M14 17h2"/>',
    sections:
      '<rect x="3.5" y="4.5" width="17" height="15.5" rx="1.5"/><path d="M3.5 9.5h17M9.5 9.5v10.5M15.5 9.5v10.5"/>',
    enrollments:
      '<path d="M7 4.5h10a1.5 1.5 0 0 1 1.5 1.5v14H5.5V6A1.5 1.5 0 0 1 7 4.5z"/><path d="M9 4.5V3h6v1.5"/><path d="m9 13 2 2 4-4.5"/>',
    attendance:
      '<rect x="3.5" y="4.5" width="17" height="16" rx="1.5"/><path d="M7.5 3v3M16.5 3v3M3.5 9h17"/><path d="m8.2 14.2 1.6 1.6 3-3.4"/>',
    grades:
      '<path d="M6 3.5h9l3.5 3.5v13.5H6z"/><path d="M15 3.5V7h3.5"/><path d="M9 11.5h6M9 15h4"/><path d="M9 19.3h2.2"/>',
    accounts:
      '<circle cx="8.5" cy="12" r="3.2"/><path d="M11.7 12H20M17 12v3M14.5 12v2.2"/>',
    reports:
      '<path d="M6 3.5h8l4 4v13H6z"/><path d="M14 3.5v4h4"/><path d="M9 17v-3M12 17v-5M15 17v-2"/><path d="M8 20h8"/>',
    lock:
      '<rect x="5" y="10.5" width="14" height="10" rx="1.5"/><path d="M8.5 10.5V7.8a3.5 3.5 0 0 1 7 0v2.7"/><path d="M12 14.5v2.3"/>',
    signout:
      '<path d="M10 4.5H6a1.5 1.5 0 0 0-1.5 1.5v12A1.5 1.5 0 0 0 6 19.5h4"/><path d="M14.5 8.5 18 12l-3.5 3.5M9 12h9"/>',
    schedule:
      '<rect x="3.5" y="5" width="17" height="15.5" rx="1.5"/><path d="M7.5 3v4M16.5 3v4M3.5 9.5h17"/><path d="M8 13h3M13 13h3M8 17h3"/>',
    user:
      '<circle cx="12" cy="8" r="3.5"/><path d="M5 20c.6-3.6 3.2-5.5 7-5.5s6.4 1.9 7 5.5"/>',
    menu: '<path d="M4 7h16M4 12h16M4 17h16"/>',
    close: '<path d="m6 6 12 12M18 6 6 18"/>',
    chevron: '<path d="m7 9.5 5 5 5-5"/>',
    search: '<circle cx="10.5" cy="10.5" r="6"/><path d="m15 15 4 4"/>',
    plus: '<path d="M12 5v14M5 12h14"/>',
    check: '<path d="m5 12.5 4.5 4.5L19 7"/>',
    "check-circle": '<circle cx="12" cy="12" r="8.5"/><path d="m8.2 12.2 2.5 2.5 5.2-5.5"/>',
    "alert-circle": '<circle cx="12" cy="12" r="8.5"/><path d="M12 7.5v5.2M12 16.4h.01"/>',
    info: '<circle cx="12" cy="12" r="8.5"/><path d="M12 11v5M12 7.7h.01"/>',
    warning:
      '<path d="M12 4 21 20H3z"/><path d="M12 9v4.5M12 17h.01"/>',
    trash:
      '<path d="M4.5 6.5h15M9 3.5h6M6.5 6.5 7.5 21h9l1-14.5"/><path d="M10 10.5v6M14 10.5v6"/>',
    edit:
      '<path d="M4.5 19.5h4l10-10a2.1 2.1 0 0 0-3-3l-10 10z"/><path d="m13.5 7.5 3 3"/>',
    printer:
      '<path d="M7 8.5V3.5h10v5"/><rect x="4" y="8.5" width="16" height="8.5" rx="1.5"/><path d="M7 14h10v6.5H7z"/>',
    clock:
      '<circle cx="12" cy="12" r="8.5"/><path d="M12 7.5V12l3 2"/>',
    calendar:
      '<rect x="3.5" y="5" width="17" height="15.5" rx="1.5"/><path d="M7.5 3v4M16.5 3v4M3.5 9.5h17"/>',
    key:
      '<circle cx="8" cy="12" r="3.5"/><path d="M11.5 12H21M18 12v3M15 12v2.3"/>',
    "arrow-right": '<path d="M5 12h14M14 7l5 5-5 5"/>',
    refresh:
      '<path d="M20 8.5V4l-2.2 2.2A8.2 8.2 0 1 0 20.2 14"/><path d="M20 4h-4.5"/>',
    eye: '<path d="M2.8 12S6.2 5.8 12 5.8 21.2 12 21.2 12 17.8 18.2 12 18.2 2.8 12 2.8 12z"/><circle cx="12" cy="12" r="2.8"/>',
    "eye-off":
      '<path d="M4 4l16 16"/><path d="M9.8 6.3A10 10 0 0 1 12 6c5.8 0 9.2 6 9.2 6a15.5 15.5 0 0 1-3.5 3.9"/><path d="M6.3 8.3A15.6 15.6 0 0 0 2.8 12s3.4 6 9.2 6a9.7 9.7 0 0 0 3.5-.6"/><path d="M9.9 9.9a3 3 0 0 0 4.2 4.2"/>',
    filter: '<path d="M3.5 5.5h17l-6.5 7.2v5.8l-4 1.8v-7.6z"/>',
    print: '<path d="M7 8.5V3.5h10v5"/><rect x="4" y="8.5" width="16" height="8.5" rx="1.5"/><path d="M7 14h10v6.5H7z"/>',
    file:
      '<path d="M6 3.5h8l4 4v13H6z"/><path d="M14 3.5v4h4"/><path d="M9 12h6M9 15.5h6"/>',
    "user-check":
      '<circle cx="9.5" cy="8" r="3.2"/><path d="M3.5 20c.5-3.3 2.8-5.1 6-5.1 1 0 1.9.2 2.7.6"/><path d="m14.5 17 1.8 1.8 3.7-4"/>',
    grid: '<rect x="4" y="4" width="6.5" height="6.5" rx="1"/><rect x="13.5" y="4" width="6.5" height="6.5" rx="1"/><rect x="4" y="13.5" width="6.5" height="6.5" rx="1"/><rect x="13.5" y="13.5" width="6.5" height="6.5" rx="1"/>'
  };

  function icon(name, className) {
    var path = paths[name] || paths.info;
    return (
      '<svg class="' +
      (className || "") +
      '" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true" focusable="false">' +
      path +
      "</svg>"
    );
  }

  function ensureToastRegion() {
    var region = document.querySelector(".toast-region");
    if (!region) {
      region = document.createElement("div");
      region.className = "toast-region";
      region.setAttribute("aria-live", "polite");
      region.setAttribute("aria-atomic", "false");
      document.body.appendChild(region);
    }
    return region;
  }

  function toast(message, type, duration) {
    var tone = type || "success";
    var region = ensureToastRegion();
    while (region.children.length >= 4) {
      region.firstElementChild.remove();
    }

    var element = document.createElement("div");
    element.className = "toast toast--" + tone;
    element.setAttribute("role", tone === "error" ? "alert" : "status");
    element.innerHTML =
      icon(tone === "success" ? "check-circle" : tone === "error" ? "alert-circle" : "info") +
      '<div class="toast__content">' +
      util.html(message) +
      "</div>" +
      '<button type="button" class="toast__close" aria-label="Dismiss notification">' +
      icon("close") +
      "</button>";

    var timer = window.setTimeout(function () {
      dismiss();
    }, duration || 4600);

    function dismiss() {
      window.clearTimeout(timer);
      element.remove();
    }

    element.querySelector(".toast__close").addEventListener("click", dismiss);
    element.addEventListener("mouseenter", function () {
      window.clearTimeout(timer);
    });
    element.addEventListener("mouseleave", function () {
      timer = window.setTimeout(dismiss, 2200);
    });

    region.appendChild(element);
    return element;
  }

  function lockBody() {
    document.body.classList.add("has-open-dialog");
  }

  function unlockBody() {
    if (!document.querySelector("dialog[open]")) {
      document.body.classList.remove("has-open-dialog");
    }
  }

  var modalCounter = 0;

  function openModal(options) {
    var opts = options || {};
    var id = "modal-title-" + (++modalCounter);
    var dialog = document.createElement("dialog");
    dialog.className =
      "modal" + (opts.size === "wide" ? " modal--wide" : opts.size === "sm" ? " modal--sm" : "");
    dialog.setAttribute("aria-labelledby", id);
    if (opts.description) {
      dialog.setAttribute("aria-describedby", id + "-description");
    }

    dialog.innerHTML =
      '<div class="modal__header">' +
      "<div>" +
      '<h2 class="modal__title" id="' +
      id +
      '">' +
      util.html(opts.title || "") +
      "</h2>" +
      (opts.subtitle
        ? '<p class="modal__subtitle">' + util.html(opts.subtitle) + "</p>"
        : "") +
      "</div>" +
      '<button type="button" class="modal__close" aria-label="Close dialog" data-modal-close>' +
      icon("close") +
      "</button>" +
      "</div>" +
      '<div class="modal__body">' +
      (opts.body || "") +
      "</div>" +
      (opts.footer ? '<div class="modal__footer">' + opts.footer + "</div>" : "");

    if (opts.description) {
      var description = document.createElement("p");
      description.id = id + "-description";
      description.className = "sr-only";
      description.textContent = opts.description;
      dialog.querySelector(".modal__body").prepend(description);
    }

    document.body.appendChild(dialog);
    dialog.classList.add("modal-enter");

    dialog.addEventListener("close", function () {
      unlockBody();
      if (typeof opts.onClose === "function") opts.onClose(dialog);
      dialog.remove();
    });

    dialog.querySelectorAll("[data-modal-close]").forEach(function (button) {
      button.addEventListener("click", function () {
        closeModal(dialog);
      });
    });

    if (opts.closeOnBackdrop) {
      dialog.addEventListener("click", function (event) {
        if (event.target === dialog) closeModal(dialog);
      });
    }

    lockBody();
    dialog.showModal();

    if (typeof opts.onMount === "function") opts.onMount(dialog);

    if (!opts.initialFocus) {
      var firstField = dialog.querySelector(
        "input:not([type=hidden]):not([disabled]), select:not([disabled]), textarea:not([disabled])"
      );
      var preferred = dialog.querySelector("[data-autofocus]");
      if (preferred) preferred.focus();
      else if (firstField) firstField.focus();
    }

    return dialog;
  }

  function closeModal(dialog) {
    if (!dialog || !dialog.open) return;
    dialog.close();
  }

  function confirmDialog(options) {
    var opts = options || {};
    return new Promise(function (resolve) {
      var settled = false;
      var dialog = openModal({
        title: opts.title || "Confirm action",
        size: "sm",
        body:
          '<p class="confirm-text">' +
          (opts.message || "") +
          "</p>" +
          (opts.details ? '<div class="confirm-list">' + opts.details + "</div>" : ""),
        footer:
          '<button type="button" class="btn btn--secondary" data-cancel>' +
          util.html(opts.cancelLabel || "Cancel") +
          "</button>" +
          '<button type="button" class="btn ' +
          (opts.tone === "danger" ? "btn--danger" : "btn--primary") +
          '" data-confirm>' +
          util.html(opts.confirmLabel || "Continue") +
          "</button>",
        onMount: function (modal) {
          modal.querySelector("[data-cancel]").addEventListener("click", function () {
            finish(false);
            closeModal(modal);
          });
          modal.querySelector("[data-confirm]").addEventListener("click", function () {
            finish(true);
            closeModal(modal);
          });
          window.setTimeout(function () {
            var cancel = modal.querySelector("[data-cancel]");
            if (cancel) cancel.focus();
          }, 20);
        },
        onClose: function () {
          finish(false);
        }
      });

      function finish(value) {
        if (settled) return;
        settled = true;
        if (dialog && dialog.open) closeModal(dialog);
        resolve(value);
      }
    });
  }

  function buttonLoading(button, label) {
    if (!button) return function () {};
    var original = button.innerHTML;
    var wasDisabled = button.disabled;
    button.disabled = true;
    button.setAttribute("aria-busy", "true");
    button.innerHTML =
      '<span class="btn__spinner" aria-hidden="true"></span><span>' +
      util.html(label || "Saving…") +
      "</span>";
    return function () {
      button.disabled = wasDisabled;
      button.removeAttribute("aria-busy");
      button.innerHTML = original;
    };
  }

  function fieldError(input, message) {
    if (!input) return;
    var field = input.closest(".field") || input.parentElement;
    if (!field) return;
    var error = field.querySelector(".field__error");
    if (!error) {
      error = document.createElement("p");
      error.className = "field__error";
      error.id = (input.id || "field-" + Math.random().toString(36).slice(2, 8)) + "-error";
      field.appendChild(error);
    }
    if (error.id) {
      var describedBy = (input.getAttribute("aria-describedby") || "")
        .split(/\s+/)
        .filter(Boolean);
      if (describedBy.indexOf(error.id) === -1) describedBy.push(error.id);
      input.setAttribute("aria-describedby", describedBy.join(" "));
    }
    input.setAttribute("aria-invalid", "true");
    error.textContent = message;
  }

  function clearFieldError(input) {
    if (!input) return;
    var field = input.closest(".field") || input.parentElement;
    if (!field) return;
    var error = field.querySelector(".field__error");
    if (error) error.textContent = "";
    input.removeAttribute("aria-invalid");
    if (error && error.id) {
      var describedBy = (input.getAttribute("aria-describedby") || "")
        .split(/\s+/)
        .filter(function (id) {
          return id && id !== error.id;
        });
      if (describedBy.length) input.setAttribute("aria-describedby", describedBy.join(" "));
      else input.removeAttribute("aria-describedby");
    }
  }

  function clearErrors(form) {
    if (!form) return;
    form.querySelectorAll("[aria-invalid]").forEach(function (input) {
      input.removeAttribute("aria-invalid");
    });
    form.querySelectorAll(".field__error").forEach(function (error) {
      error.textContent = "";
    });
  }

  function focusFirstInvalid(form) {
    var invalid = form.querySelector("[aria-invalid='true']");
    if (invalid) {
      invalid.focus();
      if (typeof invalid.select === "function" && invalid.tagName === "INPUT") invalid.select();
    }
  }

  var EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

  function validateForm(form, rules) {
    clearErrors(form);
    var valid = true;
    Object.keys(rules).forEach(function (name) {
      var rule = rules[name];
      var fields = form.querySelectorAll('[name="' + name + '"]');
      if (!fields.length) return;
      var input = fields[0];
      var value = input.type === "checkbox" ? input.checked : input.value;
      var stringValue = typeof value === "string" ? value.trim() : value;
      var message = "";

      if (rule.required && (stringValue === "" || stringValue === null || stringValue === false)) {
        message = rule.requiredMessage || "This field is required.";
      } else if (rule.email && stringValue && !EMAIL_PATTERN.test(stringValue)) {
        message = rule.emailMessage || "Enter a valid email address.";
      } else if (
        (rule.number || rule.min !== undefined || rule.max !== undefined) &&
        stringValue !== "" &&
        stringValue !== false
      ) {
        var numeric = Number(stringValue);
        if (!Number.isFinite(numeric)) {
          message = rule.numberMessage || "Enter a valid number.";
        } else if (rule.min !== undefined && numeric < rule.min) {
          message = rule.minMessage || "Enter a value of at least " + rule.min + ".";
        } else if (rule.max !== undefined && numeric > rule.max) {
          message = rule.maxMessage || "Enter a value no greater than " + rule.max + ".";
        }
      }

      if (!message && typeof rule.validate === "function") {
        var custom = rule.validate(value, form);
        if (typeof custom === "string") message = custom;
        else if (custom === false) message = rule.message || "Check this field.";
      }

      if (message) {
        valid = false;
        fields.forEach(function (field) {
          if (field.type === "radio" || field.type === "checkbox") {
            var fieldWrap = field.closest(".field");
            if (fieldWrap) {
              var error = fieldWrap.querySelector(".field__error");
              if (!error) {
                error = document.createElement("p");
                error.className = "field__error";
                fieldWrap.appendChild(error);
              }
              error.textContent = message;
            }
          } else {
            fieldError(field, message);
          }
        });
      }
    });

    if (!valid) focusFirstInvalid(form);
    return valid;
  }

  function formValues(form) {
    var values = {};
    new FormData(form).forEach(function (value, key) {
      if (Object.prototype.hasOwnProperty.call(values, key)) {
        if (!Array.isArray(values[key])) values[key] = [values[key]];
        values[key].push(value);
      } else {
        values[key] = value;
      }
    });
    form.querySelectorAll('input[type="checkbox"]').forEach(function (input) {
      if (input.name) values[input.name] = input.checked;
    });
    return values;
  }

  function emptyState(options) {
    var opts = options || {};
    return (
      '<div class="empty-state' +
      (opts.compact ? " empty-state--compact" : "") +
      '">' +
      (opts.title ? "<h3>" + util.html(opts.title) + "</h3>" : "") +
      (opts.message ? "<p>" + util.html(opts.message) + "</p>" : "") +
      (opts.actionLabel
        ? '<button type="button" class="btn btn--secondary btn--sm" data-empty-action>' +
          util.html(opts.actionLabel) +
          "</button>"
        : "") +
      "</div>"
    );
  }

  function loadingState(message) {
    return (
      '<div class="table-wrap"><div class="table-loading__row">' +
      '<span class="spinner" aria-hidden="true"></span>' +
      "<span>" +
      util.html(message || "Loading records…") +
      "</span></div></div>"
    );
  }

  var statusTone = {
    Active: "success",
    Inactive: "neutral",
    Graduated: "info",
    Dropped: "warning",
    Voided: "danger",
    Enrolled: "success",
    "Not enrolled": "warning",
    Pending: "warning",
    Draft: "warning",
    Submitted: "success",
    Passed: "success",
    Failed: "danger",
    Present: "success",
    Absent: "danger",
    Late: "warning",
    Excused: "info",
    Full: "danger",
    Open: "success",
    Completed: "success",
    "For submission": "warning"
  };

  function statusTag(label, tone) {
    var resolved = tone || statusTone[label] || "neutral";
    return '<span class="status status--' + resolved + '">' + util.html(label) + "</span>";
  }

  function DataTable(container, options) {
    this.container = typeof container === "string" ? document.querySelector(container) : container;
    this.options = options || {};
    this.rows = [];
    this.page = 1;
    this.pageSize = this.options.pageSize || 10;
    this.sortKey = this.options.defaultSort ? this.options.defaultSort.key : null;
    this.sortDir = this.options.defaultSort ? this.options.defaultSort.dir || "asc" : "asc";
    this.renderToken = 0;

    if (!this.container) return;

    var self = this;
    this.container.addEventListener("click", function (event) {
      var sortButton = event.target.closest("[data-sort-key]");
      if (sortButton && self.container.contains(sortButton)) {
        var key = sortButton.getAttribute("data-sort-key");
        if (self.sortKey === key) {
          self.sortDir = self.sortDir === "asc" ? "desc" : "asc";
        } else {
          self.sortKey = key;
          self.sortDir = "asc";
        }
        self.page = 1;
        self.render();
        return;
      }

      var pageButton = event.target.closest("[data-page]");
      if (pageButton && self.container.contains(pageButton)) {
        var next = Number(pageButton.getAttribute("data-page"));
        if (Number.isFinite(next)) {
          self.page = next;
          self.render();
        }
        return;
      }

      var emptyButton = event.target.closest("[data-empty-action]");
      if (emptyButton && self.options.empty && typeof self.options.empty.action === "function") {
        self.options.empty.action();
      }
    });
  }

  DataTable.prototype.loading = function (message) {
    if (!this.container) return;
    this.container.innerHTML = loadingState(message);
  };

  DataTable.prototype.setRows = function (rows) {
    this.rows = rows || [];
    this.page = 1;
    this.render();
  };

  DataTable.prototype.refresh = function () {
    this.render();
  };

  DataTable.prototype.sortedRows = function () {
    if (!this.sortKey) return this.rows;
    var column = this.options.columns.find(function (item) {
      return String(item.key) === String(this.sortKey);
    }, this);
    if (!column) return this.rows;

    return util.sortBy(
      this.rows,
      function (row) {
        if (typeof column.sortValue === "function") return column.sortValue(row);
        if (typeof column.key === "function") return column.key(row);
        return row[column.key];
      },
      this.sortDir
    );
  };

  DataTable.prototype.render = function () {
    if (!this.container) return;
    var self = this;
    var token = ++this.renderToken;

    window.requestAnimationFrame(function () {
      if (token !== self.renderToken) return;
      self.renderNow();
    });
  };

  DataTable.prototype.renderNow = function () {
    var self = this;
    var rows = this.sortedRows();
    var total = rows.length;
    var pageCount = Math.max(1, Math.ceil(total / this.pageSize));
    if (this.page > pageCount) this.page = pageCount;
    var start = (this.page - 1) * this.pageSize;
    var pageRows = rows.slice(start, start + this.pageSize);

    if (!total) {
      var empty = this.options.empty || {};
      this.container.innerHTML =
        '<div class="table-wrap">' +
        emptyState({
          title: empty.title || "No records found",
          message: empty.message || "Try adjusting the filters or search terms.",
          actionLabel: empty.actionLabel,
          compact: true
        }) +
        "</div>";
      return;
    }

    var headers = this.options.columns
      .filter(function (column) {
        return column.hidden !== true;
      })
      .map(function (column) {
        var classes = [];
        if (column.align === "right") classes.push("is-numeric");
        if (column.align === "center") classes.push("is-center");
        var sortable = column.sortable !== false;
        var key = typeof column.key === "string" ? column.key : column.label;
        var ariaSort = "none";
        if (sortable && self.sortKey === key) {
          ariaSort = self.sortDir === "asc" ? "ascending" : "descending";
        }
        var content = sortable
          ? '<button type="button" class="sort-btn" data-sort-key="' +
            util.html(key) +
            '">' +
            util.html(column.label) +
            "</button>"
          : util.html(column.label);
        return (
          '<th scope="col" class="' +
          classes.join(" ") +
          '" aria-sort="' +
          ariaSort +
          '"' +
          (column.width ? ' style="width:' + util.html(column.width) + '"' : "") +
          ">" +
          content +
          "</th>"
        );
      })
      .join("");

    var body = pageRows
      .map(function (row, rowIndex) {
        var cells = self.options.columns
          .filter(function (column) {
            return column.hidden !== true;
          })
          .map(function (column) {
            var classes = [];
            if (column.align === "right") classes.push("is-numeric");
            if (column.align === "center") classes.push("is-center");
            if (column.className) classes.push(column.className);
            var content =
              typeof column.render === "function"
                ? column.render(row, rowIndex, self)
                : util.html(
                    typeof column.key === "function" ? column.key(row) : row[column.key]
                  );
            return (
              '<td class="' +
              classes.join(" ") +
              '" data-label="' +
              util.html(column.label) +
              '">' +
              content +
              "</td>"
            );
          })
          .join("");
        return "<tr>" + cells + "</tr>";
      })
      .join("");

    var pagination = "";
    if (total > this.pageSize) {
      var first = start + 1;
      var last = Math.min(start + this.pageSize, total);
      var itemLabel = this.options.itemLabel || "record";
      if (total !== 1 && !/s$/.test(itemLabel)) itemLabel += "s";
      if (total === 1) itemLabel = itemLabel.replace(/s$/, "");
      var pages = [];
      var from = Math.max(1, this.page - 2);
      var to = Math.min(pageCount, from + 4);
      from = Math.max(1, to - 4);

      for (var page = from; page <= to; page += 1) {
        pages.push(
          '<button type="button" class="page-btn' +
            (page === this.page ? " is-current" : "") +
            '" data-page="' +
            page +
            '"' +
            (page === this.page ? ' aria-current="page"' : "") +
            ' aria-label="Page ' +
            page +
            '">' +
            page +
            "</button>"
        );
      }

      pagination =
        '<div class="pagination">' +
        "<span>Showing " +
        first +
        "–" +
        last +
        " of " +
        total +
        " " +
        util.html(itemLabel) +
        "</span>" +
        '<div class="pagination__controls">' +
        '<button type="button" class="page-btn" data-page="' +
        (this.page - 1) +
        '" aria-label="Previous page"' +
        (this.page === 1 ? " disabled" : "") +
        ">Previous</button>" +
        pages.join("") +
        '<button type="button" class="page-btn" data-page="' +
        (this.page + 1) +
        '" aria-label="Next page"' +
        (this.page === pageCount ? " disabled" : "") +
        ">Next</button>" +
        "</div></div>";
    }

    this.container.innerHTML =
      '<div class="table-wrap">' +
      '<table class="data-table"' +
      (this.options.minWidth ? ' style="min-width:' + util.html(this.options.minWidth) + '"' : "") +
      ">" +
      '<caption class="sr-only">' +
      util.html(this.options.caption || this.options.title || "Records") +
      "</caption>" +
      "<thead><tr>" +
      headers +
      "</tr></thead>" +
      "<tbody>" +
      body +
      "</tbody>" +
      "</table></div>" +
      pagination;
  };

  function printPage() {
    window.print();
  }

  function simpleTable(options) {
    var opts = options || {};
    var columns = opts.columns || [];
    var rows = opts.rows || [];

    if (!rows.length) {
      return emptyState(
        Object.assign(
          {
            title: "No records found",
            message: "There is nothing to display here yet.",
            compact: true
          },
          opts.empty || {}
        )
      );
    }

    var head = columns
      .map(function (column) {
        var classes = [];
        if (column.align === "right") classes.push("is-numeric");
        if (column.align === "center") classes.push("is-center");
        return (
          '<th scope="col" class="' +
          classes.join(" ") +
          '">' +
          util.html(column.label) +
          "</th>"
        );
      })
      .join("");

    var body = rows
      .map(function (row) {
        var cells = columns
          .map(function (column) {
            var classes = [];
            if (column.align === "right") classes.push("is-numeric");
            if (column.align === "center") classes.push("is-center");
            if (column.className) classes.push(column.className);
            var content =
              typeof column.render === "function"
                ? column.render(row)
                : util.html(row[column.key]);
            return '<td class="' + classes.join(" ") + '">' + content + "</td>";
          })
          .join("");
        return "<tr>" + cells + "</tr>";
      })
      .join("");

    return (
      '<div class="table-wrap">' +
      '<table class="data-table"' +
      (opts.minWidth ? ' style="min-width:' + util.html(opts.minWidth) + '"' : "") +
      ">" +
      '<caption class="sr-only">' +
      util.html(opts.caption || "Records") +
      "</caption>" +
      "<thead><tr>" +
      head +
      "</tr></thead><tbody>" +
      body +
      "</tbody></table></div>"
    );
  }

  function headerCellWidth(value) {
    return value;
  }

  SIS.ui = {
    icon: icon,
    toast: toast,
    openModal: openModal,
    closeModal: closeModal,
    confirm: confirmDialog,
    buttonLoading: buttonLoading,
    fieldError: fieldError,
    clearFieldError: clearFieldError,
    clearErrors: clearErrors,
    validateForm: validateForm,
    focusFirstInvalid: focusFirstInvalid,
    formValues: formValues,
    emptyState: emptyState,
    loadingState: loadingState,
    statusTag: statusTag,
    statusTone: statusTone,
    DataTable: DataTable,
    simpleTable: simpleTable,
    printPage: printPage,
    headerCellWidth: headerCellWidth,
    emailPattern: EMAIL_PATTERN
  };
})();
