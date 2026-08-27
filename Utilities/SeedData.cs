// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.DependencyInjection;
// using Microsoft.Extensions.Logging;
// using ParkingAPI.Data;
// using ParkingAPI.Helpers;
// using ParkingAPI.Models;

// namespace ParkingAPI.Utilities;

// public static class SeedData
// {
//     public static async Task Initialize(IServiceProvider serviceProvider)
//     {
//         using var scope = serviceProvider.CreateScope();
//         var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//         var passwordHelper = scope.ServiceProvider.GetRequiredService<PasswordHelper>();
//         var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

//         try
//         {
//             // Check if already seeded
//             if (await context.Users.AnyAsync())
//             {
//                 logger.LogInformation("Database already seeded. Skipping...");
//                 return;
//             }

//             logger.LogInformation("Starting fresh database seed...");
//             var now = DateTime.UtcNow;

//             // 1. SEED ROLES
//             logger.LogInformation("Seeding Roles...");
//             var roles = new[]
//             {
//                 new Role { RoleName = "SuperAdmin", Description = "Full system access", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Role { RoleName = "Admin", Description = "Administrator access", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Role { RoleName = "Operator", Description = "Parking operator access", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Role { RoleName = "Viewer", Description = "Read-only access", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now }
//             };
//             await context.Roles.AddRangeAsync(roles);
//             await context.SaveChangesAsync();
//             logger.LogInformation($"✅ {roles.Length} roles seeded");

//             // 2. SEED REFERENCES
//             logger.LogInformation("Seeding References...");
//             var references = new[]
//             {
//                 new Reference { Name = "VehicleType", Description = "Types of vehicles", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Reference { Name = "PaymentMode", Description = "Payment methods", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Reference { Name = "TariffType", Description = "Tariff calculation types", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Reference { Name = "DeviceType", Description = "Device types", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Reference { Name = "ExemptedType", Description = "Exemption categories", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Reference { Name = "PlanType", Description = "Organization plan types", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now }
//             };
//             await context.References.AddRangeAsync(references);
//             await context.SaveChangesAsync();
//             logger.LogInformation($"✅ {references.Length} references seeded");

//             // Get reference IDs
//             var vehicleTypeRef = await context.References.FirstAsync(r => r.Name == "VehicleType");
//             var paymentModeRef = await context.References.FirstAsync(r => r.Name == "PaymentMode");
//             var tariffTypeRef = await context.References.FirstAsync(r => r.Name == "TariffType");
//             var deviceTypeRef = await context.References.FirstAsync(r => r.Name == "DeviceType");
//             var exemptedTypeRef = await context.References.FirstAsync(r => r.Name == "ExemptedType");
//             var planTypeRef = await context.References.FirstAsync(r => r.Name == "PlanType");

//             // 3. SEED REFERENCELISTS
//             logger.LogInformation("Seeding ReferenceLists...");
//             var referenceLists = new List<Referencelist>();

//             // Vehicle Types
//             referenceLists.AddRange(new[]
//             {
//                 new Referencelist { Name = "Car", RefReferenceId = vehicleTypeRef.Id, Description = "Four wheeler passenger vehicle", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Bike", RefReferenceId = vehicleTypeRef.Id, Description = "Two wheeler", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Bus", RefReferenceId = vehicleTypeRef.Id, Description = "Large passenger vehicle", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Truck", RefReferenceId = vehicleTypeRef.Id, Description = "Heavy commercial vehicle", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Auto", RefReferenceId = vehicleTypeRef.Id, Description = "Three wheeler", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "SUV", RefReferenceId = vehicleTypeRef.Id, Description = "Sports Utility Vehicle", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now }
//             });

//             // Payment Modes
//             referenceLists.AddRange(new[]
//             {
//                 new Referencelist { Name = "Cash", RefReferenceId = paymentModeRef.Id, Description = "Cash payment", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Card", RefReferenceId = paymentModeRef.Id, Description = "Credit/Debit card", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "UPI", RefReferenceId = paymentModeRef.Id, Description = "Unified Payments Interface", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "NetBanking", RefReferenceId = paymentModeRef.Id, Description = "Online net banking", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Wallet", RefReferenceId = paymentModeRef.Id, Description = "Digital wallet", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "QR Code", RefReferenceId = paymentModeRef.Id, Description = "QR code payment", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now }
//             });

