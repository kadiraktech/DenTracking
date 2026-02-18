using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenTracking.Data.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Recommendations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recommendations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    PasswordEncrypted = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Goals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Period = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Importance = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Goals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Goals_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Notes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GoalEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoalId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    EntryDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EntryTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    Applied = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoalEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoalEntries_Goals_GoalId",
                        column: x => x.GoalId,
                        principalTable: "Goals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GoalEntries_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GoalEntries_GoalId",
                table: "GoalEntries",
                column: "GoalId");

            migrationBuilder.CreateIndex(
                name: "IX_GoalEntries_UserId",
                table: "GoalEntries",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Goals_UserId",
                table: "Goals",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Notes_UserId",
                table: "Notes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            migrationBuilder.InsertData(
                table: "Recommendations",
                columns: new[] { "Id", "CreatedAt", "IsActive", "Text", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, createdAt, true, "Dislerinizi sabah ve gece en az iki dakika fircalayin.", "Gunde Iki Kez Fircalama", null },
                    { 2, createdAt, true, "Gunluk dis ipi kullanimi ara yuz curuklerini azaltir.", "Dis Ipi Kullanimi", null },
                    { 3, createdAt, true, "Dil temizligi agiz kokusunu azaltir ve bakteri yukunu dusurur.", "Dil Temizligi", null },
                    { 4, createdAt, true, "Sekerli atistirmalari sinirlayarak curuk riskini azaltabilirsiniz.", "Sekeri Sinirla", null },
                    { 5, createdAt, true, "Asitli iceceklerden sonra dis fircalamadan once 30 dakika bekleyin.", "Asitli Icecek Sonrasi Bekle", null },
                    { 6, createdAt, true, "Yeterli su tuketimi tukuruk dengesini korur.", "Su Tuketimi", null },
                    { 7, createdAt, true, "Dis etlerine zarar vermemek icin yumusak firca secin.", "Yumusak Firca", null },
                    { 8, createdAt, true, "Florurlu macun mineyi guclendirir ve curugu azaltir.", "Florurlu Macun", null },
                    { 9, createdAt, true, "Alti ayda bir dis hekimi kontrolu yaptirin.", "Rutin Kontrol", null },
                    { 10, createdAt, true, "Gece atistirma sonrasi mutlaka dislerinizi temizleyin.", "Gece Atistirmasi", null },
                    { 11, createdAt, true, "Sekersiz sakiz tukuruk akisina destek olur.", "Sekersiz Sakiz", null },
                    { 12, createdAt, true, "Dis sikma problemi varsa gece plaklari icin hekime danisin.", "Dis Sikma Takibi", null },
                    { 13, createdAt, true, "Dis fircanizi ortalama uc ayda bir degistirin.", "Firca Degisimi", null },
                    { 14, createdAt, true, "Dengeli beslenme dis eti sagligini destekler.", "Beslenme Dengesi", null },
                    { 15, createdAt, true, "Alkolsuz agiz gargarasi gunluk bakimi destekleyebilir.", "Agiz Calkalama", null }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "GoalEntries");
            migrationBuilder.DropTable(name: "Notes");
            migrationBuilder.DropTable(name: "Recommendations");
            migrationBuilder.DropTable(name: "Goals");
            migrationBuilder.DropTable(name: "Users");
        }
    }
}

