/* ==========================================================================
   Role-aware application shell: sidebar navigation, header, account menu
   ========================================================================== */

(function () {
  "use strict";

  var SIS = (window.SIS = window.SIS || {});
  var util = SIS.util;

  var navConfig = {
    admin: [
      {
        label: "Overview",
        items: [{ page: "dashboard", label: "Dashboard", icon: "dashboard" }]
      },
      {
        label: "Student management",
        items: [
          { page: "students", label: "Students", icon: "students" },
          { page: "academic-records", label: "Academic records", icon: "records" }
        ]
      },
      {
        label: "Academic setup",
        items: [
          { page: "programs", label: "Programs", icon: "programs" },
          { page: "subjects", label: "Subjects", icon: "subjects" },
          { page: "instructors", label: "Instructors", icon: "instructors" },
          { page: "terms", label: "Academic terms", icon: "terms" },
          { page: "sections", label: "Sections and schedules", icon: "sections" }
        ]
      },
      {
        label: "Academic operations",
        items: [
          {
            page: "enrollments",
            label: "Enrollments",
            icon: "enrollments",
            activeFor: ["enrollment-entry"]
          },
          { page: "attendance", label: "Attendance", icon: "attendance" },
          { page: "grades", label: "Grades", icon: "grades" }
        ]
      },
      {
        label: "Administration",
        items: [
          { page: "users", label: "User accounts", icon: "accounts" },
          { page: "reports", label: "Reports", icon: "reports" },
          {
            page: "change-password",
            label: "Change password",
            icon: "lock",
            href: "../account/change-password.html"
          },
          { action: "signout", label: "Sign out", icon: "signout" }
        ]
      }
    ],
    instructor: [
      {
        label: "Teaching",
        items: [
          { page: "dashboard", label: "Dashboard", icon: "dashboard" },
          { page: "sections", label: "My sections", icon: "sections" },
          { page: "schedules", label: "Class schedules", icon: "schedule" }
        ]
      },
      {
        label: "Class records",
        items: [
          { page: "attendance", label: "Attendance", icon: "attendance" },
          { page: "grades", label: "Grades", icon: "grades" }
        ]
      },
      {
        label: "Account",
        items: [
          {
            page: "change-password",
            label: "Change password",
            icon: "lock",
            href: "../account/change-password.html"
          },
          { action: "signout", label: "Sign out", icon: "signout" }
        ]
      }
    ],
    student: [
      {
        label: "My studies",
        items: [
          { page: "dashboard", label: "Dashboard", icon: "dashboard" },
          { page: "profile", label: "My profile", icon: "user" },
          { page: "enrollment", label: "My enrollment", icon: "enrollments" },
          { page: "schedule", label: "My schedule", icon: "schedule" },
          { page: "attendance", label: "My attendance", icon: "attendance" },
          { page: "grades", label: "My grades", icon: "grades" },
          { page: "records", label: "Academic records", icon: "records" }
        ]
      },
      {
        label: "Account",
        items: [
          {
            page: "change-password",
            label: "Change password",
            icon: "lock",
            href: "../account/change-password.html"
          },
          { action: "signout", label: "Sign out", icon: "signout" }
        ]
      }
    ]
  };

  function activeItem(config, page) {
    for (var i = 0; i < config.length; i += 1) {
      for (var j = 0; j < config[i].items.length; j += 1) {
        var item = config[i].items[j];
        if (item.page === page) return item;
        if (item.activeFor && item.activeFor.indexOf(page) !== -1) return item;
      }
    }
    return null;
  }

  function renderSidebar(user, profile) {
    var role = user.role;
    var config = navConfig[role] || [];
    var currentPage = document.body.dataset.page || "dashboard";
    var inAccount = /\/pages\/account\//.test(window.location.pathname.replace(/\\/g, "/"));
    var rolePrefix = inAccount ? "../" + role + "/" : "";
    var home = rolePrefix + "dashboard.html";

    var groups = config
      .map(function (group) {
        var items = group.items
          .map(function (item) {
            var icon = SIS.ui.icon(item.icon);
            if (item.action === "signout") {
              return (
                '<button type="button" class="nav-link nav-link--button" data-signout>' +
                icon +
                "<span>" +
                util.html(item.label) +
                "</span></button>"
              );
            }
            var isActive = item === activeItem(config, currentPage);
            var href = item.href || rolePrefix + item.page + ".html";
            return (
              '<a class="nav-link' +
              (isActive ? " is-active" : "") +
              '" href="' +
              util.html(href) +
              '"' +
              (isActive ? ' aria-current="page"' : "") +
              ">" +
              icon +
              "<span>" +
              util.html(item.label) +
              "</span></a>"
            );
          })
          .join("");

        return (
          '<div class="nav-group">' +
          '<p class="nav-group__label">' +
          util.html(group.label) +
          "</p>" +
          items +
          "</div>"
        );
      })
      .join("");

    var sidebar = document.getElementById("sidebar");
    if (!sidebar) return;

    sidebar.innerHTML =
      '<a class="sidebar__brand" href="' +
      home +
      '" aria-label="' +
      util.html(profile.displayName) +
      ' — go to dashboard">' +
      '<img src="../../assets/images/brand-mark.svg" alt="" width="34" height="34">' +
      '<span class="sidebar__brand-text">' +
      '<span class="sidebar__school">' +
      util.html(SIS.store.get().school.name) +
      "</span>" +
      '<span class="sidebar__system">Student Information System</span>' +
      "</span></a>" +
      '<nav class="sidebar__nav" aria-label="Main navigation">' +
      groups +
      "</nav>" +
      '<div class="sidebar__foot">' +
      '<div class="sidebar__note">' +
      "<strong>Sample data</strong>" +
      "This prototype uses fictional records and does not connect to SQL Server." +
      "</div></div>";
  }

  function renderHeader(user, profile) {
    var header = document.getElementById("app-header");
    if (!header) return;

    var db = SIS.store.get();
    var term = SIS.mock.helpers.activeTerm(db);
    var roleContext = {
      admin: "Registrar's Office",
      instructor: "Faculty Portal",
      student: "Student Portal"
    }[user.role];

    header.innerHTML =
      '<div class="topbar__left">' +
      '<button type="button" class="btn btn--secondary btn--sm menu-toggle" id="menu-toggle" aria-controls="sidebar" aria-expanded="false">' +
      SIS.ui.icon("menu") +
      "<span>Menu</span>" +
      "</button>" +
      '<div class="topbar__context">' +
      "<strong>" +
      util.html(roleContext) +
      "</strong>" +
      '<span class="dot" aria-hidden="true"></span>' +
      "<span>" +
      util.html(term ? term.semester + " · AY " + term.schoolYear : "No active term") +
      "</span>" +
      "</div>" +
      "</div>" +
      '<div class="topbar__right">' +
      '<div class="user-menu">' +
      '<button type="button" class="user-button" id="user-menu-button" aria-haspopup="true" aria-expanded="false" aria-controls="user-menu">' +
      '<span class="user-button__monogram" aria-hidden="true">' +
      util.html(profile.initials) +
      "</span>" +
      '<span class="user-button__text">' +
      '<span class="user-button__name">' +
      util.html(profile.displayName) +
      "</span>" +
      '<span class="user-button__role">' +
      util.html(profile.roleLabel) +
      "</span>" +
      "</span>" +
      SIS.ui.icon("chevron", "user-button__chevron") +
      "</button>" +
      '<div class="menu" id="user-menu" hidden>' +
      '<div class="menu__header">' +
      '<p class="menu__name">' +
      util.html(profile.displayName) +
      "</p>" +
      '<p class="menu__email">' +
      util.html(profile.email) +
      "</p>" +
      '<span class="menu__role">' +
      util.html(profile.roleLabel) +
      " · " +
      util.html(profile.position) +
      "</span>" +
      "</div>" +
      '<div class="menu__divider"></div>' +
      '<a class="menu__item" href="../account/change-password.html">' +
      SIS.ui.icon("lock") +
      "<span>Change password</span></a>" +
      '<button type="button" class="menu__item menu__item--danger" data-signout>' +
      SIS.ui.icon("signout") +
      "<span>Sign out</span></button>" +
      "</div>" +
      "</div>" +
      "</div>";

    wireHeader();
  }

  function closeUserMenu() {
    var button = document.getElementById("user-menu-button");
    var menu = document.getElementById("user-menu");
    if (!button || !menu) return;
    button.setAttribute("aria-expanded", "false");
    menu.hidden = true;
  }

  function openUserMenu() {
    var button = document.getElementById("user-menu-button");
    var menu = document.getElementById("user-menu");
    if (!button || !menu) return;
    button.setAttribute("aria-expanded", "true");
    menu.hidden = false;
    var first = menu.querySelector(".menu__item");
    if (first) first.focus();
  }

  function toggleUserMenu() {
    var button = document.getElementById("user-menu-button");
    if (!button) return;
    if (button.getAttribute("aria-expanded") === "true") closeUserMenu();
    else openUserMenu();
  }

  function wireHeader() {
    var menuButton = document.getElementById("user-menu-button");
    if (menuButton) {
      menuButton.addEventListener("click", function (event) {
        event.stopPropagation();
        toggleUserMenu();
      });
    }

    document.addEventListener("click", function (event) {
      if (!event.target.closest(".user-menu")) closeUserMenu();
    });

    document.addEventListener("keydown", function (event) {
      if (event.key === "Escape") {
        closeUserMenu();
        closeSidebar(false);
      }
    });
  }

  function openSidebar() {
    var sidebar = document.getElementById("sidebar");
    var toggle = document.getElementById("menu-toggle");
    var scrim = document.querySelector(".sidebar-scrim");
    if (!sidebar) return;
    sidebar.classList.add("is-open");
    document.body.classList.add("nav-open");
    if (toggle) toggle.setAttribute("aria-expanded", "true");
    if (scrim) scrim.hidden = false;
    var active = sidebar.querySelector(".nav-link.is-active");
    if (active) active.focus();
  }

  function closeSidebar(returnFocus) {
    var sidebar = document.getElementById("sidebar");
    var toggle = document.getElementById("menu-toggle");
    var scrim = document.querySelector(".sidebar-scrim");
    if (!sidebar) return;
    var wasOpen = sidebar.classList.contains("is-open");
    sidebar.classList.remove("is-open");
    document.body.classList.remove("nav-open");
    if (toggle) toggle.setAttribute("aria-expanded", "false");
    if (scrim) scrim.hidden = true;
    if (wasOpen && returnFocus && toggle) toggle.focus();
  }

  function wireMobileNav() {
    var toggle = document.getElementById("menu-toggle");
    var scrim = document.querySelector(".sidebar-scrim");
    var sidebar = document.getElementById("sidebar");
    if (toggle) {
      toggle.addEventListener("click", function () {
        if (sidebar && sidebar.classList.contains("is-open")) closeSidebar(true);
        else openSidebar();
      });
    }
    if (scrim) {
      scrim.addEventListener("click", function () {
        closeSidebar(true);
      });
    }
    if (sidebar) {
      sidebar.querySelectorAll("a.nav-link").forEach(function (link) {
        link.addEventListener("click", function () {
          closeSidebar(false);
        });
      });
    }
    window.addEventListener("resize", function () {
      if (window.innerWidth > 1024) closeSidebar(false);
    });
  }

  function signOut() {
    SIS.session.clear();
    window.location.replace("../../index.html?reason=signout");
  }

  function wireSignOut() {
    document.querySelectorAll("[data-signout]").forEach(function (button) {
      button.addEventListener("click", signOut);
    });
  }

  function init(user, profile) {
    renderSidebar(user, profile);
    renderHeader(user, profile);

    var scrim = document.createElement("button");
    scrim.type = "button";
    scrim.className = "sidebar-scrim";
    scrim.setAttribute("aria-label", "Close navigation");
    scrim.hidden = true;
    document.body.appendChild(scrim);

    wireMobileNav();
    wireSignOut();
  }

  SIS.navigation = {
    init: init,
    navConfig: navConfig,
    signOut: signOut
  };
})();