//             // Tariff Types
//             referenceLists.AddRange(new[]
//             {
//                 new Referencelist { Name = "Hourly", RefReferenceId = tariffTypeRef.Id, Description = "Per hour charges", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Daily", RefReferenceId = tariffTypeRef.Id, Description = "Daily flat rate", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Monthly", RefReferenceId = tariffTypeRef.Id, Description = "Monthly subscription", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Weekly", RefReferenceId = tariffTypeRef.Id, Description = "Weekly flat rate", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Peak Hour", RefReferenceId = tariffTypeRef.Id, Description = "Peak hour special rate", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now }
//             });

//             // Device Types
//             referenceLists.AddRange(new[]
//             {
//                 new Referencelist { Name = "Entry Gate", RefReferenceId = deviceTypeRef.Id, Description = "Entry gate device", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Exit Gate", RefReferenceId = deviceTypeRef.Id, Description = "Exit gate device", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "ANPR Camera", RefReferenceId = deviceTypeRef.Id, Description = "ANPR camera device", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Ticket Printer", RefReferenceId = deviceTypeRef.Id, Description = "Ticket printing device", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Barrier", RefReferenceId = deviceTypeRef.Id, Description = "Barrier gate device", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now }
//             });

//             // Exempted Types
//             referenceLists.AddRange(new[]
//             {
//                 new Referencelist { Name = "Staff", RefReferenceId = exemptedTypeRef.Id, Description = "Staff parking", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "VIP", RefReferenceId = exemptedTypeRef.Id, Description = "VIP parking", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Emergency", RefReferenceId = exemptedTypeRef.Id, Description = "Emergency vehicles", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Handicapped", RefReferenceId = exemptedTypeRef.Id, Description = "Handicapped parking", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Government", RefReferenceId = exemptedTypeRef.Id, Description = "Government vehicles", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Electric", RefReferenceId = exemptedTypeRef.Id, Description = "Electric vehicle", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now }
//             });

//             // Plan Types
//             referenceLists.AddRange(new[]
//             {
//                 new Referencelist { Name = "Basic", RefReferenceId = planTypeRef.Id, Description = "Basic plan", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Premium", RefReferenceId = planTypeRef.Id, Description = "Premium plan", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Enterprise", RefReferenceId = planTypeRef.Id, Description = "Enterprise plan", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Trial", RefReferenceId = planTypeRef.Id, Description = "Trial plan", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now },
//                 new Referencelist { Name = "Custom", RefReferenceId = planTypeRef.Id, Description = "Custom plan", IsActive = true, IsDeleted = false, CreatedDate = now, ModifiedDate = now }
//             });

//             await context.Referencelists.AddRangeAsync(referenceLists);
//             await context.SaveChangesAsync();
//             logger.LogInformation($"✅ {referenceLists.Count} reference list items seeded");

//             // 4. SEED LOCATION
//             logger.LogInformation("Seeding Location...");
//             var location = new Location
//             {
//                 Address1 = "City Center Mall",
//                 Address2 = "MG Road",
//                 Address3 = "Near Metro Station",
//                 Address4 = "Mumbai - 400001",
//                 IsActive = true,
//                 IsDeleted = false,
//                 CreatedDate = now,
//                 ModifiedDate = now
//             };
//             await context.Locations.AddAsync(location);
//             await context.SaveChangesAsync();
//             logger.LogInformation($"✅ Location seeded (ID: {location.Id})");

//             // 5. SEED HOLDING
//             logger.LogInformation("Seeding Holding...");
//             var holding = new Holding
//             {
//                 Name = "Mumbai Parking Solutions",
//                 RefLocationId = location.Id,
//                 Mobile = "9876543210",
//                 Email = "contact@mumbaiparking.com",
//                 Description = "Managing parking across Mumbai",
//                 IsActive = true,
//                 IsDeleted = false,
//                 CreatedDate = now,
//                 ModifiedDate = now
//             };
//             await context.Holdings.AddAsync(holding);
//             await context.SaveChangesAsync();
//             logger.LogInformation($"✅ Holding seeded (ID: {holding.Id})");

//             // 6. SEED ORG
//             logger.LogInformation("Seeding Organization...");
//             var planType = await context.Referencelists.FirstAsync(rl => rl.Name == "Premium" && rl.RefReferenceId == planTypeRef.Id);
//             var org = new Org
//             {
//                 Name = "City Center Parking",
//                 RefLocationId = location.Id,
//                 RefHoldingId = holding.Id,
//                 Mobile = "9876543220",
//                 Email = "citycenter@mumbaiparking.com",
//                 RefRlPlanTypeId = planType.Id,
//                 Status = "Active",
//                 IsActive = true,
//                 IsDeleted = false,
//                 CreatedDate = now,
//                 ModifiedDate = now
//             };
//             await context.Orgs.AddAsync(org);
//             await context.SaveChangesAsync();
//             logger.LogInformation($"✅ Organization seeded (ID: {org.Id})");

