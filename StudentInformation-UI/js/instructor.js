/* ==========================================================================
   Instructor pages: dashboard, own sections, schedules, attendance, grades
   ========================================================================== */

(function () {
  "use strict";

  var SIS = (window.SIS = window.SIS || {});
  var util = SIS.util;
  var h = SIS.mock.helpers;
  var ui = SIS.ui;

  function ownSections(context) {
    var db = SIS.store.get();
    var term = h.activeTerm(db);
    if (!context.profile.instructor || !term) return [];
    return h.sectionsForInstructor(db, context.profile.instructor.id, term.id);
  }

  function sectionRowMeta(db, section) {
    var subject = h.findSubject(db, section.subjectId);
    return {
      subject: subject,
      instructor: h.findInstructor(db, section.instructorId),
      roster: h.sectionEnrolledCount(db, section.id)
    };
  }

  function rosterModal(context, section) {
    var db = SIS.store.get();
    var subject = h.findSubject(db, section.subjectId);
    var roster = h.sectionRoster(db, section.id);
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
        minWidth: "620px",
        empty: {
          title: "No enrolled students",
          message: "Officially enrolled students will appear on this roster."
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
                util.html(entry.student.email) +
                "</span>"
              );
            }
          },
          {
            label: "Program / year",
            render: function (entry) {
              var program = h.findProgram(db, entry.student.programId);
              return util.html((program ? program.code : "—") + " · Year " + entry.student.yearLevel);
            }
          },
          {
            label: "Grade",
            render: function (entry) {
              if (!entry.grade || entry.grade.status !== "submitted") {
                return ui.statusTag("Pending", "warning");
              }
              return ui.statusTag("Submitted", "success");
            }
          }
        ]
      }),
      footer:
        '<a class="btn btn--secondary" href="attendance.html?section=' +
        encodeURIComponent(section.id) +
        '">Attendance</a>' +
        '<a class="btn btn--primary" href="grades.html?section=' +
        encodeURIComponent(section.id) +
        '">Grades</a>'
    });
  }

  function initDashboard(context) {
    var db = SIS.store.get();
    var term = h.activeTerm(db);
    var instructor = context.profile.instructor;

    if (!instructor || !term) {
      var summary = document.getElementById("instructor-summary");
      if (summary) {
        summary.innerHTML = ui.emptyState({
          title: "Instructor record not available",
          message:
            "This account is not linked to an instructor record. Contact the Registrar's Office to link it."
        });
      }
      return;
    }

    var sections = h.sectionsForInstructor(db, instructor.id, term.id);
    var students = sections.reduce(function (total, section) {
      return total + h.sectionEnrolledCount(db, section.id);
    }, 0);
    var pending = h.pendingGradesForInstructor(db, instructor.id, term.id);
    var pendingEntries = pending.reduce(function (total, row) {
      return total + row.pending;
    }, 0);

    var heading = document.getElementById("welcome-heading");
    if (heading) {
      heading.textContent = "Good day, " + instructor.firstName + ".";
    }

    var meta = document.getElementById("welcome-meta");
    if (meta) {
      meta.innerHTML =
        "<span>Employee no. <strong>" +
        util.html(instructor.employeeNo) +
        "</strong></span><span>" +
        util.html(term.semester + " · AY " + term.schoolYear) +
        "</span><span>Today is <strong>" +
        util.html(h.formatDate(h.DEMO_TODAY, "long")) +
        "</strong></span>";
    }

    var summary = document.getElementById("instructor-summary");
    if (summary) {
      summary.innerHTML =
        '<div class="summary-strip">' +
        "<span>Active sections <strong>" + sections.length + "</strong></span>" +
        "<span>Students <strong>" + students + "</strong></span>" +
        "<span>Grade entries pending <strong>" + pendingEntries + "</strong></span>" +
        "<span>Classes today <strong>" + h.todayClasses(db, instructor.id).length + "</strong></span>" +
        "</div>";
    }

    var today = h.todayClasses(db, instructor.id);
    var todayContainer = document.getElementById("instructor-today");
    if (todayContainer) {
      if (!today.length) {
        todayContainer.innerHTML = ui.emptyState({
          title: "No classes today",
          message: "Your next scheduled classes are listed under My sections and Class schedules."
        });
      } else {
        todayContainer.innerHTML =
          '<div class="today-list">' +
          today
            .map(function (item) {
              return (
                '<div class="today-item">' +
                '<div class="today-item__time">' +
                util.html(h.formatTimeRange(item.schedule.start, item.schedule.end)) +
                "</div>" +
                "<div>" +
                '<div class="today-item__subject">' +
                util.html(item.subject ? item.subject.code + " — " + item.subject.title : item.section.code) +
                "</div>" +
                '<div class="today-item__meta"><span>' +
                util.html(item.section.code) +
                "</span><span>" +
                util.html(item.section.room) +
                "</span><span>" +
                item.students +
                " students</span></div></div>" +
                '<div class="today-item__action">' +
                '<a class="btn btn--secondary btn--sm" href="attendance.html?section=' +
                encodeURIComponent(item.section.id) +
                '">Attendance</a></div></div>'
              );
            })
            .join("") +
          "</div>";
      }
    }

    var pendingContainer = document.getElementById("instructor-pending");
    if (pendingContainer) {
      pendingContainer.innerHTML = ui.simpleTable({
        rows: pending.filter(function (row) {
          return row.pending > 0;
        }),
        minWidth: "560px",
        empty: {
          title: "All grades are submitted",
          message: "Every grade entry in your active sections has been submitted."
        },
        columns: [
          {
            label: "Section",
            render: function (row) {
              return (
                '<span class="cell-primary">' +
                util.html(row.section.code) +
                '</span><span class="cell-secondary">' +
                util.html(row.subject ? row.subject.title : "") +
                "</span>"
              );
            }
          },
          {
            label: "Progress",
            render: function (row) {
              return (
                '<span class="status status--' +
                (row.submitted ? "warning" : "neutral") +
                '">' +
                row.submitted +
                " of " +
                row.total +
                " submitted</span>"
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

    var sectionContainer = document.getElementById("instructor-sections-summary");
    if (sectionContainer) {
      sectionContainer.innerHTML = ui.simpleTable({
        rows: sections,
        minWidth: "620px",
        empty: {
          title: "No active sections",
          message: "Sections assigned to you by the Registrar will appear here."
        },
        columns: [
          {
            label: "Section",
            render: function (section) {
              var meta = sectionRowMeta(db, section);
              return (
                '<span class="cell-primary">' +
                util.html(section.code) +
                '</span><span class="cell-secondary">' +
                util.html(meta.subject ? meta.subject.title : "") +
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
            label: "Students",
            align: "right",
            render: function (section) {
              return h.sectionEnrolledCount(db, section.id) + " / " + section.capacity;
            }
          },
          {
            label: "Action",
            render: function (section) {
              return (
                '<button type="button" class="link-btn" data-roster="' +
                util.html(section.id) +
                '">View roster</button>'
              );
            }
          }
        ]
      });

      sectionContainer.addEventListener("click", function (event) {
        var button = event.target.closest("[data-roster]");
        if (!button) return;
        var section = sections.find(function (item) {
          return item.id === button.getAttribute("data-roster");
        });
        if (section) rosterModal(context, section);
      });
    }
  }

  function initSections(context) {
    var db = SIS.store.get();
    var term = h.activeTerm(db);
    var instructor = context.profile.instructor;
    var container = document.getElementById("instructor-sections-table");
    var search = document.getElementById("instructor-section-search");
    if (!container) return;

    var sections = instructor && term ? h.sectionsForInstructor(db, instructor.id, term.id) : [];

    var table = new ui.DataTable(container, {
      pageSize: 10,
      itemLabel: "sections",
      defaultSort: { key: "code", dir: "asc" },
      caption: "My sections",
      minWidth: "860px",
      empty: {
        title: "No sections assigned",
        message: "Sections assigned to you by the Registrar will appear here."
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
          key: "students",
          label: "Students",
          align: "right",
          sortValue: function (row) {
            return h.sectionEnrolledCount(db, row.id);
          },
          render: function (row) {
            return h.sectionEnrolledCount(db, row.id) + " / " + row.capacity;
          }
        },
        {
          key: "grades",
          label: "Grade progress",
          sortable: false,
          render: function (row) {
            var roster = h.sectionRoster(db, row.id);
            var submitted = roster.filter(function (entry) {
              return entry.grade && entry.grade.status === "submitted";
            }).length;
            return (
              '<span class="status status--' +
              (roster.length && submitted === roster.length ? "success" : "warning") +
              '">' +
              submitted +
              " of " +
              roster.length +
              " submitted</span>"
            );
          }
        },
        {
          key: "actions",
          label: "Actions",
          sortable: false,
          render: function (row) {
            return (
              '<div class="action-links">' +
              '<button type="button" class="link-btn" data-roster="' +
              util.html(row.id) +
              '">Roster</button>' +
              '<span class="separator" aria-hidden="true"></span>' +
              '<a class="link-btn" href="attendance.html?section=' +
              encodeURIComponent(row.id) +
              '">Attendance</a>' +
              '<span class="separator" aria-hidden="true"></span>' +
              '<a class="link-btn" href="grades.html?section=' +
              encodeURIComponent(row.id) +
              '">Grades</a>' +
              "</div>"
            );
          }
        }
      ]
    });

    function refresh() {
      var query = search.value.trim().toLowerCase();
      table.setRows(
        sections.filter(function (section) {
          if (!query) return true;
          var subject = h.findSubject(db, section.subjectId);
          return (
            (section.code +
              " " +
              section.room +
              " " +
              (subject ? subject.code + " " + subject.title : "")).toLowerCase().indexOf(query) !== -1
          );
        })
      );
    }

    if (search) search.addEventListener("input", util.debounce(refresh, 160));

    container.addEventListener("click", function (event) {
      var button = event.target.closest("[data-roster]");
      if (!button) return;
      var section = sections.find(function (item) {
        return item.id === button.getAttribute("data-roster");
      });
      if (section) rosterModal(context, section);
    });

    refresh();
  }

  function initSchedules(context) {
    var db = SIS.store.get();
    var container = document.getElementById("instructor-schedule");
    if (!container) return;

    var sections = ownSections(context);
    if (!sections.length) {
      container.innerHTML = ui.emptyState({
        title: "No class schedule",
        message: "Your assigned sections and their meeting times will appear here."
      });
      return;
    }

    var today = h.weekday(h.DEMO_TODAY);
    var days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
    var html = "";

    days.forEach(function (day) {
      var meetings = [];
      sections.forEach(function (section) {
        section.schedules.forEach(function (slot) {
          if (slot.day !== day) return;
          meetings.push({
            section: section,
            slot: slot,
            subject: h.findSubject(db, section.subjectId),
            students: h.sectionEnrolledCount(db, section.id)
          });
        });
      });
      if (!meetings.length) return;
      meetings.sort(function (a, b) {
        return a.slot.start.localeCompare(b.slot.start);
      });

      html +=
        '<div class="section-head" style="margin-top:18px"><h2 style="font-size:14px">' +
        day +
        (day === today ? " " + ui.statusTag("Today", "info") : "") +
        "</h2><p>" +
        meetings.length +
        " " +
        util.plural(meetings.length, "class", "classes") +
        "</p></div>" +
        '<div class="schedule-list">' +
        meetings
          .map(function (meeting) {
            return (
              '<div class="schedule-list__row">' +
              '<div class="schedule-list__day">' +
              util.html(h.formatTimeRange(meeting.slot.start, meeting.slot.end)) +
              "</div>" +
              "<div><strong>" +
              util.html(meeting.subject ? meeting.subject.code + " — " + meeting.subject.title : meeting.section.code) +
              "</strong></div>" +
              "<div>" +
              util.html(meeting.section.code + " · " + meeting.section.room) +
              '<span class="cell-secondary">' +
              meeting.students +
              " students</span></div>" +
              '<div><a class="link-btn" href="attendance.html?section=' +
              encodeURIComponent(meeting.section.id) +
              '">Attendance</a></div></div>'
            );
          })
          .join("") +
        "</div>";
    });

    container.innerHTML =
      html ||
      ui.emptyState({
        title: "No class schedule",
        message: "Your assigned sections and their meeting times will appear here."
      });

    var printButton = document.getElementById("print-schedule");
    if (printButton) {
      printButton.addEventListener("click", function () {
        ui.printPage();
      });
    }
  }

  function initAttendance(context) {
    SIS.classwork.initAttendance(context, {
      sections: ownSections(context),
      emptyMessage:
        "Attendance is limited to sections assigned to your instructor account. Contact the Registrar if a section is missing."
    });
  }

  function initGrades(context) {
    SIS.classwork.initGrades(context, {
      sections: ownSections(context),
      canReopen: false,
      emptyMessage:
        "Grade encoding is limited to sections assigned to your instructor account. Contact the Registrar if a section is missing."
    });
  }

  SIS.pages["instructor:dashboard"] = initDashboard;
  SIS.pages["instructor:sections"] = initSections;
  SIS.pages["instructor:schedules"] = initSchedules;
  SIS.pages["instructor:attendance"] = initAttendance;
  SIS.pages["instructor:grades"] = initGrades;
})();
