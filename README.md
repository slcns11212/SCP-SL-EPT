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
'CREATE DATABASE IF NOT EXISTS yourname DEFAULT CHARSET utf8mb4;
USE yourname;
CREATE TABLE item LIKE scp_experience.item;
CREATE TABLE players LIKE scp_experience.players;
SHOW TABLES;'

#### 2. Project Description
`EPT/ ← Project Root Directory
├── command/  
│ └── ept.cs ← EPT commands
├── event/  
│ └── eptevent.cs ← Event dispatching
├── tool/ ← Folder
│ └── epttool.cs ← Utility functions
├── mysql.cs ← Database operations
├── config.cs ← Configuration file
├── Main.cs ← Entry point
`

It might look a bit messy, but try to make sense of it:

Inside the EPT.command namespace, there’s eptcommand, mainly for debugging commands, dispatched to H XXX methods.

The main EPT namespace includes the plugin entry and event dispatch functions, all registered inside eptevent.cs, including Escape Event, Kill Event, and Join Event. The Escape and Kill Events are for adding experience, while Join Event is for initialization.

EPT.tool namespace contains some helper functions. If you look at it, it might seem confusing, so here’s a quick breakdown:
· Levelname: Used for mapping levels and ranks
· ScpRoles: Checks if it’s SCP
· needxp: Experience required for each level
· lx: Total experience needed for the level
· xl: Reverse of lx, shows which level corresponds to the amount of experience
· tshow: Personal info display
· lc: Rank color mapping
· addxp, setxp: Add/modify experience
· setrank: Set title

EPT.sql namespace is for interacting with MySQL
