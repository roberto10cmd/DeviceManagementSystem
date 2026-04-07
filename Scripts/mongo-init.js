// MongoDB initialization script - Idempotent
// Usage: mongosh < mongo-init.js
// Or: mongosh --file mongo-init.js

// Switch to (or create) the database
db = db.getSiblingDB("DeviceManagementDb");

// Create collections if they don't exist
const existingCollections = db.getCollectionNames();

if (!existingCollections.includes("Devices")) {
  db.createCollection("Devices");
  print("Created collection: Devices");
} else {
  print("Collection already exists: Devices");
}

if (!existingCollections.includes("Users")) {
  db.createCollection("Users");
  print("Created collection: Users");
} else {
  print("Collection already exists: Users");
}

// Create indexes (createIndex is idempotent by default)
db.Devices.createIndex({ Name: 1 }, { name: "idx_device_name" });
db.Devices.createIndex(
  { Manufacturer: 1 },
  { name: "idx_device_manufacturer" },
);
db.Devices.createIndex({ Type: 1 }, { name: "idx_device_type" });
db.Devices.createIndex({ UserId: 1 }, { name: "idx_device_userid" });

db.Users.createIndex({ Name: 1 }, { name: "idx_user_name" });
db.Users.createIndex({ Role: 1 }, { name: "idx_user_role" });
db.Users.createIndex({ Location: 1 }, { name: "idx_user_location" });

print("Database initialization complete.");
