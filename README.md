# PlantPal
My project is PlantPal, a Plant Care Reminder System. It helps users track their houseplants and reminds them when to water or fertilize. I built it with C# WinForms and SQL Server. 

## ER Diagram


![Diagram description](./Plantpal.svg)

### Setup

To configure from powershell / cmd 

```powershell
sqlcmd -L
```

```powershell 
sqllocaldb info 
```
if shows - MSSQLLocalDB,

```powershell 
sqllocaldb start MSSQLLocalDB
```

```powershell 
sqlcmd -S "(localdb)\MSSQLLocalDB" -E
```

```powershell 
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "sqlQueries\00_Setup_Database.sql"
```
