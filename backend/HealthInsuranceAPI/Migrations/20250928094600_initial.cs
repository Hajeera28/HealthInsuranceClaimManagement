using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HealthInsuranceAPI.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Policies",
                columns: table => new
                {
                    PolicyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PolicyNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PolicyType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PremiumAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    CoverageAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Policies", x => x.PolicyId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "ClaimOfficers",
                columns: table => new
                {
                    ClaimOfficerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfficerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClaimOfficers", x => x.ClaimOfficerId);
                    table.ForeignKey(
                        name: "FK_ClaimOfficers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ImageUrl = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                    table.ForeignKey(
                        name: "FK_Customers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Hospitals",
                columns: table => new
                {
                    HospitalId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HospitalName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ImageUrl = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hospitals", x => x.HospitalId);
                    table.ForeignKey(
                        name: "FK_Hospitals_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CustomerPolicies",
                columns: table => new
                {
                    CustomerPolicyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    PolicyId = table.Column<int>(type: "int", nullable: false),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerPolicies", x => x.CustomerPolicyId);
                    table.ForeignKey(
                        name: "FK_CustomerPolicies_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustomerPolicies_Policies_PolicyId",
                        column: x => x.PolicyId,
                        principalTable: "Policies",
                        principalColumn: "PolicyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Claims",
                columns: table => new
                {
                    ClaimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaimDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SubmittedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SettlementDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClaimAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DocumentPath = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CustomerPolicyId = table.Column<int>(type: "int", nullable: false),
                    ClaimOfficerId = table.Column<int>(type: "int", nullable: false),
                    PolicyId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Claims", x => x.ClaimId);
                    table.ForeignKey(
                        name: "FK_Claims_ClaimOfficers_ClaimOfficerId",
                        column: x => x.ClaimOfficerId,
                        principalTable: "ClaimOfficers",
                        principalColumn: "ClaimOfficerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Claims_CustomerPolicies_CustomerPolicyId",
                        column: x => x.CustomerPolicyId,
                        principalTable: "CustomerPolicies",
                        principalColumn: "CustomerPolicyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Claims_Policies_PolicyId",
                        column: x => x.PolicyId,
                        principalTable: "Policies",
                        principalColumn: "PolicyId");
                });

            migrationBuilder.CreateTable(
                name: "ClaimHospitals",
                columns: table => new
                {
                    ClaimId = table.Column<int>(type: "int", nullable: false),
                    HospitalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClaimHospitals", x => new { x.ClaimId, x.HospitalId });
                    table.ForeignKey(
                        name: "FK_ClaimHospitals_Claims_ClaimId",
                        column: x => x.ClaimId,
                        principalTable: "Claims",
                        principalColumn: "ClaimId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClaimHospitals_Hospitals_HospitalId",
                        column: x => x.HospitalId,
                        principalTable: "Hospitals",
                        principalColumn: "HospitalId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    ClaimId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notifications_Claims_ClaimId",
                        column: x => x.ClaimId,
                        principalTable: "Claims",
                        principalColumn: "ClaimId");
                    table.ForeignKey(
                        name: "FK_Notifications_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId");
                });

            migrationBuilder.InsertData(
                table: "ClaimOfficers",
                columns: new[] { "ClaimOfficerId", "Department", "Email", "IsDeleted", "OfficerName", "PhoneNumber", "UserId" },
                values: new object[,]
                {
                    { 1, "Health", "rajkumar@insurance.com", false, "Raj Kumar", "9876540000", null },
                    { 3, "Health", "anita@insurance.com", false, "Anita Sharma", "9001122334", null }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "DateOfBirth", "Email", "FullName", "ImageUrl", "IsDeleted", "PhoneNumber", "UserId" },
                values: new object[,]
                {
                    { 2, "Bangalore", new DateTime(1985, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "alice@example.com", "Alice Smith", null, false, "9123456780", null },
                    { 3, "Mumbai", new DateTime(1988, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "robert@example.com", "Robert Brown", null, false, "9876501234", null },
                    { 4, "Delhi", new DateTime(1992, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "emily@example.com", "Emily Davis", null, false, "9123409876", null }
                });

            migrationBuilder.InsertData(
                table: "Policies",
                columns: new[] { "PolicyId", "CoverageAmount", "EndDate", "IsDeleted", "PolicyNumber", "PolicyType", "PremiumAmount", "StartDate" },
                values: new object[,]
                {
                    { 1, 100000m, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "POL001", "Health", 5000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 200000m, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "POL002", "Family", 8000m, new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 50000m, new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "POL003", "Dental", 3000m, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 150000m, new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "POL004", "Vision", 6000m, new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "IsDeleted", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, false, "hashed_admin", "Admin", "admin" },
                    { 2, false, "hashed_john", "Customer", "johnuser" },
                    { 3, false, "hashed_meena", "ClaimOfficer", "meenaofficer" },
                    { 4, false, "hashed_apollo", "Hospital", "apollo_hosp" },
                    { 5, false, "hashed_fortis", "Hospital", "fortis_hosp" },
                    { 6, false, "hashed_max", "Hospital", "max_hosp" },
                    { 7, false, "hashed_medanta", "Hospital", "medanta_hosp" }
                });

            migrationBuilder.InsertData(
                table: "ClaimOfficers",
                columns: new[] { "ClaimOfficerId", "Department", "Email", "IsDeleted", "OfficerName", "PhoneNumber", "UserId" },
                values: new object[] { 2, "Claims", "meena@insurance.com", false, "Meena R", "9123450000", 3 });

            migrationBuilder.InsertData(
                table: "CustomerPolicies",
                columns: new[] { "CustomerPolicyId", "CustomerId", "ExpiryDate", "IsActive", "IsDeleted", "PolicyId", "PurchaseDate" },
                values: new object[,]
                {
                    { 2, 2, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, false, 2, new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 3, new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, false, 3, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 4, new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, false, 4, new DateTime(2024, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "DateOfBirth", "Email", "FullName", "ImageUrl", "IsDeleted", "PhoneNumber", "UserId" },
                values: new object[] { 1, "Chennai", new DateTime(1990, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "john@example.com", "John Doe", null, false, "9876543210", 2 });

            migrationBuilder.InsertData(
                table: "Hospitals",
                columns: new[] { "HospitalId", "Address", "ContactNumber", "HospitalName", "ImageUrl", "IsDeleted", "UserId" },
                values: new object[,]
                {
                    { 1, "Chennai", "044-22223333", "Apollo Hospital", null, false, 4 },
                    { 2, "Bangalore", "080-22223344", "Fortis Hospital", null, false, 5 },
                    { 3, "Delhi", "011-33334444", "Max Hospital", null, false, 6 },
                    { 4, "Gurgaon", "0124-55556666", "Medanta Hospital", null, false, 7 }
                });

            migrationBuilder.InsertData(
                table: "Claims",
                columns: new[] { "ClaimId", "ClaimAmount", "ClaimDate", "ClaimOfficerId", "CustomerPolicyId", "DocumentPath", "IsDeleted", "PolicyId", "SettlementDate", "Status", "SubmittedDate" },
                values: new object[,]
                {
                    { 2, 50000m, new DateTime(2024, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, null, false, null, new DateTime(2024, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Approved", new DateTime(2024, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 15000m, new DateTime(2024, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, null, false, null, null, "Under Review", new DateTime(2024, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 25000m, new DateTime(2024, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, null, false, null, null, "Submitted", new DateTime(2024, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "CustomerPolicies",
                columns: new[] { "CustomerPolicyId", "CustomerId", "ExpiryDate", "IsActive", "IsDeleted", "PolicyId", "PurchaseDate" },
                values: new object[] { 1, 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, false, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "ClaimHospitals",
                columns: new[] { "ClaimId", "HospitalId" },
                values: new object[,]
                {
                    { 2, 2 },
                    { 3, 3 },
                    { 4, 4 }
                });

            migrationBuilder.InsertData(
                table: "Claims",
                columns: new[] { "ClaimId", "ClaimAmount", "ClaimDate", "ClaimOfficerId", "CustomerPolicyId", "DocumentPath", "IsDeleted", "PolicyId", "SettlementDate", "Status", "SubmittedDate" },
                values: new object[] { 1, 20000m, new DateTime(2024, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, null, false, null, null, "Submitted", new DateTime(2024, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "ClaimHospitals",
                columns: new[] { "ClaimId", "HospitalId" },
                values: new object[] { 1, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_ClaimHospitals_HospitalId",
                table: "ClaimHospitals",
                column: "HospitalId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimOfficers_UserId",
                table: "ClaimOfficers",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_ClaimOfficerId",
                table: "Claims",
                column: "ClaimOfficerId");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_CustomerPolicyId",
                table: "Claims",
                column: "CustomerPolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_PolicyId",
                table: "Claims",
                column: "PolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPolicies_CustomerId",
                table: "CustomerPolicies",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPolicies_PolicyId",
                table: "CustomerPolicies",
                column: "PolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_UserId",
                table: "Customers",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Hospitals_UserId",
                table: "Hospitals",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ClaimId",
                table: "Notifications",
                column: "ClaimId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_CustomerId",
                table: "Notifications",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClaimHospitals");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Hospitals");

            migrationBuilder.DropTable(
                name: "Claims");

            migrationBuilder.DropTable(
                name: "ClaimOfficers");

            migrationBuilder.DropTable(
                name: "CustomerPolicies");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Policies");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
