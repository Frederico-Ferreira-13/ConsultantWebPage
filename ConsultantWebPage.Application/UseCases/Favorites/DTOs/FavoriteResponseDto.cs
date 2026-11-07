using System;

namespace ConsultantWebPage.Application.UseCases.Favorites.DTOs;

public sealed record FavoriteResponseDto(
    int FavoriteId,
    int RealEstateId,
    DateTime CreatedAt
);
