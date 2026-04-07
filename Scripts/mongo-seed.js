// MongoDB seed script - Idempotent
// Usage: mongosh < mongo-seed.js
// Or: mongosh --file mongo-seed.js

db = db.getSiblingDB("DeviceManagementDb");

// ---- Helper: upsert by Name (idempotent, lets MongoDB auto-generate _id) ----
function upsertByName(collection, doc) {
  const result = collection.updateOne(
    { Name: doc.Name },
    { $setOnInsert: doc },
    { upsert: true },
  );
  if (result.upsertedCount > 0) {
    print("Inserted: " + doc.Name);
  } else {
    print("Already exists: " + doc.Name);
  }
}

// ---- Seed Users ----
const seedUsers = [
  { Name: "John Smith", Role: "Developer", Location: "New York" },
  { Name: "Jane Doe", Role: "QA Engineer", Location: "London" },
  { Name: "Bob Johnson", Role: "Project Manager", Location: "Berlin" },
  { Name: "Alice Williams", Role: "Designer", Location: "Paris" },
  { Name: "Charlie Brown", Role: "DevOps Engineer", Location: "Tokyo" },
];

seedUsers.forEach(function (user) {
  upsertByName(db.Users, user);
});

// ---- Helper: lookup user _id by Name ----
function getUserId(name) {
  if (!name) return null;
  const user = db.Users.findOne({ Name: name });
  return user ? user._id : null;
}

// ---- Seed Devices ----
const seedDevices = [
  {
    Name: "iPhone 15 Pro",
    Manufacturer: "Apple",
    Type: "Phone",
    OperatingSystem: "iOS",
    OsVersion: "17.4",
    Processor: "A17 Pro",
    RamAmountMB: 8192,
    Description: "Company flagship phone for iOS development testing",
    UserName: "John Smith",
  },
  {
    Name: "Samsung Galaxy S24 Ultra",
    Manufacturer: "Samsung",
    Type: "Phone",
    OperatingSystem: "Android",
    OsVersion: "14",
    Processor: "Snapdragon 8 Gen 3",
    RamAmountMB: 12288,
    Description: "High-end Android phone for testing",
    UserName: "Jane Doe",
  },
  {
    Name: 'iPad Pro 12.9"',
    Manufacturer: "Apple",
    Type: "Tablet",
    OperatingSystem: "iPadOS",
    OsVersion: "17.4",
    Processor: "M2",
    RamAmountMB: 16384,
    Description: "Tablet for UI/UX design reviews",
    UserName: "Alice Williams",
  },
  {
    Name: "Google Pixel 8",
    Manufacturer: "Google",
    Type: "Phone",
    OperatingSystem: "Android",
    OsVersion: "14",
    Processor: "Tensor G3",
    RamAmountMB: 8192,
    Description: "Stock Android device for compatibility testing",
    UserName: "Bob Johnson",
  },
  {
    Name: "Samsung Galaxy Tab S9",
    Manufacturer: "Samsung",
    Type: "Tablet",
    OperatingSystem: "Android",
    OsVersion: "14",
    Processor: "Snapdragon 8 Gen 2",
    RamAmountMB: 12288,
    Description: "Android tablet for large-screen testing",
    UserName: "Charlie Brown",
  },
  {
    Name: "iPhone SE (3rd gen)",
    Manufacturer: "Apple",
    Type: "Phone",
    OperatingSystem: "iOS",
    OsVersion: "17.4",
    Processor: "A15 Bionic",
    RamAmountMB: 4096,
    Description: "Budget iOS device for backward compatibility testing",
    UserName: null,
  },
  {
    Name: "OnePlus 12",
    Manufacturer: "OnePlus",
    Type: "Phone",
    OperatingSystem: "Android",
    OsVersion: "14",
    Processor: "Snapdragon 8 Gen 3",
    RamAmountMB: 16384,
    Description: "High-performance Android device",
    UserName: "John Smith",
  },
  {
    Name: "iPad Mini 6",
    Manufacturer: "Apple",
    Type: "Tablet",
    OperatingSystem: "iPadOS",
    OsVersion: "17.4",
    Processor: "A15 Bionic",
    RamAmountMB: 4096,
    Description: "Compact tablet for portable testing",
    UserName: null,
  },
];

seedDevices.forEach(function (device) {
  // Resolve UserName to actual UserId, then remove the helper field
  const userId = getUserId(device.UserName);
  delete device.UserName;
  device.UserId = userId;

  upsertByName(db.Devices, device);
});

print("Seed data population complete.");
print("Users count: " + db.Users.countDocuments());
print("Devices count: " + db.Devices.countDocuments());
