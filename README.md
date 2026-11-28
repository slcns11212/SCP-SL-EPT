Look this
# SCP:SL EPT - Experience & Progression System

An open-source, MySQL-powered experience and leveling plugin for SCP: Secret Laboratory, built on top of LabAPI.  
but im sorry because now this just chinese,but i will add english faster...

## Features
- Players earn experience through configurable actions (escapes, kills, etc.)
- Persistent level and title progression stored in MySQL
- Admin commands to manage player EXP, levels, and titles
- Shop system *(planned for next release, table schema already prepared)*

## Quick Start
### 1. Requirements
- SCP:SL server with [LabAPI](https://github.com/northwood-studios/SCPSL-LabAPI) installed
- MySQL 5.7 or higher (or MariaDB 10.3+)

### 2. Installation
1. Download the latest plugin release.
2. Place the plugin files into your server's `LabAPI/plugins` folder.
3. Start the server once — a `config.yml` will be automatically generated.
4. Stop the server and edit `config.yml` to fill in your MySQL credentials.

### 3. Database Setup
Connect to your MySQL server and execute the statements below.  
**Replace `yourname` with the database name you configured in `config.yml`.**

```sql
CREATE DATABASE IF NOT EXISTS yourname
    DEFAULT CHARACTER SET utf8mb4
    DEFAULT COLLATE utf8mb4_unicode_ci;

USE yourname;

-- Player progress table
CREATE TABLE IF NOT EXISTS players (
    steam_id    VARCHAR(32)  PRIMARY KEY,
    experience  INT          NOT NULL DEFAULT 0,
    level       INT          NOT NULL DEFAULT 1,
    title       VARCHAR(64)  NULL,
    updated_at  TIMESTAMP    DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- Shop items table (prepared for upcoming shop feature)
CREATE TABLE IF NOT EXISTS item (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    name        VARCHAR(64)  NOT NULL,
    description TEXT,
    price       INT          NOT NULL DEFAULT 0
) ENGINE=InnoDB;

-- Verify
SHOW TABLES;
```

### 4. Launch
Start the server. Players will automatically gain EXP from configured events.  
Use the `ept` command in-game to check your current level and experience.

## Project Structure & Module Overview
```
EPT/                        ← Project root
├── command/
│   └── ept.cs             ← Player/admin commands (EPT)
├── event/
│   └── eptevent.cs        ← Event registration & dispatch (Escape, Kill, Join)
├── tool/
│   └── epttool.cs         ← Helper functions (level mapping, roles, exp, titles)
├── mysql.cs               ← MySQL connection and queries
├── config.cs              ← Configuration loading
└── Main.cs                ← Plugin entry point
```

### Namespace Details
**EPT.command**  
- `eptcommand` – handles player debugging and admin commands, dispatched to corresponding handler methods.

**EPT (main namespace)**  
- Plugin entry and event dispatch are set up in `eptevent.cs`.  
- Registered events:
  - **Escape / Kill** – award experience to players.
  - **Join** – initializes player data on connection.

**EPT.tool**  
A collection of utility functions that keep the core logic clean:
- `Levelname` – maps levels to rank names
- `ScpRoles` – checks if a player is an SCP
- `needxp` – experience required per level
- `lx` – total cumulative experience needed for a given level
- `xl` – reverse lookup: which level corresponds to a given amount of total experience
- `tshow` – formats personal info for display
- `lc` – rank color mapping
- `addxp`, `setxp` – add or modify player experience
- `setrank` – assign titles

**EPT.sql**  
Database interaction layer – all raw MySQL queries are encapsulated here.

## Admin Commands
| Command | Description |
|--------|-------------|
| `ept` | Show your level and EXP |
| `ept add <name> <amount>` | Give EXP to a player |
| `ept setrank <steamid> <title>` | Set a player's title |

## Roadmap
- [.] In-game shop with currency and item purchases
- [.] Web dashboard for leaderboards (planned integration)
