/* ==========================================================================
   Shared class-work screens: attendance sheets and grade sheets.
   Admin uses all active sections; instructors pass only their own sections.
   ========================================================================== */

(function () {
  "use strict";

  var SIS = (window.SIS = window.SIS || {});
  var util = SIS.util;
  var h = SIS.mock.helpers;

  function alertBox(container, message, tone) {
    if (!container) return;
    if (!message) {
      container.innerHTML = "";
      return;
    }
    container.innerHTML =
      '<div class="alert alert--' +
      (tone || "info") +
      '" role="' +
      (tone === "error" ? "alert" : "status") +
      '">' +
      SIS.ui.icon(tone === "error" ? "alert-circle" : tone === "warning" ? "warning" : "info") +
      "<div>" +
      message +
      "</div></div>";
  }

  function sectionOptionLabel(db, section) {
    var subject = h.findSubject(db, section.subjectId);
    return (subject ? subject.code : "—") + " · " + section.code + " — " + section.room;
  }

  function sectionMeta(db, section) {
    var subject = h.findSubject(db, section.subjectId);
    var instructor = h.findInstructor(db, section.instructorId);
    var term = h.findTerm(db, section.termId);
    var count = h.sectionEnrolledCount(db, section.id);

    return (
      '<div class="record-facts">' +
      "<div><p class=\"record-fact__label\">Subject</p><p class=\"record-fact__value\">" +
      util.html(subject ? subject.code + " — " + subject.title : "—") +
      "</p></div>" +
      "<div><p class=\"record-fact__label\">Section</p><p class=\"record-fact__value\">" +
      util.html(section.code) +
      "</p></div>" +
      "<div><p class=\"record-fact__label\">Instructor</p><p class=\"record-fact__value\">" +
      util.html(h.instructorName(instructor)) +
      "</p></div>" +
      "<div><p class=\"record-fact__label\">Schedule</p><p class=\"record-fact__value\">" +
      util.html(h.scheduleText(section)) +
      " · " +
      util.html(section.room) +
      "</p></div>" +
      "<div><p class=\"record-fact__label\">Academic term</p><p class=\"record-fact__value\">" +
      util.html(term ? term.semester + " · AY " + term.schoolYear : "—") +
      "</p></div>" +
      "<div><p class=\"record-fact__label\">Enrolled students</p><p class=\"record-fact__value\">" +
      count +
      " of " +
      section.capacity +
      "</p></div>" +
      "</div>"
    );
  }

  function latestMeetingDate(db, section) {
    var term = h.findTerm(db, section.termId);
    var dates = h.meetingDates(section, term, h.DEMO_TODAY);
    return dates.length ? dates[dates.length - 1] : "";
  }

  function statusLabel(value) {
    return value.charAt(0).toUpperCase() + value.slice(1);
  }

  /* ------------------------------------------------------------------------
     Attendance
     ------------------------------------------------------------------------ */

  function initAttendance(context, options) {
    var opts = options || {};
    var db = SIS.store.get();
    var sections = (opts.sections || []).slice().sort(function (a, b) {
      var subjectA = h.findSubject(db, a.subjectId);
      var subjectB = h.findSubject(db, b.subjectId);
      return (subjectA ? subjectA.code : "").localeCompare(subjectB ? subjectB.code : "");
    });

    var sectionSelect = document.getElementById("attendance-section");
    var dateInput = document.getElementById("attendance-date");
    var meta = document.getElementById("attendance-meta");
    var alert = document.getElementById("attendance-alert");
    var sheet = document.getElementById("attendance-sheet");
    var saveButton = document.getElementById("attendance-save");
    var history = document.getElementById("attendance-history");
    var summary = document.getElementById("attendance-summary");

    if (!sectionSelect || !dateInput || !sheet) return;

    if (!sections.length) {
      sectionSelect.innerHTML = '<option value="">No sections assigned</option>';
      sectionSelect.disabled = true;
      dateInput.disabled = true;
      if (saveButton) saveButton.disabled = true;
      sheet.innerHTML = SIS.ui.emptyState({
        title: "No sections available",
        message:
          opts.emptyMessage ||
          "Only officially assigned sections can be used for attendance recording."
      });
      if (meta) meta.innerHTML = "";
      return;
    }

    sectionSelect.innerHTML = sections
      .map(function (section) {
        return (
          '<option value="' + util.html(section.id) + '">' + util.html(sectionOptionLabel(db, section)) + "</option>"
        );
      })
      .join("");

    var requestedSection = util.query("section");
    var initial = sections.find(function (section) {
      return section.id === requestedSection;
    });
    sectionSelect.value = initial ? initial.id : sections[0].id;

    function currentSection() {
      return sections.find(function (section) {
        return section.id === sectionSelect.value;
      });
    }

    function setDateForSection(section, preferredDate) {
      var term = h.findTerm(db, section.termId);
      if (!term) return;
      dateInput.min = term.startDate;
      dateInput.max = h.DEMO_TODAY;
      var date = preferredDate;
      if (!date || date < term.startDate || date > h.DEMO_TODAY) {
        date = latestMeetingDate(db, section);
      }
      dateInput.value = date || "";
    }

    function paintHistory(section) {
      if (!history) return;
      var rows = h.attendanceHistory(db, section.id, 6);
      if (!rows.length) {
        history.innerHTML = SIS.ui.emptyState({
          title: "No attendance history",
          message: "Sessions appear here after the term has started.",
          compact: true
        });
        return;
      }
      history.innerHTML = rows
        .map(function (row) {
          return (
            '<div class="history-row">' +
            '<div><span class="history-row__date">' +
            util.html(h.formatDate(row.date, "medium")) +
            "</span>" +
            '<div class="history-row__counts">' +
            "<span>Present <strong>" +
            row.counts.Present +
            "</strong></span>" +
            "<span>Absent <strong>" +
            row.counts.Absent +
            "</strong></span>" +
            "<span>Late <strong>" +
            row.counts.Late +
            "</strong></span>" +
            "<span>Excused <strong>" +
            row.counts.Excused +
            "</strong></span>" +
            "</div></div>" +
            '<button type="button" class="link-btn" data-history-date="' +
            util.html(row.date) +
            '">Open sheet</button></div>'
          );
        })
        .join("");
    }

    function paintSummary() {
      if (!summary) return;
      var counts = { present: 0, absent: 0, late: 0, excused: 0 };
      sheet.querySelectorAll("input[type=radio]:checked").forEach(function (input) {
        if (counts[input.value] !== undefined) counts[input.value] += 1;
      });
      summary.innerHTML =
        "<span>Present <strong>" +
        counts.present +
        "</strong></span>" +
        "<span>Absent <strong>" +
        counts.absent +
        "</strong></span>" +
        "<span>Late <strong>" +
        counts.late +
        "</strong></span>" +
        "<span>Excused <strong>" +
        counts.excused +
        "</strong></span>";
    }

    function renderSheet() {
      var section = currentSection();
      if (!section) return;
      var date = dateInput.value;
      var term = h.findTerm(db, section.termId);
      if (!term) return;

      meta.innerHTML = sectionMeta(db, section);
      paintHistory(section);

      if (!date) {
        alertBox(alert, "Select a date to load the attendance sheet.", "warning");
        sheet.innerHTML = SIS.ui.emptyState({ title: "No date selected", compact: true });
        if (saveButton) saveButton.disabled = true;
        if (summary) summary.innerHTML = "";
        return;
      }

      if (date > h.DEMO_TODAY) {
        alertBox(alert, "Attendance cannot be recorded for a future date.", "warning");
        sheet.innerHTML = SIS.ui.emptyState({ title: "Future date", compact: true });
        if (saveButton) saveButton.disabled = true;
        return;
      }

      if (date < term.startDate) {
        alertBox(alert, "Attendance cannot be recorded before the term starts.", "warning");
        sheet.innerHTML = SIS.ui.emptyState({ title: "Date outside term", compact: true });
        if (saveButton) saveButton.disabled = true;
        return;
      }

      var meetingDate = h.meetingDates(section, term, h.DEMO_TODAY).indexOf(date) !== -1;
      if (!meetingDate) {
        alertBox(
          alert,
          "This section does not meet on " +
            util.html(h.formatDate(date, "long")) +
            ". Choose a scheduled meeting date.",
          "warning"
        );
        sheet.innerHTML = SIS.ui.emptyState({
          title: "No class meeting",
          message: "The selected date is not part of this section's schedule.",
          compact: true
        });
        if (saveButton) saveButton.disabled = true;
        if (summary) summary.innerHTML = "";
        return;
      }

      var roster = h.attendanceForDate(db, section.id, date);
      alertBox(
        alert,
        "Recording attendance for " +
          util.html(h.formatDate(date, "long")) +
          ". Changes are saved for this date only.",
        "info"
      );

      if (!roster.length) {
        sheet.innerHTML = SIS.ui.emptyState({
          title: "No enrolled students",
          message: "Officially enrolled students will appear here."
        });
        if (saveButton) saveButton.disabled = true;
        if (summary) summary.innerHTML = "";
        return;
      }

      sheet.innerHTML =
        '<div class="table-wrap"><table class="data-table" style="min-width:830px">' +
        '<caption class="sr-only">Attendance sheet for ' +
        util.html(section.code) +
        "</caption>" +
        '<thead><tr><th scope="col">Student number</th><th scope="col">Student name</th>' +
        '<th scope="col">Status</th><th scope="col">Remarks</th></tr></thead><tbody>' +
        roster
          .map(function (entry) {
            var name = h.fullName(entry.student);
            return (
              '<tr data-detail-id="' +
              util.html(entry.detail.id) +
              '">' +
              "<td>" +
              util.html(entry.student.studentNo) +
              "</td>" +
              "<td><span class=\"cell-primary\">" +
              util.html(name) +
              '</span><span class="cell-secondary">' +
              util.html(h.findProgram(db, entry.student.programId).code) +
              " · Year " +
              entry.student.yearLevel +
              "</span></td>" +
              '<td><div class="attendance-options" role="radiogroup" aria-label="Attendance status for ' +
              util.html(name) +
              '">' +
              ["present", "absent", "late", "excused"]
                .map(function (value) {
                  return (
                    '<label class="attendance-option"><input type="radio" name="attendance-' +
                    util.html(entry.detail.id) +
                    '" value="' +
                    value +
                    '"' +
                    (entry.status.toLowerCase() === value ? " checked" : "") +
                    "><span>" +
                    statusLabel(value) +
                    "</span></label>"
                  );
                })
                .join("") +
              "</div></td>" +
              '<td><input class="input input--compact" data-attendance-remarks maxlength="120" placeholder="Optional" aria-label="Remarks for ' +
              util.html(name) +
              '" value="' +
              util.html(entry.remarks || "") +
              '"></td></tr>'
            );
          })
          .join("") +
        "</tbody></table></div>";

      if (saveButton) saveButton.disabled = false;
      paintSummary();
    }

    sectionSelect.addEventListener("change", function () {
      var section = currentSection();
      util.setQuery("section", section ? section.id : null);
      setDateForSection(section, "");
      renderSheet();
    });

    dateInput.addEventListener("change", renderSheet);

    sheet.addEventListener("change", function (event) {
      if (event.target.matches("input[type=radio]")) paintSummary();
    });

    if (history) {
      history.addEventListener("click", function (event) {
        var button = event.target.closest("[data-history-date]");
        if (!button) return;
        dateInput.value = button.getAttribute("data-history-date");
        renderSheet();
        sheet.scrollIntoView({ behavior: "smooth", block: "start" });
      });
    }

    if (saveButton) {
      saveButton.addEventListener("click", function () {
        var section = currentSection();
        var date = dateInput.value;
        if (!section || !date) return;
        var term = h.findTerm(db, section.termId);
        if (!term) return;

        if (date > h.DEMO_TODAY || date < term.startDate) {
          alertBox(alert, "The selected date is outside the allowed range.", "error");
          return;
        }

        var rows = sheet.querySelectorAll("[data-detail-id]");
        if (!rows.length) return;

        var restore = SIS.ui.buttonLoading(saveButton, "Saving attendance…");
        window.setTimeout(function () {
          var saved = 0;
          rows.forEach(function (row) {
            var detailId = row.getAttribute("data-detail-id");
            var selected = row.querySelector("input[type=radio]:checked");
            if (!selected) return;
            var remarks = row.querySelector("[data-attendance-remarks]");
            db.attendance[h.attendanceKey(detailId, date)] = {
              status: statusLabel(selected.value),
              remarks: remarks ? remarks.value.trim() : "",
              updatedAt: h.DEMO_TODAY
            };
            saved += 1;
          });
          SIS.store.save();
          restore();
          paintHistory(section);
          SIS.ui.toast("Attendance saved for " + h.formatDate(date, "medium") + " (" + saved + " students).");
        }, 320);
      });
    }

    setDateForSection(currentSection(), null);
    renderSheet();
  }

  /* ------------------------------------------------------------------------
     Grades
     ------------------------------------------------------------------------ */

  function ratingText(midterm, final) {
    var rating = h.computeFinalRating(midterm, final);
    return rating === null ? "—" : String(rating);
  }

  function ratingTone(midterm, final) {
    var rating = h.computeFinalRating(midterm, final);
    if (rating === null) return "grade-value--pending";
    return rating >= h.PASSING_GRADE ? "grade-value--pass" : "grade-value--fail";
  }

  function initGrades(context, options) {
    var opts = options || {};
    var canReopen = opts.canReopen === true;
    var db = SIS.store.get();
    var sections = (opts.sections || []).slice().sort(function (a, b) {
      var subjectA = h.findSubject(db, a.subjectId);
      var subjectB = h.findSubject(db, b.subjectId);
      return (subjectA ? subjectA.code : "").localeCompare(subjectB ? subjectB.code : "");
    });

    var sectionSelect = document.getElementById("grades-section");
    var meta = document.getElementById("grades-meta");
    var alert = document.getElementById("grades-alert");
    var sheet = document.getElementById("grades-sheet");
    var saveButton = document.getElementById("grades-save");
    var submitButton = document.getElementById("grades-submit");
    var reopenButton = document.getElementById("grades-reopen");
    var summary = document.getElementById("grades-summary");

    if (!sectionSelect || !sheet) return;

    if (reopenButton) reopenButton.hidden = !canReopen;

    if (!sections.length) {
      sectionSelect.innerHTML = '<option value="">No sections assigned</option>';
      sectionSelect.disabled = true;
      sheet.innerHTML = SIS.ui.emptyState({
        title: "No sections available",
        message:
          opts.emptyMessage ||
          "Only officially assigned sections can be used for grade recording."
      });
      if (meta) meta.innerHTML = "";
      if (summary) summary.innerHTML = "";
      if (saveButton) saveButton.disabled = true;
      if (submitButton) submitButton.disabled = true;
      if (reopenButton) reopenButton.disabled = true;
      return;
    }

    sectionSelect.innerHTML = sections
      .map(function (section) {
        return (
          '<option value="' + util.html(section.id) + '">' + util.html(sectionOptionLabel(db, section)) + "</option>"
        );
      })
      .join("");

    var requestedSection = util.query("section");
    var initial = sections.find(function (section) {
      return section.id === requestedSection;
    });
    sectionSelect.value = initial ? initial.id : sections[0].id;

    function currentSection() {
      return sections.find(function (section) {
        return section.id === sectionSelect.value;
      });
    }

    function gradeKey(entry, section) {
      return h.enrollmentKey(entry.enrollment.id, section.id);
    }

    function gradeFor(entry, section) {
      return db.grades[gradeKey(entry, section)] || null;
    }

    function paintSummary() {
      if (!summary) return;
      var inputs = sheet.querySelectorAll("[data-grade-row]");
      var ratings = [];
      var submitted = 0;

      inputs.forEach(function (row) {
        if (row.getAttribute("data-status") === "submitted") submitted += 1;
        var midterm = util.parseNumber(row.querySelector('[data-grade="midterm"]').value);
        var final = util.parseNumber(row.querySelector('[data-grade="final"]').value);
        if (midterm !== null && final !== null) {
          ratings.push(h.computeFinalRating(midterm, final));
        }
      });

      var average = ratings.length
        ? Math.round((ratings.reduce(function (sum, value) { return sum + value; }, 0) / ratings.length) * 100) / 100
        : null;
      var passed = ratings.filter(function (value) {
        return value >= h.PASSING_GRADE;
      }).length;
      var passRate = ratings.length ? Math.round((passed / ratings.length) * 100) : 0;

      summary.innerHTML =
        "<span>Encoded <strong>" +
        ratings.length +
        " of " +
        inputs.length +
        "</strong></span>" +
        "<span>Submitted <strong>" +
        submitted +
        "</strong></span>" +
        "<span>Class average <strong>" +
        (average === null ? "—" : average.toFixed(2)) +
        "</strong></span>" +
        "<span>Pass rate <strong>" +
        (ratings.length ? passRate + "%" : "—") +
        "</strong></span>";
    }

    function updateRowPreview(row) {
      var midterm = util.parseNumber(row.querySelector('[data-grade="midterm"]').value);
      var final = util.parseNumber(row.querySelector('[data-grade="final"]').value);
      var ratingCell = row.querySelector("[data-final-rating]");
      var remarksCell = row.querySelector("[data-remarks]");
      if (!ratingCell || !remarksCell) return;

      var rating = h.computeFinalRating(midterm, final);
      ratingCell.innerHTML =
        '<span class="grade-value ' +
        ratingTone(midterm, final) +
        '">' +
        (rating === null ? "—" : rating) +
        "</span>";
      var remarks = h.gradeRemarks(rating);
      remarksCell.innerHTML = SIS.ui.statusTag(
        remarks,
        remarks === "Passed" ? "success" : remarks === "Failed" ? "danger" : "warning"
      );
    }

    function renderSheet() {
      var section = currentSection();
      if (!section) return;
      meta.innerHTML = sectionMeta(db, section);
      var roster = h.sectionRoster(db, section.id);
      var submittedCount = 0;

      if (!roster.length) {
        alertBox(alert, "", "info");
        sheet.innerHTML = SIS.ui.emptyState({
          title: "No enrolled students",
          message: "Grades can be encoded once students are officially enrolled in this section."
        });
        if (summary) summary.innerHTML = "";
        if (saveButton) saveButton.disabled = true;
        if (submitButton) submitButton.disabled = true;
        if (reopenButton) reopenButton.disabled = true;
        return;
      }

      sheet.innerHTML =
        '<div class="table-wrap"><table class="data-table" style="min-width:900px">' +
        '<caption class="sr-only">Grade sheet for ' +
        util.html(section.code) +
        "</caption>" +
        '<thead><tr><th scope="col">Student number</th><th scope="col">Student name</th>' +
        '<th scope="col" class="is-numeric">Midterm</th><th scope="col" class="is-numeric">Final</th>' +
        '<th scope="col" class="is-numeric">Final rating</th><th scope="col">Remarks</th>' +
        '<th scope="col">Status</th></tr></thead><tbody>' +
        roster
          .map(function (entry) {
            var grade = gradeFor(entry, section);
            var submitted = grade && grade.status === "submitted";
            if (submitted) submittedCount += 1;
            var midterm = grade && grade.midterm !== null && grade.midterm !== undefined ? grade.midterm : "";
            var final = grade && grade.final !== null && grade.final !== undefined ? grade.final : "";
            var rating = h.computeFinalRating(midterm, final);
            var remarks = h.gradeRemarks(rating);
            var disabled = submitted ? " disabled" : "";

            return (
              '<tr data-grade-row data-status="' +
              (submitted ? "submitted" : "draft") +
              '" data-grade-key="' +
              util.html(gradeKey(entry, section)) +
              '" data-detail-id="' +
              util.html(entry.detail.id) +
              '">' +
              "<td>" +
              util.html(entry.student.studentNo) +
              "</td>" +
              "<td><span class=\"cell-primary\">" +
              util.html(h.fullName(entry.student)) +
              '</span><span class="cell-secondary">' +
              util.html(h.findProgram(db, entry.student.programId).code) +
              " · Year " +
              entry.student.yearLevel +
              "</span></td>" +
              '<td class="is-numeric"><input class="input input--compact input--number" type="number" min="0" max="100" step="0.01" data-grade="midterm" value="' +
              util.html(midterm) +
              '" aria-label="Midterm grade for ' +
              util.html(h.fullName(entry.student)) +
              '"' +
              disabled +
              "></td>" +
              '<td class="is-numeric"><input class="input input--compact input--number" type="number" min="0" max="100" step="0.01" data-grade="final" value="' +
              util.html(final) +
              '" aria-label="Final grade for ' +
              util.html(h.fullName(entry.student)) +
              '"' +
              disabled +
              "></td>" +
              '<td class="is-numeric" data-final-rating><span class="grade-value ' +
              ratingTone(midterm, final) +
              '">' +
              (rating === null ? "—" : rating) +
              "</span></td>" +
              "<td data-remarks>" +
              SIS.ui.statusTag(
                remarks,
                remarks === "Passed" ? "success" : remarks === "Failed" ? "danger" : "warning"
              ) +
              "</td>" +
              "<td>" +
              SIS.ui.statusTag(submitted ? "Submitted" : "Draft", submitted ? "success" : "warning") +
              "</td></tr>"
            );
          })
          .join("") +
        "</tbody></table></div>";

      if (submittedCount) {
        alertBox(
          alert,
          "This section has " +
            submittedCount +
            " submitted " +
            util.plural(submittedCount, "grade") +
            ". Submitted grades are read-only" +
            (canReopen
              ? "; use Reopen grades to make changes."
              : ". Contact the Registrar's Office if a correction is needed.") +
            ".",
          "info"
        );
      } else {
        alertBox(alert, "Draft grades can be saved and submitted when all ratings are complete.", "info");
      }

      if (saveButton) {
        saveButton.disabled = submittedCount === roster.length;
      }
      if (submitButton) {
        submitButton.disabled = false;
      }
      if (reopenButton) {
        reopenButton.disabled = submittedCount === 0;
      }
      paintSummary();
    }

    function readRows() {
      var rows = [];
      sheet.querySelectorAll("[data-grade-row]").forEach(function (row) {
        var midtermInput = row.querySelector('[data-grade="midterm"]');
        var finalInput = row.querySelector('[data-grade="final"]');
        rows.push({
          element: row,
          key: row.getAttribute("data-grade-key"),
          detailId: row.getAttribute("data-detail-id"),
          status: row.getAttribute("data-status"),
          midtermInput: midtermInput,
          finalInput: finalInput,
          midterm: util.parseNumber(midtermInput.value),
          final: util.parseNumber(finalInput.value)
        });
      });
      return rows;
    }

    function validateRows(rows, requireComplete) {
      var invalid = null;
      rows.forEach(function (row) {
        if (row.status === "submitted") return;
        if (row.midtermInput.value !== "" && (row.midterm === null || row.midterm < 0 || row.midterm > 100)) {
          invalid = row.midtermInput;
        } else if (row.finalInput.value !== "" && (row.final === null || row.final < 0 || row.final > 100)) {
          invalid = row.finalInput;
        } else if (requireComplete && (row.midterm === null || row.final === null)) {
          invalid = row.midterm === null ? row.midtermInput : row.finalInput;
        }
      });
      if (invalid) {
        invalid.focus();
        alertBox(
          alert,
          "Enter valid grades from 0 to 100. Final submission requires both midterm and final grades for every student.",
          "error"
        );
        return false;
      }
      return true;
    }

    sectionSelect.addEventListener("change", function () {
      var section = currentSection();
      util.setQuery("section", section ? section.id : null);
      renderSheet();
    });

    sheet.addEventListener("input", function (event) {
      var row = event.target.closest("[data-grade-row]");
      if (!row) return;
      updateRowPreview(row);
      paintSummary();
      if (event.target.getAttribute("aria-invalid") === "true") {
        event.target.removeAttribute("aria-invalid");
      }
    });

    if (saveButton) {
      saveButton.addEventListener("click", function () {
        var section = currentSection();
        if (!section) return;
        var rows = readRows();
        if (!validateRows(rows, false)) return;

        var restore = SIS.ui.buttonLoading(saveButton, "Saving draft…");
        window.setTimeout(function () {
          var saved = 0;
          rows.forEach(function (row) {
            if (row.status === "submitted") return;
            db.grades[row.key] = {
              midterm: row.midterm,
              final: row.final,
              status: "draft",
              encodedBy: context.user.id,
              encodedOn: h.DEMO_TODAY
            };
            saved += 1;
          });
          SIS.store.save();
          restore();
          renderSheet();
          SIS.ui.toast("Draft grades saved for " + saved + " " + util.plural(saved, "student") + ".");
        }, 320);
      });
    }

    if (submitButton) {
      submitButton.addEventListener("click", function () {
        var section = currentSection();
        if (!section) return;
        var rows = readRows();
        if (!validateRows(rows, true)) return;

        SIS.ui
          .confirm({
            title: "Submit grades?",
            message:
              "All grades for " +
              util.html(section.code) +
              " will be marked as submitted and become read-only for instructors.",
            details: "The Registrar's Office can reopen the section if a correction is needed.",
            confirmLabel: "Submit grades"
          })
          .then(function (confirmed) {
            if (!confirmed) return;
            var restore = SIS.ui.buttonLoading(submitButton, "Submitting…");
            window.setTimeout(function () {
              var submitted = 0;
              rows.forEach(function (row) {
                if (row.midterm === null || row.final === null) return;
                db.grades[row.key] = {
                  midterm: row.midterm,
                  final: row.final,
                  status: "submitted",
                  encodedBy: context.user.id,
                  encodedOn: h.DEMO_TODAY
                };
                submitted += 1;
              });
              SIS.store.save();
              restore();
              renderSheet();
              SIS.ui.toast("Grades submitted for " + submitted + " " + util.plural(submitted, "student") + ".");
            }, 360);
          });
      });
    }

    if (reopenButton) {
      reopenButton.addEventListener("click", function () {
        var section = currentSection();
        if (!section) return;
        var rows = readRows().filter(function (row) {
          return row.status === "submitted";
        });
        if (!rows.length) return;

        SIS.ui
          .confirm({
            title: "Reopen submitted grades?",
            message:
              "This makes all submitted grades for " +
              util.html(section.code) +
              " editable again. Use this only to correct a verified error.",
            confirmLabel: "Reopen grades",
            tone: "danger"
          })
          .then(function (confirmed) {
            if (!confirmed) return;
            var restore = SIS.ui.buttonLoading(reopenButton, "Reopening…");
            window.setTimeout(function () {
              rows.forEach(function (row) {
                var grade = db.grades[row.key];
                if (!grade) return;
                grade.status = "draft";
                grade.encodedOn = h.DEMO_TODAY;
              });
              SIS.store.save();
              restore();
              renderSheet();
              SIS.ui.toast("Grades reopened for editing.");
            }, 300);
          });
      });
    }

    renderSheet();
  }

  SIS.classwork = {
    initAttendance: initAttendance,
    initGrades: initGrades
  };
})();
