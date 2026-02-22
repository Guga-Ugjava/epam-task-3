namespace NorthwindEmployeeAdoNetService;

/// <summary>
/// A service for interacting with the "Employees" table using ADO.NET.
/// </summary>
public sealed class EmployeeAdoNetService
{
    private readonly DbProviderFactory dbFactory;
    private readonly string connectionString;

    /// <summary>
    /// Initializes a new instance of the <see cref="EmployeeAdoNetService"/> class.
    /// </summary>
    /// <param name="dbFactory">The database provider factory used to create database connection and command instances.</param>
    /// <param name="connectionString">The connection string used to establish a database connection.</param>
    /// <exception cref="ArgumentNullException">Thrown when either <paramref name="dbFactory"/> or <paramref name="connectionString"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="connectionString"/> is empty or contains only white-space characters.</exception>
    public EmployeeAdoNetService(DbProviderFactory dbFactory, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(dbFactory);
        ArgumentNullException.ThrowIfNull(connectionString);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string cannot be empty or whitespace.", nameof(connectionString));
        }

        this.dbFactory = dbFactory;
        this.connectionString = connectionString;
    }

    /// <summary>
    /// Retrieves a list of all employees from the Employees table of the database.
    /// </summary>
    /// <returns>A list of Employee objects representing the retrieved employees.</returns>
    public IList<Employee> GetEmployees()
    {
        var employees = new List<Employee>();

        using var connection = this.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT EmployeeID, LastName, FirstName, Title, TitleOfCourtesy, BirthDate, HireDate, Address, City, Region, PostalCode, Country, HomePhone, Extension, Notes, ReportsTo, PhotoPath FROM Employees";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            employees.Add(CreateEmployee(reader));
        }

        return employees;
    }

    /// <summary>
    /// Retrieves an employee with the specified employee ID.
    /// </summary>
    /// <param name="employeeId">The ID of the employee to retrieve.</param>
    /// <returns>The retrieved an <see cref="Employee"/> instance.</returns>
    /// <exception cref="EmployeeServiceException">Thrown if the employee is not found.</exception>
    public Employee GetEmployee(long employeeId)
    {
        using var connection = this.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT EmployeeID, LastName, FirstName, Title, TitleOfCourtesy, BirthDate, HireDate, Address, City, Region, PostalCode, Country, HomePhone, Extension, Notes, ReportsTo, PhotoPath FROM Employees WHERE EmployeeID = @employeeId";

        AddParameter(command, "@employeeId", employeeId);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return CreateEmployee(reader);
        }

        throw new EmployeeServiceException("Employee not found.");
    }

    /// <summary>
    /// Adds a new employee to Employee table of the database.
    /// </summary>
    /// <param name="employee">The  <see cref="Employee"/> object containing the employee's information.</param>
    /// <returns>The ID of the newly added employee.</returns>
    /// <exception cref="EmployeeServiceException">Thrown when an error occurs while adding the employee.</exception>
    public long AddEmployee(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        using var connection = this.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Employees (LastName, FirstName, Title, TitleOfCourtesy, BirthDate, HireDate, Address, City, Region, PostalCode, Country, HomePhone, Extension, Notes, ReportsTo, PhotoPath) VALUES (@lastName, @firstName, @title, @titleOfCourtesy, @birthDate, @hireDate, @address, @city, @region, @postalCode, @country, @homePhone, @extension, @notes, @reportsTo, @photoPath); SELECT last_insert_rowid();";

        AddEmployeeParameters(command, employee);

        object? result = command.ExecuteScalar();
        if (result is not null && result != DBNull.Value)
        {
            return (long)result;
        }

        throw new EmployeeServiceException("Inserting an employee failed.");
    }

    /// <summary>
    /// Removes an employee from the the Employee table of the database based on the provided employee ID.
    /// </summary>
    /// <param name="employeeId">The ID of the employee to remove.</param>
    /// <exception cref="EmployeeServiceException"> Thrown when an error occurs while attempting to remove the employee.</exception>
    public void RemoveEmployee(long employeeId)
    {
        using var connection = this.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Employees WHERE EmployeeID = @employeeId";

        AddParameter(command, "@employeeId", employeeId);

        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Updates an employee record in the Employee table of the database.
    /// </summary>
    /// <param name="employee">The employee object containing updated information.</param>
    /// <exception cref="EmployeeServiceException">Thrown when there is an issue updating the employee record.</exception>
    public void UpdateEmployee(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        using var connection = this.CreateConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Employees SET LastName = @lastName, FirstName = @firstName, Title = @title, TitleOfCourtesy = @titleOfCourtesy, BirthDate = @birthDate, HireDate = @hireDate, Address = @address, City = @city, Region = @region, PostalCode = @postalCode, Country = @country, HomePhone = @homePhone, Extension = @extension, Notes = @notes, ReportsTo = @reportsTo, PhotoPath = @photoPath WHERE EmployeeID = @employeeId";

        AddParameter(command, "@employeeId", employee.Id);
        AddEmployeeParameters(command, employee);

        int rowsAffected = command.ExecuteNonQuery();
        if (rowsAffected == 0)
        {
            throw new EmployeeServiceException("Employee is not updated.");
        }
    }

    private static Employee CreateEmployee(DbDataReader reader)
    {
        return new Employee((long)reader["EmployeeID"])
        {
            LastName = reader["LastName"] as string ?? string.Empty,
            FirstName = reader["FirstName"] as string ?? string.Empty,
            Title = reader["Title"] is DBNull ? null : reader["Title"] as string,
            TitleOfCourtesy = reader["TitleOfCourtesy"] is DBNull ? null : reader["TitleOfCourtesy"] as string,
            BirthDate = reader["BirthDate"] is string birthDateStr ? DateTime.Parse(birthDateStr, CultureInfo.InvariantCulture) : null,
            HireDate = reader["HireDate"] is string hireDateStr ? DateTime.Parse(hireDateStr, CultureInfo.InvariantCulture) : null,
            Address = reader["Address"] is DBNull ? null : reader["Address"] as string,
            City = reader["City"] is DBNull ? null : reader["City"] as string,
            Region = reader["Region"] is DBNull ? null : reader["Region"] as string,
            PostalCode = reader["PostalCode"] is DBNull ? null : reader["PostalCode"] as string,
            Country = reader["Country"] is DBNull ? null : reader["Country"] as string,
            HomePhone = reader["HomePhone"] is DBNull ? null : reader["HomePhone"] as string,
            Extension = reader["Extension"] is DBNull ? null : reader["Extension"] as string,
            Notes = reader["Notes"] is DBNull ? null : reader["Notes"] as string,
            ReportsTo = reader["ReportsTo"] is DBNull ? null : (long)reader["ReportsTo"],
            PhotoPath = reader["PhotoPath"] is DBNull ? null : reader["PhotoPath"] as string,
        };
    }

    private static void AddParameter(DbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }

    private static void AddEmployeeParameters(DbCommand command, Employee employee)
    {
        AddParameter(command, "@lastName", employee.LastName);
        AddParameter(command, "@firstName", employee.FirstName);
        AddParameter(command, "@title", employee.Title);
        AddParameter(command, "@titleOfCourtesy", employee.TitleOfCourtesy);
        AddParameter(command, "@birthDate", employee.BirthDate?.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
        AddParameter(command, "@hireDate", employee.HireDate?.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));
        AddParameter(command, "@address", employee.Address);
        AddParameter(command, "@city", employee.City);
        AddParameter(command, "@region", employee.Region);
        AddParameter(command, "@postalCode", employee.PostalCode);
        AddParameter(command, "@country", employee.Country);
        AddParameter(command, "@homePhone", employee.HomePhone);
        AddParameter(command, "@extension", employee.Extension);
        AddParameter(command, "@notes", employee.Notes);
        AddParameter(command, "@reportsTo", employee.ReportsTo);
        AddParameter(command, "@photoPath", employee.PhotoPath);
    }

    private DbConnection CreateConnection()
    {
        var connection = this.dbFactory.CreateConnection()!;
        connection.ConnectionString = this.connectionString;
        connection.Open();
        return connection;
    }
}
