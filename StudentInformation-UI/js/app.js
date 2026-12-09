/* ==========================================================================
   Application core: storage, session, shared utilities, boot sequence
   ========================================================================== */

(function () {
  "use strict";

  var SIS = (window.SIS = window.SIS || {});

  var DB_KEY = "sis.prototype.database.v1";
  var SESSION_KEY = "sis.prototype.session.v1";
  var FLASH_KEY = "sis.prototype.flash.v1";
  var DB_VERSION = 1;

  var memoryDatabase = null;
  var memorySession = null;
  var memoryFlash = [];

  function clone(value) {
    return JSON.parse(JSON.stringify(value));
  }

  function readStorage(storageName, key) {
    try {
      var storage = window[storageName];
      return storage ? storage.getItem(key) : null;
    } catch (error) {
      return null;
    }
  }

  function writeStorage(storageName, key, value) {
    try {
      var storage = window[storageName];
      if (!storage) return false;
      storage.setItem(key, value);
      return true;
    } catch (error) {
      return false;
    }
  }

  function removeStorage(storageName, key) {
    try {
      var storage = window[storageName];
      if (storage) storage.removeItem(key);
    } catch (error) {
      /* Storage can be unavailable when a file is opened with a locked profile. */
    }
  }

  function seedDatabase() {
    return {
      version: DB_VERSION,
      school: clone(SIS.mock.school),
      terms: clone(SIS.mock.terms),
      programs: clone(SIS.mock.programs),
      subjects: clone(SIS.mock.subjects),
      instructors: clone(SIS.mock.instructors),
      students: clone(SIS.mock.students),
      users: clone(SIS.mock.users),
      sections: clone(SIS.mock.sections),
      enrollments: clone(SIS.mock.enrollments),
      grades: clone(SIS.mock.grades),
      attendance: {},
      createdAt: new Date().toISOString()
    };
  }

  function validDatabase(value) {
    return (
      value &&
      value.version === DB_VERSION &&
      Array.isArray(value.students) &&
      Array.isArray(value.sections) &&
      Array.isArray(value.enrollments) &&
      Array.isArray(value.users) &&
      Array.isArray(value.terms) &&
      value.grades &&
      typeof value.grades === "object"
    );
  }

  var store = {
    db: null,

    init: function () {
      var raw = readStorage("localStorage", DB_KEY);
      if (raw) {
        try {
          var parsed = JSON.parse(raw);
          if (validDatabase(parsed)) {
            this.db = parsed;
            return parsed;
          }
        } catch (error) {
          /* Fall through to a fresh copy of the sample data. */
        }
      }
      this.db = seedDatabase();
      this.save();
      return this.db;
    },

    save: function () {
      if (!this.db) return false;
      var serialized = JSON.stringify(this.db);
      var written = writeStorage("localStorage", DB_KEY, serialized);
      if (!written) memoryDatabase = this.db;
      return written;
    },

    reset: function () {
      removeStorage("localStorage", DB_KEY);
      memoryDatabase = null;
      this.db = seedDatabase();
      this.save();
      return this.db;
    },

    get: function () {
      if (!this.db) {
        this.init();
      }
      return this.db;
    }
  };

  var session = {
    set: function (userId) {
      var value = JSON.stringify({ userId: userId, signedInAt: new Date().toISOString() });
      if (!writeStorage("sessionStorage", SESSION_KEY, value)) {
        memorySession = { userId: userId };
      }
    },

    raw: function () {
      var raw = readStorage("sessionStorage", SESSION_KEY);
      if (raw) {
        try {
          return JSON.parse(raw);
        } catch (error) {
          return null;
        }
      }
      return memorySession;
    },

    clear: function () {
      removeStorage("sessionStorage", SESSION_KEY);
      memorySession = null;
    },

    user: function () {
      var stored = this.raw();
      if (!stored || !stored.userId) return null;
      var db = store.get();
      var user = db.users.find(function (item) {
        return item.id === stored.userId;
      });
      if (!user || !user.isActive) return null;
      return user;
    },

    profile: function (user) {
      if (!user) return null;
      var db = store.get();
      var profile = {
        user: user,
        role: user.role,
        displayName: user.displayName,
        email: user.email,
        position: user.position || roleLabel(user.role),
        roleLabel: roleLabel(user.role),
        initials: initials(user.displayName)
      };

      if (user.role === "student" && user.linkedId) {
        profile.student = db.students.find(function (student) {
          return student.id === user.linkedId;
        });
        if (profile.student) {
          profile.displayName = SIS.mock.helpers.fullName(profile.student);
          profile.initials = initials(profile.displayName);
        }
      }

      if (user.role === "instructor" && user.linkedId) {
        profile.instructor = db.instructors.find(function (instructor) {
          return instructor.id === user.linkedId;
        });
        if (profile.instructor) {
          profile.displayName = SIS.mock.helpers.instructorName(profile.instructor);
          profile.initials = initials(profile.displayName);
        }
      }

      return profile;
    }
  };

  var flash = {
    set: function (message, type) {
      var list = this.list();
      list.push({ message: message, type: type || "success" });
      if (list.length > 4) list = list.slice(-4);
      memoryFlash = list;
      writeStorage("sessionStorage", FLASH_KEY, JSON.stringify(list));
    },

    list: function () {
      var raw = readStorage("sessionStorage", FLASH_KEY);
      if (raw) {
        try {
          var parsed = JSON.parse(raw);
          return Array.isArray(parsed) ? parsed : [];
        } catch (error) {
          return [];
        }
      }
      return memoryFlash;
    },

    consume: function () {
      var list = this.list();
      removeStorage("sessionStorage", FLASH_KEY);
      memoryFlash = [];
      return list;
    }
  };

  function initials(name) {
    if (!name) return "?";
    var parts = String(name)
      .replace(/[^A-Za-z\s]/g, "")
      .trim()
      .split(/\s+/)
      .filter(Boolean);
    if (!parts.length) return "?";
    if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();
    return (parts[0].charAt(0) + parts[parts.length - 1].charAt(0)).toUpperCase();
  }

  function roleLabel(role) {
    var labels = {
      admin: "Administrator",
      instructor: "Instructor",
      student: "Student"
    };
    return labels[role] || "User";
  }

  function roleHome(role) {
    var homes = {
      admin: "pages/admin/dashboard.html",
      instructor: "pages/instructor/dashboard.html",
      student: "pages/student/dashboard.html"
    };
    return homes[role] || "index.html";
  }

  var util = {
    html: function (value) {
      if (value === null || value === undefined) return "";
      return String(value)
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#39;");
    },

    attr: function (value) {
      return util.html(value);
    },

    debounce: function (fn, delay) {
      var timer = null;
      return function () {
        var args = arguments;
        var context = this;
        window.clearTimeout(timer);
        timer = window.setTimeout(function () {
          fn.apply(context, args);
        }, delay || 180);
      };
    },

    sleep: function (ms) {
      return new Promise(function (resolve) {
        window.setTimeout(resolve, ms || 0);
      });
    },

    pad: function (value, length) {
      return String(value).padStart(length || 2, "0");
    },

    parseNumber: function (value) {
      if (value === "" || value === null || value === undefined) return null;
      var number = Number(value);
      return Number.isFinite(number) ? number : null;
    },

    clamp: function (value, min, max) {
      return Math.min(max, Math.max(min, value));
    },

    sum: function (values) {
      return values.reduce(function (total, value) {
        return total + (Number(value) || 0);
      }, 0);
    },

    unique: function (values) {
      return Array.from(new Set(values));
    },

    sortBy: function (rows, key, direction) {
      var factor = direction === "desc" ? -1 : 1;
      return rows.slice().sort(function (a, b) {
        var left = typeof key === "function" ? key(a) : a[key];
        var right = typeof key === "function" ? key(b) : b[key];
        if (left === null || left === undefined) left = "";
        if (right === null || right === undefined) right = "";
        if (typeof left === "number" && typeof right === "number") {
          return (left - right) * factor;
        }
        return String(left).localeCompare(String(right), undefined, { numeric: true }) * factor;
      });
    },

    query: function (name) {
      return new URLSearchParams(window.location.search).get(name);
    },

    setQuery: function (name, value) {
      var url = new URL(window.location.href);
      if (value === null || value === undefined || value === "") {
        url.searchParams.delete(name);
      } else {
        url.searchParams.set(name, value);
      }
      window.history.replaceState({}, "", url.toString());
    },

    options: function (items, selectedValue, valueKey, labelKey) {
      return items
        .map(function (item) {
          var value = valueKey ? item[valueKey] : item.value;
          var label = labelKey ? item[labelKey] : item.label;
          var selected = String(value) === String(selectedValue) ? " selected" : "";
          return '<option value="' + util.html(value) + '"' + selected + ">" + util.html(label) + "</option>";
        })
        .join("");
    },

    selected: function (value, expected) {
      return String(value) === String(expected) ? " selected" : "";
    },

    plural: function (count, singular, plural) {
      return count === 1 ? singular : plural || singular + "s";
    },

    downloadText: function (filename, text, mime) {
      var blob = new Blob([text], { type: mime || "text/plain;charset=utf-8" });
      var url = URL.createObjectURL(blob);
      var anchor = document.createElement("a");
      anchor.href = url;
      anchor.download = filename;
      anchor.rel = "noopener";
      document.body.appendChild(anchor);
      anchor.click();
      window.setTimeout(function () {
        anchor.remove();
        URL.revokeObjectURL(url);
      }, 10000);
    }
  };

  function requireRole(expectedRole) {
    var user = session.user();
    if (!user) {
      window.location.replace("../../index.html?reason=auth&role=" + encodeURIComponent(expectedRole));
      return null;
    }

    if (expectedRole !== "any" && user.role !== expectedRole) {
      flash.set("That page is not available for your account.", "error");
      window.location.replace("../../" + roleHome(user.role));
      return null;
    }

    return user;
  }

  function closeRowMenus(except) {
    document.querySelectorAll("details.row-menu[open]").forEach(function (menu) {
      if (menu !== except) menu.removeAttribute("open");
    });
  }

  function boot() {
    document.documentElement.classList.add("js");
    store.init();

    if (document.body.classList.contains("auth-body")) {
      var current = session.user();
      if (current && !util.query("reason")) {
        window.location.replace(roleHome(current.role));
        return;
      }
      if (SIS.auth && SIS.auth.initLogin) {
        SIS.auth.initLogin();
      }
      return;
    }

    var expectedRole = document.body.dataset.role || "any";
    var user = requireRole(expectedRole);
    if (!user) return;

    var profile = session.profile(user);
    if (SIS.navigation && SIS.navigation.init) {
      SIS.navigation.init(user, profile);
    }

    document.querySelectorAll("details.row-menu").forEach(function (menu) {
      menu.addEventListener("toggle", function () {
        if (menu.open) closeRowMenus(menu);
      });
    });

    document.addEventListener("click", function (event) {
      if (!event.target.closest("details.row-menu")) closeRowMenus();
    });

    document.addEventListener("keydown", function (event) {
      if (event.key === "Escape") closeRowMenus();
    });

    var pageKey = (expectedRole === "any" ? "account" : expectedRole) + ":" + (document.body.dataset.page || "dashboard");
    var initializer = SIS.pages && SIS.pages[pageKey];

    if (typeof initializer === "function") {
      Promise.resolve()
        .then(function () {
          return initializer({ user: user, profile: profile, db: store.get() });
        })
        .then(function () {
          document.body.dataset.pageReady = "true";
        })
        .catch(function (error) {
          if (window.console && console.error) console.error(error);
          if (SIS.ui && SIS.ui.toast) {
            SIS.ui.toast("The page could not finish loading. Refresh to try again.", "error");
          }
        });
    } else {
      document.body.dataset.pageReady = "true";
    }

    var messages = flash.consume();
    if (messages.length && SIS.ui && SIS.ui.toast) {
      messages.forEach(function (message) {
        SIS.ui.toast(message.message, message.type);
      });
    }

    var resetLink = document.querySelector("[data-reset-demo]");
    if (resetLink) {
      resetLink.addEventListener("click", function (event) {
        event.preventDefault();
        if (!SIS.ui || !SIS.ui.confirm) return;
        SIS.ui
          .confirm({
            title: "Reset the demo data?",
            message:
              "All changes made in this browser will be discarded and the original sample records will be restored.",
            confirmLabel: "Reset demo data"
          })
          .then(function (confirmed) {
            if (!confirmed) return;
            store.reset();
            session.clear();
            window.location.href = "../../index.html?reason=reset";
          });
      });
    }
  }

  SIS.app = {
    boot: boot,
    requireRole: requireRole
  };
  SIS.store = store;
  SIS.session = session;
  SIS.flash = flash;
  SIS.util = util;
  SIS.paths = {
    login: "../../index.html",
    roleHome: roleHome
  };
  SIS.roles = {
    labels: { admin: "Administrator", instructor: "Instructor", student: "Student" },
    label: roleLabel
  };
  SIS.icons = {};
  SIS.pages = SIS.pages || {};

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", boot);
  } else {
    boot();
  }
})();
