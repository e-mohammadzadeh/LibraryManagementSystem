using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.DTOs;

namespace LibraryManagementSystem.Application.Mapping;

public static class FineMapper
{
	public static FineDto ToDto(this Fine fine)
	{
		return new FineDto
		{
			Id = fine.Id,
			LoanId = fine.LoanId,
			UserId = fine.Loan.UserId,
			UserFullName = $"{fine.Loan.User.Person.FirstName} {fine.Loan.User.Person.LastName}",
			BookName = fine.Loan.Book.Title,
			OverdueDays = fine.OverdueDays,
			Money = fine.Money,
			Status = fine.Status,
			ReasonCode = fine.ReasonCode,
			CreatedAt = fine.CreatedAt,
			UpdatedAt = fine.UpdatedAt,
			PaidAt = fine.PaidAt
		};
	}
}