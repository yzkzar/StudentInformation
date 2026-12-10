/* ==========================================================================
   Administrator pages: dashboard, students, reference data, records
   ========================================================================== */

(function () {
  "use strict";

  var SIS = (window.SIS = window.SIS || {});
  var util = SIS.util;
  var h = SIS.mock.helpers;
  var ui = SIS.ui;

  var admin = (SIS.admin = SIS.admin || {});

  /* ------------------------------------------------------------------------
     Shared admin helpers
     ------------------------------------------------------------------------ */

  function actionMenu(items) {
    return (
      '<details class="row-menu"><summary>Actions</summary><div class="row-menu__list">' +
      items
        .map(function (item) {
          if (item.href) {
            return (
              '<a class="row-menu__item' +
              (item.danger ? " row-menu__item--danger" : "") +
              '" href="' +
              util.html(item.href) +
              '">' +
              util.html(item.label) +
              "</a>"
            );
          }
          return (
            '<button type="button" class="row-menu__item' +
            (item.danger ? " row-menu__item--danger" : "") +
            '" data-action="' +
            util.html(item.action) +
            '" data-id="' +
            util.html(item.id) +
            '"' +
            (item.disabled ? ' disabled title="' + util.html(item.title || "") + '"' : "") +
            ">" +
            util.html(item.label) +
            "</button>"
          );
        })
        .join("") +
      "</div></details>"
    );
  }

  function wireActions(container, handler) {
    if (!container) return;
    container.addEventListener("click", function (event) {
      var button = event.target.closest("[data-action]");
      if (!button || !container.contains(button) || button.disabled) return;
      event.preventDefault();
      handler(button.getAttribute("data-action"), button.dataset, button);
    });
  }

  function openCredentials(options) {
    var opts = options || {};
    ui.openModal({
      title: opts.title || "Account credentials",
      size: "sm",
      body:
        '<div class="credential-box">' +
        "<div><strong>Email</strong><br><code>" +
        util.html(opts.email) +
        "</code></div>" +
        '<div style="margin-top:10px"><strong>Temporary password</strong><br><code>' +
        util.html(opts.password) +
        "</code></div>" +
        "</div>" +
        '<p class="help-text" style="margin-top:12px">' +
        util.html(
          opts.note ||
            "Share this temporary password once. The account holder should change it after signing in."
        ) +
        "</p>",
      footer:
        '<button type="button" class="btn btn--primary" data-modal-close>Done</button>'
    });
  }

  function enrollmentUnitsAll(db, enrollment) {
    if (!enrollment) return 0;
    return enrollment.details.reduce(function (total, detail) {
      var section = h.findSection(db, detail.sectionId);
      var subject = section ? h.findSubject(db, section.subjectId) : null;
      return total + (subject ? subject.units : 0);
    }, 0);
  }

  function studentAccount(db, studentId) {
    return db.users.find(function (user) {
      return user.role === "student" && user.linkedId === studentId;
    });
  }

  function generatePassword(prefix) {
    var number = Math.floor(1000 + Math.random() * 9000);
    return (prefix || "Temp") + "@" + number;
  }

  function ordinalYear(year) {
    var suffix = year === 1 ? "st" : year === 2 ? "nd" : year === 3 ? "rd" : "th";
    return year + suffix + " Year";
  }

  function programCode(db, programId) {
    var program = h.findProgram(db, programId);
    return program ? program.code : "—";
  }

  function programTitle(db, programId) {
    var program = h.findProgram(db, programId);
    return program ? program.name : "—";
  }

  function activeTerm(db) {
    return h.activeTerm(db);
  }

  admin.actionMenu = actionMenu;
  admin.wireActions = wireActions;
  admin.openCredentials = openCredentials;
  admin.enrollmentUnitsAll = enrollmentUnitsAll;
  admin.studentAccount = studentAccount;
  admin.generatePassword = generatePassword;
  admin.ordinalYear = ordinalYear;
  admin.programCode = programCode;
  admin.programTitle = programTitle;

  /* ------------------------------------------------------------------------
     Dashboard
     ------------------------------------------------------------------------ */

  function initDashboard() {
    var db = SIS.store.get();
    var term = activeTerm(db);
    if (!term) return;

    var activeStudents = db.students.filter(function (student) {
      return student.status === "Active";
    });
    var unenrolled = h.studentsWithoutEnrollment(db, term.id);
    var unassigned = h.unassignedSections(db, term.id);
    var pending = h.pendingGradeCount(db, term.id);

    var byProgram = db.programs
      .map(function (program) {
        var count = activeStudents.filter(function (student) {
          return student.programId === program.id;
        }).length;
        return { program: program, count: count };
      })
      .filter(function (row) {
        return row.count > 0;
      })
      .map(function (row) {
        return row.program.code + " " + row.count;
      })
      .join(" · ");

    var summary = document.getElementById("dashboard-summary");
    if (summary) {
      summary.innerHTML =
        '<div class="summary-rows">' +
        '<div class="summary-row"><div><span class="summary-row__label">Active students</span>' +
        '<span class="summary-row__meta">' +
        util.html(byProgram || "No active students") +
        "</span></div>" +
        '<span class="summary-row__value">' +
        activeStudents.length +
        '</span><a class="summary-row__link" href="students.html">View students</a></div>' +
        '<div class="summary-row"><div><span class="summary-row__label">Students without an enrollment this term</span>' +
        '<span class="summary-row__meta">Active student records with no enrolled subjects</span></div>' +
        '<span class="summary-row__value">' +
        unenrolled.length +
        '</span><a class="summary-row__link" href="enrollment-entry.html">Start enrollment</a></div>' +
        '<div class="summary-row"><div><span class="summary-row__label">Sections without an instructor</span>' +
        '<span class="summary-row__meta">Sections that still need an assignment</span></div>' +
        '<span class="summary-row__value">' +
        unassigned.length +
        '</span><a class="summary-row__link" href="sections.html?instructor=unassigned">Review sections</a></div>' +
        '<div class="summary-row"><div><span class="summary-row__label">Grade records awaiting encoding</span>' +
        '<span class="summary-row__meta">Draft or missing grade records in the active term</span></div>' +
        '<span class="summary-row__value">' +
        pending +
        '</span><a class="summary-row__link" href="grades.html">Open grades</a></div>' +
        "</div>";
    }

    var unenrolledContainer = document.getElementById("dashboard-unenrolled");
    if (unenrolledContainer) {
      var rows = unenrolled.slice(0, 5).map(function (student) {
        var records = h.recordsForStudent(db, student.id);
        return {
          student: student,
          lastTerm: records.length ? records[0].term : null
        };
      });
      unenrolledContainer.innerHTML = ui.simpleTable({
        rows: rows,
        minWidth: "560px",
        empty: {
          title: "All active students are enrolled",
          message: "There are no students waiting for an enrollment this term."
        },
        columns: [
          {
            label: "Student",
            render: function (row) {
              return (
                '<span class="cell-primary">' +
                util.html(h.fullName(row.student)) +
                '</span><span class="cell-secondary">' +
                util.html(row.student.studentNo) +
                "</span>"
              );
            }
          },
          {
            label: "Program / year",
            render: function (row) {
              return (
                util.html(programCode(db, row.student.programId)) +
                '<span class="cell-secondary">' +
                util.html(ordinalYear(row.student.yearLevel)) +
                "</span>"
              );
            }
          },
          {
            label: "Last record",
            render: function (row) {
              return row.lastTerm
                ? util.html(h.termShort(row.lastTerm))
                : '<span class="text-muted">No prior term</span>';
            }
          },
          {
            label: "Action",
            render: function (row) {
              return (
                '<a class="link-btn" href="enrollment-entry.html?student=' +
                encodeURIComponent(row.student.id) +
                '">Start enrollment</a>'
              );
            }
          }
        ]
      });
    }

    var unassignedContainer = document.getElementById("dashboard-unassigned");
    if (unassignedContainer) {
      unassignedContainer.innerHTML = ui.simpleTable({
        rows: unassigned,
        minWidth: "420px",
        empty: {
          title: "All sections have instructors",
          message: "Every section in the active term has an assigned instructor."
        },
        columns: [
          {
            label: "Section",
            render: function (section) {
              var subject = h.findSubject(db, section.subjectId);
              return (
                '<span class="cell-primary">' +
                util.html(subject ? subject.code : "—") +
                "</span>" +
                '<span class="cell-secondary">' +
                util.html(section.code) +
                " · " +
                util.html(section.room) +
                "</span>"
              );
            }
          },
          {
            label: "Schedule",
            render: function (section) {
              return util.html(h.scheduleText(section));
            }
          },
          {
            label: "Action",
            render: function (section) {
              return (
                '<a class="link-btn" href="sections.html?section=' +
                encodeURIComponent(section.id) +
                '">Assign instructor</a>'
              );
            }
          }
        ]
      });
    }

    var pendingContainer = document.getElementById("dashboard-pending");
    if (pendingContainer) {
      var pendingSections = db.sections
        .filter(function (section) {
          return section.termId === term.id;
        })
        .map(function (section) {
          var roster = h.sectionRoster(db, section.id);
          var open = roster.filter(function (entry) {
            return !entry.grade || entry.grade.status !== "submitted";
          }).length;
          return { section: section, total: roster.length, pending: open };
        })
        .filter(function (row) {
          return row.pending > 0;
        })
        .sort(function (a, b) {
          return b.pending - a.pending;
        })
        .slice(0, 6);

      pendingContainer.innerHTML = ui.simpleTable({
        rows: pendingSections,
        minWidth: "420px",
        empty: {
          title: "No grades are pending",
          message: "Every grade record in the active term has been submitted."
        },
        columns: [
          {
            label: "Section",
            render: function (row) {
              var subject = h.findSubject(db, row.section.subjectId);
              return (
                '<span class="cell-primary">' +
                util.html(row.section.code) +
                "</span>" +
                '<span class="cell-secondary">' +
                util.html(subject ? subject.title : "—") +
                "</span>"
              );
            }
          },
          {
            label: "Pending",
            render: function (row) {
              return (
                '<span class="status status--warning">' +
                row.pending +
                " of " +
                row.total +
                "</span>"
              );
            }
          },
          {
            label: "Action",
            render: function (row) {
              return (
                '<a class="link-btn" href="grades.html?section=' +
                encodeURIComponent(row.section.id) +
                '">Encode grades</a>'
              );
            }
          }
        ]
      });
    }

    var recentContainer = document.getElementById("dashboard-recent");
    if (recentContainer) {
      var recent = db.enrollments
        .filter(function (enrollment) {
          return enrollment.termId === term.id;
        })
        .sort(function (a, b) {
          return b.enrollmentNo.localeCompare(a.enrollmentNo);
        })
        .slice(0, 5)
        .map(function (enrollment) {
          return {
            enrollment: enrollment,
            student: h.findStudent(db, enrollment.studentId)
          };
        })
        .filter(function (row) {
          return row.student;
        });

      recentContainer.innerHTML = ui.simpleTable({
        rows: recent,
        minWidth: "400px",
        empty: { title: "No enrollments yet", message: "New enrollments will appear here." },
        columns: [
          {
            label: "Student",
            render: function (row) {
              return (
                '<span class="cell-primary">' +
                util.html(h.fullName(row.student)) +
                '</span><span class="cell-secondary">' +
                util.html(row.student.studentNo + " · " + h.formatDate(row.enrollment.enrolledOn)) +
                "</span>"
              );
            }
          },
          {
            label: "Units",
            align: "right",
            render: function (row) {
              return enrollmentUnitsAll(db, row.enrollment);
            }
          },
          {
            label: "Status",
            render: function (row) {
              return ui.statusTag(row.enrollment.status);
            }
          },
          {
            label: "",
            render: function (row) {
              return (
                '<a class="link-btn" href="enrollments.html?enrollment=' +
                encodeURIComponent(row.enrollment.id) +
                '">View</a>'
              );
            }
          }
        ]
      });
    }
  }

  /* ------------------------------------------------------------------------
     Students
     ------------------------------------------------------------------------ */

  function initStudents() {
    var db = SIS.store.get();
    var term = activeTerm(db);
    var search = document.getElementById("student-search");
    var programFilter = document.getElementById("student-program");
    var yearFilter = document.getElementById("student-year");
    var statusFilter = document.getElementById("student-status");
    var resetButton = document.getElementById("student-reset");
    var addButton = document.getElementById("add-student");
    var tableContainer = document.getElementById("students-table");

    programFilter.innerHTML =
      '<option value="">All programs</option>' +
      db.programs
        .map(function (program) {
          return '<option value="' + util.html(program.id) + '">' + util.html(program.code) + "</option>";
        })
        .join("");

    yearFilter.innerHTML =
      '<option value="">All year levels</option>' +
      [1, 2, 3, 4]
        .map(function (year) {
          return '<option value="' + year + '">' + ordinalYear(year) + "</option>";
        })
        .join("");

    statusFilter.innerHTML =
      '<option value="">All student statuses</option>' +
      ["Active", "Inactive", "Graduated", "Dropped"]
        .map(function (status) {
          return '<option value="' + status + '">' + status + "</option>";
        })
        .join("");

    var table = new ui.DataTable(tableContainer, {
      pageSize: 10,
      itemLabel: "students",
      defaultSort: { key: "studentNo", dir: "asc" },
      caption: "Student records",
      minWidth: "900px",
      empty: {
        title: "No students match these filters",
        message: "Try a different search term or clear the filters.",
        actionLabel: "Clear filters",
        action: clearFilters
      },
      columns: [
        {
          key: "studentNo",
          label: "Student number",
          sortable: true,
          render: function (row) {
            return '<span class="code">' + util.html(row.studentNo) + "</span>";
          }
        },
        {
          key: "lastName",
          label: "Full name",
          sortable: true,
          sortValue: function (row) {
            return h.fullName(row);
          },
          render: function (row) {
            return (
              '<span class="cell-primary">' +
              util.html(h.fullName(row)) +
              '</span><span class="cell-secondary">' +
              util.html(row.email) +
              "</span>"
            );
          }
        },
        {
          key: "programId",
          label: "Program",
          sortable: true,
          sortValue: function (row) {
            return programCode(db, row.programId);
          },
          render: function (row) {
            return (
              util.html(programCode(db, row.programId)) +
              '<span class="cell-secondary">' +
              util.html(programTitle(db, row.programId)) +
              "</span>"
            );
          }
        },
        {
          key: "yearLevel",
          label: "Year level",
          sortable: true,
          render: function (row) {
            return ordinalYear(row.yearLevel);
          }
        },
        {
          key: "enrollmentStatus",
          label: "Enrollment status",
          sortable: true,
          sortValue: function (row) {
            return h.enrollmentStatus(db, row.id, term.id);
          },
          render: function (row) {
            var status = h.enrollmentStatus(db, row.id, term.id);
            return ui.statusTag(status, status === "Enrolled" ? "success" : "warning");
          }
        },
        {
          key: "status",
          label: "Student status",
          sortable: true,
          render: function (row) {
            return ui.statusTag(row.status);
          }
        },
        {
          key: "actions",
          label: "Actions",
          sortable: false,
          className: "is-actions",
          render: function (row) {
            var account = studentAccount(db, row.id);
            var items = [
              { label: "View academic record", href: "academic-records.html?student=" + encodeURIComponent(row.id) },
              { label: "Edit student", action: "edit", id: row.id }
            ];
            if (!account) {
              items.push({ label: "Create student account", action: "account", id: row.id });
            }
            if (row.status === "Active") {
              items.push({ label: "Deactivate student", action: "deactivate", id: row.id, danger: true });
            } else {
              items.push({ label: "Mark as active", action: "activate", id: row.id });
            }
            return actionMenu(items);
          }
        }
      ]
    });

    function filteredRows() {
      var query = search.value.trim().toLowerCase();
      var program = programFilter.value;
      var year = yearFilter.value;
      var status = statusFilter.value;

      return db.students.filter(function (student) {
        if (query) {
          var haystack =
            (student.studentNo + " " + h.fullName(student) + " " + student.email).toLowerCase();
          if (haystack.indexOf(query) === -1) return false;
        }
        if (program && student.programId !== program) return false;
        if (year && String(student.yearLevel) !== year) return false;
        if (status && student.status !== status) return false;
        return true;
      });
    }

    function refresh() {
      table.setRows(filteredRows());
    }

    function clearFilters() {
      search.value = "";
      programFilter.value = "";
      yearFilter.value = "";
      statusFilter.value = "";
      refresh();
      search.focus();
    }

    [programFilter, yearFilter, statusFilter].forEach(function (filter) {
      filter.addEventListener("change", refresh);
    });
    search.addEventListener("input", util.debounce(refresh, 160));
    if (resetButton) resetButton.addEventListener("click", clearFilters);

    wireActions(tableContainer, function (action, data) {
      var student = db.students.find(function (item) {
        return item.id === data.id;
      });
      if (!student) return;

      if (action === "edit") {
        openStudentForm(db, student, refresh);
      } else if (action === "account") {
        createStudentAccount(db, student, refresh);
      } else if (action === "deactivate") {
        ui.confirm({
          title: "Deactivate student?",
          message:
            "Deactivate " +
            util.html(h.fullName(student)) +
            "? The record and academic history remain, but the student will no longer be counted as active.",
          details:
            h.enrollmentStatus(db, student.id, term.id) === "Enrolled"
              ? "This student currently has an active enrollment. Deactivating the student does not drop that enrollment."
              : "",
          confirmLabel: "Deactivate student",
          tone: "danger"
        }).then(function (confirmed) {
          if (!confirmed) return;
          student.status = "Inactive";
          SIS.store.save();
          refresh();
          ui.toast("Student marked inactive.");
        });
      } else if (action === "activate") {
        ui.confirm({
          title: "Mark student as active?",
          message:
            "Set " + util.html(h.fullName(student)) + " back to Active status?",
          confirmLabel: "Mark active"
        }).then(function (confirmed) {
          if (!confirmed) return;
          student.status = "Active";
          SIS.store.save();
          refresh();
          ui.toast("Student marked active.");
        });
      }
    });

    if (addButton) {
      addButton.addEventListener("click", function () {
        openStudentForm(db, null, refresh);
      });
    }

    table.loading();
    window.setTimeout(refresh, 140);
    if (util.query("new") === "1") {
      util.setQuery("new", null);
      window.setTimeout(function () {
        openStudentForm(db, null, refresh);
      }, 220);
    }
  }

  function openStudentForm(db, student, onSaved) {
    var isEdit = Boolean(student);
    var account = student ? studentAccount(db, student.id) : null;
    var title = isEdit ? "Edit student" : "Add student";
    var subtitle = isEdit
      ? "Update the student's personal and academic information."
      : "Create a new student record. Account creation is optional.";

    var formHtml =
      '<form id="student-form" novalidate>' +
      '<div class="form-grid">' +
      '<div class="field"><label for="student-no">Student number</label>' +
      '<input class="input" id="student-no" name="studentNo" value="' +
      util.html(isEdit ? student.studentNo : h.nextStudentNumber(db)) +
      '" required></div>' +
      '<div class="field"><label for="student-status-field">Student status</label>' +
      '<select class="select" id="student-status-field" name="status">' +
      ["Active", "Inactive", "Graduated", "Dropped"]
        .map(function (status) {
          return (
            '<option value="' + status + '"' + util.selected(isEdit ? student.status : "Active", status) + ">" + status + "</option>"
          );
        })
        .join("") +
      "</select></div>" +
      '<div class="field"><label for="student-first">First name</label>' +
      '<input class="input" id="student-first" name="firstName" value="' +
      util.html(isEdit ? student.firstName : "") +
      '" required autocomplete="given-name"></div>' +
      '<div class="field"><label for="student-middle">Middle name <span class="optional">(optional)</span></label>' +
      '<input class="input" id="student-middle" name="middleName" value="' +
      util.html(isEdit ? student.middleName : "") +
      '" autocomplete="additional-name"></div>' +
      '<div class="field"><label for="student-last">Last name</label>' +
      '<input class="input" id="student-last" name="lastName" value="' +
      util.html(isEdit ? student.lastName : "") +
      '" required autocomplete="family-name"></div>' +
      '<div class="field"><label for="student-birth">Birth date</label>' +
      '<input class="input" id="student-birth" name="birthDate" type="date" max="' +
      h.DEMO_TODAY +
      '" value="' +
      util.html(isEdit ? student.birthDate : "") +
      '" required></div>' +
      '<div class="field"><label for="student-gender">Gender</label>' +
      '<select class="select" id="student-gender" name="gender">' +
      ["Female", "Male"]
        .map(function (gender) {
          return (
            '<option value="' + gender + '"' + util.selected(isEdit ? student.gender : "", gender) + ">" + gender + "</option>"
          );
        })
        .join("") +
      "</select></div>" +
      '<div class="field"><label for="student-contact">Contact number <span class="optional">(optional)</span></label>' +
      '<input class="input" id="student-contact" name="contactNo" value="' +
      util.html(isEdit ? student.contactNo : "") +
      '" placeholder="09xx xxx xxxx"></div>' +
      '<div class="field field--full"><label for="student-address">Address <span class="optional">(optional)</span></label>' +
      '<textarea class="textarea" id="student-address" name="address" rows="2">' +
      util.html(isEdit ? student.address : "") +
      "</textarea></div>" +
      '<div class="field field--full"><label for="student-email">Email address</label>' +
      '<input class="input" id="student-email" name="email" type="email" value="' +
      util.html(isEdit ? student.email : "") +
      '" required autocomplete="email"></div>' +
      '<div class="field"><label for="student-program">Program</label>' +
      '<select class="select" id="student-program" name="programId" required>' +
      db.programs
        .map(function (program) {
          return (
            '<option value="' + util.html(program.id) + '"' +
            util.selected(isEdit ? student.programId : "", program.id) +
            ">" +
            util.html(program.code + " — " + program.name) +
            "</option>"
          );
        })
        .join("") +
      "</select></div>" +
      '<div class="field"><label for="student-year">Year level</label>' +
      '<select class="select" id="student-year" name="yearLevel">' +
      [1, 2, 3, 4]
        .map(function (year) {
          return (
            '<option value="' + year + '"' + util.selected(isEdit ? student.yearLevel : 1, year) + ">" + ordinalYear(year) + "</option>"
          );
        })
        .join("") +
      "</select></div>" +
      (account
        ? '<div class="field field--full"><p class="inline-note">A student account is already linked to ' +
          util.html(account.email) +
          ". Manage it from User accounts.</p></div>"
        : '<div class="field field--full"><label class="check"><input type="checkbox" name="createAccount"> Create a student account after saving</label>' +
          '<p class="field__hint">A temporary password will be generated and shown once. Accounts use the student email address.</p></div>') +
      "</div></form>";

    ui.openModal({
      title: title,
      subtitle: subtitle,
      size: "wide",
      body: formHtml,
      footer:
        '<button type="button" class="btn btn--secondary" data-modal-close>Cancel</button>' +
        '<button type="submit" class="btn btn--primary" form="student-form" id="student-save">' +
        (isEdit ? "Save changes" : "Add student") +
        "</button>",
      onMount: function (dialog) {
        var form = dialog.querySelector("#student-form");
        var saveButton = dialog.querySelector("#student-save");

        form.addEventListener("submit", function (event) {
          event.preventDefault();
          var values = ui.formValues(form);
          var duplicateNo = db.students.find(function (item) {
            return item.studentNo.toLowerCase() === values.studentNo.trim().toLowerCase() && item.id !== (isEdit ? student.id : "");
          });
          var duplicateEmail = db.students.find(function (item) {
            return item.email.toLowerCase() === values.email.trim().toLowerCase() && item.id !== (isEdit ? student.id : "");
          });
          var accountEmailTaken = values.createAccount
            ? db.users.find(function (user) {
                return user.email.toLowerCase() === values.email.trim().toLowerCase();
              })
            : null;

          var valid = ui.validateForm(form, {
            studentNo: {
              required: true,
              requiredMessage: "Enter the student number.",
              validate: function () {
                return duplicateNo ? "This student number is already in use." : true;
              }
            },
            firstName: { required: true, requiredMessage: "Enter the first name." },
            lastName: { required: true, requiredMessage: "Enter the last name." },
            birthDate: {
              required: true,
              requiredMessage: "Select the birth date.",
              validate: function (value) {
                return value <= h.DEMO_TODAY ? true : "Birth date cannot be in the future.";
              }
            },
            email: {
              required: true,
              email: true,
              requiredMessage: "Enter the student's email address.",
              validate: function () {
                if (duplicateEmail) return "This email address is already used by another student.";
                if (accountEmailTaken) return "A user account already uses this email address.";
                return true;
              }
            },
            programId: { required: true, requiredMessage: "Select a program." },
            yearLevel: { required: true },
            status: { required: true }
          });

          if (!valid) return;

          var restore = ui.buttonLoading(saveButton, isEdit ? "Saving…" : "Adding…");
          window.setTimeout(function () {
            var record = isEdit
              ? student
              : {
                  id: h.newId("STU"),
                  createdAt: h.DEMO_TODAY
                };

            record.studentNo = values.studentNo.trim();
            record.firstName = values.firstName.trim();
            record.middleName = values.middleName.trim();
            record.lastName = values.lastName.trim();
            record.birthDate = values.birthDate;
            record.gender = values.gender;
            record.address = values.address.trim();
            record.contactNo = values.contactNo.trim();
            record.email = values.email.trim();
            record.programId = values.programId;
            record.yearLevel = Number(values.yearLevel);
            record.status = values.status;

            if (!isEdit) db.students.push(record);

            var generatedPassword = null;
            if (values.createAccount) {
              generatedPassword = generatePassword("Student");
              db.users.push({
                id: h.newId("U-STU"),
                email: record.email,
                password: generatedPassword,
                role: "student",
                displayName: h.fullName(record),
                position: "Student",
                linkedId: record.id,
                isActive: true,
                createdAt: h.DEMO_TODAY,
                lastLogin: "—"
              });
            }

            SIS.store.save();
            ui.closeModal(dialog);
            if (typeof onSaved === "function") onSaved();
            ui.toast(isEdit ? "Student record updated." : "Student record added.");
            if (generatedPassword) {
              openCredentials({
                title: "Student account created",
                email: record.email,
                password: generatedPassword,
                note: "The account is active. The student can sign in with this temporary password and change it from the account menu."
              });
            }
            restore();
          }, 320);
        });
      }
    });
  }

  function createStudentAccount(db, student, onSaved) {
    var existing = studentAccount(db, student.id);
    if (existing) {
      ui.toast("This student already has a user account.", "info");
      return;
    }

    var emailTaken = db.users.some(function (user) {
      return user.email.toLowerCase() === student.email.toLowerCase();
    });
    if (emailTaken) {
      ui.toast("A user account already uses this student's email address.", "error");
      return;
    }

    ui.confirm({
      title: "Create student account?",
      message:
        "Create a user account for " +
        util.html(h.fullName(student)) +
        " using " +
        util.html(student.email) +
        "? A temporary password will be shown once.",
      confirmLabel: "Create account"
    }).then(function (confirmed) {
      if (!confirmed) return;
      var password = generatePassword("Student");
      db.users.push({
        id: h.newId("U-STU"),
        email: student.email,
        password: password,
        role: "student",
        displayName: h.fullName(student),
        position: "Student",
        linkedId: student.id,
        isActive: true,
        createdAt: h.DEMO_TODAY,
        lastLogin: "—"
      });
      SIS.store.save();
      if (typeof onSaved === "function") onSaved();
      ui.toast("Student account created.");
      openCredentials({
        title: "Student account created",
        email: student.email,
        password: password
      });
    });
  }

  /* ------------------------------------------------------------------------
     Academic records (admin)
     ------------------------------------------------------------------------ */

  function initAcademicRecords() {
    var db = SIS.store.get();
    var select = document.getElementById("record-student");
    var output = document.getElementById("record-output");
    var printButton = document.getElementById("print-record");
    if (!select || !output) return;

    var students = db.students.slice().sort(function (a, b) {
      return h.fullName(a).localeCompare(h.fullName(b));
    });
    select.innerHTML = students
      .map(function (student) {
        return (
          '<option value="' +
          util.html(student.id) +
          '">' +
          util.html(student.studentNo + " — " + h.fullName(student)) +
          "</option>"
        );
      })
      .join("");

    var requested = util.query("student");
    var initial = students.find(function (student) {
      return student.id === requested;
    });
    select.value = initial ? initial.id : "STU-0117";

    function render() {
      var studentId = select.value;
      util.setQuery("student", studentId);
      output.innerHTML = SIS.records.render(db, studentId);
      if (printButton) printButton.disabled = false;
    }

    select.addEventListener("change", render);
    if (printButton) {
      printButton.addEventListener("click", function () {
        ui.printPage();
      });
    }
    render();
  }

  /* ------------------------------------------------------------------------
     Programs
     ------------------------------------------------------------------------ */

  function initPrograms() {
    var db = SIS.store.get();
    var search = document.getElementById("program-search");
    var statusFilter = document.getElementById("program-status");
    var tableContainer = document.getElementById("programs-table");
    var addButton = document.getElementById("add-program");

    var table = new ui.DataTable(tableContainer, {
      pageSize: 10,
      itemLabel: "programs",
      defaultSort: { key: "code", dir: "asc" },
      caption: "Academic programs",
      minWidth: "760px",
      empty: {
        title: "No programs match these filters",
        message: "Adjust the search or status filter, or add a new program.",
        actionLabel: "Clear filters",
        action: function () {
          search.value = "";
          statusFilter.value = "";
          refresh();
        }
      },
      columns: [
        {
          key: "code",
          label: "Program code",
          render: function (row) {
            return '<span class="code">' + util.html(row.code) + "</span>";
          }
        },
        {
          key: "name",
          label: "Program name",
          render: function (row) {
            return (
              '<span class="cell-primary">' +
              util.html(row.name) +
              '</span><span class="cell-secondary">' +
              util.html(row.description) +
              "</span>"
            );
          }
        },
        {
          key: "students",
          label: "Students",
          align: "right",
          sortValue: function (row) {
            return db.students.filter(function (student) {
              return student.programId === row.id;
            }).length;
          },
          render: function (row) {
            return db.students.filter(function (student) {
              return student.programId === row.id;
            }).length;
          }
        },
        {
          key: "isActive",
          label: "Status",
          render: function (row) {
            return ui.statusTag(row.isActive ? "Active" : "Inactive");
          }
        },
        {
          key: "actions",
          label: "Actions",
          sortable: false,
          render: function (row) {
            return actionMenu([
              { label: "Edit program", action: "edit", id: row.id },
              {
                label: row.isActive ? "Deactivate program" : "Activate program",
                action: "toggle",
                id: row.id,
                danger: row.isActive
              }
            ]);
          }
        }
      ]
    });

    function filtered() {
      var query = search.value.trim().toLowerCase();
      var status = statusFilter.value;
      return db.programs.filter(function (program) {
        if (query) {
          var haystack = (program.code + " " + program.name + " " + program.description).toLowerCase();
          if (haystack.indexOf(query) === -1) return false;
        }
        if (status === "active" && !program.isActive) return false;
        if (status === "inactive" && program.isActive) return false;
        return true;
      });
    }

    function refresh() {
      table.setRows(filtered());
    }

    search.addEventListener("input", util.debounce(refresh, 160));
    statusFilter.addEventListener("change", refresh);
    if (addButton) addButton.addEventListener("click", function () { openProgramForm(db, null, refresh); });
    wireActions(tableContainer, function (action, data) {
      var program = db.programs.find(function (item) { return item.id === data.id; });
      if (!program) return;
      if (action === "edit") {
        openProgramForm(db, program, refresh);
        return;
      }
      var count = db.students.filter(function (student) { return student.programId === program.id; }).length;
      ui.confirm({
        title: program.isActive ? "Deactivate program?" : "Activate program?",
        message: program.isActive
          ? "Deactivate " + util.html(program.code) + "? Existing student records and sections remain, but the program should not be used for new records."
          : "Activate " + util.html(program.code) + " for new student records and sections?",
        details: count ? count + " " + util.plural(count, "student record") + " currently reference this program." : "",
        confirmLabel: program.isActive ? "Deactivate" : "Activate",
        tone: program.isActive ? "danger" : "primary"
      }).then(function (confirmed) {
        if (!confirmed) return;
        program.isActive = !program.isActive;
        SIS.store.save();
        refresh();
        ui.toast("Program " + (program.isActive ? "activated." : "deactivated."));
      });
    });

    refresh();
  }

  function openProgramForm(db, program, onSaved) {
    var isEdit = Boolean(program);
    ui.openModal({
      title: isEdit ? "Edit program" : "Add program",
      subtitle: "Program records are used by students, sections, and enrollment.",
      body:
        '<form id="program-form" novalidate><div class="form-grid">' +
        '<div class="field"><label for="program-code">Program code</label>' +
        '<input class="input" id="program-code" name="code" value="' +
        util.html(isEdit ? program.code : "") +
        '" placeholder="e.g. BSIT" required></div>' +
        '<div class="field"><label for="program-name">Program name</label>' +
        '<input class="input" id="program-name" name="name" value="' +
        util.html(isEdit ? program.name : "") +
        '" placeholder="Bachelor of Science in ..." required></div>' +
        '<div class="field field--full"><label for="program-description">Description</label>' +
        '<textarea class="textarea" id="program-description" name="description" rows="3">' +
        util.html(isEdit ? program.description : "") +
        "</textarea></div>" +
        '<div class="field field--full"><label class="check"><input type="checkbox" name="isActive"' +
        (isEdit ? (program.isActive ? " checked" : "") : " checked") +
        "> Program is active</label></div>" +
        "</div></form>",
      footer:
        '<button type="button" class="btn btn--secondary" data-modal-close>Cancel</button>' +
        '<button type="submit" class="btn btn--primary" form="program-form" id="program-save">' +
        (isEdit ? "Save changes" : "Add program") +
        "</button>",
      onMount: function (dialog) {
        var form = dialog.querySelector("#program-form");
        var saveButton = dialog.querySelector("#program-save");
        form.addEventListener("submit", function (event) {
          event.preventDefault();
          var values = ui.formValues(form);
          var duplicate = db.programs.find(function (item) {
            return item.code.toLowerCase() === values.code.trim().toLowerCase() && item.id !== (isEdit ? program.id : "");
          });
          var valid = ui.validateForm(form, {
            code: {
              required: true,
              requiredMessage: "Enter a program code.",
              validate: function (value) {
                if (!/^[A-Za-z0-9-]{2,12}$/.test(value.trim())) return "Use 2–12 letters, numbers, or hyphens.";
                return duplicate ? "This program code is already in use." : true;
              }
            },
            name: { required: true, requiredMessage: "Enter the program name." }
          });
          if (!valid) return;

          var restore = ui.buttonLoading(saveButton, "Saving…");
          window.setTimeout(function () {
            var record = isEdit ? program : { id: h.newId("P") };
            record.code = values.code.trim().toUpperCase();
            record.name = values.name.trim();
            record.description = values.description.trim();
            record.isActive = values.isActive;
            if (!isEdit) db.programs.push(record);
            SIS.store.save();
            restore();
            ui.closeModal(dialog);
            if (typeof onSaved === "function") onSaved();
            ui.toast(isEdit ? "Program updated." : "Program added.");
          }, 280);
        });
      }
    });
  }

  /* ------------------------------------------------------------------------
     Subjects
     ------------------------------------------------------------------------ */

  function initSubjects() {
    var db = SIS.store.get();
    var search = document.getElementById("subject-search");
    var statusFilter = document.getElementById("subject-status");
    var tableContainer = document.getElementById("subjects-table");
    var addButton = document.getElementById("add-subject");

    var table = new ui.DataTable(tableContainer, {
      pageSize: 10,
      itemLabel: "subjects",
      defaultSort: { key: "code", dir: "asc" },
      caption: "Subjects",
      minWidth: "780px",
      empty: {
        title: "No subjects match these filters",
        message: "Adjust the search or status filter, or add a new subject.",
        actionLabel: "Clear filters",
        action: function () {
          search.value = "";
          statusFilter.value = "";
          refresh();
        }
      },
      columns: [
        {
          key: "code",
          label: "Subject code",
          render: function (row) { return '<span class="code">' + util.html(row.code) + "</span>"; }
        },
        {
          key: "title",
          label: "Subject title",
          render: function (row) { return util.html(row.title); }
        },
        {
          key: "units",
          label: "Units",
          align: "right",
          render: function (row) { return row.units; }
        },
        {
          key: "prerequisite",
          label: "Prerequisite",
          sortable: true,
          sortValue: function (row) { return row.prerequisiteId || ""; },
          render: function (row) {
            var prereq = row.prerequisiteId ? h.findSubject(db, row.prerequisiteId) : null;
            return prereq
              ? '<span class="code">' + util.html(prereq.code) + "</span>"
              : '<span class="text-muted">None</span>';
          }
        },
        {
          key: "sections",
          label: "Active sections",
          align: "right",
          sortValue: function (row) {
            return db.sections.filter(function (section) {
              return section.subjectId === row.id && section.termId === activeTerm(db).id;
            }).length;
          },
          render: function (row) {
            return db.sections.filter(function (section) {
              return section.subjectId === row.id && section.termId === activeTerm(db).id;
            }).length;
          }
        },
        {
          key: "isActive",
          label: "Status",
          render: function (row) { return ui.statusTag(row.isActive ? "Active" : "Inactive"); }
        },
        {
          key: "actions",
          label: "Actions",
          sortable: false,
          render: function (row) {
            return actionMenu([
              { label: "Edit subject", action: "edit", id: row.id },
              {
                label: row.isActive ? "Deactivate subject" : "Activate subject",
                action: "toggle",
                id: row.id,
                danger: row.isActive
              }
            ]);
          }
        }
      ]
    });

    function filtered() {
      var query = search.value.trim().toLowerCase();
      var status = statusFilter.value;
      return db.subjects.filter(function (subject) {
        if (query) {
          var prereq = subject.prerequisiteId ? h.findSubject(db, subject.prerequisiteId) : null;
          var haystack = (subject.code + " " + subject.title + " " + (prereq ? prereq.code : "")).toLowerCase();
          if (haystack.indexOf(query) === -1) return false;
        }
        if (status === "active" && !subject.isActive) return false;
        if (status === "inactive" && subject.isActive) return false;
        return true;
      });
    }

    function refresh() { table.setRows(filtered()); }

    search.addEventListener("input", util.debounce(refresh, 160));
    statusFilter.addEventListener("change", refresh);
    if (addButton) addButton.addEventListener("click", function () { openSubjectForm(db, null, refresh); });
    wireActions(tableContainer, function (action, data) {
      var subject = db.subjects.find(function (item) { return item.id === data.id; });
      if (!subject) return;
      if (action === "edit") {
        openSubjectForm(db, subject, refresh);
        return;
      }
      ui.confirm({
        title: subject.isActive ? "Deactivate subject?" : "Activate subject?",
        message: subject.isActive
          ? "Deactivate " + util.html(subject.code) + "? Existing sections and grades remain, but the subject should not be used for new sections."
          : "Activate " + util.html(subject.code) + " for new sections and enrollments?",
        confirmLabel: subject.isActive ? "Deactivate" : "Activate",
        tone: subject.isActive ? "danger" : "primary"
      }).then(function (confirmed) {
        if (!confirmed) return;
        subject.isActive = !subject.isActive;
        SIS.store.save();
        refresh();
        ui.toast("Subject " + (subject.isActive ? "activated." : "deactivated."));
      });
    });

    refresh();
  }

  function prerequisiteCreatesCycle(db, subjectId, prerequisiteId) {
    var current = prerequisiteId;
    var guard = 0;
    while (current && guard < 30) {
      if (current === subjectId) return true;
      var subject = h.findSubject(db, current);
      current = subject ? subject.prerequisiteId : "";
      guard += 1;
    }
    return false;
  }

  function openSubjectForm(db, subject, onSaved) {
    var isEdit = Boolean(subject);
    var candidates = db.subjects.filter(function (item) {
      return !isEdit || item.id !== subject.id;
    });
    ui.openModal({
      title: isEdit ? "Edit subject" : "Add subject",
      subtitle: "Subjects hold the units and prerequisite rules used by enrollment.",
      body:
        '<form id="subject-form" novalidate><div class="form-grid">' +
        '<div class="field"><label for="subject-code">Subject code</label>' +
        '<input class="input" id="subject-code" name="code" value="' +
        util.html(isEdit ? subject.code : "") +
        '" placeholder="e.g. IT210" required></div>' +
        '<div class="field"><label for="subject-units">Units</label>' +
        '<input class="input" id="subject-units" name="units" type="number" min="1" max="6" step="1" value="' +
        util.html(isEdit ? subject.units : 3) +
        '" required></div>' +
        '<div class="field field--full"><label for="subject-title">Subject title</label>' +
        '<input class="input" id="subject-title" name="title" value="' +
        util.html(isEdit ? subject.title : "") +
        '" required></div>' +
        '<div class="field"><label for="subject-prerequisite">Prerequisite <span class="optional">(optional)</span></label>' +
        '<select class="select" id="subject-prerequisite" name="prerequisiteId">' +
        '<option value="">None</option>' +
        candidates
          .map(function (item) {
            return (
              '<option value="' + util.html(item.id) + '"' +
              util.selected(isEdit ? subject.prerequisiteId : "", item.id) +
              ">" +
              util.html(item.code + " — " + item.title) +
              "</option>"
            );
          })
          .join("") +
        "</select></div>" +
        '<div class="field"><label class="check" style="margin-top:24px"><input type="checkbox" name="isActive"' +
        (isEdit ? (subject.isActive ? " checked" : "") : " checked") +
        "> Subject is active</label></div>" +
        "</div></form>",
      footer:
        '<button type="button" class="btn btn--secondary" data-modal-close>Cancel</button>' +
        '<button type="submit" class="btn btn--primary" form="subject-form" id="subject-save">' +
        (isEdit ? "Save changes" : "Add subject") +
        "</button>",
      onMount: function (dialog) {
        var form = dialog.querySelector("#subject-form");
        var saveButton = dialog.querySelector("#subject-save");
        form.addEventListener("submit", function (event) {
          event.preventDefault();
          var values = ui.formValues(form);
          var duplicate = db.subjects.find(function (item) {
            return item.code.toLowerCase() === values.code.trim().toLowerCase() && item.id !== (isEdit ? subject.id : "");
          });
          var valid = ui.validateForm(form, {
            code: {
              required: true,
              requiredMessage: "Enter the subject code.",
              validate: function (value) {
                if (!/^[A-Za-z0-9-]{2,12}$/.test(value.trim())) return "Use 2–12 letters, numbers, or hyphens.";
                return duplicate ? "This subject code is already in use." : true;
              }
            },
            title: { required: true, requiredMessage: "Enter the subject title." },
            units: { required: true, number: true, min: 1, max: 6 },
            prerequisiteId: {
              validate: function (value) {
                if (value && isEdit && prerequisiteCreatesCycle(db, subject.id, value)) {
                  return "This prerequisite would create a cycle.";
                }
                return true;
              }
            }
          });
          if (!valid) return;

          var restore = ui.buttonLoading(saveButton, "Saving…");
          window.setTimeout(function () {
            var record = isEdit ? subject : { id: h.newId("SUB") };
            record.code = values.code.trim().toUpperCase();
            record.title = values.title.trim();
            record.units = Number(values.units);
            record.prerequisiteId = values.prerequisiteId;
            record.isActive = values.isActive;
            if (!isEdit) db.subjects.push(record);
            SIS.store.save();
            restore();
            ui.closeModal(dialog);
            if (typeof onSaved === "function") onSaved();
            ui.toast(isEdit ? "Subject updated." : "Subject added.");
          }, 280);
        });
      }
    });
  }

  /* ------------------------------------------------------------------------
     Instructors
     ------------------------------------------------------------------------ */

  function initInstructors() {
    var db = SIS.store.get();
    var term = activeTerm(db);
    var search = document.getElementById("instructor-search");
    var statusFilter = document.getElementById("instructor-status");
    var tableContainer = document.getElementById("instructors-table");
    var addButton = document.getElementById("add-instructor");

    var table = new ui.DataTable(tableContainer, {
      pageSize: 10,
      itemLabel: "instructors",
      defaultSort: { key: "lastName", dir: "asc" },
      caption: "Instructors",
      minWidth: "820px",
      empty: {
        title: "No instructors match these filters",
        message: "Adjust the search or status filter, or add a new instructor.",
        actionLabel: "Clear filters",
        action: function () {
          search.value = "";
          statusFilter.value = "";
          refresh();
        }
      },
      columns: [
        {
          key: "employeeNo",
          label: "Employee number",
          render: function (row) { return '<span class="code">' + util.html(row.employeeNo) + "</span>"; }
        },
        {
          key: "lastName",
          label: "Instructor name",
          sortValue: function (row) { return h.instructorName(row); },
          render: function (row) {
            return (
              '<span class="cell-primary">' +
              util.html(h.instructorName(row)) +
              '</span><span class="cell-secondary">' +
              util.html(row.email) +
              "</span>"
            );
          }
        },
        {
          key: "expertise",
          label: "Expertise",
          render: function (row) { return util.html(row.expertise); }
        },
        {
          key: "load",
          label: "Assigned sections",
          render: function (row) {
            var sections = h.sectionsForInstructor(db, row.id, term.id);
            if (!sections.length) return '<span class="text-muted">None this term</span>';
            return (
              '<button type="button" class="link-btn" data-action="sections" data-id="' +
              util.html(row.id) +
              '">' +
              sections.length +
              " " +
              util.plural(sections.length, "section") +
              "</button>"
            );
          }
        },
        {
          key: "isActive",
          label: "Status",
          render: function (row) { return ui.statusTag(row.isActive ? "Active" : "Inactive"); }
        },
        {
          key: "actions",
          label: "Actions",
          sortable: false,
          render: function (row) {
            return actionMenu([
              { label: "Edit instructor", action: "edit", id: row.id },
              {
                label: row.isActive ? "Deactivate instructor" : "Activate instructor",
                action: "toggle",
                id: row.id,
                danger: row.isActive
              }
            ]);
          }
        }
      ]
    });

    function filtered() {
      var query = search.value.trim().toLowerCase();
      var status = statusFilter.value;
      return db.instructors.filter(function (instructor) {
        if (query) {
          var haystack = (
            instructor.employeeNo + " " + h.instructorName(instructor) + " " + instructor.email
          ).toLowerCase();
          if (haystack.indexOf(query) === -1) return false;
        }
        if (status === "active" && !instructor.isActive) return false;
        if (status === "inactive" && instructor.isActive) return false;
        return true;
      });
    }

    function refresh() { table.setRows(filtered()); }

    search.addEventListener("input", util.debounce(refresh, 160));
    statusFilter.addEventListener("change", refresh);
    if (addButton) addButton.addEventListener("click", function () { openInstructorForm(db, null, refresh); });
    wireActions(tableContainer, function (action, data) {
      var instructor = db.instructors.find(function (item) { return item.id === data.id; });
      if (!instructor) return;
      if (action === "sections") {
        var sections = h.sectionsForInstructor(db, instructor.id, term.id);
        ui.openModal({
          title: "Assigned sections",
          subtitle: h.instructorName(instructor) + " · " + term.semester + ", AY " + term.schoolYear,
          body: ui.simpleTable({
            rows: sections,
            minWidth: "560px",
            empty: { title: "No sections assigned", message: "This instructor has no active sections." },
            columns: [
              {
                label: "Section",
                render: function (section) {
                  var subject = h.findSubject(db, section.subjectId);
                  return (
                    '<span class="cell-primary">' +
                    util.html(section.code) +
                    "</span>" +
                    '<span class="cell-secondary">' +
                    util.html(subject ? subject.code + " — " + subject.title : "—") +
                    "</span>"
                  );
                }
              },
              {
                label: "Schedule",
                render: function (section) { return util.html(h.scheduleText(section)); }
              },
              {
                label: "Enrolled",
                align: "right",
                render: function (section) {
                  return h.sectionEnrolledCount(db, section.id) + " / " + section.capacity;
                }
              }
            ]
          }),
          footer: '<button type="button" class="btn btn--primary" data-modal-close>Close</button>'
        });
        return;
      }
      if (action === "edit") {
        openInstructorForm(db, instructor, refresh);
        return;
      }
      ui.confirm({
        title: instructor.isActive ? "Deactivate instructor?" : "Activate instructor?",
        message: instructor.isActive
          ? "Deactivate " + util.html(h.instructorName(instructor)) + "? Existing sections and records remain assigned."
          : "Activate " + util.html(h.instructorName(instructor)) + "?",
        confirmLabel: instructor.isActive ? "Deactivate" : "Activate",
        tone: instructor.isActive ? "danger" : "primary"
      }).then(function (confirmed) {
        if (!confirmed) return;
        instructor.isActive = !instructor.isActive;
        SIS.store.save();
        refresh();
        ui.toast("Instructor " + (instructor.isActive ? "activated." : "deactivated."));
      });
    });

    refresh();
  }

  function openInstructorForm(db, instructor, onSaved) {
    var isEdit = Boolean(instructor);
    ui.openModal({
      title: isEdit ? "Edit instructor" : "Add instructor",
      subtitle: "Instructors are assigned to sections and can record attendance and grades.",
      size: "wide",
      body:
        '<form id="instructor-form" novalidate><div class="form-grid">' +
        '<div class="field"><label for="instructor-employee">Employee number</label>' +
        '<input class="input" id="instructor-employee" name="employeeNo" value="' +
        util.html(isEdit ? instructor.employeeNo : "") +
        '" placeholder="e.g. EMP-042" required></div>' +
        '<div class="field"><label for="instructor-email">Email address</label>' +
        '<input class="input" id="instructor-email" name="email" type="email" value="' +
        util.html(isEdit ? instructor.email : "") +
        '" required></div>' +
        '<div class="field"><label for="instructor-first">First name</label>' +
        '<input class="input" id="instructor-first" name="firstName" value="' +
        util.html(isEdit ? instructor.firstName : "") +
        '" required></div>' +
        '<div class="field"><label for="instructor-middle">Middle name <span class="optional">(optional)</span></label>' +
        '<input class="input" id="instructor-middle" name="middleName" value="' +
        util.html(isEdit ? instructor.middleName : "") +
        '"></div>' +
        '<div class="field"><label for="instructor-last">Last name</label>' +
        '<input class="input" id="instructor-last" name="lastName" value="' +
        util.html(isEdit ? instructor.lastName : "") +
        '" required></div>' +
        '<div class="field"><label for="instructor-expertise">Expertise</label>' +
        '<input class="input" id="instructor-expertise" name="expertise" value="' +
        util.html(isEdit ? instructor.expertise : "") +
        '" placeholder="e.g. Information Technology"></div>' +
        '<div class="field field--full"><label class="check"><input type="checkbox" name="isActive"' +
        (isEdit ? (instructor.isActive ? " checked" : "") : " checked") +
        "> Instructor is active</label></div>" +
        "</div></form>",
      footer:
        '<button type="button" class="btn btn--secondary" data-modal-close>Cancel</button>' +
        '<button type="submit" class="btn btn--primary" form="instructor-form" id="instructor-save">' +
        (isEdit ? "Save changes" : "Add instructor") +
        "</button>",
      onMount: function (dialog) {
        var form = dialog.querySelector("#instructor-form");
        var saveButton = dialog.querySelector("#instructor-save");
        form.addEventListener("submit", function (event) {
          event.preventDefault();
          var values = ui.formValues(form);
          var duplicateNo = db.instructors.find(function (item) {
            return item.employeeNo.toLowerCase() === values.employeeNo.trim().toLowerCase() && item.id !== (isEdit ? instructor.id : "");
          });
          var duplicateEmail = db.instructors.find(function (item) {
            return item.email.toLowerCase() === values.email.trim().toLowerCase() && item.id !== (isEdit ? instructor.id : "");
          });
          var valid = ui.validateForm(form, {
            employeeNo: {
              required: true,
              requiredMessage: "Enter the employee number.",
              validate: function () { return duplicateNo ? "This employee number is already in use." : true; }
            },
            firstName: { required: true, requiredMessage: "Enter the first name." },
            lastName: { required: true, requiredMessage: "Enter the last name." },
            email: {
              required: true,
              email: true,
              requiredMessage: "Enter the instructor's email address.",
              validate: function () { return duplicateEmail ? "This email is already used by another instructor." : true; }
            }
          });
          if (!valid) return;

          var restore = ui.buttonLoading(saveButton, "Saving…");
          window.setTimeout(function () {
            var record = isEdit ? instructor : { id: h.newId("INS") };
            record.employeeNo = values.employeeNo.trim().toUpperCase();
            record.firstName = values.firstName.trim();
            record.middleName = values.middleName.trim();
            record.lastName = values.lastName.trim();
            record.email = values.email.trim();
            record.expertise = values.expertise.trim();
            record.isActive = values.isActive;
            if (!isEdit) db.instructors.push(record);
            SIS.store.save();
            restore();
            ui.closeModal(dialog);
            if (typeof onSaved === "function") onSaved();
            ui.toast(isEdit ? "Instructor updated." : "Instructor added.");
          }, 300);
        });
      }
    });
  }

  /* ------------------------------------------------------------------------
     Academic terms
     ------------------------------------------------------------------------ */

  function initTerms() {
    var db = SIS.store.get();
    var tableContainer = document.getElementById("terms-table");
    var addButton = document.getElementById("add-term");

    var table = new ui.DataTable(tableContainer, {
      pageSize: 10,
      itemLabel: "terms",
      defaultSort: { key: "startDate", dir: "desc" },
      caption: "Academic terms",
      minWidth: "760px",
      empty: { title: "No academic terms", message: "Add a term to begin scheduling sections." },
      columns: [
        {
          key: "schoolYear",
          label: "School year",
          render: function (row) { return '<span class="code">' + util.html(row.schoolYear) + "</span>"; }
        },
        {
          key: "semester",
          label: "Semester",
          render: function (row) { return util.html(row.semester); }
        },
        {
          key: "startDate",
          label: "Start date",
          render: function (row) { return util.html(h.formatDate(row.startDate)); }
        },
        {
          key: "endDate",
          label: "End date",
          render: function (row) { return util.html(h.formatDate(row.endDate)); }
        },
        {
          key: "isActive",
          label: "Status",
          render: function (row) {
            return row.isActive
              ? ui.statusTag("Active term", "success")
              : ui.statusTag("Inactive", "neutral");
          }
        },
        {
          key: "actions",
          label: "Actions",
          sortable: false,
          render: function (row) {
            var items = [{ label: "Edit term", action: "edit", id: row.id }];
            if (!row.isActive) {
              items.push({ label: "Set as active term", action: "activate", id: row.id });
            }
            return actionMenu(items);
          }
        }
      ]
    });

    function refresh() {
      table.setRows(db.terms.slice());
    }

    if (addButton) addButton.addEventListener("click", function () { openTermForm(db, null, refresh); });
    wireActions(tableContainer, function (action, data) {
      var term = db.terms.find(function (item) { return item.id === data.id; });
      if (!term) return;
      if (action === "edit") {
        openTermForm(db, term, refresh);
        return;
      }
      if (action === "activate") {
        var current = activeTerm(db);
        ui.confirm({
          title: "Change the active term?",
          message:
            "Set " +
            util.html(term.semester + ", AY " + term.schoolYear) +
            " as the active term? Only one term can be active at a time.",
          details:
            current && current.id !== term.id
              ? "The current active term, " +
                util.html(current.semester + ", AY " + current.schoolYear) +
                ", will be deactivated."
              : "",
          confirmLabel: "Set active term"
        }).then(function (confirmed) {
          if (!confirmed) return;
          db.terms.forEach(function (item) { item.isActive = false; });
          term.isActive = true;
          SIS.store.save();
          refresh();
          ui.toast("Active term changed to " + term.semester + ", AY " + term.schoolYear + ".");
        });
      }
    });

    refresh();
  }

  function openTermForm(db, term, onSaved) {
    var isEdit = Boolean(term);
    ui.openModal({
      title: isEdit ? "Edit academic term" : "Add academic term",
      subtitle: "Sections and enrollments are grouped by academic term.",
      body:
        '<form id="term-form" novalidate><div class="form-grid">' +
        '<div class="field"><label for="term-year">School year</label>' +
        '<input class="input" id="term-year" name="schoolYear" value="' +
        util.html(isEdit ? term.schoolYear : "2027–2028") +
        '" placeholder="2027–2028" required></div>' +
        '<div class="field"><label for="term-semester">Semester</label>' +
        '<select class="select" id="term-semester" name="semester">' +
        ["First Semester", "Second Semester", "Summer"]
          .map(function (semester) {
            return (
              '<option value="' + semester + '"' + util.selected(isEdit ? term.semester : "First Semester", semester) + ">" + semester + "</option>"
            );
          })
          .join("") +
        "</select></div>" +
        '<div class="field"><label for="term-start">Start date</label>' +
        '<input class="input" id="term-start" name="startDate" type="date" value="' +
        util.html(isEdit ? term.startDate : "") +
        '" required></div>' +
        '<div class="field"><label for="term-end">End date</label>' +
        '<input class="input" id="term-end" name="endDate" type="date" value="' +
        util.html(isEdit ? term.endDate : "") +
        '" required></div>' +
        '<div class="field field--full"><p class="inline-note">The active term is changed from the terms table so the previous active term can be confirmed first.</p></div>' +
        "</div></form>",
      footer:
        '<button type="button" class="btn btn--secondary" data-modal-close>Cancel</button>' +
        '<button type="submit" class="btn btn--primary" form="term-form" id="term-save">' +
        (isEdit ? "Save changes" : "Add term") +
        "</button>",
      onMount: function (dialog) {
        var form = dialog.querySelector("#term-form");
        var saveButton = dialog.querySelector("#term-save");
        form.addEventListener("submit", function (event) {
          event.preventDefault();
          var values = ui.formValues(form);
          var overlap = db.terms.find(function (item) {
            if (isEdit && item.id === term.id) return false;
            return item.startDate <= values.endDate && values.startDate <= item.endDate;
          });
          var valid = ui.validateForm(form, {
            schoolYear: {
              required: true,
              requiredMessage: "Enter the school year.",
              validate: function (value) {
                return /^\d{4}[–-]\d{4}$/.test(value.trim()) ? true : "Use the format 2026–2027.";
              }
            },
            semester: { required: true },
            startDate: { required: true, requiredMessage: "Select the start date." },
            endDate: {
              required: true,
              requiredMessage: "Select the end date.",
              validate: function (value) {
                if (value <= values.startDate) return "End date must be after the start date.";
                if (overlap) return "These dates overlap with " + overlap.schoolYear + " " + overlap.semester + ".";
                return true;
              }
            }
          });
          if (!valid) return;

          var restore = ui.buttonLoading(saveButton, "Saving…");
          window.setTimeout(function () {
            var record = isEdit ? term : { id: h.newId("T"), isActive: false };
            record.schoolYear = values.schoolYear.trim();
            record.semester = values.semester;
            record.startDate = values.startDate;
            record.endDate = values.endDate;
            if (!isEdit) db.terms.push(record);
            SIS.store.save();
            restore();
            ui.closeModal(dialog);
            if (typeof onSaved === "function") onSaved();
            ui.toast(isEdit ? "Academic term updated." : "Academic term added.");
          }, 300);
        });
      }
    });
  }

  /* ------------------------------------------------------------------------
     Sections and schedules
     ------------------------------------------------------------------------ */

  var DAY_NAMES = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

  function minuteOf(value) {
    var parts = String(value || "00:00").split(":");
    return Number(parts[0]) * 60 + Number(parts[1]);
  }

  function schedulesOverlap(left, right) {
    return (
      left.day === right.day &&
      minuteOf(left.start) < minuteOf(right.end) &&
      minuteOf(right.start) < minuteOf(left.end)
    );
  }

  function sectionConflict(db, candidate) {
    var conflicts = [];
    db.sections.forEach(function (section) {
      if (section.id === candidate.id || section.termId !== candidate.termId) return;
      candidate.schedules.forEach(function (slotA) {
        section.schedules.forEach(function (slotB) {
          if (!schedulesOverlap(slotA, slotB)) return;
          if (candidate.instructorId && section.instructorId === candidate.instructorId) {
            conflicts.push({ type: "instructor", section: section });
          }
          if (
            candidate.room &&
            section.room &&
            section.room.toLowerCase() === candidate.room.toLowerCase()
          ) {
            conflicts.push({ type: "room", section: section });
          }
        });
      });
    });
    return conflicts;
  }

  function dayOptions(selected) {
    return DAY_NAMES.map(function (day) {
      return (
        '<option value="' + day + '"' + util.selected(selected, day) + ">" + day + "</option>"
      );
    }).join("");
  }

  function scheduleRowMarkup(slot) {
    var value = slot || { day: "Monday", start: "", end: "" };
    return (
      '<div class="field-row" data-schedule-row>' +
      '<div class="field"><label>Day</label><select class="select" data-schedule="day">' +
      dayOptions(value.day) +
      "</select></div>" +
      '<div class="field"><label>Start time</label><input class="input" type="time" data-schedule="start" value="' +
      util.html(value.start) +
      '" required></div>' +
      '<div class="field"><label>End time</label><input class="input" type="time" data-schedule="end" value="' +
      util.html(value.end) +
      '" required></div>' +
      '<button type="button" class="remove-btn" data-remove-schedule aria-label="Remove this time slot">' +
      ui.icon("trash") +
      "</button></div>"
    );
  }

  function termSections(db, termId) {
    return db.sections
      .filter(function (section) {
        return section.termId === termId;
      })
      .sort(function (a, b) {
        var subjectA = h.findSubject(db, a.subjectId);
        var subjectB = h.findSubject(db, b.subjectId);
        return (subjectA ? subjectA.code : "").localeCompare(subjectB ? subjectB.code : "");
      });
  }

  function openSectionRoster(db, section) {
    var roster = h.sectionRoster(db, section.id);
    var subject = h.findSubject(db, section.subjectId);
    ui.openModal({
      title: "Class roster",
      subtitle:
        (subject ? subject.code + " — " + subject.title : section.code) +
        " · " +
        section.code +
        " · " +
        h.scheduleText(section),
      size: "wide",
      body: ui.simpleTable({
        rows: roster,
        minWidth: "640px",
        empty: {
          title: "No enrolled students",
          message: "Officially enrolled students will appear on this class roster."
        },
        columns: [
          {
            label: "Student number",
            render: function (entry) {
              return '<span class="code">' + util.html(entry.student.studentNo) + "</span>";
            }
          },
          {
            label: "Student name",
            render: function (entry) {
              return (
                '<span class="cell-primary">' +
                util.html(h.fullName(entry.student)) +
                '</span><span class="cell-secondary">' +
                util.html(programCode(db, entry.student.programId)) +
                " · Year " +
                entry.student.yearLevel +
                "</span>"
              );
            }
          },
          {
            label: "Enrollment",
            render: function (entry) {
              return util.html(entry.enrollment.enrollmentNo);
            }
          },
          {
            label: "Grade status",
            render: function (entry) {
              return entry.grade
                ? ui.statusTag(
                    entry.grade.status === "submitted" ? "Submitted" : "Draft",
                    entry.grade.status === "submitted" ? "success" : "warning"
                  )
                : ui.statusTag("Pending", "warning");
            }
          }
        ]
      }),
      footer:
        '<a class="btn btn--secondary" href="attendance.html?section=' +
        encodeURIComponent(section.id) +
        '">Open attendance</a>' +
        '<a class="btn btn--primary" href="grades.html?section=' +
        encodeURIComponent(section.id) +
        '">Open grades</a>'
    });
  }

  function initSections() {
    var db = SIS.store.get();
    var term = activeTerm(db);
    var termFilter = document.getElementById("section-term");
    var instructorFilter = document.getElementById("section-instructor");
    var search = document.getElementById("section-search");
    var tableContainer = document.getElementById("sections-table");
    var addButton = document.getElementById("add-section");

    termFilter.innerHTML = db.terms
      .slice()
      .sort(function (a, b) {
        return b.startDate.localeCompare(a.startDate);
      })
      .map(function (item) {
        return (
          '<option value="' +
          util.html(item.id) +
          '"' +
          util.selected(item.isActive ? item.id : term ? term.id : "", item.id) +
          ">" +
          util.html(h.termShort(item)) +
          (item.isActive ? " · Active" : "") +
          "</option>"
        );
      })
      .join("");

    instructorFilter.innerHTML =
      '<option value="">All instructors</option>' +
      '<option value="unassigned">Unassigned only</option>' +
      db.instructors
        .slice()
        .sort(function (a, b) {
          return h.instructorName(a).localeCompare(h.instructorName(b));
        })
        .map(function (instructor) {
          return (
            '<option value="' +
            util.html(instructor.id) +
            '">' +
            util.html(h.instructorName(instructor)) +
            (instructor.isActive ? "" : " (inactive)") +
            "</option>"
          );
        })
        .join("");

    if (util.query("instructor") === "unassigned") {
      instructorFilter.value = "unassigned";
    }

    var table = new ui.DataTable(tableContainer, {
      pageSize: 10,
      itemLabel: "sections",
      defaultSort: { key: "code", dir: "asc" },
      caption: "Sections and schedules",
      minWidth: "920px",
      empty: {
        title: "No sections match these filters",
        message: "Try another term or search term, or create a new section.",
        actionLabel: "Show active term",
        action: function () {
          termFilter.value = term ? term.id : "";
          instructorFilter.value = "";
          search.value = "";
          refresh();
        }
      },
      columns: [
        {
          key: "code",
          label: "Section",
          render: function (row) {
            var subject = h.findSubject(db, row.subjectId);
            return (
              '<span class="cell-primary">' +
              util.html(row.code) +
              '</span><span class="cell-secondary">' +
              util.html(subject ? subject.code + " — " + subject.title : "—") +
              "</span>"
            );
          }
        },
        {
          key: "instructor",
          label: "Instructor",
          sortValue: function (row) {
            return row.instructorId ? h.instructorName(h.findInstructor(db, row.instructorId)) : "";
          },
          render: function (row) {
            var instructor = h.findInstructor(db, row.instructorId);
            if (!instructor) return ui.statusTag("Unassigned", "warning");
            return (
              util.html(h.instructorName(instructor)) +
              '<span class="cell-secondary">' +
              util.html(instructor.employeeNo) +
              "</span>"
            );
          }
        },
        {
          key: "schedule",
          label: "Schedule",
          sortable: false,
          render: function (row) {
            return (
              util.html(h.scheduleText(row)) +
              '<span class="cell-secondary">' +
              util.html(row.room) +
              "</span>"
            );
          }
        },
        {
          key: "enrolled",
          label: "Enrolled",
          align: "right",
          sortValue: function (row) {
            return h.sectionEnrolledCount(db, row.id);
          },
          render: function (row) {
            var count = h.sectionEnrolledCount(db, row.id);
            var full = count >= row.capacity;
            return (
              '<span class="' +
              (full ? "text-danger" : "") +
              '">' +
              count +
              " / " +
              row.capacity +
              "</span>"
            );
          }
        },
        {
          key: "capacity",
          label: "Status",
          sortable: false,
          render: function (row) {
            var count = h.sectionEnrolledCount(db, row.id);
            if (!row.instructorId) return ui.statusTag("Unassigned", "warning");
            if (count >= row.capacity) return ui.statusTag("Full", "danger");
            return ui.statusTag("Open", "success");
          }
        },
        {
          key: "actions",
          label: "Actions",
          sortable: false,
          render: function (row) {
            return actionMenu([
              { label: "View class roster", action: "roster", id: row.id },
              { label: "Edit section", action: "edit", id: row.id },
              { label: "Open attendance", href: "attendance.html?section=" + encodeURIComponent(row.id) },
              { label: "Open grades", href: "grades.html?section=" + encodeURIComponent(row.id) },
              {
                label: "Remove section",
                action: "delete",
                id: row.id,
                danger: true,
                disabled: h.sectionEnrolledCount(db, row.id) > 0,
                title: "Sections with enrolled students cannot be removed."
              }
            ]);
          }
        }
      ]
    });

    function filtered() {
      var termId = termFilter.value;
      var instructor = instructorFilter.value;
      var query = search.value.trim().toLowerCase();

      return db.sections.filter(function (section) {
        if (termId && section.termId !== termId) return false;
        if (instructor === "unassigned" && section.instructorId) return false;
        if (instructor && instructor !== "unassigned" && section.instructorId !== instructor) return false;
        if (query) {
          var subject = h.findSubject(db, section.subjectId);
          var instructorRecord = h.findInstructor(db, section.instructorId);
          var haystack = (
            section.code +
            " " +
            section.room +
            " " +
            (subject ? subject.code + " " + subject.title : "") +
            " " +
            h.instructorName(instructorRecord)
          ).toLowerCase();
          if (haystack.indexOf(query) === -1) return false;
        }
        return true;
      });
    }

    function refresh() {
      table.setRows(filtered());
    }

    termFilter.addEventListener("change", function () {
      util.setQuery("term", termFilter.value);
      refresh();
    });
    instructorFilter.addEventListener("change", refresh);
    search.addEventListener("input", util.debounce(refresh, 160));

    if (addButton) {
      addButton.addEventListener("click", function () {
        openSectionForm(db, null, termFilter.value || (term ? term.id : ""), refresh);
      });
    }

    wireActions(tableContainer, function (action, data) {
      var section = db.sections.find(function (item) {
        return item.id === data.id;
      });
      if (!section) return;

      if (action === "roster") {
        openSectionRoster(db, section);
        return;
      }

      if (action === "edit") {
        openSectionForm(db, section, section.termId, refresh);
        return;
      }

      if (action === "delete") {
        ui.confirm({
          title: "Remove section?",
          message:
            "Remove " +
            util.html(section.code) +
            " from " +
            util.html(h.termShort(h.findTerm(db, section.termId))) +
            "? This cannot be undone.",
          confirmLabel: "Remove section",
          tone: "danger"
        }).then(function (confirmed) {
          if (!confirmed) return;
          db.sections = db.sections.filter(function (item) {
            return item.id !== section.id;
          });
          SIS.store.save();
          refresh();
          ui.toast("Section removed.");
        });
      }
    });

    var requestedTerm = util.query("term");
    if (requestedTerm && db.terms.some(function (item) { return item.id === requestedTerm; })) {
      termFilter.value = requestedTerm;
    }

    refresh();

    var requestedSection = util.query("section");
    if (requestedSection) {
      var section = db.sections.find(function (item) {
        return item.id === requestedSection;
      });
      if (section) {
        openSectionForm(db, section, section.termId, refresh);
      }
    }
  }

  function openSectionForm(db, section, defaultTermId, onSaved) {
    var isEdit = Boolean(section);
    var term = h.findTerm(db, section ? section.termId : defaultTermId) || activeTerm(db);
    var enrolled = isEdit ? h.sectionEnrolledCount(db, section.id) : 0;
    var schedules = isEdit && section.schedules.length ? section.schedules : [{ day: "Monday", start: "", end: "" }];

    ui.openModal({
      title: isEdit ? "Edit section" : "Create section",
      subtitle: "A section combines a subject, term, instructor, room, and meeting schedule.",
      size: "wide",
      body:
        '<div id="section-form-alert" aria-live="polite"></div>' +
        '<form id="section-form" novalidate><div class="form-grid">' +
        '<div class="field"><label for="section-code-field">Section code</label>' +
        '<input class="input" id="section-code-field" name="code" value="' +
        util.html(isEdit ? section.code : "") +
        '" placeholder="e.g. IT210-B" required></div>' +
        '<div class="field"><label for="section-subject-field">Subject</label>' +
        '<select class="select" id="section-subject-field" name="subjectId" required>' +
        db.subjects
          .filter(function (subject) {
            return subject.isActive || (isEdit && subject.id === section.subjectId);
          })
          .sort(function (a, b) {
            return a.code.localeCompare(b.code);
          })
          .map(function (subject) {
            return (
              '<option value="' + util.html(subject.id) + '"' +
              util.selected(isEdit ? section.subjectId : "", subject.id) +
              ">" +
              util.html(subject.code + " — " + subject.title) +
              "</option>"
            );
          })
          .join("") +
        "</select></div>" +
        '<div class="field"><label for="section-term-field">Academic term</label>' +
        '<select class="select" id="section-term-field" name="termId"' +
        (enrolled ? " disabled" : "") +
        ">" +
        db.terms
          .slice()
          .sort(function (a, b) {
            return b.startDate.localeCompare(a.startDate);
          })
          .map(function (item) {
            return (
              '<option value="' + util.html(item.id) + '"' +
              util.selected(term ? term.id : "", item.id) +
              ">" +
              util.html(h.termShort(item)) +
              "</option>"
            );
          })
          .join("") +
        "</select>" +
        (enrolled ? '<p class="field__hint">The term cannot change while students are enrolled.</p>' : "") +
        "</div>" +
        '<div class="field"><label for="section-instructor-field">Instructor</label>' +
        '<select class="select" id="section-instructor-field" name="instructorId">' +
        '<option value="">Unassigned</option>' +
        db.instructors
          .filter(function (instructor) {
            return instructor.isActive || (isEdit && instructor.id === section.instructorId);
          })
          .sort(function (a, b) {
            return h.instructorName(a).localeCompare(h.instructorName(b));
          })
          .map(function (instructor) {
            return (
              '<option value="' + util.html(instructor.id) + '"' +
              util.selected(isEdit ? section.instructorId : "", instructor.id) +
              ">" +
              util.html(h.instructorName(instructor)) +
              "</option>"
            );
          })
          .join("") +
        "</select></div>" +
        '<div class="field"><label for="section-room-field">Room</label>' +
        '<input class="input" id="section-room-field" name="room" value="' +
        util.html(isEdit ? section.room : "") +
        '" placeholder="e.g. Room 204" required></div>' +
        '<div class="field"><label for="section-capacity-field">Capacity</label>' +
        '<input class="input input--number" id="section-capacity-field" name="capacity" type="number" min="' +
        Math.max(1, enrolled) +
        '" max="80" step="1" value="' +
        util.html(isEdit ? section.capacity : 30) +
        '" required></div>' +
        '<div class="field"><label for="section-program-field">Program</label>' +
        '<select class="select" id="section-program-field" name="programId">' +
        '<option value="ALL"' + util.selected(isEdit ? section.programId : "ALL", "ALL") + ">All programs</option>" +
        db.programs
          .map(function (program) {
            return (
              '<option value="' + util.html(program.id) + '"' +
              util.selected(isEdit ? section.programId : "", program.id) +
              ">" +
              util.html(program.code + " — " + program.name) +
              "</option>"
            );
          })
          .join("") +
        "</select></div>" +
        '<div class="field"><label for="section-year-field">Year level</label>' +
        '<select class="select" id="section-year-field" name="yearLevel">' +
        [1, 2, 3, 4]
          .map(function (year) {
            return (
              '<option value="' + year + '"' +
              util.selected(isEdit ? section.yearLevel : 1, year) +
              ">" +
              ordinalYear(year) +
              "</option>"
            );
          })
          .join("") +
        "</select></div>" +
        '<div class="field field--full"><div class="section-head" style="margin-bottom:2px"><h2 style="font-size:13px">Meeting schedule</h2>' +
        '<button type="button" class="btn btn--secondary btn--sm" id="add-schedule-row">' +
        ui.icon("plus") +
        "<span>Add time slot</span></button></div>" +
        '<div id="schedule-rows">' +
        schedules
          .map(function (slot) {
            return scheduleRowMarkup(slot);
          })
          .join("") +
        "</div>" +
        '<p class="field__hint">Times are checked against instructor and room assignments in the same term.</p></div>' +
        "</div></form>",
      footer:
        '<button type="button" class="btn btn--secondary" data-modal-close>Cancel</button>' +
        '<button type="submit" class="btn btn--primary" form="section-form" id="section-save">' +
        (isEdit ? "Save changes" : "Create section") +
        "</button>",
      onMount: function (dialog) {
        var form = dialog.querySelector("#section-form");
        var rows = dialog.querySelector("#schedule-rows");
        var alert = dialog.querySelector("#section-form-alert");
        var saveButton = dialog.querySelector("#section-save");

        function showError(message) {
          alert.innerHTML =
            '<div class="alert alert--error" role="alert">' +
            ui.icon("alert-circle") +
            "<div>" +
            message +
            "</div></div>";
        }

        dialog.querySelector("#add-schedule-row").addEventListener("click", function () {
          if (rows.querySelectorAll("[data-schedule-row]").length >= 4) {
            showError("A section can have at most four weekly time slots.");
            return;
          }
          var wrapper = document.createElement("div");
          wrapper.innerHTML = scheduleRowMarkup({ day: "Monday", start: "", end: "" });
          rows.appendChild(wrapper.firstElementChild);
        });

        rows.addEventListener("click", function (event) {
          var remove = event.target.closest("[data-remove-schedule]");
          if (!remove) return;
          if (rows.querySelectorAll("[data-schedule-row]").length === 1) {
            showError("A section needs at least one meeting time.");
            return;
          }
          remove.closest("[data-schedule-row]").remove();
          alert.innerHTML = "";
        });

        form.addEventListener("submit", function (event) {
          event.preventDefault();
          alert.innerHTML = "";
          var values = ui.formValues(form);
          var termId = values.termId || (isEdit ? section.termId : term ? term.id : "");
          var valid = ui.validateForm(form, {
            code: {
              required: true,
              requiredMessage: "Enter the section code.",
              validate: function (value) {
                if (!/^[A-Za-z0-9-]{2,16}$/.test(value.trim())) return "Use 2–16 letters, numbers, or hyphens.";
                var duplicate = db.sections.find(function (item) {
                  return (
                    item.termId === termId &&
                    item.code.toLowerCase() === value.trim().toLowerCase() &&
                    item.id !== (isEdit ? section.id : "")
                  );
                });
                return duplicate ? "This section code is already used in the selected term." : true;
              }
            },
            subjectId: { required: true, requiredMessage: "Select a subject." },
            room: { required: true, requiredMessage: "Enter a room." },
            capacity: {
              required: true,
              number: true,
              min: Math.max(1, enrolled),
              max: 80,
              minMessage: enrolled
                ? "Capacity cannot be lower than the " + enrolled + " students already enrolled."
                : "Capacity must be at least 1."
            }
          });

          var parsedSchedules = [];
          rows.querySelectorAll("[data-schedule-row]").forEach(function (row) {
            var day = row.querySelector('[data-schedule="day"]').value;
            var start = row.querySelector('[data-schedule="start"]').value;
            var end = row.querySelector('[data-schedule="end"]').value;
            if (!start || !end) {
              if (!valid) return;
              valid = false;
              ui.fieldError(row.querySelector('[data-schedule="start"]'), "Enter the start time.");
              ui.fieldError(row.querySelector('[data-schedule="end"]'), "Enter the end time.");
              return;
            }
            if (minuteOf(end) <= minuteOf(start)) {
              valid = false;
              ui.fieldError(row.querySelector('[data-schedule="end"]'), "End time must be after the start time.");
              return;
            }
            parsedSchedules.push({ day: day, start: start, end: end });
          });

          if (!parsedSchedules.length && valid) {
            valid = false;
            showError("Add at least one meeting time for the section.");
          }

          if (valid) {
            for (var i = 0; i < parsedSchedules.length; i += 1) {
              for (var j = i + 1; j < parsedSchedules.length; j += 1) {
                if (schedulesOverlap(parsedSchedules[i], parsedSchedules[j])) {
                  valid = false;
                  showError("Two meeting times in this section overlap. Adjust the schedule.");
                  break;
                }
              }
              if (!valid) break;
            }
          }

          if (valid) {
            var conflicts = sectionConflict(db, {
              id: isEdit ? section.id : "",
              termId: termId,
              instructorId: values.instructorId || null,
              room: values.room.trim(),
              schedules: parsedSchedules
            });
            if (conflicts.length) {
              valid = false;
              var first = conflicts[0];
              showError(
                "This schedule conflicts with " +
                  util.html(first.section.code) +
                  " (" +
                  util.html(h.scheduleText(first.section)) +
                  ") because the " +
                  first.type +
                  " is already assigned at that time."
              );
            }
          }

          if (!valid) {
            ui.focusFirstInvalid(form);
            return;
          }

          var restore = ui.buttonLoading(saveButton, "Saving section…");
          window.setTimeout(function () {
            var record = isEdit ? section : { id: h.newId("SEC") };
            record.code = values.code.trim().toUpperCase();
            record.subjectId = values.subjectId;
            record.termId = termId;
            record.instructorId = values.instructorId || null;
            record.room = values.room.trim();
            record.capacity = Number(values.capacity);
            record.programId = values.programId || "ALL";
            record.yearLevel = Number(values.yearLevel);
            record.schedules = parsedSchedules;
            if (!isEdit) db.sections.push(record);
            SIS.store.save();
            restore();
            ui.closeModal(dialog);
            if (typeof onSaved === "function") onSaved();
            ui.toast(isEdit ? "Section updated." : "Section created.");
          }, 320);
        });
      }
    });
  }

  /* ------------------------------------------------------------------------
     Enrollments
     ------------------------------------------------------------------------ */

  function enrollmentUnitCount(db, enrollment) {
    return h.enrollmentUnits(db, enrollment);
  }

  function enrollmentGradeSummary(db, enrollment) {
    var submitted = 0;
    var pending = 0;
    h.sectionDetails(db, enrollment).forEach(function (row) {
      if (row.grade && row.grade.status === "submitted") submitted += 1;
      else pending += 1;
    });
    return { submitted: submitted, pending: pending };
  }

  function openEnrollmentRecord(db, enrollment, onChange) {
    var student = h.findStudent(db, enrollment.studentId);
    var term = h.findTerm(db, enrollment.termId);
    var rows = h.sectionDetails(db, enrollment);
    var units = enrollmentUnitCount(db, enrollment);
    var grades = enrollmentGradeSummary(db, enrollment);

    var body =
      '<div class="record-facts" style="padding-top:0">' +
      '<div><p class="record-fact__label">Student</p><p class="record-fact__value">' +
      util.html(student ? h.fullName(student) : "—") +
      "</p></div>" +
      '<div><p class="record-fact__label">Student number</p><p class="record-fact__value">' +
      util.html(student ? student.studentNo : "—") +
      "</p></div>" +
      '<div><p class="record-fact__label">Academic term</p><p class="record-fact__value">' +
      util.html(term ? term.semester + " · AY " + term.schoolYear : "—") +
      "</p></div>" +
      '<div><p class="record-fact__label">Enrollment status</p><p class="record-fact__value">' +
      ui.statusTag(enrollment.status) +
      "</p></div>" +
      '<div><p class="record-fact__label">Total units</p><p class="record-fact__value">' +
      units +
      "</p></div>" +
      '<div><p class="record-fact__label">Grades submitted</p><p class="record-fact__value">' +
      grades.submitted +
      " of " +
      rows.length +
      "</p></div>" +
      "</div>" +
      ui.simpleTable({
        rows: rows,
        minWidth: "760px",
        empty: {
          title: "No subjects on this enrollment",
          message: "Add subjects from Enrollment entry to complete this record."
        },
        columns: [
          {
            label: "Subject",
            render: function (row) {
              return (
                '<span class="cell-primary">' +
                util.html(row.subject.code) +
                '</span><span class="cell-secondary">' +
                util.html(row.subject.title) +
                "</span>"
              );
            }
          },
          {
            label: "Section / schedule",
            render: function (row) {
              return (
                util.html(row.section.code + " · " + row.section.room) +
                '<span class="cell-secondary">' +
                util.html(h.scheduleText(row.section)) +
                "</span>"
              );
            }
          },
          {
            label: "Instructor",
            render: function (row) {
              return util.html(h.instructorName(row.instructor));
            }
          },
          {
            label: "Units",
            align: "right",
            render: function (row) {
              return row.subject.units;
            }
          },
          {
            label: "Grade",
            render: function (row) {
              if (!row.grade || row.grade.status !== "submitted") {
                return ui.statusTag("Pending", "warning");
              }
              var rating = h.computeFinalRating(row.grade.midterm, row.grade.final);
              var tone = h.gradeRemarks(rating) === "Passed" ? "success" : "danger";
              return (
                '<span class="grade-value">' +
                util.html(rating) +
                "</span> " +
                ui.statusTag(h.gradeRemarks(rating), tone)
              );
            }
          }
        ]
      }) +
      '<p class="help-text" style="margin-top:12px">Enrollment number ' +
      util.html(enrollment.enrollmentNo) +
      " · Recorded " +
      util.html(h.formatDate(enrollment.enrolledOn, "long")) +
      " · Sample data</p>";

    var footer =
      (enrollment.status === "Enrolled"
        ? '<button type="button" class="btn btn--danger-outline" data-drop-enrollment>Drop enrollment</button>'
        : "") +
      (enrollment.status === "Enrolled"
        ? '<a class="btn btn--secondary" href="enrollment-entry.html?student=' +
          encodeURIComponent(enrollment.studentId) +
          '">Edit subjects</a>'
        : "") +
      '<button type="button" class="btn btn--primary" data-modal-close>Close</button>';

    var dialog = ui.openModal({
      title: "Enrollment " + enrollment.enrollmentNo,
      subtitle: student ? h.fullName(student) : "",
      size: "wide",
      body: body,
      footer: footer,
      onMount: function (modal) {
        var dropButton = modal.querySelector("[data-drop-enrollment]");
        if (dropButton) {
          dropButton.addEventListener("click", function () {
            ui.closeModal(modal);
            dropEnrollment(db, enrollment, onChange);
          });
        }
      }
    });
    return dialog;
  }

  function dropEnrollment(db, enrollment, onChange) {
    var student = h.findStudent(db, enrollment.studentId);
    var grades = enrollmentGradeSummary(db, enrollment);
    ui.confirm({
      title: "Drop this enrollment?",
      message:
        "Drop the enrollment for " +
        util.html(student ? h.fullName(student) : "this student") +
        " (" +
        util.html(enrollment.enrollmentNo) +
        ")? The enrollment will be marked as Dropped.",
      details:
        grades.submitted > 0
          ? grades.submitted +
            " submitted " +
            util.plural(grades.submitted, "grade") +
            " will remain in the academic record. Enrolled subjects become inactive."
          : "All enrolled subjects in this record will be marked as Dropped.",
      confirmLabel: "Drop enrollment",
      tone: "danger"
    }).then(function (confirmed) {
      if (!confirmed) return;
      enrollment.status = "Dropped";
      enrollment.details.forEach(function (detail) {
        if (detail.status === "Enrolled") detail.status = "Dropped";
      });
      SIS.store.save();
      if (typeof onChange === "function") onChange();
      ui.toast("Enrollment dropped.");
    });
  }

  function voidEnrollment(db, enrollment, onChange) {
    var student = h.findStudent(db, enrollment.studentId);
    ui.confirm({
      title: "Void this enrollment?",
      message:
        "Void the enrollment record for " +
        util.html(student ? h.fullName(student) : "this student") +
        " (" +
        util.html(enrollment.enrollmentNo) +
        ")? Use Void only when the record was created in error.",
      details: "The record remains visible for audit purposes but no longer counts as active.",
      confirmLabel: "Void enrollment",
      tone: "danger"
    }).then(function (confirmed) {
      if (!confirmed) return;
      enrollment.status = "Voided";
      enrollment.details.forEach(function (detail) {
        if (detail.status !== "Dropped") detail.status = "Voided";
      });
      SIS.store.save();
      if (typeof onChange === "function") onChange();
      ui.toast("Enrollment voided.");
    });
  }

  function initEnrollments() {
    var db = SIS.store.get();
    var term = activeTerm(db);
    var termFilter = document.getElementById("enrollment-term");
    var statusFilter = document.getElementById("enrollment-status");
    var programFilter = document.getElementById("enrollment-program");
    var search = document.getElementById("enrollment-search");
    var tableContainer = document.getElementById("enrollments-table");
    var addButton = document.getElementById("add-enrollment");

    termFilter.innerHTML =
      '<option value="">All terms</option>' +
      db.terms
        .slice()
        .sort(function (a, b) {
          return b.startDate.localeCompare(a.startDate);
        })
        .map(function (item) {
          return (
            '<option value="' + util.html(item.id) + '"' +
            util.selected(term ? term.id : "", item.id) +
            ">" +
            util.html(h.termShort(item)) +
            (item.isActive ? " · Active" : "") +
            "</option>"
          );
        })
        .join("");

    programFilter.innerHTML =
      '<option value="">All programs</option>' +
      db.programs
        .map(function (program) {
          return '<option value="' + util.html(program.id) + '">' + util.html(program.code) + "</option>";
        })
        .join("");

    var table = new ui.DataTable(tableContainer, {
      pageSize: 10,
      itemLabel: "enrollments",
      defaultSort: { key: "enrolledOn", dir: "desc" },
      caption: "Enrollment records",
      minWidth: "980px",
      empty: {
        title: "No enrollments match these filters",
        message: "Change the term, status, or search term, or start a new enrollment.",
        actionLabel: "Clear filters",
        action: clearFilters
      },
      columns: [
        {
          key: "enrollmentNo",
          label: "Enrollment no.",
          render: function (row) {
            return '<span class="code">' + util.html(row.enrollmentNo) + "</span>";
          }
        },
        {
          key: "student",
          label: "Student",
          sortValue: function (row) {
            var student = h.findStudent(db, row.studentId);
            return student ? h.fullName(student) : "";
          },
          render: function (row) {
            var student = h.findStudent(db, row.studentId);
            if (!student) return '<span class="text-muted">Student not found</span>';
            return (
              '<span class="cell-primary">' +
              util.html(h.fullName(student)) +
              '</span><span class="cell-secondary">' +
              util.html(student.studentNo + " · " + programCode(db, student.programId)) +
              "</span>"
            );
          }
        },
        {
          key: "units",
          label: "Subjects / units",
          align: "center",
          sortValue: function (row) {
            return enrollmentUnitCount(db, row);
          },
          render: function (row) {
            var rows = h.sectionDetails(db, row);
            return rows.length + " / " + enrollmentUnitCount(db, row) + " u";
          }
        },
        {
          key: "termId",
          label: "Term",
          sortValue: function (row) {
            var item = h.findTerm(db, row.termId);
            return item ? item.startDate : "";
          },
          render: function (row) {
            return util.html(h.termShort(h.findTerm(db, row.termId)));
          }
        },
        {
          key: "status",
          label: "Status",
          render: function (row) {
            return ui.statusTag(row.status);
          }
        },
        {
          key: "enrolledOn",
          label: "Recorded",
          render: function (row) {
            return util.html(h.formatDate(row.enrolledOn));
          }
        },
        {
          key: "actions",
          label: "Actions",
          sortable: false,
          render: function (row) {
            var items = [{ label: "View enrollment", action: "view", id: row.id }];
            if (row.status === "Enrolled") {
              items.push({ label: "Drop enrollment", action: "drop", id: row.id, danger: true });
              items.push({ label: "Void record", action: "void", id: row.id, danger: true });
            }
            return actionMenu(items);
          }
        }
      ]
    });

    function filtered() {
      var termId = termFilter.value;
      var status = statusFilter.value;
      var program = programFilter.value;
      var query = search.value.trim().toLowerCase();

      return db.enrollments.filter(function (enrollment) {
        if (termId && enrollment.termId !== termId) return false;
        if (status && enrollment.status !== status) return false;
        var student = h.findStudent(db, enrollment.studentId);
        if (program && (!student || student.programId !== program)) return false;
        if (query) {
          var haystack = (
            enrollment.enrollmentNo +
            " " +
            (student ? h.fullName(student) + " " + student.studentNo : "")
          ).toLowerCase();
          if (haystack.indexOf(query) === -1) return false;
        }
        return true;
      });
    }

    function refresh() {
      table.setRows(filtered());
    }

    function clearFilters() {
      termFilter.value = term ? term.id : "";
      statusFilter.value = "";
      programFilter.value = "";
      search.value = "";
      refresh();
      search.focus();
    }

    [termFilter, statusFilter, programFilter].forEach(function (filter) {
      filter.addEventListener("change", refresh);
    });
    search.addEventListener("input", util.debounce(refresh, 160));

    if (addButton) {
      addButton.addEventListener("click", function () {
        window.location.href = "enrollment-entry.html";
      });
    }

    wireActions(tableContainer, function (action, data) {
      var enrollment = db.enrollments.find(function (item) {
        return item.id === data.id;
      });
      if (!enrollment) return;
      if (action === "view") {
        openEnrollmentRecord(db, enrollment, refresh);
      } else if (action === "drop") {
        dropEnrollment(db, enrollment, refresh);
      } else if (action === "void") {
        voidEnrollment(db, enrollment, refresh);
      }
    });

    var requested = util.query("enrollment");
    if (requested) {
      var found = db.enrollments.find(function (item) {
        return item.id === requested;
      });
      if (found) {
        openEnrollmentRecord(db, found, refresh);
      }
    }

    refresh();
  }

  /* ------------------------------------------------------------------------
     Enrollment entry
     ------------------------------------------------------------------------ */

  function availableSectionIssue(db, student, section, selectedIds) {
    if (selectedIds.indexOf(section.id) !== -1) return "Already selected";
    if (h.sectionSlotsLeft(db, section.id) <= 0) return "Section is full";
    var subject = h.findSubject(db, section.subjectId);
    if (!subject) return "Subject record missing";
    if (!subject.isActive) return "Subject is inactive";

    var prerequisite = h.prerequisiteStatus(db, student.id, subject);
    if (prerequisite.required && !prerequisite.met) {
      return "Prerequisite " + prerequisite.code + " not completed";
    }

    var units = selectedIds.reduce(function (total, id) {
      var selected = h.findSection(db, id);
      var selectedSubject = selected ? h.findSubject(db, selected.subjectId) : null;
      return total + (selectedSubject ? selectedSubject.units : 0);
    }, 0);
    if (units + subject.units > h.MAX_UNITS) {
      return "Exceeds the " + h.MAX_UNITS + "-unit limit";
    }

    var conflict = null;
    selectedIds.forEach(function (id) {
      var selected = h.findSection(db, id);
      if (!selected || conflict) return;
      section.schedules.forEach(function (slotA) {
        selected.schedules.forEach(function (slotB) {
          if (schedulesOverlap(slotA, slotB)) {
            conflict = selected.code;
          }
        });
      });
    });
    if (conflict) return "Conflicts with " + conflict;

    return null;
  }

  function initEnrollmentEntry() {
    var db = SIS.store.get();
    var term = activeTerm(db);
    var studentSelect = document.getElementById("enrollment-student");
    var termLabel = document.getElementById("entry-term");
    var studentPanel = document.getElementById("entry-student");
    var alert = document.getElementById("entry-alert");
    var availableContainer = document.getElementById("entry-available");
    var selectedContainer = document.getElementById("entry-selected");
    var unitsLabel = document.getElementById("entry-units");
    var saveButton = document.getElementById("entry-save");
    var resetButton = document.getElementById("entry-reset");
    var search = document.getElementById("entry-search");
    var subjectFilter = document.getElementById("entry-subject-filter");

    if (!studentSelect || !term) return;

    termLabel.textContent = term.semester + " · AY " + term.schoolYear;

    var students = db.students
      .filter(function (student) {
        return student.status === "Active";
      })
      .sort(function (a, b) {
        return h.fullName(a).localeCompare(h.fullName(b));
      });

    studentSelect.innerHTML = students
      .map(function (student) {
        return (
          '<option value="' +
          util.html(student.id) +
          '">' +
          util.html(h.fullName(student) + " · " + student.studentNo) +
          "</option>"
        );
      })
      .join("");

    var requested = util.query("student");
    if (requested && students.some(function (student) { return student.id === requested; })) {
      studentSelect.value = requested;
    }

    var state = {
      student: null,
      enrollment: null,
      selected: []
    };

    function showAlert(message, tone) {
      if (!message) {
        alert.innerHTML = "";
        return;
      }
      alert.innerHTML =
        '<div class="alert alert--' +
        (tone || "info") +
        '" role="' +
        (tone === "error" ? "alert" : "status") +
        '">' +
        ui.icon(tone === "error" ? "alert-circle" : tone === "warning" ? "warning" : "info") +
        "<div>" +
        message +
        "</div></div>";
    }

    function currentStudent() {
      return students.find(function (student) {
        return student.id === studentSelect.value;
      });
    }

    function loadStudent() {
      state.student = currentStudent();
      state.enrollment = state.student
        ? h.activeEnrollmentFor(db, state.student.id, term.id)
        : null;
      state.selected = state.enrollment
        ? state.enrollment.details
            .filter(function (detail) {
              return detail.status === "Enrolled";
            })
            .map(function (detail) {
              return detail.sectionId;
            })
        : [];

      subjectFilter.value = "";
      search.value = "";
      renderAll();
    }

    function selectedUnits() {
      return state.selected.reduce(function (total, id) {
        var section = h.findSection(db, id);
        var subject = section ? h.findSubject(db, section.subjectId) : null;
        return total + (subject ? subject.units : 0);
      }, 0);
    }

    function gradeForSection(sectionId) {
      if (!state.enrollment) return null;
      return db.grades[h.enrollmentKey(state.enrollment.id, sectionId)] || null;
    }

    function renderStudentPanel() {
      var student = state.student;
      if (!student) {
        studentPanel.innerHTML = "";
        return;
      }
      var program = h.findProgram(db, student.programId);
      var prior = h.enrollmentFor(db, student.id, term.id);
      var banner = "";

      if (state.enrollment) {
        banner =
          '<div class="alert alert--info" role="status">' +
          ui.icon("info") +
          "<div>Editing active enrollment <strong>" +
          util.html(state.enrollment.enrollmentNo) +
          "</strong> recorded " +
          util.html(h.formatDate(state.enrollment.enrolledOn, "long")) +
          ". Saved changes update this enrollment record.</div></div>";
      } else if (prior && prior.status !== "Enrolled") {
        banner =
          '<div class="alert alert--warning" role="status">' +
          ui.icon("warning") +
          "<div>This student has a " +
          util.html(prior.status.toLowerCase()) +
          " enrollment (" +
          util.html(prior.enrollmentNo) +
          ") for this term. Saving will create a new active enrollment record.</div></div>";
      } else {
        banner =
          '<div class="alert alert--info" role="status">' +
          ui.icon("info") +
          "<div>This is a new enrollment for " +
          util.html(term.semester + ", AY " + term.schoolYear) +
          ". Select subjects from the available list.</div></div>";
      }

      studentPanel.innerHTML =
        '<div class="profile-summary">' +
        '<span class="profile-monogram" aria-hidden="true">' +
        util.html(
          (student.firstName.charAt(0) + student.lastName.charAt(0)).toUpperCase()
        ) +
        "</span>" +
        "<div>" +
        '<p class="profile-summary__name">' +
        util.html(h.fullName(student)) +
        "</p>" +
        '<p class="profile-summary__meta"><span>' +
        util.html(student.studentNo) +
        "</span><span>" +
        util.html(program ? program.code + " — " + program.name : "—") +
        "</span><span>" +
        ordinalYear(student.yearLevel) +
        "</span></p></div>" +
        '<div class="inline-list" style="margin-left:auto">' +
        ui.statusTag(student.status) +
        "</div></div>" +
        '<div style="padding:14px 18px 0">' +
        banner +
        "</div>";
    }

    function renderAvailable() {
      var student = state.student;
      if (!student) {
        availableContainer.innerHTML = ui.emptyState({
          title: "Select a student",
          message: "Choose a student to see the sections available for enrollment."
        });
        return;
      }

      var query = search.value.trim().toLowerCase();
      var subjectId = subjectFilter.value;

      var sections = termSections(db, term.id).filter(function (section) {
        if (section.programId !== "ALL" && section.programId !== student.programId) return false;
        if (subjectId && section.subjectId !== subjectId) return false;
        if (query) {
          var subject = h.findSubject(db, section.subjectId);
          var instructor = h.findInstructor(db, section.instructorId);
          var haystack = (
            section.code +
            " " +
            (subject ? subject.code + " " + subject.title : "") +
            " " +
            h.instructorName(instructor)
          ).toLowerCase();
          if (haystack.indexOf(query) === -1) return false;
        }
        return true;
      });

      if (!sections.length) {
        availableContainer.innerHTML = ui.emptyState({
          title: "No sections available",
          message:
            "No sections in this term match the selected subject or search term. Clear the filters to see all available sections."
        });
        return;
      }

      var rows = sections
        .map(function (section) {
          var subject = h.findSubject(db, section.subjectId);
          var instructor = h.findInstructor(db, section.instructorId);
          var issue = availableSectionIssue(db, student, section, state.selected);
          var slots = h.sectionSlotsLeft(db, section.id);
          var selected = state.selected.indexOf(section.id) !== -1;
          var disabled = Boolean(issue) || state.student.status !== "Active";

          return (
            '<tr class="' +
            (selected ? "is-selected" : "") +
            '">' +
            "<td><span class=\"cell-primary\">" +
            util.html(section.code) +
            "</span>" +
            '<span class="cell-secondary">' +
            util.html(subject ? subject.title : "") +
            "</span>" +
            '<span class="cell-secondary">' +
            util.html(section.room + " · " + (instructor ? h.instructorName(instructor) : "Unassigned")) +
            "</span></td>" +
            "<td>" +
            h
              .scheduleText(section)
              .split("; ")
              .map(function (group) {
                var parts = group.split(" · ");
                var days = parts.shift();
                return (
                  '<span class="cell-primary">' +
                  util.html(days) +
                  "</span>" +
                  (parts.length
                    ? '<span class="cell-secondary nowrap">' + util.html(parts.join(" · ")) + "</span>"
                    : "")
                );
              })
              .join("") +
            "</td>" +
            '<td class="is-numeric">' +
            subject.units +
            "</td>" +
            '<td class="is-numeric">' +
            slots +
            " / " +
            section.capacity +
            "</td>" +
            "<td>" +
            (selected
              ? ui.statusTag("Selected", "info")
              : issue
                ? '<span class="text-muted">' + util.html(issue) + "</span>"
                : ui.statusTag("Open", "success")) +
            "</td>" +
            '<td class="is-actions">' +
            (selected
              ? '<button type="button" class="link-btn link-btn--danger" data-remove-section="' +
                util.html(section.id) +
                '">Remove</button>'
              : '<button type="button" class="link-btn" data-add-section="' +
                util.html(section.id) +
                '"' +
                (disabled ? " disabled" : "") +
                ">Add subject</button>") +
            "</td></tr>"
          );
        })
        .join("");

      availableContainer.innerHTML =
        '<div class="table-wrap"><table class="data-table" style="min-width:600px">' +
        '<caption class="sr-only">Sections available for enrollment</caption>' +
        '<thead><tr><th scope="col">Section and subject</th>' +
        '<th scope="col">Schedule</th><th scope="col" class="is-numeric">Units</th>' +
        '<th scope="col" class="is-numeric">Slots left</th><th scope="col">Eligibility</th>' +
        '<th scope="col">Action</th></tr></thead><tbody>' +
        rows +
        "</tbody></table></div>";
    }

    function renderSelected() {
      var student = state.student;
      if (!student || !state.selected.length) {
        selectedContainer.innerHTML = ui.emptyState({
          title: "No subjects selected",
          message:
            "Add subjects from the available list. The enrollment summary updates as you build the schedule.",
          compact: true
        });
        unitsLabel.innerHTML = "<span>Total units</span><strong>0</strong>";
        if (saveButton) saveButton.disabled = true;
        return;
      }

      var rows = state.selected
        .map(function (id) {
          var section = h.findSection(db, id);
          if (!section) return "";
          var subject = h.findSubject(db, section.subjectId);
          var instructor = h.findInstructor(db, section.instructorId);
          var grade = gradeForSection(section.id);
          var locked = grade && grade.status === "submitted";
          return (
            '<div class="subject-row">' +
            "<div>" +
            '<p class="subject-row__title">' +
            util.html(subject ? subject.code + " — " + subject.title : section.code) +
            "</p>" +
            '<p class="subject-row__code">' +
            util.html(section.code + " · " + section.room) +
            "</p>" +
            '<p class="subject-row__meta"><span>' +
            util.html(h.scheduleText(section)) +
            "</span><span>" +
            util.html(instructor ? h.instructorName(instructor) : "Unassigned") +
            "</span>" +
            (locked ? "<span>Submitted grade cannot be removed</span>" : "") +
            "</p></div>" +
            '<div class="subject-row__units"><strong>' +
            (subject ? subject.units : 0) +
            "</strong> units<br>" +
            (locked
              ? ""
              : '<button type="button" class="link-btn link-btn--danger" data-remove-section="' +
                util.html(section.id) +
                '">Remove</button>') +
            "</div></div>"
          );
        })
        .join("");

      selectedContainer.innerHTML = '<div class="subject-list">' + rows + "</div>";
      unitsLabel.innerHTML =
        "<span>Total units</span><strong>" + selectedUnits() + " / " + h.MAX_UNITS + "</strong>";
      if (saveButton) {
        saveButton.disabled =
          state.student.status !== "Active" || state.selected.length === 0;
      }
    }

    function refreshAvailableFilterOptions() {
      var subjects = {};
      termSections(db, term.id).forEach(function (section) {
        if (state.student && section.programId !== "ALL" && section.programId !== state.student.programId) return;
        var subject = h.findSubject(db, section.subjectId);
        if (subject) subjects[subject.id] = subject;
      });
      var list = Object.keys(subjects)
        .map(function (id) {
          return subjects[id];
        })
        .sort(function (a, b) {
          return a.code.localeCompare(b.code);
        });
      subjectFilter.innerHTML =
        '<option value="">All subjects</option>' +
        list
          .map(function (subject) {
            return (
              '<option value="' +
              util.html(subject.id) +
              '">' +
              util.html(subject.code + " — " + subject.title) +
              "</option>"
            );
          })
          .join("");
      subjectFilter.value = "";
    }

    function renderAll() {
      renderStudentPanel();
      refreshAvailableFilterOptions();
      renderAvailable();
      renderSelected();
      showAlert("", "info");
    }

    function addSection(sectionId) {
      var section = h.findSection(db, sectionId);
      if (!section || !state.student) return;
      if (state.student.status !== "Active") {
        showAlert("Only active students can be enrolled. Update the student status first.", "error");
        return;
      }
      var issue = availableSectionIssue(db, state.student, section, state.selected);
      if (issue) {
        showAlert("This section cannot be added: " + util.html(issue) + ".", "error");
        return;
      }
      state.selected.push(sectionId);
      renderAvailable();
      renderSelected();
      showAlert(
        util.html(h.findSubject(db, section.subjectId).code) +
          " added. Review the summary before saving the enrollment.",
        "success"
      );
    }

    function removeSelected(sectionId) {
      var grade = gradeForSection(sectionId);
      if (grade && grade.status === "submitted") {
        showAlert(
          "This subject already has a submitted grade and cannot be removed. Contact the Registrar if a correction is required.",
          "error"
        );
        return;
      }
      state.selected = state.selected.filter(function (id) {
        return id !== sectionId;
      });
      renderAvailable();
      renderSelected();
      showAlert("", "info");
    }

    availableContainer.addEventListener("click", function (event) {
      var add = event.target.closest("[data-add-section]");
      if (add) {
        addSection(add.getAttribute("data-add-section"));
        return;
      }
      var remove = event.target.closest("[data-remove-section]");
      if (remove) removeSelected(remove.getAttribute("data-remove-section"));
    });

    selectedContainer.addEventListener("click", function (event) {
      var remove = event.target.closest("[data-remove-section]");
      if (remove) removeSelected(remove.getAttribute("data-remove-section"));
    });

    studentSelect.addEventListener("change", function () {
      util.setQuery("student", studentSelect.value);
      loadStudent();
    });

    search.addEventListener("input", util.debounce(renderAvailable, 160));
    subjectFilter.addEventListener("change", renderAvailable);

    if (resetButton) {
      resetButton.addEventListener("click", function () {
        loadStudent();
        ui.toast("Unsaved changes cleared.", "info");
      });
    }

    if (saveButton) {
      saveButton.addEventListener("click", function () {
        var student = state.student;
        if (!student) return;
        if (student.status !== "Active") {
          showAlert("Only active students can be enrolled.", "error");
          return;
        }
        if (!state.selected.length) {
          showAlert("Select at least one subject before saving the enrollment.", "error");
          return;
        }
        if (selectedUnits() > h.MAX_UNITS) {
          showAlert("The selected subjects exceed the maximum of " + h.MAX_UNITS + " units.", "error");
          return;
        }

        var selectedRows = state.selected.map(function (id) {
          var section = h.findSection(db, id);
          var subject = section ? h.findSubject(db, section.subjectId) : null;
          return { section: section, subject: subject };
        });

        ui.confirm({
          title: state.enrollment ? "Save enrollment changes?" : "Create this enrollment?",
          message:
            (state.enrollment
              ? "Update enrollment " + util.html(state.enrollment.enrollmentNo) + " for "
              : "Create a new enrollment for ") +
            util.html(h.fullName(student)) +
            " in " +
            util.html(term.semester + ", AY " + term.schoolYear) +
            "?",
          details:
            selectedRows.length +
            " " +
            util.plural(selectedRows.length, "subject") +
            " · " +
            selectedUnits() +
            " units<br>" +
            selectedRows
              .map(function (row) {
                return (
                  util.html(row.subject.code) +
                  " (" +
                  util.html(row.section.code) +
                  ")"
                );
              })
              .join(" · "),
          confirmLabel: state.enrollment ? "Save changes" : "Create enrollment"
        }).then(function (confirmed) {
          if (!confirmed) return;

          var restore = ui.buttonLoading(saveButton, "Saving enrollment…");
          window.setTimeout(function () {
            var enrollment = state.enrollment;
            if (!enrollment) {
              enrollment = h.emptyEnrollment(db, student.id, term.id);
              enrollment.enrolledBy = "U-ADMIN-1";
              db.enrollments.push(enrollment);
              state.enrollment = enrollment;
            }

            enrollment.details.forEach(function (detail) {
              if (state.selected.indexOf(detail.sectionId) !== -1) {
                if (detail.status !== "Enrolled") detail.status = "Enrolled";
              } else if (detail.status === "Enrolled") {
                detail.status = "Dropped";
              }
            });

            state.selected.forEach(function (sectionId) {
              var existing = enrollment.details.find(function (detail) {
                return detail.sectionId === sectionId;
              });
              if (!existing) {
                enrollment.details.push({
                  id: h.newId("ED"),
                  sectionId: sectionId,
                  status: "Enrolled"
                });
              }
            });

            SIS.store.save();
            restore();
            loadStudent();
            showAlert(
              "Enrollment " +
                util.html(enrollment.enrollmentNo) +
                " saved with " +
                state.selected.length +
                " " +
                util.plural(state.selected.length, "subject") +
                ".",
              "success"
            );
            ui.toast(
              "Enrollment saved for " + h.fullName(student).split(" ")[0] + " (" + selectedUnits() + " units)."
            );
          }, 380);
        });
      });
    }

    studentSelect.value = students.some(function (student) {
      return student.id === studentSelect.value;
    })
      ? studentSelect.value
      : students.length
        ? students[0].id
        : "";

    if (!students.length) {
      studentSelect.innerHTML = '<option value="">No active students</option>';
      studentSelect.disabled = true;
      studentPanel.innerHTML = ui.emptyState({
        title: "No active students",
        message: "Add or reactivate a student record before creating an enrollment."
      });
      availableContainer.innerHTML = "";
      selectedContainer.innerHTML = "";
      if (saveButton) saveButton.disabled = true;
      return;
    }

    loadStudent();
  }

  /* ------------------------------------------------------------------------
     User accounts
     ------------------------------------------------------------------------ */

  function activeAdminCount(db) {
    return db.users.filter(function (user) {
      return user.role === "admin" && user.isActive;
    }).length;
  }

  function linkedRecordFor(db, role, linkedId) {
    if (role === "student") return h.findStudent(db, linkedId);
    if (role === "instructor") return h.findInstructor(db, linkedId);
    return null;
  }

  function initUsers(context) {
    var db = SIS.store.get();
    var search = document.getElementById("user-search");
    var roleFilter = document.getElementById("user-role");
    var statusFilter = document.getElementById("user-status");
    var tableContainer = document.getElementById("users-table");
    var addButton = document.getElementById("add-user");

    roleFilter.innerHTML =
      '<option value="">All roles</option>' +
      ["admin", "instructor", "student"]
        .map(function (role) {
          return '<option value="' + role + '">' + SIS.roles.label(role) + "</option>";
        })
        .join("");

    statusFilter.innerHTML =
      '<option value="">All statuses</option>' +
      '<option value="active">Active</option>' +
      '<option value="inactive">Inactive</option>';

    var table = new ui.DataTable(tableContainer, {
      pageSize: 10,
      itemLabel: "accounts",
      defaultSort: { key: "displayName", dir: "asc" },
      caption: "User accounts",
      minWidth: "920px",
      empty: {
        title: "No user accounts match these filters",
        message: "Change the filter or create a new account.",
        actionLabel: "Clear filters",
        action: function () {
          search.value = "";
          roleFilter.value = "";
          statusFilter.value = "";
          refresh();
        }
      },
      columns: [
        {
          key: "displayName",
          label: "Account holder",
          render: function (row) {
            return (
              '<span class="cell-primary">' +
              util.html(row.displayName) +
              '</span><span class="cell-secondary">' +
              util.html(row.email) +
              "</span>"
            );
          }
        },
        {
          key: "role",
          label: "Role",
          sortValue: function (row) {
            return SIS.roles.label(row.role);
          },
          render: function (row) {
            return util.html(SIS.roles.label(row.role));
          }
        },
        {
          key: "linked",
          label: "Linked record",
          sortable: false,
          render: function (row) {
            if (row.role === "admin") return '<span class="text-muted">Not linked</span>';
            var record = linkedRecordFor(db, row.role, row.linkedId);
            if (!record) return '<span class="text-muted">Record missing</span>';
            return row.role === "student"
              ? util.html(record.studentNo + " · " + h.fullName(record))
              : util.html(record.employeeNo + " · " + h.instructorName(record));
          }
        },
        {
          key: "isActive",
          label: "Status",
          sortValue: function (row) {
            return row.isActive ? 1 : 0;
          },
          render: function (row) {
            var label = row.isActive ? "Active" : "Inactive";
            return ui.statusTag(label, row.isActive ? "success" : "neutral");
          }
        },
        {
          key: "lastLogin",
          label: "Last sign-in",
          render: function (row) {
            if (!row.lastLogin || row.lastLogin === "—") {
              return '<span class="text-muted">Never</span>';
            }
            return util.html(row.lastLogin);
          }
        },
        {
          key: "actions",
          label: "Actions",
          sortable: false,
          render: function (row) {
            var isSelf = context.user.id === row.id;
            return actionMenu([
              { label: "Edit account", action: "edit", id: row.id },
              {
                label: "Reset password",
                action: "reset",
                id: row.id,
                disabled: isSelf,
                title: isSelf ? "Use Change password to update your own password." : ""
              },
              {
                label: row.isActive ? "Deactivate account" : "Activate account",
                action: "toggle",
                id: row.id,
                danger: row.isActive,
                disabled: isSelf,
                title: isSelf ? "You cannot deactivate the account you are signed in with." : ""
              }
            ]);
          }
        }
      ]
    });

    function filtered() {
      var query = search.value.trim().toLowerCase();
      var role = roleFilter.value;
      var status = statusFilter.value;
      return db.users.filter(function (user) {
        if (role && user.role !== role) return false;
        if (status === "active" && !user.isActive) return false;
        if (status === "inactive" && user.isActive) return false;
        if (query) {
          var haystack = (user.displayName + " " + user.email + " " + user.position).toLowerCase();
          if (haystack.indexOf(query) === -1) return false;
        }
        return true;
      });
    }

    function refresh() {
      table.setRows(filtered());
    }

    search.addEventListener("input", util.debounce(refresh, 160));
    roleFilter.addEventListener("change", refresh);
    statusFilter.addEventListener("change", refresh);

    if (addButton) {
      addButton.addEventListener("click", function () {
        openUserForm(db, null, context, refresh);
      });
    }

    wireActions(tableContainer, function (action, data) {
      var user = db.users.find(function (item) {
        return item.id === data.id;
      });
      if (!user) return;

      if (action === "edit") {
        openUserForm(db, user, context, refresh);
        return;
      }

      if (action === "reset") {
        if (user.id === context.user.id) {
          ui.toast("Use Change password to update your own password.", "info");
          return;
        }
        ui.confirm({
          title: "Reset password?",
          message:
            "Generate a new temporary password for " +
            util.html(user.displayName) +
            " (" +
            util.html(user.email) +
            ")? Their current password will stop working.",
          confirmLabel: "Reset password"
        }).then(function (confirmed) {
          if (!confirmed) return;
          var password = generatePassword(
            user.role === "student" ? "Student" : user.role === "instructor" ? "Faculty" : "Admin"
          );
          user.password = password;
          SIS.store.save();
          refresh();
          openCredentials({
            title: "Temporary password",
            email: user.email,
            password: password,
            note: "The account holder should change this password after signing in."
          });
          ui.toast("Password reset.");
        });
        return;
      }

      if (action === "toggle") {
        if (user.id === context.user.id) {
          ui.toast("You cannot deactivate the account you are signed in with.", "error");
          return;
        }
        if (user.role === "admin" && user.isActive && activeAdminCount(db) <= 1) {
          ui.toast("At least one active administrator account is required.", "error");
          return;
        }
        ui.confirm({
          title: user.isActive ? "Deactivate account?" : "Activate account?",
          message: user.isActive
            ? "Deactivate the account for " +
              util.html(user.displayName) +
              "? They will no longer be able to sign in, but their records remain."
            : "Activate the account for " + util.html(user.displayName) + "?",
          confirmLabel: user.isActive ? "Deactivate account" : "Activate account",
          tone: user.isActive ? "danger" : "primary"
        }).then(function (confirmed) {
          if (!confirmed) return;
          user.isActive = !user.isActive;
          SIS.store.save();
          refresh();
          ui.toast("Account " + (user.isActive ? "activated." : "deactivated."));
        });
      }
    });

    refresh();
  }

  function openUserForm(db, user, context, onSaved) {
    var isEdit = Boolean(user);
    var role = isEdit ? user.role : "student";

    function linkedOptions(currentRole, selectedId) {
      if (currentRole === "admin") return "";

      var pool =
        currentRole === "student"
          ? db.students.slice().sort(function (a, b) {
              return h.fullName(a).localeCompare(h.fullName(b));
            })
          : db.instructors.slice().sort(function (a, b) {
              return h.instructorName(a).localeCompare(h.instructorName(b));
            });

      var options = pool.filter(function (record) {
        var linkedUser = db.users.find(function (item) {
          return item.linkedId === record.id && item.role === currentRole;
        });
        return !linkedUser || linkedUser.id === (isEdit ? user.id : "");
      });

      if (!options.length) {
        return '<option value="">No available records</option>';
      }

      return (
        '<option value="">Select a record</option>' +
        options
          .map(function (record) {
            var label =
              currentRole === "student"
                ? record.studentNo + " — " + h.fullName(record)
                : record.employeeNo + " — " + h.instructorName(record);
            return (
              '<option value="' + util.html(record.id) + '"' +
              util.selected(selectedId || "", record.id) +
              ">" +
              util.html(label) +
              "</option>"
            );
          })
          .join("")
      );
    }

    ui.openModal({
      title: isEdit ? "Edit user account" : "Create user account",
      subtitle: isEdit
        ? "Update account details. Use Reset password to issue a new password."
        : "Account holders sign in with the email address and temporary password.",
      body:
        '<form id="user-form" novalidate><div class="form-grid">' +
        '<div class="field"><label for="user-display-name">Display name</label>' +
        '<input class="input" id="user-display-name" name="displayName" value="' +
        util.html(isEdit ? user.displayName : "") +
        '" required autocomplete="name"></div>' +
        '<div class="field"><label for="user-email">Email address</label>' +
        '<input class="input" id="user-email" name="email" type="email" value="' +
        util.html(isEdit ? user.email : "") +
        '" required autocomplete="email"></div>' +
        '<div class="field"><label for="user-role">Role</label>' +
        '<select class="select" id="user-role" name="role">' +
        ["admin", "instructor", "student"]
          .map(function (value) {
            return (
              '<option value="' + value + '"' +
              util.selected(role, value) +
              ">" +
              SIS.roles.label(value) +
              "</option>"
            );
          })
          .join("") +
        "</select></div>" +
        '<div class="field" id="user-linked-field"><label for="user-linked">Linked record</label>' +
        '<select class="select" id="user-linked" name="linkedId">' +
        linkedOptions(role, isEdit ? user.linkedId : "") +
        "</select>" +
        '<p class="field__hint" id="user-linked-hint">Student and instructor accounts must link to an existing record.</p></div>' +
        '<div class="field field--full"><label class="check"><input type="checkbox" name="isActive"' +
        (isEdit ? (user.isActive ? " checked" : "") : " checked") +
        "> Account is active</label>" +
        (isEdit
          ? ""
          : '<p class="field__hint">A temporary password is generated automatically and shown once after the account is created.</p>') +
        "</div></div></form>",
      footer:
        '<button type="button" class="btn btn--secondary" data-modal-close>Cancel</button>' +
        '<button type="submit" class="btn btn--primary" form="user-form" id="user-save">' +
        (isEdit ? "Save changes" : "Create account") +
        "</button>",
      onMount: function (dialog) {
        var form = dialog.querySelector("#user-form");
        var roleSelect = dialog.querySelector("#user-role");
        var linkedField = dialog.querySelector("#user-linked-field");
        var linkedSelect = dialog.querySelector("#user-linked");
        var nameInput = dialog.querySelector("#user-display-name");
        var saveButton = dialog.querySelector("#user-save");

        function paintLinked(selectedId) {
          var value = roleSelect.value;
          if (value === "admin") {
            linkedField.hidden = true;
            linkedSelect.innerHTML = "";
            linkedSelect.removeAttribute("required");
            return;
          }
          linkedField.hidden = false;
          linkedSelect.innerHTML = linkedOptions(value, selectedId || "");
          linkedSelect.setAttribute("required", "required");
        }

        roleSelect.addEventListener("change", function () {
          paintLinked("");
          if (!nameInput.value) nameInput.focus();
        });

        linkedSelect.addEventListener("change", function () {
          var record = linkedRecordFor(db, roleSelect.value, linkedSelect.value);
          if (!record) return;
          nameInput.value =
            roleSelect.value === "student" ? h.fullName(record) : h.instructorName(record);
          ui.clearFieldError(nameInput);
        });

        form.addEventListener("submit", function (event) {
          event.preventDefault();
          var values = ui.formValues(form);
          var duplicateEmail = db.users.find(function (item) {
            return (
              item.email.toLowerCase() === values.email.trim().toLowerCase() &&
              item.id !== (isEdit ? user.id : "")
            );
          });
          var linkedOwner = values.linkedId
            ? db.users.find(function (item) {
                return (
                  item.linkedId === values.linkedId &&
                  item.role === values.role &&
                  item.id !== (isEdit ? user.id : "")
                );
              })
            : null;

          var valid = ui.validateForm(form, {
            displayName: { required: true, requiredMessage: "Enter the display name." },
            email: {
              required: true,
              email: true,
              requiredMessage: "Enter the email address.",
              validate: function () {
                return duplicateEmail ? "This email address is already used by another account." : true;
              }
            },
            role: { required: true },
            linkedId: {
              validate: function (value) {
                if (values.role === "admin") return true;
                if (!value) return "Select the record this account belongs to.";
                if (!linkedRecordFor(db, values.role, value)) return "The selected record no longer exists.";
                if (linkedOwner) return "This record is already linked to another account.";
                return true;
              }
            }
          });

          if (!valid) return;

          var restore = ui.buttonLoading(saveButton, "Saving account…");
          window.setTimeout(function () {
            var generatedPassword = null;
            var record;
            if (isEdit) {
              record = user;
            } else {
              generatedPassword = generatePassword(
                values.role === "student" ? "Student" : values.role === "instructor" ? "Faculty" : "Admin"
              );
              record = {
                id: h.newId("U"),
                password: generatedPassword,
                createdAt: h.DEMO_TODAY,
                lastLogin: "—"
              };
              db.users.push(record);
            }

            record.displayName = values.displayName.trim();
            record.email = values.email.trim();
            record.role = values.role;
            record.linkedId = values.role === "admin" ? null : values.linkedId;
            record.position =
              values.role === "admin"
                ? record.position || "Registrar staff"
                : values.role === "instructor"
                  ? "Instructor"
                  : "Student";
            record.isActive = values.isActive;

            SIS.store.save();
            restore();
            ui.closeModal(dialog);
            if (typeof onSaved === "function") onSaved();
            ui.toast(isEdit ? "User account updated." : "User account created.");
            if (generatedPassword) {
              openCredentials({
                title: "User account created",
                email: record.email,
                password: generatedPassword,
                note: "Share this temporary password once. The account holder should change it after signing in."
              });
            }
          }, 340);
        });
      }
    });
  }

  /* ------------------------------------------------------------------------
     Reports
     ------------------------------------------------------------------------ */

  var reportTitles = {
    "enrollment-summary": "Enrollment Summary by Term",
    "class-list": "Class List per Section",
    "attendance-summary": "Attendance Summary per Section",
    "grade-sheet": "Grade Sheet per Section"
  };

  function csvCell(value) {
    var text = value === null || value === undefined ? "" : String(value);
    if (/[",\n]/.test(text)) {
      return '"' + text.replace(/"/g, '""') + '"';
    }
    return text;
  }

  function csvText(headers, rows) {
    return [headers.join(",")]
      .concat(
        rows.map(function (row) {
          return row.map(csvCell).join(",");
        })
      )
      .join("\r\n");
  }

  function reportHeader(db, title, params) {
    return (
      '<div class="report-doc__head">' +
      "<div>" +
      '<p class="report-doc__school">' +
      util.html(db.school.name) +
      "</p>" +
      '<p class="report-doc__office">' +
      util.html(db.school.office) +
      " · " +
      util.html(db.school.address) +
      "</p></div>" +
      '<div class="report-doc__meta">Generated ' +
      util.html(h.formatDate(h.DEMO_TODAY, "long")) +
      "<br>Front-end prototype · Sample data</div></div>" +
      '<h2 class="report-doc__title">' +
      util.html(title) +
      "</h2>" +
      '<div class="report-doc__params">' +
      params +
      "</div>"
    );
  }

  function reportFooter() {
    return (
      '<div class="report-doc__foot">' +
      '<div class="inline-note" style="max-width:380px">This report is generated from fictional sample data for the IT13 front-end prototype. It is not an official school document.</div>' +
      '<div class="report-signature">Prepared by the Office of the Registrar</div>' +
      "</div>"
    );
  }

  function initReports() {
    var db = SIS.store.get();
    var term = activeTerm(db);
    var typeSelect = document.getElementById("report-type");
    var termSelect = document.getElementById("report-term");
    var sectionField = document.getElementById("report-section-field");
    var sectionSelect = document.getElementById("report-section");
    var programField = document.getElementById("report-program-field");
    var programSelect = document.getElementById("report-program");
    var generateButton = document.getElementById("report-generate");
    var printButton = document.getElementById("report-print");
    var exportButton = document.getElementById("report-export");
    var output = document.getElementById("report-output");

    if (!typeSelect || !output) return;

    var currentExport = null;

    termSelect.innerHTML = db.terms
      .slice()
      .sort(function (a, b) {
        return b.startDate.localeCompare(a.startDate);
      })
      .map(function (item) {
        return (
          '<option value="' + util.html(item.id) + '"' +
          util.selected(term ? term.id : "", item.id) +
          ">" +
          util.html(item.semester + " · AY " + item.schoolYear) +
          (item.isActive ? " · Active" : "") +
          "</option>"
        );
      })
      .join("");

    programSelect.innerHTML =
      '<option value="">All programs</option>' +
      db.programs
        .map(function (program) {
          return (
            '<option value="' + util.html(program.id) + '">' +
            util.html(program.code + " — " + program.name) +
            "</option>"
          );
        })
        .join("");

    function populateSections() {
      var termId = termSelect.value;
      var sections = termSections(db, termId);
      var previous = sectionSelect.value;
      sectionSelect.innerHTML = sections
        .map(function (section) {
          var subject = h.findSubject(db, section.subjectId);
          return (
            '<option value="' + util.html(section.id) + '">' +
            util.html((subject ? subject.code : "") + " · " + section.code + " — " + section.room) +
            "</option>"
          );
        })
        .join("");
      if (sections.some(function (section) { return section.id === previous; })) {
        sectionSelect.value = previous;
      }
    }

    function syncFields() {
      var type = typeSelect.value;
      var needsSection = type !== "enrollment-summary";
      sectionField.hidden = !needsSection;
      programField.hidden = needsSection;
    }

    function placeholder(title, message) {
      output.innerHTML =
        '<div class="report-placeholder">' +
        ui.emptyState({ title: title, message: message }) +
        "</div>";
      currentExport = null;
      if (printButton) printButton.disabled = true;
      if (exportButton) exportButton.disabled = true;
    }

    function buildEnrollmentSummary() {
      var termId = termSelect.value;
      var termRecord = h.findTerm(db, termId);
      var programId = programSelect.value;
      var program = programId ? h.findProgram(db, programId) : null;
      var enrollments = db.enrollments.filter(function (enrollment) {
        if (enrollment.termId !== termId || enrollment.status !== "Enrolled") return false;
        if (!programId) return true;
        var student = h.findStudent(db, enrollment.studentId);
        return student && student.programId === programId;
      });

      var sections = termSections(db, termId).filter(function (section) {
        if (!programId) return true;
        if (section.programId === programId) return true;
        return h.sectionRoster(db, section.id).some(function (entry) {
          return entry.student.programId === programId;
        });
      });

      var totalUnits = enrollments.reduce(function (total, enrollment) {
        return total + h.enrollmentUnits(db, enrollment);
      }, 0);
      var totalSubjects = enrollments.reduce(function (total, enrollment) {
        return total + h.sectionDetails(db, enrollment).length;
      }, 0);
      var studentCount = enrollments.length;
      var averageUnits = studentCount ? Math.round((totalUnits / studentCount) * 10) / 10 : 0;

      var programRows = db.programs
        .map(function (item) {
          var rows = enrollments.filter(function (enrollment) {
            var student = h.findStudent(db, enrollment.studentId);
            return student && student.programId === item.id;
          });
          var units = rows.reduce(function (total, enrollment) {
            return total + h.enrollmentUnits(db, enrollment);
          }, 0);
          var subjects = rows.reduce(function (total, enrollment) {
            return total + h.sectionDetails(db, enrollment).length;
          }, 0);
          return {
            program: item,
            students: rows.length,
            subjects: subjects,
            units: units,
            average: rows.length ? Math.round((units / rows.length) * 10) / 10 : 0
          };
        })
        .filter(function (row) {
          return row.students > 0;
        })
        .sort(function (a, b) {
          return a.program.code.localeCompare(b.program.code);
        });

      var programTable = ui.simpleTable({
        rows: programRows,
        minWidth: "600px",
        empty: {
          title: "No enrolled students",
          message: "There are no active enrollments for the selected term and program."
        },
        columns: [
          {
            label: "Program",
            render: function (row) {
              return (
                '<span class="cell-primary">' +
                util.html(row.program.code) +
                '</span><span class="cell-secondary">' +
                util.html(row.program.name) +
                "</span>"
              );
            }
          },
          { label: "Students", align: "right", render: function (row) { return row.students; } },
          { label: "Subjects", align: "right", render: function (row) { return row.subjects; } },
          { label: "Units", align: "right", render: function (row) { return row.units; } },
          { label: "Avg. units", align: "right", render: function (row) { return row.average; } }
        ]
      });

      var sectionTable = ui.simpleTable({
        rows: sections,
        minWidth: "640px",
        empty: {
          title: "No sections in this term",
          message: "Sections appear here after they are created for the selected term."
        },
        columns: [
          {
            label: "Section",
            render: function (section) {
              var subject = h.findSubject(db, section.subjectId);
              return (
                '<span class="cell-primary">' +
                util.html(section.code) +
                '</span><span class="cell-secondary">' +
                util.html(subject ? subject.code + " — " + subject.title : "") +
                "</span>"
              );
            }
          },
          {
            label: "Instructor",
            render: function (section) {
              return util.html(h.instructorName(h.findInstructor(db, section.instructorId)));
            }
          },
          {
            label: "Schedule",
            render: function (section) {
              return util.html(h.scheduleText(section));
            }
          },
          {
            label: "Enrolled",
            align: "right",
            render: function (section) {
              return h.sectionEnrolledCount(db, section.id) + " / " + section.capacity;
            }
          },
          {
            label: "Slots left",
            align: "right",
            render: function (section) {
              return h.sectionSlotsLeft(db, section.id);
            }
          }
        ]
      });

      var html =
        '<div class="report-preview print-document">' +
        reportHeader(
          db,
          "Enrollment Summary by Term",
          "<span>Term: <strong>" +
            util.html(termRecord ? termRecord.semester + " · AY " + termRecord.schoolYear : "—") +
            "</strong></span><span>Program: <strong>" +
            util.html(program ? program.code : "All programs") +
            "</strong></span><span>Enrollments: <strong>" +
            studentCount +
            "</strong></span><span>Total units: <strong>" +
            totalUnits +
            "</strong></span><span>Average load: <strong>" +
            averageUnits +
            " units</strong></span>"
        ) +
        '<div class="summary-strip">' +
        "<span>Enrolled students <strong>" + studentCount + "</strong></span>" +
        "<span>Subject enrollments <strong>" + totalSubjects + "</strong></span>" +
        "<span>Sections <strong>" + sections.length + "</strong></span>" +
        "<span>Total units <strong>" + totalUnits + "</strong></span>" +
        "</div>" +
        '<div class="section-head" style="margin-top:18px"><h2 style="font-size:14px">Enrollment by program</h2></div>' +
        programTable +
        '<div class="section-head" style="margin-top:22px"><h2 style="font-size:14px">Section fill rate</h2></div>' +
        sectionTable +
        reportFooter() +
        "</div>";

      currentExport = {
        filename: "enrollment-summary-" + (termRecord ? termRecord.id : "term") + ".csv",
        headers: ["Program", "Program name", "Students", "Subjects", "Units", "Average units"],
        rows: programRows.map(function (row) {
          return [row.program.code, row.program.name, row.students, row.subjects, row.units, row.average];
        })
      };

      return html;
    }

    function reportSection() {
      return h.findSection(db, sectionSelect.value);
    }

    function buildClassList() {
      var section = reportSection();
      if (!section) return null;
      var subject = h.findSubject(db, section.subjectId);
      var instructor = h.findInstructor(db, section.instructorId);
      var termRecord = h.findTerm(db, section.termId);
      var roster = h.sectionRoster(db, section.id);

      var table = ui.simpleTable({
        rows: roster,
        minWidth: "640px",
        empty: {
          title: "No enrolled students",
          message: "This section has no officially enrolled students."
        },
        columns: [
          { label: "Student number", render: function (entry) { return util.html(entry.student.studentNo); } },
          {
            label: "Student name",
            render: function (entry) {
              return (
                '<span class="cell-primary">' +
                util.html(h.fullName(entry.student)) +
                '</span><span class="cell-secondary">' +
                util.html(entry.student.email) +
                "</span>"
              );
            }
          },
          {
            label: "Program / year",
            render: function (entry) {
              return (
                util.html(programCode(db, entry.student.programId)) +
                " · Year " +
                entry.student.yearLevel
              );
            }
          },
          { label: "Enrollment no.", render: function (entry) { return util.html(entry.enrollment.enrollmentNo); } },
          { label: "Status", render: function (entry) { return ui.statusTag(entry.student.status); } }
        ]
      });

      var html =
        '<div class="report-preview print-document">' +
        reportHeader(
          db,
          "Class List per Section",
          "<span>Term: <strong>" +
            util.html(termRecord ? termRecord.semester + " · AY " + termRecord.schoolYear : "—") +
            "</strong></span><span>Section: <strong>" +
            util.html(section.code) +
            "</strong></span><span>Subject: <strong>" +
            util.html(subject ? subject.code + " — " + subject.title : "—") +
            "</strong></span><span>Instructor: <strong>" +
            util.html(h.instructorName(instructor)) +
            "</strong></span><span>Schedule: <strong>" +
            util.html(h.scheduleText(section)) +
            "</strong></span>"
        ) +
        '<div class="summary-strip"><span>Enrolled <strong>' +
        roster.length +
        " / " +
        section.capacity +
        "</strong></span><span>Room <strong>" +
        util.html(section.room) +
        "</strong></span><span>Slots left <strong>" +
        h.sectionSlotsLeft(db, section.id) +
        "</strong></span></div>" +
        table +
        reportFooter() +
        "</div>";

      currentExport = {
        filename: "class-list-" + section.code + ".csv",
        headers: ["Student number", "Student name", "Email", "Program", "Year", "Enrollment number", "Status"],
        rows: roster.map(function (entry) {
          return [
            entry.student.studentNo,
            h.fullName(entry.student),
            entry.student.email,
            programCode(db, entry.student.programId),
            entry.student.yearLevel,
            entry.enrollment.enrollmentNo,
            entry.student.status
          ];
        })
      };

      return html;
    }

    function buildAttendanceSummary() {
      var section = reportSection();
      if (!section) return null;
      var subject = h.findSubject(db, section.subjectId);
      var instructor = h.findInstructor(db, section.instructorId);
      var termRecord = h.findTerm(db, section.termId);
      var roster = h.sectionRoster(db, section.id);
      var dates = h.meetingDates(section, termRecord, h.DEMO_TODAY);

      var rows = roster.map(function (entry) {
        var counts = { Present: 0, Absent: 0, Late: 0, Excused: 0 };
        dates.forEach(function (date) {
          var record = h.attendanceFor(db, entry.detail, entry.student, date);
          if (counts[record.status] !== undefined) counts[record.status] += 1;
        });
        var attended = counts.Present + counts.Late + counts.Excused;
        return {
          student: entry.student,
          counts: counts,
          total: dates.length,
          rate: dates.length ? Math.round((attended / dates.length) * 100) : 0
        };
      });

      var averageRate = rows.length
        ? Math.round(
            rows.reduce(function (total, row) {
              return total + row.rate;
            }, 0) / rows.length
          )
        : 0;

      var table = ui.simpleTable({
        rows: rows,
        minWidth: "640px",
        empty: {
          title: "No attendance to summarise",
          message: "This section has no enrolled students or scheduled meetings yet."
        },
        columns: [
          { label: "Student number", render: function (row) { return util.html(row.student.studentNo); } },
          {
            label: "Student name",
            render: function (row) {
              return (
                '<span class="cell-primary">' +
                util.html(h.fullName(row.student)) +
                '</span><span class="cell-secondary">' +
                util.html(programCode(db, row.student.programId)) +
                "</span>"
              );
            }
          },
          { label: "Meetings", align: "right", render: function (row) { return row.total; } },
          { label: "Present", align: "right", render: function (row) { return row.counts.Present; } },
          { label: "Absent", align: "right", render: function (row) { return row.counts.Absent; } },
          { label: "Late", align: "right", render: function (row) { return row.counts.Late; } },
          { label: "Excused", align: "right", render: function (row) { return row.counts.Excused; } },
          {
            label: "Attendance rate",
            align: "right",
            render: function (row) {
              var tone = row.rate >= 90 ? "success" : row.rate >= 75 ? "warning" : "danger";
              return ui.statusTag(row.rate + "%", tone);
            }
          }
        ]
      });

      var html =
        '<div class="report-preview print-document">' +
        reportHeader(
          db,
          "Attendance Summary per Section",
          "<span>Term: <strong>" +
            util.html(termRecord ? termRecord.semester + " · AY " + termRecord.schoolYear : "—") +
            "</strong></span><span>Section: <strong>" +
            util.html(section.code) +
            "</strong></span><span>Subject: <strong>" +
            util.html(subject ? subject.code + " — " + subject.title : "—") +
            "</strong></span><span>Instructor: <strong>" +
            util.html(h.instructorName(instructor)) +
            "</strong></span><span>Meetings to date: <strong>" +
            dates.length +
            "</strong></span>"
        ) +
        '<div class="summary-strip"><span>Enrolled students <strong>' +
        roster.length +
        "</strong></span><span>Class average attendance <strong>" +
        averageRate +
        "%</strong></span><span>Last meeting <strong>" +
        util.html(dates.length ? h.formatDate(dates[dates.length - 1], "medium") : "—") +
        "</strong></span></div>" +
        table +
        reportFooter() +
        "</div>";

      currentExport = {
        filename: "attendance-summary-" + section.code + ".csv",
        headers: ["Student number", "Student name", "Program", "Meetings", "Present", "Absent", "Late", "Excused", "Attendance rate"],
        rows: rows.map(function (row) {
          return [
            row.student.studentNo,
            h.fullName(row.student),
            programCode(db, row.student.programId),
            row.total,
            row.counts.Present,
            row.counts.Absent,
            row.counts.Late,
            row.counts.Excused,
            row.rate + "%"
          ];
        })
      };

      return html;
    }

    function buildGradeSheet() {
      var section = reportSection();
      if (!section) return null;
      var subject = h.findSubject(db, section.subjectId);
      var instructor = h.findInstructor(db, section.instructorId);
      var termRecord = h.findTerm(db, section.termId);
      var roster = h.sectionRoster(db, section.id);
      var summary = h.classSummary(db, section.id);

      var rows = roster.map(function (entry) {
        var grade = entry.grade;
        var submitted = grade && grade.status === "submitted";
        var rating = submitted ? h.computeFinalRating(grade.midterm, grade.final) : null;
        return {
          student: entry.student,
          grade: grade,
          submitted: submitted,
          rating: rating,
          remarks: h.gradeRemarks(rating)
        };
      });

      var table = ui.simpleTable({
        rows: rows,
        minWidth: "640px",
        empty: {
          title: "No students to grade",
          message: "This section has no officially enrolled students."
        },
        columns: [
          { label: "Student number", render: function (row) { return util.html(row.student.studentNo); } },
          { label: "Student name", render: function (row) { return util.html(h.fullName(row.student)); } },
          {
            label: "Midterm",
            align: "right",
            render: function (row) {
              return row.grade && row.grade.midterm !== null && row.grade.midterm !== undefined
                ? row.grade.midterm
                : "—";
            }
          },
          {
            label: "Final",
            align: "right",
            render: function (row) {
              return row.grade && row.grade.final !== null && row.grade.final !== undefined
                ? row.grade.final
                : "—";
            }
          },
          {
            label: "Final rating",
            align: "right",
            render: function (row) {
              return row.rating === null ? "Pending" : row.rating;
            }
          },
          {
            label: "Equivalent",
            align: "right",
            render: function (row) {
              return row.rating === null ? "—" : h.gradeEquivalent(row.rating).toFixed(2);
            }
          },
          {
            label: "Remarks",
            render: function (row) {
              var tone = row.remarks === "Passed" ? "success" : row.remarks === "Failed" ? "danger" : "warning";
              return ui.statusTag(row.remarks, tone);
            }
          },
          {
            label: "Grade status",
            render: function (row) {
              return ui.statusTag(
                row.submitted ? "Submitted" : row.grade ? "Draft" : "Pending",
                row.submitted ? "success" : "warning"
              );
            }
          }
        ]
      });

      var html =
        '<div class="report-preview print-document">' +
        reportHeader(
          db,
          "Grade Sheet per Section",
          "<span>Term: <strong>" +
            util.html(termRecord ? termRecord.semester + " · AY " + termRecord.schoolYear : "—") +
            "</strong></span><span>Section: <strong>" +
            util.html(section.code) +
            "</strong></span><span>Subject: <strong>" +
            util.html(subject ? subject.code + " — " + subject.title : "—") +
            "</strong></span><span>Instructor: <strong>" +
            util.html(h.instructorName(instructor)) +
            "</strong></span>"
        ) +
        '<div class="summary-strip"><span>Enrolled students <strong>' +
        summary.total +
        "</strong></span><span>Grades encoded <strong>" +
        summary.encoded +
        "</strong></span><span>Class average <strong>" +
        (summary.average === null ? "—" : summary.average.toFixed(2)) +
        "</strong></span><span>Pass rate <strong>" +
        (summary.encoded ? summary.passRate + "%" : "—") +
        "</strong></span></div>" +
        table +
        reportFooter() +
        "</div>";

      currentExport = {
        filename: "grade-sheet-" + section.code + ".csv",
        headers: ["Student number", "Student name", "Midterm", "Final", "Final rating", "Equivalent", "Remarks", "Grade status"],
        rows: rows.map(function (row) {
          return [
            row.student.studentNo,
            h.fullName(row.student),
            row.grade && row.grade.midterm !== null && row.grade.midterm !== undefined ? row.grade.midterm : "",
            row.grade && row.grade.final !== null && row.grade.final !== undefined ? row.grade.final : "",
            row.rating === null ? "Pending" : row.rating,
            row.rating === null ? "" : h.gradeEquivalent(row.rating).toFixed(2),
            row.remarks,
            row.submitted ? "Submitted" : row.grade ? "Draft" : "Pending"
          ];
        })
      };

      return html;
    }

    function generate() {
      syncFields();
      var type = typeSelect.value;
      var html = null;

      if (type === "enrollment-summary") html = buildEnrollmentSummary();
      else if (type === "class-list") html = buildClassList();
      else if (type === "attendance-summary") html = buildAttendanceSummary();
      else if (type === "grade-sheet") html = buildGradeSheet();

      if (!html) {
        placeholder(
          "Select a section",
          "Choose an academic term and section to generate this report. Sections with no records still produce an empty report."
        );
        return;
      }

      output.innerHTML = html;
      if (printButton) printButton.disabled = false;
      if (exportButton) exportButton.disabled = !currentExport;
    }

    typeSelect.addEventListener("change", generate);
    termSelect.addEventListener("change", function () {
      populateSections();
      generate();
    });
    sectionSelect.addEventListener("change", generate);
    programSelect.addEventListener("change", generate);
    if (generateButton) generateButton.addEventListener("click", generate);

    if (printButton) {
      printButton.addEventListener("click", function () {
        if (printButton.disabled) return;
        ui.printPage();
      });
    }

    if (exportButton) {
      exportButton.addEventListener("click", function () {
        if (!currentExport || exportButton.disabled) return;
        util.downloadText(
          currentExport.filename,
          csvText(currentExport.headers, currentExport.rows),
          "text/csv;charset=utf-8"
        );
        ui.toast("Report downloaded as CSV.");
      });
    }

    populateSections();
    syncFields();
    generate();
  }

  /* ------------------------------------------------------------------------
     Register pages
     ------------------------------------------------------------------------ */

  SIS.pages["admin:dashboard"] = initDashboard;
  SIS.pages["admin:students"] = initStudents;
  SIS.pages["admin:academic-records"] = initAcademicRecords;
  SIS.pages["admin:programs"] = initPrograms;
  SIS.pages["admin:subjects"] = initSubjects;
  SIS.pages["admin:instructors"] = initInstructors;
  SIS.pages["admin:terms"] = initTerms;
  SIS.pages["admin:sections"] = initSections;
  SIS.pages["admin:enrollments"] = initEnrollments;
  SIS.pages["admin:enrollment-entry"] = initEnrollmentEntry;
  SIS.pages["admin:attendance"] = function (context) {
    var db = SIS.store.get();
    var term = activeTerm(db);
    SIS.classwork.initAttendance(
      { db: db, user: context.user },
      {
        sections: termSections(db, term.id),
        emptyMessage: "Create sections for the active term before recording attendance."
      }
    );
  };
  SIS.pages["admin:grades"] = function (context) {
    var db = SIS.store.get();
    var term = activeTerm(db);
    SIS.classwork.initGrades(
      { db: db, user: context.user },
      {
        sections: termSections(db, term.id),
        canReopen: true,
        emptyMessage: "Create sections for the active term before encoding grades."
      }
    );
  };
  SIS.pages["admin:users"] = initUsers;
  SIS.pages["admin:reports"] = initReports;
})();
