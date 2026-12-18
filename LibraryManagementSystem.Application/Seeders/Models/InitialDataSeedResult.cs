namespace LibraryManagementSystem.Application.Seeders.Models;

public class InitialDataSeedResult
{
	public int AuthorsCreated { get; set; }
	public int AuthorsSkipped { get; set; }
	public int TranslatorsCreated { get; set; }
	public int TranslatorsSkipped { get; set; }
	public int BooksCreated { get; set; }
	public int BooksSkipped { get; set; }
	public int UsersCreated { get; set; }
	public int UsersSkipped { get; set; }
	public List<string> Errors { get; } = [];
	public bool IsSuccess => Errors.Count == 0;
}