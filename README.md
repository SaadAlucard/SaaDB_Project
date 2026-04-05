# SaaDB_Project 🚀

**SaaDB** (Saad Database) is a lightweight, high-performance database management system prototype. It demonstrates seamless interoperability between a **Python-based CLI** and a **C# Binary Engine**.



## ✨ Core Features
- **Hybrid Architecture**: Python 3 for the user interface and .NET (C#) for the data processing engine.
- **Fixed-Length Binary Storage**: Data is stored in `database.bin` using 78-byte fixed-length records for optimized disk I/O.
- **Automated Business Logic**: The C# engine automatically calculates the user's age based on the birthdate (DD-MM-YYYY format).
- **Relational Commands**: Familiar SQL-like syntax (`USE`, `INSERT`, `DESCRIBE`, `UPDATE`, `DELETE`).
- **Data Integrity**: Built-in ID validation to prevent duplicate records.

## 🛠️ Project Structure
- `app.py/` : Contains the terminal interface (`main.py`) and the active database file.
- `Engine_CSharp/` : The backend logic responsible for binary reading/writing and age calculations.
- `./SaaDB` : A custom Bash launcher to start the entire environment with a single command.

## 🚀 Getting Started

### Prerequisites
- Python 3.x
- .NET SDK (6.0 or higher)

### Installation
1. **Clone the repository**:
   ```bash
   git clone [https://github.com/SaadAlucard/SaaDB_Project.git](https://github.com/SaadAlucard/SaaDB_Project.git)
   cd SaaDB_Project
