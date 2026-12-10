/* ==========================================================================
   Student Information System — mock academic data
   --------------------------------------------------------------------------
   All names, accounts, grades, and records in this file are fictional sample
   data for the front-end prototype. Nothing here connects to SQL Server.
   ========================================================================== */

(function () {
  "use strict";

  var SIS = (window.SIS = window.SIS || {});

  var DEMO_TODAY = "2026-12-08";
  var ACADEMIC_YEAR = "2026–2027";
  var PASSING_GRADE = 75;
  var MAX_UNITS = 24;

  var SCHOOL = {
    name: "Northbridge College",
    shortName: "Northbridge",
    office: "Office of the Registrar",
    address: "142 Katipunan Avenue, Quezon City",
    system: "Student Information System",
    academicYear: ACADEMIC_YEAR,
    isMock: true
  };

  /* ------------------------------------------------------------------------
     Reference data
     ------------------------------------------------------------------------ */

  var terms = [
    {
      id: "T-2025-1",
      schoolYear: "2025–2026",
      semester: "First Semester",
      startDate: "2025-08-18",
      endDate: "2025-12-19",
      isActive: false
    },
    {
      id: "T-2025-2",
      schoolYear: "2025–2026",
      semester: "Second Semester",
      startDate: "2026-01-12",
      endDate: "2026-05-22",
      isActive: false
    },
    {
      id: "T-2026-1",
      schoolYear: "2026–2027",
      semester: "First Semester",
      startDate: "2026-08-17",
      endDate: "2026-12-18",
      isActive: true
    },
    {
      id: "T-2026-2",
      schoolYear: "2026–2027",
      semester: "Second Semester",
      startDate: "2027-01-11",
      endDate: "2027-05-21",
      isActive: false
    }
  ];

  var programs = [
    {
      id: "P-BSIT",
      code: "BSIT",
      name: "Bachelor of Science in Information Technology",
      description:
        "Application development, database systems, networking, and IT service management.",
      isActive: true
    },
    {
      id: "P-BSCS",
      code: "BSCS",
      name: "Bachelor of Science in Computer Science",
      description:
        "Algorithms, software engineering, operating systems, and computational theory.",
      isActive: true
    },
    {
      id: "P-BSIS",
      code: "BSIS",
      name: "Bachelor of Science in Information Systems",
      description:
        "Business process analysis, information systems design, and data management.",
      isActive: true
    },
    {
      id: "P-ACT",
      code: "ACT",
      name: "Associate in Computer Technology",
      description:
        "Two-year technical program for computer support and application development.",
      isActive: false
    }
  ];

  var subjects = [
    { id: "GE101", code: "GE101", title: "Understanding the Self", units: 3, prerequisiteId: "", isActive: true },
    { id: "GE102", code: "GE102", title: "Purposive Communication", units: 3, prerequisiteId: "", isActive: true },
    { id: "GE103", code: "GE103", title: "Readings in Philippine History", units: 3, prerequisiteId: "", isActive: true },
    { id: "GE104", code: "GE104", title: "The Contemporary World", units: 3, prerequisiteId: "", isActive: true },
    { id: "MATH101", code: "MATH101", title: "Mathematics in the Modern World", units: 3, prerequisiteId: "", isActive: true },
    { id: "IT101", code: "IT101", title: "Introduction to Computing", units: 3, prerequisiteId: "", isActive: true },
    { id: "IT102", code: "IT102", title: "Computer Programming 1", units: 3, prerequisiteId: "", isActive: true },
    { id: "IT110", code: "IT110", title: "Object-Oriented Programming", units: 3, prerequisiteId: "IT102", isActive: true },
    { id: "IT201", code: "IT201", title: "Data Structures and Algorithms", units: 3, prerequisiteId: "IT110", isActive: true },
    { id: "IT210", code: "IT210", title: "Database Management Systems", units: 3, prerequisiteId: "IT110", isActive: true },
    { id: "IT220", code: "IT220", title: "Data Communications and Networking", units: 3, prerequisiteId: "IT101", isActive: true },
    { id: "IT230", code: "IT230", title: "Web Systems and Technologies", units: 3, prerequisiteId: "IT110", isActive: true },
    { id: "IT301", code: "IT301", title: "Systems Integration and Architecture", units: 3, prerequisiteId: "IT210", isActive: true },
    { id: "CS201", code: "CS201", title: "Discrete Structures", units: 3, prerequisiteId: "MATH101", isActive: true },
    { id: "CS210", code: "CS210", title: "Operating Systems", units: 3, prerequisiteId: "IT110", isActive: true },
    { id: "PE101", code: "PE101", title: "Physical Fitness", units: 2, prerequisiteId: "", isActive: true },
    { id: "PE102", code: "PE102", title: "Rhythmic Activities", units: 2, prerequisiteId: "PE101", isActive: true },
    { id: "PE201", code: "PE201", title: "Physical Education 3", units: 2, prerequisiteId: "PE102", isActive: true },
    { id: "NSTP101", code: "NSTP101", title: "Civic Welfare Training Service 1", units: 3, prerequisiteId: "", isActive: true }
  ];

  var instructors = [
    {
      id: "INS-006",
      employeeNo: "EMP-006",
      firstName: "Liza",
      middleName: "Mercado",
      lastName: "Fernandez",
      email: "l.fernandez@northbridge.edu.ph",
      expertise: "Mathematics",
      isActive: true
    },
    {
      id: "INS-014",
      employeeNo: "EMP-014",
      firstName: "Ramon",
      middleName: "Lorenzo",
      lastName: "Salazar",
      email: "r.salazar@northbridge.edu.ph",
      expertise: "Information Technology",
      isActive: true
    },
    {
      id: "INS-021",
      employeeNo: "EMP-021",
      firstName: "Carla",
      middleName: "Jimenez",
      lastName: "Cruz",
      email: "c.cruz@northbridge.edu.ph",
      expertise: "Software Development",
      isActive: true
    },
    {
      id: "INS-027",
      employeeNo: "EMP-027",
      firstName: "Dennis",
      middleName: "Padilla",
      lastName: "Reyes",
      email: "d.reyes@northbridge.edu.ph",
      expertise: "Networking and Physical Education",
      isActive: true
    },
    {
      id: "INS-032",
      employeeNo: "EMP-032",
      firstName: "Grace",
      middleName: "Tan",
      lastName: "Lim",
      email: "g.lim@northbridge.edu.ph",
      expertise: "Languages and General Education",
      isActive: true
    },
    {
      id: "INS-038",
      employeeNo: "EMP-038",
      firstName: "Arnel",
      middleName: "Bautista",
      lastName: "Navarro",
      email: "a.navarro@northbridge.edu.ph",
      expertise: "National Service Training Program",
      isActive: true
    },
    {
      id: "INS-041",
      employeeNo: "EMP-041",
      firstName: "Marites",
      middleName: "Cruz",
      lastName: "Bautista",
      email: "m.bautista@northbridge.edu.ph",
      expertise: "Business Education",
      isActive: false
    }
  ];

  var students = [
    {
      id: "STU-0117",
      studentNo: "2025-0117",
      firstName: "Alyssa Marie",
      middleName: "Dizon",
      lastName: "Santos",
      birthDate: "2007-03-14",
      gender: "Female",
      address: "18 Mabini Street, Barangay San Roque, Quezon City",
      contactNo: "0917 482 1163",
      email: "alyssa.santos@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 2,
      status: "Active",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0102",
      studentNo: "2025-0102",
      firstName: "Juan Miguel",
      middleName: "Reyes",
      lastName: "Dela Cruz",
      birthDate: "2007-08-21",
      gender: "Male",
      address: "24 Sampaguita Street, Barangay Pinyahan, Quezon City",
      contactNo: "0918 335 2074",
      email: "juan.delacruz@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 2,
      status: "Active",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0108",
      studentNo: "2025-0108",
      firstName: "Bea Clarisse",
      middleName: "Torres",
      lastName: "Ong",
      birthDate: "2007-01-09",
      gender: "Female",
      address: "7 Camia Street, Barangay Kalusugan, Quezon City",
      contactNo: "0920 114 8835",
      email: "bea.ong@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 2,
      status: "Active",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0088",
      studentNo: "2024-0088",
      firstName: "Mark Angelo",
      middleName: "Salvador",
      lastName: "Villanueva",
      birthDate: "2005-11-30",
      gender: "Male",
      address: "31 Maginhawa Street, Barangay Sikatuna, Quezon City",
      contactNo: "0917 902 4451",
      email: "mark.villanueva@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 3,
      status: "Active",
      createdAt: "2024-06-04"
    },
    {
      id: "STU-0123",
      studentNo: "2025-0123",
      firstName: "Nicole Anne",
      middleName: "Pascual",
      lastName: "Ramos",
      birthDate: "2006-06-17",
      gender: "Female",
      address: "12 Lilac Street, Barangay Mariana, Quezon City",
      contactNo: "0916 771 3082",
      email: "nicole.ramos@student.northbridge.edu.ph",
      programId: "P-BSCS",
      yearLevel: 2,
      status: "Active",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0075",
      studentNo: "2024-0075",
      firstName: "Joshua",
      middleName: "Domingo",
      lastName: "Bautista",
      birthDate: "2004-04-12",
      gender: "Male",
      address: "88 Aurora Boulevard, Barangay Kaunlaran, Quezon City",
      contactNo: "0919 220 5567",
      email: "joshua.bautista@student.northbridge.edu.ph",
      programId: "P-BSCS",
      yearLevel: 3,
      status: "Active",
      createdAt: "2024-06-04"
    },
    {
      id: "STU-0131",
      studentNo: "2025-0131",
      firstName: "Faith",
      middleName: "Espinosa",
      lastName: "Mendoza",
      birthDate: "2006-09-05",
      gender: "Female",
      address: "5 Rosal Street, Barangay UP Village, Quezon City",
      contactNo: "0917 660 1928",
      email: "faith.mendoza@student.northbridge.edu.ph",
      programId: "P-BSIS",
      yearLevel: 2,
      status: "Active",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0069",
      studentNo: "2024-0069",
      firstName: "Gabriel",
      middleName: "Lopez",
      lastName: "Aquino",
      birthDate: "2005-02-26",
      gender: "Male",
      address: "19 Don Jose Street, Barangay Bagong Pag-asa, Quezon City",
      contactNo: "0921 447 0853",
      email: "gabriel.aquino@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 3,
      status: "Active",
      createdAt: "2024-06-04"
    },
    {
      id: "STU-0140",
      studentNo: "2025-0140",
      firstName: "Sophia Nicole",
      middleName: "Villar",
      lastName: "Garcia",
      birthDate: "2007-07-19",
      gender: "Female",
      address: "46 Agno Street, Barangay Tandang Sora, Quezon City",
      contactNo: "0917 553 7341",
      email: "sophia.garcia@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 2,
      status: "Active",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0054",
      studentNo: "2023-0054",
      firstName: "Daniel Joseph",
      middleName: "Mercado",
      lastName: "Lim",
      birthDate: "2003-12-03",
      gender: "Male",
      address: "2 Mapayapa Street, Barangay Krus na Ligas, Quezon City",
      contactNo: "0918 992 3306",
      email: "daniel.lim@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 4,
      status: "Active",
      createdAt: "2023-06-05"
    },
    {
      id: "STU-0115",
      studentNo: "2025-0115",
      firstName: "Ethan Kyle",
      middleName: "Bautista",
      lastName: "Navarro",
      birthDate: "2006-10-24",
      gender: "Male",
      address: "62 Molave Street, Barangay San Isidro, Quezon City",
      contactNo: "0920 883 4172",
      email: "ethan.navarro@student.northbridge.edu.ph",
      programId: "P-BSCS",
      yearLevel: 2,
      status: "Active",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0127",
      studentNo: "2025-0127",
      firstName: "Isabella Rose",
      middleName: "Cruz",
      lastName: "Torres",
      birthDate: "2006-05-08",
      gender: "Female",
      address: "9 Acacia Street, Barangay Batasan Hills, Quezon City",
      contactNo: "0917 336 5094",
      email: "isabella.torres@student.northbridge.edu.ph",
      programId: "P-BSCS",
      yearLevel: 2,
      status: "Active",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0091",
      studentNo: "2024-0091",
      firstName: "Patricia Mae",
      middleName: "Gonzales",
      lastName: "Flores",
      birthDate: "2005-03-15",
      gender: "Female",
      address: "14 Narra Street, Barangay Payatas, Quezon City",
      contactNo: "0919 741 2280",
      email: "patricia.flores@student.northbridge.edu.ph",
      programId: "P-BSIS",
      yearLevel: 3,
      status: "Active",
      createdAt: "2024-06-04"
    },
    {
      id: "STU-0136",
      studentNo: "2025-0136",
      firstName: "Rafael Antonio",
      middleName: "Diaz",
      lastName: "Pascual",
      birthDate: "2007-06-02",
      gender: "Male",
      address: "27 Mabolo Street, Barangay Holy Spirit, Quezon City",
      contactNo: "0921 509 6637",
      email: "rafael.pascual@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 2,
      status: "Active",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0144",
      studentNo: "2025-0144",
      firstName: "Camille Joy",
      middleName: "Santos",
      lastName: "Rivera",
      birthDate: "2007-02-12",
      gender: "Female",
      address: "3 Ilang Street, Barangay Bagong Silang, Quezon City",
      contactNo: "0917 120 7745",
      email: "camille.rivera@student.northbridge.edu.ph",
      programId: "P-BSIS",
      yearLevel: 2,
      status: "Active",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0082",
      studentNo: "2024-0082",
      firstName: "Jerome",
      middleName: "Pineda",
      lastName: "Castillo",
      birthDate: "2005-08-28",
      gender: "Male",
      address: "51 Kalayaan Avenue, Barangay Poblacion, Makati City",
      contactNo: "0918 274 9901",
      email: "jerome.castillo@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 3,
      status: "Active",
      createdAt: "2024-06-04"
    },
    {
      id: "STU-0109",
      studentNo: "2025-0109",
      firstName: "Hannah Nicole",
      middleName: "Lorenzo",
      lastName: "Domingo",
      birthDate: "2007-04-07",
      gender: "Female",
      address: "11 Dao Street, Barangay Talayan, Quezon City",
      contactNo: "0916 882 5510",
      email: "hannah.domingo@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 2,
      status: "Active",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0047",
      studentNo: "2023-0047",
      firstName: "Lorenzo Miguel",
      middleName: "Alonzo",
      lastName: "Tan",
      birthDate: "2003-07-22",
      gender: "Male",
      address: "6 Bignay Street, Barangay San Bartolome, Quezon City",
      contactNo: "0917 665 2190",
      email: "lorenzo.tan@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 4,
      status: "Graduated",
      createdAt: "2023-06-05"
    },
    {
      id: "STU-0152",
      studentNo: "2025-0152",
      firstName: "Angela Marie",
      middleName: "Fernandez",
      lastName: "Soriano",
      birthDate: "2006-11-11",
      gender: "Female",
      address: "40 Bayani Street, Barangay San Antonio, Pasig City",
      contactNo: "0920 335 4118",
      email: "angela.soriano@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 2,
      status: "Inactive",
      createdAt: "2025-06-02"
    },
    {
      id: "STU-0077",
      studentNo: "2024-0077",
      firstName: "Christian Paul",
      middleName: "Espiritu",
      lastName: "Mercado",
      birthDate: "2005-01-18",
      gender: "Male",
      address: "16 Banaba Street, Barangay Concepcion, Marikina City",
      contactNo: "0918 440 9032",
      email: "christian.mercado@student.northbridge.edu.ph",
      programId: "P-BSCS",
      yearLevel: 3,
      status: "Active",
      createdAt: "2024-06-04"
    },
    {
      id: "STU-0201",
      studentNo: "2026-0201",
      firstName: "Liam Andrei",
      middleName: "Castro",
      lastName: "Garcia",
      birthDate: "2008-09-14",
      gender: "Male",
      address: "22 Naranghita Street, Barangay Malanday, Valenzuela City",
      contactNo: "0917 228 6540",
      email: "liam.garcia@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 1,
      status: "Active",
      createdAt: "2026-06-01"
    },
    {
      id: "STU-0205",
      studentNo: "2026-0205",
      firstName: "Zoe Isabelle",
      middleName: "Manalo",
      lastName: "Ramos",
      birthDate: "2008-03-30",
      gender: "Female",
      address: "8 Kaimito Street, Barangay Malinta, Valenzuela City",
      contactNo: "0916 991 4023",
      email: "zoe.ramos@student.northbridge.edu.ph",
      programId: "P-BSCS",
      yearLevel: 1,
      status: "Active",
      createdAt: "2026-06-01"
    },
    {
      id: "STU-0210",
      studentNo: "2026-0210",
      firstName: "Noah Daniel",
      middleName: "Torres",
      lastName: "Santos",
      birthDate: "2008-12-06",
      gender: "Male",
      address: "13 Chico Street, Barangay Ugong, Valenzuela City",
      contactNo: "0921 775 2206",
      email: "noah.santos@student.northbridge.edu.ph",
      programId: "P-BSIT",
      yearLevel: 1,
      status: "Active",
      createdAt: "2026-06-01"
    },
    {
      id: "STU-0214",
      studentNo: "2026-0214",
      firstName: "Mia Sofia",
      middleName: "Lorenzo",
      lastName: "Villanueva",
      birthDate: "2008-05-23",
      gender: "Female",
      address: "35 Atis Street, Barangay Maysan, Valenzuela City",
      contactNo: "0917 330 8871",
      email: "mia.villanueva@student.northbridge.edu.ph",
      programId: "P-BSIS",
      yearLevel: 1,
      status: "Active",
      createdAt: "2026-06-01"
    }
  ];

  /* ------------------------------------------------------------------------
     Sections and schedules
     ------------------------------------------------------------------------ */

  var sections = [
    {
      id: "SEC-IT210-A",
      code: "IT210-A",
      subjectId: "IT210",
      termId: "T-2026-1",
      instructorId: "INS-014",
      room: "Lab 3",
      capacity: 30,
      programId: "P-BSIT",
      yearLevel: 2,
      schedules: [
        { day: "Tuesday", start: "09:00", end: "10:30" },
        { day: "Thursday", start: "09:00", end: "10:30" }
      ]
    },
    {
      id: "SEC-IT201-A",
      code: "IT201-A",
      subjectId: "IT201",
      termId: "T-2026-1",
      instructorId: "INS-014",
      room: "Room 204",
      capacity: 30,
      programId: "P-BSIT",
      yearLevel: 2,
      schedules: [
        { day: "Monday", start: "10:30", end: "12:00" },
        { day: "Wednesday", start: "10:30", end: "12:00" }
      ]
    },
    {
      id: "SEC-IT230-A",
      code: "IT230-A",
      subjectId: "IT230",
      termId: "T-2026-1",
      instructorId: "INS-021",
      room: "Lab 1",
      capacity: 28,
      programId: "P-BSIT",
      yearLevel: 2,
      schedules: [
        { day: "Monday", start: "13:00", end: "14:30" },
        { day: "Wednesday", start: "13:00", end: "14:30" }
      ]
    },
    {
      id: "SEC-IT220-A",
      code: "IT220-A",
      subjectId: "IT220",
      termId: "T-2026-1",
      instructorId: "INS-027",
      room: "Lab 2",
      capacity: 10,
      programId: "P-BSCS",
      yearLevel: 2,
      schedules: [
        { day: "Tuesday", start: "10:30", end: "12:00" },
        { day: "Friday", start: "10:30", end: "12:00" }
      ]
    },
    {
      id: "SEC-GE104-A",
      code: "GE104-A",
      subjectId: "GE104",
      termId: "T-2026-1",
      instructorId: "INS-032",
      room: "Room 301",
      capacity: 35,
      programId: "ALL",
      yearLevel: 2,
      schedules: [
        { day: "Tuesday", start: "13:00", end: "14:30" },
        { day: "Thursday", start: "13:00", end: "14:30" }
      ]
    },
    {
      id: "SEC-GE102-A",
      code: "GE102-A",
      subjectId: "GE102",
      termId: "T-2026-1",
      instructorId: "INS-032",
      room: "Room 302",
      capacity: 35,
      programId: "ALL",
      yearLevel: 1,
      schedules: [
        { day: "Monday", start: "09:00", end: "10:30" },
        { day: "Wednesday", start: "09:00", end: "10:30" }
      ]
    },
    {
      id: "SEC-MATH101-A",
      code: "MATH101-A",
      subjectId: "MATH101",
      termId: "T-2026-1",
      instructorId: "INS-006",
      room: "Room 303",
      capacity: 40,
      programId: "ALL",
      yearLevel: 1,
      schedules: [
        { day: "Monday", start: "08:00", end: "09:30" },
        { day: "Friday", start: "08:00", end: "09:30" }
      ]
    },
    {
      id: "SEC-CS201-A",
      code: "CS201-A",
      subjectId: "CS201",
      termId: "T-2026-1",
      instructorId: null,
      room: "Room 205",
      capacity: 30,
      programId: "P-BSCS",
      yearLevel: 2,
      schedules: [{ day: "Friday", start: "13:00", end: "16:00" }]
    },
    {
      id: "SEC-CS210-A",
      code: "CS210-A",
      subjectId: "CS210",
      termId: "T-2026-1",
      instructorId: null,
      room: "Lab 4",
      capacity: 25,
      programId: "P-BSCS",
      yearLevel: 3,
      schedules: [{ day: "Saturday", start: "08:00", end: "11:00" }]
    },
    {
      id: "SEC-PE201-A",
      code: "PE201-A",
      subjectId: "PE201",
      termId: "T-2026-1",
      instructorId: "INS-027",
      room: "Gymnasium",
      capacity: 45,
      programId: "ALL",
      yearLevel: 2,
      schedules: [{ day: "Wednesday", start: "15:00", end: "17:00" }]
    },
    {
      id: "SEC-IT301-A",
      code: "IT301-A",
      subjectId: "IT301",
      termId: "T-2026-1",
      instructorId: "INS-014",
      room: "Room 206",
      capacity: 25,
      programId: "P-BSIT",
      yearLevel: 3,
      schedules: [{ day: "Tuesday", start: "15:00", end: "17:00" }]
    },
    {
      id: "SEC-NSTP101-A",
      code: "NSTP101-A",
      subjectId: "NSTP101",
      termId: "T-2026-1",
      instructorId: "INS-038",
      room: "Room 304",
      capacity: 45,
      programId: "ALL",
      yearLevel: 1,
      schedules: [{ day: "Saturday", start: "13:00", end: "16:00" }]
    },
    {
      id: "SEC-IT102-B",
      code: "IT102-B",
      subjectId: "IT102",
      termId: "T-2026-1",
      instructorId: "INS-021",
      room: "Lab 1",
      capacity: 30,
      programId: "P-BSIT",
      yearLevel: 1,
      schedules: [
        { day: "Tuesday", start: "08:00", end: "09:30" },
        { day: "Thursday", start: "08:00", end: "09:30" }
      ]
    },
    {
      id: "SEC-IT101-A",
      code: "IT101-A",
      subjectId: "IT101",
      termId: "T-2026-1",
      instructorId: "INS-021",
      room: "Room 201",
      capacity: 40,
      programId: "P-BSIT",
      yearLevel: 1,
      schedules: [
        { day: "Monday", start: "08:00", end: "09:30" },
        { day: "Wednesday", start: "08:00", end: "09:30" }
      ]
    },
    {
      id: "SEC-GE101-A",
      code: "GE101-A",
      subjectId: "GE101",
      termId: "T-2026-1",
      instructorId: "INS-032",
      room: "Room 301",
      capacity: 40,
      programId: "ALL",
      yearLevel: 1,
      schedules: [
        { day: "Tuesday", start: "10:30", end: "12:00" },
        { day: "Thursday", start: "10:30", end: "12:00" }
      ]
    },
    {
      id: "SEC-PE101-A",
      code: "PE101-A",
      subjectId: "PE101",
      termId: "T-2026-1",
      instructorId: "INS-027",
      room: "Gymnasium",
      capacity: 45,
      programId: "ALL",
      yearLevel: 1,
      schedules: [{ day: "Friday", start: "15:00", end: "17:00" }]
    },

    /* Historical sections used by the sample transcript. */
    {
      id: "SEC-H-2025-1-GE101",
      code: "GE101-A",
      subjectId: "GE101",
      termId: "T-2025-1",
      instructorId: "INS-032",
      room: "Room 301",
      capacity: 40,
      programId: "ALL",
      yearLevel: 1,
      schedules: [
        { day: "Tuesday", start: "09:00", end: "10:30" },
        { day: "Thursday", start: "09:00", end: "10:30" }
      ]
    },
    {
      id: "SEC-H-2025-1-GE102",
      code: "GE102-A",
      subjectId: "GE102",
      termId: "T-2025-1",
      instructorId: "INS-032",
      room: "Room 302",
      capacity: 40,
      programId: "ALL",
      yearLevel: 1,
      schedules: [
        { day: "Monday", start: "10:30", end: "12:00" },
        { day: "Wednesday", start: "10:30", end: "12:00" }
      ]
    },
    {
      id: "SEC-H-2025-1-IT101",
      code: "IT101-A",
      subjectId: "IT101",
      termId: "T-2025-1",
      instructorId: "INS-021",
      room: "Room 201",
      capacity: 40,
      programId: "P-BSIT",
      yearLevel: 1,
      schedules: [
        { day: "Monday", start: "13:00", end: "14:30" },
        { day: "Wednesday", start: "13:00", end: "14:30" }
      ]
    },
    {
      id: "SEC-H-2025-1-IT102",
      code: "IT102-A",
      subjectId: "IT102",
      termId: "T-2025-1",
      instructorId: "INS-014",
      room: "Lab 1",
      capacity: 40,
      programId: "P-BSIT",
      yearLevel: 1,
      schedules: [
        { day: "Tuesday", start: "13:00", end: "14:30" },
        { day: "Thursday", start: "13:00", end: "14:30" }
      ]
    },
    {
      id: "SEC-H-2025-1-MATH101",
      code: "MATH101-A",
      subjectId: "MATH101",
      termId: "T-2025-1",
      instructorId: "INS-006",
      room: "Room 303",
      capacity: 40,
      programId: "ALL",
      yearLevel: 1,
      schedules: [{ day: "Friday", start: "08:00", end: "09:30" }]
    },
    {
      id: "SEC-H-2025-1-PE101",
      code: "PE101-A",
      subjectId: "PE101",
      termId: "T-2025-1",
      instructorId: "INS-027",
      room: "Gymnasium",
      capacity: 45,
      programId: "ALL",
      yearLevel: 1,
      schedules: [{ day: "Wednesday", start: "15:00", end: "17:00" }]
    },
    {
      id: "SEC-H-2025-2-IT110",
      code: "IT110-A",
      subjectId: "IT110",
      termId: "T-2025-2",
      instructorId: "INS-014",
      room: "Lab 2",
      capacity: 40,
      programId: "P-BSIT",
      yearLevel: 1,
      schedules: [
        { day: "Monday", start: "10:30", end: "12:00" },
        { day: "Wednesday", start: "10:30", end: "12:00" }
      ]
    },
    {
      id: "SEC-H-2025-2-IT220",
      code: "IT220-A",
      subjectId: "IT220",
      termId: "T-2025-2",
      instructorId: "INS-027",
      room: "Lab 2",
      capacity: 40,
      programId: "P-BSIT",
      yearLevel: 1,
      schedules: [
        { day: "Tuesday", start: "09:00", end: "10:30" },
        { day: "Thursday", start: "09:00", end: "10:30" }
      ]
    },
    {
      id: "SEC-H-2025-2-CS201",
      code: "CS201-A",
      subjectId: "CS201",
      termId: "T-2025-2",
      instructorId: "INS-006",
      room: "Room 205",
      capacity: 40,
      programId: "P-BSIT",
      yearLevel: 1,
      schedules: [{ day: "Friday", start: "10:00", end: "11:30" }]
    },
    {
      id: "SEC-H-2025-2-GE103",
      code: "GE103-A",
      subjectId: "GE103",
      termId: "T-2025-2",
      instructorId: "INS-032",
      room: "Room 301",
      capacity: 40,
      programId: "ALL",
      yearLevel: 1,
      schedules: [
        { day: "Tuesday", start: "13:00", end: "14:30" },
        { day: "Thursday", start: "13:00", end: "14:30" }
      ]
    },
    {
      id: "SEC-H-2025-2-PE102",
      code: "PE102-A",
      subjectId: "PE102",
      termId: "T-2025-2",
      instructorId: "INS-027",
      room: "Gymnasium",
      capacity: 45,
      programId: "ALL",
      yearLevel: 1,
      schedules: [{ day: "Wednesday", start: "15:00", end: "17:00" }]
    }
  ];

  /* ------------------------------------------------------------------------
     User accounts (mock only — plain passwords are demo credentials)
     ------------------------------------------------------------------------ */

  var users = [
    {
      id: "U-ADMIN-1",
      email: "admin@northbridge.edu.ph",
      password: "Admin@2026",
      role: "admin",
      displayName: "Regina M. Dela Cruz",
      position: "Registrar",
      linkedId: null,
      isActive: true,
      createdAt: "2024-05-20",
      lastLogin: "2026-12-08 07:42"
    },
    {
      id: "U-ADMIN-2",
      email: "p.santiago@northbridge.edu.ph",
      password: "Admin@2026",
      role: "admin",
      displayName: "Paolo R. Santiago",
      position: "Assistant Registrar",
      linkedId: null,
      isActive: true,
      createdAt: "2024-05-20",
      lastLogin: "2026-12-07 16:08"
    },
    {
      id: "U-INS-014",
      email: "r.salazar@northbridge.edu.ph",
      password: "Instructor@2026",
      role: "instructor",
      displayName: "Ramon L. Salazar",
      position: "Instructor",
      linkedId: "INS-014",
      isActive: true,
      createdAt: "2024-06-01",
      lastLogin: "2026-12-08 07:55"
    },
    {
      id: "U-INS-021",
      email: "c.cruz@northbridge.edu.ph",
      password: "Instructor@2026",
      role: "instructor",
      displayName: "Carla J. Cruz",
      position: "Instructor",
      linkedId: "INS-021",
      isActive: true,
      createdAt: "2024-06-01",
      lastLogin: "2026-12-07 09:12"
    },
    {
      id: "U-INS-027",
      email: "d.reyes@northbridge.edu.ph",
      password: "Instructor@2026",
      role: "instructor",
      displayName: "Dennis P. Reyes",
      position: "Instructor",
      linkedId: "INS-027",
      isActive: true,
      createdAt: "2024-06-01",
      lastLogin: "2026-12-07 13:30"
    },
    {
      id: "U-INS-038",
      email: "a.navarro@northbridge.edu.ph",
      password: "Instructor@2026",
      role: "instructor",
      displayName: "Arnel B. Navarro",
      position: "Instructor",
      linkedId: "INS-038",
      isActive: false,
      createdAt: "2024-06-01",
      lastLogin: "2026-09-30 10:05"
    },
    {
      id: "U-STU-0117",
      email: "alyssa.santos@student.northbridge.edu.ph",
      password: "Student@2026",
      role: "student",
      displayName: "Alyssa Marie D. Santos",
      position: "Student",
      linkedId: "STU-0117",
      isActive: true,
      createdAt: "2025-06-03",
      lastLogin: "2026-12-08 08:03"
    },
    {
      id: "U-STU-0102",
      email: "juan.delacruz@student.northbridge.edu.ph",
      password: "Student@2026",
      role: "student",
      displayName: "Juan Miguel R. Dela Cruz",
      position: "Student",
      linkedId: "STU-0102",
      isActive: true,
      createdAt: "2025-06-03",
      lastLogin: "2026-12-07 19:44"
    },
    {
      id: "U-STU-0123",
      email: "nicole.ramos@student.northbridge.edu.ph",
      password: "Student@2026",
      role: "student",
      displayName: "Nicole Anne P. Ramos",
      position: "Student",
      linkedId: "STU-0123",
      isActive: false,
      createdAt: "2025-06-03",
      lastLogin: "2026-10-18 11:22"
    },
    {
      id: "U-STU-0131",
      email: "faith.mendoza@student.northbridge.edu.ph",
      password: "Student@2026",
      role: "student",
      displayName: "Faith E. Mendoza",
      position: "Student",
      linkedId: "STU-0131",
      isActive: true,
      createdAt: "2025-06-03",
      lastLogin: "2026-12-06 21:15"
    },
    {
      id: "U-STU-0047",
      email: "lorenzo.tan@student.northbridge.edu.ph",
      password: "Student@2026",
      role: "student",
      displayName: "Lorenzo Miguel A. Tan",
      position: "Student",
      linkedId: "STU-0047",
      isActive: false,
      createdAt: "2023-06-06",
      lastLogin: "2026-06-12 15:10"
    }
  ];

  /* ------------------------------------------------------------------------
     Enrollments
     ------------------------------------------------------------------------ */

  var activeEnrollmentMap = {
    "STU-0117": ["SEC-IT210-A", "SEC-IT201-A", "SEC-IT230-A", "SEC-GE104-A", "SEC-PE201-A"],
    "STU-0102": ["SEC-IT210-A", "SEC-IT201-A", "SEC-IT220-A", "SEC-GE102-A", "SEC-NSTP101-A"],
    "STU-0108": ["SEC-IT210-A", "SEC-IT230-A", "SEC-GE104-A", "SEC-PE201-A"],
    "STU-0088": ["SEC-IT220-A", "SEC-IT301-A"],
    "STU-0123": ["SEC-IT201-A", "SEC-IT220-A", "SEC-MATH101-A", "SEC-CS201-A", "SEC-NSTP101-A"],
    "STU-0075": ["SEC-IT220-A", "SEC-CS201-A", "SEC-CS210-A", "SEC-IT301-A"],
    "STU-0131": ["SEC-IT230-A", "SEC-GE104-A", "SEC-GE102-A", "SEC-MATH101-A", "SEC-NSTP101-A"],
    "STU-0069": ["SEC-IT210-A", "SEC-IT230-A", "SEC-IT220-A", "SEC-IT301-A"],
    "STU-0140": ["SEC-IT210-A", "SEC-IT201-A", "SEC-GE104-A", "SEC-GE102-A", "SEC-NSTP101-A"],
    "STU-0054": ["SEC-CS210-A", "SEC-IT301-A"],
    "STU-0115": ["SEC-IT210-A", "SEC-IT201-A", "SEC-IT220-A", "SEC-CS201-A", "SEC-CS210-A", "SEC-NSTP101-A"],
    "STU-0127": ["SEC-IT230-A", "SEC-IT220-A", "SEC-GE104-A", "SEC-MATH101-A", "SEC-PE201-A"],
    "STU-0091": ["SEC-IT210-A", "SEC-IT230-A", "SEC-IT220-A", "SEC-GE102-A", "SEC-IT301-A", "SEC-NSTP101-A"],
    "STU-0082": ["SEC-IT220-A", "SEC-CS201-A", "SEC-CS210-A"],
    "STU-0109": ["SEC-IT201-A", "SEC-IT230-A", "SEC-GE104-A", "SEC-GE102-A", "SEC-MATH101-A", "SEC-PE201-A"],
    "STU-0077": ["SEC-IT210-A", "SEC-IT220-A", "SEC-CS201-A"],
    "STU-0201": ["SEC-IT102-B", "SEC-IT101-A", "SEC-GE101-A", "SEC-PE101-A"],
    "STU-0205": ["SEC-IT102-B", "SEC-IT101-A", "SEC-GE101-A", "SEC-PE101-A"],
    "STU-0210": ["SEC-IT102-B", "SEC-IT101-A", "SEC-GE101-A", "SEC-PE101-A"],
    "STU-0214": ["SEC-IT102-B", "SEC-IT101-A", "SEC-GE101-A", "SEC-PE101-A"]
  };

  var enrollmentSequence = 413;

  function buildEnrollment(studentId, sectionIds, options) {
    var opts = options || {};
    var sequence = opts.enrollmentNo || "EN-2026-" + String(enrollmentSequence++).padStart(4, "0");
    var enrollment = {
      id: sequence,
      enrollmentNo: sequence,
      studentId: studentId,
      termId: opts.termId || "T-2026-1",
      enrolledOn: opts.enrolledOn || "2026-08-17",
      status: opts.status || "Enrolled",
      enrolledBy: "U-ADMIN-1",
      details: sectionIds.map(function (sectionId, index) {
        return {
          id: "ED-" + sequence.replace(/[^A-Za-z0-9]/g, "") + "-" + (index + 1),
          sectionId: sectionId,
          status: opts.detailStatus || "Enrolled"
        };
      })
    };
    return enrollment;
  }

  var enrollments = [];

  enrollments.push(
    buildEnrollment("STU-0117", activeEnrollmentMap["STU-0117"], {
      enrollmentNo: "EN-2026-0412",
      enrolledOn: "2026-08-17"
    })
  );

  Object.keys(activeEnrollmentMap).forEach(function (studentId, index) {
    if (studentId === "STU-0117") return;
    var dates = ["2026-08-17", "2026-08-18", "2026-08-19", "2026-08-20", "2026-08-21"];
    enrollments.push(
      buildEnrollment(studentId, activeEnrollmentMap[studentId], {
        enrolledOn: dates[index % dates.length]
      })
    );
  });

  enrollments.push(
    buildEnrollment("STU-0136", ["SEC-IT201-A", "SEC-MATH101-A"], {
      enrollmentNo: "EN-2026-0435",
      enrolledOn: "2026-08-17",
      status: "Dropped",
      detailStatus: "Dropped"
    })
  );

  enrollments.push(
    buildEnrollment("STU-0144", ["SEC-IT230-A", "SEC-GE102-A"], {
      enrollmentNo: "EN-2026-0436",
      enrolledOn: "2026-08-17",
      status: "Voided",
      detailStatus: "Voided"
    })
  );

  enrollments.push(
    buildEnrollment(
      "STU-0117",
      [
        "SEC-H-2025-1-GE101",
        "SEC-H-2025-1-GE102",
        "SEC-H-2025-1-IT101",
        "SEC-H-2025-1-IT102",
        "SEC-H-2025-1-MATH101",
        "SEC-H-2025-1-PE101"
      ],
      {
        enrollmentNo: "EN-2025-1180",
        termId: "T-2025-1",
        enrolledOn: "2025-08-18"
      }
    )
  );

  enrollments.push(
    buildEnrollment(
      "STU-0117",
      [
        "SEC-H-2025-2-IT110",
        "SEC-H-2025-2-IT220",
        "SEC-H-2025-2-CS201",
        "SEC-H-2025-2-GE103",
        "SEC-H-2025-2-PE102"
      ],
      {
        enrollmentNo: "EN-2025-1204",
        termId: "T-2025-2",
        enrolledOn: "2026-01-12"
      }
    )
  );

  /* ------------------------------------------------------------------------
     Grades
     ------------------------------------------------------------------------ */

  var explicitGrades = {
    "EN-2026-0412|SEC-IT210-A": { midterm: 88, final: 90, status: "submitted" },
    "EN-2026-0412|SEC-IT201-A": { midterm: 92, final: 91, status: "submitted" },
    "EN-2026-0412|SEC-IT230-A": { midterm: 86, final: null, status: "draft" },
    "EN-2026-0412|SEC-GE104-A": { midterm: 90, final: 92, status: "submitted" },
    "EN-2026-0412|SEC-PE201-A": { midterm: 95, final: 96, status: "submitted" },
    "EN-2025-1180|SEC-H-2025-1-GE101": { midterm: 92, final: 92, status: "submitted" },
    "EN-2025-1180|SEC-H-2025-1-GE102": { midterm: 89, final: 89, status: "submitted" },
    "EN-2025-1180|SEC-H-2025-1-IT101": { midterm: 94, final: 94, status: "submitted" },
    "EN-2025-1180|SEC-H-2025-1-IT102": { midterm: 86, final: 86, status: "submitted" },
    "EN-2025-1180|SEC-H-2025-1-MATH101": { midterm: 88, final: 88, status: "submitted" },
    "EN-2025-1180|SEC-H-2025-1-PE101": { midterm: 96, final: 96, status: "submitted" },
    "EN-2025-1204|SEC-H-2025-2-IT110": { midterm: 91, final: 91, status: "submitted" },
    "EN-2025-1204|SEC-H-2025-2-IT220": { midterm: 89, final: 89, status: "submitted" },
    "EN-2025-1204|SEC-H-2025-2-CS201": { midterm: 85, final: 85, status: "submitted" },
    "EN-2025-1204|SEC-H-2025-2-GE103": { midterm: 92, final: 92, status: "submitted" },
    "EN-2025-1204|SEC-H-2025-2-PE102": { midterm: 93, final: 93, status: "submitted" }
  };

  var forcedSubmittedSections = ["SEC-IT301-A", "SEC-PE201-A", "SEC-PE101-A", "SEC-CS210-A"];
  var forcedDraftSections = ["SEC-CS201-A", "SEC-IT102-B", "SEC-GE101-A"];

  function hashString(value) {
    var hash = 2166136261;
    for (var i = 0; i < value.length; i += 1) {
      hash ^= value.charCodeAt(i);
      hash = Math.imul(hash, 16777619);
    }
    return hash >>> 0;
  }

  function clamp(value, min, max) {
    return Math.min(max, Math.max(min, value));
  }

  var gradeKey = function (enrollmentId, sectionId) {
    return enrollmentId + "|" + sectionId;
  };

  function generatedGrade(key, section) {
    var seed = hashString(key);
    var midterm = 78 + (seed % 17);
    var final = clamp(midterm + ((hashString(key + ":final") % 9) - 4), 75, 98);
    var isDraft = seed % 10 < 3;

    if (forcedSubmittedSections.indexOf(section.id) !== -1) isDraft = false;
    if (forcedDraftSections.indexOf(section.id) !== -1) isDraft = true;

    return {
      midterm: midterm,
      final: isDraft && seed % 4 === 0 ? null : final,
      status: isDraft ? "draft" : "submitted",
      encodedBy: section.instructorId || "U-ADMIN-1",
      encodedOn: "2026-12-0" + (1 + (seed % 7))
    };
  }

  var grades = {};

  enrollments.forEach(function (enrollment) {
    if (enrollment.status !== "Enrolled") return;

    enrollment.details.forEach(function (detail) {
      if (detail.status !== "Enrolled") return;
      var key = gradeKey(enrollment.id, detail.sectionId);
      var section = sections.find(function (item) {
        return item.id === detail.sectionId;
      });
      if (!section) return;

      if (explicitGrades[key]) {
        grades[key] = Object.assign({}, explicitGrades[key], {
          encodedBy: section.instructorId || "U-ADMIN-1",
          encodedOn: enrollment.termId === "T-2026-1" ? "2026-12-03" : "2025-12-18"
        });
      } else if (enrollment.termId === "T-2026-1") {
        grades[key] = generatedGrade(key, section);
      }
    });
  });

  /* ------------------------------------------------------------------------
     Helpers
     ------------------------------------------------------------------------ */

  var MONTHS = [
    "January",
    "February",
    "March",
    "April",
    "May",
    "June",
    "July",
    "August",
    "September",
    "October",
    "November",
    "December"
  ];
  var DAYS = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
  var DAY_SHORT = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];

  function parseISODate(iso) {
    var parts = String(iso).split("-").map(Number);
    return new Date(Date.UTC(parts[0], parts[1] - 1, parts[2]));
  }

  function toISODate(date) {
    return date.toISOString().slice(0, 10);
  }

  function formatDate(iso, style) {
    if (!iso) return "—";
    var date = parseISODate(iso);
    var day = date.getUTCDate();
    var month = MONTHS[date.getUTCMonth()];
    var year = date.getUTCFullYear();

    if (style === "long") {
      return DAYS[date.getUTCDay()] + ", " + month + " " + day + ", " + year;
    }
    if (style === "medium") {
      return DAYS[date.getUTCDay()].slice(0, 3) + ", " + month.slice(0, 3) + " " + day + ", " + year;
    }
    if (style === "day") {
      return DAYS[date.getUTCDay()] + ", " + month + " " + day;
    }
    if (style === "numeric") {
      return String(date.getUTCMonth() + 1).padStart(2, "0") + "/" + String(day).padStart(2, "0") + "/" + year;
    }
    return month.slice(0, 3) + " " + day + ", " + year;
  }

  function formatTime(value) {
    if (!value) return "—";
    var parts = value.split(":").map(Number);
    var hour = parts[0];
    var minute = parts[1];
    var suffix = hour >= 12 ? "PM" : "AM";
    var displayHour = hour % 12 || 12;
    return displayHour + ":" + String(minute).padStart(2, "0") + " " + suffix;
  }

  function formatTimeRange(start, end) {
    var from = formatTime(start);
    var to = formatTime(end);
    if (!start || !end) return from + "–" + to;
    if (from.slice(-2) === to.slice(-2)) {
      return from.slice(0, -3) + "–" + to;
    }
    return from + "–" + to;
  }

  function todayISO() {
    return DEMO_TODAY;
  }

  function weekday(iso) {
    return DAYS[parseISODate(iso).getUTCDay()];
  }

  function fullName(student, lastNameFirst) {
    if (!student) return "—";
    var middle = student.middleName ? " " + student.middleName.charAt(0) + "." : "";
    if (lastNameFirst) {
      return student.lastName + ", " + student.firstName + middle;
    }
    return student.firstName + middle + " " + student.lastName;
  }

  function instructorName(instructor, lastNameFirst) {
    if (!instructor) return "Unassigned";
    var middle = instructor.middleName ? " " + instructor.middleName.charAt(0) + "." : "";
    if (lastNameFirst) {
      return instructor.lastName + ", " + instructor.firstName + middle;
    }
    return instructor.firstName + middle + " " + instructor.lastName;
  }

  function findTerm(db, termId) {
    return (db.terms || terms).find(function (term) {
      return term.id === termId;
    });
  }

  function activeTerm(db) {
    return (db.terms || terms).find(function (term) {
      return term.isActive;
    });
  }

  function termLabel(term) {
    if (!term) return "—";
    return term.schoolYear + " · " + term.semester;
  }

  function termShort(term) {
    if (!term) return "—";
    return term.semester.replace(" Semester", " Sem") + ", AY " + term.schoolYear;
  }

  function findProgram(db, programId) {
    return (db.programs || programs).find(function (program) {
      return program.id === programId;
    });
  }

  function findSubject(db, subjectId) {
    return (db.subjects || subjects).find(function (subject) {
      return subject.id === subjectId || subject.code === subjectId;
    });
  }

  function findInstructor(db, instructorId) {
    return (db.instructors || instructors).find(function (instructor) {
      return instructor.id === instructorId;
    });
  }

  function findSection(db, sectionId) {
    return (db.sections || sections).find(function (section) {
      return section.id === sectionId;
    });
  }

  function findStudent(db, studentId) {
    return (db.students || students).find(function (student) {
      return student.id === studentId;
    });
  }

  function enrollmentKey(enrollmentId, sectionId) {
    return enrollmentId + "|" + sectionId;
  }

  function enrollmentFor(db, studentId, termId) {
    return (db.enrollments || enrollments).find(function (enrollment) {
      return enrollment.studentId === studentId && enrollment.termId === termId;
    });
  }

  function activeEnrollmentFor(db, studentId, termId) {
    return (db.enrollments || enrollments).find(function (enrollment) {
      return (
        enrollment.studentId === studentId &&
        enrollment.termId === termId &&
        enrollment.status === "Enrolled"
      );
    });
  }

  function enrollmentStatus(db, studentId, termId) {
    var enrollment = enrollmentFor(db, studentId, termId);
    if (!enrollment) return "Not enrolled";
    return enrollment.status;
  }

  function sectionRoster(db, sectionId) {
    var section = findSection(db, sectionId);
    if (!section) return [];
    var roster = [];

    (db.enrollments || enrollments).forEach(function (enrollment) {
      if (enrollment.termId !== section.termId || enrollment.status !== "Enrolled") return;
      enrollment.details.forEach(function (detail) {
        if (detail.sectionId !== sectionId || detail.status !== "Enrolled") return;
        var student = findStudent(db, enrollment.studentId);
        if (!student) return;
        roster.push({
          student: student,
          enrollment: enrollment,
          detail: detail,
          grade: (db.grades || grades)[enrollmentKey(enrollment.id, sectionId)] || null
        });
      });
    });

    return roster.sort(function (a, b) {
      return a.student.lastName.localeCompare(b.student.lastName);
    });
  }

  function sectionEnrolledCount(db, sectionId) {
    return sectionRoster(db, sectionId).length;
  }

  function sectionSlotsLeft(db, sectionId) {
    var section = findSection(db, sectionId);
    if (!section) return 0;
    return Math.max(0, section.capacity - sectionEnrolledCount(db, sectionId));
  }

  function sectionDetails(db, enrollment) {
    if (!enrollment) return [];
    return enrollment.details
      .filter(function (detail) {
        return detail.status === "Enrolled";
      })
      .map(function (detail) {
        var section = findSection(db, detail.sectionId);
        var subject = section ? findSubject(db, section.subjectId) : null;
        var instructor = section ? findInstructor(db, section.instructorId) : null;
        return {
          detail: detail,
          section: section,
          subject: subject,
          instructor: instructor,
          grade: (db.grades || grades)[enrollmentKey(enrollment.id, detail.sectionId)] || null
        };
      })
      .filter(function (row) {
        return row.section && row.subject;
      });
  }

  function enrollmentUnits(db, enrollment) {
    return sectionDetails(db, enrollment).reduce(function (total, row) {
      return total + (row.subject.units || 0);
    }, 0);
  }

  function computeFinalRating(midterm, final) {
    if (midterm === null || midterm === undefined || midterm === "") return null;
    if (final === null || final === undefined || final === "") return null;
    return Math.round(((Number(midterm) + Number(final)) / 2) * 100) / 100;
  }

  function gradeRemarks(rating) {
    if (rating === null || rating === undefined) return "Pending";
    return rating >= PASSING_GRADE ? "Passed" : "Failed";
  }

  function gradeEquivalent(rating) {
    if (rating === null || rating === undefined) return "—";
    if (rating >= 97) return 1.0;
    if (rating >= 94) return 1.25;
    if (rating >= 91) return 1.5;
    if (rating >= 88) return 1.75;
    if (rating >= 85) return 2.0;
    if (rating >= 82) return 2.25;
    if (rating >= 79) return 2.5;
    if (rating >= 76) return 2.75;
    if (rating >= 75) return 3.0;
    return 5.0;
  }

  function termGpa(rows) {
    var units = 0;
    var points = 0;
    rows.forEach(function (row) {
      var rating = row.grade ? computeFinalRating(row.grade.midterm, row.grade.final) : null;
      if (rating === null) return;
      units += row.subject.units;
      points += gradeEquivalent(rating) * row.subject.units;
    });
    if (!units) return null;
    return Math.round((points / units) * 100) / 100;
  }

  function recordsForStudent(db, studentId) {
    var result = [];
    (db.enrollments || enrollments)
      .filter(function (enrollment) {
        return enrollment.studentId === studentId;
      })
      .forEach(function (enrollment) {
        var term = findTerm(db, enrollment.termId);
        var rows = sectionDetails(db, enrollment);
        if (!term || !rows.length) return;
        var units = rows.reduce(function (total, row) {
          return total + row.subject.units;
        }, 0);
        result.push({
          enrollment: enrollment,
          term: term,
          rows: rows,
          units: units,
          gpa: termGpa(rows)
        });
      });
    result.sort(function (a, b) {
      return b.term.startDate.localeCompare(a.term.startDate);
    });
    return result;
  }

  function meetingDates(section, term, upTo) {
    if (!section || !term) return [];
    var start = parseISODate(term.startDate);
    var end = parseISODate(term.endDate);
    var limit = parseISODate(upTo || DEMO_TODAY);
    if (limit < end) end = limit;
    if (end < start) return [];

    var wantedDays = section.schedules.map(function (schedule) {
      return schedule.day;
    });
    var dates = [];
    var cursor = new Date(start.getTime());

    while (cursor <= end) {
      if (wantedDays.indexOf(DAYS[cursor.getUTCDay()]) !== -1) {
        dates.push(toISODate(cursor));
      }
      cursor.setUTCDate(cursor.getUTCDate() + 1);
    }
    return dates;
  }

  function attendanceKey(detailId, date) {
    return detailId + "|" + date;
  }

  function generatedAttendanceStatus(detail, date) {
    var seed = hashString(detail.id + "|" + date);
    var bucket = seed % 100;
    if (detail.studentId === "STU-0117") {
      if (bucket < 92) return "Present";
      if (bucket < 95) return "Late";
      if (bucket < 98) return "Excused";
      return "Absent";
    }
    if (bucket < 88) return "Present";
    if (bucket < 94) return "Absent";
    if (bucket < 98) return "Late";
    return "Excused";
  }

  function attendanceFor(db, detail, student, date) {
    var key = attendanceKey(detail.id, date);
    var override = (db.attendance || {})[key];
    if (override) {
      return { status: override.status, remarks: override.remarks || "", overridden: true };
    }
    var copy = Object.assign({}, detail, { studentId: student ? student.id : "" });
    return { status: generatedAttendanceStatus(copy, date), remarks: "", overridden: false };
  }

  function attendanceForDate(db, sectionId, date) {
    var section = findSection(db, sectionId);
    if (!section) return [];
    return sectionRoster(db, sectionId).map(function (entry) {
      var record = attendanceFor(db, entry.detail, entry.student, date);
      return {
        student: entry.student,
        detail: entry.detail,
        enrollment: entry.enrollment,
        status: record.status,
        remarks: record.remarks,
        overridden: record.overridden
      };
    });
  }

  function attendanceHistory(db, sectionId, limit) {
    var section = findSection(db, sectionId);
    if (!section) return [];
    var term = findTerm(db, section.termId);
    if (!term) return [];
    var dates = meetingDates(section, term, DEMO_TODAY).slice().reverse();
    var history = dates.map(function (date) {
      var records = attendanceForDate(db, sectionId, date);
      var counts = { Present: 0, Absent: 0, Late: 0, Excused: 0 };
      records.forEach(function (record) {
        if (counts[record.status] !== undefined) counts[record.status] += 1;
      });
      return {
        date: date,
        total: records.length,
        counts: counts
      };
    });
    return limit ? history.slice(0, limit) : history;
  }

  function studentAttendance(db, studentId, termId) {
    var enrollment = activeEnrollmentFor(db, studentId, termId);
    if (!enrollment) return [];
    return sectionDetails(db, enrollment).map(function (row) {
      var term = findTerm(db, enrollment.termId);
      var dates = meetingDates(row.section, term, DEMO_TODAY);
      var counts = { Present: 0, Absent: 0, Late: 0, Excused: 0 };
      var records = dates.map(function (date) {
        var record = attendanceFor(db, row.detail, findStudent(db, studentId), date);
        if (counts[record.status] !== undefined) counts[record.status] += 1;
        return { date: date, status: record.status, remarks: record.remarks };
      });
      var total = records.length;
      var attended = counts.Present + counts.Late + counts.Excused;
      return {
        row: row,
        records: records,
        total: total,
        counts: counts,
        rate: total ? Math.round((attended / total) * 100) : 0
      };
    });
  }

  function prerequisiteStatus(db, studentId, subject) {
    if (!subject || !subject.prerequisiteId) {
      return { required: false, met: true, code: null };
    }
    var prereq = findSubject(db, subject.prerequisiteId);
    if (!prereq) return { required: false, met: true, code: null };

    var passed = false;
    (db.enrollments || enrollments).forEach(function (enrollment) {
      if (enrollment.studentId !== studentId || enrollment.status !== "Enrolled") return;
      enrollment.details.forEach(function (detail) {
        if (detail.status !== "Enrolled") return;
        var section = findSection(db, detail.sectionId);
        if (!section || section.subjectId !== prereq.id) return;
        var grade = (db.grades || grades)[enrollmentKey(enrollment.id, section.id)];
        if (!grade || grade.status !== "submitted") return;
        var rating = computeFinalRating(grade.midterm, grade.final);
        if (rating !== null && rating >= PASSING_GRADE) passed = true;
      });
    });

    return { required: true, met: passed, code: prereq.code };
  }

  function subjectTaken(db, studentId, subjectId) {
    var taken = false;
    (db.enrollments || enrollments).forEach(function (enrollment) {
      if (enrollment.studentId !== studentId) return;
      enrollment.details.forEach(function (detail) {
        if (detail.status !== "Enrolled") return;
        var section = findSection(db, detail.sectionId);
        if (section && section.subjectId === subjectId) taken = true;
      });
    });
    return taken;
  }

  function scheduleText(section) {
    if (!section) return "—";
    var groups = {};
    section.schedules.forEach(function (schedule) {
      var key = schedule.start + "–" + schedule.end;
      if (!groups[key]) groups[key] = [];
      groups[key].push(schedule.day.slice(0, 3));
    });
    return Object.keys(groups)
      .map(function (key) {
        var parts = key.split("–");
        return groups[key].join("/") + " · " + formatTimeRange(parts[0], parts[1]);
      })
      .join("; ");
  }

  function scheduleLines(section) {
    if (!section) return [];
    return section.schedules.map(function (schedule) {
      return {
        day: schedule.day,
        start: schedule.start,
        end: schedule.end,
        text: schedule.day.slice(0, 3) + " · " + formatTimeRange(schedule.start, schedule.end),
        time: formatTimeRange(schedule.start, schedule.end)
      };
    });
  }

  function sectionsForInstructor(db, instructorId, termId) {
    return (db.sections || sections)
      .filter(function (section) {
        return section.instructorId === instructorId && (!termId || section.termId === termId);
      })
      .sort(function (a, b) {
        var subjectA = findSubject(db, a.subjectId);
        var subjectB = findSubject(db, b.subjectId);
        return (subjectA ? subjectA.code : "").localeCompare(subjectB ? subjectB.code : "");
      });
  }

  function todayClasses(db, instructorId) {
    var term = activeTerm(db);
    if (!term) return [];
    var day = weekday(DEMO_TODAY);
    var list = [];

    sectionsForInstructor(db, instructorId, term.id).forEach(function (section) {
      section.schedules.forEach(function (schedule) {
        if (schedule.day !== day) return;
        list.push({
          section: section,
          schedule: schedule,
          subject: findSubject(db, section.subjectId),
          students: sectionEnrolledCount(db, section.id)
        });
      });
    });

    list.sort(function (a, b) {
      return a.schedule.start.localeCompare(b.schedule.start);
    });
    return list;
  }

  function pendingGradesForInstructor(db, instructorId, termId) {
    var result = [];
    sectionsForInstructor(db, instructorId, termId).forEach(function (section) {
      var roster = sectionRoster(db, section.id);
      var pending = roster.filter(function (entry) {
        return !entry.grade || entry.grade.status !== "submitted";
      }).length;
      result.push({
        section: section,
        subject: findSubject(db, section.subjectId),
        total: roster.length,
        pending: pending,
        submitted: roster.length - pending
      });
    });
    return result;
  }

  function pendingGradeCount(db, termId) {
    var count = 0;
    (db.enrollments || enrollments).forEach(function (enrollment) {
      if (enrollment.termId !== termId || enrollment.status !== "Enrolled") return;
      enrollment.details.forEach(function (detail) {
        if (detail.status !== "Enrolled") return;
        var grade = (db.grades || grades)[enrollmentKey(enrollment.id, detail.sectionId)];
        if (!grade || grade.status !== "submitted") count += 1;
      });
    });
    return count;
  }

  function unassignedSections(db, termId) {
    return (db.sections || sections).filter(function (section) {
      return section.termId === termId && !section.instructorId;
    });
  }

  function studentsWithoutEnrollment(db, termId) {
    return (db.students || students).filter(function (student) {
      if (student.status !== "Active") return false;
      var enrollment = activeEnrollmentFor(db, student.id, termId);
      return !enrollment;
    });
  }

  function classSummary(db, sectionId) {
    var roster = sectionRoster(db, sectionId);
    var ratings = roster
      .map(function (entry) {
        return entry.grade ? computeFinalRating(entry.grade.midterm, entry.grade.final) : null;
      })
      .filter(function (rating) {
        return rating !== null;
      });
    var passed = ratings.filter(function (rating) {
      return rating >= PASSING_GRADE;
    }).length;
    return {
      total: roster.length,
      encoded: ratings.length,
      average: ratings.length
        ? Math.round((ratings.reduce(function (sum, value) { return sum + value; }, 0) / ratings.length) * 100) / 100
        : null,
      passRate: ratings.length ? Math.round((passed / ratings.length) * 100) : 0,
      passed: passed,
      failed: ratings.length - passed
    };
  }

  function enrollmentNumberForSequence(sequence) {
    return "EN-2026-" + String(sequence).padStart(4, "0");
  }

  function nextEnrollmentSequence(db) {
    var max = 0;
    (db.enrollments || []).forEach(function (enrollment) {
      var match = /EN-\d{4}-(\d+)/.exec(enrollment.enrollmentNo);
      if (match) max = Math.max(max, Number(match[1]));
    });
    return Math.max(max + 1, 500);
  }

  function nextStudentNumber(db) {
    var year = DEMO_TODAY.slice(0, 4);
    var max = 0;
    (db.students || []).forEach(function (student) {
      var match = new RegExp("^" + year + "-(\\d+)$").exec(student.studentNo);
      if (match) max = Math.max(max, Number(match[1]));
    });
    return year + "-" + String(Math.max(max + 1, 301)).padStart(4, "0");
  }

  function newId(prefix) {
    return prefix + "-" + Date.now().toString(36).toUpperCase() + Math.floor(Math.random() * 900 + 100);
  }

  function emptyEnrollment(db, studentId, termId) {
    return {
      id: newId("ENR"),
      enrollmentNo: enrollmentNumberForSequence(nextEnrollmentSequence(db)),
      studentId: studentId,
      termId: termId,
      enrolledOn: DEMO_TODAY,
      status: "Enrolled",
      enrolledBy: "U-ADMIN-1",
      details: []
    };
  }

  var helpers = {
    PASSING_GRADE: PASSING_GRADE,
    MAX_UNITS: MAX_UNITS,
    DEMO_TODAY: DEMO_TODAY,
    ACADEMIC_YEAR: ACADEMIC_YEAR,
    activeEnrollmentFor: activeEnrollmentFor,
    activeTerm: activeTerm,
    attendanceFor: attendanceFor,
    attendanceForDate: attendanceForDate,
    attendanceHistory: attendanceHistory,
    attendanceKey: attendanceKey,
    classSummary: classSummary,
    clamp: clamp,
    computeFinalRating: computeFinalRating,
    emptyEnrollment: emptyEnrollment,
    enrollmentFor: enrollmentFor,
    enrollmentKey: enrollmentKey,
    enrollmentNumberForSequence: enrollmentNumberForSequence,
    enrollmentStatus: enrollmentStatus,
    enrollmentUnits: enrollmentUnits,
    findInstructor: findInstructor,
    findProgram: findProgram,
    findSection: findSection,
    findStudent: findStudent,
    findSubject: findSubject,
    findTerm: findTerm,
    formatDate: formatDate,
    formatTime: formatTime,
    formatTimeRange: formatTimeRange,
    fullName: fullName,
    gradeEquivalent: gradeEquivalent,
    gradeKey: gradeKey,
    gradeRemarks: gradeRemarks,
    hashString: hashString,
    instructorName: instructorName,
    meetingDates: meetingDates,
    newId: newId,
    nextEnrollmentSequence: nextEnrollmentSequence,
    nextStudentNumber: nextStudentNumber,
    parseISODate: parseISODate,
    pendingGradeCount: pendingGradeCount,
    pendingGradesForInstructor: pendingGradesForInstructor,
    prerequisiteStatus: prerequisiteStatus,
    recordsForStudent: recordsForStudent,
    scheduleLines: scheduleLines,
    scheduleText: scheduleText,
    sectionDetails: sectionDetails,
    sectionEnrolledCount: sectionEnrolledCount,
    sectionRoster: sectionRoster,
    sectionSlotsLeft: sectionSlotsLeft,
    sectionsForInstructor: sectionsForInstructor,
    studentAttendance: studentAttendance,
    studentsWithoutEnrollment: studentsWithoutEnrollment,
    subjectTaken: subjectTaken,
    termGpa: termGpa,
    termLabel: termLabel,
    termShort: termShort,
    toISODate: toISODate,
    todayClasses: todayClasses,
    todayISO: todayISO,
    unassignedSections: unassignedSections,
    weekday: weekday
  };

  SIS.mock = {
    school: SCHOOL,
    isMock: true,
    demoToday: DEMO_TODAY,
    terms: terms,
    programs: programs,
    subjects: subjects,
    instructors: instructors,
    students: students,
    users: users,
    sections: sections,
    enrollments: enrollments,
    grades: grades,
    attendance: {},
    helpers: helpers
  };
})();
