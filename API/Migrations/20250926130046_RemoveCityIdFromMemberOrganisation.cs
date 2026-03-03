using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCityIdFromMemberOrganisation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "Country", "CreatedBy", "CreatedOn", "Description", "IsActive", "Name", "Sequence", "State" },
                values: new object[,]
                {
                    { 1, "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Birthplace of Lord Krishna", true, "Mathura", 1, "Uttar Pradesh" },
                    { 2, "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sacred city of Lord Krishna", true, "Vrindavan", 2, "Uttar Pradesh" }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "Description", "FileUrl1", "FileUrl2", "FromDate", "Image", "IsActive", "Title", "ToDate" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Join us for our annual business conference featuring networking and growth opportunities", null, null, new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Annual Business Conference 2025", new DateTime(2025, 3, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Showcase your products at our upcoming trade fair", null, null, new DateTime(2025, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Trade Fair & Exhibition", new DateTime(2025, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Celebrate our rich cultural heritage with community events", null, null, new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Cultural Heritage Celebration", new DateTime(2025, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Annual meeting of heritage foundation members", null, null, new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Heritage Foundation Annual Meet", new DateTime(2025, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Community service initiative by Seva Trust", null, null, new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Seva Trust Community Service", new DateTime(2025, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Business summit for all merchant guild members", null, null, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Merchants Guild Business Summit", new DateTime(2025, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "Address", "BusinessName", "City", "Country", "CreatedBy", "CreatedOn", "DateOfBirth", "DateOfMarriage", "Email", "FBUrl", "FirstName", "Gender", "Hobby", "InstaUrl", "IsActive", "LastName", "LinkedInUrl", "MemberPhoto", "MiddleName", "Name", "Occupation", "Phone", "Pincode", "Skill", "SpouseDOB", "SpouseName", "SpousePhoto", "State", "Type", "WhatsApp", "XUrl" },
                values: new object[,]
                {
                    { 1, "Address 1, City Area", "Amit's General Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2000, 9, 26), null, "amit.sharma1@example.com", null, "Amit", "Male", null, null, true, "Sharma", null, null, null, "Amit Sharma", "Business Owner", "+91-9000000001", "281001", null, null, null, null, "Uttar Pradesh", "President", "+91-9000000001", null },
                    { 2, "Address 2, City Area", "Rajesh's Electronics Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1999, 9, 26), new DateOnly(2023, 9, 26), "rajesh.gupta2@example.com", null, "Rajesh", "Female", null, null, true, "Gupta", null, null, null, "Rajesh Gupta", "Trader", "+91-9000000002", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Secretary", "+91-9000000002", null },
                    { 3, "Address 3, City Area", "Priya's Textile Business", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1998, 9, 26), new DateOnly(2022, 9, 26), "priya.agarwal3@example.com", null, "Priya", "Male", null, null, true, "Agarwal", null, null, null, "Priya Agarwal", "Consultant", "+91-9000000003", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Treasurer", "+91-9000000003", null },
                    { 4, "Address 4, City Area", "Sunita's Handicrafts", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1997, 9, 26), null, "sunita.bansal4@example.com", null, "Sunita", "Female", null, null, true, "Bansal", null, null, null, "Sunita Bansal", "Shopkeeper", "+91-9000000004", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000004", null },
                    { 5, "Address 5, City Area", "Vikash's Sweets Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1996, 9, 26), new DateOnly(2020, 9, 26), "vikash.mittal5@example.com", null, "Vikash", "Male", null, null, true, "Mittal", null, null, null, "Vikash Mittal", "Manufacturer", "+91-9000000005", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000005", null },
                    { 6, "Address 6, City Area", "Meera's Jewelry Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1995, 9, 26), new DateOnly(2019, 9, 26), "meera.jain6@example.com", null, "Meera", "Female", null, null, true, "Jain", null, null, null, "Meera Jain", "Wholesaler", "+91-9000000006", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000006", null },
                    { 7, "Address 7, City Area", "Ravi's Furniture Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1994, 9, 26), null, "ravi.goyal7@example.com", null, "Ravi", "Male", null, null, true, "Goyal", null, null, null, "Ravi Goyal", "Retailer", "+91-9000000007", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000007", null },
                    { 8, "Address 8, City Area", "Kavya's Mobile Accessories", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1993, 9, 26), new DateOnly(2017, 9, 26), "kavya.singhal8@example.com", null, "Kavya", "Female", null, null, true, "Singhal", null, null, null, "Kavya Singhal", "Services Provider", "+91-9000000008", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000008", null },
                    { 9, "Address 9, City Area", "Suresh's Stationery Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1992, 9, 26), new DateOnly(2016, 9, 26), "suresh.mathur9@example.com", null, "Suresh", "Male", null, null, true, "Mathur", null, null, null, "Suresh Mathur", "Contractor", "+91-9000000009", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000009", null },
                    { 10, "Address 10, City Area", "Pooja's Gift Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1991, 9, 26), null, "pooja.tiwari10@example.com", null, "Pooja", "Female", null, null, true, "Tiwari", null, null, null, "Pooja Tiwari", "Distributor", "+91-9000000010", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000010", null },
                    { 11, "Address 11, City Area", "Rohit's Hardware Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1990, 9, 26), new DateOnly(2024, 9, 26), "rohit.bhargava11@example.com", null, "Rohit", "Male", null, null, true, "Bhargava", null, null, null, "Rohit Bhargava", "Business Owner", "+91-9000000011", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000011", null },
                    { 12, "Address 12, City Area", "Neha's Garments Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1989, 9, 26), new DateOnly(2023, 9, 26), "neha.srivastava12@example.com", null, "Neha", "Female", null, null, true, "Srivastava", null, null, null, "Neha Srivastava", "Trader", "+91-9000000012", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000012", null },
                    { 13, "Address 13, City Area", "Arjun's Footwear Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1988, 9, 26), null, "arjun.verma13@example.com", null, "Arjun", "Male", null, null, true, "Verma", null, null, null, "Arjun Verma", "Consultant", "+91-9000000013", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000013", null },
                    { 14, "Address 14, City Area", "Shreya's Books & Stationery", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1987, 9, 26), new DateOnly(2021, 9, 26), "shreya.singh14@example.com", null, "Shreya", "Female", null, null, true, "Singh", null, null, null, "Shreya Singh", "Shopkeeper", "+91-9000000014", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000014", null },
                    { 15, "Address 15, City Area", "Manoj's Medical Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1986, 9, 26), new DateOnly(2020, 9, 26), "manoj.kumar15@example.com", null, "Manoj", "Male", null, null, true, "Kumar", null, null, null, "Manoj Kumar", "Manufacturer", "+91-9000000015", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000015", null },
                    { 16, "Address 16, City Area", "Amit's General Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2000, 9, 26), null, "amit.sharma16@example.com", null, "Amit", "Male", null, null, true, "Sharma", null, null, null, "Amit Sharma", "Business Owner", "+91-9000000016", "281001", null, null, null, null, "Uttar Pradesh", "President", "+91-9000000016", null },
                    { 17, "Address 17, City Area", "Rajesh's Electronics Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1999, 9, 26), new DateOnly(2023, 9, 26), "rajesh.gupta17@example.com", null, "Rajesh", "Female", null, null, true, "Gupta", null, null, null, "Rajesh Gupta", "Trader", "+91-9000000017", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Secretary", "+91-9000000017", null },
                    { 18, "Address 18, City Area", "Priya's Textile Business", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1998, 9, 26), new DateOnly(2022, 9, 26), "priya.agarwal18@example.com", null, "Priya", "Male", null, null, true, "Agarwal", null, null, null, "Priya Agarwal", "Consultant", "+91-9000000018", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Treasurer", "+91-9000000018", null },
                    { 19, "Address 19, City Area", "Sunita's Handicrafts", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1997, 9, 26), null, "sunita.bansal19@example.com", null, "Sunita", "Female", null, null, true, "Bansal", null, null, null, "Sunita Bansal", "Shopkeeper", "+91-9000000019", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000019", null },
                    { 20, "Address 20, City Area", "Vikash's Sweets Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1996, 9, 26), new DateOnly(2020, 9, 26), "vikash.mittal20@example.com", null, "Vikash", "Male", null, null, true, "Mittal", null, null, null, "Vikash Mittal", "Manufacturer", "+91-9000000020", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000020", null },
                    { 21, "Address 21, City Area", "Meera's Jewelry Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1995, 9, 26), new DateOnly(2019, 9, 26), "meera.jain21@example.com", null, "Meera", "Female", null, null, true, "Jain", null, null, null, "Meera Jain", "Wholesaler", "+91-9000000021", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000021", null },
                    { 22, "Address 22, City Area", "Ravi's Furniture Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1994, 9, 26), null, "ravi.goyal22@example.com", null, "Ravi", "Male", null, null, true, "Goyal", null, null, null, "Ravi Goyal", "Retailer", "+91-9000000022", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000022", null },
                    { 23, "Address 23, City Area", "Kavya's Mobile Accessories", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1993, 9, 26), new DateOnly(2017, 9, 26), "kavya.singhal23@example.com", null, "Kavya", "Female", null, null, true, "Singhal", null, null, null, "Kavya Singhal", "Services Provider", "+91-9000000023", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000023", null },
                    { 24, "Address 24, City Area", "Suresh's Stationery Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1992, 9, 26), new DateOnly(2016, 9, 26), "suresh.mathur24@example.com", null, "Suresh", "Male", null, null, true, "Mathur", null, null, null, "Suresh Mathur", "Contractor", "+91-9000000024", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000024", null },
                    { 25, "Address 25, City Area", "Pooja's Gift Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1991, 9, 26), null, "pooja.tiwari25@example.com", null, "Pooja", "Female", null, null, true, "Tiwari", null, null, null, "Pooja Tiwari", "Distributor", "+91-9000000025", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000025", null },
                    { 26, "Address 26, City Area", "Rohit's Hardware Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1990, 9, 26), new DateOnly(2024, 9, 26), "rohit.bhargava26@example.com", null, "Rohit", "Male", null, null, true, "Bhargava", null, null, null, "Rohit Bhargava", "Business Owner", "+91-9000000026", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000026", null },
                    { 27, "Address 27, City Area", "Neha's Garments Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1989, 9, 26), new DateOnly(2023, 9, 26), "neha.srivastava27@example.com", null, "Neha", "Female", null, null, true, "Srivastava", null, null, null, "Neha Srivastava", "Trader", "+91-9000000027", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000027", null },
                    { 28, "Address 28, City Area", "Arjun's Footwear Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1988, 9, 26), null, "arjun.verma28@example.com", null, "Arjun", "Male", null, null, true, "Verma", null, null, null, "Arjun Verma", "Consultant", "+91-9000000028", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000028", null },
                    { 29, "Address 29, City Area", "Shreya's Books & Stationery", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1987, 9, 26), new DateOnly(2021, 9, 26), "shreya.singh29@example.com", null, "Shreya", "Female", null, null, true, "Singh", null, null, null, "Shreya Singh", "Shopkeeper", "+91-9000000029", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000029", null },
                    { 30, "Address 30, City Area", "Manoj's Medical Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1986, 9, 26), new DateOnly(2020, 9, 26), "manoj.kumar30@example.com", null, "Manoj", "Male", null, null, true, "Kumar", null, null, null, "Manoj Kumar", "Manufacturer", "+91-9000000030", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000030", null },
                    { 31, "Address 31, City Area", "Amit's General Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2000, 9, 26), null, "amit.sharma31@example.com", null, "Amit", "Male", null, null, true, "Sharma", null, null, null, "Amit Sharma", "Business Owner", "+91-9000000031", "281001", null, null, null, null, "Uttar Pradesh", "President", "+91-9000000031", null },
                    { 32, "Address 32, City Area", "Rajesh's Electronics Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1999, 9, 26), new DateOnly(2023, 9, 26), "rajesh.gupta32@example.com", null, "Rajesh", "Female", null, null, true, "Gupta", null, null, null, "Rajesh Gupta", "Trader", "+91-9000000032", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Secretary", "+91-9000000032", null },
                    { 33, "Address 33, City Area", "Priya's Textile Business", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1998, 9, 26), new DateOnly(2022, 9, 26), "priya.agarwal33@example.com", null, "Priya", "Male", null, null, true, "Agarwal", null, null, null, "Priya Agarwal", "Consultant", "+91-9000000033", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Treasurer", "+91-9000000033", null },
                    { 34, "Address 34, City Area", "Sunita's Handicrafts", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1997, 9, 26), null, "sunita.bansal34@example.com", null, "Sunita", "Female", null, null, true, "Bansal", null, null, null, "Sunita Bansal", "Shopkeeper", "+91-9000000034", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000034", null },
                    { 35, "Address 35, City Area", "Vikash's Sweets Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1996, 9, 26), new DateOnly(2020, 9, 26), "vikash.mittal35@example.com", null, "Vikash", "Male", null, null, true, "Mittal", null, null, null, "Vikash Mittal", "Manufacturer", "+91-9000000035", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000035", null },
                    { 36, "Address 36, City Area", "Meera's Jewelry Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1995, 9, 26), new DateOnly(2019, 9, 26), "meera.jain36@example.com", null, "Meera", "Female", null, null, true, "Jain", null, null, null, "Meera Jain", "Wholesaler", "+91-9000000036", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000036", null },
                    { 37, "Address 37, City Area", "Ravi's Furniture Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1994, 9, 26), null, "ravi.goyal37@example.com", null, "Ravi", "Male", null, null, true, "Goyal", null, null, null, "Ravi Goyal", "Retailer", "+91-9000000037", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000037", null },
                    { 38, "Address 38, City Area", "Kavya's Mobile Accessories", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1993, 9, 26), new DateOnly(2017, 9, 26), "kavya.singhal38@example.com", null, "Kavya", "Female", null, null, true, "Singhal", null, null, null, "Kavya Singhal", "Services Provider", "+91-9000000038", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000038", null },
                    { 39, "Address 39, City Area", "Suresh's Stationery Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1992, 9, 26), new DateOnly(2016, 9, 26), "suresh.mathur39@example.com", null, "Suresh", "Male", null, null, true, "Mathur", null, null, null, "Suresh Mathur", "Contractor", "+91-9000000039", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000039", null },
                    { 40, "Address 40, City Area", "Pooja's Gift Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1991, 9, 26), null, "pooja.tiwari40@example.com", null, "Pooja", "Female", null, null, true, "Tiwari", null, null, null, "Pooja Tiwari", "Distributor", "+91-9000000040", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000040", null },
                    { 41, "Address 41, City Area", "Rohit's Hardware Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1990, 9, 26), new DateOnly(2024, 9, 26), "rohit.bhargava41@example.com", null, "Rohit", "Male", null, null, true, "Bhargava", null, null, null, "Rohit Bhargava", "Business Owner", "+91-9000000041", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000041", null },
                    { 42, "Address 42, City Area", "Neha's Garments Shop", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1989, 9, 26), new DateOnly(2023, 9, 26), "neha.srivastava42@example.com", null, "Neha", "Female", null, null, true, "Srivastava", null, null, null, "Neha Srivastava", "Trader", "+91-9000000042", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000042", null },
                    { 43, "Address 43, City Area", "Arjun's Footwear Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1988, 9, 26), null, "arjun.verma43@example.com", null, "Arjun", "Male", null, null, true, "Verma", null, null, null, "Arjun Verma", "Consultant", "+91-9000000043", "281001", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000043", null },
                    { 44, "Address 44, City Area", "Shreya's Books & Stationery", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1987, 9, 26), new DateOnly(2021, 9, 26), "shreya.singh44@example.com", null, "Shreya", "Female", null, null, true, "Singh", null, null, null, "Shreya Singh", "Shopkeeper", "+91-9000000044", "281001", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000044", null },
                    { 45, "Address 45, City Area", "Manoj's Medical Store", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1986, 9, 26), new DateOnly(2020, 9, 26), "manoj.kumar45@example.com", null, "Manoj", "Male", null, null, true, "Kumar", null, null, null, "Manoj Kumar", "Manufacturer", "+91-9000000045", "281001", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000045", null },
                    { 46, "Address 46, City Area", "Amit's General Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2000, 9, 26), null, "amit.sharma46@example.com", null, "Amit", "Male", null, null, true, "Sharma", null, null, null, "Amit Sharma", "Business Owner", "+91-9000000046", "281121", null, null, null, null, "Uttar Pradesh", "President", "+91-9000000046", null },
                    { 47, "Address 47, City Area", "Rajesh's Electronics Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1999, 9, 26), new DateOnly(2023, 9, 26), "rajesh.gupta47@example.com", null, "Rajesh", "Female", null, null, true, "Gupta", null, null, null, "Rajesh Gupta", "Trader", "+91-9000000047", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Secretary", "+91-9000000047", null },
                    { 48, "Address 48, City Area", "Priya's Textile Business", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1998, 9, 26), new DateOnly(2022, 9, 26), "priya.agarwal48@example.com", null, "Priya", "Male", null, null, true, "Agarwal", null, null, null, "Priya Agarwal", "Consultant", "+91-9000000048", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Treasurer", "+91-9000000048", null },
                    { 49, "Address 49, City Area", "Sunita's Handicrafts", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1997, 9, 26), null, "sunita.bansal49@example.com", null, "Sunita", "Female", null, null, true, "Bansal", null, null, null, "Sunita Bansal", "Shopkeeper", "+91-9000000049", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000049", null },
                    { 50, "Address 50, City Area", "Vikash's Sweets Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1996, 9, 26), new DateOnly(2020, 9, 26), "vikash.mittal50@example.com", null, "Vikash", "Male", null, null, true, "Mittal", null, null, null, "Vikash Mittal", "Manufacturer", "+91-9000000050", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000050", null },
                    { 51, "Address 51, City Area", "Meera's Jewelry Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1995, 9, 26), new DateOnly(2019, 9, 26), "meera.jain51@example.com", null, "Meera", "Female", null, null, true, "Jain", null, null, null, "Meera Jain", "Wholesaler", "+91-9000000051", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000051", null },
                    { 52, "Address 52, City Area", "Ravi's Furniture Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1994, 9, 26), null, "ravi.goyal52@example.com", null, "Ravi", "Male", null, null, true, "Goyal", null, null, null, "Ravi Goyal", "Retailer", "+91-9000000052", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000052", null },
                    { 53, "Address 53, City Area", "Kavya's Mobile Accessories", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1993, 9, 26), new DateOnly(2017, 9, 26), "kavya.singhal53@example.com", null, "Kavya", "Female", null, null, true, "Singhal", null, null, null, "Kavya Singhal", "Services Provider", "+91-9000000053", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000053", null },
                    { 54, "Address 54, City Area", "Suresh's Stationery Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1992, 9, 26), new DateOnly(2016, 9, 26), "suresh.mathur54@example.com", null, "Suresh", "Male", null, null, true, "Mathur", null, null, null, "Suresh Mathur", "Contractor", "+91-9000000054", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000054", null },
                    { 55, "Address 55, City Area", "Pooja's Gift Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1991, 9, 26), null, "pooja.tiwari55@example.com", null, "Pooja", "Female", null, null, true, "Tiwari", null, null, null, "Pooja Tiwari", "Distributor", "+91-9000000055", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000055", null },
                    { 56, "Address 56, City Area", "Rohit's Hardware Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1990, 9, 26), new DateOnly(2024, 9, 26), "rohit.bhargava56@example.com", null, "Rohit", "Male", null, null, true, "Bhargava", null, null, null, "Rohit Bhargava", "Business Owner", "+91-9000000056", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000056", null },
                    { 57, "Address 57, City Area", "Neha's Garments Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1989, 9, 26), new DateOnly(2023, 9, 26), "neha.srivastava57@example.com", null, "Neha", "Female", null, null, true, "Srivastava", null, null, null, "Neha Srivastava", "Trader", "+91-9000000057", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000057", null },
                    { 58, "Address 58, City Area", "Arjun's Footwear Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1988, 9, 26), null, "arjun.verma58@example.com", null, "Arjun", "Male", null, null, true, "Verma", null, null, null, "Arjun Verma", "Consultant", "+91-9000000058", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000058", null },
                    { 59, "Address 59, City Area", "Shreya's Books & Stationery", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1987, 9, 26), new DateOnly(2021, 9, 26), "shreya.singh59@example.com", null, "Shreya", "Female", null, null, true, "Singh", null, null, null, "Shreya Singh", "Shopkeeper", "+91-9000000059", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000059", null },
                    { 60, "Address 60, City Area", "Manoj's Medical Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1986, 9, 26), new DateOnly(2020, 9, 26), "manoj.kumar60@example.com", null, "Manoj", "Male", null, null, true, "Kumar", null, null, null, "Manoj Kumar", "Manufacturer", "+91-9000000060", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000060", null },
                    { 61, "Address 61, City Area", "Amit's General Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2000, 9, 26), null, "amit.sharma61@example.com", null, "Amit", "Male", null, null, true, "Sharma", null, null, null, "Amit Sharma", "Business Owner", "+91-9000000061", "281121", null, null, null, null, "Uttar Pradesh", "President", "+91-9000000061", null },
                    { 62, "Address 62, City Area", "Rajesh's Electronics Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1999, 9, 26), new DateOnly(2023, 9, 26), "rajesh.gupta62@example.com", null, "Rajesh", "Female", null, null, true, "Gupta", null, null, null, "Rajesh Gupta", "Trader", "+91-9000000062", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Secretary", "+91-9000000062", null },
                    { 63, "Address 63, City Area", "Priya's Textile Business", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1998, 9, 26), new DateOnly(2022, 9, 26), "priya.agarwal63@example.com", null, "Priya", "Male", null, null, true, "Agarwal", null, null, null, "Priya Agarwal", "Consultant", "+91-9000000063", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Treasurer", "+91-9000000063", null },
                    { 64, "Address 64, City Area", "Sunita's Handicrafts", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1997, 9, 26), null, "sunita.bansal64@example.com", null, "Sunita", "Female", null, null, true, "Bansal", null, null, null, "Sunita Bansal", "Shopkeeper", "+91-9000000064", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000064", null },
                    { 65, "Address 65, City Area", "Vikash's Sweets Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1996, 9, 26), new DateOnly(2020, 9, 26), "vikash.mittal65@example.com", null, "Vikash", "Male", null, null, true, "Mittal", null, null, null, "Vikash Mittal", "Manufacturer", "+91-9000000065", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000065", null },
                    { 66, "Address 66, City Area", "Meera's Jewelry Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1995, 9, 26), new DateOnly(2019, 9, 26), "meera.jain66@example.com", null, "Meera", "Female", null, null, true, "Jain", null, null, null, "Meera Jain", "Wholesaler", "+91-9000000066", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000066", null },
                    { 67, "Address 67, City Area", "Ravi's Furniture Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1994, 9, 26), null, "ravi.goyal67@example.com", null, "Ravi", "Male", null, null, true, "Goyal", null, null, null, "Ravi Goyal", "Retailer", "+91-9000000067", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000067", null },
                    { 68, "Address 68, City Area", "Kavya's Mobile Accessories", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1993, 9, 26), new DateOnly(2017, 9, 26), "kavya.singhal68@example.com", null, "Kavya", "Female", null, null, true, "Singhal", null, null, null, "Kavya Singhal", "Services Provider", "+91-9000000068", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000068", null },
                    { 69, "Address 69, City Area", "Suresh's Stationery Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1992, 9, 26), new DateOnly(2016, 9, 26), "suresh.mathur69@example.com", null, "Suresh", "Male", null, null, true, "Mathur", null, null, null, "Suresh Mathur", "Contractor", "+91-9000000069", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000069", null },
                    { 70, "Address 70, City Area", "Pooja's Gift Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1991, 9, 26), null, "pooja.tiwari70@example.com", null, "Pooja", "Female", null, null, true, "Tiwari", null, null, null, "Pooja Tiwari", "Distributor", "+91-9000000070", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000070", null },
                    { 71, "Address 71, City Area", "Rohit's Hardware Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1990, 9, 26), new DateOnly(2024, 9, 26), "rohit.bhargava71@example.com", null, "Rohit", "Male", null, null, true, "Bhargava", null, null, null, "Rohit Bhargava", "Business Owner", "+91-9000000071", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000071", null },
                    { 72, "Address 72, City Area", "Neha's Garments Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1989, 9, 26), new DateOnly(2023, 9, 26), "neha.srivastava72@example.com", null, "Neha", "Female", null, null, true, "Srivastava", null, null, null, "Neha Srivastava", "Trader", "+91-9000000072", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000072", null },
                    { 73, "Address 73, City Area", "Arjun's Footwear Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1988, 9, 26), null, "arjun.verma73@example.com", null, "Arjun", "Male", null, null, true, "Verma", null, null, null, "Arjun Verma", "Consultant", "+91-9000000073", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000073", null },
                    { 74, "Address 74, City Area", "Shreya's Books & Stationery", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1987, 9, 26), new DateOnly(2021, 9, 26), "shreya.singh74@example.com", null, "Shreya", "Female", null, null, true, "Singh", null, null, null, "Shreya Singh", "Shopkeeper", "+91-9000000074", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000074", null },
                    { 75, "Address 75, City Area", "Manoj's Medical Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1986, 9, 26), new DateOnly(2020, 9, 26), "manoj.kumar75@example.com", null, "Manoj", "Male", null, null, true, "Kumar", null, null, null, "Manoj Kumar", "Manufacturer", "+91-9000000075", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000075", null },
                    { 76, "Address 76, City Area", "Amit's General Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(2000, 9, 26), null, "amit.sharma76@example.com", null, "Amit", "Male", null, null, true, "Sharma", null, null, null, "Amit Sharma", "Business Owner", "+91-9000000076", "281121", null, null, null, null, "Uttar Pradesh", "President", "+91-9000000076", null },
                    { 77, "Address 77, City Area", "Rajesh's Electronics Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1999, 9, 26), new DateOnly(2023, 9, 26), "rajesh.gupta77@example.com", null, "Rajesh", "Female", null, null, true, "Gupta", null, null, null, "Rajesh Gupta", "Trader", "+91-9000000077", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Secretary", "+91-9000000077", null },
                    { 78, "Address 78, City Area", "Priya's Textile Business", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1998, 9, 26), new DateOnly(2022, 9, 26), "priya.agarwal78@example.com", null, "Priya", "Male", null, null, true, "Agarwal", null, null, null, "Priya Agarwal", "Consultant", "+91-9000000078", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Treasurer", "+91-9000000078", null },
                    { 79, "Address 79, City Area", "Sunita's Handicrafts", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1997, 9, 26), null, "sunita.bansal79@example.com", null, "Sunita", "Female", null, null, true, "Bansal", null, null, null, "Sunita Bansal", "Shopkeeper", "+91-9000000079", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000079", null },
                    { 80, "Address 80, City Area", "Vikash's Sweets Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1996, 9, 26), new DateOnly(2020, 9, 26), "vikash.mittal80@example.com", null, "Vikash", "Male", null, null, true, "Mittal", null, null, null, "Vikash Mittal", "Manufacturer", "+91-9000000080", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000080", null },
                    { 81, "Address 81, City Area", "Meera's Jewelry Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1995, 9, 26), new DateOnly(2019, 9, 26), "meera.jain81@example.com", null, "Meera", "Female", null, null, true, "Jain", null, null, null, "Meera Jain", "Wholesaler", "+91-9000000081", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000081", null },
                    { 82, "Address 82, City Area", "Ravi's Furniture Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1994, 9, 26), null, "ravi.goyal82@example.com", null, "Ravi", "Male", null, null, true, "Goyal", null, null, null, "Ravi Goyal", "Retailer", "+91-9000000082", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000082", null },
                    { 83, "Address 83, City Area", "Kavya's Mobile Accessories", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1993, 9, 26), new DateOnly(2017, 9, 26), "kavya.singhal83@example.com", null, "Kavya", "Female", null, null, true, "Singhal", null, null, null, "Kavya Singhal", "Services Provider", "+91-9000000083", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000083", null },
                    { 84, "Address 84, City Area", "Suresh's Stationery Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1992, 9, 26), new DateOnly(2016, 9, 26), "suresh.mathur84@example.com", null, "Suresh", "Male", null, null, true, "Mathur", null, null, null, "Suresh Mathur", "Contractor", "+91-9000000084", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000084", null },
                    { 85, "Address 85, City Area", "Pooja's Gift Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1991, 9, 26), null, "pooja.tiwari85@example.com", null, "Pooja", "Female", null, null, true, "Tiwari", null, null, null, "Pooja Tiwari", "Distributor", "+91-9000000085", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000085", null },
                    { 86, "Address 86, City Area", "Rohit's Hardware Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1990, 9, 26), new DateOnly(2024, 9, 26), "rohit.bhargava86@example.com", null, "Rohit", "Male", null, null, true, "Bhargava", null, null, null, "Rohit Bhargava", "Business Owner", "+91-9000000086", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000086", null },
                    { 87, "Address 87, City Area", "Neha's Garments Shop", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1989, 9, 26), new DateOnly(2023, 9, 26), "neha.srivastava87@example.com", null, "Neha", "Female", null, null, true, "Srivastava", null, null, null, "Neha Srivastava", "Trader", "+91-9000000087", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000087", null },
                    { 88, "Address 88, City Area", "Arjun's Footwear Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1988, 9, 26), null, "arjun.verma88@example.com", null, "Arjun", "Male", null, null, true, "Verma", null, null, null, "Arjun Verma", "Consultant", "+91-9000000088", "281121", null, null, null, null, "Uttar Pradesh", "Member", "+91-9000000088", null },
                    { 89, "Address 89, City Area", "Shreya's Books & Stationery", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1987, 9, 26), new DateOnly(2021, 9, 26), "shreya.singh89@example.com", null, "Shreya", "Female", null, null, true, "Singh", null, null, null, "Shreya Singh", "Shopkeeper", "+91-9000000089", "281121", null, null, "Ram Kumar", null, "Uttar Pradesh", "Member", "+91-9000000089", null },
                    { 90, "Address 90, City Area", "Manoj's Medical Store", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1986, 9, 26), new DateOnly(2020, 9, 26), "manoj.kumar90@example.com", null, "Manoj", "Male", null, null, true, "Kumar", null, null, null, "Manoj Kumar", "Manufacturer", "+91-9000000090", "281121", null, null, "Sita Sharma", null, "Uttar Pradesh", "Member", "+91-9000000090", null }
                });

            migrationBuilder.InsertData(
                table: "Organisations",
                columns: new[] { "Id", "Address", "City", "Country", "CreatedBy", "CreatedOn", "Email", "FBUrl", "InstaUrl", "IsActive", "Logo", "Name", "Phone", "Pincode", "RegistrationNumber", "State", "WebsiteUrl", "YouTubeUrl" },
                values: new object[,]
                {
                    { 1, "Krishna Janmabhoomi, Mathura", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "info@mathurabusiness.org", null, null, true, null, "Mathura Business Association", "+91-565-2501111", "281001", "MATH001", "Uttar Pradesh", null, null },
                    { 2, "Holi Gate, Mathura", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@mathuratraders.org", null, null, true, null, "Mathura Traders Union", "+91-565-2501222", "281002", "MATH002", "Uttar Pradesh", null, null },
                    { 3, "Vishram Ghat, Mathura", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "info@mathuraculture.org", null, null, true, null, "Mathura Cultural Society", "+91-565-2501333", "281003", "MATH003", "Uttar Pradesh", null, null },
                    { 4, "Banke Bihari Temple Road", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "info@vrindavanheritage.org", null, null, true, null, "Vrindavan Heritage Foundation", "+91-565-2502111", "281121", "VRIN001", "Uttar Pradesh", null, null },
                    { 5, "ISKCON Temple Complex", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "contact@vrindavanseva.org", null, null, true, null, "Vrindavan Seva Trust", "+91-565-2502222", "281122", "VRIN002", "Uttar Pradesh", null, null },
                    { 6, "Loi Bazaar, Vrindavan", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "info@vrindavanmerchants.org", null, null, true, null, "Vrindavan Merchants Guild", "+91-565-2502333", "281123", "VRIN003", "Uttar Pradesh", null, null }
                });

            migrationBuilder.InsertData(
                table: "Businesses",
                columns: new[] { "Id", "AboutBusiness", "Address", "City", "Country", "CreatedBy", "CreatedOn", "Email", "FBUrl", "InstaUrl", "IsActive", "LinkedInUrl", "Logo", "MemberId", "Name", "Phone", "Photo1", "Photo2", "Photo3", "Photo4", "Photo5", "Pincode", "State", "WebsiteUrl", "XUrl", "YouTubeUrl" },
                values: new object[,]
                {
                    { 1, "Professional General Store business providing quality products and services.", "Address 1, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business1@example.com", null, null, true, null, null, 1, "Amit's General Store", "+91-9000000001", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 2, "Professional Electronics Shop business providing quality products and services.", "Address 2, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business2@example.com", null, null, true, null, null, 2, "Rajesh's Electronics Shop", "+91-9000000002", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 3, "Professional Textile Business business providing quality products and services.", "Address 3, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business3@example.com", null, null, true, null, null, 3, "Priya's Textile Business", "+91-9000000003", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 4, "Professional Handicrafts business providing quality products and services.", "Address 4, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business4@example.com", null, null, true, null, null, 4, "Sunita's Handicrafts", "+91-9000000004", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 5, "Professional Sweets Shop business providing quality products and services.", "Address 5, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business5@example.com", null, null, true, null, null, 5, "Vikash's Sweets Shop", "+91-9000000005", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 6, "Professional Jewelry Store business providing quality products and services.", "Address 6, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business6@example.com", null, null, true, null, null, 6, "Meera's Jewelry Store", "+91-9000000006", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 7, "Professional Furniture Shop business providing quality products and services.", "Address 7, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business7@example.com", null, null, true, null, null, 7, "Ravi's Furniture Shop", "+91-9000000007", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 8, "Professional Mobile Accessories business providing quality products and services.", "Address 8, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business8@example.com", null, null, true, null, null, 8, "Kavya's Mobile Accessories", "+91-9000000008", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 9, "Professional Stationery Store business providing quality products and services.", "Address 9, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business9@example.com", null, null, true, null, null, 9, "Suresh's Stationery Store", "+91-9000000009", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 10, "Professional Gift Shop business providing quality products and services.", "Address 10, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business10@example.com", null, null, true, null, null, 10, "Pooja's Gift Shop", "+91-9000000010", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 11, "Professional Hardware Store business providing quality products and services.", "Address 11, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business11@example.com", null, null, true, null, null, 11, "Rohit's Hardware Store", "+91-9000000011", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 12, "Professional Garments Shop business providing quality products and services.", "Address 12, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business12@example.com", null, null, true, null, null, 12, "Neha's Garments Shop", "+91-9000000012", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 13, "Professional Footwear Store business providing quality products and services.", "Address 13, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business13@example.com", null, null, true, null, null, 13, "Arjun's Footwear Store", "+91-9000000013", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 14, "Professional Books & Stationery business providing quality products and services.", "Address 14, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business14@example.com", null, null, true, null, null, 14, "Shreya's Books & Stationery", "+91-9000000014", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 15, "Professional Medical Store business providing quality products and services.", "Address 15, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business15@example.com", null, null, true, null, null, 15, "Manoj's Medical Store", "+91-9000000015", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 16, "Professional General Store business providing quality products and services.", "Address 16, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business16@example.com", null, null, true, null, null, 16, "Amit's General Store", "+91-9000000016", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 17, "Professional Electronics Shop business providing quality products and services.", "Address 17, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business17@example.com", null, null, true, null, null, 17, "Rajesh's Electronics Shop", "+91-9000000017", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 18, "Professional Textile Business business providing quality products and services.", "Address 18, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business18@example.com", null, null, true, null, null, 18, "Priya's Textile Business", "+91-9000000018", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 19, "Professional Handicrafts business providing quality products and services.", "Address 19, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business19@example.com", null, null, true, null, null, 19, "Sunita's Handicrafts", "+91-9000000019", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 20, "Professional Sweets Shop business providing quality products and services.", "Address 20, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business20@example.com", null, null, true, null, null, 20, "Vikash's Sweets Shop", "+91-9000000020", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 21, "Professional Jewelry Store business providing quality products and services.", "Address 21, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business21@example.com", null, null, true, null, null, 21, "Meera's Jewelry Store", "+91-9000000021", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 22, "Professional Furniture Shop business providing quality products and services.", "Address 22, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business22@example.com", null, null, true, null, null, 22, "Ravi's Furniture Shop", "+91-9000000022", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 23, "Professional Mobile Accessories business providing quality products and services.", "Address 23, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business23@example.com", null, null, true, null, null, 23, "Kavya's Mobile Accessories", "+91-9000000023", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 24, "Professional Stationery Store business providing quality products and services.", "Address 24, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business24@example.com", null, null, true, null, null, 24, "Suresh's Stationery Store", "+91-9000000024", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 25, "Professional Gift Shop business providing quality products and services.", "Address 25, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business25@example.com", null, null, true, null, null, 25, "Pooja's Gift Shop", "+91-9000000025", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 26, "Professional Hardware Store business providing quality products and services.", "Address 26, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business26@example.com", null, null, true, null, null, 26, "Rohit's Hardware Store", "+91-9000000026", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 27, "Professional Garments Shop business providing quality products and services.", "Address 27, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business27@example.com", null, null, true, null, null, 27, "Neha's Garments Shop", "+91-9000000027", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 28, "Professional Footwear Store business providing quality products and services.", "Address 28, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business28@example.com", null, null, true, null, null, 28, "Arjun's Footwear Store", "+91-9000000028", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 29, "Professional Books & Stationery business providing quality products and services.", "Address 29, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business29@example.com", null, null, true, null, null, 29, "Shreya's Books & Stationery", "+91-9000000029", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 30, "Professional Medical Store business providing quality products and services.", "Address 30, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business30@example.com", null, null, true, null, null, 30, "Manoj's Medical Store", "+91-9000000030", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 31, "Professional General Store business providing quality products and services.", "Address 31, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business31@example.com", null, null, true, null, null, 31, "Amit's General Store", "+91-9000000031", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 32, "Professional Electronics Shop business providing quality products and services.", "Address 32, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business32@example.com", null, null, true, null, null, 32, "Rajesh's Electronics Shop", "+91-9000000032", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 33, "Professional Textile Business business providing quality products and services.", "Address 33, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business33@example.com", null, null, true, null, null, 33, "Priya's Textile Business", "+91-9000000033", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 34, "Professional Handicrafts business providing quality products and services.", "Address 34, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business34@example.com", null, null, true, null, null, 34, "Sunita's Handicrafts", "+91-9000000034", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 35, "Professional Sweets Shop business providing quality products and services.", "Address 35, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business35@example.com", null, null, true, null, null, 35, "Vikash's Sweets Shop", "+91-9000000035", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 36, "Professional Jewelry Store business providing quality products and services.", "Address 36, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business36@example.com", null, null, true, null, null, 36, "Meera's Jewelry Store", "+91-9000000036", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 37, "Professional Furniture Shop business providing quality products and services.", "Address 37, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business37@example.com", null, null, true, null, null, 37, "Ravi's Furniture Shop", "+91-9000000037", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 38, "Professional Mobile Accessories business providing quality products and services.", "Address 38, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business38@example.com", null, null, true, null, null, 38, "Kavya's Mobile Accessories", "+91-9000000038", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 39, "Professional Stationery Store business providing quality products and services.", "Address 39, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business39@example.com", null, null, true, null, null, 39, "Suresh's Stationery Store", "+91-9000000039", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 40, "Professional Gift Shop business providing quality products and services.", "Address 40, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business40@example.com", null, null, true, null, null, 40, "Pooja's Gift Shop", "+91-9000000040", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 41, "Professional Hardware Store business providing quality products and services.", "Address 41, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business41@example.com", null, null, true, null, null, 41, "Rohit's Hardware Store", "+91-9000000041", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 42, "Professional Garments Shop business providing quality products and services.", "Address 42, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business42@example.com", null, null, true, null, null, 42, "Neha's Garments Shop", "+91-9000000042", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 43, "Professional Footwear Store business providing quality products and services.", "Address 43, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business43@example.com", null, null, true, null, null, 43, "Arjun's Footwear Store", "+91-9000000043", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 44, "Professional Books & Stationery business providing quality products and services.", "Address 44, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business44@example.com", null, null, true, null, null, 44, "Shreya's Books & Stationery", "+91-9000000044", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 45, "Professional Medical Store business providing quality products and services.", "Address 45, City Area", "Mathura", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business45@example.com", null, null, true, null, null, 45, "Manoj's Medical Store", "+91-9000000045", null, null, null, null, null, "281001", "Uttar Pradesh", null, null, null },
                    { 46, "Professional General Store business providing quality products and services.", "Address 46, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business46@example.com", null, null, true, null, null, 46, "Amit's General Store", "+91-9000000046", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 47, "Professional Electronics Shop business providing quality products and services.", "Address 47, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business47@example.com", null, null, true, null, null, 47, "Rajesh's Electronics Shop", "+91-9000000047", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 48, "Professional Textile Business business providing quality products and services.", "Address 48, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business48@example.com", null, null, true, null, null, 48, "Priya's Textile Business", "+91-9000000048", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 49, "Professional Handicrafts business providing quality products and services.", "Address 49, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business49@example.com", null, null, true, null, null, 49, "Sunita's Handicrafts", "+91-9000000049", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 50, "Professional Sweets Shop business providing quality products and services.", "Address 50, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business50@example.com", null, null, true, null, null, 50, "Vikash's Sweets Shop", "+91-9000000050", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 51, "Professional Jewelry Store business providing quality products and services.", "Address 51, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business51@example.com", null, null, true, null, null, 51, "Meera's Jewelry Store", "+91-9000000051", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 52, "Professional Furniture Shop business providing quality products and services.", "Address 52, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business52@example.com", null, null, true, null, null, 52, "Ravi's Furniture Shop", "+91-9000000052", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 53, "Professional Mobile Accessories business providing quality products and services.", "Address 53, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business53@example.com", null, null, true, null, null, 53, "Kavya's Mobile Accessories", "+91-9000000053", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 54, "Professional Stationery Store business providing quality products and services.", "Address 54, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business54@example.com", null, null, true, null, null, 54, "Suresh's Stationery Store", "+91-9000000054", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 55, "Professional Gift Shop business providing quality products and services.", "Address 55, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business55@example.com", null, null, true, null, null, 55, "Pooja's Gift Shop", "+91-9000000055", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 56, "Professional Hardware Store business providing quality products and services.", "Address 56, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business56@example.com", null, null, true, null, null, 56, "Rohit's Hardware Store", "+91-9000000056", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 57, "Professional Garments Shop business providing quality products and services.", "Address 57, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business57@example.com", null, null, true, null, null, 57, "Neha's Garments Shop", "+91-9000000057", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 58, "Professional Footwear Store business providing quality products and services.", "Address 58, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business58@example.com", null, null, true, null, null, 58, "Arjun's Footwear Store", "+91-9000000058", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 59, "Professional Books & Stationery business providing quality products and services.", "Address 59, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business59@example.com", null, null, true, null, null, 59, "Shreya's Books & Stationery", "+91-9000000059", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 60, "Professional Medical Store business providing quality products and services.", "Address 60, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business60@example.com", null, null, true, null, null, 60, "Manoj's Medical Store", "+91-9000000060", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 61, "Professional General Store business providing quality products and services.", "Address 61, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business61@example.com", null, null, true, null, null, 61, "Amit's General Store", "+91-9000000061", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 62, "Professional Electronics Shop business providing quality products and services.", "Address 62, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business62@example.com", null, null, true, null, null, 62, "Rajesh's Electronics Shop", "+91-9000000062", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 63, "Professional Textile Business business providing quality products and services.", "Address 63, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business63@example.com", null, null, true, null, null, 63, "Priya's Textile Business", "+91-9000000063", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 64, "Professional Handicrafts business providing quality products and services.", "Address 64, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business64@example.com", null, null, true, null, null, 64, "Sunita's Handicrafts", "+91-9000000064", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 65, "Professional Sweets Shop business providing quality products and services.", "Address 65, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business65@example.com", null, null, true, null, null, 65, "Vikash's Sweets Shop", "+91-9000000065", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 66, "Professional Jewelry Store business providing quality products and services.", "Address 66, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business66@example.com", null, null, true, null, null, 66, "Meera's Jewelry Store", "+91-9000000066", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 67, "Professional Furniture Shop business providing quality products and services.", "Address 67, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business67@example.com", null, null, true, null, null, 67, "Ravi's Furniture Shop", "+91-9000000067", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 68, "Professional Mobile Accessories business providing quality products and services.", "Address 68, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business68@example.com", null, null, true, null, null, 68, "Kavya's Mobile Accessories", "+91-9000000068", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 69, "Professional Stationery Store business providing quality products and services.", "Address 69, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business69@example.com", null, null, true, null, null, 69, "Suresh's Stationery Store", "+91-9000000069", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 70, "Professional Gift Shop business providing quality products and services.", "Address 70, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business70@example.com", null, null, true, null, null, 70, "Pooja's Gift Shop", "+91-9000000070", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 71, "Professional Hardware Store business providing quality products and services.", "Address 71, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business71@example.com", null, null, true, null, null, 71, "Rohit's Hardware Store", "+91-9000000071", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 72, "Professional Garments Shop business providing quality products and services.", "Address 72, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business72@example.com", null, null, true, null, null, 72, "Neha's Garments Shop", "+91-9000000072", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 73, "Professional Footwear Store business providing quality products and services.", "Address 73, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business73@example.com", null, null, true, null, null, 73, "Arjun's Footwear Store", "+91-9000000073", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 74, "Professional Books & Stationery business providing quality products and services.", "Address 74, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business74@example.com", null, null, true, null, null, 74, "Shreya's Books & Stationery", "+91-9000000074", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 75, "Professional Medical Store business providing quality products and services.", "Address 75, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business75@example.com", null, null, true, null, null, 75, "Manoj's Medical Store", "+91-9000000075", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 76, "Professional General Store business providing quality products and services.", "Address 76, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business76@example.com", null, null, true, null, null, 76, "Amit's General Store", "+91-9000000076", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 77, "Professional Electronics Shop business providing quality products and services.", "Address 77, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business77@example.com", null, null, true, null, null, 77, "Rajesh's Electronics Shop", "+91-9000000077", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 78, "Professional Textile Business business providing quality products and services.", "Address 78, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business78@example.com", null, null, true, null, null, 78, "Priya's Textile Business", "+91-9000000078", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 79, "Professional Handicrafts business providing quality products and services.", "Address 79, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business79@example.com", null, null, true, null, null, 79, "Sunita's Handicrafts", "+91-9000000079", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 80, "Professional Sweets Shop business providing quality products and services.", "Address 80, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business80@example.com", null, null, true, null, null, 80, "Vikash's Sweets Shop", "+91-9000000080", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 81, "Professional Jewelry Store business providing quality products and services.", "Address 81, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business81@example.com", null, null, true, null, null, 81, "Meera's Jewelry Store", "+91-9000000081", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 82, "Professional Furniture Shop business providing quality products and services.", "Address 82, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business82@example.com", null, null, true, null, null, 82, "Ravi's Furniture Shop", "+91-9000000082", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 83, "Professional Mobile Accessories business providing quality products and services.", "Address 83, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business83@example.com", null, null, true, null, null, 83, "Kavya's Mobile Accessories", "+91-9000000083", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 84, "Professional Stationery Store business providing quality products and services.", "Address 84, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business84@example.com", null, null, true, null, null, 84, "Suresh's Stationery Store", "+91-9000000084", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 85, "Professional Gift Shop business providing quality products and services.", "Address 85, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business85@example.com", null, null, true, null, null, 85, "Pooja's Gift Shop", "+91-9000000085", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 86, "Professional Hardware Store business providing quality products and services.", "Address 86, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business86@example.com", null, null, true, null, null, 86, "Rohit's Hardware Store", "+91-9000000086", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 87, "Professional Garments Shop business providing quality products and services.", "Address 87, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business87@example.com", null, null, true, null, null, 87, "Neha's Garments Shop", "+91-9000000087", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 88, "Professional Footwear Store business providing quality products and services.", "Address 88, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business88@example.com", null, null, true, null, null, 88, "Arjun's Footwear Store", "+91-9000000088", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 89, "Professional Books & Stationery business providing quality products and services.", "Address 89, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business89@example.com", null, null, true, null, null, 89, "Shreya's Books & Stationery", "+91-9000000089", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null },
                    { 90, "Professional Medical Store business providing quality products and services.", "Address 90, City Area", "Vrindavan", "India", "System", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "business90@example.com", null, null, true, null, null, 90, "Manoj's Medical Store", "+91-9000000090", null, null, null, null, null, "281121", "Uttar Pradesh", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "MemberOrganisations",
                columns: new[] { "Id", "CreatedBy", "IsActive", "JoinedOn", "MemberId", "OrganisationId", "OtherRegNo", "RegNo", "YearOfRegistration" },
                values: new object[,]
                {
                    { 1, "System", true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, null, "REG01001", "2023" },
                    { 2, "System", true, new DateTime(2023, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, null, "REG01002", "2023" },
                    { 3, "System", true, new DateTime(2023, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, null, "REG01003", "2023" },
                    { 4, "System", true, new DateTime(2023, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 1, null, "REG01004", "2023" },
                    { 5, "System", true, new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1, null, "REG01005", "2023" },
                    { 6, "System", true, new DateTime(2023, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, null, "REG01006", "2023" },
                    { 7, "System", true, new DateTime(2023, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 1, null, "REG01007", "2023" },
                    { 8, "System", true, new DateTime(2023, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 1, null, "REG01008", "2023" },
                    { 9, "System", true, new DateTime(2023, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, 1, null, "REG01009", "2023" },
                    { 10, "System", true, new DateTime(2023, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 1, null, "REG01010", "2023" },
                    { 11, "System", true, new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 1, null, "REG01011", "2023" },
                    { 12, "System", true, new DateTime(2023, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 1, null, "REG01012", "2023" },
                    { 13, "System", true, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 1, null, "REG01013", "2023" },
                    { 14, "System", true, new DateTime(2022, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 1, null, "REG01014", "2023" },
                    { 15, "System", true, new DateTime(2022, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 1, null, "REG01015", "2023" },
                    { 16, "System", true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 2, null, "REG02016", "2023" },
                    { 17, "System", true, new DateTime(2023, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 2, null, "REG02017", "2023" },
                    { 18, "System", true, new DateTime(2023, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 18, 2, null, "REG02018", "2023" },
                    { 19, "System", true, new DateTime(2023, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, 2, null, "REG02019", "2023" },
                    { 20, "System", true, new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, 2, null, "REG02020", "2023" },
                    { 21, "System", true, new DateTime(2023, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, 2, null, "REG02021", "2023" },
                    { 22, "System", true, new DateTime(2023, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 22, 2, null, "REG02022", "2023" },
                    { 23, "System", true, new DateTime(2023, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, 2, null, "REG02023", "2023" },
                    { 24, "System", true, new DateTime(2023, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, 2, null, "REG02024", "2023" },
                    { 25, "System", true, new DateTime(2023, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, 2, null, "REG02025", "2023" },
                    { 26, "System", true, new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, 2, null, "REG02026", "2023" },
                    { 27, "System", true, new DateTime(2023, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 27, 2, null, "REG02027", "2023" },
                    { 28, "System", true, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 28, 2, null, "REG02028", "2023" },
                    { 29, "System", true, new DateTime(2022, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 29, 2, null, "REG02029", "2023" },
                    { 30, "System", true, new DateTime(2022, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, 2, null, "REG02030", "2023" },
                    { 31, "System", true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 31, 3, null, "REG03031", "2023" },
                    { 32, "System", true, new DateTime(2023, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 32, 3, null, "REG03032", "2023" },
                    { 33, "System", true, new DateTime(2023, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 33, 3, null, "REG03033", "2023" },
                    { 34, "System", true, new DateTime(2023, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 34, 3, null, "REG03034", "2023" },
                    { 35, "System", true, new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 35, 3, null, "REG03035", "2023" },
                    { 36, "System", true, new DateTime(2023, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 36, 3, null, "REG03036", "2023" },
                    { 37, "System", true, new DateTime(2023, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 37, 3, null, "REG03037", "2023" },
                    { 38, "System", true, new DateTime(2023, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 38, 3, null, "REG03038", "2023" },
                    { 39, "System", true, new DateTime(2023, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 39, 3, null, "REG03039", "2023" },
                    { 40, "System", true, new DateTime(2023, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 40, 3, null, "REG03040", "2023" },
                    { 41, "System", true, new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 41, 3, null, "REG03041", "2023" },
                    { 42, "System", true, new DateTime(2023, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 42, 3, null, "REG03042", "2023" },
                    { 43, "System", true, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 43, 3, null, "REG03043", "2023" },
                    { 44, "System", true, new DateTime(2022, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 44, 3, null, "REG03044", "2023" },
                    { 45, "System", true, new DateTime(2022, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 45, 3, null, "REG03045", "2023" },
                    { 46, "System", true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 46, 4, null, "REG04046", "2023" },
                    { 47, "System", true, new DateTime(2023, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 47, 4, null, "REG04047", "2023" },
                    { 48, "System", true, new DateTime(2023, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 48, 4, null, "REG04048", "2023" },
                    { 49, "System", true, new DateTime(2023, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 49, 4, null, "REG04049", "2023" },
                    { 50, "System", true, new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 50, 4, null, "REG04050", "2023" },
                    { 51, "System", true, new DateTime(2023, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 51, 4, null, "REG04051", "2023" },
                    { 52, "System", true, new DateTime(2023, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 52, 4, null, "REG04052", "2023" },
                    { 53, "System", true, new DateTime(2023, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 53, 4, null, "REG04053", "2023" },
                    { 54, "System", true, new DateTime(2023, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 54, 4, null, "REG04054", "2023" },
                    { 55, "System", true, new DateTime(2023, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 55, 4, null, "REG04055", "2023" },
                    { 56, "System", true, new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 56, 4, null, "REG04056", "2023" },
                    { 57, "System", true, new DateTime(2023, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 57, 4, null, "REG04057", "2023" },
                    { 58, "System", true, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 58, 4, null, "REG04058", "2023" },
                    { 59, "System", true, new DateTime(2022, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 59, 4, null, "REG04059", "2023" },
                    { 60, "System", true, new DateTime(2022, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 60, 4, null, "REG04060", "2023" },
                    { 61, "System", true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 61, 5, null, "REG05061", "2023" },
                    { 62, "System", true, new DateTime(2023, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 62, 5, null, "REG05062", "2023" },
                    { 63, "System", true, new DateTime(2023, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 63, 5, null, "REG05063", "2023" },
                    { 64, "System", true, new DateTime(2023, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 64, 5, null, "REG05064", "2023" },
                    { 65, "System", true, new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 65, 5, null, "REG05065", "2023" },
                    { 66, "System", true, new DateTime(2023, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 66, 5, null, "REG05066", "2023" },
                    { 67, "System", true, new DateTime(2023, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 67, 5, null, "REG05067", "2023" },
                    { 68, "System", true, new DateTime(2023, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 68, 5, null, "REG05068", "2023" },
                    { 69, "System", true, new DateTime(2023, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 69, 5, null, "REG05069", "2023" },
                    { 70, "System", true, new DateTime(2023, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 70, 5, null, "REG05070", "2023" },
                    { 71, "System", true, new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 71, 5, null, "REG05071", "2023" },
                    { 72, "System", true, new DateTime(2023, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 72, 5, null, "REG05072", "2023" },
                    { 73, "System", true, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 73, 5, null, "REG05073", "2023" },
                    { 74, "System", true, new DateTime(2022, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 74, 5, null, "REG05074", "2023" },
                    { 75, "System", true, new DateTime(2022, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 75, 5, null, "REG05075", "2023" },
                    { 76, "System", true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 76, 6, null, "REG06076", "2023" },
                    { 77, "System", true, new DateTime(2023, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 77, 6, null, "REG06077", "2023" },
                    { 78, "System", true, new DateTime(2023, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 78, 6, null, "REG06078", "2023" },
                    { 79, "System", true, new DateTime(2023, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 79, 6, null, "REG06079", "2023" },
                    { 80, "System", true, new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 80, 6, null, "REG06080", "2023" },
                    { 81, "System", true, new DateTime(2023, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 81, 6, null, "REG06081", "2023" },
                    { 82, "System", true, new DateTime(2023, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 82, 6, null, "REG06082", "2023" },
                    { 83, "System", true, new DateTime(2023, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 83, 6, null, "REG06083", "2023" },
                    { 84, "System", true, new DateTime(2023, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 84, 6, null, "REG06084", "2023" },
                    { 85, "System", true, new DateTime(2023, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 85, 6, null, "REG06085", "2023" },
                    { 86, "System", true, new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 86, 6, null, "REG06086", "2023" },
                    { 87, "System", true, new DateTime(2023, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 87, 6, null, "REG06087", "2023" },
                    { 88, "System", true, new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 88, 6, null, "REG06088", "2023" },
                    { 89, "System", true, new DateTime(2022, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 89, 6, null, "REG06089", "2023" },
                    { 90, "System", true, new DateTime(2022, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 90, 6, null, "REG06090", "2023" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Businesses",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "MemberOrganisations",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Organisations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Organisations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Organisations",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Organisations",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Organisations",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Organisations",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
