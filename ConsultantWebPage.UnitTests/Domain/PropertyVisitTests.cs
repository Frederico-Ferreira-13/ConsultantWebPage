using System;
using ConsultantWebPage.Domain.Entities;
using Xunit;

namespace ConsultantWebPage.UnitTests.Domain;

public class PropertyVisitTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreatePendingVisit()
    {
        // Arrange
        int realEstateId = 1;
        int userId = 2;

        DateTime preferredDate =
            DateTime.UtcNow.AddDays(2);

        // Act
        var result = PropertyVisit.Create(
            realEstateId,
            userId,
            preferredDate);

        // Assert
        Assert.True(result.IsSuccessful);
        Assert.NotNull(result.Value);

        Assert.Equal(
            realEstateId,
            result.Value.RealEstateId);

        Assert.Equal(
            userId,
            result.Value.UserId);

        Assert.Equal(
            "Pending",
            result.Value.Status);

        Assert.Equal(
            preferredDate,
            result.Value.PreferredDate);
    }

    [Fact]
    public void Create_WithInvalidPropertyId_ShouldFail()
    {
        // Arrange
        DateTime preferredDate =
            DateTime.UtcNow.AddDays(2);

        // Act
        var result = PropertyVisit.Create(
            0,
            2,
            preferredDate);

        // Assert
        Assert.False(result.IsSuccessful);
    }

    [Fact]
    public void Create_WithPastDate_ShouldFail()
    {
        // Arrange
        DateTime preferredDate =
            DateTime.UtcNow.AddDays(-1);

        // Act
        var result = PropertyVisit.Create(
            1,
            2,
            preferredDate);

        // Assert
        Assert.False(result.IsSuccessful);
    }

    [Fact]
    public void Confirm_WhenPending_ShouldChangeStatus()
    {
        // Arrange
        var createResult = PropertyVisit.Create(
            1,
            2,
            DateTime.UtcNow.AddDays(2));

        Assert.True(createResult.IsSuccessful);

        var visit = createResult.Value!;

        // Act
        var result = visit.Confirm();

        // Assert
        Assert.True(result.IsSuccessful);
        Assert.Equal("Confirmed", visit.Status);
    }

    [Fact]
    public void Reject_WhenPending_ShouldChangeStatus()
    {
        // Arrange
        var createResult = PropertyVisit.Create(
            1,
            2,
            DateTime.UtcNow.AddDays(2));

        Assert.True(createResult.IsSuccessful);

        var visit = createResult.Value!;

        // Act
        var result = visit.Reject();

        // Assert
        Assert.True(result.IsSuccessful);
        Assert.Equal("Rejected", visit.Status);
    }
}