using BudgetBuddy.Models;
using SQLite;

namespace BudgetBuddy.Services;

/// <summary>
/// All database work for the app. The data lives in one SQLite file (BudgetBuddy.db3)
/// in the app data folder and is split into three tables: Expense, Goal and UserProfile.
/// The pages never talk to SQLite directly; they call the methods in this class.
/// </summary>
public static class DatabaseService
{
    private const string DatabaseFileName = "BudgetBuddy.db3";

    // The single profile row always uses this key.
    private const int ProfileId = 1;

    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private static readonly SemaphoreSlim InitLock = new(1, 1);
    private static SQLiteAsyncConnection? _connection;

    /// <summary>Folder where the database file and the profile photos are kept.</summary>
    public static string DataFolder => FileSystem.AppDataDirectory;

    /// <summary>Full path of the SQLite database file.</summary>
    public static string DatabasePath => Path.Combine(DataFolder, DatabaseFileName);

    // ------------------------------------------------------------------
    // Connection and table setup
    // ------------------------------------------------------------------

    /// <summary>
    /// Opens the database the first time it is needed and creates the tables if they
    /// do not exist yet. Later calls reuse the same connection.
    /// </summary>
    private static async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_connection is not null)
        {
            return _connection;
        }

        await InitLock.WaitAsync();
        try
        {
            if (_connection is null)
            {
                var connection = new SQLiteAsyncConnection(DatabasePath, Flags);
                await connection.CreateTableAsync<Expense>();
                await connection.CreateTableAsync<Goal>();
                await connection.CreateTableAsync<UserProfile>();
                _connection = connection;
            }

            return _connection;
        }
        finally
        {
            InitLock.Release();
        }
    }

    /// <summary>Runs a read. If the database cannot be read, the fallback value is returned.</summary>
    private static async Task<T> ReadAsync<T>(Func<SQLiteAsyncConnection, Task<T>> query, T fallback)
    {
        try
        {
            var db = await GetConnectionAsync();
            return await query(db);
        }
        catch (Exception ex) when (ex is SQLiteException or IOException or UnauthorizedAccessException)
        {
            return fallback;
        }
    }

    /// <summary>Runs an insert, update or delete. Returns false if it failed.</summary>
    private static async Task<bool> WriteAsync(Func<SQLiteAsyncConnection, Task<int>> command)
    {
        try
        {
            var db = await GetConnectionAsync();
            await command(db);
            return true;
        }
        catch (Exception ex) when (ex is SQLiteException or IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    // ------------------------------------------------------------------
    // Expenses (create, read, delete)
    // ------------------------------------------------------------------

    /// <summary>Gets every expense, newest first.</summary>
    public static Task<List<Expense>> GetExpensesAsync() =>
        ReadAsync(db => db.Table<Expense>().OrderByDescending(e => e.Date).ToListAsync(), new List<Expense>());

    /// <summary>Adds a new expense row.</summary>
    public static Task<bool> AddExpenseAsync(Expense expense) =>
        WriteAsync(db => db.InsertAsync(expense));

    /// <summary>Deletes the expense row with the same Id.</summary>
    public static Task<bool> DeleteExpenseAsync(Expense expense) =>
        WriteAsync(db => db.DeleteAsync(expense));

    // ------------------------------------------------------------------
    // Goals (create, read, update, delete)
    // ------------------------------------------------------------------

    /// <summary>Gets every goal, soonest target date first.</summary>
    public static Task<List<Goal>> GetGoalsAsync() =>
        ReadAsync(db => db.Table<Goal>().OrderBy(g => g.TargetDate).ToListAsync(), new List<Goal>());

    /// <summary>Adds a new goal row.</summary>
    public static Task<bool> AddGoalAsync(Goal goal) =>
        WriteAsync(db => db.InsertAsync(goal));

    /// <summary>Saves changes to an existing goal (for example the Achieved checkbox).</summary>
    public static Task<bool> UpdateGoalAsync(Goal goal) =>
        WriteAsync(db => db.UpdateAsync(goal));

    /// <summary>Deletes the goal row with the same Id.</summary>
    public static Task<bool> DeleteGoalAsync(Goal goal) =>
        WriteAsync(db => db.DeleteAsync(goal));

    // ------------------------------------------------------------------
    // Profile (read, insert or replace)
    // ------------------------------------------------------------------

    /// <summary>Gets the saved profile, or a new default profile if none is saved yet.</summary>
    public static Task<UserProfile> GetProfileAsync() =>
        ReadAsync(async db => await db.FindAsync<UserProfile>(ProfileId) ?? new UserProfile(),
                  new UserProfile());

    /// <summary>Saves the profile. The single row is replaced if it already exists.</summary>
    public static Task<bool> SaveProfileAsync(UserProfile profile)
    {
        profile.Id = ProfileId;
        return WriteAsync(db => db.InsertOrReplaceAsync(profile));
    }

    // ------------------------------------------------------------------
    // Table row counts (shown on the About page)
    // ------------------------------------------------------------------

    /// <summary>Counts the rows in each table.</summary>
    public static Task<(int Expenses, int Goals, int Profiles)> GetRowCountsAsync() =>
        ReadAsync(async db => (await db.Table<Expense>().CountAsync(),
                               await db.Table<Goal>().CountAsync(),
                               await db.Table<UserProfile>().CountAsync()),
                  (0, 0, 0));
}
