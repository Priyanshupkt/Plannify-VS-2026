using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Plannify.Models;

namespace Plannify.Data
{
    /// <summary>
    /// Provides seed data for development and testing
    /// Creates sample teachers, subjects, batches, and timetable slots
    /// </summary>
    public static class SeedData
    {
        /// <summary>
        /// Seeds initial data into the database
        /// Safe to call multiple times - checks for existing data
        /// </summary>
        public static async Task InitializeAsync(
        AppDbContext context,
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
        {
            // Ensure database is created
            await context.Database.MigrateAsync();

            // Seed Identity users first (required for teachers)
            await SeedRolesAsync(roleManager);
            await SeedIdentityUsersAsync(userManager);

            // Seed core entities
            await SeedTeachersAsync(context, userManager);
            await SeedSubjectsAsync(context);
            await SeedBatchesAsync(context);
            await SeedTimetableVersionAsync(context);

            await context.SaveChangesAsync();

            await SeedTimetableSlotsAsync(context);

            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Creates admin and teacher identity users
        /// </summary>
        private static async Task SeedIdentityUsersAsync(UserManager<IdentityUser> userManager)
        {
            // Create admin user
            if (await userManager.FindByEmailAsync("admin@institute.edu") == null)
            {
                var adminUser = new IdentityUser
                {
                    UserName = "admin@institute.edu",
                    Email = "admin@institute.edu",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create sample teacher users
            var teacherEmails = new[]
            {
                "jp@institute.edu",
                "sb@institute.edu"
            };

            foreach (var email in teacherEmails)
            {
                if (await userManager.FindByEmailAsync(email) == null)
                {
                    var user = new IdentityUser
                    {
                        UserName = email,
                        Email = email,
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(user, "Teacher@123");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "Teacher");
                    }
                }
            }
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "Teacher" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        /// <summary>
        /// Seeds sample teachers
        /// </summary>
        private static async Task SeedTeachersAsync(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            if (await context.Teachers.AnyAsync())
                return; // Already seeded

            var jpUser = await userManager.FindByEmailAsync("jp@institute.edu");
            var sbUser = await userManager.FindByEmailAsync("sb@institute.edu");

            if (jpUser == null || sbUser == null)
                return;

            var teachers = new List<Teacher>
            {
                new Teacher
                {
                    TeacherId = Guid.NewGuid(),
                    IdentityUserId = jpUser.Id,
                    FullName = "John Peter",
                    Initials = "JP",
                    WorkingStartTime = new TimeSpan(9, 0, 0),
                    WorkingEndTime = new TimeSpan(16, 0, 0),
                    MaxGapHoursPerDay = 2,
                    MinBreakMinutes = 10,
                    IsActive = true
                },
                new Teacher
                {
                    TeacherId = Guid.NewGuid(),
                    IdentityUserId = sbUser.Id,
                    FullName = "Sarah Brown",
                    Initials = "SB",
                    WorkingStartTime = new TimeSpan(9, 0, 0),
                    WorkingEndTime = new TimeSpan(17, 0, 0),
                    MaxGapHoursPerDay = 2,
                    MinBreakMinutes = 15,
                    IsActive = true
                }
            };

            await context.Teachers.AddRangeAsync(teachers);
        }

        /// <summary>
        /// Seeds sample subjects
        /// </summary>
        private static async Task SeedSubjectsAsync(AppDbContext context)
        {
            if (await context.Subjects.AnyAsync())
                return; // Already seeded

            var subjects = new List<Subject>
            {
                new Subject
                {
                    SubjectId = Guid.NewGuid(),
                    SubjectName = "Web Technologies & .NET Framework Lab",
                    SubjectCode = "IT3EPHC550",
                    SubjectType = SubjectType.Lab,
                    TotalHoursPerSemester = 60,
                    Department = "MCA",
                    IsLab = true,
                    RequiresDoubleSlot = true,
                    IsActive = true
                },
                new Subject
                {
                    SubjectId = Guid.NewGuid(),
                    SubjectName = "Operations Research",
                    SubjectCode = "IT3EPSC571D",
                    SubjectType = SubjectType.Core,
                    TotalHoursPerSemester = 45,
                    Department = "MCA",
                    IsLab = false,
                    RequiresDoubleSlot = false,
                    IsActive = true
                },
                new Subject
                {
                    SubjectId = Guid.NewGuid(),
                    SubjectName = "Optimization Techniques",
                    SubjectCode = "IT3EPSC572A",
                    SubjectType = SubjectType.Core,
                    TotalHoursPerSemester = 45,
                    Department = "MCA",
                    IsLab = false,
                    RequiresDoubleSlot = false,
                    IsActive = true
                }
            };

            await context.Subjects.AddRangeAsync(subjects);
        }

        /// <summary>
        /// Seeds sample batches/classes
        /// </summary>
        private static async Task SeedBatchesAsync(AppDbContext context)
        {
            if (await context.Batches.AnyAsync())
                return; // Already seeded

            var batches = new List<Batch>
            {
                new Batch
                {
                    BatchId = Guid.NewGuid(),
                    BatchName = "MCA-A",
                    Department = "MCA",
                    RoomNumber = "G03",
                    LabNumber = "Lab 01",
                    Semester = 1,
                    AcademicYear = "2025-26",
                    StudentCount = 60,
                    IsActive = true
                },
                new Batch
                {
                    BatchId = Guid.NewGuid(),
                    BatchName = "MCA-B",
                    Department = "MCA",
                    RoomNumber = "G04",
                    LabNumber = "Lab 02",
                    Semester = 1,
                    AcademicYear = "2025-26",
                    StudentCount = 55,
                    IsActive = true
                }
            };

            await context.Batches.AddRangeAsync(batches);
        }

        /// <summary>
        /// Seeds initial timetable version
        /// </summary>
        private static async Task SeedTimetableVersionAsync(AppDbContext context)
        {
            if (await context.TimetableVersions.AnyAsync())
                return; // Already seeded

            var version = new TimetableVersion
            {
                VersionId = Guid.NewGuid(),
                VersionNumber = 1,
                AcademicYear = "2025-26",
                Semester = 1,
                IsActive = true,
                Description = "Initial timetable for Semester 1, 2025-26",
                CreatedBy = "admin@institute.edu"
            };

            await context.TimetableVersions.AddAsync(version);
        }

        /// <summary>
        /// Seeds sample timetable slots for testing
        /// Creates a realistic week schedule for MCA-A with 2 teachers
        /// </summary>
        private static async Task SeedTimetableSlotsAsync(AppDbContext context)
        {
            if (await context.TimetableSlots.AnyAsync())
                return; // Already seeded

            // Get seeded entities
            var version = await context.TimetableVersions.FirstAsync();
            var teachers = await context.Teachers.ToListAsync();
            var subjects = await context.Subjects.ToListAsync();
            var batches = await context.Batches.ToListAsync();

            if (teachers.Count < 2 || subjects.Count < 3 || batches.Count < 1)
                return;

            var jp = teachers.First(t => t.Initials == "JP");
            var sb = teachers.First(t => t.Initials == "SB");
            var webTech = subjects.First(s => s.SubjectCode == "IT3EPHC550");
            var opsResearch = subjects.First(s => s.SubjectCode == "IT3EPSC571D");
            var optimization = subjects.First(s => s.SubjectCode == "IT3EPSC572A");
            var mcaA = batches.First(b => b.BatchName == "MCA-A");

            var slots = new List<TimetableSlot>
            {
                // Monday - JP
                new TimetableSlot
                {
                    SlotId = Guid.NewGuid(),
                    VersionId = version.VersionId,
                    TeacherId = jp.TeacherId,
                    SubjectId = opsResearch.SubjectId,
                    BatchId = mcaA.BatchId,
                    Day = DayOfWeek.Monday,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(10, 0, 0),
                    RoomNumber = "G03",
                    IsGap = false
                },
                new TimetableSlot
                {
                    SlotId = Guid.NewGuid(),
                    VersionId = version.VersionId,
                    TeacherId = jp.TeacherId,
                    SubjectId = optimization.SubjectId,
                    BatchId = mcaA.BatchId,
                    Day = DayOfWeek.Monday,
                    StartTime = new TimeSpan(10, 0, 0),
                    EndTime = new TimeSpan(11, 0, 0),
                    RoomNumber = "G03",
                    IsGap = false
                },
                // Monday - Gap for JP
                new TimetableSlot
                {
                    SlotId = Guid.NewGuid(),
                    VersionId = version.VersionId,
                    TeacherId = jp.TeacherId,
                    SubjectId = null,
                    BatchId = mcaA.BatchId,
                    Day = DayOfWeek.Monday,
                    StartTime = new TimeSpan(11, 0, 0),
                    EndTime = new TimeSpan(12, 0, 0),
                    RoomNumber = null,
                    IsGap = true,
                    Notes = "Free period"
                },
                // Monday - Lab (SB)
                new TimetableSlot
                {
                    SlotId = Guid.NewGuid(),
                    VersionId = version.VersionId,
                    TeacherId = sb.TeacherId,
                    SubjectId = webTech.SubjectId,
                    BatchId = mcaA.BatchId,
                    Day = DayOfWeek.Monday,
                    StartTime = new TimeSpan(14, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    RoomNumber = "Lab 01",
                    IsGap = false,
                    Notes = "Double period - Lab session"
                },

                // Tuesday - JP
                new TimetableSlot
                {
                    SlotId = Guid.NewGuid(),
                    VersionId = version.VersionId,
                    TeacherId = jp.TeacherId,
                    SubjectId = opsResearch.SubjectId,
                    BatchId = mcaA.BatchId,
                    Day = DayOfWeek.Tuesday,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(10, 0, 0),
                    RoomNumber = "G03",
                    IsGap = false
                },
                new TimetableSlot
                {
                    SlotId = Guid.NewGuid(),
                    VersionId = version.VersionId,
                    TeacherId = jp.TeacherId,
                    SubjectId = optimization.SubjectId,
                    BatchId = mcaA.BatchId,
                    Day = DayOfWeek.Tuesday,
                    StartTime = new TimeSpan(10, 0, 0),
                    EndTime = new TimeSpan(11, 0, 0),
                    RoomNumber = "G03",
                    IsGap = false
                }
            };

            await context.TimetableSlots.AddRangeAsync(slots);
        }

        /// <summary>
        /// Quick method to get seed summary for logging
        /// </summary>
        public static async Task<string> GetSeedSummaryAsync(AppDbContext context)
        {
            var teacherCount = await context.Teachers.CountAsync();
            var subjectCount = await context.Subjects.CountAsync();
            var batchCount = await context.Batches.CountAsync();
            var versionCount = await context.TimetableVersions.CountAsync();
            var slotCount = await context.TimetableSlots.CountAsync();

            return $"Seed Summary: {teacherCount} teachers, {subjectCount} subjects, " +
                   $"{batchCount} batches, {versionCount} versions, {slotCount} slots";
        }
    }
}