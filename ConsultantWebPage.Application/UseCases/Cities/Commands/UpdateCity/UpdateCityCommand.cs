namespace ConsultantWebPage.Application.UseCases.Cities.Commands.UpdateCity;

public record UpdateCityCommand(int CityId, string CityName, string DistrictName);