//             // 7. CREATE ADMIN USER
//             logger.LogInformation("Creating Admin User...");
//             var (hash, salt) = passwordHelper.HashPassword("Admin@123");
//             var superAdminRole = await context.Roles.FirstAsync(r => r.RoleName == "SuperAdmin");

//             var adminUser = new User
//             {
//                 UserName = "admin",
//                 PasswordHash = hash,
//                 PasswordSalt = salt,
//                 Email = "admin@parking.com",
//                 MobileNo = "9876543200",
//                 Comments = "System Administrator",
//                 RefOrgId = org.Id,
//                 RefHoldingId = holding.Id,
//                 CreatedDate = now,
//                 ModifiedDate = now,
//                 IsActive = true,
//                 IsDeleted = false
//             };
//             await context.Users.AddAsync(adminUser);
//             await context.SaveChangesAsync();

//             // Update audit fields
//             adminUser.RefCreatedBy = adminUser.Id;
//             adminUser.RefModifiedBy = adminUser.Id;
//             await context.SaveChangesAsync();

//             // Assign SuperAdmin role
//             var roleMapping = new RoleUserMapping
//             {
//                 RefRoleId = superAdminRole.Id,
//                 RefUserId = adminUser.Id,
//                 CreatedDate = now,
//                 ModifiedDate = now,
//                 RefCreatedBy = adminUser.Id,
//                 RefModifiedBy = adminUser.Id,
//                 IsActive = true,
//                 IsDeleted = false
//             };
//             await context.RoleUserMappings.AddAsync(roleMapping);
//             await context.SaveChangesAsync();

//             logger.LogInformation($"✅ Admin user created (ID: {adminUser.Id}) - Username: admin, Password: Admin@123");

//             // 8. SEED PARKING ZONE
//             logger.LogInformation("Seeding Parking Zone...");
//             var paymentType = await context.Referencelists.FirstAsync(rl => rl.Name == "Cash" && rl.RefReferenceId == paymentModeRef.Id);
//             var tariffTypeTariff = await context.Referencelists.FirstAsync(rl => rl.Name == "Hourly" && rl.RefReferenceId == tariffTypeRef.Id);

//             var parkingZone = new ParkingZoneMaster
//             {
//                 Name = "Zone A - Ground Floor",
//                 Description = "Main parking area for cars",
//                 RefLocationId = location.Id,
//                 RefRlPaymentTypeId = paymentType.Id,
//                 RefRlTariffTypeId = tariffTypeTariff.Id,
//                 CreatedDate = now,
//                 ModifiedDate = now,
//                 RefCreatedBy = adminUser.Id,
//                 RefModifiedBy = adminUser.Id,
//                 IsActive = true,
//                 IsDeleted = false
//             };
//             await context.ParkingZoneMasters.AddAsync(parkingZone);
//             await context.SaveChangesAsync();
//             logger.LogInformation($"✅ Parking Zone seeded (ID: {parkingZone.Id})");

//             // 9. SEED TARIFF
//             logger.LogInformation("Seeding Tariff...");
//             var carType = await context.Referencelists.FirstAsync(rl => rl.Name == "Car" && rl.RefReferenceId == vehicleTypeRef.Id);
//             var tariff = new Tariff
//             {
//                 RefRlvehicleTypeId = carType.Id,
//                 FromHour = 0,
//                 ToHour = 24,
//                 Rate = 50,
//                 IsPeakHours = false,
//                 RefParkingZoneMasterId = parkingZone.Id,
//                 CreatedDate = now,
//                 ModifiedDate = now,
//                 RefCreatedBy = adminUser.Id,
//                 RefModifiedBy = adminUser.Id,
//                 IsActive = true,
//                 IsDeleted = false
//             };
//             await context.Tariffs.AddAsync(tariff);
//             await context.SaveChangesAsync();
//             logger.LogInformation($"✅ Tariff seeded (ID: {tariff.Id})");

//             logger.LogInformation("==========================================");
//             logger.LogInformation("✅ DATABASE SEED COMPLETED SUCCESSFULLY!");
//             logger.LogInformation("==========================================");
//             logger.LogInformation("   Admin Login: admin");
//             logger.LogInformation("   Admin Password: Admin@123");
//             logger.LogInformation("==========================================");
//         }
//         catch (Exception ex)
//         {
//             logger.LogError(ex, "An error occurred while seeding the database.");
//             throw;
//         }
//     }
// }