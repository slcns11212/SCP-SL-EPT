The SCP-SL-EPT-Experience Level-System is an open-source project based on SCP:SL LABAPI, mainly providing the server with the following features: 
1. Adds an experience and level system, allowing players to gain experience through different actions
2. Uses a MySQL database
3. Adds a title system and management commands (EPT)
4. Shop system (not yet implemented)

Just put the release directly into the plugins folder, and it will automatically generate a configuration file, which you need to set up.

Database Configuration:
Database setup and field explanation

#### 1. Environment Setup (First-time Configuration)
Before starting the server, make sure you’ve completed the following steps:
1. Install MySQL 5.7 or higher.
2. Create a dedicated database (e.g., `scp_experience`), recommended charset `utf8mb4`.
3. Edit the server’s `config.yml` file and fill in the correct database connection info.
4. Enter the following MySQL commands (you can replace `yourname`):
CREATE DATABASE IF NOT EXISTS yourname DEFAULT CHARSET utf8mb4;
USE yourname;
CREATE TABLE item LIKE scp_experience.item;
CREATE TABLE players LIKE scp_experience.players;
SHOW TABLES;
