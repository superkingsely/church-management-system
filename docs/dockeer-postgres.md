

Good! Your PostgreSQL container is running successfully.

Look at this part of your output:

```
STATUS: Up 3 minutes (healthy)
PORTS: 0.0.0.0:5432->5432/tcp
```

PostgreSQL is healthy

## **What is this command for?**

```
docker exec -it church-management-postgres psql -U postgres -d ChurchManagementDb
```

Let's break it down:

| Part                         | Meaning                                              |
| ---------------------------- | ---------------------------------------------------- |
| `docker exec`                | Execute a command inside a running Docker container. |
| `-it`                        | Open an interactive terminal.                        |
| `church-management-postgres` | The name of your PostgreSQL container.               |
| `psql`                       | PostgreSQL's command-line tool.                      |
| `-U postgres`                | Connect using the PostgreSQL user named `postgres`.  |
| `-d ChurchManagementDb`      | Connect to the `ChurchManagementDb` database.        |

**In simple terms:** This command allows you to enter your PostgreSQL database and interact with it directly using SQL commands.

## **What can you do inside it?**

For example, you can list your databases:

```
\l
```

List tables in the current database:

```
\dt
```

Check which database you're connected to:

```
SELECT current_database();
```

Exit PostgreSQL:

```
\q
```

## **What is our next step?**

We have successfully started PostgreSQL using Docker Compose.

Our next step is to connect your **.NET 10 Web API to this PostgreSQL database using Entity Framework Core**.

You won't need to enter the PostgreSQL terminal every time your API runs. Your API will connect directly through its connection string.

For now, type:

```
\q
```

and press Enter to return to Git Bash.