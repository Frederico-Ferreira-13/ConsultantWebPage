import api from "../../../lib/api/client";

export const getUserFavorites = async (
  userId: number
): Promise<unknown> => {
  const response = await api.get<unknown>(
    `/Favorites/${userId}`
  );

  return response.data;
};


export const toggleFavorite = async (
  realEstateId: number
): Promise<unknown> => {
  const response = await api.post<unknown>(
    `/Favorites/toggle/${realEstateId}`
  );

  return response.data;
};