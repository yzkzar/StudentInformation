/* ==========================================================================
   Shared academic record renderer (admin and student views)
   ========================================================================== */

(function () {
  "use strict";

  var SIS = (window.SIS = window.SIS || {});
  var util = SIS.util;
  var h = SIS.mock.helpers;

  function gradeCells(row) {
    var grade = row.grade;
    var submitted = grade && grade.status === "submitted";
    var rating = submitted ? h.computeFinalRating(grade.midterm, grade.final) : null;
    var midterm = grade && grade.midterm !== null && grade.midterm !== undefined ? grade.midterm : null;
    var final = grade && grade.final !== null && grade.final !== undefined ? grade.final : null;
    var remarks = submitted ? h.gradeRemarks(rating) : "Pending";
    var tone = remarks === "Passed" ? "success" : remarks === "Failed" ? "danger" : "warning";

    return {
      midterm: midterm === null ? "—" : midterm,
      final: final === null ? "—" : final,
      rating: rating === null ? "Pending" : rating,
      equivalent: rating === null ? "—" : h.gradeEquivalent(rating).toFixed(2),
      remarks: SIS.ui.statusTag(remarks, tone),
      passed: submitted && rating !== null && rating >= h.PASSING_GRADE
    };
  }

  function termBlock(record) {
    var rows = record.rows;
    var earned = 0;
    var gradedUnits = 0;
    var gradePoints = 0;

    var body = rows
      .map(function (row) {
        var cells = gradeCells(row);
        if (cells.passed) earned += row.subject.units;
        if (cells.rating !== "Pending") {
          gradedUnits += row.subject.units;
          gradePoints += h.gradeEquivalent(Number(cells.rating)) * row.subject.units;
        }

        return (
          "<tr>" +
          '<td><span class="code">' +
          util.html(row.subject.code) +
          "</span></td>" +
          "<td>" +
          util.html(row.subject.title) +
          '<span class="cell-secondary">' +
          util.html(row.section.code + " · " + row.section.room) +
          "</span></td>" +
          '<td class="is-numeric">' +
          row.subject.units +
          "</td>" +
          '<td class="is-numeric">' +
          cells.midterm +
          "</td>" +
          '<td class="is-numeric">' +
          cells.final +
          "</td>" +
          '<td class="is-numeric"><span class="grade-value' +
          (cells.rating === "Pending"
            ? " grade-value--pending"
            : cells.passed
              ? " grade-value--pass"
              : " grade-value--fail") +
          '">' +
          cells.rating +
          "</span></td>" +
          '<td class="is-numeric">' +
          cells.equivalent +
          "</td>" +
          "<td>" +
          cells.remarks +
          "</td>" +
          "</tr>"
        );
      })
      .join("");

    var gpa = gradedUnits ? Math.round((gradePoints / gradedUnits) * 100) / 100 : null;
    var statusLabel = record.enrollment.status;
    if (statusLabel === "Enrolled" && !record.term.isActive) statusLabel = "Completed";

    return (
      '<section class="term-block">' +
      '<div class="term-block__head">' +
      "<div>" +
      '<h3 class="term-block__title">' +
      util.html(record.term.semester + " · AY " + record.term.schoolYear) +
      "</h3>" +
      '<p class="term-block__meta">' +
      util.html(record.enrollment.enrollmentNo) +
      " · Enrolled " +
      util.html(h.formatDate(record.enrollment.enrolledOn)) +
      "</p>" +
      "</div>" +
      '<div class="inline-list">' +
      SIS.ui.statusTag(statusLabel) +
      '<span class="term-block__meta">' +
      record.rows.length +
      " " +
      util.html(util.plural(record.rows.length, "subject")) +
      "</span>" +
      "</div>" +
      "</div>" +
      '<div class="table-wrap"><table class="data-table report-table" style="min-width:760px">' +
      '<caption class="sr-only">Grades for ' +
      util.html(record.term.semester + ", AY " + record.term.schoolYear) +
      "</caption>" +
      "<thead><tr>" +
      "<th scope=\"col\">Code</th>" +
      "<th scope=\"col\">Descriptive title</th>" +
      "<th scope=\"col\" class=\"is-numeric\">Units</th>" +
      "<th scope=\"col\" class=\"is-numeric\">Midterm</th>" +
      "<th scope=\"col\" class=\"is-numeric\">Final</th>" +
      "<th scope=\"col\" class=\"is-numeric\">Final rating</th>" +
      "<th scope=\"col\" class=\"is-numeric\">Equivalent</th>" +
      "<th scope=\"col\">Remarks</th>" +
      "</tr></thead><tbody>" +
      body +
      "</tbody></table></div>" +
      '<div class="term-block__foot">' +
      "<span>Units enrolled: <strong>" +
      record.units +
      "</strong></span>" +
      "<span>Units earned: <strong>" +
      earned +
      "</strong></span>" +
      "<span>Term GPA: <strong>" +
      (gpa === null ? "—" : gpa.toFixed(2)) +
      "</strong></span>" +
      "</div></section>"
    );
  }

  function summary(db, studentId) {
    var records = h.recordsForStudent(db, studentId);
    var totalUnits = 0;
    var earnedUnits = 0;
    var gradedUnits = 0;
    var points = 0;

    records.forEach(function (record) {
      totalUnits += record.units;
      record.rows.forEach(function (row) {
        var grade = row.grade;
        if (!grade || grade.status !== "submitted") return;
        var rating = h.computeFinalRating(grade.midterm, grade.final);
        if (rating === null) return;
        gradedUnits += row.subject.units;
        points += h.gradeEquivalent(rating) * row.subject.units;
        if (rating >= h.PASSING_GRADE) earnedUnits += row.subject.units;
      });
    });

    return {
      records: records,
      unitsEnrolled: totalUnits,
      unitsEarned: earnedUnits,
      gpa: gradedUnits ? Math.round((points / gradedUnits) * 100) / 100 : null,
      gradedUnits: gradedUnits
    };
  }

  function render(db, studentId) {
    var student = h.findStudent(db, studentId);
    if (!student) {
      return SIS.ui.emptyState({
        title: "Student record not found",
        message: "Select another student to view an academic record."
      });
    }

    var program = h.findProgram(db, student.programId);
    var records = h.recordsForStudent(db, studentId);
    var totals = summary(db, studentId);

    var header =
      '<div class="report-doc__head">' +
      "<div>" +
      '<p class="report-doc__school">' +
      util.html(db.school.name) +
      "</p>" +
      '<p class="report-doc__office">' +
      util.html(db.school.office) +
      " · " +
      util.html(db.school.address) +
      "</p>" +
      "</div>" +
      '<div class="report-doc__meta">' +
      "Academic record<br>" +
      "Generated " +
      util.html(h.formatDate(h.DEMO_TODAY, "long")) +
      "<br>Sample data" +
      "</div></div>" +
      '<h2 class="report-doc__title">Academic Record</h2>' +
      '<div class="transcript-head">' +
      "<div>" +
      "<h3>" +
      util.html(h.fullName(student)) +
      "</h3>" +
      '<div class="transcript-meta">' +
      "<span>Student no. <strong>" +
      util.html(student.studentNo) +
      "</strong></span>" +
      "<span>" +
      util.html(program ? program.code : "—") +
      " — " +
      util.html(program ? program.name : "—") +
      "</span>" +
      "<span>Year level <strong>" +
      student.yearLevel +
      "</strong></span>" +
      "<span>Status <strong>" +
      util.html(student.status) +
      "</strong></span>" +
      "</div></div>" +
      '<div class="transcript-meta">' +
      "<span>Birth date <strong>" +
      util.html(h.formatDate(student.birthDate)) +
      "</strong></span>" +
      "<span>Email <strong>" +
      util.html(student.email) +
      "</strong></span>" +
      "</div></div>";

    if (!records.length) {
      return (
        header +
        SIS.ui.emptyState({
          title: "No academic history yet",
          message: "Completed and current enrollments will appear here once they are recorded."
        })
      );
    }

    var terms = records
      .map(function (record) {
        return termBlock(record);
      })
      .join("");

    var overall =
      '<section class="term-block">' +
      '<div class="term-block__head">' +
      '<h3 class="term-block__title">Cumulative summary</h3>' +
      '<p class="term-block__meta">All terms on record</p>' +
      "</div>" +
      '<div class="record-facts" style="padding:0 0 var(--space-4)">' +
      '<div><p class="record-fact__label">Units earned</p><p class="record-fact__value">' +
      totals.unitsEarned +
      "</p></div>" +
      '<div><p class="record-fact__label">Graded units</p><p class="record-fact__value">' +
      totals.gradedUnits +
      "</p></div>" +
      '<div><p class="record-fact__label">Cumulative GPA</p><p class="record-fact__value">' +
      (totals.gpa === null ? "—" : totals.gpa.toFixed(2)) +
      "</p></div>" +
      "</div>" +
      '<p class="help-text">GPA is computed from final ratings using the sample grade scale. ' +
      "Pending grades are excluded until submitted.</p>" +
      "</section>" +
      '<div class="report-doc__foot">' +
      '<div class="inline-note">This academic record is a front-end prototype generated from sample data. It is not an official transcript.</div>' +
      '<div class="report-signature">Registrar</div>' +
      "</div>";

    return header + terms + overall;
  }

  SIS.records = {
    render: render,
    summary: summary
  };
})();
