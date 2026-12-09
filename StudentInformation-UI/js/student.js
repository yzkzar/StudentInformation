/* ==========================================================================
   Student pages: dashboard, profile, enrollment, schedule, attendance, grades
   ========================================================================== */

(function () {
  "use strict";

  var SIS = (window.SIS = window.SIS || {});
  var util = SIS.util;
  var h = SIS.mock.helpers;
  var ui = SIS.ui;

  function studentContext(context) {
    var db = SIS.store.get();
    var term = h.activeTerm(db);
    var student = context.profile.student;
    var enrollment = student && term ? h.activeEnrollmentFor(db, student.id, term.id) : null;
    return {
      db: db,
      term: term,
      student: student,
      enrollment: enrollment,
      rows: enrollment ? h.sectionDetails(db, enrollment) : []
    };
  }

  function missingStudent(container) {
    if (!container) return;
    container.innerHTML = ui.emptyState({
      title: "Student record not available",
      message:
        "This account is not linked to a student record. Contact the Registrar's Office for assistance."
    });
  }

  function currentTermGpa(rows) {
    var units = 0;
    var points = 0;
    rows.forEach(function (row) {
      if (!row.grade || row.grade.status !== "submitted") return;
      var rating = h.computeFinalRating(row.grade.midterm, row.grade.final);
      if (rating === null) return;
      units += row.subject.units;
      points += h.gradeEquivalent(rating) * row.subject.units;
    });
    return units ? Math.round((points / units) * 100) / 100 : null;
  }

  function attendanceOverall(db, studentId) {
    var term = h.activeTerm(db);
    var rows = term ? h.studentAttendance(db, studentId, term.id) : [];
    var totals = { present: 0, absent: 0, late: 0, excused: 0, total: 0 };
    rows.forEach(function (row) {
      totals.present += row.counts.Present;
      totals.absent += row.counts.Absent;
      totals.late += row.counts.Late;
      totals.excused += row.counts.Excused;
      totals.total += row.total;
    });
    var attended = totals.present + totals.late + totals.excused;
    return {
      rows: rows,
      totals: totals,
      rate: totals.total ? Math.round((attended / totals.total) * 100) : 0
    };
  }

  function gradeStatusTag(grade) {
    if (!grade) return ui.statusTag("Pending", "warning");
    return ui.statusTag(
      grade.status === "submitted" ? "Submitted" : "Draft",
      grade.status === "submitted" ? "success" : "warning"
    );
  }

  function subjectList(rows, options) {
    var opts = options || {};
    if (!rows.length) {
      return ui.emptyState({
        title: opts.emptyTitle || "No subjects",
        message: opts.emptyMessage || "There are no subjects to display.",
        compact: true
      });
    }
    return (
      '<div class="subject-list">' +
      rows
        .map(function (row) {
          var rating =
            row.grade && row.grade.status === "submitted"
              ? h.computeFinalRating(row.grade.midterm, row.grade.final)
              : null;
          return (
            '<div class="subject-row">' +
            "<div>" +
            '<p class="subject-row__title">' +
            util.html(row.subject.code + " — " + row.subject.title) +
            "</p>" +
            '<p class="subject-row__code">' +
            util.html(row.section.code + " · " + row.section.room) +
            "</p>" +
            '<p class="subject-row__meta"><span>' +
            util.html(h.scheduleText(row.section)) +
            "</span><span>" +
            util.html(h.instructorName(row.instructor)) +
            "</span></p></div>" +
            '<div class="subject-row__units"><strong>' +
            row.subject.units +
            "</strong> units<br>" +
            (rating === null
              ? ui.statusTag(row.grade && row.grade.status === "draft" ? "Draft" : "Pending", "warning")
              : '<span class="grade-value ' +
                (rating >= h.PASSING_GRADE ? "grade-value--pass" : "grade-value--fail") +
                '">' +
                rating +
                "</span>") +
            "</div></div>"
          );
        })
        .join("") +
      '<div class="subject-list__total"><span>Total units</span><strong>' +
      rows.reduce(function (total, row) {
        return total + row.subject.units;
      }, 0) +
      "</strong></div></div>"
    );
  }

  function initDashboard(context) {
    var data = studentContext(context);
    var summary = document.getElementById("student-summary");
    if (!data.student) {
      missingStudent(summary);
      return;
    }

    var records = SIS.records.summary(data.db, data.student.id);
    var attendance = attendanceOverall(data.db, data.student.id);
    var termGpa = currentTermGpa(data.rows);

    var heading = document.getElementById("welcome-heading");
    if (heading) heading.textContent = "Welcome back, " + data.student.firstName + ".";

    var meta = document.getElementById("welcome-meta");
    if (meta) {
      var program = h.findProgram(data.db, data.student.programId);
      meta.innerHTML =
        "<span>Student no. <strong>" +
        util.html(data.student.studentNo) +
        "</strong></span><span>" +
        util.html(program ? program.code : "—") +
        " · Year " +
        data.student.yearLevel +
        "</span><span>" +
        util.html(data.term ? data.term.semester + " · AY " + data.term.schoolYear : "No active term") +
        "</span>";
    }

    if (summary) {
      summary.innerHTML =
        '<div class="summary-strip">' +
        "<span>Enrolled subjects <strong>" + data.rows.length + "</strong></span>" +
        "<span>Units <strong>" +
        data.rows.reduce(function (total, row) {
          return total + row.subject.units;
        }, 0) +
        "</strong></span>" +
        "<span>Term GPA <strong>" + (termGpa === null ? "—" : termGpa.toFixed(2)) + "</strong></span>" +
        "<span>Attendance <strong>" + (attendance.totals.total ? attendance.rate + "%" : "—") + "</strong></span>" +
        "</div>";
    }

    var todayContainer = document.getElementById("student-today");
    if (todayContainer) {
      var today = h.weekday(h.DEMO_TODAY);
      var meetings = [];
      data.rows.forEach(function (row) {
        row.section.schedules.forEach(function (slot) {
          if (slot.day === today) {
            meetings.push({ row: row, slot: slot });
          }
        });
      });
      meetings.sort(function (a, b) {
        return a.slot.start.localeCompare(b.slot.start);
      });

      if (!meetings.length) {
        todayContainer.innerHTML = ui.emptyState({
          title: "No classes today",
          message: "Your weekly schedule is available under My schedule."
        });
      } else {
        todayContainer.innerHTML =
          '<div class="today-list">' +
          meetings
            .map(function (meeting) {
              return (
                '<div class="today-item">' +
                '<div class="today-item__time">' +
                util.html(h.formatTimeRange(meeting.slot.start, meeting.slot.end)) +
                "</div>" +
                "<div>" +
                '<div class="today-item__subject">' +
                util.html(meeting.row.subject.code + " — " + meeting.row.subject.title) +
                "</div>" +
                '<div class="today-item__meta"><span>' +
                util.html(meeting.row.section.code) +
                "</span><span>" +
                util.html(meeting.row.section.room) +
                "</span><span>" +
                util.html(h.instructorName(meeting.row.instructor)) +
                "</span></div></div>" +
                '<div class="today-item__action">' +
                '<a class="btn btn--secondary btn--sm" href="schedule.html">Full schedule</a></div></div>'
              );
            })
            .join("") +
          "</div>";
      }
    }

    var subjectContainer = document.getElementById("student-subjects");
    if (subjectContainer) {
      subjectContainer.innerHTML = subjectList(data.rows, {
        emptyTitle: "No active enrollment",
        emptyMessage: "Subjects appear here once the Registrar records your enrollment for the active term."
      });
    }

    var gradeNotice = document.getElementById("student-grade-notice");
    if (gradeNotice) {
      var pending = data.rows.filter(function (row) {
        return !row.grade || row.grade.status !== "submitted";
      }).length;
      gradeNotice.innerHTML = pending
        ? '<div class="alert alert--info" role="status">' +
          ui.icon("info") +
          "<div>" +
          pending +
          " " +
          util.plural(pending, "subject has", "subjects have") +
          " grades still being completed. Final ratings appear after your instructor submits them.</div></div>"
        : "";
    }
  }

  function initProfile(context) {
    var data = studentContext(context);
    var container = document.getElementById("profile-content");
    if (!container) return;
    if (!data.student) {
      missingStudent(container);
      return;
    }

    var student = data.student;
    var program = h.findProgram(data.db, student.programId);
    var enrollmentStatus = data.term
      ? h.enrollmentStatus(data.db, student.id, data.term.id)
      : "Not enrolled";

    container.innerHTML =
      '<div class="profile-summary">' +
      '<span class="profile-monogram" aria-hidden="true">' +
      util.html((student.firstName.charAt(0) + student.lastName.charAt(0)).toUpperCase()) +
      "</span>" +
      "<div>" +
      '<p class="profile-summary__name">' +
      util.html(h.fullName(student)) +
      "</p>" +
      '<p class="profile-summary__meta"><span>' +
      util.html(student.studentNo) +
      "</span><span>" +
      util.html(program ? program.code : "—") +
      "</span><span>" +
      util.html("Year " + student.yearLevel) +
      "</span></p></div>" +
      '<div class="inline-list" style="margin-left:auto">' +
      ui.statusTag(student.status) +
      "</div></div>" +
      '<div class="grid-two" style="padding:18px">' +
      '<section><h3 class="panel__title" style="font-size:13px;margin-bottom:8px">Personal information</h3>' +
      '<dl class="detail-list">' +
      '<div class="detail-list__row"><dt>Full name</dt><dd>' +
      util.html(h.fullName(student)) +
      "</dd></div>" +
      '<div class="detail-list__row"><dt>Student number</dt><dd>' +
      util.html(student.studentNo) +
      "</dd></div>" +
      '<div class="detail-list__row"><dt>Birth date</dt><dd>' +
      util.html(h.formatDate(student.birthDate, "long")) +
      "</dd></div>" +
      '<div class="detail-list__row"><dt>Gender</dt><dd>' +
      util.html(student.gender) +
      "</dd></div>" +
      '<div class="detail-list__row"><dt>Email address</dt><dd>' +
      util.html(student.email) +
      "</dd></div>" +
      '<div class="detail-list__row"><dt>Contact number</dt><dd>' +
      util.html(student.contactNo || "Not provided") +
      "</dd></div>" +
      '<div class="detail-list__row"><dt>Address</dt><dd>' +
      util.html(student.address || "Not provided") +
      "</dd></div>" +
      "</dl></section>" +
      '<section><h3 class="panel__title" style="font-size:13px;margin-bottom:8px">Academic information</h3>' +
      '<dl class="detail-list">' +
      '<div class="detail-list__row"><dt>Program</dt><dd>' +
      util.html(program ? program.name : "—") +
      "</dd></div>" +
      '<div class="detail-list__row"><dt>Year level</dt><dd>' +
      student.yearLevel +
      "</dd></div>" +
      '<div class="detail-list__row"><dt>Student status</dt><dd>' +
      ui.statusTag(student.status) +
      "</dd></div>" +
      '<div class="detail-list__row"><dt>Active term</dt><dd>' +
      util.html(data.term ? data.term.semester + " · AY " + data.term.schoolYear : "—") +
      "</dd></div>" +
      '<div class="detail-list__row"><dt>Enrollment status</dt><dd>' +
      ui.statusTag(enrollmentStatus, enrollmentStatus === "Enrolled" ? "success" : "warning") +
      "</dd></div>" +
      '<div class="detail-list__row"><dt>Account email</dt><dd>' +
      util.html(context.profile.email) +
      "</dd></div>" +
      "</dl></section></div>" +
      '<div style="padding:0 18px 18px"><div class="inline-note">Contact the Registrar\'s Office if any information on this profile is incorrect. Profile details are not editable from the student portal.</div></div>';

    var printButton = document.getElementById("print-profile");
    if (printButton) {
      printButton.addEventListener("click", function () {
        ui.printPage();
      });
    }
  }

  function initEnrollment(context) {
    var data = studentContext(context);
    var facts = document.getElementById("enrollment-facts");
    var subjects = document.getElementById("enrollment-subjects");
    var notice = document.getElementById("enrollment-notice");
    var printButton = document.getElementById("print-enrollment");
    if (!facts || !subjects) return;

    if (!data.student) {
      missingStudent(facts);
      return;
    }

    if (!data.enrollment) {
      facts.innerHTML = ui.emptyState({
        title: "No active enrollment",
        message:
          "There is no active enrollment for " + (data.term ? data.term.semester + ", AY " + data.term.schoolYear : "the current term") + "."
      });
      subjects.innerHTML = "";
      if (printButton) printButton.disabled = true;
      if (notice) {
        notice.innerHTML =
          '<div class="alert alert--warning" role="status">' +
          ui.icon("warning") +
          "<div>Enrollment is processed by the Registrar's Office. Contact the office if you believe this is an error. Students cannot enroll themselves through this portal.</div></div>";
      }
      return;
    }

    var totalUnits = data.rows.reduce(function (total, row) {
      return total + row.subject.units;
    }, 0);

    facts.innerHTML =
      '<div class="report-doc__head">' +
      "<div>" +
      '<p class="report-doc__school">' +
      util.html(data.db.school.name) +
      "</p>" +
      '<p class="report-doc__office">Enrollment record · ' +
      util.html(data.term.semester + " · AY " + data.term.schoolYear) +
      "</p></div>" +
      '<div class="report-doc__meta">Enrollment no. <strong>' +
      util.html(data.enrollment.enrollmentNo) +
      "</strong><br>Recorded " +
      util.html(h.formatDate(data.enrollment.enrolledOn, "medium")) +
      "<br>Sample data</div></div>" +
      '<div class="record-facts" style="padding-top:0">' +
      '<div><p class="record-fact__label">Student</p><p class="record-fact__value">' +
      util.html(h.fullName(data.student)) +
      "</p></div>" +
      '<div><p class="record-fact__label">Student number</p><p class="record-fact__value">' +
      util.html(data.student.studentNo) +
      "</p></div>" +
      '<div><p class="record-fact__label">Status</p><p class="record-fact__value">' +
      ui.statusTag(data.enrollment.status) +
      "</p></div>" +
      '<div><p class="record-fact__label">Subjects</p><p class="record-fact__value">' +
      data.rows.length +
      "</p></div>" +
      '<div><p class="record-fact__label">Total units</p><p class="record-fact__value">' +
      totalUnits +
      "</p></div>" +
      '<div><p class="record-fact__label">Year level</p><p class="record-fact__value">' +
      data.student.yearLevel +
      "</p></div></div>";

    subjects.innerHTML = subjectList(data.rows, {
      emptyTitle: "No subjects on this enrollment",
      emptyMessage: "The Registrar's Office has not added subjects to this enrollment."
    });

    if (notice) {
      notice.innerHTML =
        '<div class="inline-note">This is your official enrollment record for the active term. Subject changes, withdrawals, and overload requests are processed by the Registrar\'s Office.</div>';
    }

    if (printButton) {
      printButton.addEventListener("click", function () {
        ui.printPage();
      });
    }
  }

  function initSchedule(context) {
    var data = studentContext(context);
    var container = document.getElementById("student-schedule");
    if (!container) return;
    if (!data.student) {
      missingStudent(container);
      return;
    }
    if (!data.rows.length) {
      container.innerHTML = ui.emptyState({
        title: "No class schedule",
        message: "Your schedule appears once your enrollment is recorded for the active term."
      });
      return;
    }

    var today = h.weekday(h.DEMO_TODAY);
    var days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
    var html = "";

    days.forEach(function (day) {
      var meetings = [];
      data.rows.forEach(function (row) {
        row.section.schedules.forEach(function (slot) {
          if (slot.day === day) {
            meetings.push({ row: row, slot: slot });
          }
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
              util.html(meeting.row.subject.code + " — " + meeting.row.subject.title) +
              "</strong></div>" +
              "<div>" +
              util.html(meeting.row.section.code + " · " + meeting.row.section.room) +
              '<span class="cell-secondary">' +
              util.html(h.instructorName(meeting.row.instructor)) +
              "</span></div>" +
              "<div>" +
              util.html(meeting.row.subject.units) +
              " units</div></div>"
            );
          })
          .join("") +
        "</div>";
    });

    container.innerHTML =
      html ||
      ui.emptyState({
        title: "No scheduled classes",
        message: "Your enrolled subjects do not have meeting times yet."
      });

    var printButton = document.getElementById("print-schedule");
    if (printButton) {
      printButton.addEventListener("click", function () {
        ui.printPage();
      });
    }
  }

  function initAttendance(context) {
    var data = studentContext(context);
    var summary = document.getElementById("attendance-facts");
    var container = document.getElementById("attendance-subjects");
    if (!container) return;
    if (!data.student) {
      missingStudent(container);
      return;
    }

    var attendance = attendanceOverall(data.db, data.student.id);

    if (summary) {
      summary.innerHTML =
        '<div class="summary-strip">' +
        "<span>Meetings to date <strong>" + attendance.totals.total + "</strong></span>" +
        "<span>Present <strong>" + attendance.totals.present + "</strong></span>" +
        "<span>Absent <strong>" + attendance.totals.absent + "</strong></span>" +
        "<span>Late <strong>" + attendance.totals.late + "</strong></span>" +
        "<span>Excused <strong>" + attendance.totals.excused + "</strong></span>" +
        "<span>Overall rate <strong>" +
        (attendance.totals.total ? attendance.rate + "%" : "—") +
        "</strong></span></div>";
    }

    if (!attendance.rows.length) {
      container.innerHTML = ui.emptyState({
        title: "No attendance records",
        message: "Attendance appears once classes begin for your enrolled subjects."
      });
      return;
    }

    var table = new ui.DataTable(container, {
      pageSize: 10,
      itemLabel: "subjects",
      caption: "Attendance by subject",
      minWidth: "760px",
      empty: {
        title: "No attendance records",
        message: "Attendance appears once classes begin for your enrolled subjects."
      },
      columns: [
        {
          key: "subject",
          label: "Subject",
          sortValue: function (row) {
            return row.row.subject.code;
          },
          render: function (row) {
            return (
              '<span class="cell-primary">' +
              util.html(row.row.subject.code) +
              '</span><span class="cell-secondary">' +
              util.html(row.row.subject.title) +
              "</span>"
            );
          }
        },
        {
          key: "section",
          label: "Section",
          sortValue: function (row) {
            return row.row.section.code;
          },
          render: function (row) {
            return util.html(row.row.section.code + " · " + row.row.section.room);
          }
        },
        { key: "meetings", label: "Meetings", align: "right", render: function (row) { return row.total; } },
        { key: "present", label: "Present", align: "right", render: function (row) { return row.counts.Present; } },
        { key: "absent", label: "Absent", align: "right", render: function (row) { return row.counts.Absent; } },
        { key: "late", label: "Late", align: "right", render: function (row) { return row.counts.Late; } },
        { key: "excused", label: "Excused", align: "right", render: function (row) { return row.counts.Excused; } },
        {
          key: "rate",
          label: "Rate",
          align: "right",
          render: function (row) {
            var tone = row.rate >= 90 ? "success" : row.rate >= 75 ? "warning" : "danger";
            return ui.statusTag(row.rate + "%", tone);
          }
        },
        {
          key: "actions",
          label: "Sessions",
          sortable: false,
          render: function (row) {
            return (
              '<button type="button" class="link-btn" data-sessions="' +
              util.html(row.row.section.id) +
              '">View sessions</button>'
            );
          }
        }
      ]
    });

    table.setRows(attendance.rows);

    container.addEventListener("click", function (event) {
      var button = event.target.closest("[data-sessions]");
      if (!button) return;
      var sectionId = button.getAttribute("data-sessions");
      var row = attendance.rows.find(function (item) {
        return item.row.section.id === sectionId;
      });
      if (!row) return;

      ui.openModal({
        title: "Attendance sessions",
        subtitle: row.row.subject.code + " · " + row.row.section.code,
        size: "wide",
        body: ui.simpleTable({
          rows: row.records.slice().reverse(),
          minWidth: "480px",
          empty: {
            title: "No sessions yet",
            message: "Sessions appear after the first scheduled class meeting."
          },
          columns: [
            {
              label: "Date",
              render: function (record) {
                return util.html(h.formatDate(record.date, "long"));
              }
            },
            {
              label: "Status",
              render: function (record) {
                return ui.statusTag(record.status);
              }
            },
            {
              label: "Remarks",
              render: function (record) {
                return record.remarks
                  ? util.html(record.remarks)
                  : '<span class="text-muted">—</span>';
              }
            }
          ]
        }),
        footer: '<button type="button" class="btn btn--primary" data-modal-close>Close</button>'
      });
    });
  }

  function initGrades(context) {
    var data = studentContext(context);
    var summary = document.getElementById("grades-facts");
    var current = document.getElementById("grades-current");
    var history = document.getElementById("grades-history");
    if (!current) return;
    if (!data.student) {
      missingStudent(current);
      return;
    }

    var termGpa = currentTermGpa(data.rows);
    var submitted = data.rows.filter(function (row) {
      return row.grade && row.grade.status === "submitted";
    }).length;

    if (summary) {
      summary.innerHTML =
        '<div class="summary-strip">' +
        "<span>Subjects <strong>" + data.rows.length + "</strong></span>" +
        "<span>Final ratings released <strong>" + submitted + "</strong></span>" +
        "<span>Term GPA <strong>" + (termGpa === null ? "—" : termGpa.toFixed(2)) + "</strong></span>" +
        "<span>Units <strong>" +
        data.rows.reduce(function (total, row) {
          return total + row.subject.units;
        }, 0) +
        "</strong></span></div>";
    }

    if (!data.rows.length) {
      current.innerHTML = ui.emptyState({
        title: "No grades to display",
        message: "Your grades appear after your enrollment and class records are complete."
      });
    } else {
      current.innerHTML =
        '<div class="table-wrap"><table class="data-table" style="min-width:760px">' +
        '<caption class="sr-only">Current term grades</caption>' +
        '<thead><tr><th scope="col">Subject</th><th scope="col" class="is-numeric">Units</th>' +
        '<th scope="col" class="is-numeric">Midterm</th><th scope="col" class="is-numeric">Final</th>' +
        '<th scope="col" class="is-numeric">Final rating</th><th scope="col">Remarks</th>' +
        '<th scope="col">Status</th></tr></thead><tbody>' +
        data.rows
          .map(function (row) {
            var grade = row.grade;
            var isSubmitted = grade && grade.status === "submitted";
            var rating = isSubmitted ? h.computeFinalRating(grade.midterm, grade.final) : null;
            var midterm =
              grade && grade.midterm !== null && grade.midterm !== undefined ? grade.midterm : "—";
            var final =
              grade && grade.final !== null && grade.final !== undefined ? grade.final : "—";
            var remarks = h.gradeRemarks(rating);
            return (
              "<tr>" +
              "<td><span class=\"cell-primary\">" +
              util.html(row.subject.code) +
              "</span><span class=\"cell-secondary\">" +
              util.html(row.subject.title) +
              "</span></td>" +
              '<td class="is-numeric">' +
              row.subject.units +
              "</td>" +
              '<td class="is-numeric">' +
              midterm +
              "</td>" +
              '<td class="is-numeric">' +
              final +
              "</td>" +
              '<td class="is-numeric"><span class="grade-value ' +
              (rating === null ? "grade-value--pending" : rating >= h.PASSING_GRADE ? "grade-value--pass" : "grade-value--fail") +
              '">' +
              (rating === null ? "Pending" : rating) +
              "</span></td>" +
              "<td>" +
              (rating === null
                ? '<span class="text-muted">Not yet released</span>'
                : ui.statusTag(remarks, remarks === "Passed" ? "success" : "danger")) +
              "</td>" +
              "<td>" +
              gradeStatusTag(grade) +
              "</td></tr>"
            );
          })
          .join("") +
        "</tbody></table></div>";
    }

    if (history) {
      var records = h.recordsForStudent(data.db, data.student.id).filter(function (record) {
        return !data.term || record.term.id !== data.term.id;
      });
      if (!records.length) {
        history.innerHTML = ui.emptyState({
          title: "No previous terms",
          message: "Grades from completed terms will be listed here."
        });
      } else {
        history.innerHTML = ui.simpleTable({
          rows: records,
          minWidth: "600px",
          columns: [
            {
              label: "Academic term",
              render: function (record) {
                return util.html(record.term.semester + " · AY " + record.term.schoolYear);
              }
            },
            {
              label: "Subjects",
              align: "right",
              render: function (record) {
                return record.rows.length;
              }
            },
            {
              label: "Units",
              align: "right",
              render: function (record) {
                return record.units;
              }
            },
            {
              label: "Term GPA",
              align: "right",
              render: function (record) {
                return record.gpa === null ? "—" : record.gpa.toFixed(2);
              }
            },
            {
              label: "Record",
              render: function () {
                return '<a class="link-btn" href="records.html">View record</a>';
              }
            }
          ]
        });
      }
    }
  }

  function initRecords(context) {
    var data = studentContext(context);
    var output = document.getElementById("record-output");
    var printButton = document.getElementById("print-record");
    if (!output) return;
    if (!data.student) {
      missingStudent(output);
      if (printButton) printButton.disabled = true;
      return;
    }

    output.innerHTML =
      '<div class="report-preview print-document">' +
      SIS.records.render(data.db, data.student.id) +
      "</div>";

    if (printButton) {
      printButton.addEventListener("click", function () {
        ui.printPage();
      });
    }
  }

  SIS.pages["student:dashboard"] = initDashboard;
  SIS.pages["student:profile"] = initProfile;
  SIS.pages["student:enrollment"] = initEnrollment;
  SIS.pages["student:schedule"] = initSchedule;
  SIS.pages["student:attendance"] = initAttendance;
  SIS.pages["student:grades"] = initGrades;
  SIS.pages["student:records"] = initRecords;
})();
