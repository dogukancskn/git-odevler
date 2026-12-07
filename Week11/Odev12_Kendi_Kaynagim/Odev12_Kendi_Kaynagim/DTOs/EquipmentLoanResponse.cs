using System;
using KendiKaynagim.Models;

namespace KendiKaynagim.DTOs;

public record EquipmentLoanResponse(
    int Id,
    string EquipmentCode,
    string EquipmentName,
    string BorrowerUnit,
    DateOnly BorrowDate,
    DateOnly ReturnDate,
    int Quantity,
    string? Purpose,
    string LoanChannel,
    DateTime CreatedAt,
    bool IsReturned
)
{
    public static EquipmentLoanResponse From(EquipmentLoan loan)
    {
        return new EquipmentLoanResponse(
            loan.Id,
            loan.EquipmentCode,
            loan.EquipmentName,
            loan.BorrowerUnit,
            loan.BorrowDate,
            loan.ReturnDate,
            loan.Quantity,
            loan.Purpose,
            loan.LoanChannel,
            loan.CreatedAt, 
            loan.IsReturned
        );
    }
}
