using FinanceTracker.Application.DTOs.Expense;
using FinanceTracker.Application.Interfaces;
using FinanceTracker.Application.Middleware;
using FinanceTracker.Application.Service;
using FinanceTracker.DomainEntitites.entities;
using Moq;

namespace FinanceTracker.Test
{
    public class ExpenseServiceTest
    {
        public class ExpenseServiceTests
        {
            private readonly Mock<IExpenseRepository> _mockExpenseRepo;
            private readonly Mock<ICatagoryRepository> _mockCategoriesRepo;
            private readonly ExpenseService _expenseService;
            public ExpenseServiceTests()
            {
                _mockExpenseRepo = new Mock<IExpenseRepository>();
                _mockCategoriesRepo = new Mock<ICatagoryRepository>();
                _expenseService = new ExpenseService(_mockExpenseRepo.Object, _mockCategoriesRepo.Object);
            }

            [Fact]
            public async Task GetAllExpensesAsync_WhenUserHasExpenses_ReturnsExpenses()
            {
                // Arrange
                var userId = Guid.NewGuid();
                var expense = new List<Expense>
                {
               new Expense
                 {
                   Id =Guid.NewGuid(),
                   Title = "Test Expense",
                   Notes = "Test Notes",
                   Date = DateTime.UtcNow,
                   Amount = 100.00m,
                   CatagoryId = Guid.NewGuid(),
                   UserId = userId,
                   CreatedAt = DateTime.UtcNow,
                   IsDeleted = false,
                   IsRecurring = false,

                   Category = new Category
                   {
                       CatagoryId = Guid.NewGuid(),
                       Name = "Test Category",
                       UserId = userId,
                       Icon = "Test Icon",
                          IsSystem = false
                   }
                 }

                 };
                // Act
                _mockExpenseRepo.Setup(repo => repo.GetAllExpensesAsync(userId)).ReturnsAsync(expense);


                var result = await _expenseService.GetAllExpenseByAsync(userId);
                // Assert

                Assert.NotNull(result);
                Assert.Single(result);
                var list = result.ToList();
                Assert.Equal("Test Expense", list[0].Title);


            }
            
            [Fact]
            public async Task GetAllExpenseAsyncWhenUserHasNoExpenses_ReturnsEmptyList()
            {
                //Arrange
                var userId = Guid.NewGuid();
                var emptyList = new List<Expense>();
                _mockExpenseRepo.Setup(repo => repo.GetAllExpensesAsync(userId)).ReturnsAsync(emptyList);
                //Act
                var result = await _expenseService.GetAllExpenseByAsync(userId);
                //Assert
                Assert.NotNull(result);
                Assert.Empty(result);
                
            }
            [Fact]
            public async Task GetAllExpenseAsyncWhenUserIdisEmpty_ReturnsEmptyList()
            {
                //Arrange
                var userId = Guid.NewGuid();
                var expenseId = Guid.Empty;
                var emptyList = new List<Expense>();
                _mockExpenseRepo.Setup(repo => repo.GetExpenseByIdAsync(expenseId)).ReturnsAsync((Expense?)null);
                //Act
                await Assert.ThrowsAsync<NotFoundException>(() =>
    _expenseService.GetExpenseByIdAsync(expenseId, userId));

                //await Assert.ThrowsAsync<NotFoundException>( () =>  _expenseService.GetExpenseByIdAsync(ExpenseId,userId));

            }
            [Fact]
            public async Task GetExpenseByIdAsyncWhenExpenseExists_ReturnExpense()
            {
                var userId= Guid.NewGuid();
                var expenseId = Guid.NewGuid();
                var expense = new Expense {

                    
                        Id=expenseId,
                        Title = "Test Expense",
                        Notes = "Test Notes",
                        Date = DateTime.UtcNow,
                        Amount = 100.00m,
                        CatagoryId = Guid.NewGuid(),
                        UserId = userId,
                        CreatedAt = DateTime.UtcNow,
                        IsDeleted = false,
                        IsRecurring = false,
                        Category = new Category
                        {
                            CatagoryId = Guid.NewGuid(),
                            Name = "Test Category",
                            UserId = userId,
                            Icon = "Test Icon",
                            IsSystem = false
                    
                    }
                };
                _mockExpenseRepo.Setup(repo => repo.GetExpenseByIdAsync(expenseId)).ReturnsAsync(expense);
                //Act & Assert
                var result = await _expenseService.GetExpenseByIdAsync(expenseId, userId);
                Assert.NotNull(result);
                Assert.Equal("Test Expense", result.Title);



            }
            [Fact]
            public async Task GetExpensesByIdAsyncNotExistswithDifferentId_ReturnForbiddenException()
            {
                var userId= Guid.NewGuid();
                var UserId1 = Guid.NewGuid();
                var expenseId = Guid.NewGuid();
                var expense = new Expense
                {


                    Id = expenseId,
                    Title = "Test Expense",
                    Notes = "Test Notes",
                    Date = DateTime.UtcNow,
                    Amount = 100.00m,
                    CatagoryId = Guid.NewGuid(),
                    UserId = UserId1,
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false,
                    IsRecurring = false,
                    Category = new Category
                    {
                        CatagoryId = Guid.NewGuid(),
                        Name = "Test Category",
                        UserId = UserId1,
                        Icon = "Test Icon",
                        IsSystem = false

                    }
                };
                _mockExpenseRepo.Setup(repo => repo.GetExpenseByIdAsync(expenseId)).ReturnsAsync(expense);
                // Assert & Act
                await Assert.ThrowsAsync<ForbiddenException>( () =>  _expenseService.GetExpenseByIdAsync( expenseId,userId));
            }




        }
    }

}
